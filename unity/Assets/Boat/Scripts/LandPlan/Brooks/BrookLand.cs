// The ground a brook has made itself (#1819): the ground as it was with the notch cut in it, its banks steep and uneven, changed nowhere farther than Reach from the water; the brook's level at any place near it, and the shape of its bed, which is drawn finer than the ground is (BrookBed). Plain sums, the same on every machine.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct BrookHere
{
    public bool near;
    public int brook, station;
    public float ground, beyond, aside, level;
}

public sealed class BrookLand
{
    public const float Reach = 3f, Cell = 3f, Under = 0.1f, Tucked = 0.32f, BareSand = 0.5f, Bars = 0.085f;

    public readonly int seed;
    public string biome = "";
    public readonly List<Brook> brooks;
    public readonly Func<Vector2, float> before;
    public readonly Vector2 low = Vector2.one * float.MaxValue, high = Vector2.one * float.MinValue;
    readonly Dictionary<long, List<(int brook, int station)>> index = new();
    readonly Func<Vector2, bool> rocks;

    public BrookLand(int seed, List<Brook> brooks, Func<Vector2, float> before, Func<Vector2, bool> rocks = null)
    {
        (this.seed, this.brooks, this.before, this.rocks) = (seed, brooks, before, rocks);
        for (int b = 0; b < brooks.Count; b++)
            for (int k = 0; k < brooks[b].steps.Length; k++)
            {
                var s = brooks[b].steps[k];
                (low, high) = (Vector2.Min(low, s.at), Vector2.Max(high, s.at));
                Indexed(s.at, Reach + s.half + 0.3f, (b, k));
            }
        low -= Vector2.one * (Reach + 3f);
        high += Vector2.one * (Reach + 3f);
    }

    void Indexed(Vector2 at, float reach, (int, int) station)
    {
        int i0 = Mathf.FloorToInt((at.x - reach) / Cell), i1 = Mathf.FloorToInt((at.x + reach) / Cell), j0 = Mathf.FloorToInt((at.y - reach) / Cell), j1 = Mathf.FloorToInt((at.y + reach) / Cell);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                if (!index.TryGetValue(Key(i, j), out var here)) index[Key(i, j)] = here = new List<(int, int)>();
                here.Add(station);
            }
    }

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    public bool Beside(Vector2 p, out BrookHere here)
    {
        here = new BrookHere { beyond = 100f };
        if (p.x < low.x || p.y < low.y || p.x > high.x || p.y > high.y || !index.TryGetValue(Key(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell)), out var stations)) return false;
        foreach (var (b, k) in stations)
        {
            var s = brooks[b].steps[k];
            float away = (p - s.at).magnitude, beyond = away - s.half;
            if (beyond >= here.beyond || beyond > Reach) continue;
            float aside = s.way.x * (p.y - s.at.y) - s.way.y * (p.x - s.at.x);
            here = new BrookHere { near = true, brook = b, station = k, beyond = beyond, aside = aside < 0f ? -away : away, level = s.level };
        }
        return here.near;
    }

    public BrookHere At(Vector2 p)
    {
        float top = before(p);
        if (!Beside(p, out var here))
        {
            here.ground = top;
            return here;
        }
        here.ground = OnRock(p) ? top : Cut(p, here, top);
        return here;
    }

    const float CutIn = 0.12f, CutWider = 0.15f;

    public float Notched(Vector2 p, float top)
    {
        if (!Beside(p, out var here)) return top;
        var s = brooks[here.brook].steps[here.station];
        here.beyond -= CutWider;
        return Mathf.Min(top, here.beyond < 0f ? s.level - s.deep * Bowl(-here.beyond / s.half) - Under - CutIn : s.level + Rise(p, here.beyond, s.sand) - CutIn);
    }

    const float FarBelow = 1.2f;

    public bool DownTheFace(Vector2 p, in BrookHere here) => OnRock(p) && here.near && Mathf.Abs(here.ground - here.level) > FarBelow;

    public bool OnRock(Vector2 p) => rocks != null && rocks(p);

    float Rise(Vector2 p, float beyond, float sand)
    {
        float steep = 1.5f + 0.9f * RiverNoise.At(seed + 11, p.x / 1.9f, p.y / 1.9f);
        return Mathf.Lerp(0.03f + beyond * steep, 0.02f + beyond * 0.14f, sand);
    }

    float Cut(Vector2 p, in BrookHere here, float top)
    {
        var s = brooks[here.brook].steps[here.station];
        float beyond = here.beyond;
        float under = Under * (1f - RiverNoise.Ease(0.15f, BareSand, s.sand));
        if (beyond < 0f) return Mathf.Min(top, s.level - s.deep * Bowl(-beyond / s.half) - under + Barred(here, s));
        float bank = s.level + Rise(p, beyond, s.sand), h = Mathf.Lerp(RiverNoise.Least(top, bank, 0.12f), top, s.sand * RiverNoise.Ease(1f, Reach, beyond));
        float holds = s.level + Mathf.Lerp(0.07f + 0.05f * RiverNoise.At(seed + 12, p.x / 1.3f, p.y / 1.3f), 0.012f, s.sand);
        if (beyond > 0.3f && h < holds) h = Mathf.Max(h, Mathf.Lerp(holds, Mathf.Min(h, holds), RiverNoise.Ease(1.2f, Reach, beyond)));
        return h - under * (1f - RiverNoise.Ease(0.1f, Tucked, beyond));
    }

    float Barred(in BrookHere here, in BrookStep s)
    {
        if (s.sand <= 0f) return 0f;
        float along = here.station * Brook.Every;
        float parts = RiverNoise.At(seed + 15 + here.brook, here.aside / 1.1f, along / 5.5f) + 0.35f * RiverNoise.At(seed + 16, here.aside / 0.6f, along / 2.4f);
        return Bars * s.sand * RiverNoise.Ease(0.05f, 0.5f, parts) * RiverNoise.Ease(0f, 0.35f, -here.beyond);
    }

    public static bool OnBareSand(in BrookStep s) => s.sand > BareSand;

    static float Bowl(float into)
    {
        float t = 1f - Mathf.Clamp01(into);
        return 1f - t * t * t;
    }

    public float Edge(in BrookStep s, float side) => 0.2f + 0.13f * RiverNoise.At(seed + 14 + (side > 0f ? 1 : 0), s.at.x / 0.9f, s.at.y / 0.9f);

    public float Bed(in BrookStep s, float aside)
    {
        var p = s.at + new Vector2(-s.way.y, s.way.x) * aside;
        float beyond = Mathf.Abs(aside) - s.half, lumps = 0.035f * RiverNoise.At(seed + 13, p.x / 0.35f, p.y / 0.35f) * (1f - 0.8f * s.sand);
        if (beyond < 0f)
        {
            float bed = s.level - s.deep * Bowl(-beyond / s.half) + lumps * Mathf.Clamp01(s.deep * 8f);
            return s.tongueHalf > 0f ? Mathf.Lerp(bed, s.level + 0.05f + lumps, RiverNoise.Ease(-0.04f, 0.1f, Mathf.Abs(aside - s.tongueAt) - s.tongueHalf)) : bed;
        }
        float bank = s.level + Rise(p, beyond, s.sand) + lumps;
        return Mathf.Min(bank, Mathf.Max(before(p), s.level + 0.05f) + Mathf.Lerp(0.03f, -0.05f, RiverNoise.Ease(0.08f, 0.3f, beyond)));
    }

    public bool Grows(Vector2 p, float within) => Beside(p, out var here) && here.beyond < within;
}
