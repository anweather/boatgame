using System.Collections.Generic;
using UnityEngine;

// Land and sea breezes (B61, GLOSSARY): near an island the wind follows the day. From late morning to dusk the land is
// warmer than the sea and a sea breeze blows onto it, toward its middle, strongest in mid-afternoon; from late evening
// to 11 h the land is cooler and a land breeze blows off it, strongest just before dawn, and gives way straight to the sea
// breeze (the user's stronger, longer land breeze, 2026-11-17); a still spell in the evening.
// Each island's breeze is the pace's (seaBreeze and landBreeze, at most so many wind levels; breezeKm, how far out
// from the shore it reaches, whole for its first quarter and fading to nothing at it; the hours each begins, is
// strongest and ends), whole for a high
// island, half for an atoll or a cay, none for a rocky islet. Where it blows fully the island's own air takes half
// the weather's wind's place and the breeze blows on what is left; it gives way as the weather's own wind rises from
// wind level 2 to 4, and in a storm there is none. Between islands each one's breeze is added, a farther one's the
// less. A pure function of the seed, the hour, the place and the settings (D2), added to the weather's wind for the
// wind now (Sky, WeatherAhead) but not for the sea's memory of it: a breeze off the shore has too little sea to raise
// waves.
public static class LandAndSeaBreeze
{
    public const float YieldsFrom = 2f, GoneAt = 4f, Nearer = 250f, TakesHalf = 0.5f, FullFor = 0.25f, ColdFrom = 5f, WarmFrom = 15f, HottestHeat = 1.5f;

    public static readonly WeatherSetting SeaBreeze = new("seaBreeze", 2f, 0f, 4f, "the sea breeze's strength at most, in wind levels (0 takes it away)", "sea breeze {0:0.#}", 0.5f);
    public static readonly WeatherSetting LandBreeze = new("landBreeze", 3f, 0f, 4f, "the land breeze's strength at most, in wind levels (0 takes it away)", "land breeze {0:0.#}", 0.5f);
    public static readonly WeatherSetting BreezeKm = new("breezeKm", 6f, 0f, 50f, "how far out from the shore the breezes reach, in km: whole for the first quarter, gone at it", "out {0:0.#} km", 0.5f);
    public static readonly WeatherSetting SeaBreezeFrom = WeatherSetting.Hour("seaBreezeFrom", 11f, "the hour the sea breeze begins");
    public static readonly WeatherSetting SeaBreezeMost = WeatherSetting.Hour("seaBreezeMost", 15f, "the hour the sea breeze is strongest");
    public static readonly WeatherSetting SeaBreezeTo = WeatherSetting.Hour("seaBreezeTo", 20f, "the hour the sea breeze ends");
    public static readonly WeatherSetting LandBreezeFrom = WeatherSetting.Hour("landBreezeFrom", 21f, "the hour the land breeze begins");
    public static readonly WeatherSetting LandBreezeMost = WeatherSetting.Hour("landBreezeMost", 5.5f, "the hour the land breeze is strongest");
    public static readonly WeatherSetting LandBreezeTo = WeatherSetting.Hour("landBreezeTo", 11f, "the hour the land breeze ends");

    public sealed class Breezes : WeatherKind
    {
        public override string Name => "breezes";

        public override int Order => 40;

        public override WeatherSetting[] Settings => new[] { SeaBreeze, LandBreeze, BreezeKm, SeaBreezeFrom, SeaBreezeMost, SeaBreezeTo, LandBreezeFrom, LandBreezeMost, LandBreezeTo };

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "the sea breeze to wind level {0:0.##} from {1:0.##} h, strongest at {2:0.##} h, to {3:0.##} h, the land breeze to {4:0.##} from {5:0.##} h, strongest at {6:0.##} h, to {7:0.##} h, {8:0.##} km out",
            p[SeaBreeze], p[SeaBreezeFrom], p[SeaBreezeMost], p[SeaBreezeTo], p[LandBreeze], p[LandBreezeFrom], p[LandBreezeMost], p[LandBreezeTo], p[BreezeKm]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s)
        {
            var here = At(seed, place, pace.HourAt(world, hourShift, place), pace);
            return here.share * Mathf.Max(here.sea, here.land);
        }
    }

    public struct Here
    {
        public Vector2 breeze;
        public float sea, land, share;
        public IslandSeen island;
        public float fromShore;
    }

    public static float Share(IslandSeen.Kind kind) => kind switch
    {
        IslandSeen.Kind.High => 1f,
        IslandSeen.Kind.Atoll => 0.5f,
        IslandSeen.Kind.Cay => 0.5f,
        _ => 0f,
    };

    public static float Speed(float level)
    {
        var at = SeaWeather.Speeds;
        if (level <= 0f) return 0f;
        int i = Mathf.Min((int)level, at.Length - 2);
        float within = level - i;
        return i == 0 ? at[1] * within : Mathf.Lerp(at[i], at[i + 1], within);
    }

    public static float SeaShape(float hour, PaceSettings p) => Hump(hour, p[SeaBreezeFrom], p[SeaBreezeMost], p[SeaBreezeTo]);

    public static float LandShape(float hour, PaceSettings p) => Hump(hour, p[LandBreezeFrom], p[LandBreezeMost], p[LandBreezeTo]);

    public static float Hump(float hour, float from, float most, float to)
    {
        float span = Mathf.Repeat(to - from, 24f), peak = Mathf.Repeat(most - from, 24f), x = Mathf.Repeat(hour - from, 24f);
        if (span <= 0f || x >= span) return 0f;
        peak = Mathf.Clamp(peak, 0.01f, span - 0.01f);
        float s = x < peak ? S(0f, peak, x) : S(span, peak, x);
        return Mathf.Sqrt(Mathf.Sqrt(s));
    }

    public static float Front(float hour, float from, float most, float to)
    {
        float span = Mathf.Repeat(to - from, 24f), peak = Mathf.Repeat(most - from, 24f), x = Mathf.Repeat(hour - from, 24f);
        if (span <= 0f || x >= span) return 0f;
        return S(0f, Mathf.Clamp(peak, 0.01f, span), x);
    }

    public static float Reach(float fromShore, PaceSettings p) => p[BreezeKm] <= 0f ? 0f : 1f - S(FullFor * p[BreezeKm] * 1000f, p[BreezeKm] * 1000f, Mathf.Max(fromShore, 0f));

    public static float Yields(float weatherLevel) => 1f - S(YieldsFrom, GoneAt, weatherLevel);

    public static float Stilled(float storm) => 1f - S(0.1f, 0.5f, storm);

    public static float ShoreRadius(IslandSeen plan) => plan.Extent.ShoreRadius;

    public static Vector2 Local(IslandSeen plan, Vector2 xz) => plan.Extent.Local(xz);

    public static float FromShore(IslandSeen plan, Vector2 xz) => Local(plan, xz).magnitude - ShoreRadius(plan);

    [System.ThreadStatic] static List<IslandSeen> near;

    public static float Heat(Vector2 xz, float cloud = 0f)
    {
        float swing = Warmth.DaySwing(xz.y, Warmth.Ground.Island);
        float byPlace = Mathf.Clamp(swing / Warmth.DaySwing(World.HomeCentre.y, Warmth.Ground.Island), 0f, HottestHeat) * S(ColdFrom, WarmFrom, Warmth.DailyMean(xz.y));
        float underCloud = swing > 0f ? Warmth.DaySwing(xz.y, Warmth.Ground.Island, cloud) / swing : 1f;
        return Mathf.Lerp(1f, byPlace * underCloud, S(Fog.HomeWatersFrom, Fog.HomeWatersTo, Mathf.Abs(xz.y - World.HomeCentre.y)));
    }

    public static Here At(int seed, Vector2 xz, float hour, PaceSettings p, float cloud = 0f)
    {
        var here = new Here { fromShore = float.MaxValue };
        float heat = Heat(xz, cloud);
        float sea = Speed(p[SeaBreeze]) * SeaShape(hour, p) * heat, land = Speed(p[LandBreeze]) * LandShape(hour, p) * heat;
        here.sea = SeaShape(hour, p) * Mathf.Min(heat, 1f);
        here.land = LandShape(hour, p) * Mathf.Min(heat, 1f);
        if ((sea <= 0f && land <= 0f) || p[BreezeKm] <= 0f) return here;
        near ??= new List<IslandSeen>();
        IslandsSeen.NearInWorld(seed, xz, p[BreezeKm] * 1000f, near);
        float best = float.MaxValue;
        foreach (var plan in near)
            if (Share(plan.kind) > 0f) best = Mathf.Min(best, FromShore(plan, xz));
        Vector2 sum = Vector2.zero;
        float weights = 0f, shares = 0f;
        foreach (var plan in near)
        {
            float share = Share(plan.kind);
            if (share <= 0f) continue;
            float d = FromShore(plan, xz);
            float w = Mathf.Exp(-(d - best) / Nearer);
            float reach = share * Reach(d, p);
            var way = Offshore(plan, xz);
            float inland = S(0f, 0.5f * ShoreRadius(plan), Local(plan, xz).magnitude);
            sum += w * reach * inland * (land - sea) * way;
            shares += w * reach;
            weights += w;
            if (d < here.fromShore)
            {
                here.fromShore = d;
                here.island = plan;
            }
        }
        if (weights <= 0f) return here;
        here.breeze = sum;
        here.share = Mathf.Min(shares, 1f);
        return here;
    }

    public static Vector2 Of(IslandSeen plan, Vector2 xz, float hour, PaceSettings p)
    {
        float share = Share(plan.kind) * Reach(FromShore(plan, xz), p) * Heat(xz);
        var way = Offshore(plan, xz);
        if (share <= 0f || way == Vector2.zero) return Vector2.zero;
        float land = Speed(p[LandBreeze]) * LandShape(hour, p), sea = Speed(p[SeaBreeze]) * SeaShape(hour, p);
        return share * S(0f, 0.5f * ShoreRadius(plan), Local(plan, xz).magnitude) * (land - sea) * way;
    }

    public static Vector2 Offshore(IslandSeen plan, Vector2 xz)
    {
        var e = plan.Extent;
        var d = xz - e.centre;
        if (d.sqrMagnitude < 1e-6f) return Vector2.zero;
        if (e.stretch == 1f) return d.normalized;
        var along = new Vector2(Mathf.Cos(e.turn), Mathf.Sin(e.turn));
        var across = new Vector2(-along.y, along.x);
        var outward = Vector2.Dot(d, along) / (e.stretch * e.stretch) * along + Vector2.Dot(d, across) * across;
        return outward.normalized;
    }

    public static Vector2 Blow(Vector2 weather, float storm, Here here, float calm = 0f)
    {
        float k = Yields(WeatherCells.Strength(weather.magnitude)) * Stilled(storm) * (1f - calm);
        if (k <= 0f || here.share <= 0f) return weather;
        float shift = Mathf.Max(here.sea, here.land);
        return weather * (1f - TakesHalf * here.share * shift * k) + here.breeze * k;
    }

    public static float ShareIn(Vector2 weather, float storm, Here here, float calm = 0f)
    {
        float k = Yields(WeatherCells.Strength(weather.magnitude)) * Stilled(storm) * (1f - calm);
        if (k <= 0f || here.share <= 0f) return 0f;
        float breeze = here.breeze.magnitude * k, own = weather.magnitude * (1f - TakesHalf * here.share * Mathf.Max(here.sea, here.land) * k);
        return breeze + own > 1e-4f ? breeze / (breeze + own) : 0f;
    }

    public static Vector2 Blow(int seed, Vector2 weather, float storm, Vector2 xz, float hour, PaceSettings p) =>
        Blow(weather, storm, At(seed, xz, hour, p));

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
