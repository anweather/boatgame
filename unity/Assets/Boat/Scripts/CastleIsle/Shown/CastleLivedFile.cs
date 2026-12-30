using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

// The file of the castle island's people and animals (#1823), written by `e1823 lived` (core/Experiments/E1823) from the game's own bodies and moves: a table of named runs of bytes, packed. Read on a worker.
public sealed class CastleLivedFile
{
    public const string Name = "Castle isle lived";
    public const int HeadWide = 11, CornerBytes = 20, FrameBytes = 12;

    readonly Dictionary<string, byte[]> parts = new();

    public CastleLivedFile(byte[] packed)
    {
        using var whole = new BinaryReader(new GZipStream(new MemoryStream(packed), CompressionMode.Decompress), Encoding.UTF8);
        for (int k = whole.ReadInt32(); k > 0; k--)
        {
            string name = whole.ReadString();
            parts[name] = whole.ReadBytes(whole.ReadInt32());
        }
    }

    public byte[] Bytes(string name) => parts[name];

    public float[] Floats(string name)
    {
        var from = parts[name];
        var all = new float[from.Length / 4];
        Buffer.BlockCopy(from, 0, all, 0, from.Length);
        return all;
    }

    public int[] Whole(string name)
    {
        var from = parts[name];
        var all = new int[from.Length / 4];
        Buffer.BlockCopy(from, 0, all, 0, from.Length);
        return all;
    }

    public static float Short(byte[] from, int at) => BitConverter.ToInt16(from, at);

    public static float Side(byte[] from, int at) => (sbyte)from[at] / 127f;
}
