using UnityEngine;

// Storms of their own (B50, D11's "As built"): the storms a place meets about every so many days (the pace's
// stormDays), whatever the fronts are doing. Each storm stands over a site of a triangular lattice fixed in the
// world (Spacing apart, each site nudged by the seed), and each site storms Beat times in each Beat of its periods, at
// uneven moments the seed's spacings set (B142); neighbouring sites' blocks start a third of a period apart. Each storm is
// a disc of rain (W30, experiment #1143): it begins at its own spot in its site's cell (Spot) and drifts downwind, its
// rain a sharp-edged disc whose radius grows with its size (Radius, Rain), its cloud base and towers on the same disc,
// its signs along its track (Signs), and it stands overhead at least as long as its disc takes to cross a place
// (Crossing), so a place on its track is under it that long and one beside it sees it pass. A site keeps two storms at
// once (Site.other), so nothing jumps when the next takes over. Each storm keeps its shape in time whatever the period: its
// signs in order from signMinutes before (cirrus, the high veil, the grey veil, its towers building), then at least
// stormMinutes overhead, then it fades. None is overhead in the quiet start (quietDays). Each storm has a size
// from the seed, 0 to 1 (Size): one in greatShare is great (0.8 and up, never on a beat), the rest mostly light,
// all scaled by stormDial; what it does follows the size (Sky.FeltStrength, Local.Dark, the rain, its lightning,
// Flash: none under 0.2, rare in a light one, a few a minute in a middling one, from 10 to 20 a minute in a great
// one, rising to its most in the middle of its time overhead, B108), and its signs say it: a great one's towers stand taller and wider, it flashes from its towers before it
// comes, and its signs begin earlier (up to half as long again). The stormy seas (Seas): one region, its middle
// seasKm from the home island's the way the seed says, seasWideKm across, where a site's storms come so close
// together and stay so long that a storm is overhead seasShare of the time, most of them great (seasGreat); a site
// is the more of it the nearer it is, fading out over SeasThin beyond its edge, so the storms thin out. The home
// waters (Home, B55) the other way: within homeKm of the home island's middle a site storms only homeShare as often as
// anywhere (none by default), fading back to the world's rate over homeFadeKm beyond; which of its storms are kept is
// fixed by the seed. Their storms are not there to be seen, so the sky over home has only the fronts' weather, and the
// storms of the sites beyond stand on its horizon. There the fronts' own wind is eased too (Calmed): over HomeKnee it
// rises ever more slowly toward HomeCeiling (wind level 3.7), so a squall at a cold front never blows a gale at home.
// Around home (Together, B101) the sites within homeSightKm take no thirds: all storm in one window, on one block's spacings, so from
// home a storm stands in sight about a third of the time and the horizon is clear between; in each window one site, placed by the
// seed, is the watched storm (B132), at least middling, and the rest are showers (under 0.3, drawn with no tower, as any light storm). Each storm drifts
// downwind (Track, B105): the steering way turned a little by the seed, at its kind's speed (Speed), over its site in the
// middle of its time overhead; in the stormy seas they stand, and
// near home one that would come nearer than its site turns aside round home and weakens or dies. Its clock is the
// weather's time over the weather's pace, so neither the weather's pace nor the day's length changes how long
// a storm lasts, and the weather's start moves storms as it moves the rest. A pure function of the seed, the
// clock, the place and the settings (D2).
public static class Storms
{
    public const float Spacing = 8000f;
    const float RowSpacing = Spacing * 0.8660254f;
    const float Nudge = 0.15f * Spacing;
    public const float CloudRadius = 0.65f * Spacing;
    const float Reach = 3f * Spacing;
    const float StormRamp = 90f, VeilRamp = 100f, CirrusRamp = 160f, CirrusStays = 240f, VeilsStay = 150f, TowersStay = 180f;

    public static readonly WeatherSetting StormDays = new("stormDays", 2.25f, 0.05f, 100f, "days between storms over a place", "storm every {0:0.##} d", steps: new[] { 0.5f, 0.75f, 1f, 1.5f, 2f, 2.25f, 3f, 5f, 10f });
    public static readonly WeatherSetting StormMinutes = new("stormMinutes", 4f, 0.5f, 60f, "how long one is overhead, in minutes", "lasts {0:0.#} min", 1f);
    public static readonly WeatherSetting SignMinutes = new("signMinutes", 15f, 1f, 60f, "how long its warning signs come before it, in minutes", "signs {0:0.#} min", 1f);
    public static readonly WeatherSetting QuietDays = new("quietDays", 1f, 0f, 100f, "the quiet start: days of the seed's weather before the first", "quiet {0:0.#} d", 0.5f);
    public static readonly WeatherSetting GreatShare = new("greatShare", 0.2f, 0f, 1f, "the share of storms that are great", "great {0:0.##}", 0.05f);
    public static readonly WeatherSetting StormDial = new("stormDial", 1f, 0f, 2f, "scales every storm's size (0.5 makes the great ones middling, 0 leaves only rain)", "dial x{0:0.##}", 0.25f);
    public static readonly WeatherSetting SwellStrength = new("swellStrength", 1f, 0f, 2f, "scales the swell's height, its length kept (1 the swell as made, 0 none: the sea only as the wind makes it)", "swell x{0:0.##}", 0.25f);
    public static readonly WeatherSetting SeasKm = new("seasKm", 56f, 0f, 500f, "how far the stormy seas' middle is from the home island's, in km");
    public static readonly WeatherSetting SeasWideKm = new("seasWideKm", 12f, 0f, 200f, "how wide the stormy seas are, in km");
    public static readonly WeatherSetting SeasShare = new("seasShare", 0.8f, 0f, 0.95f, "how much of the time a storm is overhead in the stormy seas (0 takes them away)", "seas {0:0.##}", 0.1f);
    public static readonly WeatherSetting SeasGreat = new("seasGreat", 0.7f, 0f, 1f, "the share of great storms in the stormy seas");
    public static readonly WeatherSetting HomeKm = new("homeKm", 6f, 0f, 200f, "how far from the home island's middle no storm comes overhead, in km", "home {0:0.#} km", 1f);
    public static readonly WeatherSetting HomeFadeKm = new("homeFadeKm", 4f, 0f, 100f, "how far past that the calm fades out, in km", "fades {0:0.#} km", 1f);
    public static readonly WeatherSetting HomeShare = new("homeShare", 0f, 0f, 1f, "how stormy the home waters are against anywhere else (1 makes them like anywhere else)", "stormy {0:0.##}", 0.25f);
    public static readonly WeatherSetting HomeSightKm = new("homeSightKm", 44f, 0f, 200f, "how far from the home island's middle the storms come at one time together, so its horizon is clear between them, in km (0 lets each come at its own)");
    public static readonly WeatherSetting LaneKm = new("laneKm", 4f, 0f, 50f, "how far either side of the line from home to the nearest great city no storm comes overhead, in km", "lane {0:0.#} km", 1f);
    public static readonly WeatherSetting LaneFadeKm = new("laneFadeKm", 4f, 0f, 50f, "how far past that the lane's calm fades out, in km", "fades {0:0.#} km", 1f);
    public static readonly WeatherSetting LaneShare = new("laneShare", 0f, 0f, 1f, "how stormy the home lane is against anywhere else (1 makes it like anywhere else)", "stormy {0:0.##}", 0.25f);

    const float HighLead = 0.8f, MidLead = 0.55f, TowersLead = 0.35f;

    const string Listed = "storms";

    public static WeatherKind Weather => WeatherKinds.Named(Listed);

    public static double Period(PaceSettings pace) => pace[StormDays] * pace.DaySeconds;

    public static double QuietSeconds(PaceSettings pace) => pace[QuietDays] * pace.DaySeconds;

    public sealed class Overhead : WeatherKind
    {
        static readonly WeatherSign[] signs =
        {
            new("cirrus", 1f, WeatherAhead.SignAt, false, false),
            new("high veil", HighLead, WeatherAhead.SignAt, true, true),
            new("grey veil", MidLead, WeatherAhead.SignAt, true, true),
            new("towers", TowersLead, WeatherAhead.TowersAt, false, true),
        };

        public override string Name => Listed;

        public override int Order => 10;

        public override WeatherSetting[] Settings => new[] { StormDays, StormMinutes, SignMinutes, QuietDays, GreatShare, StormDial, SwellStrength, WorldRadius.Km, AfternoonStorms.Share, GustFront.Lead };

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => pace[SignMinutes] * 60f;

        public override bool Given(PaceSettings pace) => pace[StormDays] > 0f && pace[StormMinutes] > 0f && pace[SignMinutes] > 0f;

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "a storm every {0:0.###} days {1:0.##} min overhead with {2:0.##} min of signs, none in the first {3:0.##} days, {4:0.##} of them great, the dial at {5:0.##}",
            p[StormDays], p[StormMinutes], p[SignMinutes], p[QuietDays], p[GreatShare], p[StormDial])
            + (p[SwellStrength] != 1f ? string.Format(System.Globalization.CultureInfo.InvariantCulture, ", the swell at {0:0.##}", p[SwellStrength]) : "")
            + (p[WorldRadius.Km] != WorldRadius.Km.byDefault ? string.Format(System.Globalization.CultureInfo.InvariantCulture, ", the world's radius {0:0.#} km", p[WorldRadius.Km]) : "");

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s)
        {
            WeatherCells.Now(seed, pace.Weather(world), pace, place, s, WeatherAhead.Near, hourShift);
            return WeatherCells.At(seed, place, Vector2.zero, s).storm;
        }

        public override SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s)
        {
            WeatherCells.Now(seed, pace.Weather(arrives + 1.0), pace, place, s, WeatherAhead.Near);
            if (RuiningStorm.StormAt(place, s.ruin) >= WeatherAhead.StormOverhead)
                return (at, into) =>
                {
                    var now = RuiningStorm.At(seed, pace.Weather(at), pace, place);
                    into[0] = now.disc.cirrus;
                    into[1] = now.disc.high;
                    into[2] = now.disc.mid;
                    into[3] = now.disc.towers;
                };
            if (s.home.on && s.home.disc.storm * Rain((s.home.disc.at - place).magnitude, s.home.disc.size) >= WeatherAhead.StormOverhead)
                return (at, into) =>
                {
                    var disc = StormsAtHome.At(seed, pace.Weather(at), pace, place).disc;
                    into[0] = disc.cirrus;
                    into[1] = disc.high;
                    into[2] = disc.mid;
                    into[3] = disc.towers;
                };
            if (!Strongest(place, s, out long i, out long j)) return null;
            return (at, into) =>
            {
                WeatherCells.Now(seed, pace.Weather(at), pace, place, s, WeatherAhead.Near);
                var l = WeatherCells.At(seed, place, Vector2.zero, s);
                into[0] = l.cirrus;
                into[1] = l.high;
                into[2] = l.mid;
                into[3] = SiteAt(i, j, s, out var site) ? site.towers : 0f;
            };
        }
    }

    public sealed class StormySeas : WeatherKind
    {
        public override string Name => "stormy-seas";

        public override int Order => 20;

        public override WeatherSetting[] Settings => new[] { SeasKm, SeasWideKm, SeasShare, SeasGreat };

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "the stormy seas {0:0.#} km off {1:0.#} km wide, a storm overhead {2:0.##} of the time there, {3:0.##} of them great", p[SeasKm], p[SeasWideKm], p[SeasShare], p[SeasGreat]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => Seas(place, SeasMiddle(seed, pace), pace);
    }

    public sealed class HomeWaters : WeatherKind
    {
        public override string Name => "home-waters";

        public override int Order => 30;

        public override WeatherSetting[] Settings => new[] { HomeKm, HomeFadeKm, HomeShare, HomeSightKm };

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "the home waters {0:0.#} km fading over {1:0.#} km, {2:0.##} as stormy, the storms within {3:0.#} km together", p[HomeKm], p[HomeFadeKm], p[HomeShare], p[HomeSightKm]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) =>
            Home(place, World.HomeCentre, pace) * (1f - pace[HomeShare]);
    }

    public sealed class HomeLaneWaters : WeatherKind
    {
        public override string Name => "home-lane";

        public override int Order => 70;

        public override WeatherSetting[] Settings => new[] { LaneKm, LaneFadeKm, LaneShare };

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "the lane to the nearest great city {0:0.#} km either side fading over {1:0.#} km, {2:0.##} as stormy", p[LaneKm], p[LaneFadeKm], p[LaneShare]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) =>
            Lane(place, SkyFaces.Plan.Lane(seed), pace) * (1f - pace[LaneShare]);
    }

    public readonly struct LaneRule
    {
        public readonly LaneEnds ends;
        public readonly float km, fadeKm, share, guard;

        public LaneRule(LaneEnds ends, float km, float fadeKm, float share)
        {
            this.ends = ends;
            this.km = km;
            this.fadeKm = fadeKm;
            this.share = share;
            guard = (km + fadeKm) * 1000f + 1.5f * Spacing;
        }

        public bool Any => ends.any && share < 1f;

        public float Of(Vector2 at) => Any ? S(km * 1000f + Mathf.Max(fadeKm * 1000f, 1f), km * 1000f, ends.Off(at)) : 0f;

        public float Kept(Vector2 ground) => Mathf.Lerp(1f, share, Of(ground));

        public Vector2 Keep(Vector2 ground, Vector2 at, ref float fade)
        {
            if (!Any) return at;
            float d0 = ends.Off(ground);
            if (d0 >= guard) return at;
            float d = ends.Off(at);
            if (d >= d0) return at;
            fade *= S(d0 - Turning, d0, d);
            var near = World.Near(at, ends.home);
            var onLine = ends.Nearest(near);
            var off = near - onLine;
            if (off.sqrMagnitude < 1f)
            {
                var side = World.Near(ground, ends.home) - ends.Nearest(ground);
                off = side.sqrMagnitude > 1f ? side : ends.Across;
            }
            return onLine + off.normalized * d0 + (at - near);
        }
    }

    public static LaneRule LaneOf(int seed, PaceSettings pace) => LaneOf(seed, new Numbers(pace));

    static LaneRule LaneOf(int seed, in Numbers n) => LaneOf(SkyFaces.Plan.Lane(seed), n);

    static LaneRule LaneOf(LaneEnds ends, in Numbers n) => new(ends.Beyond((n.homeKm + n.homeFadeKm) * 1000f), n.laneKm, n.laneFadeKm, n.laneShare);

    public static float Lane(Vector2 at, LaneEnds ends, PaceSettings pace) => LaneOf(ends, new Numbers(pace)).Of(at);

    public struct Site
    {
        public Vector2 at, ground, from, to;
        public float storm, cirrus, high, mid, towers, size, flash, nears;
        public int key;
        public double overheadAt;
        public Disc other;

        public Disc Own
        {
            readonly get => new() { at = at, from = from, to = to, size = size, storm = storm, towers = towers, cirrus = cirrus, high = high, mid = mid, flash = flash, nears = nears, key = key };
            set
            {
                at = value.at;
                from = value.from;
                to = value.to;
                size = value.size;
                storm = value.storm;
                towers = value.towers;
                cirrus = value.cirrus;
                high = value.high;
                mid = value.mid;
                flash = value.flash;
                nears = value.nears;
                key = value.key;
            }
        }
    }

    public struct Disc
    {
        public Vector2 at, from, to;
        public float storm, cirrus, high, mid, towers, size, flash, nears;
        public int key;

        public readonly float Rank => storm > 0f ? 2f + storm : towers > 0f ? 1f + towers : 0.999f * Mathf.Max(cirrus, Mathf.Max(high, mid));
    }

    public static double Clock(double weather, PaceSettings pace) => weather / pace.weatherPace;

    readonly struct Numbers
    {
        public readonly float stormMinutes, signMinutes, greatShare, seasGreat, stormDial, seasShare, seasWideKm, homeKm, homeFadeKm, homeShare, homeSightKm, laneKm, laneFadeKm, laneShare, gustFront;
        public readonly double period;

        public Numbers(PaceSettings pace)
        {
            stormMinutes = pace[StormMinutes];
            signMinutes = pace[SignMinutes];
            greatShare = pace[GreatShare];
            seasGreat = pace[SeasGreat];
            stormDial = pace[StormDial];
            seasShare = pace[SeasShare];
            seasWideKm = pace[SeasWideKm];
            homeKm = pace[HomeKm];
            homeFadeKm = pace[HomeFadeKm];
            homeShare = pace[HomeShare];
            homeSightKm = pace[HomeSightKm];
            laneKm = pace[LaneKm];
            laneFadeKm = pace[LaneFadeKm];
            laneShare = pace[LaneShare];
            gustFront = pace[GustFront.Lead];
            period = Period(pace);
        }
    }

    public static float Life(PaceSettings pace) => Life(new Numbers(pace));

    static float Life(in Numbers n) => n.signMinutes * 60f * EarlierAtMost + CirrusRamp - 10f + Mathf.Max(n.stormMinutes * 60f, MostCrossing) + CirrusStays;

    public const float LeastRadius = 1660f, MostRadius = 5700f, RainEdge = 250f, SignsBeyond = 1500f, TopsWide = 1.5f;

    public static float Radius(float size) => Mathf.Lerp(LeastRadius, MostRadius, size * size);

    public static float Crossing(float size) => 2f * Radius(size) / Speed(size);

    const float MostCrossing = 2f * MostRadius / GreatSpeed;

    public static float Over(float size, float over, float seas) => Mathf.Lerp(Mathf.Max(over, Crossing(size)), over, seas);

    public static float Rain(float d, float size)
    {
        float r = Radius(size);
        return S(r + RainEdge, r - RainEdge, d);
    }

    public static float Track(Vector2 p, Vector2 from, Vector2 to)
    {
        var line = to - from;
        float t = line.sqrMagnitude > 1f ? Mathf.Clamp01(Vector2.Dot(p - from, line) / line.sqrMagnitude) : 0f;
        return (p - (from + line * t)).magnitude;
    }

    static float Signs(Vector2 p, in Disc disc)
    {
        float r = Radius(disc.size);
        return S(r + SignsBeyond, r, Track(p, disc.from, disc.to));
    }

    const float EarlierAtMost = 1.5f;

    const float SeasThin = 4000f, SeasOverhead = 960f, SeasEdges = 80f;

    public static Vector2 SeasMiddle(int seed, PaceSettings pace)
    {
        float a = Seeded.Storm(seed, 0, 0, 0, 77) * Mathf.PI * 2f;
        return World.HomeCentre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (pace[SeasKm] * 1000f);
    }

    public static float SeasRadius(PaceSettings pace) => pace[SeasWideKm] * 500f;

    public static float Seas(Vector2 at, Vector2 middle, PaceSettings pace) => Seas(at, middle, new Numbers(pace));

    static float Seas(Vector2 at, Vector2 middle, in Numbers n)
    {
        if (n.seasShare <= 0f || n.seasWideKm <= 0f) return 0f;
        float r = n.seasWideKm * 500f;
        return S(r + SeasThin, r, World.Distance(at, middle));
    }

    public static float Home(Vector2 at, Vector2 middle, PaceSettings pace) => Home(at, middle, new Numbers(pace));

    static float Home(Vector2 at, Vector2 middle, in Numbers n)
    {
        if (n.homeShare >= 1f) return 0f;
        float r = n.homeKm * 1000f;
        return S(r + Mathf.Max(n.homeFadeKm * 1000f, 1f), r, World.Distance(at, middle));
    }

    public static float Kept(float home, PaceSettings pace) => Mathf.Lerp(1f, pace[HomeShare], home);

    static float Kept(float home, in Numbers n) => Mathf.Lerp(1f, n.homeShare, home);

    const float TogetherSpread = 0.08f;
    const long TogetherKey = 1L << 40;

    public static bool Together(Vector2 site, Vector2 home, float seas, PaceSettings pace) => Together(site, home, seas, new Numbers(pace));

    static bool Together(Vector2 site, Vector2 home, float seas, in Numbers n) =>
        n.homeShare < 1f && seas <= 0f && World.Distance(site, home) < n.homeSightKm * 1000f;

    public const float HomeKnee = 13f, HomeCeiling = 18f;

    public static float Calm(Vector2 at, WeatherCells.Systems s) => Home(at, s.homeAt, s.pace) * (1f - s.pace[HomeShare]);

    public static Vector2 Calmed(Vector2 wind, Vector2 at, WeatherCells.Systems s)
    {
        float v = wind.magnitude;
        if (v <= HomeKnee) return wind;
        float calm = Calm(at, s);
        if (calm <= 0f) return wind;
        float x = (v - HomeKnee) / (HomeCeiling - HomeKnee), eased = HomeKnee + (HomeCeiling - HomeKnee) * (1f - 2f / (1f + Mathf.Exp(2f * x)));
        return wind * (Mathf.Lerp(v, eased, calm) / v);
    }

    public static float Size(int seed, long i, long j, long g, PaceSettings pace, float seas = 0f) => Size(seed, i, j, g, new Numbers(pace), seas);

    static float Size(int seed, long i, long j, long g, in Numbers n, float seas)
    {
        float met = Mathf.Lerp(n.greatShare, n.seasGreat, seas), great = met / Mathf.Max(met + (1f - met) * Mathf.Lerp(GreatSweeps, 1f, seas), 1e-6f);
        float raw = Seeded.Storm(seed, i, j, g, 4) < great ? 0.8f + 0.2f * Seeded.Storm(seed, i, j, g, 5) : 0.65f * Seeded.Storm(seed, i, j, g, 5) * Seeded.Storm(seed, i, j, g, 5);
        return Mathf.Clamp01(raw * n.stormDial);
    }

    public const float ShowerBelow = 0.3f, ShowerTops = 0.3f;
    public const float GreatSweeps = 12f;

    public static bool Tower(float size) => size >= ShowerBelow;

    public static float Lead(float size, PaceSettings pace) => Lead(size, new Numbers(pace));

    static float Lead(float size, in Numbers n) => n.signMinutes * 60f * Mathf.Lerp(1f, EarlierAtMost, size);

    public const float MostFlashesAMinute = 20f;
    const float MiddlingFrom = 1f / 3f, GreatFrom = 0.75f, FlashesFrom = 0.2f, LightMost = 0.025f, MiddlingMost = 0.25f, GreatLeast = 0.5f, TowersFlash = 0.3f;

    public static float Flash(float size, float storm, float towers) =>
        FlashStrength(size) * Mathf.Max(storm, TowersFlash * towers * S(0.55f, 1f, size));

    public static float FlashStrength(float size) =>
        size < MiddlingFrom ? LightMost * Mathf.InverseLerp(FlashesFrom, MiddlingFrom, size)
        : size < GreatFrom ? Mathf.Lerp(LightMost, MiddlingMost, Mathf.InverseLerp(MiddlingFrom, GreatFrom, size))
        : Mathf.Lerp(GreatLeast, 1f, Mathf.InverseLerp(GreatFrom, 1f, size));

    public static float Heart(float u, float over) => Mathf.Lerp(0.5f, 1f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(u / Mathf.Max(over, 1f))));

    public static float FlashesAMinute(float flash) => flash * MostFlashesAMinute;

    public static string Kind(float size) => size < MiddlingFrom ? "light" : size < GreatFrom ? "middling" : "great";

    public const int Beat = 4;
    const double ClearAtLeast = 0.45;

    public static double Gap(float over, double period, float signMinutes)
    {
        double apart = over + 2f * StormRamp;
        return System.Math.Min(System.Math.Max(apart, System.Math.Min(apart + signMinutes * 60.0, ClearAtLeast * period)), period);
    }

    public static double Gap(PaceSettings pace) => Gap(pace[StormMinutes] * 60f, Period(pace), pace[SignMinutes]);

    public const float LightSpeed = 6f, MiddlingSpeed = 5f, GreatSpeed = 4f, Veer = 25f * Mathf.Deg2Rad, Turning = 3000f;

    public static float Speed(float size) => size < MiddlingFrom ? LightSpeed : size < GreatFrom ? MiddlingSpeed : GreatSpeed;

    public static Vector2 Way(int seed, long i, long j, long g, Vector2 steering)
    {
        float a = (Seeded.Storm(seed, i, j, g, 8) - 0.5f) * 2f * Veer, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(steering.x * c - steering.y * s, steering.x * s + steering.y * c);
    }

    static float Guard(in Numbers n) => (n.homeKm + n.homeFadeKm) * 1000f + 1.5f * Spacing;

    static Vector2 Track(int seed, long i, long j, long g, Vector2 ground, Vector2 steering, float gone, Vector2 home, float guard, float homeShare, in LaneRule lane, out float fade)
    {
        fade = 1f;
        if (gone == 0f) return ground;
        return Track(Way(seed, i, j, g, steering), ground, gone, home, guard, homeShare, lane, out fade);
    }

    static Vector2 Track(Vector2 way, Vector2 ground, float gone, Vector2 home, float guard, float homeShare, in LaneRule lane, out float fade)
    {
        var at = Track(way, ground, gone, home, guard, homeShare, out fade);
        return gone == 0f ? at : lane.Keep(ground, at, ref fade);
    }

    static Vector2 Track(Vector2 way, Vector2 ground, float gone, Vector2 home, float guard, float homeShare, out float fade)
    {
        fade = 1f;
        if (gone == 0f) return ground;
        var at = ground + way * gone;
        if (homeShare >= 1f) return at;
        home = World.Near(home, ground);
        float r0 = (ground - home).magnitude;
        if (r0 >= guard) return at;
        var off = at - home;
        float r = off.magnitude;
        if (r >= r0) return at;
        fade = S(r0 - Turning, r0, r);
        return home + (r > 1f ? off / r : new Vector2(-way.y, way.x)) * r0;
    }

    public static void Gather(int seed, double weather, PaceSettings pace, Vector2 around, float radius, WeatherCells.Systems into, float hourShift = 0f)
    {
        double clock = Clock(weather, pace);
        float span = radius + Reach;
        long j0 = (long)System.Math.Floor((around.y - span) / RowSpacing), j1 = (long)System.Math.Floor((around.y + span) / RowSpacing) + 1;
        long i0 = (long)System.Math.Floor((around.x - span) / Spacing - j1 * 0.5), i1 = (long)System.Math.Floor((around.x + span) / Spacing - j0 * 0.5) + 1;
        int ni = (int)(i1 - i0 + 1), nj = (int)(j1 - j0 + 1);
        if (into.sites == null || into.sites.Length < ni * nj) into.sites = new Site[ni * nj];
        into.siteI0 = i0;
        into.siteJ0 = j0;
        into.siteNi = ni;
        into.siteNj = nj;
        into.blowCount = 0;
        double quiet = QuietSeconds(pace);
        var n = new Numbers(pace);
        float earliest = Lead(1f, n);
        var seasAt = SeasMiddle(seed, pace);
        var homeAt = World.HomeCentre;
        var lane = LaneOf(seed, n);
        into.pace = pace;
        into.homeAt = homeAt;
        var steering = WeatherCells.Steering(seed);
        float guard = Guard(n);
        System.Span<double> spacings = stackalloc double[Beat + 1];
        for (int b = 0; b < nj; b++)
            for (int a = 0; a < ni; a++)
            {
                long i = i0 + a, j = j0 + b, c = Column(i, j);
                var t = TimesOf(seed, c, j, n, seasAt, homeAt, lane);
                var ground = c == i ? t.ground : Where(seed, i, j);
                var site = new Site { at = ground, ground = ground, from = ground, to = ground };
                float longest = Over(1f, t.over, t.seas);
                long b0 = BlockOf(clock - longest - CirrusStays - TogetherSpread * t.period, t), b1 = BlockOf(clock + earliest + CirrusRamp + TogetherSpread * t.period, t);
                if (StormLine.Only) b1 = b0 - 1;
                for (long g = b0 * Beat; g < (b1 + 1) * Beat; g++)
                {
                    if (g % Beat == 0) Spacings(seed, c, j, FloorDiv(g, Beat), t, spacings);
                    if (!Comes(seed, c, j, g, t, spacings, quiet, out double overheadAt)) continue;
                    float u = (float)(clock - overheadAt);
                    if (u < -(earliest + CirrusRamp) || u > longest + CirrusStays) continue;
                    float size = SizeOf(seed, c, j, g, t, n, homeAt), lead = Lead(size, n), over = Over(size, t.over, t.seas);
                    if (u < -(lead + CirrusRamp) || u > over + CirrusStays) continue;
                    long ki = t.together ? TogetherKey : c, kj = t.together ? TogetherKey : j;
                    float speed = Speed(size) * (1f - t.seas);
                    var spot = ClearOfHome(t.together ? ground : Spot(seed, c, j, g, ground, t.seas, homeAt, KeepOff(n, guard)), homeAt, size, n);
                    var at = Track(seed, ki, kj, g, spot, steering, speed * (u - 0.5f * over), homeAt, guard, n.homeShare, lane, out float fade);
                    float storm = fade * S(-StormRamp, 0f, u) * S(over + StormRamp, over, u);
                    float towers = fade * S(-TowersLead * lead - VeilRamp, 0f, u) * S(over + TowersStay, over, u);
                    float cirrus = fade * S(-lead - CirrusRamp, -lead + 10f, u) * S(over + CirrusStays, over + 60f, u);
                    float ran = u + GustFront.RunsOutBefore(size, n.gustFront, StormRamp);
                    if (ran > 0f && u < over + StormRamp)
                        GustFront.Lay(into, at, Track(seed, ki, kj, g, spot, steering, speed * 0.5f * over, homeAt, guard, n.homeShare, lane, out _) - Track(seed, ki, kj, g, spot, steering, speed * -0.5f * over, homeAt, guard, n.homeShare, lane, out _), size, fade * S(over + StormRamp, over, u), ran);
                    var disc = new Disc
                    {
                        at = at, size = size, storm = storm, towers = towers, cirrus = cirrus,
                        high = fade * S(-HighLead * lead - VeilRamp, -HighLead * lead, u) * S(over + VeilsStay, over, u),
                        mid = fade * S(-MidLead * lead - VeilRamp, -MidLead * lead, u) * S(over + VeilsStay, over, u),
                        flash = Flash(size, storm * Heart(u, over), towers), nears = -u / lead,
                    };
                    float rank = disc.Rank;
                    if (rank <= site.other.Rank) continue;
                    disc.key = Key(seed, c, j, g);
                    disc.from = Track(seed, ki, kj, g, spot, steering, speed * -0.5f * over, homeAt, guard, n.homeShare, lane, out _);
                    disc.to = Track(seed, ki, kj, g, spot, steering, speed * 0.5f * over, homeAt, guard, n.homeShare, lane, out _);
                    if (rank <= site.Own.Rank)
                    {
                        site.other = disc;
                        continue;
                    }
                    site.other = site.Own;
                    site.Own = disc;
                    site.overheadAt = overheadAt;
                }
                if (!StormLine.Only) AfternoonStorms.Raise(seed, i, c, j, clock, pace, hourShift, t.together ? 0f : t.kept * (1f - t.seas), n.stormDial, ref site, into);
                into.sites[b * ni + a] = site;
            }
    }

    struct Times
    {
        public Vector2 ground;
        public float seas, kept, over;
        public double period, phase, gap;
        public bool together;
    }

    static Times TimesOf(int seed, long i, long j, in Numbers n, Vector2 seasAt, Vector2 homeAt, in LaneRule lane)
    {
        var ground = Where(seed, i, j);
        float seas = Seas(ground, seasAt, n);
        float over = Mathf.Lerp(n.stormMinutes * 60f, SeasOverhead, seas);
        double period = seas <= 0f ? n.period : Mathf.Lerp((float)n.period, (SeasOverhead + SeasEdges) / Mathf.Max(n.seasShare, 0.05f), seas);
        bool together = Together(ground, homeAt, seas, n);
        return new Times
        {
            ground = ground,
            seas = seas,
            kept = Kept(Home(ground, homeAt, n), n) * lane.Kept(ground),
            over = over,
            period = period,
            together = together,
            gap = Gap(over, period, n.signMinutes),
            phase = together ? 0.0 : (((i - j) % 3 + 3) % 3) / 3.0,
        };
    }

    static long FloorDiv(long a, long b) => a >= 0 ? a / b : -((-a + b - 1) / b);

    static long BlockOf(double clock, in Times t) => (long)System.Math.Floor(clock / (Beat * t.period) - t.phase / Beat);

    static void Spacings(int seed, long i, long j, long b, in Times t, System.Span<double> into)
    {
        long ki = t.together ? TogetherKey : i, kj = t.together ? TogetherKey : j;
        double sum = 0.0;
        for (int m = 0; m <= Beat; m++)
        {
            sum += -System.Math.Log(1.0 - Seeded.Storm(seed, ki, kj, b * (Beat + 1) + m, 3));
            into[m] = sum;
        }
        for (int m = 0; m <= Beat; m++) into[m] = sum > 0.0 ? into[m] / sum : (m + 1.0) / (Beat + 1.0);
    }

    static bool Comes(int seed, long i, long j, long g, in Times t, System.Span<double> spacings, double quiet, out double overheadAt)
    {
        long b = FloorDiv(g, Beat);
        int k = (int)(g - b * Beat);
        double free = System.Math.Max(Beat * (t.period - t.gap), 0.0), moved = t.together ? TogetherSpread * (Seeded.Storm(seed, i, j, g, 3) - 0.5) * t.period : 0.0;
        overheadAt = (b * Beat + t.phase) * t.period + k * t.gap + free * spacings[k] + moved;
        if (overheadAt - StormRamp < quiet) return false;
        return t.kept >= 1f || Seeded.Storm(seed, i, j, g, 6) < t.kept;
    }

    static float SizeOf(int seed, long i, long j, long g, in Times t, in Numbers n, Vector2 homeAt)
    {
        if (!t.together) return Size(seed, i, j, g, n, t.seas);
        if (Watched(seed, i, j, g, homeAt, n)) return Mathf.Max(Size(seed, TogetherKey, TogetherKey, g, n, t.seas), WatchedLeast);
        return Mathf.Min(Size(seed, i, j, g, n, t.seas), ShowerMost);
    }

    public const float WatchedLeast = 0.4f, ShowerMost = 0.27f;
    const int WatchedBearing = 10, WatchedDistance = 11;

    static Vector2 WatchedAt(int seed, long g, Vector2 homeAt, in Numbers n)
    {
        float a = 2f * Mathf.PI * Seeded.Storm(seed, TogetherKey, TogetherKey, g, WatchedBearing);
        float least = (n.homeKm + n.homeFadeKm) * 1000f + Spacing, most = Mathf.Max(least, n.homeSightKm * 1000f - Spacing);
        float r = Mathf.Lerp(least, most, Seeded.Storm(seed, TogetherKey, TogetherKey, g, WatchedDistance));
        return homeAt + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
    }

    static bool Watched(int seed, long c, long j, long g, Vector2 homeAt, in Numbers n) => Owns(c, j, WatchedAt(seed, g, homeAt, n));

    public static bool Owns(long c, long j, Vector2 p)
    {
        long wj = (long)System.Math.Round(p.y / RowSpacing), wi = (long)System.Math.Round(p.x / Spacing - wj * 0.5);
        return wj == j && Column(wi, wj) == c;
    }

    public struct Raised
    {
        public int key;
        public Vector2 ground, way, home;
        public double overheadAt;
        public float size, over, speed, guard, homeShare;
        public LaneRule lane;
        public bool ruin, atHome;
        public double swellAt;
    }

    public static Vector2 Along(in Raised r, double clock, out float fade) =>
        Track(r.way, r.ground, r.speed * ((float)(clock - r.overheadAt) - 0.5f * r.over), r.home, r.guard, r.homeShare, r.lane, out fade);

    public static void Raising(int seed, double weather, PaceSettings pace, Vector2 around, float radius, double before, double after, System.Collections.Generic.List<Raised> into) =>
        Raising(seed, weather, pace, around, Vector2.zero, radius, before, after, into);

    public static void Raising(int seed, double weather, PaceSettings pace, Vector2 around, Vector2 downwind, float radius, double before, double after, System.Collections.Generic.List<Raised> into)
    {
        into.Clear();
        if (RuiningStorm.Raised(seed, weather, pace, around, before, after, out var ruin)) into.Add(ruin);
        if (StormsAtHome.Raised(seed, weather, pace, around, before, after, out var home)) into.Add(home);
        double clock = Clock(weather, pace), quiet = QuietSeconds(pace);
        var n = new Numbers(pace);
        var seasAt = SeasMiddle(seed, pace);
        var homeAt = World.HomeCentre;
        var lane = LaneOf(seed, n);
        var steering = WeatherCells.Steering(seed);
        float guard = Guard(n);
        System.Span<double> spacings = stackalloc double[Beat + 1];
        var end = around + downwind;
        float lowX = Mathf.Min(around.x, end.x) - radius, highX = Mathf.Max(around.x, end.x) + radius, lowY = Mathf.Min(around.y, end.y) - radius, highY = Mathf.Max(around.y, end.y) + radius;
        long j0 = (long)System.Math.Floor(lowY / RowSpacing), j1 = (long)System.Math.Floor(highY / RowSpacing) + 1;
        long i0 = (long)System.Math.Floor(lowX / Spacing - j1 * 0.5), i1 = (long)System.Math.Floor(highX / Spacing - j0 * 0.5) + 1;
        float reach2 = downwind.sqrMagnitude;
        for (long j = j0; j <= j1; j++)
            for (long i = i0; i <= i1; i++)
            {
                var near = Where(seed, i, j) - around;
                float along = reach2 > 0f ? Mathf.Clamp01(Vector2.Dot(near, downwind) / reach2) : 0f;
                if ((near - downwind * along).sqrMagnitude > (radius + Spacing) * (radius + Spacing)) continue;
                long c = Column(i, j);
                var t = TimesOf(seed, c, j, n, seasAt, homeAt, lane);
                var ground = c == i ? t.ground : Where(seed, i, j);
                long b0 = BlockOf(clock - after - TogetherSpread * t.period, t), b1 = BlockOf(clock + before + TogetherSpread * t.period, t);
                if (StormLine.Only) b1 = b0 - 1;
                for (long g = b0 * Beat; g < (b1 + 1) * Beat; g++)
                {
                    if (g % Beat == 0) Spacings(seed, c, j, FloorDiv(g, Beat), t, spacings);
                    if (!Comes(seed, c, j, g, t, spacings, quiet, out double overheadAt)) continue;
                    if (overheadAt < clock - after || overheadAt > clock + before) continue;
                    float size = SizeOf(seed, c, j, g, t, n, homeAt);
                    into.Add(new Raised
                    {
                        key = Key(seed, c, j, g),
                        ground = ClearOfHome(t.together ? ground : Spot(seed, c, j, g, ground, t.seas, homeAt, KeepOff(n, guard)), homeAt, size, n),
                        way = Way(seed, t.together ? TogetherKey : c, t.together ? TogetherKey : j, g, steering),
                        home = homeAt,
                        overheadAt = overheadAt,
                        size = size,
                        over = Over(size, t.over, t.seas),
                        speed = Speed(size) * (1f - t.seas),
                        guard = guard,
                        homeShare = n.homeShare,
                        lane = lane,
                    });
                }
            }
    }

    public static void Hold(int seed, Vector2 near, float size, WeatherCells.Systems into, bool there = false)
    {
        float fj = near.y / RowSpacing;
        long cj = (long)System.Math.Round(fj), ci = (long)System.Math.Round(near.x / Spacing - fj * 0.5f);
        const int ni = HeldSites, nj = HeldSites, half = HeldSites / 2;
        if (into.sites == null || into.sites.Length < ni * nj) into.sites = new Site[ni * nj];
        into.siteI0 = ci - half;
        into.siteJ0 = cj - half;
        into.siteNi = ni;
        into.siteNj = nj;
        var moved = there ? near - Where(seed, ci, cj) : Vector2.zero;
        for (int b = 0; b < nj; b++)
            for (int a = 0; a < ni; a++)
            {
                var ground = Where(seed, into.siteI0 + a, into.siteJ0 + b) + moved;
                into.sites[b * ni + a] = new Site { at = ground, ground = ground, from = ground, to = ground };
            }
        into.sites[HeldMiddle] = new Site
        {
            at = Where(seed, ci, cj) + moved,
            ground = Where(seed, ci, cj) + moved,
            from = Where(seed, ci, cj) + moved,
            to = Where(seed, ci, cj) + moved,
            storm = 1f,
            towers = 1f,
            cirrus = 1f,
            high = 1f,
            mid = 1f,
            size = size,
            flash = Flash(size, 1f, 1f),
            key = Key(seed, Column(ci, cj), cj, 0),
        };
        into.blowCount = 0;
        GustFront.Lay(into, into.sites[HeldMiddle].at, Vector2.zero, size, 1f, float.MaxValue);
    }

    public const int SpreadSites = 4, HeldSites = 2 * SpreadSites + 3, HeldMiddle = HeldSites * HeldSites / 2;
    public const float DeckBeyond = 1200f, AnvilFrom = 1500f, AnvilBeyond = 14000f, AnvilDownwind = 10000f, DeckOvercast = 0.85f, DeckHumidity = 0.9f, DeckRain = 0.85f, AnvilVeil = 0.8f;
    const float SpreadsWithin = MostRadius + AnvilBeyond + AnvilDownwind;

    public static float Greatness(float size) => S(0.72f, 0.82f, size);

    public static float Spread(float d, float full, float ends) => 1f - S(full, ends, d);

    public static void Add(Vector2 xz, WeatherCells.Systems s, ref WeatherCells.Local l, ref float sized, ref float sizes)
    {
        if (s.line != null) StormLine.Add(xz, s, ref l, ref sized, ref sizes);
        if (s.ruin.on) RuiningStorm.Add(xz, s.ruin, ref l, ref sized, ref sizes);
        if (s.home.on) AddDisc(xz, s.home.disc, ref l, ref sized, ref sizes);
        if (!Cell(xz, s, out long ci, out long cj)) return;
        Spreads(xz, s, ci, cj, ref l);
        long b0 = System.Math.Max(cj - Around, 0), b1 = System.Math.Min(cj + Around, s.siteNj - 1), a0 = System.Math.Max(ci - Around, 0), a1 = System.Math.Min(ci + Around, s.siteNi - 1);
        for (long b = b0; b <= b1; b++)
            for (long a = a0; a <= a1; a++)
            {
                var site = s.sites[b * s.siteNi + a];
                AddDisc(xz, site.Own, ref l, ref sized, ref sizes);
                AddDisc(xz, site.other, ref l, ref sized, ref sizes);
            }
    }

    internal static void HighCloud(Vector2 xz, WeatherCells.Systems s, ref HighClouds.Told into)
    {
        if (s.ruin.on) HighCloud(xz, s.ruin.disc, ref into);
        if (s.home.on) HighCloud(xz, s.home.disc, ref into);
        if (!Cell(xz, s, out long ci, out long cj)) return;
        long b0 = System.Math.Max(cj - Around, 0), b1 = System.Math.Min(cj + Around, s.siteNj - 1), a0 = System.Math.Max(ci - Around, 0), a1 = System.Math.Min(ci + Around, s.siteNi - 1);
        for (long b = b0; b <= b1; b++)
            for (long a = a0; a <= a1; a++)
            {
                var site = s.sites[b * s.siteNi + a];
                HighCloud(xz, site.Own, ref into);
                HighCloud(xz, site.other, ref into);
            }
    }

    static void HighCloud(Vector2 xz, in Disc disc, ref HighClouds.Told into)
    {
        float much = disc.cirrus <= 0f ? 0f : Signs(xz, disc) * disc.cirrus;
        if (much <= 0f) return;
        var way = (disc.to - disc.from).normalized;
        float r = Radius(disc.size);
        into.Storm(much, S(0.6f * r, -0.6f * r, Vector2.Dot(xz - disc.at, way)), disc.at, way, r, disc.size, disc.nears);
    }

    internal static void AddDisc(Vector2 xz, in Disc disc, ref WeatherCells.Local l, ref float sized, ref float sizes)
    {
        if (disc.cirrus <= 0f && disc.towers <= 0f && disc.high <= 0f && disc.mid <= 0f) return;
        float d = (disc.at - xz).magnitude, r = Radius(disc.size);
        float own = Signs(xz, disc), w = Rain(d, disc.size);
        if (own <= 0f && d > r * TopsWide + CloudsBeyond) return;
        l.storm = Mathf.Max(l.storm, w * disc.storm);
        sized += w * disc.storm;
        sizes += w * disc.storm * disc.size;
        l.cirrus = Mathf.Max(l.cirrus, own * disc.cirrus);
        l.high = Mathf.Max(l.high, own * disc.high);
        l.mid = Mathf.Max(l.mid, own * disc.mid);
        l.overcast = Mathf.Max(l.overcast, w * disc.storm * 0.7f);
        l.humidity = Mathf.Max(l.humidity, w * disc.storm);
        if (disc.towers <= 0f) return;
        l.humidity = Mathf.Max(l.humidity, Mathf.Clamp01(l.humidity + disc.towers * Bump(d / (r * TopsWide + CloudsBeyond))));
        l.tops = Mathf.Max(l.tops, disc.towers * Mathf.Lerp(0.6f, 1f, disc.size) * Mathf.Lerp(ShowerTops, 1f, S(ShowerMost, ShowerBelow, disc.size)) * Bump(d / (r * TopsWide)));
    }

    static void Spreads(Vector2 xz, WeatherCells.Systems s, long ci, long cj, ref WeatherCells.Local l)
    {
        long b0 = System.Math.Max(cj - SpreadSites, 0), b1 = System.Math.Min(cj + SpreadSites, s.siteNj - 1), a0 = System.Math.Max(ci - SpreadSites, 0), a1 = System.Math.Min(ci + SpreadSites, s.siteNi - 1);
        for (long b = b0; b <= b1; b++)
            for (long a = a0; a <= a1; a++)
            {
                var site = s.sites[b * s.siteNi + a];
                SpreadOf(xz, site.Own, ref l);
                SpreadOf(xz, site.other, ref l);
            }
    }

    internal static void SpreadOf(Vector2 xz, in Disc disc, ref WeatherCells.Local l)
    {
        if (disc.storm <= 0f || disc.size < 0.72f) return;
        float d = (disc.at - xz).magnitude;
        if (d >= SpreadsWithin) return;
        float r = Radius(disc.size), great = Greatness(disc.size) * disc.storm;
        l.spreadDeck = Mathf.Max(l.spreadDeck, great * Spread(d, r, r + DeckBeyond));
        l.spreadRain = Mathf.Max(l.spreadRain, great * Spread(d, r - RainEdge, r + RainEdge));
        var drift = disc.to - disc.from;
        var anvilAt = disc.at + (drift.sqrMagnitude > 1f ? drift.normalized * AnvilDownwind : Vector2.zero);
        l.spreadAnvil = Mathf.Max(l.spreadAnvil, great * Spread((anvilAt - xz).magnitude, r + AnvilFrom, r + AnvilBeyond));
    }

    public static float StormAt(Vector2 xz, WeatherCells.Systems s)
    {
        float storm = s.line != null ? StormLine.StormAt(xz, s) : 0f;
        if (s.ruin.on) storm = Mathf.Max(storm, RuiningStorm.StormAt(xz, s.ruin));
        if (s.home.on) storm = Mathf.Max(storm, Rain((s.home.disc.at - xz).magnitude, s.home.disc.size) * s.home.disc.storm);
        if (!Cell(xz, s, out long ci, out long cj)) return storm;
        long b0 = System.Math.Max(cj - Around, 0), b1 = System.Math.Min(cj + Around, s.siteNj - 1), a0 = System.Math.Max(ci - Around, 0), a1 = System.Math.Min(ci + Around, s.siteNi - 1);
        for (long b = b0; b <= b1; b++)
            for (long a = a0; a <= a1; a++)
            {
                var site = s.sites[b * s.siteNi + a];
                if (site.storm > 0f) storm = Mathf.Max(storm, Rain((site.at - xz).magnitude, site.size) * site.storm);
                if (site.other.storm > 0f) storm = Mathf.Max(storm, Rain((site.other.at - xz).magnitude, site.other.size) * site.other.storm);
            }
        return storm;
    }

    public static bool Strongest(Vector2 xz, WeatherCells.Systems s, out long i, out long j)
    {
        i = j = 0;
        if (!Cell(xz, s, out long ci, out long cj)) return false;
        i = ci + s.siteI0;
        j = cj + s.siteJ0;
        float best = 0f;
        long b0 = System.Math.Max(cj - Around, 0), b1 = System.Math.Min(cj + Around, s.siteNj - 1), a0 = System.Math.Max(ci - Around, 0), a1 = System.Math.Min(ci + Around, s.siteNi - 1);
        for (long b = b0; b <= b1; b++)
            for (long a = a0; a <= a1; a++)
            {
                var site = s.sites[b * s.siteNi + a];
                float v = Mathf.Max(Strength(xz, site.Own), Strength(xz, site.other));
                if (v <= best) continue;
                best = v;
                i = a + s.siteI0;
                j = b + s.siteJ0;
            }
        return true;
    }

    static float Strength(Vector2 xz, in Disc disc) =>
        disc.storm <= 0f && disc.towers <= 0f ? 0f : Mathf.Max(Rain((disc.at - xz).magnitude, disc.size), 0.5f * Signs(xz, disc)) * Mathf.Max(disc.storm, 0.001f * disc.towers);

    const int Around = 3;
    const float CloudsBeyond = 1500f;

    static bool Cell(Vector2 xz, WeatherCells.Systems s, out long ci, out long cj)
    {
        float fj = xz.y / RowSpacing, fi = xz.x / Spacing - fj * 0.5f;
        ci = (long)System.Math.Round(fi) - s.siteI0;
        cj = (long)System.Math.Round(fj) - s.siteJ0;
        return s.siteNi > 0 && ci >= 0 && cj >= 0 && ci < s.siteNi && cj < s.siteNj;
    }

    public static bool SiteAt(long i, long j, WeatherCells.Systems s, out Site site)
    {
        site = default;
        long a = i - s.siteI0, b = j - s.siteJ0;
        if (s.siteNi <= 0 || a < 0 || b < 0 || a >= s.siteNi || b >= s.siteNj) return false;
        site = s.sites[b * s.siteNi + a];
        return true;
    }

    public static int Count(WeatherCells.Systems s) => s.siteNi * s.siteNj;

    public static void Flashing(WeatherCells.Systems s, System.Collections.Generic.List<Disc> into)
    {
        into.Clear();
        if (s.home.on && s.home.disc.flash > 0f) into.Add(s.home.disc);
        for (int i = 0; s.sites != null && i < Count(s); i++)
        {
            if (s.sites[i].flash > 0f) into.Add(s.sites[i].Own);
            if (s.sites[i].other.flash > 0f) into.Add(s.sites[i].other);
        }
    }

    public const int SitesAround = (int)(World.Around / Spacing);

    public static long Column(long i, long j) => World.Column(i, j * 0.5, Spacing, SitesAround);

    static Vector2 Spot(int seed, long c, long j, long g, Vector2 ground, float seas, Vector2 home, float keepOff)
    {
        var off = (1f - seas) * new Vector2((Seeded.Storm(seed, c, j, g, 12) - 0.5f) * Spacing, (Seeded.Storm(seed, c, j, g, 13) - 0.5f) * RowSpacing);
        float from = World.Distance(ground, home);
        return from < keepOff && World.Distance(ground + off, home) < from ? ground - off : ground + off;
    }

    static float HomeClear(float size, in Numbers n) => n.homeKm * 1000f + Radius(size) + RainEdge + n.gustFront;

    static Vector2 ClearOfHome(Vector2 spot, Vector2 home, float size, in Numbers n)
    {
        if (n.homeShare > 0f) return spot;
        var near = World.Near(home, spot);
        var off = spot - near;
        float d = off.magnitude, need = HomeClear(size, n);
        return d >= need ? spot : near + (d > 1f ? off / d : Vector2.right) * need;
    }

    static float KeepOff(in Numbers n, float guard) => n.homeShare < 1f ? guard + Spacing : 0f;

    static Vector2 Where(int seed, long i, long j)
    {
        long c = Column(i, j);
        return new((float)((i + j * 0.5) * Spacing) + (Seeded.Storm(seed, c, j, 0, 1) - 0.5f) * 2f * Nudge, (float)(j * RowSpacing) + (Seeded.Storm(seed, c, j, 0, 2) - 0.5f) * 2f * Nudge);
    }

    const int SitesApart = 1 << 9, PeriodsApart = 1 << 12;
    const uint IdMask = 0x3fffffffu;

    public static int KeyOf(int seed, long i, long j, long g) => Key(seed, i, j, g);

    static int Key(int seed, long i, long j, long g)
    {
        unchecked
        {
            uint x = (uint)(i & (SitesApart - 1)) | (uint)(j & (SitesApart - 1)) << 9 | (uint)(g & (PeriodsApart - 1)) << 18;
            x = (x ^ (uint)(Seeded.Storm(seed, 0, 0, 0, 9) * 16777216f) << 6) & IdMask;
            x = x * 0x2C1B3C6Du & IdMask;
            x ^= x >> 15;
            x = x * 0x297A2D39u & IdMask;
            x ^= x >> 13;
            return (int)(x | 0x40000000u);
        }
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Bump(float r) => r >= 1f ? 0f : (1f - r * r) * (1f - r * r);
}
