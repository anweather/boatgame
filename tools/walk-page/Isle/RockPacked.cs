using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Worn rock packed for the walk page (page/gorge.js, takes) a chunk at a time, for the gorge (GorgeTold.cs) and the peak (Maker/Peak.cs): a chunk's corners go as steps from its own corner, each number as how far it lies from the one before, the halves apart, so that gzip finds what repeats.
public struct RockCorner
{
    public Vector3 at;
    public Vector3 way;
    public byte r, g, b, a, kind;
}

public sealed class RockPacked
{
    const float Steps = 64f;

    public readonly List<object> chunks = new();
    public readonly MemoryStream heads = new();
    public readonly MemoryStream[] at = Six(), way = Three(), look = Four();
    public int corners, faces;

    static MemoryStream[] Many(int n) => Enumerable.Range(0, n).Select(_ => new MemoryStream()).ToArray();
    static MemoryStream[] Six() => Many(6);
    static MemoryStream[] Three() => Many(3);
    static MemoryStream[] Four() => Many(5);

    public byte[] Joined() => at.Concat(way).Concat(look).Append(heads).SelectMany(m => m.ToArray()).ToArray();

    static float R(float v) => Mathf.Round(v * 1000f) / 1000f;

    static float[] P(Vector3 v) => new[] { R(v.x), R(v.y), R(v.z) };

    public void Add(Vector3 lowest, float cell, int level, int[] of, List<RockCorner> corners, List<int> tris, Vector3 shift)
    {
        float unit = cell / Steps;
        var from = lowest - Vector3.one * (cell * 40f);
        var place = Enumerable.Repeat(-1, corners.Count).ToArray();
        int told = 0;
        var was = new int[3];
        var last = new int[8];
        Vector3 lo = Vector3.one * 1e9f, hi = Vector3.one * -1e9f;
        void Signed(Stream low, Stream high, int d)
        {
            uint z = (uint)((d << 1) ^ (d >> 31));
            low.WriteByte((byte)z);
            high?.WriteByte((byte)(z >> 8));
        }
        foreach (int t in tris)
        {
            int back = place[t] < 0 ? 0 : told - place[t];
            for (uint v = (uint)back; ; v >>= 7)
            {
                heads.WriteByte((byte)(v & 127 | (v > 127 ? 128u : 0u)));
                if (v <= 127) break;
            }
            if (back > 0) continue;
            place[t] = told++;
            var c = corners[t];
            lo = Vector3.Min(lo, c.at);
            hi = Vector3.Max(hi, c.at);
            for (int k = 0; k < 3; k++)
            {
                int v = Mathf.Clamp(Mathf.RoundToInt((c.at[k] - from[k]) / unit), 0, 65535);
                Signed(at[k], at[k + 3], v - was[k]);
                was[k] = v;
            }
            var own = new[] { Mathf.RoundToInt(c.way.x * 63f), Mathf.RoundToInt(c.way.y * 63f), Mathf.RoundToInt(c.way.z * 63f), c.r >> 2, c.g >> 2, c.b >> 2, c.a >> 2, c.kind };
            for (int k = 0; k < 8; k++)
            {
                Signed(k < 3 ? way[k] : look[k - 3], null, own[k] - last[k]);
                last[k] = own[k];
            }
        }
        if (told == 0) return;
        chunks.Add(new { level, at = of, from = P(from + shift), unit, corners = told, tris = tris.Count / 3, lo = P(lo + shift), hi = P(hi + shift) });
        this.corners += told;
        faces += tris.Count / 3;
    }
}
