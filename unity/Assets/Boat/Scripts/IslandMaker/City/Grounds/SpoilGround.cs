using System;
using System.Collections.Generic;
using UnityEngine;

// A ground with a village's spoil heaps tipped on it (C145, the mountain quarry's spoil): each heap an outline and a most height, raised over the ground at the slope loose stone stands (Repose) from its outline inward, never above its most height, its top a little uneven; on a heap the cover is spoil (broken stone, a little earth, a few weeds at its old toe) and its face strewn with flat stones lying at angles. Every other question goes to the ground under it.
public sealed class SpoilGround : ITestGround
{
    public const float Repose = 0.7f, StrewCell = 0.32f, StrewKept = 0.72f, Clods = 0.12f;

    readonly ITestGround under;
    readonly Func<List<(Vector2[] outline, float high)>> heaped;
    List<(Vector2[] outline, float high, Vector2 lo, Vector2 hi)> heaps;

    public SpoilGround(ITestGround under, Func<List<(Vector2[] outline, float high)>> heaps)
    {
        this.under = under;
        heaped = heaps;
    }

    List<(Vector2[] outline, float high, Vector2 lo, Vector2 hi)> Heaps
    {
        get
        {
            if (heaps != null) return heaps;
            var list = new List<(Vector2[] outline, float high, Vector2 lo, Vector2 hi)>();
            foreach (var (outline, high) in heaped())
            {
                var lo = new Vector2(float.MaxValue, float.MaxValue);
                var hi = new Vector2(float.MinValue, float.MinValue);
                foreach (var p in outline)
                {
                    lo = Vector2.Min(lo, p);
                    hi = Vector2.Max(hi, p);
                }
                list.Add((outline, high, lo, hi));
            }
            return heaps = list;
        }
    }

    public string Key => under.Key;
    public float Size => under.Size;
    public float Water => under.Water;
    public float WaterAt(float x, float z) => under.WaterAt(x, z);
    public TestPalette Palette => under.Palette;
    public float Folded(float v) => under.Folded(v);
    public float FoldBand => under.FoldBand;
    public bool Granite => under.Granite;
    public float Ragged => under.Ragged;
    public bool Rippled => under.Rippled;
    public bool Littered => under.Littered;
    public float MeshStep => under.MeshStep;
    public KitMesh Built() => under.Built();

    public KitMesh Built(KitLevel level) => under.Built(level);

    public float Height(float x, float z) => under.Height(x, z) + Heap(x, z);

    public float Heap(float x, float z)
    {
        var p = new Vector2(x, z);
        float most = 0f;
        foreach (var (outline, high, lo, hi) in Heaps)
        {
            if (x < lo.x || z < lo.y || x > hi.x || z > hi.y) continue;
            float inside = Inside(outline, p);
            if (inside <= 0f) continue;
            float lump = 1f + 0.2f * TestGround.Noise(x / 2.2f, z / 2.2f, 3401) + 0.1f * TestGround.Noise(x / 0.8f, z / 0.8f, 3403) + 0.05f * TestGround.Noise(x / 0.3f, z / 0.3f, 3423);
            float tipped = Repose * (1f + 0.35f * TestGround.Noise(x / 1.4f, z / 1.4f, 3425));
            float crest = high * (0.8f + 0.25f * TestGround.Noise(x / 3f, z / 3f, 3427));
            float rubble = Clods * Mathf.Max(0f, TestGround.Noise(x / 0.45f, z / 0.45f, 3429));
            most = Mathf.Max(most, Mathf.Min(crest, inside * tipped) * lump + rubble * Mathf.Clamp01(inside / 0.4f));
        }
        return most;
    }

    public static float Inside(Vector2[] outline, Vector2 p)
    {
        bool within = false;
        float nearest = float.MaxValue;
        for (int i = 0, j = outline.Length - 1; i < outline.Length; j = i++)
        {
            var a = outline[j];
            var b = outline[i];
            if ((b.y > p.y) != (a.y > p.y) && p.x < (a.x - b.x) * (p.y - b.y) / (a.y - b.y) + b.x) within = !within;
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            nearest = Mathf.Min(nearest, Vector2.Distance(p, a + ab * t));
        }
        return within ? nearest : -nearest;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float heap = Heap(x, z);
        var look = under.Look(x, z, height - heap, slope, hollow);
        if (heap <= 0.02f) return look;
        float spoil = Mathf.Clamp01(heap / 0.35f);
        float weeds = Mathf.Clamp01(1f - heap / 0.9f) * Mathf.Clamp01(0.5f + TestGround.Noise(x / 1.5f, z / 1.5f, 3405));
        var on = new TestLook(0f, 0f, 0.62f - 0.3f * weeds, 0.06f + 0.1f * weeds, 0.25f + 0.3f * weeds, 0.1f * weeds, 0.32f - 0.15f * weeds);
        return new TestLook(Mathf.Lerp(look.bed, on.bed, spoil), Mathf.Lerp(look.mud, on.mud, spoil), Mathf.Lerp(look.shingle, on.shingle, spoil), Mathf.Lerp(look.earth, on.earth, spoil), Mathf.Lerp(look.lush, on.lush, spoil), Mathf.Lerp(look.seeding, on.seeding, spoil), Mathf.Lerp(look.rock, on.rock, spoil), look.snow * (1f - spoil), look.sand * (1f - spoil));
    }

    public TestGroundScatter Scatter()
    {
        var s = under.Scatter();
        if (Heaps.Count == 0) return s;
        var kept = new TestGroundScatter();
        kept.trees.AddRange(s.trees);
        foreach (var st in s.stones) if (Heap(st.at.x, st.at.z) <= 0.02f) kept.stones.Add(st);
        foreach (var t in s.tufts) if (Heap(t.at.x, t.at.z) <= 0.3f) kept.tufts.Add(t);
        foreach (var (_, _, lo, hi) in Heaps)
            for (float x = lo.x; x <= hi.x; x += StrewCell)
                for (float z = lo.y; z <= hi.y; z += StrewCell)
                {
                    int i = Mathf.RoundToInt(x / StrewCell), j = Mathf.RoundToInt(z / StrewCell);
                    if (0.5f + 0.5f * TestGround.Hash(i, j, 3407) > StrewKept) continue;
                    float px = x + StrewCell * 0.5f * TestGround.Hash(i, j, 3409), pz = z + StrewCell * 0.5f * TestGround.Hash(i, j, 3411);
                    float heap = Heap(px, pz);
                    if (heap <= 0.08f) continue;
                    float u = 0.5f + 0.5f * TestGround.Hash(i, j, 3413);
                    float size = 0.1f + 0.55f * u * u;
                    float flat = 0.2f + 0.25f * (0.5f + 0.5f * TestGround.Hash(i, j, 3415));
                    kept.stones.Add(new TestStone(new Vector3(px, Height(px, pz) - size * flat * 0.1f, pz), size, flat, 360f * TestGround.Hash(i, j, 3417), 0.15f + 0.4f * (0.5f + 0.5f * TestGround.Hash(i, j, 3419)), TestGroundScatter.Shapes + (i + j) % TestGroundScatter.Slabs, size * (0.6f + 0.3f * u), 28f * TestGround.Hash(i, j, 3421)));
                }
        return kept;
    }
}
