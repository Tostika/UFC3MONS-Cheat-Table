namespace UfcMonsTrainer;

static class Bytes
{
    public static byte[] Hex(string text)
    {
        return text.Split(' ').Select(x => Convert.ToByte(x, 16)).ToArray();
    }

    public static byte[] Jump(long from, long to)
    {
        var code = new byte[5];
        code[0] = 0xE9;
        BitConverter.GetBytes((int)(to - (from + 5))).CopyTo(code, 1);
        return code;
    }
}

abstract class Feature
{
    protected readonly Game game;
    public bool On { get; protected set; }

    protected Feature(Game game)
    {
        this.game = game;
    }

    public abstract bool Enable();
    public abstract void Disable();
}

class FreezeActions : Feature
{
    long spot;

    public FreezeActions(Game game) : base(game) { }

    public override bool Enable()
    {
        if (On) return true;
        long found = game.Find("FF CD 0F CD 41 89 2C 1A 8B 04 11 0F C8");
        if (found < 0) return false;
        spot = found + 4;
        On = game.Write(spot, new byte[] { 0x90, 0x90, 0x90, 0x90 });
        return On;
    }

    public override void Disable()
    {
        if (!On) return;
        game.Write(spot, Bytes.Hex("41 89 2C 1A"));
        On = false;
    }
}

class FreezeMoney : Feature
{
    const string Stub =
        "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 9C 50 89 D0 25 FF FF FF 1F 3D 58 7A 9B 05 75 3C " +
        "8B 05 DA FF FF FF 85 C0 74 19 44 89 C8 0F C8 3B 05 CB FF FF FF 73 25 44 8B 0D C2 FF FF FF 41 0F C9 " +
        "EB 19 41 53 44 8B 1C 11 41 0F CB 44 89 C8 0F C8 44 39 D8 73 04 44 8B 0C 11 41 5B 58 9D 44 89 0C 11 C3";

    long hook;
    long cave;
    byte[] original;
    uint target;

    public FreezeMoney(Game game) : base(game) { }

    public uint Target
    {
        get => target;
        set
        {
            target = value;
            if (On) game.Write(cave, BitConverter.GetBytes(value));
        }
    }

    public override bool Enable()
    {
        if (On) return true;
        long found = game.Find("0F 93 C1 C1 E1 0C 44 89 0C 11 C3 0F 1F 44 00 00");
        if (found < 0) return false;
        hook = found + 6;
        if (cave == 0) cave = game.AllocNear(hook, 0x100);
        if (cave == 0) return false;
        original = game.Read(hook, 5);
        var stub = Bytes.Hex(Stub);
        BitConverter.GetBytes(target).CopyTo(stub, 0);
        if (!game.Write(cave, stub)) return false;
        On = game.Write(hook, Bytes.Jump(hook, cave + 0x10));
        return On;
    }

    public override void Disable()
    {
        if (!On) return;
        game.Write(hook, original);
        On = false;
    }
}

class AttributeBlock : Feature
{
    const long HookOffset = 0x17F827B;
    public const int Count = 22;
    const string Stub =
        "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 9C 50 53 89 D3 81 E3 FF FF FF 1F 81 EB B4 79 9B 05 " +
        "83 FB 15 77 0D 48 89 D0 48 29 D8 48 89 05 CD FF FF FF 5B 58 9D 0F B6 04 10 48 89 01 E9 00 00 00 00";

    long hook;
    long cave;
    byte[] original;

    public AttributeBlock(Game game) : base(game) { }

    long Anchor()
    {
        var data = game.Read(cave, 8);
        return data == null ? 0 : BitConverter.ToInt64(data, 0);
    }

    public bool HasAnchor => On && Anchor() != 0;

    public override bool Enable()
    {
        if (On) return true;
        hook = game.ModuleBase + HookOffset;
        var current = game.Read(hook, 7);
        if (current == null || !current.SequenceEqual(Bytes.Hex("0F B6 04 10 48 89 01"))) return false;
        if (cave == 0) cave = game.AllocNear(hook, 0x100);
        if (cave == 0) return false;
        original = current;
        var stub = Bytes.Hex(Stub);
        Bytes.Jump(cave + 61, hook + 7).CopyTo(stub, 61);
        if (!game.Write(cave, stub)) return false;
        var patch = Bytes.Jump(hook, cave + 0x10).Concat(new byte[] { 0x90, 0x90 }).ToArray();
        On = game.Write(hook, patch);
        return On;
    }

    public override void Disable()
    {
        if (!On) return;
        game.Write(hook, original);
        On = false;
    }

    public byte[] ReadAll()
    {
        long address = Anchor();
        return address == 0 ? null : game.Read(address, Count);
    }

    public void Set(int index, byte value)
    {
        long address = Anchor();
        if (address != 0) game.Write(address + index, new[] { value });
    }

    public void SetAll(byte value)
    {
        long address = Anchor();
        if (address != 0) game.Write(address, Enumerable.Repeat(value, Count).ToArray());
    }
}
