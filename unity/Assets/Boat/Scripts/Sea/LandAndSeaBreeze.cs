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
    public const float YieldsFrom = 2f, GoneAt = 4f, Nearer = 250f, TakesHalf = 0.5f, FullFor = 0.25f;

    public struct Here
    {
        public Vector2 breeze;
        public float sea, land, share;
        public IslandPlan island;
        public float fromShore;
    }

    public static float Share(IslandKind kind) => kind switch
    {
        IslandKind.High => 1f,
        IslandKind.Atoll => 0.5f,
        IslandKind.Cay => 0.5f,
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

    public static float SeaShape(float hour, PaceSettings p) => Hump(hour, p.seaBreezeFrom, p.seaBreezeMost, p.seaBreezeTo);

    public static float LandShape(float hour, PaceSettings p) => Hump(hour, p.landBreezeFrom, p.landBreezeMost, p.landBreezeTo);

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

    public static float Reach(float fromShore, PaceSettings p) => p.breezeKm <= 0f ? 0f : 1f - S(FullFor * p.breezeKm * 1000f, p.breezeKm * 1000f, Mathf.Max(fromShore, 0f));

    public static float Yields(float weatherLevel) => 1f - S(YieldsFrom, GoneAt, weatherLevel);

    public static float Stilled(float storm) => 1f - S(0.1f, 0.5f, storm);

    public static float ShoreRadius(IslandPlan plan) => plan.radius > 0f ? plan.radius : plan.reefAt;

    public static Vector2 Local(IslandPlan plan, Vector2 xz)
    {
        var d = xz - plan.centre;
        float ct = Mathf.Cos(plan.turn), st = Mathf.Sin(plan.turn);
        return new Vector2((d.x * ct + d.y * st) / plan.stretch, -d.x * st + d.y * ct);
    }

    public static float FromShore(IslandPlan plan, Vector2 xz) => Local(plan, xz).magnitude - ShoreRadius(plan);

    [System.ThreadStatic] static List<IslandPlan> near;

    public static Here At(int seed, Vector2 xz, float hour, PaceSettings p)
    {
        var here = new Here { fromShore = float.MaxValue };
        float sea = Speed(p.seaBreeze) * SeaShape(hour, p), land = Speed(p.landBreeze) * LandShape(hour, p);
        here.sea = SeaShape(hour, p);
        here.land = LandShape(hour, p);
        if ((sea <= 0f && land <= 0f) || p.breezeKm <= 0f) return here;
        near ??= new List<IslandPlan>();
        IslandPlan.Near(seed, xz, p.breezeKm * 1000f, near);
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
            var off = xz - plan.centre;
            float r = off.magnitude;
            var way = r > 1e-3f ? off / r : Vector2.zero;
            float inland = S(0f, 0.5f * ShoreRadius(plan), r);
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

    public static Vector2 Of(IslandPlan plan, Vector2 xz, float hour, PaceSettings p)
    {
        float share = Share(plan.kind) * Reach(FromShore(plan, xz), p);
        var off = xz - plan.centre;
        float r = off.magnitude;
        if (share <= 0f || r < 1e-3f) return Vector2.zero;
        float land = Speed(p.landBreeze) * LandShape(hour, p), sea = Speed(p.seaBreeze) * SeaShape(hour, p);
        return share * S(0f, 0.5f * ShoreRadius(plan), r) * (land - sea) * (off / r);
    }

    public static Vector2 Blow(Vector2 weather, float storm, Here here)
    {
        float k = Yields(WeatherCells.Strength(weather.magnitude)) * Stilled(storm);
        if (k <= 0f || here.share <= 0f) return weather;
        float shift = Mathf.Max(here.sea, here.land);
        return weather * (1f - TakesHalf * here.share * shift * k) + here.breeze * k;
    }

    public static Vector2 Blow(int seed, Vector2 weather, float storm, Vector2 xz, float hour, PaceSettings p) =>
        Blow(weather, storm, At(seed, xz, hour, p));

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
