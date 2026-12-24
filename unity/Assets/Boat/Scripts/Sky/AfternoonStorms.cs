using System.Collections.Generic;
using UnityEngine;

// Afternoon thunderstorms over hot islands (W25, D57; the study docs/design/studies/temperature-and-ice.md, section 6): a high island whose afternoon air is hot builds a tower over itself from late morning, storms with showers and lightning from 14 to 17 h of its own hour and is gone by dusk, on the days the seed picks, more of them the hotter it is. Each storm site of the lattice owns the islands nearest it and raises its hottest high one's storm beside its own schedule; none in the home waters, the home lane or the stormy seas, and none before the first hour of play is over. A pure function of the seed, the clock, the place and the pace (D2).
public static class AfternoonStorms
{
    public const float AirFrom = 34f, AirFull = 39f, FirstDays = 3f;

    public static readonly WeatherSetting Share = new("afternoonShare", 0.5f, 0f, 1f, "the share of the hottest high islands' afternoons with a thunderstorm (0 takes them away)", "afternoons {0:0.##}", 0.1f);
    public const float TowersFrom = 10.5f, StormFrom = 14f, StormTo = 17f, GoneBy = 18.5f;
    public const float LeastSize = 0.35f, MostSize = 0.7f, Ramp = 0.5f;
    const long DayKey = 1L << 11;
    const int SaltDay = 21, SaltSize = 22;

    public static float AfternoonAir(Vector2 island) => Warmth.DailyMean(island.y) + Warmth.DaySwing(island.y, Warmth.Ground.Island);

    public static float Heat(Vector2 island) => S(AirFrom, AirFull, AfternoonAir(island));

    public static bool Builds(IslandSeen.Kind kind) => kind == IslandSeen.Kind.High || kind == IslandSeen.Kind.Tall;

    [System.ThreadStatic] static Dictionary<long, Isle> owned;
    [System.ThreadStatic] static int ownedSeed;
    [System.ThreadStatic] static List<IslandSeen> near;

    public struct Isle
    {
        public bool any;
        public Vector2 at;
        public float heat;
    }

    public static Isle Owned(int seed, long c, long j)
    {
        if (owned == null || ownedSeed != seed) { owned = new Dictionary<long, Isle>(); ownedSeed = seed; }
        long k = c * 4096L + j;
        if (owned.TryGetValue(k, out var isle)) return isle;
        isle = Find(seed, c, j);
        owned[k] = isle;
        return isle;
    }

    static Isle Find(int seed, long c, long j)
    {
        var isle = new Isle();
        var lattice = new Vector2((float)((c + j * 0.5) * Storms.Spacing), (float)(j * Storms.Spacing * 0.8660254f));
        if (Heat(lattice) <= 0f && Heat(lattice + new Vector2(0f, -Storms.Spacing)) <= 0f) return isle;
        near ??= new List<IslandSeen>();
        IslandsSeen.NearInWorld(seed, lattice, Storms.Spacing, near);
        float best = -1f;
        foreach (var plan in near)
        {
            if (!Builds(plan.kind) || !Storms.Owns(c, j, plan.centre)) continue;
            float heat = Heat(plan.centre);
            if (heat <= 0f || heat + plan.peak * 1e-4f <= best) continue;
            best = heat + plan.peak * 1e-4f;
            isle = new Isle { any = true, at = plan.centre, heat = heat };
        }
        return isle;
    }

    public static double LocalDays(double clock, PaceSettings pace, float hourShift, float x) =>
        pace.Sun.SkyDays((clock - Storms.Clock(pace.Weather(0.0), pace)) / pace.DaySeconds + (pace.startHour + hourShift) / 24.0 + Warmth.DaysEast(x));

    public static bool Comes(int seed, long c, long j, long day, float chance, double firstDay) =>
        day >= firstDay && Seeded.Storm(seed, c, j, DayKey + day, SaltDay) < chance;

    public static float SizeOf(int seed, long c, long j, long day, float dial) =>
        Mathf.Clamp01(Mathf.Lerp(LeastSize, MostSize, Seeded.Storm(seed, c, j, DayKey + day, SaltSize)) * dial);

    public static void Raise(int seed, long i, long c, long j, double clock, PaceSettings pace, float hourShift, float kept, float dial, ref Storms.Site site, WeatherCells.Systems into = null)
    {
        float share = pace[Share];
        if (kept <= 0f || dial <= 0f || share <= 0f) return;
        var isle = Owned(seed, c, j);
        if (!isle.any) return;
        double days = LocalDays(clock, pace, hourShift, isle.at.x);
        long day = (long)System.Math.Floor(days);
        float hour = (float)((days - day) * 24.0);
        if (hour < TowersFrom - Ramp || hour > GoneBy) return;
        double firstDay = FirstDays + (pace.startHour + hourShift) / 24.0 + Warmth.DaysEast(isle.at.x);
        if (!Comes(seed, c, j, day, isle.heat * share * kept, System.Math.Ceiling(firstDay))) return;
        float size = SizeOf(seed, c, j, day, dial);
        float storm = S(StormFrom - Ramp, StormFrom, hour) * S(StormTo + Ramp, StormTo, hour);
        float towers = S(TowersFrom - Ramp, StormFrom - Ramp, hour) * S(GoneBy, StormTo + Ramp, hour);
        var sun = pace.Sun;
        float over = sun.ClockHoursBetween(StormFrom, StormTo) / 24f * (float)pace.DaySeconds, u = sun.ClockHoursBetween(StormFrom, hour) / 24f * (float)pace.DaySeconds, ramp = sun.On ? sun.ClockHoursBetween(StormFrom - Ramp, StormFrom) : Ramp;
        if (into != null) GustFront.Lay(into, isle.at + new Vector2((float)((i - c) * Storms.Spacing), 0f), Vector2.zero, size, S(StormTo + Ramp, StormTo, hour), u + GustFront.RunsOutBefore(size, pace[GustFront.Lead], ramp / 24f * (float)pace.DaySeconds));
        var at = isle.at + new Vector2((float)((i - c) * Storms.Spacing), 0f);
        var disc = new Storms.Disc { at = at, from = at, to = at, size = size, storm = storm, towers = towers, flash = Storms.Flash(size, storm * Storms.Heart(u, over), towers), key = Storms.KeyOf(seed, c, j, DayKey + day) };
        float rank = disc.Rank;
        if (rank <= site.other.Rank) return;
        if (rank <= site.Own.Rank)
        {
            site.other = disc;
            return;
        }
        site.other = site.Own;
        site.Own = disc;
        site.overheadAt = clock - u;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
