using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// An island's streams with their beds in steps (experiment #1151, off by default; -stepped-streams turns it on): which stretches step (the forest island's below its falls, clear of the cut rock round the pool; the home island's wherever a valley can hold a level run; none on the beach), the areas drawn finely for them and the ground cut there, the height a thing standing in them takes, and their water's ribbon, as wide at each point as the stream is there and carrying its speed as the way a streak has come. Off, the areas, the ground and the ribbon handed back are the ones handed in.
public static class SteppedStreams
{
    public const string Flag = "-stepped-streams";
    public const float Shore = IslandRocks.BeachTop, FromThePool = 13f, AreaLong = 9f, OverTheBank = 0.2f, EdgeSoft = 0.35f, FilledIn = 2.5f;

    public static bool On = CommandLine.Has(Flag);

    static readonly ConditionalWeakTable<IslandPlan, List<SteppedStream>> laid = new();

    public static IReadOnlyList<SteppedStream> Of(IslandPlan plan) => laid.GetValue(plan, Lay);

    static List<SteppedStream> Lay(IslandPlan plan)
    {
        var all = new List<SteppedStream>();
        if (plan.tall != null)
        {
            var t = plan.tall;
            Stretches(all, plan, t.stream, k => t.streamLevel[k], k => FallsShape.Runs(t, k), (at, level) => level <= t.poolLevel && (at - t.Pool).magnitude > FromThePool, (drop, _) => Mathf.Clamp01(drop / 4f * 6f));
        }
        else if (plan.Grown != null)
        {
            var g = plan.Grown;
            var pool = GrownPool(g, out int lip);
            foreach (var s in g.streams)
                Stretches(all, plan, s.at, k => s.bed[k] + FallsShape.GrownWater, k => k + 1 < s.at.Count && (s != g.falls || k != lip && Clear(s.at[k], pool) && Clear(s.at[k + 1], pool)), (_, __) => true, FallsShape.GrownWhite);
        }
        return all;
    }

    static bool Clear(Vector2 at, Vector2 pool) => (at - pool).magnitude > FallsShape.GrownPool;

    static Vector2 GrownPool(GrownHome g, out int lip)
    {
        lip = -1;
        if (g.falls == null) return Vector2.zero;
        lip = Mathf.Clamp(g.fallsLip, 0, g.falls.at.Count - 2);
        var from = g.falls.at[lip];
        float seconds = Mathf.Sqrt(2f * Mathf.Max(g.falls.bed[lip] - g.falls.bed[lip + 1], 0.5f) / FallsShape.Gravity);
        return from + (g.falls.at[lip + 1] - from).normalized * (FallsShape.LipSpeed * seconds);
    }

    static void Stretches(List<SteppedStream> into, IslandPlan plan, List<Vector2> at, Func<int, float> level, Func<int, bool> runs, Func<Vector2, float, bool> may, Func<float, float, float> white)
    {
        float along = 0f;
        for (int k = 0; k + 1 < at.Count;)
        {
            if (!runs(k))
            {
                along += (at[k + 1] - at[k]).magnitude;
                k++;
                continue;
            }
            int last = k;
            float s = along, from = float.MaxValue, to = float.MinValue;
            while (last + 1 < at.Count && runs(last))
            {
                Allowed(at[last], at[last + 1], level(last), level(last + 1), s, may, ref from, ref to);
                s += (at[last + 1] - at[last]).magnitude;
                last++;
            }
            into.Add(new SteppedStream(at, level, k, last, along, from, to, plan.Height, white, plan.seed * 31 + into.Count));
            along = s;
            k = last;
            if (k + 1 < at.Count)
            {
                along += (at[k + 1] - at[k]).magnitude;
                k++;
            }
        }
    }

    static void Allowed(Vector2 a, Vector2 b, float high, float low, float along, Func<Vector2, float, bool> may, ref float from, ref float to)
    {
        float length = (b - a).magnitude;
        for (float u = 0f; u < length; u += SteppedStream.March)
        {
            var at = Vector2.Lerp(a, b, u / length);
            float level = Mathf.Lerp(high, low, u / length);
            if (level <= Shore || !may(at, level)) continue;
            from = Mathf.Min(from, along + u);
            to = Mathf.Max(to, along + u);
        }
    }

    public static List<FineArea> Areas(IslandPlan plan, List<FineArea> others)
    {
        if (!On) return others;
        var all = others == null ? new List<FineArea>() : new List<FineArea>(others);
        foreach (var stream in Of(plan)) Cover(stream, all);
        return all;
    }

    static void Cover(SteppedStream stream, List<FineArea> into)
    {
        for (int i = 0; i < stream.drops.Count; i++)
        {
            float from = stream.drops[i].lip, to = stream.runs[i].to;
            int parts = Mathf.Max(1, Mathf.CeilToInt((to - from) / AreaLong));
            for (int k = 0; k < parts; k++)
            {
                float s0 = Mathf.Lerp(from, to, (float)k / parts), s1 = Mathf.Lerp(from, to, (k + 1f) / parts);
                Vector2 a = stream.At(s0), b = stream.At(s1);
                var way = b - a;
                float bow = Mathf.Abs(Vector2.Dot(stream.At(0.5f * (s0 + s1)) - a, new Vector2(-way.y, way.x).normalized));
                into.Add(new FineArea((a + b) * 0.5f, 2f * (stream.runs[i].wide + bow), way.magnitude, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg));
            }
        }
    }

    public static FineGround.Truth Ground(IslandPlan plan)
    {
        if (!On) return plan.DrawnFine;
        var streams = Of(plan);
        return (Vector2 xz, out float coral, out float rock) =>
        {
            float h = plan.DrawnFine(xz, out coral, out rock);
            foreach (var stream in streams) h = stream.Bed(xz, h);
            return h;
        };
    }

    public static float Drawn(FineGround skin, Vector2 local, float grid) => skin != null && skin.HeightAt(local, out float h) ? h : grid;

    public static SteppedStream WaterAt(IslandPlan plan, Vector2 xz, bool steppedOnly)
    {
        foreach (var stream in Of(plan))
            if (stream.Any && stream.Near(xz) && stream.InTheWater(xz, steppedOnly)) return stream;
        return null;
    }

    public static void Ribbon(FallsShape shape, IslandPlan plan, Func<Vector2, float> drawn)
    {
        if (!On) return;
        var piece = shape.stream;
        piece.at.Clear();
        piece.uv.Clear();
        piece.more.Clear();
        piece.tint.Clear();
        piece.tris.Clear();
        foreach (var stream in Of(plan)) Ribbon(stream, piece, plan.centre, drawn);
    }

    static void Ribbon(SteppedStream stream, FallsShape.Piece piece, Vector2 centre, Func<Vector2, float> drawn)
    {
        for (int k = 0; k < stream.points.Count; k++)
        {
            var p = stream.points[k];
            float filled = Filled(stream, k), wide = p.half + OverTheBank * filled, inner = Mathf.Lerp(p.half * 0.5f, p.half - EdgeSoft, filled);
            int first = piece.at.Count;
            for (int c = -2; c <= 2; c++)
            {
                float q = c == 0 ? 0f : Mathf.Sign(c) * (Mathf.Abs(c) == 1 ? inner : wide), a = c == 0 ? 1f : Mathf.Abs(c) == 1 ? Mathf.Lerp(0.5f, 1f, filled) : 0f;
                var xz = p.at + (p.side + new Vector2(p.side.y, -p.side.x) * p.slant) * q;
                float y = p.level;
                if (!p.stepped)
                {
                    y = Mathf.Max(y, drawn(xz) + FallsShape.OverGround);
                    if (c != 0) y = Mathf.Min(y, p.level + 0.25f);
                }
                piece.at.Add(new Vector3(xz.x - centre.x, y, xz.y - centre.y));
                piece.uv.Add(new Vector2(q, p.along));
                piece.more.Add(new Vector4(p.white, p.travel, p.speed, 1f));
                piece.tint.Add(new Color(1f, 1f, 1f, a));
            }
            if (k == 0) continue;
            for (int c = 0; c < 4; c++)
            {
                int p0 = first - 5 + c, q0 = first + c;
                piece.tris.Add(p0); piece.tris.Add(p0 + 1); piece.tris.Add(q0);
                piece.tris.Add(p0 + 1); piece.tris.Add(q0 + 1); piece.tris.Add(q0);
            }
        }
    }

    static float Filled(SteppedStream stream, int k)
    {
        var p = stream.points[k];
        if (p.stepped) return 1f;
        float near = float.MaxValue;
        for (int j = k; j >= 0 && p.along - stream.points[j].along < FilledIn; j--)
            if (stream.points[j].stepped) near = Mathf.Min(near, p.along - stream.points[j].along);
        for (int j = k; j < stream.points.Count && stream.points[j].along - p.along < FilledIn; j++)
            if (stream.points[j].stepped) near = Mathf.Min(near, stream.points[j].along - p.along);
        return Mathf.Clamp01(1f - near / FilledIn);
    }
}
