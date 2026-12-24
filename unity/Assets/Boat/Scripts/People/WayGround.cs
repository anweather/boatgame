using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Where the people of a town can stand when they step off their way (#149, PeopleMakeWay): the ground round the town's ways in squares of 0.2 m, each saying how far it is to the nearest wall, stall, stem, stair's side or quay's edge, and how high its floor is; made once outside the game from the town as it is drawn (core/Islands/MakeWayTool.cs) and read from a small file. Asked by a place, it answers between the squares and keeps nothing.
public sealed class WayGround
{
    public const float Cell = 0.2f, Step = 0.01f, Farthest = 2.5f, Rise = 0.02f;
    public const int Side = 32, Stamp = 0x57415931;

    readonly int x0, z0, wide, deep;
    readonly int[] tileAt;
    readonly byte[] clear;
    readonly short[] floor;

    public int Tiles => clear.Length / (Side * Side);

    WayGround(int x0, int z0, int wide, int deep, int[] tileAt, byte[] clear, short[] floor)
    {
        this.x0 = x0;
        this.z0 = z0;
        this.wide = wide;
        this.deep = deep;
        this.tileAt = tileAt;
        this.clear = clear;
        this.floor = floor;
    }

    public static WayGround Of(IReadOnlyDictionary<(int x, int z), float> stood)
    {
        int lx = int.MaxValue, lz = int.MaxValue, hx = int.MinValue, hz = int.MinValue;
        foreach (var (x, z) in stood.Keys)
        {
            lx = Math.Min(lx, x >> 5);
            lz = Math.Min(lz, z >> 5);
            hx = Math.Max(hx, x >> 5);
            hz = Math.Max(hz, z >> 5);
        }
        int wide = hx - lx + 1, deep = hz - lz + 1, many = 0;
        var at = new int[wide * deep];
        Array.Fill(at, -1);
        foreach (var (x, z) in stood.Keys)
        {
            ref int t = ref at[((x >> 5) - lx) * deep + (z >> 5) - lz];
            if (t < 0) t = many++;
        }
        var clear = new byte[many * Side * Side];
        var floor = new short[many * Side * Side];
        int reach = Mathf.CeilToInt(Farthest / Cell);
        foreach (var kv in stood)
        {
            var (x, z) = kv.Key;
            float near = Farthest;
            for (int dx = -reach; dx <= reach; dx++)
                for (int dz = -reach; dz <= reach; dz++)
                {
                    float off = Mathf.Sqrt(dx * dx + dz * dz) * Cell - Cell * 0.5f;
                    if (off < near && !stood.ContainsKey((x + dx, z + dz))) near = off;
                }
            int i = at[((x >> 5) - lx) * deep + (z >> 5) - lz] * Side * Side + (x & 31) * Side + (z & 31);
            clear[i] = (byte)Mathf.RoundToInt(Mathf.Clamp(near, 0f, Farthest) / Step);
            floor[i] = (short)Mathf.RoundToInt(kv.Value / Rise);
        }
        return new WayGround(lx, lz, wide, deep, at, clear, floor);
    }

    int Index(int x, int z)
    {
        int tx = (x >> 5) - x0, tz = (z >> 5) - z0;
        if (tx < 0 || tz < 0 || tx >= wide || tz >= deep) return -1;
        int t = tileAt[tx * deep + tz];
        return t < 0 ? -1 : t * Side * Side + (x & 31) * Side + (z & 31);
    }

    float ClearIn(int x, int z)
    {
        int i = Index(x, z);
        return i < 0 ? 0f : clear[i] * Step;
    }

    public float Clear(Vector2 p)
    {
        float u = p.x / Cell - 0.5f, v = p.y / Cell - 0.5f;
        int x = (int)MathF.Floor(u), z = (int)MathF.Floor(v);
        u -= x;
        v -= z;
        return (ClearIn(x, z) * (1f - v) + ClearIn(x, z + 1) * v) * (1f - u) + (ClearIn(x + 1, z) * (1f - v) + ClearIn(x + 1, z + 1) * v) * u;
    }

    public bool Stands(Vector2 p)
    {
        int i = Index((int)MathF.Floor(p.x / Cell), (int)MathF.Floor(p.y / Cell));
        return i >= 0 && clear[i] > 0;
    }

    public float Floor(Vector2 p, float otherwise)
    {
        float u = p.x / Cell - 0.5f, v = p.y / Cell - 0.5f, sum = 0f, all = 0f;
        int x = (int)MathF.Floor(u), z = (int)MathF.Floor(v);
        u -= x;
        v -= z;
        for (int k = 0; k < 4; k++)
        {
            int i = Index(x + (k & 1), z + (k >> 1));
            if (i < 0 || clear[i] == 0) continue;
            float w = ((k & 1) == 0 ? 1f - u : u) * (k >> 1 == 0 ? 1f - v : v);
            sum += w * floor[i] * Rise;
            all += w;
        }
        return all > 0.05f ? sum / all : otherwise;
    }

    public Vector2 Away(Vector2 p)
    {
        const float d = 0.15f;
        var g = new Vector2(Clear(new Vector2(p.x + d, p.y)) - Clear(new Vector2(p.x - d, p.y)), Clear(new Vector2(p.x, p.y + d)) - Clear(new Vector2(p.x, p.y - d)));
        float l = g.magnitude;
        return l > 1e-4f ? g / l : Vector2.zero;
    }

    public void Write(Stream to)
    {
        using var w = new BinaryWriter(to, System.Text.Encoding.UTF8, true);
        w.Write(Stamp);
        foreach (int n in new[] { x0, z0, wide, deep, Tiles }) w.Write(n);
        foreach (int t in tileAt) w.Write((short)t);
        using var small = new System.IO.Compression.DeflateStream(to, System.IO.Compression.CompressionLevel.Optimal, true);
        small.Write(clear, 0, clear.Length);
        var low = new byte[floor.Length];
        var high = new byte[floor.Length];
        for (int i = 0, was = 0; i < floor.Length; was = floor[i++])
        {
            int d = floor[i] - was;
            low[i] = (byte)d;
            high[i] = (byte)(d >> 8);
        }
        small.Write(low, 0, low.Length);
        small.Write(high, 0, high.Length);
    }

    static byte[] Whole(Stream from, int many)
    {
        var all = new byte[many];
        for (int at = 0, got; at < many; at += got)
            if ((got = from.Read(all, at, many - at)) == 0) throw new InvalidDataException("the way's ground is cut short");
        return all;
    }

    public static WayGround Read(byte[] data)
    {
        using var from = new MemoryStream(data);
        using var r = new BinaryReader(from);
        if (r.ReadInt32() != Stamp) throw new InvalidDataException("not a way's ground");
        int x0 = r.ReadInt32(), z0 = r.ReadInt32(), wide = r.ReadInt32(), deep = r.ReadInt32(), many = r.ReadInt32() * Side * Side;
        var at = new int[wide * deep];
        for (int i = 0; i < at.Length; i++) at[i] = r.ReadInt16();
        using var small = new System.IO.Compression.DeflateStream(from, System.IO.Compression.CompressionMode.Decompress);
        var clear = Whole(small, many);
        byte[] low = Whole(small, many), high = Whole(small, many);
        var floor = new short[many];
        for (int i = 0, was = 0; i < many; i++) was = floor[i] = (short)(was + (short)(low[i] | high[i] << 8));
        return new WayGround(x0, z0, wide, deep, at, clear, floor);
    }
}
