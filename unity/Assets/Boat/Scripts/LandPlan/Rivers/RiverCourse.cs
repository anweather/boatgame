// A river's course as real ones run (#1756), from a few places it must pass with the water's level there: where it is slack it swings from side to side some nine widths of the valley a turn, a pool in every bend and a riffle at every crossing, so some five or six widths apart; where it is steep it comes down in steps, a pool behind each; each half metre its place, way, level, half width, depth, bend, how quick it runs, the size of its stones. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public struct RiverAsked
{
    public Vector2 at;
    public float level, half, swing, falls;
    public bool sandy;

    public RiverAsked(float east, float north, float level, float half, float swing = 1f, bool sandy = false, float falls = 0f)
    {
        this.falls = falls;
        at = new Vector2(east, north);
        this.level = level;
        this.half = half;
        this.swing = swing;
        this.sandy = sandy;
    }
}

public struct RiverStep
{
    public Vector2 at, way;
    public float level, half, deep, bend, pool, quick, fall, stone, sand, steep;
}

public struct RiverFall
{
    public int lip;
    public Vector2 at, way;
    public float top, foot, half;

    public float High => top - foot;
}

public sealed class RiverCourse
{
    public const float Every = 0.5f, TurnWidths = 9f, StepsFrom = 0.075f, StepsWhole = 0.13f, StepWidths = 2.1f, SwingMost = 1.9f;

    public readonly int seed;
    public readonly string name;
    public bool plain, finely, walled;
    public readonly RiverStep[] steps;
    public readonly List<RiverFall> falls = new();

    public float Length => (steps.Length - 1) * Every;

    public RiverCourse(string name, int seed, IReadOnlyList<RiverAsked> asked)
    {
        this.name = name;
        this.seed = seed;
        var lowered = new List<RiverAsked>(asked);
        float below = 0f;
        for (int k = 0; k < lowered.Count; k++)
        {
            var a = lowered[k];
            a.level += below;
            lowered[k] = a;
            below += a.falls;
        }
        steps = Stepped(Swung(Rounded(lowered)));
        foreach (var a in asked)
            if (a.falls > 0f) Fall(a);
    }

    void Fall(RiverAsked a)
    {
        int lip = 0;
        for (int k = 1; k < steps.Length; k++)
            if ((steps[k].at - a.at).sqrMagnitude < (steps[lip].at - a.at).sqrMagnitude) lip = k;
        float top = steps[lip].level;
        for (int k = lip + 1; k < steps.Length; k++) steps[k].level -= a.falls;
        for (int k = Mathf.Max(lip - 8, 0); k <= lip; k++)
        {
            float near = Mathf.Clamp01(1f - (lip - k) / 8f);
            steps[k].level = Mathf.Lerp(steps[k].level, top + (lip - k) * 0.02f, near);
            steps[k].half = Mathf.Lerp(steps[k].half, a.half * 0.8f, near);
            steps[k].deep = Mathf.Lerp(steps[k].deep, 0.3f, near);
        }
        float foot = steps[Mathf.Min(lip + 8, steps.Length - 1)].level;
        for (int k = lip + 1; k <= Mathf.Min(lip + 8, steps.Length - 1); k++) steps[k].level = foot;
        falls.Add(new RiverFall { lip = lip, at = steps[lip].at, way = steps[lip].way, top = top, foot = foot, half = a.half * 0.8f });
    }

    struct Dot
    {
        public Vector2 at;
        public float level, half, swing, sand;
    }

    static List<Dot> Rounded(IReadOnlyList<RiverAsked> asked)
    {
        var line = new List<Dot>();
        foreach (var a in asked) line.Add(new Dot { at = a.at, level = a.level, half = a.half, swing = a.swing, sand = a.sandy ? 1f : 0f });
        for (int round = 0; round < 3; round++)
        {
            var next = new List<Dot> { line[0] };
            for (int k = 1; k < line.Count; k++)
            {
                if (k > 1) next.Add(Between(line[k - 1], line[k], 0.25f));
                if (k < line.Count - 1) next.Add(Between(line[k - 1], line[k], 0.75f));
            }
            next.Add(line[line.Count - 1]);
            line = next;
        }
        return Even(line, 1f);
    }

    static Dot Between(Dot a, Dot b, float t) => new() { at = Vector2.Lerp(a.at, b.at, t), level = Mathf.Lerp(a.level, b.level, t), half = Mathf.Lerp(a.half, b.half, t), swing = Mathf.Lerp(a.swing, b.swing, t), sand = Mathf.Lerp(a.sand, b.sand, t) };

    static List<Dot> Even(List<Dot> line, float every)
    {
        var to = new List<Dot> { line[0] };
        float left = every;
        for (int k = 1; k < line.Count; k++)
        {
            float length = (line[k].at - line[k - 1].at).magnitude, on = 0f;
            while (length - on >= left)
            {
                on += left;
                to.Add(Between(line[k - 1], line[k], on / length));
                left = every;
            }
            left -= length - on;
        }
        if (left < every * 0.5f) to.Add(line[line.Count - 1]);
        else to[to.Count - 1] = line[line.Count - 1];
        return to;
    }

    static Vector2 Way(List<Dot> line, int k, int reach)
    {
        var d = line[Mathf.Min(k + reach, line.Count - 1)].at - line[Mathf.Max(k - reach, 0)].at;
        return d.normalized;
    }

    List<Dot> Swung(List<Dot> plain)
    {
        var to = new List<Dot>();
        float turns = 0.12f;
        for (int k = 0; k < plain.Count; k++)
        {
            var d = plain[k];
            float drop = (plain[Mathf.Max(k - 6, 0)].level - plain[Mathf.Min(k + 6, plain.Count - 1)].level) / 12f, slack = 1f - RiverNoise.Ease(0.03f, 0.12f, drop);
            float round = TurnWidths * 2f * d.half * (1f + 0.42f * RiverNoise.Along(seed + 1, k / 37f)) * Mathf.Lerp(0.75f, 1f, slack);
            turns += 1f / Mathf.Max(round, 8f);
            float ends = Mathf.Clamp01(k / 14f) * Mathf.Clamp01((plain.Count - 1 - k) / 14f), wide = 2f * d.half * SwingMost * d.swing * Mathf.Lerp(0.35f, 1f, slack) * ends * (1f + 0.5f * RiverNoise.Along(seed + 2, k / 29f));
            var way = Way(plain, k, 4);
            d.at += new Vector2(-way.y, way.x) * (wide * RiverNoise.Wave(turns));
            to.Add(d);
        }
        for (int round = 0; round < 3; round++)
            for (int k = 1; k < to.Count - 1; k++)
            {
                var d = to[k];
                d.at = to[k].at * 0.5f + (to[k - 1].at + to[k + 1].at) * 0.25f;
                to[k] = d;
            }
        return Even(to, Every);
    }

    static float Bend(List<Dot> line, int k, int reach)
    {
        var a = Way(line, Mathf.Max(k - reach, 0), 3);
        var b = Way(line, Mathf.Min(k + reach, line.Count - 1), 3);
        return (a.x * b.y - a.y * b.x) / (2f * reach * Every);
    }

    RiverStep[] Stepped(List<Dot> line)
    {
        int n = line.Count;
        var to = new RiverStep[n];
        var bends = new float[n];
        for (int k = 0; k < n; k++) bends[k] = Mathf.Clamp(Bend(line, k, 5) * line[k].half * 5.2f, -1f, 1f);
        bends = Softened(bends, 6);
        var share = new float[n];
        float along = 0f;
        for (int k = 0; k < n; k++)
        {
            var d = line[k];
            int a = Mathf.Max(k - 9, 0), b = Mathf.Min(k + 9, n - 1);
            float drop = Mathf.Max((line[a].level - line[b].level) / ((b - a) * Every), 0f), stepped = RiverNoise.Ease(StepsFrom, StepsWhole, drop), sharp = Mathf.Abs(bends[k]);
            along += Every / Mathf.Max(2f * d.half * StepWidths * (1f + 0.3f * RiverNoise.Along(seed + 3, k / 17f)), 3f);
            float part = along - (int)along, fall = part > 0.74f ? 1f : 0f, bendPool = RiverNoise.Ease(0.12f, 0.6f, sharp);
            float pool = Mathf.Lerp(bendPool, 1f - RiverNoise.Ease(0.5f, 0.8f, part) * (1f - RiverNoise.Ease(0.92f, 1f, part)), stepped);
            share[k] = Mathf.Lerp(0.1f + 1.9f * (1f - bendPool) * (1f - bendPool), 0.05f + 3.6f * fall, stepped) * Mathf.Max((line[Mathf.Max(k - 2, 0)].level - line[Mathf.Min(k + 2, n - 1)].level) / (4f * Every), 1e-4f);
            to[k] = new RiverStep { at = d.at, way = Way(line, k, 3), half = d.half, bend = bends[k], pool = pool, steep = drop, sand = d.sand, fall = stepped };
        }
        Levels(line, to, share);
        for (int k = 0; k < n; k++)
        {
            ref var s = ref to[k];
            float here = (to[Mathf.Max(k - 1, 0)].level - to[Mathf.Min(k + 1, n - 1)].level) / (2f * Every);
            s.quick = Mathf.Clamp01(here / 0.05f) * 0.35f + Mathf.Clamp01(here / 0.3f) * 0.65f;
            float riffle = (1f - s.pool) * (1f - s.fall);
            s.half *= 1f + 0.22f * riffle - 0.1f * s.pool * (1f - s.fall) + 0.14f * RiverNoise.Along(seed + 4, k / 11f);
            s.deep = Mathf.Lerp(Mathf.Lerp(0.22f, 0.42f + 0.22f * s.half, s.pool), Mathf.Lerp(0.2f, 0.75f, s.pool), s.fall) * Mathf.Lerp(1f, 0.75f, s.sand);
            s.stone = Mathf.Lerp(Mathf.Lerp(0.05f, 0.24f, RiverNoise.Ease(0.004f, 0.05f, s.steep)) * Mathf.Lerp(1.35f, 0.7f, s.pool), 0.62f, s.fall) * (1f - 0.9f * s.sand);
        }
        Smoothed(to);
        for (int k = 0; k < n; k++)
        {
            float spread = RiverMouth.Spread(to[k]);
            to[k].half = Mathf.Max(to[k].half, Mathf.Lerp(to[k].half, Mathf.Min(to[k].half * RiverMouth.Wider, RiverMouth.Widest), spread));
            to[k].deep = Mathf.Lerp(to[k].deep, RiverMouth.Shallow, spread);
        }
        return to;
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

    static void Levels(List<Dot> line, RiverStep[] to, float[] share)
    {
        const int Stretch = 24;
        int n = to.Length;
        for (int from = 0; from < n - 1; from += Stretch)
        {
            int till = Mathf.Min(from + Stretch, n - 1);
            float whole = 0f, on = 0f;
            for (int k = from; k < till; k++) whole += share[k];
            for (int k = from; k <= till; k++)
            {
                to[k].level = Mathf.Lerp(line[from].level, line[till].level, whole > 0f ? on / whole : (k - from) / (float)(till - from));
                if (k < till) on += share[k];
            }
        }
    }

    static void Smoothed(RiverStep[] to)
    {
        var half = new float[to.Length];
        var deep = new float[to.Length];
        for (int k = 0; k < to.Length; k++) (half[k], deep[k]) = (to[k].half, to[k].deep);
        half = Softened(half, 3);
        deep = Softened(deep, 1);
        for (int k = 0; k < to.Length; k++) (to[k].half, to[k].deep) = (half[k], deep[k]);
    }

    public RiverStep At(float s)
    {
        float f = Mathf.Clamp(s / Every, 0f, steps.Length - 1.001f);
        int k = (int)f;
        float t = f - k;
        RiverStep a = steps[k], b = steps[k + 1];
        return new RiverStep
        {
            at = Vector2.Lerp(a.at, b.at, t), way = Vector2.Lerp(a.way, b.way, t).normalized, level = Mathf.Lerp(a.level, b.level, t), half = Mathf.Lerp(a.half, b.half, t), deep = Mathf.Lerp(a.deep, b.deep, t), bend = Mathf.Lerp(a.bend, b.bend, t),
            pool = Mathf.Lerp(a.pool, b.pool, t), quick = Mathf.Lerp(a.quick, b.quick, t), fall = Mathf.Lerp(a.fall, b.fall, t), stone = Mathf.Lerp(a.stone, b.stone, t), sand = Mathf.Lerp(a.sand, b.sand, t), steep = Mathf.Lerp(a.steep, b.steep, t),
        };
    }
}
