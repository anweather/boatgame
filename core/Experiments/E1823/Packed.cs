// What the castle island's page is sent (#1823): a table of parts (parts.json) over one run of bytes (isle.bin), each corner 20 bytes: its place in 400ths of a metre from the shape's middle and its stuff, its normal and how open to the sky, its place on its stuff in centimetres, its colour.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed class Packed
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    readonly MemoryStream all = new();
    readonly List<string> parts = new();
    readonly List<(string name, byte[] bytes)> kept = new();

    public static string N(float v) => v.ToString("0.###", Inv);

    public void Part(string name, byte[] bytes, string more = "")
    {
        kept.Add((name, bytes));
        while (all.Length % 4 != 0) all.WriteByte(0);
        parts.Add($"\"{name}\":{{\"from\":{all.Length},\"bytes\":{bytes.Length}{(more.Length > 0 ? "," + more : "")}}}");
        all.Write(bytes);
    }

    public void Heights(string name, float[] h, int wide)
    {
        var b = new byte[h.Length * 2];
        for (int j = 0; j < wide; j++)
        {
            int was = 0, step = 0;
            for (int i = 0; i < wide; i++)
            {
                int c = j * wide + i, v = Mathf.RoundToInt(Mathf.Clamp(h[c], -60f, 200f) * 100f), d = v - was, e = d - step;
                was = v;
                step = d;
                ushort u = (ushort)(short)e;
                b[c] = (byte)u;
                b[h.Length + c] = (byte)(u >> 8);
            }
        }
        Part(name, b, $"\"wide\":{wide}");
    }

    static void Short(List<byte> to, float v)
    {
        short k = (short)Mathf.Clamp(Mathf.RoundToInt(v), -32767, 32767);
        to.Add((byte)k);
        to.Add((byte)(k >> 8));
    }

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static byte Side(float v) => (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);

    public void Shape(string name, CastleShape s, Func<int, float> open = null, string more = "")
    {
        if (s.at.Count == 0) return;
        Vector3 low = s.at[0], high = s.at[0];
        foreach (var p in s.at)
        {
            low = Vector3.Min(low, p);
            high = Vector3.Max(high, p);
        }
        var mid = (low + high) * 0.5f;
        float most = Mathf.Max(high.x - mid.x, Mathf.Max(high.y - mid.y, high.z - mid.z)), scale = most < 80f ? 400f : 32000f / most;
        var v = new List<byte>(s.at.Count * 20);
        for (int k = 0; k < s.at.Count; k++)
        {
            var p = (s.at[k] - mid) * scale;
            Short(v, p.x);
            Short(v, p.y);
            Short(v, p.z);
            Short(v, (int)s.stuff[k]);
            v.Add(Side(s.up[k].x));
            v.Add(Side(s.up[k].y));
            v.Add(Side(s.up[k].z));
            v.Add((byte)Mathf.RoundToInt(127f * (open != null ? open(k) : s.Open(k))));
            Short(v, s.on[k].x * 100f);
            Short(v, s.on[k].y * 100f);
            var c = s.colour[k];
            v.Add(Byte(c.r));
            v.Add(Byte(c.g));
            v.Add(Byte(c.b));
            v.Add(255);
        }
        string kind = $"\"middle\":[{N(mid.x)},{N(mid.y)},{N(mid.z)}],\"scale\":{N(scale)},\"reach\":{N((high - mid).magnitude)},\"high\":{N(high.y)}{(more.Length > 0 ? "," + more : "")}";
        Part(name, v.ToArray(), kind);
        Part(name + "-tris", s.tris.SelectMany(BitConverter.GetBytes).ToArray(), $"\"many\":{s.tris.Count}");
        Console.WriteLine($"{name}: {s.Triangles} triangles, {s.at.Count} corners");
    }

    public void Plant(string name, CastlePlant s)
    {
        float most = 1f;
        foreach (var p in s.at) most = Mathf.Max(most, Mathf.Max(Mathf.Abs(p.x), Mathf.Max(Mathf.Abs(p.y), Mathf.Abs(p.z))));
        float scale = 32000f / most;
        var v = new List<byte>(s.at.Count * 24);
        for (int k = 0; k < s.at.Count; k++)
        {
            Short(v, s.at[k].x * scale);
            Short(v, s.at[k].y * scale);
            Short(v, s.at[k].z * scale);
            Short(v, s.loose[k] * 255f);
            v.Add(Side(s.up[k].x));
            v.Add(Side(s.up[k].y));
            v.Add(Side(s.up[k].z));
            v.Add(Side(s.beat[k]));
            foreach (float u in new[] { s.on[k].x, s.on[k].y, s.open[k], s.cut[k] }) v.AddRange(BitConverter.GetBytes((ushort)Mathf.RoundToInt(Mathf.Clamp01(u) * 65535f)));
            foreach (float u in new[] { s.tint[k].r, s.tint[k].g, s.tint[k].b, 1f }) v.Add(Byte(u * 0.5f));
        }
        Part(name, v.ToArray(), $"\"scale\":{N(scale)}");
        Part(name + "-tris", s.tris.SelectMany(BitConverter.GetBytes).ToArray(), $"\"many\":{s.tris.Count}");
    }

    public void Frames(string name, CastleShape[] all)
    {
        var v = new List<byte>();
        foreach (var s in all)
            for (int k = 0; k < s.at.Count; k++)
            {
                foreach (float x in new[] { s.at[k].x, s.at[k].y, s.at[k].z, 0f }) Short(v, x * 8000f);
                foreach (float x in new[] { s.up[k].x, s.up[k].y, s.up[k].z, 0f }) v.Add(Side(x));
            }
        Part(name, v.ToArray(), $"\"corners\":{all[0].at.Count},\"frames\":{all.Length}");
        Part(name + "-paint", all[0].colour.SelectMany(c => new[] { Byte(c.r), Byte(c.g), Byte(c.b), (byte)255 }).ToArray());
        Part(name + "-tris", all[0].tris.SelectMany(BitConverter.GetBytes).ToArray(), $"\"many\":{all[0].tris.Count}");
        Console.WriteLine($"{name}: {all[0].Triangles} triangles, {all.Length} frames of {string.Join(", ", all.Select(s => s.at.Count))} corners");
    }

    public void Floats(string name, IEnumerable<float> v) => Part(name, v.SelectMany(BitConverter.GetBytes).ToArray());

    public void Solids(IEnumerable<CastleSolid> solids) => Part("solids", solids.SelectMany(s => new[] { s.x, s.z, s.halfX, s.halfZ, s.cos, s.sin, s.low, s.high, s.rise }.SelectMany(BitConverter.GetBytes)).ToArray(), $"\"many\":{solids.Count()}");

    public void Table(string file)
    {
        using var packed = new GZipStream(File.Create(file), CompressionLevel.SmallestSize);
        using var to = new BinaryWriter(packed);
        to.Write(kept.Count);
        foreach (var (name, bytes) in kept)
        {
            to.Write(name);
            to.Write(bytes.Length);
            to.Write(bytes);
        }
    }

    public void Save(string folder, string told)
    {
        File.WriteAllText(Path.Combine(folder, "isle.json"), $"{{\"parts\":{{{string.Join(",", parts)}}},{told}}}");
        File.WriteAllBytes(Path.Combine(folder, "isle.bin"), all.ToArray());
        Console.WriteLine($"{all.Length / 1048576f:0.0} MB before packing");
    }
}
