using UnityEngine;

// The great storm that ruins the home village (S06, D8): one storm of its own, of the largest size, begun at a moment it is handed (RuinDay, the day of the world's clock; 0 is never) and never by itself. It comes in off the sea, over the village and on over the hill at Speed, one more disc in the weather (WeatherCells.Systems.ruin), read by Storms.Add and Storms.StormAt as a front's line of storms is. Its signs are RuinSignDays long: a long swell from its quarter with no wind behind it, high cloud thickening, the birds gone, its towers over the sea and their flashes, then the grey veil every storm has. The moment is one of the pace's settings, so every machine and every save that has the pace has the storm. Calms and fogs are planned as if it were not coming, so none moves when it begins, and it blows them away. Under it a cold front's squall and its warning, a lesser storm's gust front and a front's gusts are its own wind instead (Quells), and no shower falls under it or its grey veil (Under). Never begun, or once it is past, the weather is as it is without it. A pure sum of the seed, the pace and the clock (D2).
public enum RuinStage
{
    NotBegun,
    Signs,
    Overhead,
    Past,
}

public enum RuinSign
{
    Swell,
    HighCloud,
    BirdsGone,
    Towers,
    Flashes,
    GreyVeil,
}

public static class RuiningStorm
{
    public const float Size = 1f, Speed = 10f, RainFrom = 600f, VeilStays = 150f, WindSpeed = 35f, SwellRises = 600f, SwellFrom = 0.45f, SwellStays = 1200f, SwellSource = 60000f, SwellGrowsFrom = 40000f, BirdsStayDays = 1f;
    public const int Key = 0x30000001;
    public const float OwnVeilLead = 740f;
    static readonly float[] leads = { 1f, 0.8f, 0.6f, 0.5f, 0.4f, 0.2f };
    static readonly string[] words =
    {
        "a long swell from the storm's quarter, with no wind behind it", "high cloud thickening from its quarter", "the birds gone out and not come home",
        "its towers on the horizon", "their flashes by night", "its grey veil",
    };

    public static readonly RuinSign[] Signs = (RuinSign[])System.Enum.GetValues(typeof(RuinSign));

    public static readonly WeatherSetting RuinDay = new("ruinDay", 0f, 0f, 100000f, "the day of the world's clock the storm that ruins the village begins its signs (0 never)");
    public static readonly WeatherSetting RuinSignDays = new("ruinSignDays", 3f, 0.25f, 30f, "how many days the signs of the storm that ruins the village last");

    public struct Now
    {
        public bool on;
        public Vector2 way;
        public Storms.Disc disc;

        public readonly float Flash => Storms.Flash(disc.size, disc.storm, disc.towers);
    }

    public static bool Begun(PaceSettings pace) => pace[RuinDay] > 0f;

    public static PaceSettings Begin(PaceSettings pace, double world)
    {
        if (!Begun(pace)) pace[RuinDay] = (float)(System.Math.Max(world, 1.0) / pace.DaySeconds);
        return pace;
    }

    public static RuinSaved Saved(PaceSettings pace, string village = null) => new() { day = pace[RuinDay], signDays = pace[RuinSignDays], village = village ?? "" };

    public static PaceSettings Restored(PaceSettings pace, RuinSaved saved)
    {
        pace[RuinDay] = saved.day;
        if (saved.Begun) pace[RuinSignDays] = saved.signDays;
        return pace;
    }

    public static PaceSettings Without(PaceSettings pace)
    {
        pace[RuinDay] = 0f;
        pace[RuinSignDays] = RuinSignDays.byDefault;
        return pace;
    }

    public static float SignSeconds(PaceSettings pace) => (float)(pace[RuinSignDays] * pace.DaySeconds);

    public static float Over => Storms.Radius(Size) * 2f / Speed;

    public static double BegunAt(PaceSettings pace) => Begun(pace) ? pace[RuinDay] * pace.DaySeconds : double.PositiveInfinity;

    public static double OverheadAt(PaceSettings pace) => BegunAt(pace) + SignSeconds(pace);

    public static double PastAt(PaceSettings pace) => OverheadAt(pace) + Over;

    public static float Since(PaceSettings pace, double world) => (float)(world - OverheadAt(pace));

    public static RuinStage StageAt(PaceSettings pace, double world) =>
        !Begun(pace) || world < BegunAt(pace) ? RuinStage.NotBegun : world < OverheadAt(pace) ? RuinStage.Signs : world < PastAt(pace) ? RuinStage.Overhead : RuinStage.Past;

    static float Lead(RuinSign sign, float seconds) => sign == RuinSign.GreyVeil ? Mathf.Min(OwnVeilLead, leads[(int)sign] * seconds) : leads[(int)sign] * seconds;

    public static double ComesAt(RuinSign sign, PaceSettings pace) => OverheadAt(pace) - Lead(sign, SignSeconds(pace));

    public static string Words(RuinSign sign) => words[(int)sign];

    public static float SignAt(RuinSign sign, PaceSettings pace, double world)
    {
        if (!Begun(pace)) return 0f;
        float u = Since(pace, world), all = SignSeconds(pace), lead = Lead(sign, all);
        float last = sign == RuinSign.GreyVeil ? 0f : Lead(sign + 1, all), stays = sign == RuinSign.BirdsGone ? BirdsStayDays * (float)pace.DaySeconds : sign == RuinSign.Swell ? SwellStays : VeilStays;
        float full = sign == RuinSign.Swell ? Mathf.Min(SwellRises, lead - last) : lead - last;
        return S(-lead, -lead + Mathf.Max(full, 1f), u) * S(Over + stays, Over, u);
    }

    public static float BirdsHome(PaceSettings pace, double world) => 1f - SignAt(RuinSign.BirdsGone, pace, world);

    public static Vector2 Village(int seed) => IslandsSeen.Home(seed).Village;

    public static Vector2 Way(int seed) => -IslandsSeen.Home(seed).VillageWay;

    public static Now At(int seed, double weather, PaceSettings pace, Vector2 around)
    {
        var now = new Now();
        if (!Begun(pace)) return now;
        double world = pace.WorldAt(weather);
        float u = Since(pace, world);
        if (u < -SignSeconds(pace) || u > Over + VeilStays) return now;
        now.on = true;
        now.way = Way(seed);
        var village = World.Near(Village(seed), around);
        float half = 0.5f * Over * Speed, high = SignAt(RuinSign.HighCloud, pace, world);
        now.disc = new Storms.Disc
        {
            at = village + now.way * (Speed * u - half),
            from = village - now.way * half,
            to = village + now.way * half,
            size = Size,
            storm = S(-RainFrom, -RainFrom * 0.5f, u) * S(Over + VeilStays, Over, u),
            cirrus = high,
            high = high,
            mid = SignAt(RuinSign.GreyVeil, pace, world),
            towers = SignAt(RuinSign.Towers, pace, world),
        };
        return now;
    }

    public static void Add(Vector2 xz, in Now now, ref WeatherCells.Local l, ref float sized, ref float sizes)
    {
        Storms.SpreadOf(xz, now.disc, ref l);
        Storms.AddDisc(xz, now.disc, ref l, ref sized, ref sizes);
    }

    public static float StormAt(Vector2 xz, in Now now) => now.on ? Storms.Rain((now.disc.at - xz).magnitude, now.disc.size) * now.disc.storm : 0f;

    public static float Under(Vector2 xz, in Now now)
    {
        if (!now.on) return 0f;
        var spread = default(WeatherCells.Local);
        Storms.SpreadOf(xz, now.disc, ref spread);
        return Mathf.Clamp01(Mathf.Max(StormAt(xz, now), spread.mid));
    }

    public static void Quells(Vector2 xz, in Now now, ref WeatherCells.Local l)
    {
        if (!now.on) return;
        float left = 1f - StormAt(xz, now);
        l.blow *= left;
        l.gusty *= left;
    }

    public static Vector2 Blown(Vector2 wind, Vector2 xz, in Now now) => now.on ? Vector2.Lerp(wind, now.way * WindSpeed, StormAt(xz, now)) : wind;

    public static bool Raised(int seed, double weather, PaceSettings pace, Vector2 around, double before, double after, out Storms.Raised raised)
    {
        raised = default;
        if (!Begun(pace)) return false;
        double clock = Storms.Clock(weather, pace), overhead = clock - Since(pace, pace.WorldAt(weather));
        if (overhead < clock - after || overhead > clock + before) return false;
        raised = new Storms.Raised
        {
            key = Key, ground = World.Near(Village(seed), around), way = Way(seed), home = World.HomeCentre, overheadAt = overhead, size = Size, over = Over, speed = Speed, homeShare = 1f,
            ruin = true, swellAt = overhead - SignSeconds(pace),
        };
        return true;
    }

    public static float SwellShare(in Storms.Raised r, Vector2 place, double clock)
    {
        float u = (float)(clock - r.overheadAt), off = (Storms.Along(r, clock, out _) - r.ground).magnitude;
        float comes = S(0f, SwellRises, (float)(clock - r.swellAt)) * S(r.over + SwellStays, r.over, u);
        float grown = u > 0f ? 1f : Mathf.Lerp(SwellFrom, 1f, S(SwellGrowsFrom, Storms.Radius(r.size), off));
        return comes * grown;
    }

    public sealed class Kind : WeatherKind
    {
        static readonly WeatherSign[] signs = System.Array.ConvertAll(RuiningStorm.Signs, s => new WeatherSign(RuiningStorm.Words(s), leads[(int)s], 0.02f, true, true));

        public override string Name => "ruining-storm";

        public override int Order => 80;

        public override WeatherSetting[] Settings => new[] { RuinDay, RuinSignDays };

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => SignSeconds(pace);

        public override bool Given(PaceSettings pace) => Begun(pace);

        public override string Say(PaceSettings pace) => Begun(pace) ? string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "the storm that ruins the village begun on day {0:0.##}, its signs {1:0.##} days", pace[RuinDay], pace[RuinSignDays]) : null;

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => StormAt(place, At(seed, pace.Weather(world), pace, place));

        public override SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s)
        {
            if (!Begun(pace)) return null;
            return (at, into) =>
            {
                foreach (var sign in RuiningStorm.Signs) into[(int)sign] = SignAt(sign, pace, at);
            };
        }
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
