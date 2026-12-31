using System.Collections.Generic;
using UnityEngine;

// Fog (B60, GLOSSARY): cloud lying on the sea, about once every fogDays at a place, for fogLeast to fogMost minutes, so thick at its thickest that you see fogSee metres. The banks stand over the sites of a triangular lattice fixed in the world (fogKm apart, each nudged by the seed), each bank a disc Reach times the spacing across its middle that drifts with the light wind there; each site has one fog in each of its periods, at the first of these that has light wind (the site's own under WindFrom, no storm, no rain while it lies): soon after rain has stopped there, in the hour round one of its period's dawns, the seed's choice or the last before it that fits (the weather's own dawn: at the default pace the sky's), else at a moment the seed fixes; none in the quiet start, so none on the first trip. In a bank the fog forms round nuclei a few hundred metres apart and spreads from each as a grey wall over the water, so it reaches every place of the bank within about a minute, and lifts there after its length. Its signs, in order, at each place: from fogSignMinutes before it comes the wind falls light (the weather's own and the breezes to FogWind of themselves, through WeatherCells.Wind's stillness), from two thirds of that a haze grows (the horizon softens, far islands fade: you see HazeSee), then the grey wall over the water within WallSeen. How far you can see (SeeFar) goes from Clear through the haze to fogSee, for the look (B66) to draw. A pure function of the seed, the clock, the place and the settings (D2), the same in the .NET build (core/).
public static class Fog
{
    public static readonly WeatherSetting FogDays = new("fogDays", 3f, 0f, 100f, "days between fogs over a place (0 takes them away)", "fog every {0:0.##} d", 0.5f);
    public static readonly WeatherSetting FogLeast = new("fogLeast", 3f, 0.5f, 60f, "the shortest a fog lasts at a place, in minutes", "fog {0:0.#} min", 1f);
    public static readonly WeatherSetting FogMost = new("fogMost", 10f, 0.5f, 60f, "the longest a fog lasts at a place, in minutes", "to {0:0.#} min", 1f);
    public static readonly WeatherSetting FogSee = new("fogSee", 40f, 5f, 1000f, "how far you can see at a fog's thickest, in metres", "see {0:0} m", 10f);
    public static readonly WeatherSetting FogSignMinutes = new("fogSignMinutes", 4f, 1f, 30f, "how long before a fog the wind falls light, in minutes (a haze from two thirds of it)");
    public static readonly WeatherSetting FogKm = new("fogKm", 6f, 2f, 50f, "how far apart the fog banks' middles are, in km (each bank 1.2 times as wide)");

    public const float Clear = 30000f, NotInLevel = 3f, HazeSee = 3000f, FogWind = 0.4f, WindFrom = 7f, WindGone = 10f, StormFrom = 0.1f, StormGone = 0.3f, RainAt = 0.2f, Look = 30f, Reach = 0.6f, Rim = 300f, SignRim = 600f, HazeOut = 1200f, EaseOut = 1800f, Apart = 900f, GateCell = 500f, GateLooks = 4f, WallClose = 0.3f,
        Nuclei = 600f, Grows = 12f, Stagger = 10f, Thickens = 20f, Clears = 60f, Eases = 60f, WallSeen = 1000f, BankSeenFrom = 4500f, DawnHour = 6f, AfterRain = 0.3f, DawnFrom = -1f, DawnSpan = 0.7f;

    public const float FogUpwind = 15000f, FogDeepest = 3f, HomeWatersFrom = 6000f, HomeWatersTo = 12000f;

    public const int Anywhere = 0, AtDawn = 1, AfterRainStops = 2;

    static readonly float[] WallRings = { WallSeen / 4f, WallSeen / 2f, WallSeen };

    static readonly Banks banks = new();

    public static WeatherKind Weather => banks;

    public sealed class Banks : WeatherKind
    {
        static readonly WeatherSign[] signs =
        {
            new("the wind falls light", 1f, 0.5f, true, true),
            new("a haze: the horizon softens, far islands fade", 2f / 3f, 0.5f, true, true),
            new("a grey wall over the water, or the fog forming round you", 0f, 0.5f, true, true),
        };

        public override string Name => "fog";

        public override int Order => 60;

        public override WeatherSetting[] Settings => new[] { FogDays, FogLeast, FogMost, FogSee, FogSignMinutes, FogKm };

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => pace[FogSignMinutes] * 60f;

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "a fog every {0:0.##} days for {1:0.##} to {2:0.##} min, {3:0} m seen at its thickest, with {4:0.##} min of signs, banks {5:0.#} km apart", p[FogDays], p[FogLeast], p[FogMost], p[FogSee], p[FogSignMinutes], p[FogKm]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => At(seed, place, pace.Weather(world), pace, hourShift).fog;

        public override SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s) => (at, into) =>
        {
            double weather = pace.Weather(at);
            var here = At(seed, place, weather, pace);
            into[0] = here.ease;
            into[1] = here.haze;
            into[2] = here.haze > 0f ? Mathf.Min(here.haze, Mathf.Max(Wall(seed, place, weather, pace), Mathf.Clamp01(here.fog / WallClose))) : 0f;
        };
    }

    public struct Amounts
    {
        public float fog, haze, ease, deep;
        public int why;
    }

    public static float SeeFar(int seed, Vector2 place, double weather, PaceSettings pace, float hourShift = 0f) => SeeFar(At(seed, place, weather, pace, hourShift), pace);

    public static float SeeFar(Amounts a, PaceSettings pace)
    {
        float thick = Mathf.Clamp(pace[FogSee] / Mathf.Max(a.deep, 1f), 1f, Clear), k = Mathf.Log(Clear / thick);
        float share = Mathf.Max(a.fog, a.haze * Mathf.Log(Clear / HazeSee) / k);
        return Clear * Mathf.Exp(-k * Mathf.Clamp01(share));
    }

    public const float DrawnFurther = 2f;

    public static float DrawnSee(float look, float clearSee, float thick)
    {
        float from = DrawnFurther * clearSee;
        return look > 0f ? from * Mathf.Pow(Mathf.Min(thick, from) / from, look) : Clear;
    }

    public static bool RestsNearHome(int seed, Vector2 site, long g, PaceSettings pace) =>
        (g & 1L) != 0L && World.Distance(site, World.HomeCentre) < (pace[Storms.HomeKm] + 0.5f * pace[Storms.HomeFadeKm]) * 1000f;

    public static float Eased(int seed, Vector2 xz, double weather, PaceSettings pace, float hourShift = 0f)
    {
        if (double.IsNaN(weather) || pace[FogDays] <= 0f || pace.weatherPace <= 0f) return 1f;
        return 1f - (1f - FogWind) * At(seed, xz, weather, pace, hourShift).ease;
    }

    public static float Wall(int seed, Vector2 place, double weather, PaceSettings pace, float hourShift = 0f)
    {
        float most = 0f;
        foreach (float r in WallRings)
            for (int d = 0; d < 16; d++)
            {
                float a = d * Mathf.PI / 8f;
                most = Mathf.Max(most, At(seed, place + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r, weather, pace, hourShift).fog);
            }
        return most;
    }

    public static bool Coming(int seed, Vector2 xz, double weather, PaceSettings pace, float within, float hourShift = 0f)
    {
        if (double.IsNaN(weather) || pace[FogDays] <= 0f || pace.weatherPace <= 0f) return false;
        if (!PlansAway.Here) PlanTogether(seed, xz, weather, pace, within, hourShift);
        xz = World.Wrap(xz);
        double clock = Storms.Clock(weather, pace), period = Period(pace);
        var read = kept.Of(pace);
        float spacing = Spacing(pace), row = spacing * 0.8660254f, reach = Reach * spacing, lead = pace[FogSignMinutes] * 60f, longest = Longest(pace);
        float fj = xz.y / row;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(xz.x / spacing - fj * 0.5f);
        for (int k = 0; k < 9; k++)
        {
            long j = cj - 1 + k / 3, i = Column(ci - 1 + k % 3, j, spacing);
            var site = Where(seed, ci - 1 + k % 3, j, spacing);
            if ((site - xz).sqrMagnitude > (reach + within + 6000f) * (reach + within + 6000f)) continue;
            double phase = (((i - j) % 3 + 3) % 3) / 3.0;
            long g0 = (long)System.Math.Floor(clock / period - phase);
            for (long g = g0 - 2; g <= g0 + 1; g++)
            {
                if (!Matters(clock, (g + phase) * period, period, lead, longest, PlansAway.Here ? PlansAway.AheadSeconds : 0f)) continue;
                if (!Matters(clock, (g + phase) * period, period, lead, longest, 0f))
                {
                    AskAhead(seed, i, j, g, Where(seed, i, j, spacing), pace, hourShift, read);
                    continue;
                }
                var plan = Plan(seed, i, j, g, Where(seed, i, j, spacing), pace, hourShift, read);
                if (double.IsNaN(plan.start)) continue;
                float u = (float)(clock - plan.start);
                if (u < -lead || u > ArriveMost + plan.lasts + Clears) continue;
                if ((xz - (site + plan.drift * u)).magnitude - reach < within) return true;
            }
        }
        return false;
    }

    struct Bank
    {
        public double arrives;
        public bool inside;
        public float hides;
        public Amounts a;
    }

    sealed class Scratch
    {
        public readonly Bank[] banks = new Bank[36];
        public readonly List<SiteKey> sites = new(36);
    }

    [System.ThreadStatic] static Scratch near;
    [System.ThreadStatic] static WeatherCells.Systems gated;

    public static Amounts At(int seed, Vector2 xz, double weather, PaceSettings pace, float hourShift = 0f) => At(seed, xz, weather, pace, hourShift, false);

    public static Amounts AtKnown(int seed, Vector2 xz, double weather, in PaceSettings pace, float hourShift) => At(seed, xz, weather, pace, hourShift, true);

    static Amounts At(int seed, Vector2 xz, double weather, in PaceSettings pace, float hourShift, bool planned)
    {
        var a = Lying(seed, xz, weather, pace, hourShift, planned);
        if (a.fog <= 0f && a.haze <= 0f && a.ease <= 0f || !RuiningStorm.Begun(pace)) return a;
        float left = 1f - RuiningStorm.HoldsAt(xz, RuiningStorm.At(seed, weather, pace, xz));
        a.fog *= left;
        a.haze *= left;
        a.ease *= left;
        return a;
    }

    static Amounts Lying(int seed, Vector2 xz, double weather, in PaceSettings pace, float hourShift, bool planned)
    {
        var none = default(Amounts);
        if (double.IsNaN(weather) || pace[FogDays] <= 0f || pace.weatherPace <= 0f) return none;
        bool away = PlansAway.Here, looksAhead = away && !planned;
        if (!planned && !away) PlanTogether(seed, xz, weather, pace, 0f, hourShift);
        xz = World.Wrap(xz);
        double clock = Storms.Clock(weather, pace), period = Period(pace);
        var read = kept.Of(pace);
        float spacing = Spacing(pace), row = spacing * 0.8660254f, reach = Reach * spacing, lead = pace[FogSignMinutes] * 60f;
        float fj = xz.y / row;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(xz.x / spacing - fj * 0.5f);
        float longest = Longest(pace);
        var banks = (near ??= new Scratch()).banks;
        int count = 0;
        float ahead = looksAhead ? PlansAway.AheadSeconds : 0f, asks = reach + 6000f + (looksAhead ? PlansAway.AheadMetres : 0f);
        for (int k = 0; k < 9; k++)
        {
            long j = cj - 1 + k / 3, i = Column(ci - 1 + k % 3, j, spacing);
            var site = Where(seed, ci - 1 + k % 3, j, spacing);
            float off = (site - xz).sqrMagnitude;
            if (off > asks * asks) continue;
            bool far = off > (reach + 6000f) * (reach + 6000f);
            double phase = (((i - j) % 3 + 3) % 3) / 3.0;
            long g0 = (long)System.Math.Floor(clock / period - phase);
            for (long g = g0 - 2; g <= g0 + 1; g++)
            {
                if (!Matters(clock, (g + phase) * period, period, lead, longest, ahead)) continue;
                if (far || !Matters(clock, (g + phase) * period, period, lead, longest, 0f))
                {
                    AskAhead(seed, i, j, g, Where(seed, i, j, spacing), pace, hourShift, read);
                    continue;
                }
                var plan = Plan(seed, i, j, g, Where(seed, i, j, spacing), pace, hourShift, read);
                if (double.IsNaN(plan.start)) continue;
                float u = (float)(clock - plan.start);
                if (looksAhead && u > -lead - Eases - ahead && u < ArriveMost + Clears + Eases + Apart + longest && (xz - (site + plan.drift * u)).magnitude < reach + EaseOut + 2f * PlansAway.AheadMetres) GatesAhead(seed, i, j, g, plan, xz, pace, hourShift, read);
                if (u < -lead - Eases || u > ArriveMost + Clears + Eases + Apart + longest) continue;
                var rel = xz - (site + plan.drift * u);
                var then = xz - (site + plan.drift * (0.5f * ArriveMost));
                float e = rel.magnitude - reach;
                bool was = then.magnitude < reach;
                if (e >= EaseOut && !was) continue;
                float gate = Gate(seed, i, j, g, plan, xz, pace, hourShift, read);
                if (gate <= 0f) continue;
                var b = new Bank { arrives = plan.start + Arrive(seed, i, j, g, then), inside = was && gate >= 0.5f, hides = S(reach, reach - SignRim, then.magnitude) * S(0.2f, 0.8f, gate) };
                if (e < EaseOut)
                {
                    float tau = u - Arrive(seed, i, j, g, rel), gone = 1f - S(plan.lasts, plan.lasts + Clears, tau);
                    b.a.fog = gate * S(0f, -Rim, e) * S(0f, Thickens, tau) * gone;
                    b.a.haze = gate * S(HazeOut, HazeOut - SignRim, e) * S(-2f * lead / 3f, 0f, tau) * gone;
                    b.a.ease = gate * S(EaseOut, EaseOut - SignRim, e) * S(-lead, -lead + Eases, tau) * (1f - S(plan.lasts, plan.lasts + Eases, tau));
                    b.a.why = plan.why;
                    b.a.deep = Deep(site);
                }
                banks[count++] = b;
            }
        }
        if (looksAhead) NextColumnsAhead(seed, xz, clock, period, ci, cj, spacing, asks, lead, longest, pace, hourShift, read);
        var found = none;
        for (int k = 0; k < count; k++)
        {
            bool after = false;
            float hidden = 0f;
            for (int o = 0; o < count; o++)
            {
                if (o == k) continue;
                after |= banks[o].inside && (banks[o].arrives < banks[k].arrives || banks[o].arrives == banks[k].arrives && o < k) && banks[k].arrives - banks[o].arrives < Apart;
                float later = (float)(banks[k].arrives - banks[o].arrives);
                if (later > 0f && later < Apart) hidden = Mathf.Max(hidden, banks[o].hides * S(0f, Look, later) * S(Apart, Apart - Look, later));
            }
            found.ease = Mathf.Max(found.ease, banks[k].a.ease * (1f - hidden));
            if (after) continue;
            if (banks[k].a.fog > found.fog)
            {
                found.why = banks[k].a.why;
                found.deep = banks[k].a.deep;
            }
            found.fog = Mathf.Max(found.fog, banks[k].a.fog);
            found.haze = Mathf.Max(found.haze, banks[k].a.haze);
        }
        return found;
    }

    static void NextColumnsAhead(int seed, Vector2 xz, double clock, double period, long ci, long cj, float spacing, float asks, float lead, float longest, in PaceSettings pace, float hourShift, PaceKept read)
    {
        for (int k = 0; k < 25; k++)
        {
            int across = k % 5 - 2, up = k / 5 - 2;
            if (System.Math.Max(System.Math.Abs(across), System.Math.Abs(up)) < 2) continue;
            long j = cj + up;
            if ((Where(seed, ci + across, j, spacing) - xz).sqrMagnitude > asks * asks) continue;
            long i = Column(ci + across, j, spacing);
            double phase = (((i - j) % 3 + 3) % 3) / 3.0;
            long g0 = (long)System.Math.Floor(clock / period - phase);
            for (long g = g0 - 2; g <= g0 + 1; g++)
                if (Matters(clock, (g + phase) * period, period, lead, longest, PlansAway.AheadSeconds)) AskAhead(seed, i, j, g, Where(seed, i, j, spacing), pace, hourShift, read);
        }
    }

    static float Longest(in PaceSettings pace) => Mathf.Max(pace[FogLeast], pace[FogMost]) * 60f * FogDeepest;

    static bool Matters(double clock, double from, double period, float lead, float longest, float ahead) =>
        clock - from >= -lead - Eases - 1.0 - ahead && clock - (from + period) <= ArriveMost + Clears + Eases + Apart + longest + 1.0;

    static readonly PaceKept.For kept = new(pace =>
    {
        pace.weatherStart = 0.0;
        pace[Calm.CalmDays] = 0f;
        pace = RuiningStorm.Without(pace);
        pace[Showers.Share] = 0f;
        return pace;
    });

    readonly struct Cell : System.IEquatable<Cell>
    {
        readonly int seed;
        readonly long i, j, g, x, z;
        readonly float hourShift;
        readonly PaceKept pace;

        public Cell(int seed, long i, long j, long g, long x, long z, PaceKept pace, float hourShift)
        {
            this.seed = seed;
            this.i = i;
            this.j = j;
            this.g = g;
            this.x = x;
            this.z = z;
            this.hourShift = hourShift;
            this.pace = pace;
        }

        public bool Equals(Cell o) => seed == o.seed && i == o.i && j == o.j && g == o.g && x == o.x && z == o.z && hourShift == o.hourShift && ReferenceEquals(pace, o.pace);

        public override bool Equals(object o) => o is Cell c && Equals(c);

        public override int GetHashCode() => System.HashCode.Combine(seed, i, j, g, x, z, hourShift, pace.number);
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Cell, float> gates = new();
    static int gatesMade;

    static float Gate(int seed, long i, long j, long g, Planned plan, Vector2 xz, in PaceSettings pace, float hourShift, PaceKept read)
    {
        float fx = xz.x / GateCell, fz = xz.y / GateCell;
        long x = (long)System.Math.Floor(fx), z = (long)System.Math.Floor(fz);
        float tx = fx - x, tz = fz - z;
        float a = Open(seed, i, j, g, plan, x, z, pace, hourShift, read), b = Open(seed, i, j, g, plan, x + 1, z, pace, hourShift, read);
        float c = Open(seed, i, j, g, plan, x, z + 1, pace, hourShift, read), d = Open(seed, i, j, g, plan, x + 1, z + 1, pace, hourShift, read);
        return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), tz);
    }

    static float Open(int seed, long i, long j, long g, Planned plan, long x, long z, in PaceSettings pace, float hourShift, PaceKept read)
    {
        var key = new Cell(seed, i, j, g, x, z, read, hourShift);
        if (gates.TryGetValue(key, out float found)) return found;
        if (!PlansAway.Here) return Opened(key, seed, plan, x, z, pace, hourShift);
        PlansAway.Misses();
        AskGate(key, seed, plan, x, z, pace, hourShift);
        return 0f;
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Cell, bool> gatesAsked = new();

    static void AskGate(Cell key, int seed, Planned plan, long x, long z, PaceSettings pace, float hourShift) =>
        PlansAway.Give(gatesAsked, key, () => Opened(key, seed, plan, x, z, pace, hourShift));

    static void GatesAhead(int seed, long i, long j, long g, Planned plan, Vector2 xz, in PaceSettings pace, float hourShift, PaceKept read)
    {
        long x = (long)System.Math.Floor(xz.x / GateCell), z = (long)System.Math.Floor(xz.y / GateCell);
        for (int k = 0; k < 16; k++)
        {
            var key = new Cell(seed, i, j, g, x - 1 + k % 4, z - 1 + k / 4, read, hourShift);
            if (!gates.ContainsKey(key)) AskGate(key, seed, plan, x - 1 + k % 4, z - 1 + k / 4, pace, hourShift);
        }
    }

    static float Opened(Cell key, int seed, Planned plan, long x, long z, in PaceSettings pace, float hourShift)
    {
        if (System.Threading.Interlocked.Increment(ref gatesMade) > 65536) { gates.Clear(); gatesMade = 0; }
        var at = new Vector2(x * GateCell, z * GateCell);
        float found = 1f;
        for (int k = 0; k <= GateLooks && found > 0f; k++)
            if (GateAt(seed, at, plan.start + k * (ArriveMost + plan.lasts) / GateLooks, pace, hourShift) < 0.5f) found = 0f;
        gates[key] = found;
        return found;
    }

    static float GateAt(int seed, Vector2 xz, double clock, PaceSettings pace, float hourShift)
    {
        looksHere++;
        var s = gated ??= new WeatherCells.Systems();
        float rain = RainAtPlace(seed, xz, clock * pace.weatherPace, pace, s, out float storm, out var own, hourShift);
        storm = Mathf.Max(storm, GustFront.At(xz, s, NotInLevel));
        return (1f - S(WindFrom, WindGone, own.magnitude)) * (1f - S(StormFrom, StormGone, storm)) * (1f - S(RainAt, 2f * RainAt, rain));
    }

    public const float ArriveMost = Nuclei * 0.75f / Grows + Stagger;

    static float Arrive(int seed, long i, long j, long g, Vector2 rel)
    {
        long a0 = (long)System.Math.Floor(rel.x / Nuclei), b0 = (long)System.Math.Floor(rel.y / Nuclei);
        float best = float.MaxValue;
        for (long a = a0 - 1; a <= a0 + 1; a++)
            for (long b = b0 - 1; b <= b0 + 1; b++)
            {
                long n = a * 7919L + b * 104729L;
                var at = new Vector2((a + 0.5f + (Seeded.Fog(seed, i, j, g, n, 21) - 0.5f) * 0.6f) * Nuclei, (b + 0.5f + (Seeded.Fog(seed, i, j, g, n, 22) - 0.5f) * 0.6f) * Nuclei);
                best = Mathf.Min(best, Seeded.Fog(seed, i, j, g, n, 23) * Stagger + (rel - at).magnitude / Grows);
            }
        return best;
    }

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

    public static double Period(PaceSettings pace) => pace[FogDays] * pace.DaySeconds;

    public static float Spacing(PaceSettings pace) => World.Fit(Mathf.Max(pace[FogKm], 0.5f) * 1000f);

    static long Column(long i, long j, float spacing) => World.Column(i, j * 0.5, spacing, World.CellsAround(spacing));

    public static float HourOf(double clock, PaceSettings pace, float hourShift = 0f) => (float)((pace.Sun.SkyDays(clock / pace.DaySeconds + (pace.startHour + hourShift) / 24.0) % 1.0 + 1.0) % 1.0 * 24.0);

    public struct Planned
    {
        public double start;
        public float lasts;
        public Vector2 drift;
        public int why;
    }

    readonly struct Key : System.IEquatable<Key>
    {
        readonly int seed;
        readonly long i, j, g;
        readonly float hourShift;
        readonly PaceKept pace;

        public Key(int seed, long i, long j, long g, PaceKept pace, float hourShift)
        {
            this.seed = seed;
            this.i = i;
            this.j = j;
            this.g = g;
            this.hourShift = hourShift;
            this.pace = pace;
        }

        public bool Equals(Key o) => seed == o.seed && i == o.i && j == o.j && g == o.g && hourShift == o.hourShift && ReferenceEquals(pace, o.pace);

        public override bool Equals(object o) => o is Key k && Equals(k);

        public override int GetHashCode() => System.HashCode.Combine(seed, i, j, g, hourShift, pace.number);
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Key, Planned> known = new();
    static int plansMade;
    [System.ThreadStatic] static bool[] windy, wet;
    [System.ThreadStatic] static Vector2[] winds;
    [System.ThreadStatic] static WeatherCells.Systems air;

    [System.ThreadStatic] static int foundHere, looksHere;

    public static int PlansFoundOnThisThread => foundHere;

    public static int LooksOnThisThread => looksHere;

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Key, bool> asked = new();

    static void AskAhead(int seed, long i, long j, long g, Vector2 site, in PaceSettings pace, float hourShift, PaceKept read)
    {
        var key = new Key(seed, i, j, g, read, hourShift);
        if (!known.ContainsKey(key)) AskPlan(key, seed, i, j, g, site, pace, hourShift);
    }

    static void AskPlan(Key key, int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift) =>
        PlansAway.Give(asked, key, () => Keep(key, Planning(seed, key, i, j, g, site, pace, hourShift)));

    public static Planned Plan(int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift = 0f) => Plan(seed, i, j, g, site, pace, hourShift, kept.Of(pace));

    static Planned Plan(int seed, long i, long j, long g, Vector2 site, in PaceSettings pace, float hourShift, PaceKept read)
    {
        var key = new Key(seed, i, j, g, read, hourShift);
        if (known.TryGetValue(key, out var found)) return found;
        if (PlansAway.Here)
        {
            PlansAway.Misses();
            AskPlan(key, seed, i, j, g, site, pace, hourShift);
            return new Planned { start = double.NaN };
        }
        foundHere++;
        using (Cost.Of("Fog.Plan")) return Keep(key, Planning(seed, key, i, j, g, site, pace, hourShift));
    }

    readonly struct Sample
    {
        public readonly Vector2 own;
        public readonly float rain, storm;

        public Sample(Vector2 own, float rain, float storm)
        {
            this.own = own;
            this.rain = rain;
            this.storm = storm;
        }
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<(Key bank, double clock), Sample> samples = new();
    static int samplesKept;
    const int SamplesMost = 32768;

    static Sample Sampled(Key bank, double clock, int seed, Vector2 site, PaceSettings pace, WeatherCells.Systems s, float hourShift)
    {
        if (samples.TryGetValue((bank, clock), out var kept)) return kept;
        looksHere++;
        float rain = RainAtPlace(seed, site, clock * pace.weatherPace, pace, s, out float storm, out var own, hourShift);
        var sample = new Sample(own, rain, storm);
        if (System.Threading.Interlocked.Increment(ref samplesKept) > SamplesMost) { samples.Clear(); samplesKept = 0; }
        samples[(bank, clock)] = sample;
        return sample;
    }

    public static float RainAtPlace(int seed, Vector2 xz, double weather, PaceSettings pace, WeatherCells.Systems s, out float storm, out Vector2 own, float hourShift = 0f)
    {
        pace[Showers.Share] = 0f;
        WeatherCells.Now(seed, weather, RuiningStorm.Without(pace), xz, s, WeatherAhead.Near, hourShift);
        s.weatherTime = double.NaN;
        own = WeatherCells.Unbelted(seed, xz, s);
        var drifted = WeatherCells.Steering(seed) * 8f;
        var l = WeatherCells.At(seed, xz, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), s);
        storm = l.storm;
        return Mathf.Max(l.Rain, l.rainSheet);
    }

    static Planned Find(int seed, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift)
    {
        var none = new Planned { start = double.NaN };
        if (RestsNearHome(seed, site, g, pace)) return none;
        double period = Period(pace), phase = (((i - j) % 3 + 3) % 3) / 3.0, hour = pace.DaySeconds / 24.0;
        double lo = (g + phase) * period, hi = lo + period;
        float least = Mathf.Min(pace[FogLeast], pace[FogMost]), most = Mathf.Max(pace[FogLeast], pace[FogMost]);
        float lasts = Mathf.Lerp(least, most, Seeded.Fog(seed, i, j, g, 0, 11)) * 60f * Deep(site), lead = pace[FogSignMinutes] * 60f;
        float need = ArriveMost + lasts + Clears;
        double quiet = System.Math.Max(Storms.QuietSeconds(pace), FairStart.Seconds(pace));
        double from = lo - hour - lead - Look;
        int n = (int)System.Math.Ceiling((hi + need + Look - from) / Look) + 2;
        if (windy == null || windy.Length < n)
        {
            windy = new bool[n];
            wet = new bool[n];
            winds = new Vector2[n];
        }
        var s = air ??= new WeatherCells.Systems();
        var bank = new Key(seed, i, j, 0L, kept.Of(pace), hourShift);
        for (int k = 0; k < n; k++)
        {
            var sample = Sampled(bank, from + k * Look, seed, site, pace, s, hourShift);
            winds[k] = sample.own;
            windy[k] = sample.own.magnitude > WindFrom;
            wet[k] = sample.rain > RainAt || sample.storm > StormFrom;
        }
        int Index(double t) => (int)System.Math.Floor((t - from) / Look);
        bool Fits(double start)
        {
            if (start < lo || start >= hi || start - lead < quiet) return false;
            int a = Index(start - lead), b = Index(start + need) + 1, m = Index(start);
            if (a < 0 || b >= n) return false;
            for (int k = a; k <= b; k++)
                if (windy[k] || (k >= m && wet[k])) return false;
            return true;
        }
        Planned Made(double start, int why) => new() { start = start, lasts = lasts, drift = winds[Index(start)] * FogWind, why = why };
        for (int k = 1; k < n; k++)
        {
            if (!wet[k - 1] || wet[k]) continue;
            double start = from + k * Look + Seeded.Fog(seed, i, j, g, k, 13) * AfterRain * hour;
            if (Fits(start)) return Made(start, AfterRainStops);
        }
        var sun = pace.Sun;
        float After(float dawnHours) => sun.ClockHoursBetween(DawnHour, DawnHour + dawnHours);
        float opens = sun.On ? After(DawnFrom) : DawnFrom, shuts = sun.On ? After(DawnFrom + DawnSpan) : DawnFrom + DawnSpan;
        double east = Warmth.DaysEast(site.x), dayFrom = (pace.startHour + hourShift) / 24.0, sunrise = sun.ClockHour(DawnHour) / 24.0;
        double dawn = (System.Math.Ceiling(lo / pace.DaySeconds + dayFrom + east - sunrise - opens / 24.0) + sunrise - dayFrom - east) * pace.DaySeconds;
        int dawns = Mathf.Max(0, (int)System.Math.Ceiling((hi - dawn - opens * hour) / pace.DaySeconds)), first = (int)(Seeded.Fog(seed, i, j, g, 0, 15) * dawns);
        double earliest = dawn;
        for (int d = 0; d < dawns; d++)
        {
            dawn = earliest + (first - d + dawns) % dawns * pace.DaySeconds;
            float drawn = DawnFrom + DawnSpan * Seeded.Fog(seed, i, j, g, (long)System.Math.Round(dawn), 14);
            double start = dawn + (sun.On ? After(drawn) : drawn) * hour;
            for (int m = 0; m <= 4; m++)
                foreach (int side in new[] { 1, -1 })
                {
                    double at = start + side * m * Look * 0.5;
                    if ((m > 0 || side > 0) && at >= dawn + opens * hour && at <= dawn + shuts * hour && Fits(at)) return Made(at, AtDawn);
                }
        }
        double want = lo + Seeded.Fog(seed, i, j, g, 0, 12) * (hi - lo);
        int steps = (int)System.Math.Ceiling((hi - lo) / Look) + 1;
        for (int m = 0; m <= steps; m++)
        {
            if (Fits(want + m * Look)) return Made(want + m * Look, Anywhere);
            if (m > 0 && Fits(want - m * Look)) return Made(want - m * Look, Anywhere);
        }
        return none;
    }

    public static float Contrast(float y) => Warmth.DailyMean(y - FogUpwind) - Warmth.Sea(y);

    public static float Deep(Vector2 site) => Mathf.Lerp(1f, Mathf.Clamp(Contrast(site.y) / Contrast(World.HomeCentre.y), 1f, FogDeepest), S(HomeWatersFrom, HomeWatersTo, Mathf.Abs(site.y - World.HomeCentre.y)));

    public static bool Known(int seed, Vector2 xz, double weather, PaceSettings pace, float within, float hourShift = 0f) => Sites(seed, xz, weather, pace, within, hourShift, false);

    public static void PlanAround(int seed, Vector2 xz, double weather, PaceSettings pace, float within, float hourShift = 0f) => Sites(seed, xz, weather, pace, within, hourShift, true);

    static bool Sites(int seed, Vector2 xz, double weather, PaceSettings pace, float within, float hourShift, bool plan)
    {
        if (double.IsNaN(weather) || pace[FogDays] <= 0f || pace.weatherPace <= 0f) return true;
        if (plan)
        {
            PlanTogether(seed, xz, weather, pace, within, hourShift);
            return true;
        }
        foreach (var site in SitesAround(seed, xz, weather, pace, within, hourShift, (near ??= new Scratch()).sites))
            if (!known.ContainsKey(site.key)) return false;
        return true;
    }

    readonly struct SiteKey
    {
        public readonly Key key;
        public readonly long i, j, g;
        public readonly Vector2 site;

        public SiteKey(Key key, long i, long j, long g, Vector2 site)
        {
            this.key = key;
            this.i = i;
            this.j = j;
            this.g = g;
            this.site = site;
        }
    }

    static List<SiteKey> SitesAround(int seed, Vector2 xz, double weather, in PaceSettings pace, float within, float hourShift, List<SiteKey> sites = null)
    {
        sites ??= new List<SiteKey>(36);
        sites.Clear();
        xz = World.Wrap(xz);
        double clock = Storms.Clock(weather, pace), period = Period(pace);
        var read = kept.Of(pace);
        float spacing = Spacing(pace), row = spacing * 0.8660254f, reach = Reach * spacing, lead = pace[FogSignMinutes] * 60f, longest = Longest(pace);
        float fj = xz.y / row;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(xz.x / spacing - fj * 0.5f);
        for (int k = 0; k < 9; k++)
        {
            long j = cj - 1 + k / 3, i = Column(ci - 1 + k % 3, j, spacing);
            var site = Where(seed, ci - 1 + k % 3, j, spacing);
            if ((site - xz).sqrMagnitude > (reach + within + 6000f) * (reach + within + 6000f)) continue;
            double phase = (((i - j) % 3 + 3) % 3) / 3.0;
            long g0 = (long)System.Math.Floor(clock / period - phase);
            for (long g = g0 - 2; g <= g0 + 1; g++)
                if (Matters(clock, (g + phase) * period, period, lead, longest, 0f)) sites.Add(new SiteKey(new Key(seed, i, j, g, read, hourShift), i, j, g, Where(seed, i, j, spacing)));
        }
        return sites;
    }

    static readonly System.Predicate<SiteKey> isKnown = w => known.ContainsKey(w.key);

    static void PlanTogether(int seed, Vector2 xz, double weather, PaceSettings pace, float within, float hourShift)
    {
        if (double.IsNaN(weather) || pace[FogDays] <= 0f || pace.weatherPace <= 0f) return;
        var wanted = SitesAround(seed, xz, weather, pace, within, hourShift, (near ??= new Scratch()).sites);
        wanted.RemoveAll(isKnown);
        if (wanted.Count >= 1) PlanAllOf(seed, new List<SiteKey>(wanted), pace, hourShift);
    }

    public static int PlanAll(int seed, IReadOnlyList<Vector2> places, IReadOnlyList<double> weathers, PaceSettings pace, float within, float hourShift = 0f)
    {
        if (pace[FogDays] <= 0f || pace.weatherPace <= 0f) return 0;
        var wanted = new List<SiteKey>();
        var seen = new HashSet<Key>();
        foreach (double weather in weathers)
        {
            if (double.IsNaN(weather)) continue;
            foreach (var xz in places)
                foreach (var w in SitesAround(seed, xz, weather, pace, within, hourShift))
                    if (!known.ContainsKey(w.key) && seen.Add(w.key)) wanted.Add(w);
        }
        if (wanted.Count > 0) PlanAllOf(seed, wanted, pace, hourShift);
        return wanted.Count;
    }

    static void PlanAllOf(int seed, List<SiteKey> wanted, PaceSettings pace, float hourShift)
    {
        foundHere += wanted.Count;
        var shared = wanted.ConvertAll(w => Planning(seed, w.key, w.i, w.j, w.g, w.site, pace, hourShift));
        using (Cost.Of("Fog.Plan"))
            System.Threading.Tasks.Parallel.For(0, shared.Count, k => Keep(wanted[k].key, shared[k]));
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<Key, System.Lazy<Planned>> planning = new();

    static System.Lazy<Planned> Planning(int seed, Key key, long i, long j, long g, Vector2 site, PaceSettings pace, float hourShift) =>
        planning.GetOrAdd(key, _ => new System.Lazy<Planned>(() => Find(seed, i, j, g, site, pace, hourShift), System.Threading.LazyThreadSafetyMode.ExecutionAndPublication));

    static Planned Keep(Key key, System.Lazy<Planned> shared)
    {
        var found = shared.Value;
        if (System.Threading.Interlocked.Increment(ref plansMade) > 8192) { known.Clear(); plansMade = 0; }
        known[key] = found;
        planning.TryRemove(key, out _);
        return found;
    }

    public static Planned PlanAlone(int seed, long i, long j, long g, PaceSettings pace, float hourShift = 0f) => Find(seed, i, j, g, Where(seed, i, j, Spacing(pace)), pace, hourShift);

    public static List<(long i, long j, long g, Planned plan)> PlansKnownAround(int seed, Vector2 xz, double weather, PaceSettings pace, float hourShift = 0f)
    {
        var plans = new List<(long, long, long, Planned)>();
        foreach (var site in SitesAround(seed, xz, weather, pace, 0f, hourShift))
            if (known.TryGetValue(site.key, out var plan)) plans.Add((site.i, site.j, site.g, plan));
        return plans;
    }

    public sealed class Ahead
    {
        System.Threading.Tasks.Task planning;

        public bool Busy => planning != null && !planning.IsCompleted;

        public bool Ready(int seed, Vector2 xz, double weather, PaceSettings pace, float within, float hourShift = 0f)
        {
            if (Known(seed, xz, weather, pace, within, hourShift)) return true;
            if (Busy) return false;
            planning = System.Threading.Tasks.Task.Run(() =>
            {
                PlanAround(seed, xz, weather, pace, within, hourShift);
                At(seed, xz, weather, pace, hourShift);
            });
            return false;
        }
    }

    static Vector2 Where(int seed, long i, long j, float spacing)
    {
        long c = Column(i, j, spacing);
        return new((float)((i + j * 0.5) * spacing) + (Seeded.Fog(seed, c, j, 0, 0, 1) - 0.5f) * 0.3f * spacing, (float)(j * spacing * 0.8660254) + (Seeded.Fog(seed, c, j, 0, 0, 2) - 0.5f) * 0.3f * spacing);
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
