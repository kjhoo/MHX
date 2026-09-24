using System.Diagnostics;
using System.IO;
using System.Text;

namespace MHX.Firmware;

internal static class SoftwareBootEntry
{
    internal const string Signature = "MHX:UARTBOOT:01";

    internal static byte[] Frame(byte command)
    {
        byte[] signature = Encoding.ASCII.GetBytes(Signature);
        byte[] frame = new byte[signature.Length + 6];
        frame[0] = 0xAA;
        frame[1] = 0x53;
        frame[2] = command;
        frame[3] = (byte)frame.Length;
        signature.CopyTo(frame, 5);
        for (int i = 0; i < frame.Length - 1; i++) frame[^1] ^= frame[i];
        return frame;
    }

    // The normal inspection worker must have released the port first.
    internal static void Request(IBootloaderTransport transport)
    {
        transport.Write(Frame(0x62));
        byte[] expected = Frame(0x63);
        var window = new byte[expected.Length];
        int received = 0;
        var timer = Stopwatch.StartNew();
        try
        {
            while (timer.ElapsedMilliseconds < 30000)
            {
                byte b = transport.ReadExactly(1, Math.Max(1, 30000 - (int)timer.ElapsedMilliseconds))[0];
                Array.Copy(window, 1, window, 0, window.Length - 1);
                window[^1] = b;
                if (++received >= window.Length && window.AsSpan().SequenceEqual(expected)) return;
            }
        }
        catch (TimeoutException ex)
        {
            throw new IOException("자동 부트로더 진입 응답이 없습니다. 장치 연결과 검사 중지 상태를 확인하세요. " +
                "구형 펌웨어는 최초 한 번 ST-LINK로 자동 진입 지원 펌웨어를 설치해야 합니다.", ex);
        }
        throw new IOException("자동 부트로더 진입 응답 시간이 초과되었습니다. Flash는 변경하지 않았습니다.");
    }
}
