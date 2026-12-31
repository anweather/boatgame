using System.Collections.Generic;
using UnityEngine;

// Calm (B59, GLOSSARY): now and then the wind dies away over a region and the sea goes still, about once every calmDays at a place, for calmLeast to calmMost minutes. The calms stand over the sites of a triangular lattice fixed in the world (calmKm apart, each site nudged by the seed), and a place belongs to its nearest site, so a calm covers that site's own ground, about calmKm across, and fades out over Edge beyond it. Each site has one calm in each of its periods, at a moment fixed by the seed but moved to the nearest stretch of the period with no storm overhead or coming at its middle (no storm's sign there from before its own signs to after the wind is back), and none at all if there is no such stretch; and at any place the calm gives way to a storm's signs, so a calm never meets a storm. Its signs, in order, from calmSignMinutes before: the wind easing step by step (three steps, a fifth of its strength left before the last), said as two signs, the wind easing and easing again (B438: the clouds standing still was a third, never drawn, and is taken out until the sky draws it); then the wind is dead (and the sea's own floor of wind with it); after it the wind comes back as a gust, half as strong again for a moment, that eases to the weather's own over Returns. It scales the weather's own wind and the land and sea breezes (WeatherCells.Wind, LandAndSeaBreeze.Blow), so the sea's memory of the wind goes still with it; the starting wind (B35) still wins until the crew has landed, and the forced storm and a bench view's held weather have none. A pure function of the seed, the clock, the place and the settings (D2), the same in the .NET build (core/). Each site's plan is kept per thread against the whole pace, the weather's start and the starting hour with it, because a hot site's noon is read on the world's clock (B436).
public static class Calm
{
    public static readonly WeatherSetting CalmDays = new("calmDays", 2f, 0f, 100f, "days between calms over a place (0 takes them away)", "calm every {0:0.##} d", 0.5f);
    public static readonly WeatherSetting CalmLeast = new("calmLeast", 4f, 0.5f, 60f, "the shortest a calm's dead wind lasts, in minutes", "calm {0:0.#} min", 1f);
    public static readonly WeatherSetting CalmMost = new("calmMost", 8f, 0.5f, 60f, "the longest a calm's dead wind lasts, in minutes", "to {0:0.#} min", 1f);
    public static readonly WeatherSetting CalmSignMinutes = new("calmSignMinutes", 4f, 1f, 30f, "how long the wind eases, step by step, before a calm, in minutes", "eases {0:0.#} min", 0.5f);
    public static readonly WeatherSetting CalmKm = new("calmKm", 9f, 2f, 50f, "how far apart the calms' regions' middles are, in km (each region about so wide)");

    public const float StillAt = 0.95f, Returns = 120f, GustRises = 50f, GustMost = 0.5f, StepTakes = 20f, Edge = 2000f, Look = 30f, StormFrom = 0.1f, StormWins = 0.7f, WindFrom = 8f, WindGives = 10f, WindWins = 16f;

    static readonly float[] Eased = { 0.3f, 0.25f, 0.25f, 0.2f };

    static readonly Spells spells = new();

    public static WeatherKind Weather => spells;

    public sealed class Spells : WeatherKind
    {
        static readonly WeatherSign[] signs =
        {
            new("the wind eases", 1f, 0.2f, true, true),
            new("the wind eases again", 1f / 3f, 0.7f, true, true),
        };

        public override string Name => "calm";

        public override int Order => 50;

        public override WeatherSetting[] Settings => new[] { CalmDays, CalmLeast, CalmMost, CalmSignMinutes, CalmKm };

        public override float Over => StillAt;

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => pace[CalmSignMinutes] * 60f;

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "a calm every {0:0.##} days for {1:0.##} to {2:0.##} min with {3:0.##} min of signs, {4:0.#} km across", p[CalmDays], p[CalmLeast], p[CalmMost], p[CalmSignMinutes], p[CalmKm]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => At(seed, place, pace.Weather(world), pace, hourShift, s);

        public override SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s) => (at, into) =>
        {
            float c = At(seed, place, pace.Weather(at), pace, 0f, s);
            into[0] = c;
            into[1] = c;
        };
    }

    public static float Level(float factor) => Mathf.Clamp01(1f - factor);

    public static float At(int seed, Vector2 place, double weather, PaceSettings pace, float hourShift, WeatherCells.Systems s)
    {
        if (Regional(seed, place, weather, pace, hourShift) == 1f) return 0f;
        WeatherCells.Now(seed, weather, pace, place, s, WeatherAhead.Near, hourShift);
        WeatherCells.Wind(seed, place, s, out _, out float calm);
        return calm;
    }

    public static float Factor(int seed, Vector2 xz, double weather, PaceSettings pace, float hourShift, WeatherCells.Systems storms, float own)
    {
        float f = Regional(seed, xz, weather, pace, hourShift);
        if (f == 1f) return 1f;
        float keep = (1f - S(0f, StormWins, StormNear(seed, xz, weather, pace, storms, hourShift))) * (1f - S(WindGives, WindWins, own));
        return 1f - (1f - f) * keep;
    }

    public static float Regional(int seed, Vector2 xz, double weather, PaceSettings pace, float hourShift = 0f)
    {
        if (double.IsNaN(weather) || pace[CalmDays] <= 0f || pace.weatherPace <= 0f) return 1f;
        xz = World.Wrap(xz);
        double clock = Storms.Clock(weather, pace), period = Period(pace);
        float spacing = Spacing(pace), row = spacing * 0.8660254f;
        float fj = xz.y / row;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(xz.x / spacing - fj * 0.5f);
        int own = 0;
        float d1 = float.MaxValue, d2 = float.MaxValue;
        var d = distances ??= new float[9];
        var at = places ??= new Vector2[9];
        for (int k = 0; k < 9; k++)
        {
            at[k] = Where(seed, ci - 1 + k % 3, cj - 1 + k / 3, spacing);
            d[k] = (at[k] - xz).magnitude;
            if (d[k] < d1)
            {
                d2 = d1;
                d1 = d[k];
                own = k;
            }
            else if (d[k] < d2) d2 = d[k];
        }
        float f = 1f;
        bool away = PlansAway.Here;
        for (int k = 0; k < 9; k++)
        {
            float w = k == own ? S(-Edge, Edge, d2 - d1) : S(-Edge, Edge, d1 - d[k]);
            if (away && (k == own || d1 - d[k] > -Edge - 2f * PlansAway.AheadMetres)) AskAhead(seed, ci - 1 + k % 3, cj - 1 + k / 3, clock, period, spacing, pace, hourShift);
            if (w <= 0f) continue;
            long j = cj - 1 + k / 3, i = Column(ci - 1 + k % 3, j, spacing);
            double phase = (((i - j) % 3 + 3) % 3) / 3.0;
            long g0 = (long)System.Math.Floor(clock / period - phase);
            var when = Plan(seed, i, j, g0, Where(seed, i, j, spacing), pace, hourShift);
            if (double.IsNaN(when.start)) continue;
            float site = Shape((float)(clock - when.start), when.lasts, pace[CalmSignMinutes] * 60f);
            if (site != 1f) f *= 1f - w * (1f - site);
        }
        return f;
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Key, bool> asked = new();

    static void AskAhead(int seed, long column, long j, double clock, double period, float spacing, PaceSettings pace, float hourShift)
    {
        long i = Column(column, j, spacing);
        double phase = (((i - j) % 3 + 3) % 3) / 3.0;
        long now = (long)System.Math.Floor(clock / period - phase), next = (long)System.Math.Floor((clock + PlansAway.AheadSeconds) / period - phase);
        for (long g = now; g <= next; g++)
        {
            var key = new Key(seed, i, j, g, kept.Of(pace), hourShift);
            if (!known.ContainsKey(key)) Ask(key, seed, i, j, g, Where(seed, i, j, spacing), pace, hourShift);
        }
    }

    static void Ask(Key key, int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift) =>
        PlansAway.Give(asked, key, () => Plan(seed, i, j, g, site, pace, hourShift));

    public static Vector2 SiteOf(int seed, Vector2 xz, PaceSettings pace)
    {
        var wrapped = World.Wrap(xz);
        return SiteNear(seed, wrapped, pace) + new Vector2(xz.x - wrapped.x, 0f);
    }

    static Vector2 SiteNear(int seed, Vector2 xz, PaceSettings pace)
    {
        float spacing = Spacing(pace), fj = xz.y / (spacing * 0.8660254f);
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(xz.x / spacing - fj * 0.5f);
        var best = Vector2.zero;
        float near = float.MaxValue;
        for (int k = 0; k < 9; k++)
        {
            var at = Where(seed, ci - 1 + k % 3, cj - 1 + k / 3, spacing);
            if ((at - xz).magnitude < near)
            {
                near = (at - xz).magnitude;
                best = at;
            }
        }
        return best;
    }

    public static float Shape(float u, float lasts, float eases)
    {
        if (u < -eases || u > lasts + Returns) return 1f;
        if (u < 0f)
            return 1f - Eased[0] * S(-eases, -eases + StepTakes, u) - Eased[1] * S(-2f * eases / 3f, -2f * eases / 3f + StepTakes, u)
                - Eased[2] * S(-eases / 3f, -eases / 3f + StepTakes, u) - Eased[3] * S(-StepTakes, 0f, u);
        if (u <= lasts) return 0f;
        return S(lasts, lasts + GustRises, u) * (1f + GustMost * (1f - S(lasts + GustRises, lasts + Returns, u)));
    }

    public static double Period(PaceSettings pace) => pace[CalmDays] * pace.DaySeconds;

    public static float Spacing(PaceSettings pace) => World.Fit(Mathf.Max(pace[CalmKm], 0.5f) * 1000f);

    static long Column(long i, long j, float spacing) => World.Column(i, j * 0.5, spacing, World.CellsAround(spacing));

    public struct Planned
    {
        public double start;
        public float lasts;
    }

    static readonly PaceKept.For kept = new(RuiningStorm.Without);

    readonly struct Key : System.IEquatable<Key>
    {
        readonly int seed;
        readonly long i, j, g;
        readonly float hourShift;
        readonly PaceKept pace;

        public Key(int seed, long i, long j, long g, PaceKept pace, float hourShift)
        {
            this.seed = seed;
            this.hourShift = hourShift;
            this.i = i;
            this.j = j;
            this.g = g;
            this.pace = pace;
        }

        public bool Equals(Key o) => seed == o.seed && i == o.i && j == o.j && g == o.g && hourShift == o.hourShift && ReferenceEquals(pace, o.pace);

        public override bool Equals(object o) => o is Key k && Equals(k);

        public override int GetHashCode() => System.HashCode.Combine(seed, i, j, g, hourShift, pace.number);
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Key, Planned> known = new();
    static readonly System.Collections.Concurrent.ConcurrentDictionary<Key, System.Lazy<Planned>> planning = new();
    static int plansMade, keptFrom;

    public static int PlansMade => plansMade;

    [System.ThreadStatic] static int looksHere;

    public static int LooksOnThisThread => looksHere;

    [System.ThreadStatic] static bool[] busy;
    [System.ThreadStatic] static WeatherCells.Systems scratch, still;
    [System.ThreadStatic] static float[] distances;
    [System.ThreadStatic] static Vector2[] places;

    public static Planned Plan(int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift)
    {
        var key = new Key(seed, i, j, g, kept.Of(pace), hourShift);
        if (known.TryGetValue(key, out var found)) return found;
        if (PlansAway.Here)
        {
            PlansAway.Misses();
            Ask(key, seed, i, j, g, site, pace, hourShift);
            return new Planned { start = double.NaN };
        }
        return Made(key, seed, i, j, g, site, pace, hourShift);
    }

    static Planned Made(Key key, int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift)
    {
        Planned found;
        var shared = planning.GetOrAdd(key, _ => new System.Lazy<Planned>(() =>
        {
            if (known.TryGetValue(key, out var already)) return already;
            System.Threading.Interlocked.Increment(ref plansMade);
            return Find(seed, i, j, g, site, pace, hourShift);
        }, System.Threading.LazyThreadSafetyMode.ExecutionAndPublication));
        using (Cost.Of("Calm.Plan")) found = shared.Value;
        if (plansMade - keptFrom > 8192)
        {
            known.Clear();
            keptFrom = plansMade;
        }
        known[key] = found;
        planning.TryRemove(key, out _);
        return found;
    }

    public static Planned PlanAlone(int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift) => Find(seed, i, j, g, site, pace, hourShift);

    public static void PlanAround(int seed, Vector2 xz, double weather, PaceSettings pace, float within, float hourShift)
    {
        Regional(seed, xz, weather, pace, hourShift);
        for (int k = 0; k < 4; k++) Regional(seed, xz + within * new Vector2(k == 0 ? 1f : k == 1 ? -1f : 0f, k == 2 ? 1f : k == 3 ? -1f : 0f), weather, pace, hourShift);
    }

    static Planned Find(int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift)
    {
        var none = new Planned { start = double.NaN };
        double period = Period(pace), phase = (((i - j) % 3 + 3) % 3) / 3.0;
        double lo = (g + phase) * period, hi = lo + period;
        float least = Mathf.Min(pace[CalmLeast], pace[CalmMost]), most = Mathf.Max(pace[CalmLeast], pace[CalmMost]);
        if (Seeded.Calm(seed, i, j, g, 13) > Keeps(site)) return none;
        float lasts = Mathf.Lerp(least, most, Seeded.Calm(seed, i, j, g, 11)) * 60f * (1f + LongerBy * Slack(seed, site, pace)), eases = pace[CalmSignMinutes] * 60f;
        double first = lo + eases, last = hi - lasts - Returns;
        if (last <= first) return none;
        double want = first + Seeded.Calm(seed, i, j, g, 12) * (last - first);
        if (Hot(site) >= 0.5f) want = AtNoon(want, first, last, site, pace, hourShift);
        float shortest = least * 60f;
        int n = (int)System.Math.Ceiling(period / Look) + 3;
        if (busy == null || busy.Length < n) busy = new bool[n];
        double from = lo - Look;
        var air = still ??= new WeatherCells.Systems();
        var dry = pace;
        dry[Showers.Share] = 0f;
        for (int k = 0; k < n; k++)
        {
            double weather = (from + k * Look) * pace.weatherPace;
            looksHere++;
            busy[k] = StormNear(seed, site, weather, pace, null, hourShift) > StormFrom;
            if (busy[k] || (k & 1) == 1 && !busy[k - 1]) continue;
            WeatherCells.Now(seed, weather, RuiningStorm.Without(dry), site, air, WeatherAhead.Near, hourShift);
            air.weatherTime = double.NaN;
            busy[k] = WeatherCells.Unbelted(seed, site, air).magnitude > WindFrom;
        }
        float Room(double start)
        {
            int a = (int)System.Math.Floor((start - eases - Look - from) / Look);
            if (a < 0 || busy[System.Math.Min(a, n - 1)]) return 0f;
            for (int k = a + 1; k < n; k++)
                if (busy[k]) return (float)(from + (k - 1) * Look - start - Returns);
            return float.MaxValue;
        }
        Planned Fits(double start)
        {
            float room = Mathf.Min(Room(start), (float)(hi - Returns - start));
            return room >= shortest ? new Planned { start = start, lasts = Mathf.Min(lasts, room) } : none;
        }
        int steps = (int)System.Math.Ceiling((hi - lo) / Look) + 1;
        for (int m = 0; m <= steps; m++)
        {
            double later = want + m * Look, earlier = want - m * Look;
            if (later <= hi - shortest - Returns && later >= first && !double.IsNaN(Fits(later).start)) return Fits(later);
            if (m > 0 && earlier >= first && earlier <= hi - shortest - Returns && !double.IsNaN(Fits(earlier).start)) return Fits(earlier);
        }
        return none;
    }

    public const float LongerBy = 0.5f, NorthKeeps = 0.5f, NoonHour = 13f;

    public static float Hot(Vector2 site) => Mathf.Clamp01((Warmth.DailyMean(site.y) - Warmth.DailyMean(World.HomeCentre.y)) / (Warmth.DailyMean(Warmth.WallLine - Warmth.CoastFromWall * 1000f) - Warmth.DailyMean(World.HomeCentre.y)));

    public static float Keeps(Vector2 site) => Mathf.Lerp(NorthKeeps, 1f, Mathf.Clamp01((Warmth.DailyMean(site.y) - Warmth.DailyMean(Warmth.WallLine)) / (Warmth.DailyMean(World.HomeCentre.y) - Warmth.DailyMean(Warmth.WallLine))));

    public static float Slack(int seed, Vector2 site, PaceSettings pace) => Mathf.Max(Hot(site), pace[WindBelts.Share] > 0f ? WindBelts.For(seed, pace).SlackShare(site) : 0f) * S(Fog.HomeWatersFrom, Fog.HomeWatersTo, Mathf.Abs(site.y - World.HomeCentre.y));

    static double AtNoon(double want, double first, double last, Vector2 site, PaceSettings pace, float hourShift)
    {
        double east = Warmth.DaysEast(site.x), day = pace.DaySeconds, from = Storms.Clock(pace.Weather(0.0), pace), start = (pace.startHour + hourShift) / 24.0, noonHour = pace.Sun.ClockHour(NoonHour);
        double noon = from + (System.Math.Round((want - from) / day + start + east - noonHour / 24.0) + noonHour / 24.0 - start - east) * day;
        for (int k = 0; k < 3 && noon < first; k++) noon += day;
        return noon >= first && noon <= last ? noon : want;
    }

    static float Signs(Vector2 xz, WeatherCells.Systems storms)
    {
        var l = default(WeatherCells.Local);
        float sized = 0f, sizes = 0f;
        Storms.Add(xz, storms, ref l, ref sized, ref sizes);
        return Mathf.Max(Mathf.Max(l.storm, l.cirrus), Mathf.Max(l.high, l.mid));
    }

    public static float StormNear(int seed, Vector2 xz, double weather, PaceSettings pace, WeatherCells.Systems storms, float hourShift = 0f)
    {
        if (storms == null || storms.ruin.on || storms.siteNi <= 0 || double.IsNaN(storms.weatherTime) || storms.weatherTime != weather || storms.hourShift != hourShift)
        {
            storms = scratch ??= new WeatherCells.Systems();
            storms.hourShift = hourShift;
            Storms.Gather(seed, weather, pace, xz, 0f, storms, hourShift);
        }
        return Signs(xz, storms);
    }

    static Vector2 Where(int seed, long i, long j, float spacing)
    {
        long c = Column(i, j, spacing);
        return new((float)((i + j * 0.5) * spacing) + (Seeded.Calm(seed, c, j, 0, 1) - 0.5f) * 0.3f * spacing, (float)(j * spacing * 0.8660254) + (Seeded.Calm(seed, c, j, 0, 2) - 0.5f) * 0.3f * spacing);
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
