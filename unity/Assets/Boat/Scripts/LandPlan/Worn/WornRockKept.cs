// The worn valley isle's broken rock, its long sums kept as a file beside the isle's own (#1770): the rock hangs on nothing but the isle's files, the river and what is spared, and takes a second to work out. The file says how many places were spared and how high the ground stood at some, and is used only where both are so. Made anew by `dotnet run --project core/Experiments/E1770 -c Release -- worn-rock <the isle's folder>` after any change to the valley's ground, its river or the cliffs' rules, and held to them by ValleyLifeTests.
using System.IO;
using System.IO.Compression;
using UnityEngine;

public static class WornRockKept
{
    public const string Name = "rock.bin", WithHeaps = "rock-heaps.bin";
    public const int Every = 61;
    public const float Within = 0.03f;
    const int Mark = 0x1772;

    public static string Now => HeapsSwitch.On ? WithHeaps : Name;

    public static RockWorked Read(string file, float[] heights, int spared) => file != null && File.Exists(file) ? Of(File.ReadAllBytes(file), heights, spared) : null;

    public static RockWorked Of(byte[] packed, float[] heights, int spared)
    {
        using var whole = new MemoryStream();
        using (var from = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress)) from.CopyTo(whole);
        whole.Position = 0;
        using var r = new BinaryReader(whole);
        if (r.ReadInt32() != Mark || r.ReadInt32() != heights.Length || r.ReadInt32() != spared) return null;
        var stood = r.Take<float>();
        for (int k = 0; k < stood.Length; k++)
            if (Mathf.Abs(stood[k] - heights[k * Every]) > Within) return null;
        return r.TakeWorked();
    }

    public static byte[] Pack(RockWorked rock, float[] heights, int spared)
    {
        var stood = new float[(heights.Length + Every - 1) / Every];
        for (int k = 0; k < stood.Length; k++) stood[k] = heights[k * Every];
        using var to = new MemoryStream();
        using (var packed = new DeflateStream(to, System.IO.Compression.CompressionLevel.Optimal, true))
        using (var w = new BinaryWriter(packed))
        {
            w.Write(Mark);
            w.Write(heights.Length);
            w.Write(spared);
            w.Put(stood);
            w.Put(rock);
        }
        return to.ToArray();
    }
}
