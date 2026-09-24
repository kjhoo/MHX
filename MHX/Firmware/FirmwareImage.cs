using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;

namespace MHX.Firmware;

internal sealed class FirmwareImage
{
    public const uint FlashAddress = 0x08000000;
    public const int MaxSize = 2 * 1024 * 1024;
    private readonly byte[] data;
    public ReadOnlyMemory<byte> Data => data;
    public int FileSize { get; }
    public string Sha256 { get; }
    public bool SupportsSoftwareBoot => data.AsSpan().IndexOf("MHX:UARTBOOT:01"u8) >= 0;

    public static FirmwareImage Load(string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".bin", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("0x08000000용으로 빌드한 .bin 파일을 선택하세요.");
        using var stream = File.OpenRead(path);
        if (stream.Length < 8 || stream.Length > MaxSize)
            throw new InvalidDataException("펌웨어 크기는 8바이트 이상, 2MB 이하여야 합니다.");
        var bytes = new byte[(int)stream.Length];
        stream.ReadExactly(bytes);
        return new FirmwareImage(bytes);
    }

    internal FirmwareImage(byte[] bytes)
    {
        if (bytes.Length < 8 || bytes.Length > MaxSize)
            throw new InvalidDataException("펌웨어 크기가 올바르지 않습니다.");
        uint sp = BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        uint reset = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4));
        if (sp <= 0x20000000 || sp > 0x20080000 || (sp & 7) != 0)
            throw new InvalidDataException("STM32F767용 초기 스택 포인터가 아닙니다.");
        if ((reset & 1) == 0 || (reset & ~1u) < FlashAddress + 8 ||
            (reset & ~1u) >= FlashAddress + bytes.Length)
            throw new InvalidDataException("리셋 벡터가 파일 범위 밖입니다. 0x08000000용 전체 Flash .bin 파일이 필요합니다.");
        FileSize = bytes.Length;
        Sha256 = Convert.ToHexString(SHA256.HashData(bytes));
        // AN3155: Flash writes must be aligned to four bytes; erased padding is 0xFF.
        data = new byte[(bytes.Length + 3) & ~3];
        Array.Fill(data, (byte)0xFF);
        bytes.CopyTo(data, 0);
    }
}
