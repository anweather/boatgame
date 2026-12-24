using System.Collections.Generic;
using UnityEngine;

// The wind shadow (GLOSSARY, #1183; -wind-shadow, one of the new parts everybody has, D66): what the high ground does to the wind, as plain sums of the islands' plan, the wind's way and the shared clock, nothing kept. Behind a hill the wind falls to about a third from 5 to 10 of its heights downwind and is back by 20 to 30; the shadow's edges widen as they run, gusty and turning there, and it is never so wide that oars take over four minutes to leave it (WidestLee); beside the hill the wind is squeezed and stronger, and where two hills' sides meet over a gap the two are added; down a steep lee side in a strong wind single gusts fall, one at a time from each hill, their dark fans running out over the water before them. A thermal breeze is the land's own and has no shadow. The sea's shader is handed the same numbers (Pack, SeaLee.hlsl); the waves the wind raises lie lower where it is taken from them (Waves), as the far swell already does behind an island (SwellBend).
public sealed class WindShadow
{
    public const string Flag = "-wind-shadow";
    public static readonly bool Switched = CommandLine.Has(Flag);

    public const int MostShown = 6, MostHills = 24, NumbersPerHill = 3;
    public const float Depth = 0.7f, Least = 0.25f, DeepFrom = 0.5f, DeepBy = 4.5f, BackFrom = 10f, BackBy = 26f, NearlyBack = 26.5f;
    public const float LowestHill = 8f, WholeHill = 20f, HighShare = 0.5f, MostHighToWide = 1.2f, WidestLee = 300f;
    public const float EdgeAtHill = 0.15f, EdgeWidens = 0.09f, EdgeGusts = 0.45f, EdgeTurns = 24f, EdgeDrawsIn = 10f;
    public const float Squeeze = 0.3f, SqueezeMost = 0.6f, SqueezeIn = 1.2f, SqueezeAt = 2f, SqueezeOut = 1.5f, SqueezeOn = 2f;
    public const float PatchLong = 420f, PatchFine = 270f, PatchWide = 30f, PatchBends = 170f, PatchDrift = 7f;
    public const float FallsEvery = 50f, FallsRuns = 36f, FallsPace = 11f, FallsStrength = 1.2f, FallsFrom = 2.4f, FallsWhole = 3.4f, SteepFrom = 0.3f, SteepWhole = 0.5f, CliffFrom = 60f, CliffWhole = 120f;
    public const float FanHalf = 22f, FanWidens = 0.3f, FanLong = 60f, FanLengthens = 0.35f;
    public const float WavesLeft = 0.35f;
    public const float Furthest = 10500f, GatherPast = 1500f;

    public struct Hill
    {
        public Vector2 top, centre, turned;
        public float high, whole, half, stretch;
        public int seed;
        public float wide, deep, foot, squeeze, cliff, phase, reach;
        public float fanAcross, fanRun, fan;
    }

    public readonly Hill[] hills = new Hill[MostHills];
    public int count;
    public Vector2 toward = Vector2.right;
    public float share = 1f, phaseLong, phaseFine;
    public WindRound round;
    double clock;

    readonly List<IslandSeen> found = new();
    readonly List<(float off, Hill hill)> near = new();

    public static float Height(IslandSeen island) => island.Grown ? island.GrownHighest : island.Tall ? island.TallHighest : island.kind == IslandSeen.Kind.Atoll || island.kind == IslandSeen.Kind.Cay ? 0f : island.peak;

    public static Vector2 Top(IslandSeen island) => island.Grown ? island.GrownHighestAt : island.Tall ? island.TallTop : island.centre;

    public static bool Of(IslandSeen island, out Hill hill)
    {
        hill = default;
        float high = Height(island);
        if (high <= LowestHill) return false;
        var e = island.Extent;
        hill = new Hill
        {
            top = Top(island), centre = e.centre, turned = new Vector2(Mathf.Cos(e.turn), Mathf.Sin(e.turn)), high = high,
            whole = S(LowestHill, WholeHill, high), half = e.ShoreRadius, stretch = e.stretch, seed = island.seed,
        };
        return true;
    }

    public void Gather(int worldSeed, Vector2 view)
    {
        IslandsSeen.Near(worldSeed, view, Furthest + GatherPast, found);
        count = 0;
        near.Clear();
        foreach (var island in found)
            if (Of(island, out var hill)) near.Add((Off(hill, view), hill));
        near.Sort((a, b) => a.off != b.off ? a.off.CompareTo(b.off) : a.hill.seed.CompareTo(b.hill.seed));
        foreach (var (off, hill) in near)
            if (off < GatherPast && count < MostHills) hills[count++] = hill;
    }

    public static float Off(in Hill hill, Vector2 from) => (hill.centre - from).magnitude - NearlyBack * hill.high - 2f * hill.half * hill.stretch;

    public void Lay(params Hill[] these)
    {
        count = these.Length;
        for (int i = 0; i < count; i++) hills[i] = these[i];
    }

    public void Blow(Vector2 windToward, float level, float ownShare, double now)
    {
        toward = windToward.sqrMagnitude > 1e-6f ? windToward.normalized : Vector2.right;
        share = Mathf.Clamp01(ownShare);
        clock = now;
        phaseLong = Phase(now, PatchLong);
        phaseFine = Phase(now, PatchFine);
        float strong = S(FallsFrom, FallsWhole, level);
        for (int i = 0; i < count; i++) Turn(ref hills[i], strong, now);
    }

    static float Phase(double now, float length)
    {
        double turns = now * PatchDrift / length;
        return (float)((turns - System.Math.Floor(turns)) * 2.0 * System.Math.PI);
    }

    static float Support(in Hill h, Vector2 way)
    {
        float along = Vector2.Dot(h.turned, way) * h.stretch, across = h.turned.x * way.y - h.turned.y * way.x;
        return h.half * Mathf.Sqrt(along * along + across * across);
    }

    void Turn(ref Hill h, float strong, double now)
    {
        h.wide = HighShare * Support(h, new Vector2(-toward.y, toward.x));
        h.deep = Support(h, toward);
        float high = Mathf.Min(h.high, MostHighToWide * h.wide);
        h.reach = high;
        h.foot = Mathf.Max(h.deep + Vector2.Dot(h.centre - h.top, toward), high);
        h.squeeze = Squeeze * h.whole * Mathf.Clamp01(2.5f * high / h.wide);
        h.phase = Seeded.Unit(h.seed, 0, 0, 1183) * 2f * Mathf.PI;
        h.cliff = S(SteepFrom, SteepWhole, h.high / Mathf.Max(h.foot, 1f)) * S(CliffFrom, CliffWhole, h.high);
        Falling(ref h, h.cliff * strong, now);
    }

    static void Falling(ref Hill h, float strength, double now)
    {
        h.fan = h.fanAcross = h.fanRun = 0f;
        if (strength <= 0f) return;
        double begins = Seeded.Unit(h.seed, 0, 0, 1184) * FallsEvery, slots = System.Math.Floor((now - begins) / FallsEvery);
        int slot = (int)(((long)slots % 100003L + 100003L) % 100003L);
        float waits = Seeded.Unit(h.seed, slot, 0, 1185) * (FallsEvery - FallsRuns), t = (float)(now - begins - slots * FallsEvery) - waits;
        if (t <= 0f || t >= FallsRuns) return;
        h.fanAcross = (2f * Seeded.Unit(h.seed, slot, 0, 1186) - 1f) * 0.6f * Mathf.Min(h.wide, WidestLee);
        h.fanRun = t * FallsPace;
        h.fan = strength * S(0f, 3f, t) * S(FallsRuns, FallsRuns * 0.7f, t);
    }

    public (float share, float turn, float shade) At(Vector2 xz)
    {
        float open = 1f, beside = 0f, gust = 0f, turn = 0f, falls = 0f;
        for (int i = 0; i < count; i++)
        {
            ref readonly var h = ref hills[i];
            var d = xz - h.top;
            float along = Vector2.Dot(d, toward), across = toward.x * d.y - toward.y * d.x, off = Mathf.Abs(across);
            if (along <= -h.deep - SqueezeOn * h.reach || along >= NearlyBack * h.reach) continue;
            float outside = SqueezeOut * Mathf.Max(h.reach, h.wide), lee = Mathf.Min(h.wide, WidestLee), edge = EdgeAtHill * lee + EdgeWidens * Mathf.Max(along, 0f);
            if (off >= Mathf.Max(SqueezeAt * h.wide + outside, lee + edge)) continue;
            float runs = Mathf.Abs(along) / (h.deep + SqueezeOn * h.reach);
            beside += h.squeeze * S(1f, 0.4f, runs) * S(SqueezeIn * h.wide, SqueezeAt * h.wide, off) * S(SqueezeAt * h.wide + outside, SqueezeAt * h.wide, off);
            float heights = along / h.reach, behind = h.whole * S(DeepFrom, DeepBy, heights) * S(BackBy, BackFrom, heights);
            if (behind <= 0f) continue;
            float inside = S(lee + edge, lee - edge, off), border = 4f * inside * (1f - inside) * behind;
            open *= 1f - Depth * behind * inside;
            if (border > 0f)
            {
                float bends = h.phase + 1.4f * Mathf.Sin(along / PatchBends + h.phase);
                float a = Mathf.Sin(along * (2f * Mathf.PI / PatchLong) - phaseLong + h.phase + 2.6f * Mathf.Sin(across / PatchWide + bends));
                float b = Mathf.Sin(along * (2f * Mathf.PI / PatchFine) - phaseFine + 1.8f * Mathf.Sin(across / (1.7f * PatchWide) - 2f * bends));
                gust += border * (0.6f * a + 0.4f * b);
                turn += border * (EdgeTurns * (0.4f * a - 0.6f * b) - EdgeDrawsIn * Mathf.Sign(across));
            }
            if (h.fan > 0f)
            {
                float out_ = along - h.foot, ahead = h.fanRun - out_;
                float half = FanHalf + FanWidens * Mathf.Max(out_, 0f), length = FanLong + FanLengthens * h.fanRun;
                falls = Mathf.Max(falls, h.fan * S(0f, 12f, ahead) * S(length, 0.4f * length, ahead) * S(half, 0.5f * half, Mathf.Abs(across - h.fanAcross)) * S(-20f, 20f, out_));
            }
        }
        float shade = share * (1f - open);
        float blown = (1f - shade) * (1f + share * Mathf.Min(beside, SqueezeMost)) * (1f + share * EdgeGusts * Mathf.Clamp(gust, -1f, 1f));
        blown = Mathf.Lerp(blown, Mathf.Max(blown, FallsStrength), share * falls);
        turn = share * Mathf.Clamp(turn, -45f, 45f);
        if (round == null) return (blown, turn, shade);
        var (close, aside, still) = round.At(xz, toward, clock);
        return (blown * Mathf.Lerp(1f, close, share), turn + share * aside, 1f - (1f - shade) * (1f - share * still));
    }

    public float Waves(Vector2 xz) => Mathf.Lerp(1f, WavesLeft, At(xz).shade / Depth);

    public float Gust(float open, Vector2 xz) => Mathf.Max(open * At(xz).share, Least);

    public Vector3 Wind(Vector3 open, float gust, Vector2 xz)
    {
        var (blown, turn, _) = At(xz);
        float a = turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector3(open.x * c - open.z * s, open.y, open.x * s + open.z * c) * Mathf.Max(gust * blown, Least);
    }

    public Vector4 Shown(bool on) => new(on ? Mathf.Min(count, MostShown) : 0f, share, phaseLong, phaseFine);

    public Vector4 Way => new(toward.x, toward.y, 0f, 0f);

    public void Pack(Vector4[] into)
    {
        for (int i = 0; i < MostShown; i++)
        {
            var h = i < count ? hills[i] : default;
            into[i * NumbersPerHill] = new Vector4(h.top.x, h.top.y, h.reach, h.wide);
            into[i * NumbersPerHill + 1] = new Vector4(h.deep, h.squeeze, h.whole, h.phase);
            into[i * NumbersPerHill + 2] = new Vector4(h.fanAcross, h.fanRun, h.fan, h.foot);
        }
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
