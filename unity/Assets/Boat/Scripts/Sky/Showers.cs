using System.Collections.Generic;
using UnityEngine;

// The showers of a fair afternoon (GLOSSARY; the brief of 2026-12-23, a sunset one can watch, and showers): over the open sea some of the heaped clouds grow tall and dark in the afternoon and rain for two to five minutes on a patch 1.8 to 3 km wide, which drifts downwind with its cloud, so a crew sees it come over the water as a grey veil under one cloud and can sail round it. Its sign is the cloud itself, tall for Grows seconds before its first drop. Each site of a lattice (showerKm apart) has at most one an afternoon: the seed says on which afternoons any come (DryDays have none), at which sites (showers), where, at what hour of the sky's own, how wide and how long. It stands only where the sky has heaped clouds (Heaped: not in dry clear air, not under a deck, a front's rain or a storm), none is born over an island, and none begins in a world's first QuietMinutes. The fogs and the calms are planned without them. A pure function of the seed, the clock, the place and the pace (D2).
public static class Showers
{
    public static readonly WeatherSetting Share = new("showers", 0.8f, 0f, 1f, "the share of the sea's places with a shower on a showery afternoon (0 takes them away)", "showers {0:0.##}", 0.05f);
    public static readonly WeatherSetting Apart = new("showerKm", 3.5f, 2f, 20f, "how far apart the places are that may have one, in km", "{0:0.#} km apart", 1f);

    public const float FromHour = 12.5f, ToHour = 17.5f, DryDays = 0.2f, QuietMinutes = 30f;
    public const float LeastSeconds = 120f, MostSeconds = 300f, LeastRadius = 900f, MostRadius = 1500f;
    public const float Grows = 120f, Begins = 80f, Ends = 80f, Shrinks = 90f, Drift = 8f, Edge = 650f;
    public const float Heavy = 1f, Darkness = 1f, Tall = 0.55f, Damp = 0.62f, SeenWithin = 30000f, OffLand = 500f, LooksForLand = 7000f;
    const float DryFrom = 0.3f, DryTo = 0.38f, DeckFrom = 0.8f, DeckTo = 0.9f, GreyFrom = 0.35f, GreyTo = 0.55f;
    const long DayKey = 1L << 14;
    const int SaltDay = 30, SaltComes = 31, SaltEast = 32, SaltNorth = 33, SaltHour = 34, SaltWide = 35, SaltLasts = 36;

    static readonly Kind kind = new();

    public static WeatherKind Weather => kind;

    public sealed class Kind : WeatherKind
    {
        static readonly WeatherSign[] signs = { new("a heap grown tall and dark", Grows, 0.5f, true, true) };

        public override string Name => "showers";

        public override int Order => 45;

        public override WeatherSetting[] Settings => new[] { Share, Apart, CloudsBreathe.On };

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => Grows;

        public override string Say(PaceSettings p) => p[Share] > 0f ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "showers on fair afternoons at {0:0.##} of the places {1:0.#} km apart", p[Share], p[Apart]) : null;

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s)
        {
            WeatherCells.Now(seed, pace.Weather(world), pace, place, s, WeatherAhead.Near, hourShift);
            return WeatherCells.At(seed, place, Drifted(seed, pace.Weather(world)), s).shower;
        }

        public override SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s) => (at, into) =>
        {
            WeatherCells.Now(seed, pace.Weather(at), pace, place, s, WeatherAhead.Near + MostSeconds * Drift);
            into[0] = 0f;
            for (int k = 0; k < s.showerCount; k++)
                if ((s.showers[k].at - place).magnitude < s.showers[k].radius + (Grows + MostSeconds) * Drift) into[0] = Mathf.Max(into[0], s.showers[k].grown);
        };
    }

    public struct Shower
    {
        public Vector2 at;
        public float radius, grown, rain, since, shown;
        public double begins, ends;
    }

    static Vector2 Drifted(int seed, double weather)
    {
        var by = WeatherCells.Steering(seed) * Drift;
        return new Vector2((float)(by.x * weather), (float)(by.y * weather));
    }

    public static float Spacing(PaceSettings pace) => World.Fit(Mathf.Max(pace[Apart], Apart.least) * CloudsBreathe.Farther(pace) * 1000f);

    public static bool Showery(int seed, long day) => Seeded.Storm(seed, 0, 0, DayKey + day, SaltDay) >= DryDays;

    public static void Gather(int seed, double weather, PaceSettings pace, Vector2 around, float radius, WeatherCells.Systems into, float hourShift)
    {
        into.showerCount = 0;
        into.breathes = pace[CloudsBreathe.On];
        float share = pace[Share];
        if (share <= 0f || pace.weatherPace <= 0f || double.IsNaN(weather)) return;
        double clock = Storms.Clock(weather, pace);
        if (clock < QuietMinutes * 60.0 - CloudsBreathe.Grows(pace)) return;
        float longer = CloudsBreathe.Longer(pace), grows = CloudsBreathe.Grows(pace), most = longer * MostSeconds, after = Mathf.Max(Shrinks, CloudsBreathe.After(pace)), beyond = CloudsBreathe.Beyond(pace);
        float spacing = Spacing(pace), row = spacing * 0.8660254f, reach = Mathf.Min(radius, SeenWithin) + beyond + MostRadius + (grows + most + after) * Drift + 0.5f * spacing;
        double dayFrom = (pace.startHour + hourShift) / 24.0 - Storms.Clock(pace.Weather(0.0), pace) / pace.DaySeconds;
        var sun = pace.Sun;
        var drift = WeatherCells.Steering(seed) * Drift;
        long j0 = (long)System.Math.Floor((around.y - reach) / row), j1 = (long)System.Math.Ceiling((around.y + reach) / row);
        for (long j = j0; j <= j1; j++)
        {
            long i0 = (long)System.Math.Floor((around.x - reach) / spacing - j * 0.5), i1 = (long)System.Math.Ceiling((around.x + reach) / spacing - j * 0.5);
            for (long i = i0; i <= i1; i++)
            {
                long c = World.Column(i, j * 0.5, spacing, World.CellsAround(spacing));
                double x = (c + j * 0.5) * spacing, east = Warmth.DaysEast((float)x);
                var round = new Vector2((float)((i - c) * spacing), 0f);
                long day = (long)System.Math.Floor(sun.SkyDays((clock - most - after) / pace.DaySeconds + dayFrom + east));
                for (long d = day; d <= day + (longer > 1f ? 2 : 1); d++)
                {
                    double noon = d + FromHour / 24.0;
                    if ((sun.ClockDays(noon) - dayFrom - east) * pace.DaySeconds - grows > clock) break;
                    if ((sun.ClockDays(d + ToHour / 24.0) - dayFrom - east) * pace.DaySeconds + most + after < clock) continue;
                    if (!Showery(seed, d) || Seeded.Storm(seed, c, j, DayKey + d, SaltComes) >= share) continue;
                    double hour = Mathf.Lerp(FromHour, ToHour, Seeded.Storm(seed, c, j, DayKey + d, SaltHour));
                    double begins = (sun.ClockDays(d + hour / 24.0) - dayFrom - east) * pace.DaySeconds;
                    float lasts = longer * Mathf.Lerp(LeastSeconds, MostSeconds, Seeded.Storm(seed, c, j, DayKey + d, SaltLasts)), u = (float)(clock - begins);
                    if (u <= -grows || u >= lasts + after || begins < QuietMinutes * 60.0) continue;
                    var born = new Vector2((float)x + (Seeded.Storm(seed, c, j, DayKey + d, SaltEast) - 0.5f) * 0.7f * spacing, (float)(j * row) + (Seeded.Storm(seed, c, j, DayKey + d, SaltNorth) - 0.5f) * 0.7f * row);
                    var at = born + round + drift * (float)(u * pace.weatherPace);
                    float wide = Mathf.Lerp(LeastRadius, MostRadius, Seeded.Storm(seed, c, j, DayKey + d, SaltWide));
                    if ((at - around).sqrMagnitude > (radius + wide + Edge + beyond) * (radius + wide + Edge + beyond) || OverLand(seed, born)) continue;
                    Lay(into, new Shower
                    {
                        at = at, radius = wide, begins = begins, ends = begins + lasts, since = u,
                        grown = S(-grows, -0.4f * grows, u) * S(lasts + Shrinks, lasts, u),
                        rain = S(0f, Begins, u) * S(lasts, lasts - Ends, u),
                    });
                }
            }
        }
    }

    static void Lay(WeatherCells.Systems into, Shower shower)
    {
        into.showers ??= new Shower[32];
        if (into.showerCount == into.showers.Length) System.Array.Resize(ref into.showers, into.showers.Length * 2);
        into.showers[into.showerCount++] = shower;
    }

    [System.ThreadStatic] static Dictionary<(int seed, int x, int y), bool> landed;
    [System.ThreadStatic] static List<IslandSeen> near;

    static bool OverLand(int seed, Vector2 born)
    {
        landed ??= new Dictionary<(int, int, int), bool>();
        var key = (seed, Mathf.RoundToInt(born.x), Mathf.RoundToInt(born.y));
        if (landed.TryGetValue(key, out bool over)) return over;
        if (landed.Count > 8192) landed.Clear();
        near ??= new List<IslandSeen>();
        IslandsSeen.NearInWorld(seed, born, LooksForLand, near);
        foreach (var isle in near)
        {
            var extent = isle.Extent;
            over |= World.Distance(extent.centre, born) < Mathf.Max(extent.LandReach, extent.ShoreRadius) + OffLand;
        }
        return landed[key] = over;
    }

    public static float Heaped(WeatherCells.Local l) =>
        S(DryFrom, DryTo, l.humidity) * S(DeckTo, DeckFrom, l.humidity) * S(GreyTo, GreyFrom, Mathf.Max(l.overcast, Mathf.Max(l.stratus, Mathf.Max(l.mid, l.rainSheet))));

    public static void Add(Vector2 xz, WeatherCells.Systems s, ref WeatherCells.Local l)
    {
        if (s.showerCount == 0) return;
        float grown = 0f, rain = 0f;
        for (int k = 0; k < s.showerCount; k++)
        {
            var c = s.showers[k];
            float apart = (xz - c.at).sqrMagnitude;
            if (apart >= (c.radius + Edge) * (c.radius + Edge)) continue;
            float r = Mathf.Sqrt(apart), within = S(c.radius + Edge, c.radius - Edge, r);
            grown = Mathf.Max(grown, c.grown * within);
            rain = Mathf.Max(rain, c.rain * within);
        }
        if (grown <= 0f && rain <= 0f) return;
        float heaped = Heaped(l);
        if (heaped <= 0f) return;
        l.shower = rain * heaped;
        l.tops = Mathf.Max(l.tops, Tall * grown * heaped);
        l.humidity = Mathf.Lerp(l.humidity, Mathf.Max(l.humidity, Damp), grown * heaped);
        l.rainSheet = Mathf.Max(l.rainSheet, Heavy * l.shower);
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
