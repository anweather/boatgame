using System.Collections.Generic;
using UnityEngine;

// What stands high over an island and is seen before it (#1672): the plume of a smoking cone and the wheel of birds over a bird mountain, as plain rules: where on the far shape, how high and how wide by the island's own height and width, and at a time, in a wind and by day or by night the soft round specks each is drawn as. Smoke rises quickly and then lies over downwind, ash grey by day, dark by night but for the fire at its foot; the birds turn round the top on their own rings, a speck a knot of them, and are down by night. The same time and wind give the same specks on every machine. Drawn by nothing in the game without -far-sights.
public enum FarSightKind
{
    None,
    Smoke,
    Birds,
}

public struct FarSight
{
    public FarSightKind kind;
    public Vector3 at;
    public float high, wide;
    public int seed;
}

public struct FarSpeck
{
    public Vector3 at;
    public float radius, opacity, glow;
    public Color colour;
}

public static class FarSights
{
    public const string Flag = "-far-sights";
    public static bool On = CommandLine.Has(Flag);

    public const int Puffs = 64, FewestKnots = 50, MostKnots = 180;
    public const float SmokeTimes = 1.5f, SmokeLeast = 70f, SmokeMost = 420f, SmokeWide = 0.16f, SmokeLives = 170f, SmokeClimbs = 45f, SmokeThick = 0.5f, WindCarries = 0.8f, FootLit = 0.1f;
    public const float BirdsLowest = 18f, BirdsHigh = 0.9f, BirdsHighest = 160f, BirdsHighLeast = 70f, RingShare = 0.5f, RingLeast = 90f, RingMost = 320f, TurnSeconds = 48f, KnotRadius = 4.5f, KnotThick = 0.75f;
    public const float TopShare = 0.85f, DawnFrom = 5.5f, DawnTo = 7f, DuskFrom = 18f, DuskTo = 19.5f, LeastWind = 1.5f;
    public static readonly Color Ash = new(0.13f, 0.11f, 0.095f), Fire = new(1f, 0.3f, 0.07f), Bird = new(0.05f, 0.05f, 0.055f);

    public static float DayAt(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DawnFrom, DawnTo, hour)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DuskFrom, DuskTo, hour)));
    }

    public static float High(FarSightKind kind, float highest) => kind == FarSightKind.Smoke ? Mathf.Clamp(highest * SmokeTimes, SmokeLeast, SmokeMost) : kind == FarSightKind.Birds ? Mathf.Clamp(highest * BirdsHigh, BirdsHighLeast, BirdsHighest) : 0f;

    public static FarSight Over(FarSightKind kind, ForestFar.Shape shape, float radius, int seed)
    {
        if (kind == FarSightKind.None || shape.highest <= 0f) return default;
        var middle = Vector2.zero;
        int n = 0;
        foreach (var v in shape.verts)
        {
            if (v.y < shape.highest * TopShare) continue;
            middle += new Vector2(v.x, v.z);
            n++;
        }
        middle /= n;
        bool smoke = kind == FarSightKind.Smoke;
        return new FarSight
        {
            kind = kind,
            at = new Vector3(middle.x, shape.highest * (smoke ? 0.95f : 1f), middle.y),
            high = High(kind, shape.highest),
            wide = smoke ? High(kind, shape.highest) * SmokeWide : Mathf.Clamp(radius * RingShare, RingLeast, RingMost),
            seed = seed,
        };
    }

    public static float Top(FarSight sight) => sight.kind == FarSightKind.None ? 0f : sight.at.y + sight.high + (sight.kind == FarSightKind.Smoke ? sight.wide : KnotRadius);

    public static float Reaches(FarSight sight, Vector2 wind) => sight.kind == FarSightKind.Smoke ? wind.magnitude * WindCarries * SmokeLives + sight.wide * 3f : sight.wide * 1.2f;

    public static int Most(FarSight sight) => sight.kind == FarSightKind.Smoke ? Puffs + 1 : sight.kind == FarSightKind.Birds ? MostKnots : 0;

    public static void At(FarSight sight, double time, Vector2 wind, float day, List<FarSpeck> into)
    {
        into.Clear();
        if (sight.kind == FarSightKind.Smoke) Smoke(sight, time, wind, day, into);
        else if (sight.kind == FarSightKind.Birds) Birds(sight, time, day, into);
    }

    static void Smoke(FarSight s, double time, Vector2 wind, float day, List<FarSpeck> into)
    {
        if (wind.magnitude < LeastWind) wind = (wind.sqrMagnitude < 1e-4f ? Vector2.up : wind.normalized) * LeastWind;
        double every = SmokeLives / Puffs;
        long born = (long)System.Math.Floor(time / every);
        float since = (float)(time / every - born);
        for (int k = Puffs - 1; k >= 0; k--)
        {
            int which = (int)((born - k) & 0xFFFFFF);
            float age = (k + since) * (float)every, t = age / SmokeLives;
            float climbed = 1f - Mathf.Exp(-age / SmokeClimbs);
            float r = s.wide * (0.45f + 1.9f * t);
            var drift = wind * (WindCarries * age * climbed);
            float a = Seeded.Unit(s.seed, which, 1) - 0.5f, b = Seeded.Unit(s.seed, which, 2) - 0.5f, c = Seeded.Unit(s.seed, which, 3) - 0.5f;
            var at = s.at + new Vector3(drift.x + a * r, s.high * climbed + b * r * 0.7f, drift.y + c * r);
            float opacity = SmokeThick * Mathf.Clamp01(t * 30f) * Mathf.Pow(1f - t, 1.3f);
            float foot = Mathf.Clamp01(1f - t / FootLit);
            into.Add(new FarSpeck { at = at, radius = r, opacity = opacity, colour = Ash, glow = foot * (1f - day) });
        }
        into.Add(new FarSpeck { at = s.at, radius = s.wide * 0.35f, opacity = 0f, colour = Ash, glow = 1f - day });
    }

    static void Birds(FarSight s, double time, float day, List<FarSpeck> into)
    {
        if (day <= 0f) return;
        int knots = Mathf.RoundToInt(Mathf.Lerp(FewestKnots, MostKnots, Mathf.InverseLerp(RingLeast, RingMost, s.wide)));
        for (int k = 0; k < knots; k++)
        {
            float ring = Mathf.Lerp(0.25f, 1f, Mathf.Sqrt(Seeded.Unit(s.seed, k, 11))), level = Seeded.Unit(s.seed, k, 12);
            double turns = time / (TurnSeconds * (0.7f + 0.6f * ring)) + Seeded.Unit(s.seed, k, 13);
            float a = (float)(turns - System.Math.Floor(turns)) * Mathf.PI * 2f;
            float up = BirdsLowest + (s.high - BirdsLowest) * level * (1.1f - 0.85f * ring * ring) + Mathf.Sin(a * 2f + level * 9f) * 6f;
            var at = s.at + new Vector3(Mathf.Cos(a) * ring * s.wide, Mathf.Max(BirdsLowest * 0.5f, up), Mathf.Sin(a) * ring * s.wide);
            into.Add(new FarSpeck { at = at, radius = KnotRadius * (0.6f + 0.8f * Seeded.Unit(s.seed, k, 14)), opacity = KnotThick * day, colour = Bird });
        }
    }
}
