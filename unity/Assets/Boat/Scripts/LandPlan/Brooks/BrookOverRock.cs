// A brook where it meets an island's cut rock (brief 694): over squares that are the rock's own (BrookSquares) its water lies on the rock as that was left, not where the old hillside was, and comes down over an edge in it by steps, each a small fall with its pool. Water never climbs, so before a sill it stands to the sill's height as far back as the ground lets it, and a hollow in the rock is a pool. Where neither will do it goes in under the stones and comes out below, as every brook does where it cannot lie. A brook that meets no such square is handed back as it was.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class BrookOverRock
{
    public const float Lies = 0.04f, Brimful = 0.12f, PoolMost = 0.75f, StepLeast = 0.06f, StepMost = 0.2f, Beside = 0.6f, ShortestLeft = 8f, Stands = 0.25f, Uneven = 0.2f, Falls = 0.05f;

    public static BrookLand Settled(BrookLand land, Func<Vector2, bool> rocks, Func<Vector2, bool> near, Func<Vector2, float> top)
    {
        var brooks = new List<Brook>();
        bool any = false;
        foreach (var brook in land.brooks)
        {
            var over = Array.ConvertAll(brook.steps, s => near(s.at));
            if (Array.IndexOf(over, true) < 0)
            {
                brooks.Add(brook);
                continue;
            }
            any = true;
            brooks.AddRange(Laid(brook, over, land.before, top));
        }
        return any ? new BrookLand(land.seed, brooks, p => rocks(p) ? top(p) : land.before(p), rocks) { biome = land.biome } : land;
    }

    static List<Brook> Laid(Brook brook, bool[] over, Func<Vector2, float> ground, Func<Vector2, float> top)
    {
        var steps = brook.steps;
        int n = steps.Length;
        var most = new float[n];
        var wants = new float[n];
        for (int k = 0; k < n; k++)
        {
            float high = over[k] ? LiesOn(steps[k], top) : ground(steps[k].at);
            wants[k] = over[k] ? Mathf.Max(high + Lies, Brook.SeaLevel) : steps[k].level;
            most[k] = Mathf.Max(wants[k], high + (over[k] ? PoolMost : Brimful));
        }
        var parts = new List<Brook>();
        var level = new float[n];
        int to = n;
        for (int k = n - 1; k >= 0; k--)
        {
            float held = k + 1 < to ? Mathf.Max(wants[k], level[k + 1]) : wants[k];
            if (held > most[k])
            {
                Keep(k + 1, to);
                (to, held) = (k + 1, wants[k]);
            }
            level[k] = held;
        }
        Keep(0, to);
        parts.Reverse();
        return parts;

        void Keep(int from, int till)
        {
            if ((till - from) * Brook.Every < ShortestLeft) return;
            var some = new BrookStep[till - from];
            Array.Copy(steps, from, some, 0, some.Length);
            var lies = new float[some.Length];
            Array.Copy(level, from, lies, 0, some.Length);
            InSteps(brook.seed + from, some, lies, over, from, top);
            parts.Add(brook.Part(some, from > 0 || brook.fromUnder, till < n || brook.goesUnder));
        }
    }

    static float LiesOn(in BrookStep s, Func<Vector2, float> top)
    {
        var side = new Vector2(-s.way.y, s.way.x) * (s.half * Beside);
        float a = top(s.at), b = top(s.at + side), c = top(s.at - side);
        float most = Mathf.Max(b, c), lies = Mathf.Max(Mathf.Min(a, most), a - Stands);
        return Mathf.Max(a, most) - lies < Uneven ? Mathf.Max(a, most) : lies;
    }

    static void InSteps(int seed, BrookStep[] s, float[] lies, bool[] over, int from, Func<Vector2, float> top)
    {
        float held = float.MaxValue;
        int pool = 0;
        for (int k = 0; k < s.Length; k++)
        {
            bool rock = over[from + k], moved = rock || lies[k] != s[k].level;
            if (!moved)
            {
                if (k > 0 && held > lies[k] + Falls && held < float.MaxValue) Lets(ref s[k - 1], held - lies[k], seed, k);
                held = float.MaxValue;
                continue;
            }
            if (held == float.MaxValue) held = k > 0 ? Mathf.Max(s[k - 1].level, lies[k]) : lies[k];
            float step = Mathf.Lerp(StepLeast, StepMost, RiverNoise.Hash(seed + 21, pool, 1));
            if (held - lies[k] > step)
            {
                if (k > 0) Lets(ref s[k - 1], held - lies[k], seed, k);
                (held, pool) = (lies[k], pool + 1);
            }
            else if (k > 0) s[k - 1].drop = s[k - 1].tongueHalf = 0f;
            s[k].level = held;
            if (rock) s[k].deep = Mathf.Clamp(held - top(s[k].at), Lies, PoolMost);
            s[k].still = 1f - s[k].quick;
        }
    }

    static void Lets(ref BrookStep s, float falls, int seed, int k)
    {
        s.drop = falls;
        s.tongueHalf = s.half * Mathf.Lerp(0.55f, 1f, RiverNoise.Hash(seed + 5, k, 2));
        s.tongueAt = (RiverNoise.Hash(seed + 6, k, 3) * 2f - 1f) * (s.half - s.tongueHalf) * 0.9f;
    }
}
