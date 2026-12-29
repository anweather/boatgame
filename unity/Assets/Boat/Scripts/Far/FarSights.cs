using System.Collections.Generic;
using UnityEngine;

// What stands high over an island and is seen before it (#1672): the smoke of a village, a city or a smoking cone, standing where and as high and wide as the island maker's signs of land say (LandSigns, handed over as FarSmoke) from the far shape's own ground, and the wheel of birds over a bird mountain, by the island's own height and width; and at a time, in a wind and by day or by night the soft round specks each is drawn as. Smoke rises quickly and then lies over downwind, a cone's ash dark by day and by night but for the fire at its foot, a village's and a city's pale and gone by night; it is cooking smoke, thin and blue-grey at its foot, paler, wider and frayed as it rises, gone by CookedHigh over it; farther out than CookedAsSeen it is drawn larger with the distance, so to the eye it neither grows nor shrinks till it is SignShare of the sign's height, and to an eye right under it only the village's own is left (VillageFires); a storm hides them all; the birds turn round the top on their own rings, a speck a knot of them, and are down by night. The same time and wind give the same specks on every machine. Drawn by nothing in the game without -far-sights, but the smoke also where trails lead to a view of somebody's homes (FarSightsShown.Smoke).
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
    public float stormHides;
    public bool burns;
    public Vector4 crown;
    public int seed;
}

public struct FarSmoke
{
    public Vector2 at;
    public float foot, top, wide, stormHides;
    public bool burns, atHearth;
    public Vector4 crown;
}

public struct FarSpeck
{
    public Vector3 at;
    public float radius, opacity, glow, frays;
    public Color colour;
}

public static class FarSights
{
    public const string Flag = "-far-sights";
    public static FarSightsShown Shown = CommandLine.Has(Flag) ? FarSightsShown.All : FarSightsShown.None;
    public static bool On => Shown == FarSightsShown.All;
    public static bool SmokeShown => Shown != FarSightsShown.None;

    public const int Puffs = 160, FewestKnots = 50, MostKnots = 180;
    public const float SmokeLeast = 60f, SmokeWide = 0.22f, SmokeLives = 3.8f, SmokeClimbs = 45f, SmokeRises = 9f, SmokeThick = 0.5f, WindCarries = 0.8f, FootLit = 0.05f;
    public const float CookedHigh = 50f, CookedClimbs = 13f, CookedLives = 34f, CookedFoot = 1.3f, CookedSpreads = 9f, CookedThick = 0.4f, CookedAsSeen = 2500f, SignShare = 0.6f, CookedGathers = 0.035f, FootThickTo = 0.12f, FootThins = 0.12f;
    public const float BirdsLowest = 18f, BirdsHigh = 0.9f, BirdsHighest = 160f, BirdsHighLeast = 70f, RingShare = 0.5f, RingLeast = 90f, RingMost = 320f, TurnSeconds = 48f, KnotRadius = 4.5f, KnotThick = 0.75f, GrainRadius = 16f, GrainThick = 0.06f, BirdWide = 1.8f;
    public const int Singles = 420;
    public const float TopShare = 0.85f, LeastWind = 1.5f, BirdsStormHides = 0.45f;
    public static readonly Color Ash = new(0.13f, 0.11f, 0.095f), Fire = new(1f, 0.3f, 0.07f), Bird = new(0.05f, 0.05f, 0.055f), Cooked = new(0.4f, 0.46f, 0.55f), CookedPale = new(0.66f, 0.69f, 0.74f);

    public static float DayAt(float hour) => FarSightRules.DayAt(hour);

    public static float MostOver(IslandSeen plan) => Mathf.Max(plan.Smoke.top - plan.Extent.peak, On && plan.BirdsWheel ? BirdsHighest : 0f, 0f);

    public static bool Idle(FarSight sight, float day) => FarSightRules.Idle(sight.kind == FarSightKind.Smoke, sight.burns, day);

    public static float LeftByStorm(FarSight sight, float storm) => FarSightRules.LeftByStorm(sight.stormHides, storm);

    public static FarSight Smoke(FarSmoke rule, ForestFar.Shape shape, float half, int seed)
    {
        if (rule.top <= 0f || shape.highest <= 0f) return default;
        if (rule.atHearth) return Smoking(rule, new Vector3(rule.at.x, rule.foot, rule.at.y), seed);
        int best = 0;
        float nearest = float.MaxValue;
        for (int k = 0; k < shape.verts.Length - shape.standing; k++)
        {
            var v = shape.verts[k];
            float d = (new Vector2(v.x, v.z) - rule.at).sqrMagnitude;
            if (v.y < IslandFar.DryFrom || d >= nearest) continue;
            nearest = d;
            best = k;
        }
        var stands = shape.verts[best];
        float foot = rule.burns ? Mathf.Max(rule.foot, stands.y) : stands.y;
        return Smoking(rule, new Vector3(stands.x, foot, stands.z), seed);
    }

    static FarSight Smoking(FarSmoke rule, Vector3 at, int seed) =>
        new() { kind = FarSightKind.Smoke, at = at, high = Mathf.Max(rule.top - at.y, SmokeLeast), wide = rule.wide * SmokeWide, stormHides = rule.stormHides, burns = rule.burns, crown = rule.crown, seed = seed };

    public static FarSight Birds(ForestFar.Shape shape, float radius, int seed)
    {
        if (shape.highest <= 0f) return default;
        var middle = Vector2.zero;
        int n = 0;
        foreach (var v in shape.verts)
        {
            if (v.y < shape.highest * TopShare) continue;
            middle += new Vector2(v.x, v.z);
            n++;
        }
        middle /= n;
        return new FarSight { kind = FarSightKind.Birds, at = new Vector3(middle.x, shape.highest, middle.y), high = Mathf.Clamp(shape.highest * BirdsHigh, BirdsHighLeast, BirdsHighest), wide = Mathf.Clamp(radius * RingShare, RingLeast, RingMost), stormHides = BirdsStormHides, seed = seed };
    }

    public static float Climbs(FarSight sight) => Mathf.Max(SmokeClimbs, sight.high / SmokeRises);

    public static float Lives(FarSight sight) => Climbs(sight) * SmokeLives;

    public static float Top(FarSight sight) => sight.kind == FarSightKind.None ? 0f : sight.at.y + sight.high + (sight.kind == FarSightKind.Smoke ? sight.wide : TrueSize.On ? GrainRadius : KnotRadius);

    public static float Reaches(FarSight sight, Vector2 wind) => sight.kind == FarSightKind.Smoke ? wind.magnitude * WindCarries * Lives(sight) + sight.wide * 3f : sight.wide * 1.2f;

    public static int Most(FarSight sight) => sight.kind == FarSightKind.Smoke ? Puffs + 1 : sight.kind == FarSightKind.Birds ? TrueSize.On ? MostKnots + Singles : MostKnots : 0;

    public static float CookedLarger(FarSight sight, float away) => Mathf.Clamp(away / CookedAsSeen, 1f, Mathf.Max(1f, sight.high * SignShare / CookedHigh));

    public static void At(FarSight sight, double time, Vector2 wind, float day, List<FarSpeck> into, float away = float.MaxValue)
    {
        into.Clear();
        if (sight.kind == FarSightKind.Smoke && !sight.burns) Cooking(sight, time, wind, day * SmokeOrder.FarShare(away), CookedLarger(sight, away), into);
        else if (sight.kind == FarSightKind.Smoke) Smoke(sight, time, wind, day, into);
        else if (sight.kind == FarSightKind.Birds) Birds(sight, time, day, into);
    }

    static Vector2 Blown(Vector2 wind) => wind.magnitude >= LeastWind ? wind : (wind.sqrMagnitude < 1e-4f ? Vector2.up : wind.normalized) * LeastWind;

    static void Cooking(FarSight s, double time, Vector2 wind, float thick, float larger, List<FarSpeck> into)
    {
        if (thick <= 0f) return;
        wind = Blown(wind);
        const double every = CookedLives / Puffs;
        long born = (long)System.Math.Floor(time / every);
        float since = (float)(time / every - born), foot = CookedFoot * larger, high = Mathf.Min(s.high, CookedHigh) * larger;
        for (int k = Puffs - 1; k >= 0; k--)
        {
            int which = (int)((born - k) & 0xFFFFFF);
            float age = (k + since) * (float)every, t = age / CookedLives, climbed = 1f - Mathf.Exp(-age / CookedClimbs);
            float r = foot * (1f + CookedSpreads * Mathf.Pow(t, 0.85f));
            var drift = wind * (WindCarries * 0.8f * age * climbed * larger);
            float a = Seeded.Unit(s.seed, which, 1) - 0.5f, b = Seeded.Unit(s.seed, which, 2) - 0.5f, c = Seeded.Unit(s.seed, which, 3) - 0.5f;
            into.Add(new FarSpeck
            {
                at = s.at + new Vector3(drift.x + a * r, high * climbed + b * r * 0.7f, drift.y + c * r), radius = r,
                opacity = thick * CookedThick * Mathf.SmoothStep(0f, 1f, t / CookedGathers) * Mathf.Pow(foot / r, 0.75f) * Mathf.Pow(1f - t, 1.6f),
                colour = Color.Lerp(Cooked, CookedPale, t * 4f), frays = 0.01f + Seeded.Unit(s.seed, which, 4),
            });
        }
    }

    static void Smoke(FarSight s, double time, Vector2 wind, float day, List<FarSpeck> into)
    {
        wind = Blown(wind);
        float lives = Lives(s), climbs = Climbs(s), thick = SmokeThick;
        double every = lives / Puffs;
        long born = (long)System.Math.Floor(time / every);
        float since = (float)(time / every - born);
        for (int k = Puffs - 1; k >= 0; k--)
        {
            int which = (int)((born - k) & 0xFFFFFF);
            float age = (k + since) * (float)every, t = age / lives;
            float climbed = 1f - Mathf.Exp(-age / climbs);
            float r = s.wide * (0.45f + 1.9f * t);
            var drift = wind * (WindCarries * age * climbed);
            float a = Seeded.Unit(s.seed, which, 1) - 0.5f, b = Seeded.Unit(s.seed, which, 2) - 0.5f, c = Seeded.Unit(s.seed, which, 3) - 0.5f;
            var at = s.at + new Vector3(drift.x + a * r, s.high * climbed + b * r * 0.7f, drift.y + c * r);
            float opacity = thick * Mathf.Clamp01(t * 30f) * Mathf.Pow(1f - t, 1.3f);
            float foot = s.burns ? Mathf.Clamp01(1f - t / FootLit) : 0f, kept = which % 2 == 0 ? 1f : Mathf.Clamp01(1f - (t - FootThickTo) / FootThins);
            into.Add(new FarSpeck { at = at, radius = kept > 0f ? r : 0f, opacity = opacity * kept, colour = Ash, glow = foot * foot * (0.2f + 0.5f * Seeded.Unit(s.seed, which, 5)) * (1f - day), frays = 0.05f + 0.95f * Seeded.Unit(s.seed, which, 4) });
        }
        into.Add(new FarSpeck { at = s.at, radius = s.wide * 0.35f, opacity = 0f, colour = Ash, glow = s.burns ? 1f - day : 0f });
    }

    static void Birds(FarSight s, double time, float day, List<FarSpeck> into)
    {
        if (day <= 0f) return;
        int knots = Mathf.RoundToInt(Mathf.Lerp(FewestKnots, MostKnots, Mathf.InverseLerp(RingLeast, RingMost, s.wide)));
        for (int k = 0; k < knots + (TrueSize.On ? Singles : 0); k++)
        {
            float ring = Mathf.Lerp(0.25f, 1f, Mathf.Sqrt(Seeded.Unit(s.seed, k, 11))), level = Seeded.Unit(s.seed, k, 12);
            double turns = time / (TurnSeconds * (0.7f + 0.6f * ring)) + Seeded.Unit(s.seed, k, 13);
            float a = (float)(turns - System.Math.Floor(turns)) * Mathf.PI * 2f;
            float up = BirdsLowest + (s.high - BirdsLowest) * level * (1.1f - 0.85f * ring * ring) + Mathf.Sin(a * 2f + level * 9f) * 6f;
            var at = s.at + new Vector3(Mathf.Cos(a) * ring * s.wide, Mathf.Max(BirdsLowest * 0.5f, up), Mathf.Sin(a) * ring * s.wide);
            if (k >= knots) into.Add(new FarSpeck { at = at, radius = BirdWide * TrueSize.DotRadius, opacity = day, colour = Bird });
            else into.Add(new FarSpeck { at = at, radius = (TrueSize.On ? GrainRadius : KnotRadius) * (0.6f + 0.8f * Seeded.Unit(s.seed, k, 14)), opacity = (TrueSize.On ? GrainThick : KnotThick) * day, colour = Bird });
        }
    }
}
