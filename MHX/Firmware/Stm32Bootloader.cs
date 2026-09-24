using System.Buffers.Binary;
using System.IO;

namespace MHX.Firmware;

// AN3155 transport separated from SerialPort for deterministic protocol tests.
internal interface IBootloaderTransport
{
    void Write(byte[] bytes);
    byte[] ReadExactly(int count, int timeoutMs);
}

internal readonly record struct FirmwareProgress(int Percent, string Message);

internal sealed class Stm32Bootloader(IBootloaderTransport transport)
{
    private const int CommandTimeout = 3000;
    private const int EraseTimeout = 120000;
    private const byte Ack = 0x79;
    private bool prepared;
    private int flashSize;
    private bool verified;

    public string Prepare(FirmwareImage image)
    {
        prepared = false;
        verified = false;
        transport.Write([0x7F]);
        ExpectAck("내장 부트로더 동기화");

        Command(0x00);
        int count = ReadByte() + 1;
        byte[] capabilities = transport.ReadExactly(count, CommandTimeout);
        ExpectAck("지원 명령 확인");
        foreach (byte required in new byte[] { 0x02, 0x11, 0x21, 0x31, 0x44 })
            if (!capabilities.AsSpan(1).Contains(required))
                throw new IOException($"부트로더가 필수 명령 0x{required:X2}를 지원하지 않습니다.");

        Command(0x02);
        byte[] id = transport.ReadExactly(ReadByte() + 1, CommandTimeout);
        ExpectAck("MCU 확인");
        if (id.Length != 2 || BinaryPrimitives.ReadUInt16BigEndian(id) != 0x0451)
            throw new IOException($"대상 MCU가 STM32F76xxx/77xxx가 아닙니다 (ID {Convert.ToHexString(id)}).");

        // STM32F767xx CMSIS FLASHSIZE_BASE, factory-programmed size in KB.
        flashSize = BinaryPrimitives.ReadUInt16LittleEndian(ReadMemory(0x1FF0F442, 2)) * 1024;
        if ((flashSize != 1024 * 1024 && flashSize != FirmwareImage.MaxSize) || image.Data.Length > flashSize)
            throw new IOException($"장치 Flash 크기({flashSize / 1024} KB)와 펌웨어가 맞지 않습니다.");
        // Read protection must fail before any erase is sent. Never unprotect automatically.
        ReadMemory(FirmwareImage.FlashAddress, 4);
        prepared = true;
        return $"STM32F76xxx/77xxx · ID 0451 · Flash {flashSize / 1024} KB · USART BL {capabilities[0] >> 4}.{capabilities[0] & 15}";
    }

    // Call only after the operator confirms this device and the full-flash erase.
    // No cancellation after erase: always finish verification or report failure.
    public void Program(FirmwareImage image, IProgress<FirmwareProgress>? progress = null)
    {
        if (!prepared || image.Data.Length > flashSize)
            throw new InvalidOperationException("먼저 부트로더 및 펌웨어를 확인해야 합니다.");
        prepared = false; // A failed operation must be reset and synchronized again.
        progress?.Report(new(0, "내부 Flash 전체 삭제 중 (최대 120초)..."));
        Command(0x44);
        transport.Write([0xFF, 0xFF, 0x00]);
        ExpectAck("Flash 삭제", EraseTimeout);

        ReadOnlyMemory<byte> bytes = image.Data;
        for (int offset = 0; offset < bytes.Length; offset += 256)
        {
            int length = Math.Min(256, bytes.Length - offset);
            WriteMemory(FirmwareImage.FlashAddress + (uint)offset, bytes.Span.Slice(offset, length));
            progress?.Report(new(5 + (int)(55L * (offset + length) / bytes.Length),
                $"기록 중: {offset + length:N0} / {bytes.Length:N0} bytes"));
        }
        for (int offset = 0; offset < bytes.Length; offset += 256)
        {
            int length = Math.Min(256, bytes.Length - offset);
            byte[] actual = ReadMemory(FirmwareImage.FlashAddress + (uint)offset, length);
            for (int i = 0; i < length; i++)
                if (actual[i] != bytes.Span[offset + i])
                    throw new IOException($"검증 실패: 0x{FirmwareImage.FlashAddress + offset + i:X8}, " +
                        $"파일 {bytes.Span[offset + i]:X2} / 장치 {actual[i]:X2}. 전원을 유지하고 복구가 필요합니다.");
            progress?.Report(new(60 + (int)(40L * (offset + length) / bytes.Length),
                $"검증 중: {offset + length:N0} / {bytes.Length:N0} bytes"));
        }
        verified = true;
        progress?.Report(new(100, "기록 및 전체 읽기 검증 완료."));
    }

    public void RestartApplication()
    {
        if (!verified) throw new InvalidOperationException("전체 검증이 완료되어야 장치를 재시작할 수 있습니다.");
        verified = false;
        // AN3155 GO does not restore peripheral state. Execute a tiny SRAM
        // vector table + Thumb reset routine instead of jumping into the app
        // with the ROM's clocks/UARTs still configured. SRAM is outside ROM's
        // reserved first 16KB. SP = 0x20020000, entry = 0x20010009.
        byte[] resetStub = [
            0x00, 0x00, 0x02, 0x20, 0x09, 0x00, 0x01, 0x20,
            0x72, 0xB6,             // cpsid i
            0x03, 0x48,             // ldr r0, [pc,#12] -> AIRCR at offset 24
            0x03, 0x49,             // ldr r1, [pc,#12] -> value at offset 28
            0x01, 0x60,             // str r1, [r0]
            0xBF, 0xF3, 0x4F, 0x8F, // dsb sy
            0xFE, 0xE7,             // b .
            0x00, 0xBF,             // nop / literal alignment
            0x0C, 0xED, 0x00, 0xE0, // SCB AIRCR
            0x04, 0x00, 0xFA, 0x05  // VECTKEY | SYSRESETREQ
        ];
        const uint address = 0x20010000;
        WriteMemory(address, resetStub);
        if (!ReadMemory(address, resetStub.Length).AsSpan().SequenceEqual(resetStub))
            throw new IOException("재시작 코드 검증 실패. 펌웨어 기록은 완료되었습니다. 전원을 다시 켜세요.");
        Command(0x21);
        SendAddress(address);
    }

    private byte[] ReadMemory(uint address, int count)
    {
        Command(0x11);
        SendAddress(address);
        byte n = checked((byte)(count - 1));
        transport.Write([n, (byte)~n]);
        ExpectAck($"읽기 0x{address:X8}");
        return transport.ReadExactly(count, CommandTimeout);
    }

    private void WriteMemory(uint address, ReadOnlySpan<byte> bytes)
    {
        Command(0x31);
        SendAddress(address);
        var packet = new byte[bytes.Length + 2];
        packet[0] = checked((byte)(bytes.Length - 1));
        bytes.CopyTo(packet.AsSpan(1));
        for (int i = 0; i < packet.Length - 1; i++) packet[^1] ^= packet[i];
        transport.Write(packet);
        ExpectAck($"기록 0x{address:X8}");
    }

    private void SendAddress(uint address)
    {
        byte[] packet = new byte[5];
        BinaryPrimitives.WriteUInt32BigEndian(packet, address);
        for (int i = 0; i < 4; i++) packet[4] ^= packet[i];
        transport.Write(packet);
        ExpectAck($"주소 0x{address:X8}");
    }

    private void Command(byte command)
    {
        transport.Write([command, (byte)~command]);
        ExpectAck($"명령 0x{command:X2}");
    }

    private byte ReadByte() => transport.ReadExactly(1, CommandTimeout)[0];

    private void ExpectAck(string operation, int timeoutMs = CommandTimeout)
    {
        byte response;
        try { response = transport.ReadExactly(1, timeoutMs)[0]; }
        catch (TimeoutException ex) { throw new TimeoutException($"{operation}: 응답 시간 초과.", ex); }
        if (response != Ack)
            throw new IOException($"{operation}: " + (response == 0x1F
                ? "장치가 명령을 거부했습니다(NACK). 부트 모드 및 읽기/쓰기 보호 설정을 확인하세요."
                : $"잘못된 응답 0x{response:X2}. 장치를 리셋하고 다시 시도하세요."));
    }
}
