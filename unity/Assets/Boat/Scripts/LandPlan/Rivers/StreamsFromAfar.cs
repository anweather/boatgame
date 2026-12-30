// An island's streams as they are seen from afar and from above (#1756): each a line, as wide as the river rules make it, laid over the land's colour by the share of a grid square its water and its stones cover, so that a coarse grid shows a thin line whole and never as blue dashes. The same for a stream made a river and for one left as it was. Plain sums, the same on every machine.
using System;
using System.Collections.Generic;
using UnityEngine;

public interface IStreamsSeen
{
    StreamsFromAfar Streams { get; }
}

public sealed class StreamsFromAfar
{
    public const float StonesBeyond = 1f, BrookShare = 0.35f, WaterShows = 0.7f, Most = 0.85f, Cell = 48f, Widest = 40f, Beside = 14f;
    public static readonly Color Brook = new(0.33f, 0.36f, 0.31f), Water = new(0.05f, 0.068f, 0.058f);

    readonly List<(Vector2 a, Vector2 b, float half)> parts = new();
    readonly Dictionary<long, List<int>> index = new();

    public bool Any => parts.Count > 0;

    public void Add(IReadOnlyList<Vector2> line, bool river)
    {
        float gone = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = line[k - 1], b = line[k];
            float long_ = (b - a).magnitude;
            if (long_ < 1e-3f) continue;
            gone += long_;
            Indexed(a, b, parts.Count);
            parts.Add((a, b, RiverRules.HalfAfter(gone - long_ * 0.5f) * (river ? 1f : BrookShare)));
        }
    }

    static int Down(float v) => Mathf.FloorToInt(v / Cell);

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    void Indexed(Vector2 a, Vector2 b, int part)
    {
        Vector2 low = Vector2.Min(a, b) - Vector2.one * Widest, high = Vector2.Max(a, b) + Vector2.one * Widest;
        for (int j = Down(low.y); j <= Down(high.y); j++)
            for (int i = Down(low.x); i <= Down(high.x); i++)
            {
                long key = Key(i, j);
                if (!index.TryGetValue(key, out var here)) index[key] = here = new List<int>();
                here.Add(part);
            }
    }

    public static float Share(float away, float half, float square) => Mathf.Clamp01(Mathf.Min(half + square * 0.5f - away, 2f * half) / square);

    public bool At(Vector2 p, float square, out float water, out float stones)
    {
        water = stones = 0f;
        if (!index.TryGetValue(Key(Down(p.x), Down(p.y)), out var here)) return false;
        square = Mathf.Min(square, Widest * 1.5f);
        foreach (int k in here)
        {
            var (a, b, half) = parts[k];
            var ab = b - a;
            float away = (a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) - p).magnitude;
            water = Mathf.Max(water, Share(away, half * WaterShows, square));
            stones = Mathf.Max(stones, Share(away, half * (1f + StonesBeyond), square));
        }
        return stones > 0f;
    }

    public Color Over(Vector2 p, float square, Color land)
    {
        if (!At(p, square, out float water, out float stones)) return land;
        stones = Mathf.Max(stones, water);
        float alpha = land.a;
        land = Color.Lerp(land, Color.Lerp(RiverGround.Shingle.linear, Water, water / stones), stones * Most);
        land.a = alpha;
        return land;
    }

    public static MadeLook LandBeside(IMadeGround ground, Vector2 p)
    {
        for (int k = 0; k < 8; k++)
        {
            var look = ground.GroundAt(p + new Vector2(RiverNoise.Wave(k * 0.375f + 0.25f), RiverNoise.Wave(k * 0.375f)) * Beside);
            if (look is MadeLook.Low or MadeLook.Mid or MadeLook.High or MadeLook.Field) return look;
        }
        return MadeLook.Low;
    }
}
