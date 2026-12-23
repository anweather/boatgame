using System;
using System.Collections.Generic;
using UnityEngine;

// The shapes of the forest island's falling and running water (B151), from its plan (TallLand) and the ground as drawn: the sheet of water leaving the step's lip on the arc a thrown thing takes into the pool, the pool's level water, the stream's water in its bed from the spring to the cove's beach, and the puffs of spray and mist over the pool where the fall strikes it; in the island's own frame (from its middle), fixed by the plan alone (D2).
public sealed class FallsShape
{
    public sealed class Piece
    {
        public readonly List<Vector3> at = new();
        public readonly List<Vector2> uv = new();
        public readonly List<Vector4> more = new();
        public readonly List<Color> tint = new();
        public readonly List<int> tris = new();
    }

    public const float LipSpeed = 2.4f, Gravity = 9.81f, LipWide = 3.2f, FootWide = 5f, StreamWide = 1.9f, OverGround = 0.07f, WhiteWater = 2.2f;
    public const int SheetRows = 28, SheetAcross = 16, PoolRings = 10, PoolRound = 40, MistPuffs = 170, SprayPuffs = 60, DriftPuffs = 50;

    public readonly Piece sheet = new(), pool = new(), stream = new(), mist = new();
    public Vector3 lip, strikes;
    public float fallSeconds, poolLevel;

    public Vector3 Foot(IslandPlan plan) => new(strikes.x + plan.centre.x, strikes.y, strikes.z + plan.centre.y);

    public static FallsShape Of(IslandPlan plan, Func<Vector2, float> drawn)
    {
        var t = plan.tall;
        var f = new FallsShape();
        var down = -t.FallsWay;
        var across = new Vector2(-down.y, down.x);
        var lipXZ = t.Pool - down * (TallLand.PoolBack + 0.9f);
        float lipY = Mathf.Max(plan.Height(lipXZ - down * 2f) + TallLand.StreamDeep, t.fallsHigh - TallLand.StreamCut + TallLand.StreamDeep);
        f.poolLevel = t.poolLevel;
        f.fallSeconds = Mathf.Sqrt(2f * (lipY - t.poolLevel) / Gravity);
        f.lip = Local(plan, lipXZ, lipY);
        f.Sheet(plan, lipXZ, lipY, down, across);
        f.Pool(plan, t.Pool, TallLand.PoolRound + 1.5f);
        f.Ribbon(plan, t.stream, k => t.streamLevel[k], k => Runs(t, k), drawn, (drop, _) => Mathf.Clamp01(drop / 4f * 6f));
        f.Mist(plan, down);
        return f;
    }

    public const float GrownWater = 0.35f, GrownPool = 6f, RapidsFrom = 0.15f, RapidsFull = 0.6f;

    public static float GrownWhite(float drop, float length) => length > 0.01f ? Mathf.Clamp01((drop / length - RapidsFrom) / (RapidsFull - RapidsFrom)) : 0f;

    public static Vector2 GrownPoolAt(GrownHome g, out float level)
    {
        int lip = Mathf.Clamp(g.fallsLip, 0, g.falls.at.Count - 2);
        var from = g.falls.at[lip];
        level = g.falls.bed[lip + 1] + GrownWater;
        return from + (g.falls.at[lip + 1] - from).normalized * (LipSpeed * Mathf.Sqrt(2f * Mathf.Max(g.falls.bed[lip] + GrownWater - level, 0.5f) / Gravity));
    }

    public static FallsShape OfGrown(IslandPlan plan, Func<Vector2, float> drawn)
    {
        var g = plan.Grown;
        var f = new FallsShape();
        var falls = g.falls;
        int lipAt = falls != null ? Mathf.Clamp(g.fallsLip, 0, falls.at.Count - 2) : -1;
        if (falls != null)
        {
            var lipXZ = falls.at[lipAt];
            var down = (falls.at[lipAt + 1] - lipXZ).normalized;
            var across = new Vector2(-down.y, down.x);
            float lipY = falls.bed[lipAt] + GrownWater;
            f.poolLevel = falls.bed[lipAt + 1] + GrownWater;
            f.fallSeconds = Mathf.Sqrt(2f * Mathf.Max(lipY - f.poolLevel, 0.5f) / Gravity);
            f.lip = Local(plan, lipXZ, lipY);
            f.Sheet(plan, lipXZ, lipY, down, across);
            f.Pool(plan, new Vector2(f.strikes.x + plan.centre.x, f.strikes.z + plan.centre.y), GrownPool);
            f.Mist(plan, down);
        }
        foreach (var s in g.streams)
        {
            int lip = s == falls ? lipAt : -1;
            var pool = falls != null ? new Vector2(f.strikes.x + plan.centre.x, f.strikes.z + plan.centre.y) : Vector2.zero;
            f.Ribbon(plan, s.at, k => s.bed[k] + GrownWater, k => k + 1 < s.at.Count && k != lip && (lip < 0 || ((s.at[k] - pool).magnitude > GrownPool && (s.at[k + 1] - pool).magnitude > GrownPool)), drawn, GrownWhite);
        }
        return f;
    }

    static Vector3 Local(IslandPlan plan, Vector2 xz, float y) => new(xz.x - plan.centre.x, y, xz.y - plan.centre.y);

    public Vector3 Fallen(Vector2 lipXZ, float lipY, Vector2 down, float seconds)
    {
        var xz = lipXZ + down * (LipSpeed * seconds);
        return new Vector3(xz.x, lipY - 0.5f * Gravity * seconds * seconds, xz.y);
    }

    void Sheet(IslandPlan plan, Vector2 lipXZ, float lipY, Vector2 down, Vector2 across)
    {
        float along = 0f;
        var was = Fallen(lipXZ, lipY, down, 0f);
        for (int r = 0; r <= SheetRows; r++)
        {
            float s = (float)r / SheetRows, time = fallSeconds * s;
            var p = Fallen(lipXZ, lipY, down, time);
            along += (p - was).magnitude;
            was = p;
            float wide = Mathf.Lerp(LipWide, FootWide, s * s);
            for (int c = 0; c <= SheetAcross; c++)
            {
                float a = (float)c / SheetAcross - 0.5f;
                var xz = new Vector2(p.x, p.z) + across * (a * wide);
                sheet.at.Add(Local(plan, xz, p.y));
                sheet.uv.Add(new Vector2(a * wide, along));
                sheet.more.Add(new Vector4(s, 0f, 0f, 0f));
                float edge = 1f - Mathf.Pow(Mathf.Abs(a) * 2f, 3f);
                sheet.tint.Add(new Color(1f, 1f, 1f, Mathf.Clamp01(edge * 0.85f + 0.15f) * Mathf.Clamp01(1.2f - s * 0.25f)));
            }
        }
        Grid(sheet, SheetRows, SheetAcross);
        var foot = Fallen(lipXZ, lipY, down, fallSeconds);
        strikes = Local(plan, new Vector2(foot.x, foot.z), poolLevel);
    }

    void Pool(IslandPlan plan, Vector2 middle, float round)
    {
        int first = pool.at.Count;
        pool.at.Add(Local(plan, middle, poolLevel));
        pool.uv.Add(Vector2.zero);
        pool.more.Add(Vector4.zero);
        pool.tint.Add(Color.white);
        for (int ring = 1; ring <= PoolRings; ring++)
            for (int k = 0; k < PoolRound; k++)
            {
                float a = k * Mathf.PI * 2f / PoolRound, r = round * ring / PoolRings;
                var xz = middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                pool.at.Add(Local(plan, xz, poolLevel));
                pool.uv.Add(new Vector2(xz.x - middle.x, xz.y - middle.y));
                pool.more.Add(Vector4.zero);
                pool.tint.Add(new Color(1f, 1f, 1f, ring == PoolRings ? 0f : 1f));
            }
        for (int k = 0; k < PoolRound; k++)
        {
            int k1 = (k + 1) % PoolRound;
            pool.tris.Add(first); pool.tris.Add(first + 1 + k1); pool.tris.Add(first + 1 + k);
            for (int ring = 1; ring < PoolRings; ring++)
            {
                int a = first + 1 + (ring - 1) * PoolRound + k, b = first + 1 + (ring - 1) * PoolRound + k1, c = a + PoolRound, d = b + PoolRound;
                pool.tris.Add(a); pool.tris.Add(b); pool.tris.Add(c);
                pool.tris.Add(b); pool.tris.Add(d); pool.tris.Add(c);
            }
        }
    }

    public static bool Runs(TallLand t, int k) =>
        k + 1 < t.stream.Count && !ByTheFalls(t, t.stream[k]) && !ByTheFalls(t, t.stream[k + 1]);

    static bool ByTheFalls(TallLand t, Vector2 xz) => (xz - t.Pool).magnitude < TallLand.PoolBack + 2.5f;

    void Ribbon(IslandPlan plan, List<Vector2> at, Func<int, float> level, Func<int, bool> runsFrom, Func<Vector2, float> drawn, Func<float, float, float> white)
    {
        int last = -1;
        float along = 0f;
        for (int k = 0; k < at.Count; k++)
        {
            bool runs = runsFrom(k), ran = k > 0 && runsFrom(k - 1);
            if (!runs && !ran) continue;
            var a = at[Mathf.Max(k - 1, 0)];
            var b = at[Mathf.Min(k + 1, at.Count - 1)];
            var down = (b - a).normalized;
            var side = new Vector2(-down.y, down.x);
            if (k > 0) along += (at[k] - at[k - 1]).magnitude;
            float drop = k + 1 < at.Count ? Mathf.Max(level(k) - level(k + 1), 0f) : 0f;
            int first = stream.at.Count;
            for (int c = -1; c <= 1; c++)
            {
                var xz = at[k] + side * (c * StreamWide);
                float y = Mathf.Max(level(k), drawn(xz) + OverGround);
                if (c != 0) y = Mathf.Min(y, level(k) + 0.25f);
                stream.at.Add(Local(plan, xz, y));
                stream.uv.Add(new Vector2(c * StreamWide, along));
                stream.more.Add(new Vector4(white(drop, k + 1 < at.Count ? (at[k + 1] - at[k]).magnitude : 0f), 0f, 0f, 0f));
                stream.tint.Add(new Color(1f, 1f, 1f, c == 0 ? 1f : 0f));
            }
            if (last >= 0 && ran)
                for (int c = 0; c < 2; c++)
                {
                    int p0 = last + c, p1 = last + c + 1, q0 = first + c, q1 = first + c + 1;
                    stream.tris.Add(p0); stream.tris.Add(q0); stream.tris.Add(p1);
                    stream.tris.Add(p1); stream.tris.Add(q0); stream.tris.Add(q1);
                }
            last = first;
        }
    }

    void Mist(IslandPlan plan, Vector2 down)
    {
        uint seed = (uint)plan.seed * 2654435761u + 151u;
        float Next()
        {
            seed ^= seed << 13;
            seed ^= seed >> 17;
            seed ^= seed << 5;
            return (seed >> 8) / 16777216f;
        }
        var foot = new Vector2(strikes.x + plan.centre.x, strikes.z + plan.centre.y);
        var across = new Vector2(-down.y, down.x);
        for (int p = 0; p < MistPuffs; p++)
        {
            bool spray = p < SprayPuffs, drift = !spray && p < SprayPuffs + DriftPuffs;
            Vector2 xz;
            float home, size, life, rise, alpha;
            if (spray)
            {
                float r = 3.2f * Mathf.Sqrt(Next()), a = Next() * Mathf.PI * 2f;
                xz = foot + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                home = poolLevel + 0.3f;
                size = 1.4f + 1.6f * Next();
                life = 2.2f + 1.5f * Next();
                rise = 4f + 7f * Next();
                alpha = 0.2f + 0.18f * Next();
            }
            else if (drift)
            {
                float r = 2f + 7f * Next(), a = Next() * Mathf.PI * 2f;
                xz = foot + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r + down * (2f + 4f * Next());
                home = poolLevel + 1f + 2f * Next();
                size = 2.5f + 2f * Next();
                life = 6f + 5f * Next();
                rise = 5f + 8f * Next();
                alpha = 0.07f + 0.07f * Next();
            }
            else
            {
                xz = foot - down * (0.5f + 5.5f * Next()) + across * ((Next() - 0.5f) * 10f);
                home = poolLevel + 0.2f + 2.5f * Next();
                size = 2.2f + 2.4f * Next();
                life = 7f + 6f * Next();
                rise = 1.5f + 3f * Next();
                alpha = 0.015f + 0.025f * Next();
            }
            var at = Local(plan, xz, home);
            float phase = Next();
            int first = mist.at.Count;
            for (int c = 0; c < 4; c++)
            {
                mist.at.Add(at);
                mist.uv.Add(new Vector2(c == 0 || c == 3 ? -1f : 1f, c < 2 ? -1f : 1f));
                mist.more.Add(new Vector4(phase, size, life, rise));
                mist.tint.Add(new Color(1f, 1f, 1f, alpha));
            }
            mist.tris.Add(first); mist.tris.Add(first + 1); mist.tris.Add(first + 2);
            mist.tris.Add(first); mist.tris.Add(first + 2); mist.tris.Add(first + 3);
        }
    }

    static void Grid(Piece piece, int rows, int across)
    {
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < across; c++)
            {
                int a = r * (across + 1) + c, b = a + 1, d = a + across + 1, e = d + 1;
                piece.tris.Add(a); piece.tris.Add(d); piece.tris.Add(b);
                piece.tris.Add(b); piece.tris.Add(d); piece.tris.Add(e);
            }
    }
}

public static class FallsHeard
{
    public static Vector2 NearestOnStream(TallLand t, Vector2 xz, out float level)
    {
        var best = t.stream[0];
        level = t.streamLevel[0];
        float bestD = float.MaxValue;
        for (int k = 0; k + 1 < t.stream.Count; k++)
        {
            if (!FallsShape.Runs(t, k)) continue;
            var a = t.stream[k];
            var d = t.stream[k + 1] - a;
            float s = Mathf.Clamp01(Vector2.Dot(xz - a, d) / Mathf.Max(d.sqrMagnitude, 1e-6f));
            var p = a + d * s;
            float far = (p - xz).sqrMagnitude;
            if (far >= bestD) continue;
            bestD = far;
            best = p;
            level = Mathf.Lerp(t.streamLevel[k], t.streamLevel[k + 1], s);
        }
        return best;
    }
}
