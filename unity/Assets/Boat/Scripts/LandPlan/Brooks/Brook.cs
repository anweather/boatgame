// A brook on a hillside (#1819): from the line it runs along (BrookLines) every quarter metre its place, way, level, half its width, depth, and how it runs there. Its width is what drains into it, half a metre at the top and two at most. Where the ground falls it comes down by small steps, each with its pool, where it lies easy it runs evenly; its water never climbs, and lies a hand to a knee under its banks. Where it would have to be cut deeper than that, or runs along a place with lower ground beside it, it goes under stones and comes out below: that is two brooks. Plain sums, the same on every machine.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct BrookStep
{
    public Vector2 at, way;
    public float level, half, deep, quick, still, churn, sand, drop, tongueAt, tongueHalf;
    public bool crossed;
}

public sealed class Brook
{
    public const float Every = 0.25f, Narrowest = 0.5f, Widest = 1.55f, WholeArea = 160000f, DeepestCut = 0.95f, LeastLong = 30f, LeastToTheSea = 14f, Bridged = 12f, Perched = 0.22f, Steeply = 0.9f, ToASide = 3.5f, EasySlope = 0.03f, SeaLevel = 0.03f, Spreads = 3.4f, Sheet = 0.05f;

    const int ByALake = 3;

    public readonly int seed;
    public readonly BrookStep[] steps;
    public readonly bool fromUnder, goesUnder;

    public float Length => (steps.Length - 1) * Every;

    Brook(int seed, BrookStep[] steps, bool fromUnder, bool goesUnder) => (this.seed, this.steps, this.fromUnder, this.goesUnder) = (seed, steps, fromUnder, goesUnder);

    internal Brook Part(BrookStep[] steps, bool fromUnder, bool goesUnder) => new(seed, steps, fromUnder, goesUnder);

    public static float WideFor(float area) => Mathf.Lerp(Narrowest, Widest, Mathf.Sqrt(Mathf.Clamp01((area - BrookLines.LeastArea) / WholeArea)));

    public sealed class Land
    {
        public Func<Vector2, float> ground, sand;
        public Func<Vector2, bool> way, shut, lake;
    }

    public static List<Brook> Of(int seed, List<BrookDot> line, Land land)
    {
        var steps = Stationed(seed, line, land);
        var ground = new float[steps.Length];
        for (int k = 0; k < steps.Length; k++) ground[k] = land.ground(steps[k].at);
        ground = Softened(ground, 5);
        var level = new float[steps.Length];
        var open = new bool[steps.Length];
        float held = float.MaxValue;
        for (int k = 0; k < steps.Length; k++)
        {
            float cut = Mathf.Lerp(0.12f + 0.2f * steps[k].half, Sheet, steps[k].sand), wants = Mathf.Max(ground[k] - cut, SeaLevel);
            held = Mathf.Min(held, wants);
            open[k] = ground[k] - held < DeepestCut && !land.shut(steps[k].at) && !IsPerched(steps, ground, k, land);
            if (!open[k]) held = Mathf.Min(wants, held + 0.02f);
            level[k] = held;
        }
        return Parted(seed, steps, level, Joined(Lasting(open), steps, land), steps.Length > 0 && ground[^1] > BrookFlow.Sea * 0.25f, k => k >= 0 && k < steps.Length && land.lake != null && land.lake(steps[k].at));
    }

    static BrookStep[] Stationed(int seed, List<BrookDot> line, Land land)
    {
        int parts = Mathf.RoundToInt(BrookLines.Every / Every);
        var dots = new List<BrookDot>();
        for (int k = 0; k + 1 < line.Count; k++)
            for (int p = 0; p < parts; p++) dots.Add(new BrookDot { at = Vector2.Lerp(line[k].at, line[k + 1].at, p / (float)parts), area = Mathf.Lerp(line[k].area, line[k + 1].area, p / (float)parts) });
        var steps = new BrookStep[dots.Count];
        for (int k = 0; k < steps.Length; k++)
        {
            float half = WideFor(dots[k].area) * 0.5f, along = k * Every, ends = Mathf.Clamp01(along / 3f) * Mathf.Clamp01((steps.Length - 1 - k) * Every / 3f);
            var way = (dots[Mathf.Min(k + 6, dots.Count - 1)].at - dots[Mathf.Max(k - 6, 0)].at).normalized;
            float swing = ends * (0.32f + 0.2f * half) * (RiverNoise.Along(seed + 1, along / (2.3f + 2f * half)) + 0.25f * RiverNoise.Along(seed + 2, along / 1.3f));
            steps[k] = new BrookStep { at = dots[k].at + new Vector2(-way.y, way.x) * swing, half = half * (1f + 0.26f * RiverNoise.Along(seed + 3, along / 1.7f) + 0.12f * RiverNoise.Along(seed + 7, along / 0.6f)) };
        }
        Rounded(steps, 10, false);
        for (int k = 0; k < steps.Length; k++) steps[k].sand = land.sand(steps[k].at);
        if (Array.Exists(steps, s => s.sand > 0f)) Rounded(steps, 160, true);
        for (int k = 0; k < steps.Length; k++)
        {
            steps[k].way = (steps[Mathf.Min(k + 4, steps.Length - 1)].at - steps[Mathf.Max(k - 4, 0)].at).normalized;
            steps[k].crossed = land.way(steps[k].at);
        }
        return steps;
    }

    static void Rounded(BrookStep[] steps, int rounds, bool onSand)
    {
        for (int round = 0; round < rounds; round++)
        {
            var before = steps.Length > 0 ? steps[0].at : default;
            for (int k = 1; k < steps.Length - 1; k++)
            {
                var here = steps[k].at;
                float by = onSand ? 0.5f * steps[k].sand : 0.5f;
                steps[k].at = here * (1f - by) + (before + steps[k + 1].at) * (0.5f * by);
                before = here;
            }
        }
    }

    static float[] Softened(float[] v, int reach)
    {
        var to = new float[v.Length];
        for (int k = 0; k < v.Length; k++)
        {
            float sum = 0f;
            for (int o = -reach; o <= reach; o++) sum += v[Mathf.Clamp(k + o, 0, v.Length - 1)];
            to[k] = sum / (2 * reach + 1);
        }
        return to;
    }

    static bool IsPerched(BrookStep[] steps, float[] ground, int k, Land land)
    {
        var side = new Vector2(-steps[k].way.y, steps[k].way.x) * ToASide;
        float slope = Mathf.Max(ground[Mathf.Max(k - 8, 0)] - ground[Mathf.Min(k + 8, ground.Length - 1)], 0f) / (16 * Every);
        return Mathf.Min(land.ground(steps[k].at + side), land.ground(steps[k].at - side)) < ground[k] - Perched - Steeply * slope && ground[k] > 1.2f;
    }

    static bool[] Lasting(bool[] open)
    {
        const int Window = 24;
        var to = new bool[open.Length];
        int on = 0;
        for (int k = 0; k < open.Length + Window; k++)
        {
            if (k < open.Length && open[k]) on++;
            if (k - 2 * Window - 1 >= 0 && open[k - 2 * Window - 1]) on--;
            int at = k - Window;
            if (at < 0) continue;
            int from = Mathf.Max(at - Window, 0), till = Mathf.Min(at + Window, open.Length - 1);
            to[at] = on * 3 >= (till - from + 1) * 2;
        }
        return to;
    }

    static bool[] Joined(bool[] open, BrookStep[] steps, Land land)
    {
        for (int from = 1; from < open.Length;)
        {
            if (open[from])
            {
                from++;
                continue;
            }
            int to = from;
            bool shut = !open[from - 1];
            for (; to < open.Length && !open[to]; to++) shut |= land.shut(steps[to].at);
            bool joins = !shut && to < open.Length && (to - from) * Every <= Bridged;
            for (int k = from; joins && k < to; k++) open[k] = true;
            from = to;
        }
        return open;
    }

    static List<Brook> Parted(int seed, BrookStep[] steps, float[] level, bool[] open, bool dry, Func<int, bool> lake)
    {
        var all = new List<Brook>();
        for (int from = 0; from < steps.Length;)
        {
            if (!open[from])
            {
                from++;
                continue;
            }
            int to = from;
            while (to < steps.Length && open[to]) to++;
            bool ends = to == steps.Length && !dry && level[from] > 0.3f, given = lake(from - ByALake), gives = lake(to + ByALake);
            if ((to - from) * Every >= (ends || given || gives ? LeastToTheSea : LeastLong)) all.Add(Made(seed + from * 7, steps, level, from, to, dry, given, gives));
            from = to;
        }
        return all;
    }

    static Brook Made(int seed, BrookStep[] whole, float[] level, int from, int to, bool dry, bool given, bool gives)
    {
        var s = new BrookStep[to - from];
        Array.Copy(whole, from, s, 0, s.Length);
        var wants = new float[s.Length];
        Array.Copy(level, from, wants, 0, s.Length);
        bool goesUnder = !gives && (to < whole.Length || dry);
        Stepped(seed, s, wants);
        for (int k = 0; k < s.Length; k++)
        {
            float begins = given ? 1f : Mathf.Clamp01(k * Every / 2.5f), ends = goesUnder ? Mathf.Clamp01((s.Length - 1 - k) * Every / 1.5f) : 1f;
            s[k].half *= Mathf.Lerp(0.35f, 1f, begins * ends);
            s[k].half *= Mathf.Lerp(1f, Spreads, s[k].sand);
            s[k].deep = Mathf.Lerp(s[k].deep, Sheet * 1.4f, s[k].sand);
            s[k].quick *= 1f - 0.72f * s[k].sand;
            s[k].still *= 1f - 0.7f * s[k].sand;
        }
        return new Brook(seed, s, !given, goesUnder);
    }

    static void Stepped(int seed, BrookStep[] s, float[] wants)
    {
        float held = wants[0];
        for (int k = 0, n = 0; k < s.Length; n++)
        {
            float wide = 2f * s[k].half, slope = (wants[k] - wants[Mathf.Min(k + 10, s.Length - 1)]) / (10 * Every), pick = RiverNoise.Hash(seed + 4, n, 1);
            bool even = slope < EasySlope || s[k].crossed || s[k].sand > 0.4f;
            float falls = Mathf.Lerp(0.09f, 0.55f, pick * pick) * Mathf.Clamp(wide, 0.7f, 1.3f), longs = even ? 2f : Mathf.Clamp(falls / slope, Mathf.Max(0.75f, 1.1f * wide), 2f + 3f * wide);
            int till = Mathf.Min(k + Mathf.Max(Mathf.RoundToInt(longs / Every), 3), s.Length), many = till - k;
            if (even) held = Even(seed, s, wants, k, till, held);
            else
            {
                float lies = Mathf.Min(held, wants[Mathf.Min(k + many * 3 / 4, s.Length - 1)]);
                if (k > 0) Lets(ref s[k - 1], held - lies, RiverNoise.Hash(seed + 5, n, 2), RiverNoise.Hash(seed + 6, n, 3));
                if (k > 1) (s[k - 2].tongueAt, s[k - 2].tongueHalf) = (s[k - 1].tongueAt, s[k - 1].tongueHalf * 1.25f);
                Pool(s, k, till, lies);
                held = lies;
            }
            k = till;
        }
    }

    static float Even(int seed, BrookStep[] s, float[] wants, int from, int to, float held)
    {
        for (int k = from; k < to; k++)
        {
            float next = Mathf.Min(held, wants[k]), falls = (held - next) / Every;
            held = next;
            float riffle = Mathf.Max(RiverNoise.Ease(-0.2f, 0.45f, RiverNoise.Along(seed + 8, k * Every / (1.5f + 2.4f * s[k].half))), s[k].sand), slack = 1f - riffle;
            (s[k].level, s[k].deep, s[k].quick) = (held, Mathf.Lerp(0.08f, Mathf.Min(0.2f + 0.24f * s[k].half, 0.42f), slack), Mathf.Clamp01(Mathf.Lerp(0.3f, 0.05f, slack) + falls * 2f));
            s[k].still = 1f - s[k].quick;
            s[k].half *= Mathf.Lerp(0.86f, 1.14f, slack);
            if (falls * Every > 0.06f && k > 0) s[k - 1].drop = falls * Every;
        }
        return held;
    }

    static void Lets(ref BrookStep s, float falls, float pick, float aside)
    {
        s.drop = falls;
        s.tongueHalf = s.half * Mathf.Lerp(0.45f, 1f, pick);
        s.tongueAt = (aside * 2f - 1f) * (s.half - s.tongueHalf) * 0.9f;
    }

    static void Pool(BrookStep[] s, int from, int to, float lies)
    {
        int many = to - from;
        for (int k = from; k < to; k++)
        {
            float t = (k - from + 0.5f) / many, lip = RiverNoise.Ease(0.72f, 1f, t), swells = 4f * t * (1f - t);
            float most = Mathf.Min(0.14f + 0.3f * s[k].half + 0.05f * many * Every, 0.45f);
            s[k].level = lies;
            s[k].deep = Mathf.Lerp(most * RiverNoise.Ease(-0.15f, 0.25f, t), 0.06f, lip);
            s[k].quick = Mathf.Max(0.75f * lip, 0.35f * (1f - RiverNoise.Ease(0f, 0.3f, t)));
            s[k].still = 1f - s[k].quick;
            s[k].churn = 1f - RiverNoise.Ease(0f, 0.55f / (many * Every) + 0.1f, t);
            s[k].half *= Mathf.Lerp(0.85f, 1.25f, swells) * Mathf.Lerp(1f, 0.68f, lip);
        }
    }
}
