using System.Buffers.Binary;
using MHX.Firmware;

int passed = 0;
void Test(string name, Action action)
{
    action();
    Console.WriteLine("PASS " + name);
    passed++;
}
void Require(bool condition) { if (!condition) throw new Exception("Assertion failed"); }
void Throws<T>(Action action) where T : Exception
{
    try { action(); } catch (T) { return; }
    throw new Exception("Expected " + typeof(T).Name);
}
byte[] ImageBytes(int length)
{
    byte[] data = Enumerable.Range(0, length).Select(n => (byte)(n * 13)).ToArray();
    BinaryPrimitives.WriteUInt32LittleEndian(data, 0x20080000);
    BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(4), 0x08000009);
    return data;
}
var valid = new FirmwareImage(ImageBytes(517));
Test("Image is copied, aligned, and padded with erased bytes", () =>
{
    var source = ImageBytes(517);
    var image = new FirmwareImage(source);
    source[16] = 0;
    Require(image.Data.Length == 520 && image.Data.Span[16] != 0);
    Require(image.Data.Span[517..].ToArray().All(b => b == 0xFF));
    Require(image.Sha256.Length == 64);
});
Test("Malformed size, stack, Thumb bit and out-of-image reset vectors rejected", () =>
{
    Throws<InvalidDataException>(() => new FirmwareImage(new byte[7]));
    Throws<InvalidDataException>(() => new FirmwareImage(new byte[FirmwareImage.MaxSize + 1]));
    foreach (uint sp in new uint[] { 0x20000000, 0x20080008, 0x20010001, 0xFFFFFFFF })
    {
        byte[] data = ImageBytes(32);
        BinaryPrimitives.WriteUInt32LittleEndian(data, sp);
        Throws<InvalidDataException>(() => new FirmwareImage(data));
    }
    foreach (uint reset in new uint[] { 0x08000008, 0x08000001, 0x08000021, 0x20000009, 0x00200009 })
    {
        byte[] data = ImageBytes(32);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(4), reset);
        Throws<InvalidDataException>(() => new FirmwareImage(data));
    }
});
Test("Non-binary file rejected before reading", () =>
    Throws<InvalidDataException>(() => FirmwareImage.Load("wrong.hex")));
Test("Successful erase, multiple write blocks, padding, full verification", () =>
{
    var device = new FakeBootloader();
    var updater = new Stm32Bootloader(device);
    updater.Prepare(valid);
    Require(!device.Erased);
    var updates = new CaptureProgress();
    updater.Program(valid, updates);
    Require(device.Erased && device.Writes == 3 && device.VerifiedBytes == valid.Data.Length);
    Require(device.Memory.AsSpan(0, valid.Data.Length).SequenceEqual(valid.Data.Span));
    Require(updates.Values[^1].Percent == 100);
    Throws<InvalidOperationException>(() => updater.Program(valid));
});
Test("Max-size 2MB image stays inside flash and verifies", () =>
{
    var image = new FirmwareImage(ImageBytes(FirmwareImage.MaxSize));
    var device = new FakeBootloader();
    var updater = new Stm32Bootloader(device);
    updater.Prepare(image);
    updater.Program(image);
    Require(device.VerifiedBytes == FirmwareImage.MaxSize && device.Writes == 8192);
});
Test("Erase requires successful preparation", () =>
{
    var device = new FakeBootloader();
    Throws<InvalidOperationException>(() => new Stm32Bootloader(device).Program(valid));
    Require(!device.Erased);
});
Test("Wrong MCU, missing command, flash capacity and RDP rejected without erase", () =>
{
    foreach (var device in new[] {
        new FakeBootloader { DeviceId = 0x0449 },
        new FakeBootloader { MissingWrite = true },
        new FakeBootloader { SizeKb = 0 },
        new FakeBootloader { ReadProtected = true } })
    {
        var updater = new Stm32Bootloader(device);
        Throws<IOException>(() => updater.Prepare(valid));
        Require(!device.Erased);
        Throws<InvalidOperationException>(() => updater.Program(valid));
    }
    var small = new FakeBootloader { SizeKb = 1024 };
    Throws<IOException>(() => new Stm32Bootloader(small).Prepare(new FirmwareImage(ImageBytes(1024 * 1024 + 1))));
    Require(!small.Erased);
});
Test("Timeout and unexpected synchronization responses do not erase", () =>
{
    var timeout = new FakeBootloader { Silent = true };
    Throws<TimeoutException>(() => new Stm32Bootloader(timeout).Prepare(valid));
    Require(!timeout.Erased);
    var garbage = new FakeBootloader { SyncReply = 0x00 };
    Throws<IOException>(() => new Stm32Bootloader(garbage).Prepare(valid));
    Require(!garbage.Erased);
});
Test("Erase NACK prevents all writes", () =>
{
    var device = new FakeBootloader { RejectErase = true };
    var updater = new Stm32Bootloader(device);
    updater.Prepare(valid);
    Throws<IOException>(() => updater.Program(valid));
    Require(device.Writes == 0);
});
Test("Write NACK stops immediately, cannot report success", () =>
{
    var device = new FakeBootloader { RejectWrite = true };
    var updater = new Stm32Bootloader(device);
    updater.Prepare(valid);
    var updates = new CaptureProgress();
    Throws<IOException>(() => updater.Program(valid, updates));
    Require(device.Writes == 0 && updates.Values.All(p => p.Percent < 100));
});
Test("Corrupted readback fails verification without reporting success", () =>
{
    var device = new FakeBootloader { CorruptReadback = true };
    var updater = new Stm32Bootloader(device);
    updater.Prepare(valid);
    var updates = new CaptureProgress();
    Throws<IOException>(() => updater.Program(valid, updates));
    Require(updates.Values.All(p => p.Percent < 100));
});
Test("Automatic entry requires the exact versioned READY frame", () =>
{
    byte[] ready = SoftwareBootEntry.Frame(0x63);
    byte[] wrong = (byte[])ready.Clone(); wrong[^1] ^= 1;
    var transport = new EntryTransport(new byte[] { 0x79, 0xAA, 0x53 }.Concat(wrong).Concat(ready).ToArray());
    SoftwareBootEntry.Request(transport);
    Require(transport.Request!.SequenceEqual(SoftwareBootEntry.Frame(0x62)));
    Require(transport.Request!.Length == 21 && transport.Request.Aggregate(0, (a, b) => a ^ b) == 0);
});
Test("Legacy/no READY and bad checksum do not enter programming", () =>
{
    Throws<IOException>(() => SoftwareBootEntry.Request(new EntryTransport([])));
    var bad = SoftwareBootEntry.Frame(0x63); bad[^1] ^= 1;
    Throws<IOException>(() => SoftwareBootEntry.Request(new EntryTransport(bad)));
});
Test("Image advertises software entry support", () =>
{
    byte[] bytes = ImageBytes(128);
    Require(!new FirmwareImage(bytes).SupportsSoftwareBoot);
    "MHX:UARTBOOT:01"u8.CopyTo(bytes.AsSpan(32));
    Require(new FirmwareImage(bytes).SupportsSoftwareBoot);
});
Test("Restart requires verified image and executes a verified SRAM reset routine", () =>
{
    var device = new FakeBootloader();
    var updater = new Stm32Bootloader(device);
    Throws<InvalidOperationException>(() => updater.RestartApplication());
    updater.Prepare(valid);
    Throws<InvalidOperationException>(() => updater.RestartApplication());
    updater.Program(valid);
    updater.RestartApplication();
    Require(device.Restarted);
    Require(BinaryPrimitives.ReadUInt32LittleEndian(device.Ram) == 0x20020000);
    Require(BinaryPrimitives.ReadUInt32LittleEndian(device.Ram.AsSpan(4)) == 0x20010009);
    Require(BinaryPrimitives.ReadUInt32LittleEndian(device.Ram.AsSpan(24)) == 0xE000ED0C);
    Require(BinaryPrimitives.ReadUInt32LittleEndian(device.Ram.AsSpan(28)) == 0x05FA0004);
    Throws<InvalidOperationException>(() => updater.RestartApplication());
});
Console.WriteLine($"{passed} tests passed.");
if (args.Length > 0)
{
    var actualImage = FirmwareImage.Load(args[0]);
    Require(actualImage.SupportsSoftwareBoot);
    Console.WriteLine($"PASS built firmware: {actualImage.FileSize:N0} bytes, SHA256 {actualImage.Sha256}");
}

sealed class CaptureProgress : IProgress<FirmwareProgress>
{
    public List<FirmwareProgress> Values { get; } = [];
    public void Report(FirmwareProgress value) => Values.Add(value);
}

// Independent device-side state machine checks every command complement, address,
// length and XOR checksum, and responds like AN3155 (no hardware is accessed).
sealed class FakeBootloader : IBootloaderTransport
{
    public ushort DeviceId = 0x0451;
    public ushort SizeKb = 2048;
    public bool MissingWrite, ReadProtected, Silent, RejectErase, RejectWrite, CorruptReadback;
    public byte SyncReply = 0x79;
    public bool Erased, Restarted;
    public byte[] Ram = new byte[32];
    public int Writes, VerifiedBytes;
    public byte[] Memory = new byte[FirmwareImage.MaxSize];
    private readonly Queue<byte> responses = new();
    private int state;
    private byte command;
    private uint address;
    private void Reply(params byte[] bytes) { foreach (byte b in bytes) responses.Enqueue(b); }
    private void Check(bool condition) { if (!condition) throw new Exception("Invalid host protocol frame"); }
    public void Write(byte[] bytes)
    {
        Check(responses.Count == 0);
        if (Silent) return;
        if (state == 0)
        {
            Check(bytes.SequenceEqual(new byte[] { 0x7F }));
            Reply(SyncReply);
            state = 1;
        }
        else if (state == 1)
        {
            Check(bytes.Length == 2 && (bytes[0] ^ bytes[1]) == 255);
            command = bytes[0];
            switch (command)
            {
                case 0x00:
                    Reply(0x79, 6, 0x31, 0x00, 0x02, 0x11, 0x21, MissingWrite ? (byte)0x01 : (byte)0x31, 0x44, 0x79);
                    break;
                case 0x02: Reply(0x79, 1, (byte)(DeviceId >> 8), (byte)DeviceId, 0x79); break;
                case 0x21:
                case 0x11:
                case 0x31:
                    if (command == 0x11 && ReadProtected) Reply(0x1F);
                    else { Reply(0x79); state = 2; }
                    break;
                case 0x44: Reply(0x79); state = 4; break;
                default: throw new Exception("Unexpected command (including unprotect)");
            }
        }
        else if (state == 2)
        {
            Check(bytes.Length == 5 && bytes.Aggregate(0, (x, b) => x ^ b) == 0);
            address = BinaryPrimitives.ReadUInt32BigEndian(bytes);
            Reply(0x79);
            if (command == 0x21) { Check(address == 0x20010000); Restarted = true; state = 1; }
            else state = 3;
        }
        else if (state == 3)
        {
            if (command == 0x11)
            {
                Check(bytes.Length == 2 && (bytes[0] ^ bytes[1]) == 255);
                int n = bytes[0] + 1;
                Reply(0x79);
                if (address == 0x1FF0F442) { Check(n == 2); Reply((byte)SizeKb, (byte)(SizeKb >> 8)); }
                else if (address == 0x20010000) { Check(n == 32); Reply(Ram); }
                else
                {
                    int offset = checked((int)(address - FirmwareImage.FlashAddress));
                    byte[] reply = Memory.AsSpan(offset, n).ToArray();
                    if (Erased)
                    {
                        VerifiedBytes += n;
                        if (CorruptReadback) reply[0] ^= 1;
                    }
                    Reply(reply);
                }
            }
            else
            {
                int n = bytes[0] + 1;
                Check(Erased && n % 4 == 0 && address % 4 == 0 && bytes.Length == n + 2);
                Check(bytes.Aggregate(0, (x, b) => x ^ b) == 0);
                if (RejectWrite) Reply(0x1F);
                else
                {
                    if (address == 0x20010000) { Check(n == 32); bytes.AsSpan(1, n).CopyTo(Ram); }
                    else { bytes.AsSpan(1, n).CopyTo(Memory.AsSpan(checked((int)(address - FirmwareImage.FlashAddress)), n)); Writes++; }
                    Reply(0x79);
                }
            }
            state = 1;
        }
        else if (state == 4)
        {
            Check(bytes.SequenceEqual(new byte[] { 0xFF, 0xFF, 0x00 }));
            if (RejectErase) Reply(0x1F);
            else { Array.Fill(Memory, (byte)0xFF); Erased = true; Reply(0x79); }
            state = 1;
        }
    }
    public byte[] ReadExactly(int count, int timeoutMs)
    {
        if (Silent) throw new TimeoutException();
        Check(timeoutMs >= 3000 && responses.Count >= count);
        return Enumerable.Range(0, count).Select(_ => responses.Dequeue()).ToArray();
    }
}

sealed class EntryTransport(byte[] response) : IBootloaderTransport
{
    private readonly Queue<byte> pending = new(response);
    public byte[]? Request;
    public void Write(byte[] bytes) => Request = bytes;
    public byte[] ReadExactly(int count, int timeoutMs)
    {
        if (pending.Count < count) throw new TimeoutException();
        return Enumerable.Range(0, count).Select(_ => pending.Dequeue()).ToArray();
    }
}
