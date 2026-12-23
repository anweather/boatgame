using System;
using System.Collections.Generic;
using UnityEngine;

// A stretch of a stream whose fall is gathered into steps (experiment #1151, -stepped-streams), as numbers from its line, its water's level today and the seed: walked down from its head, the water keeps today's level at each drop's lip, falls 0.5 to 1.5 m there (more where the valley is steeper) and lies nearly level (1 in 100 at most) to the next lip, so it is never higher than today's and never rises, and it is kept under a low bank; where the valley is too steep to hold a run as long as the water is wide (over about 30 in 100) it stays the cascade it was. Each point along it holds the water's level, half its width, its depth, its speed (one flow through each section, faster as it falls), how white it is and how far a streak carried at EvenSpeed would have come (travel), by which the ribbon's shader moves the water; Bed is the ground round it: dug under the water and back to its banks, and raised to a low sill beside it where today's ground lies lower.
public sealed class SteppedStream
{
    public const float DropLeast = 0.5f, DropMost = 1.5f, RunGentlest = 0.002f, RunSteepest = 0.01f, RunLeast = 4f, FaceLong = 0.5f, FromTheHead = 3f;
    public const float GentleValley = 0.03f, SteepValley = 0.12f, SeedShare = 0.3f, LookDown = 10f;
    public const float RunHalf = 2.3f, LipHalf = 1.5f, EvenHalf = 1.9f, RunDeep = 0.5f, LipDeep = 0.22f, Plunge = 0.35f, Opens = 2f, Narrows = 2.5f;
    public const float Flow = 1.2f, EvenSpeed = 1.6f, EvenFall = 0.16f, SlowestEven = 0.6f, FastestEven = 4.5f, Gravity = 9.81f;
    public const float FoamShare = 0.6f, StillShare = 0.5f, Freeboard = 0.05f, LoweredMost = 0.5f, BankSlope = 1.2f, Undercut = 0.35f, BankHolds = 0.3f, DugWithin = 5f, SlantMost = 0.35f;
    public const float Sill = 0.08f, SillWide = 0.5f, SillFalls = 0.8f;
    public const float March = 0.25f, RunEvery = 1.5f, BeforeTheLip = 0.3f, Whitens = 1.2f;
    const int Salt = 1151, MostDrops = 4096;

    public struct Point
    {
        public Vector2 at, side;
        public float along, level, half, deep, speed, white, travel, slant;
        public bool stepped;
    }

    public struct Drop
    {
        public float lip, foot, height, lipLevel, slant;
    }

    public struct Run
    {
        public float from, to, slope, wide;
        public float Long => to - from;
    }

    public readonly List<Point> points = new();
    public readonly List<Drop> drops = new();
    public readonly List<Run> runs = new();
    public float From => lineAlong[0];
    public float To => lineAlong[^1];
    public bool Any => drops.Count > 0;

    readonly List<Vector2> line = new();
    readonly List<float> lineAlong = new(), lineLevel = new();
    readonly float stepsFrom, stepsTo;
    readonly int seed;
    Vector2 low, high;
    float[] highest;

    public SteppedStream(IReadOnlyList<Vector2> at, Func<int, float> level, int first, int last, float alongFirst, float stepsFrom, float stepsTo, Func<Vector2, float> ground, Func<float, float, float> white, int seed)
    {
        this.seed = seed;
        float along = alongFirst;
        low = high = at[first];
        for (int k = first; k <= last; k++)
        {
            if (k > first) along += (at[k] - at[k - 1]).magnitude;
            line.Add(at[k]);
            lineAlong.Add(along);
            lineLevel.Add(level(k));
            low = Vector2.Min(low, at[k]);
            high = Vector2.Max(high, at[k]);
        }
        low -= new Vector2(DugWithin, DugWithin);
        high += new Vector2(DugWithin, DugWithin);
        this.stepsFrom = Mathf.Max(stepsFrom, alongFirst + FromTheHead);
        this.stepsTo = Mathf.Min(stepsTo, along);
        if (this.stepsTo - this.stepsFrom > RunLeast)
        {
            Hold(ground);
            Gather();
        }
        Lay(white);
    }

    static int Before(IReadOnlyList<float> all, float s)
    {
        int lo = 0, hi = all.Count - 2;
        while (lo < hi)
        {
            int m = (lo + hi + 1) / 2;
            if (all[m] <= s) lo = m;
            else hi = m - 1;
        }
        return lo;
    }

    float Share(int k, float s) => Mathf.Clamp01((s - lineAlong[k]) / Mathf.Max(lineAlong[k + 1] - lineAlong[k], 1e-4f));

    public float Today(float s)
    {
        int k = Before(lineAlong, s);
        return Mathf.Lerp(lineLevel[k], lineLevel[k + 1], Share(k, s));
    }

    public float TodaysFall(float s)
    {
        int k = Before(lineAlong, s);
        return Mathf.Max(0f, lineLevel[k] - lineLevel[k + 1]) / Mathf.Max(lineAlong[k + 1] - lineAlong[k], 1e-4f);
    }

    public Vector2 At(float s)
    {
        int k = Before(lineAlong, s);
        return Vector2.Lerp(line[k], line[k + 1], Share(k, s));
    }

    public Vector2 Side(float s)
    {
        int k = Before(lineAlong, s);
        var d = Vector2.Lerp(Down(k), Down(k + 1), Share(k, s)).normalized;
        return new Vector2(-d.y, d.x);
    }

    Vector2 Down(int k) => (line[Mathf.Min(k + 1, line.Count - 1)] - line[Mathf.Max(k - 1, 0)]).normalized;

    void Hold(Func<Vector2, float> ground)
    {
        int n = Mathf.CeilToInt((stepsTo - stepsFrom) / March) + 1;
        highest = new float[n];
        float before = Today(stepsFrom), under = 0f;
        for (int i = 0; i < n; i++)
        {
            float s = Mathf.Min(stepsFrom + i * March, stepsTo), today = Today(s);
            if (i % 4 == 0)
            {
                var at = At(s);
                var side = Side(s);
                float bank = float.MaxValue;
                for (int c = -1; c <= 1; c += 2)
                    for (float q = RunHalf + 0.3f; q < RunHalf + 1.4f; q += 1f) bank = Mathf.Min(bank, ground(at + side * (c * q)));
                under = Mathf.Clamp(bank - Freeboard - today, -LoweredMost, 0f);
            }
            before = Mathf.Min(before, i == 0 ? today : today + under);
            highest[i] = before;
        }
    }

    float Highest(float s)
    {
        float f = Mathf.Clamp((s - stepsFrom) / March, 0f, highest.Length - 1);
        int i = Mathf.Min((int)f, highest.Length - 2);
        return Mathf.Lerp(highest[i], highest[i + 1], f - i);
    }

    float HeightOf(int i, float lip)
    {
        float ahead = Mathf.Min(LookDown, stepsTo - lip);
        float valley = ahead > 1f ? (Highest(lip) - Highest(lip + ahead)) / ahead : 0f;
        float steep = Mathf.Clamp01((valley - GentleValley) / (SteepValley - GentleValley));
        return Mathf.Lerp(DropLeast, DropMost, (1f - SeedShare) * steep + SeedShare * Seeded.Unit(seed, i, Salt));
    }

    float SlopeOf(int i) => Mathf.Lerp(RunGentlest, RunSteepest, Seeded.Unit(seed, i, Salt + 1));

    float Gentled(float foot, float to, float slope)
    {
        float end = Highest(to);
        for (float s = foot; s < to - March * 0.5f; s += March) slope = Mathf.Min(slope, (Highest(s) - end) / (to - s));
        return Mathf.Max(slope, 0f);
    }

    float FallTo(float lip, float to, float slope, float foot) => Highest(lip) - Highest(to) - Gentled(foot, to, slope) * Mathf.Max(0f, to - foot);

    float NextLip(float lip, float height, float slope)
    {
        float foot = lip + height * FaceLong, next = foot;
        while (next < stepsTo && FallTo(lip, next, slope, foot) < height) next += March;
        float before = Mathf.Max(next - March, foot);
        for (int i = 0; i < 8; i++)
        {
            float middle = (before + next) * 0.5f;
            if (FallTo(lip, middle, slope, foot) < height) before = middle;
            else next = middle;
        }
        return next;
    }

    void Gather()
    {
        float lip = stepsFrom;
        for (int i = 0; i < MostDrops; i++)
        {
            float height = HeightOf(i, lip), slope = SlopeOf(i), foot = lip + height * FaceLong, next = NextLip(lip, height, slope);
            if (next >= stepsTo)
            {
                Finish(lip, slope);
                return;
            }
            if (next - foot >= RunLeast) Add(lip, height, next, slope);
            lip = next;
        }
    }

    void Add(float lip, float height, float next, float slope)
    {
        float foot = lip + height * FaceLong, level = Highest(lip), lies = Gentled(foot, next, slope);
        int i = drops.Count;
        drops.Add(new Drop { lip = lip, foot = foot, height = level - Highest(next) - lies * (next - foot), lipLevel = level, slant = Mathf.Lerp(-SlantMost, SlantMost, Seeded.Unit(seed, i, Salt + 3)) });
        runs.Add(new Run { from = foot, to = next, slope = lies, wide = RunHalf * Mathf.Lerp(0.9f, 1.15f, Seeded.Unit(seed, i, Salt + 2)) });
    }

    void Finish(float lip, float slope)
    {
        float left = FallTo(lip, stepsTo, slope, lip + DropLeast * FaceLong);
        if (left >= DropLeast + 0.02f && stepsTo - lip - left * FaceLong >= RunLeast)
        {
            Add(lip, left, stepsTo, slope);
            return;
        }
        int i = drops.Count - 1;
        if (i < 0 || runs[i].to < lip - 1e-3f) return;
        float from = drops[i].lip, spare = Mathf.Max(0f, Highest(from) - Highest(stepsTo) - drops[i].height);
        slope = Mathf.Min(slope, spare / Mathf.Max(stepsTo - drops[i].foot, 1e-3f));
        float whole = FallTo(from, stepsTo, slope, drops[i].foot);
        drops.RemoveAt(i);
        runs.RemoveAt(i);
        if (whole <= DropMost)
        {
            Add(from, whole, stepsTo, slope);
            return;
        }
        float half = whole * 0.5f, middle = Mathf.Min(NextLip(from, half, slope), stepsTo - half * FaceLong - RunLeast);
        if (middle - from - half * FaceLong < RunLeast)
        {
            Add(from, DropMost, NextLip(from, DropMost, slope), slope);
            return;
        }
        Add(from, half, middle, slope);
        Add(middle, half, stepsTo, slope);
    }

    static float Smooth(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    static float Section(float half, float deep) => 4f / 3f * half * deep;

    public static float LipSpeed => Flow / Section(LipHalf, LipDeep);

    public static float FallenSpeed(float fallen) => Mathf.Sqrt(LipSpeed * LipSpeed + 2f * Gravity * fallen);

    public static float EvenSpeedOf(float fall) => Mathf.Clamp(EvenSpeed * Mathf.Pow(Mathf.Max(fall, 1e-4f) / EvenFall, 0.375f), SlowestEven, FastestEven);

    void Lay(Func<float, float, float> white)
    {
        float at = From;
        for (int i = 0; i < drops.Count; i++)
        {
            if (drops[i].lip > at + 1e-3f) LayEven(at, drops[i].lip, false, white);
            bool falls = i + 1 < drops.Count && drops[i + 1].lip < runs[i].to + 1e-3f;
            LayDrop(drops[i]);
            LayRun(drops[i], runs[i], falls, falls ? drops[i + 1].slant : 0f);
            at = runs[i].to;
        }
        if (at < To - 1e-3f) LayEven(at, To, true, white);
    }

    void Put(float s, float level, float half, float deep, float speed, float white, float slant, bool stepped)
    {
        float travel = 0f;
        if (points.Count > 0)
        {
            var before = points[^1];
            level = Mathf.Min(level, before.level);
            travel = before.travel + EvenSpeed * (s - before.along) * 0.5f * (1f / speed + 1f / before.speed);
        }
        points.Add(new Point { at = At(s), side = Side(s), along = s, level = level, half = half, deep = deep, speed = speed, white = white, travel = travel, slant = slant, stepped = stepped });
    }

    void LayEven(float from, float to, bool last, Func<float, float, float> white)
    {
        void PutToday(float s, float painted)
        {
            float fall = TodaysFall(Mathf.Min(s, To - 1e-3f));
            Put(s, Today(s), EvenHalf, LipDeep, EvenSpeedOf(fall), painted * white(fall * 4f, 4f), 0f, false);
        }
        bool afterARun = points.Count > 0 && to - from > 2f * Whitens;
        PutToday(from, afterARun ? 0f : 1f);
        if (afterARun) PutToday(from + Whitens, 1f);
        float reached = (afterARun ? from + Whitens : from) + BeforeTheLip;
        foreach (float s in lineAlong)
            if (s > reached && s < to - BeforeTheLip) PutToday(s, 1f);
        if (last) PutToday(to, 1f);
    }

    void LayDrop(Drop drop)
    {
        Put(drop.lip, drop.lipLevel, LipHalf, LipDeep, LipSpeed, 0f, drop.slant, true);
        for (int f = 1; f <= 4; f++)
        {
            float t = f / 4f, fallen = drop.height * t * t;
            Put(Mathf.Lerp(drop.lip, drop.foot, t), drop.lipLevel - fallen, LipHalf, Mathf.Lerp(LipDeep, RunDeep + Plunge * drop.height, t), FallenSpeed(fallen), Smooth(t / 0.4f), drop.slant, true);
        }
    }

    void LayRun(Drop drop, Run run, bool falls, float nextSlant)
    {
        float struck = FallenSpeed(drop.height), end = Highest(run.to);
        foreach (float s in Along(run))
        {
            float down = s - run.from, left = run.to - s, near = falls ? Smooth(left / Narrows) : 1f;
            float open = falls ? run.wide : Mathf.Lerp(EvenHalf, run.wide, Smooth(left / Narrows));
            float half = Mathf.Lerp(LipHalf, open, Mathf.Min(Smooth(down / Opens), near)), lies = Mathf.Lerp(LipDeep, RunDeep, near), still = Flow / Section(half, lies);
            Put(s, end + run.slope * left, half, lies + Plunge * drop.height * Mathf.Exp(-down / Opens) * near, still + (struck - still) * Mathf.Exp(-down / (StillShare * drop.height)), Mathf.Exp(-down / (FoamShare * drop.height)), drop.slant * (1f - Smooth(down / Narrows)) + nextSlant * (1f - Smooth(left / Narrows)), true);
        }
    }

    static readonly float[] AfterTheFoot = { 0.35f, 0.8f, 1.4f, 2.1f };

    static IEnumerable<float> Along(Run run)
    {
        float s = run.from, end = run.to - BeforeTheLip;
        foreach (float d in AfterTheFoot)
            if (run.from + d < end - BeforeTheLip) yield return s = run.from + d;
        int parts = Mathf.Max(1, Mathf.CeilToInt((end - s) / RunEvery));
        float from = s;
        for (int i = 1; i <= parts; i++) yield return from + (end - from) * i / parts;
    }

    int Before(float s, out float t)
    {
        int lo = 0, hi = points.Count - 2;
        while (lo < hi)
        {
            int m = (lo + hi + 1) / 2;
            if (points[m].along <= s) lo = m;
            else hi = m - 1;
        }
        t = Mathf.Clamp01((s - points[lo].along) / Mathf.Max(points[lo + 1].along - points[lo].along, 1e-4f));
        return lo;
    }

    public float LevelAt(float s)
    {
        int k = Before(s, out float t);
        return Mathf.Lerp(points[k].level, points[k + 1].level, t);
    }

    public Point Here(float s)
    {
        int k = Before(s, out float t);
        var a = points[k];
        var b = points[k + 1];
        return new Point
        {
            at = Vector2.Lerp(a.at, b.at, t), side = Vector2.Lerp(a.side, b.side, t).normalized, along = s, level = Mathf.Lerp(a.level, b.level, t), half = Mathf.Lerp(a.half, b.half, t),
            deep = Mathf.Lerp(a.deep, b.deep, t), speed = Mathf.Lerp(a.speed, b.speed, t), white = Mathf.Lerp(a.white, b.white, t), travel = Mathf.Lerp(a.travel, b.travel, t), slant = Mathf.Lerp(a.slant, b.slant, t), stepped = a.stepped && b.stepped,
        };
    }

    public bool Near(Vector2 xz) => xz.x >= low.x && xz.y >= low.y && xz.x <= high.x && xz.y <= high.y;

    public float Nearest(Vector2 xz, out float across)
    {
        float best = float.MaxValue, s = From, sign = 1f;
        for (int k = 0; k + 1 < line.Count; k++)
        {
            var ab = line[k + 1] - line[k];
            float t = Mathf.Clamp01(Vector2.Dot(xz - line[k], ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            var off = xz - (line[k] + ab * t);
            if (off.sqrMagnitude >= best) continue;
            best = off.sqrMagnitude;
            s = Mathf.Lerp(lineAlong[k], lineAlong[k + 1], t);
            sign = off.y * ab.x - off.x * ab.y < 0f ? -1f : 1f;
        }
        across = sign * Mathf.Sqrt(best);
        return s;
    }

    float Row(Vector2 xz, out float across)
    {
        float s = Nearest(xz, out across);
        return Mathf.Clamp(s - Here(s).slant * across, From, To);
    }

    public bool InTheWater(Vector2 xz, bool steppedOnly)
    {
        var here = Here(Row(xz, out float across));
        return Mathf.Abs(across) <= here.half && (here.stepped || !steppedOnly);
    }

    float TodayAsDrawn(float s, Func<Vector2, float> drawn)
    {
        int k = Before(lineAlong, s);
        float Shown(int v) => Mathf.Max(lineLevel[v], drawn(line[v]) + FallsShape.OverGround);
        return Mathf.Lerp(Shown(k), Shown(k + 1), Share(k, s));
    }

    public Vector3 Settles(Vector2 xz, Func<Vector2, float> drawnToday)
    {
        float s = Row(xz, out _);
        var here = Here(s);
        if (!here.stepped) return Vector3.zero;
        float today = TodayAsDrawn(s, drawnToday);
        var by = new Vector3(0f, here.level - today, 0f);
        foreach (var drop in drops)
        {
            if (s <= drop.lip - BeforeTheLip || s >= drop.foot) continue;
            var way = At(drop.lip - BeforeTheLip) - At(s);
            by = new Vector3(way.x, LevelAt(drop.lip - BeforeTheLip) - today, way.y);
        }
        return by;
    }

    public float Bed(Vector2 xz, float ground)
    {
        if (!Any || !Near(xz)) return ground;
        float s = Row(xz, out float across), q = Mathf.Abs(across);
        if (q > DugWithin || s < drops[0].lip - BankHolds || s > runs[^1].to) return ground;
        var here = Here(s);
        if (!here.stepped)
        {
            int next = drops.FindIndex(d => d.lip >= s && d.lip - s < BankHolds);
            if (next < 0) return ground;
            here = Here(drops[next].lip);
            if (q < here.half) return ground;
            s = drops[next].lip;
        }
        if (q < here.half) return Mathf.Min(ground, LevelAt(Mathf.Min(s + Undercut, runs[^1].to)) - here.deep * (1f - q * q / (here.half * here.half)));
        float held = LevelAt(Mathf.Max(s - BankHolds, From)), beside = q - here.half;
        return Mathf.Max(Mathf.Min(ground, held + beside * BankSlope), held + Sill - Mathf.Max(0f, beside - SillWide) * SillFalls);
    }
}
