using System.Diagnostics;
using System.IO.Ports;

namespace MHX.Firmware;

internal sealed class SerialBootloaderTransport : IBootloaderTransport, IDisposable
{
    private readonly SerialPort port;

    public SerialBootloaderTransport(string portName, int baudRate, Parity parity = Parity.Even)
    {
        port = new SerialPort(portName, baudRate, parity, 8, StopBits.One)
        {
            Handshake = Handshake.None,
            DtrEnable = false,
            RtsEnable = false,
            ReadTimeout = 3000,
            WriteTimeout = 3000
        };
        try
        {
            port.Open();
            port.DiscardInBuffer();
            port.DiscardOutBuffer();
        }
        catch { port.Dispose(); throw; }
    }

    public void Write(byte[] bytes) => port.Write(bytes, 0, bytes.Length);

    public static SerialBootloaderTransport OpenAutomatic(string portName, int bootBaudRate)
    {
        var transport = new SerialBootloaderTransport(portName, 115200, Parity.None);
        try
        {
            SoftwareBootEntry.Request(transport);
            // Firmware sends READY only after accepting the one-shot reset request.
            Thread.Sleep(1000);
            transport.port.BaudRate = bootBaudRate;
            transport.port.Parity = Parity.Even;
            transport.port.DiscardInBuffer();
            return transport;
        }
        catch { transport.Dispose(); throw; }
    }

    public byte[] ReadExactly(int count, int timeoutMs)
    {
        var result = new byte[count];
        var deadline = Stopwatch.StartNew();
        for (int offset = 0; offset < count;)
        {
            int remaining = timeoutMs - (int)deadline.ElapsedMilliseconds;
            if (remaining <= 0) throw new TimeoutException("부트로더 응답 시간 초과.");
            port.ReadTimeout = remaining;
            int read = port.Read(result, offset, count - offset);
            if (read == 0) throw new TimeoutException("부트로더 연결이 종료되었습니다.");
            offset += read;
        }
        return result;
    }

    public void Dispose() => port.Dispose();
}
