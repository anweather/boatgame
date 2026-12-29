using UnityEngine;

// The great storm that ruins the home village (S06, D8): one storm of its own, of the largest size, begun at a moment it is handed (RuinDay, the day of the world's clock; 0 is never) and never by itself. It comes in off the sea, over the village and on over the hill at Speed, one more disc in the weather (WeatherCells.Systems.ruin), read by Storms.Add and Storms.StormAt as a front's line of storms is. Its shape (#1648, StormShape, its lengths settings of the pace) is laid on the disc in rings, so each place has its own hour as the storm crosses: the wall at the disc's edge, the height in pushes, the still eye at its middle with the cloud open over it, the wind back from the other side with a wall as hard, and a tail of rain. HereAt says a place's hour, wind, rain and roar, WallAt where the wall stands, for whoever draws and sounds it. Its signs are RuinSignDays long: a long swell from its quarter with no wind behind it, high cloud thickening, the birds gone, its towers over the sea and their flashes, then the grey veil every storm has. The moment is one of the pace's settings, so every machine and every save that has the pace has the storm. Calms and fogs are planned as if it were not coming, so none moves when it begins, and it blows them away. Never begun, or once it is past, the weather is as it is without it. A pure sum of the seed, the pace and the clock (D2).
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
    public const float Size = 1f, Speed = 10f, RainFrom = 600f, VeilStays = 150f, WindSpeed = 35f, SwellRises = 600f, SwellFrom = 0.45f, SwellStays = 1200f, SwellSource = 60000f, SwellGrowsFrom = 40000f, MendedIn = 520f, BirdsStayDays = 1f, WallSeenFrom = 600f, WallWholeFrom = 300f, WallTall = 1500f, RainSheet = 0.85f, RoundTheEye = 0.7f;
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
    public static readonly WeatherSetting RuinRise = new("ruinRise", 3f, 0f, 15f, "how many minutes the storm that ruins the village rises from its wall to its height");
    public static readonly WeatherSetting RuinHeight = new("ruinHeight", 5f, 1f, 30f, "how many minutes its height lasts before the eye");
    public static readonly WeatherSetting RuinEye = new("ruinEye", 3f, 1f, 15f, "how many minutes its eye is still");
    public static readonly WeatherSetting RuinSecond = new("ruinSecond", 4f, 1f, 30f, "how many minutes its second height lasts, the wind from the other side");
    public static readonly WeatherSetting RuinTail = new("ruinTail", 7f, 0.5f, 30f, "how many minutes its tail takes to die away to rain");
    public static readonly WeatherSetting RuinPushes = new("ruinPushes", 3f, 1f, 9f, "how many great pushes its height has");
    public static readonly WeatherSetting RuinPushesAfter = new("ruinPushesAfter", 2f, 1f, 9f, "how many great pushes its second height has");
    public static readonly WeatherSetting RuinWall = new("ruinWall", 0.8f, 0.3f, 1f, "its wind at the wall, as a share of its height's");
    public static readonly WeatherSetting RuinLull = new("ruinLull", 0.65f, 0.2f, 1f, "its wind in the lull between two pushes, as a share of a push's");
    static readonly WeatherSetting[] shaped = { RuinRise, RuinHeight, RuinEye, RuinSecond, RuinTail, RuinPushes, RuinPushesAfter, RuinWall, RuinLull };

    public struct Now
    {
        public bool on;
        public Vector2 way;
        public Storms.Disc disc;
        public StormShape shape;
        public float since;

        public readonly float Flash => Storms.Flash(disc.size, disc.storm, disc.towers);
    }

    public struct Here
    {
        public StormPart part;
        public float since, blow, rain, open, roar, holds;
        public Vector2 way;
    }

    public struct Wall
    {
        public bool on;
        public Vector2 at, way;
        public float tall, speed, strikesIn, seen;
    }

    public static StormShape ShapeOf(PaceSettings pace) => new()
    {
        rise = pace[RuinRise] * 60f, height = pace[RuinHeight] * 60f, eye = pace[RuinEye] * 60f, second = pace[RuinSecond] * 60f, tail = pace[RuinTail] * 60f,
        pushes = Mathf.RoundToInt(pace[RuinPushes]), pushesAfter = Mathf.RoundToInt(pace[RuinPushesAfter]), wall = pace[RuinWall], lull = pace[RuinLull],
    };

    public static PaceSettings Shaped(PaceSettings pace, StormShape shape)
    {
        pace[RuinRise] = shape.rise / 60f;
        pace[RuinHeight] = shape.height / 60f;
        pace[RuinEye] = shape.eye / 60f;
        pace[RuinSecond] = shape.second / 60f;
        pace[RuinTail] = shape.tail / 60f;
        pace[RuinPushes] = shape.pushes;
        pace[RuinPushesAfter] = shape.pushesAfter;
        pace[RuinWall] = shape.wall;
        pace[RuinLull] = shape.lull;
        return pace;
    }

    public static bool Begun(PaceSettings pace) => pace[RuinDay] > 0f;

    public static PaceSettings Begin(PaceSettings pace, double world)
    {
        if (!Begun(pace)) pace[RuinDay] = (float)(System.Math.Max(world, 1.0) / pace.DaySeconds);
        return pace;
    }

    public static PaceSettings BeginAfterAny(int seed, PaceSettings pace, double world) => Begin(pace, StormsAtHome.BeginsAfter(seed, pace, world, MendedIn));

    public static RuinSaved Saved(PaceSettings pace, string village = null) => new() { day = pace[RuinDay], signDays = pace[RuinSignDays], shape = ShapeOf(pace), village = village ?? "" };

    public static PaceSettings Restored(PaceSettings pace, RuinSaved saved)
    {
        pace[RuinDay] = saved.day;
        if (!saved.Begun) return pace;
        pace[RuinSignDays] = saved.signDays;
        return Shaped(pace, saved.shape);
    }

    public static PaceSettings Without(PaceSettings pace)
    {
        pace[RuinDay] = 0f;
        pace[RuinSignDays] = RuinSignDays.byDefault;
        foreach (var s in shaped) pace[s] = s.byDefault;
        return pace;
    }

    public static float SignSeconds(PaceSettings pace) => (float)(pace[RuinSignDays] * pace.DaySeconds);

    public static float Over(PaceSettings pace) => ShapeOf(pace).Over;

    public static double BegunAt(PaceSettings pace) => Begun(pace) ? pace[RuinDay] * pace.DaySeconds : double.PositiveInfinity;

    public static double OverheadAt(PaceSettings pace) => BegunAt(pace) + SignSeconds(pace);

    public static double PastAt(PaceSettings pace) => OverheadAt(pace) + Over(pace);

    public static float Since(PaceSettings pace, double world) => (float)(world - OverheadAt(pace));

    public static RuinStage StageAt(PaceSettings pace, double world) =>
        !Begun(pace) || world < BegunAt(pace) ? RuinStage.NotBegun : world < OverheadAt(pace) ? RuinStage.Signs : world < PastAt(pace) ? RuinStage.Overhead : RuinStage.Past;

    static float Lead(RuinSign sign, float seconds) => sign == RuinSign.GreyVeil ? Mathf.Min(OwnVeilLead, leads[(int)sign] * seconds) : leads[(int)sign] * seconds;

    public static double ComesAt(RuinSign sign, PaceSettings pace) => OverheadAt(pace) - Lead(sign, SignSeconds(pace));

    public static string Words(RuinSign sign) => words[(int)sign];

    public static float SignAt(RuinSign sign, PaceSettings pace, double world)
    {
        if (!Begun(pace)) return 0f;
        float u = Since(pace, world), all = SignSeconds(pace), lead = Lead(sign, all), over = Over(pace);
        float last = sign == RuinSign.GreyVeil ? 0f : Lead(sign + 1, all), stays = sign == RuinSign.BirdsGone ? BirdsStayDays * (float)pace.DaySeconds : sign == RuinSign.Swell ? SwellStays : VeilStays;
        float full = sign == RuinSign.Swell ? Mathf.Min(SwellRises, lead - last) : lead - last;
        return S(-lead, -lead + Mathf.Max(full, 1f), u) * S(over + stays, over, u);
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
        var shape = ShapeOf(pace);
        if (u < -SignSeconds(pace) || u > shape.Over + VeilStays) return now;
        now.on = true;
        now.shape = shape;
        now.since = u;
        now.way = Way(seed);
        var village = World.Near(Village(seed), around);
        float half = shape.Middle * Speed, high = SignAt(RuinSign.HighCloud, pace, world);
        now.disc = new Storms.Disc
        {
            at = village + now.way * (Speed * u - half),
            from = village - now.way * half,
            to = village + now.way * half,
            size = Size, nears = -u / (float)SignSeconds(pace),
            storm = S(-RainFrom, -RainFrom * 0.5f, u) * S(shape.Over + VeilStays, shape.Over, u),
            cirrus = high,
            high = high,
            mid = SignAt(RuinSign.GreyVeil, pace, world),
            towers = SignAt(RuinSign.Towers, pace, world),
        };
        return now;
    }

    public static Here HereAt(Vector2 xz, in Now now)
    {
        var here = new Here { part = StormPart.Before, way = now.way };
        if (!now.on) return here;
        var shape = now.shape;
        var off = xz - now.disc.at;
        float ahead = Vector2.Dot(off, now.way), across = Vector2.Dot(off, new Vector2(now.way.y, -now.way.x)), from = off.magnitude / Speed;
        float turned = Mathf.Clamp(ahead / Mathf.Max(1f, shape.eye * 0.5f * Speed), -1f, 1f), front = 0.5f + 0.5f * turned, first = shape.Middle - from, second = shape.Middle + from;
        here.since = ahead >= 0f ? first : second;
        here.part = shape.PartAt(here.since);
        here.way = now.way * turned + new Vector2(now.way.y, -now.way.x) * (Mathf.Sqrt(1f - turned * turned) * (across < 0f ? -1f : 1f));
        float Both(float back, float fore) => Mathf.Lerp(back, fore, front);
        here.blow = Both(shape.Blow(second), shape.Blow(first)) * now.disc.storm;
        here.rain = Both(shape.Rain(second), shape.Rain(first)) * now.disc.storm;
        here.open = Both(shape.Open(second), shape.Open(first));
        here.roar = Both(shape.Roar(second), shape.Roar(first)) * now.disc.storm;
        here.holds = Both(shape.Holds(second), shape.Holds(first)) * now.disc.storm;
        return here;
    }

    public static Wall WallAt(Vector2 xz, in Now now)
    {
        if (!now.on || now.since >= now.shape.Over) return default;
        float wide = now.shape.Middle * Speed, ahead = Vector2.Dot(xz - now.disc.at, now.way), across = Vector2.Dot(xz - now.disc.at, new Vector2(now.way.y, -now.way.x));
        if (Mathf.Abs(across) >= wide) return default;
        float gone = ahead - Mathf.Sqrt(wide * wide - across * across), strikes = gone / Speed;
        return new Wall { on = true, at = xz - now.way * gone, way = now.way, tall = WallTall, speed = Speed, strikesIn = strikes, seen = now.disc.storm * S(WallSeenFrom, WallWholeFrom, strikes) };
    }

    static float SizeFor(float blow) => WeatherHere.SizeBlowing(WeatherCells.Strength(blow * SeaWeather.Table(SeaWeather.Speeds, WeatherHere.StormWind(Size))));

    static float StormOf(in Here here) => here.rain * S(0f, RoundTheEye, here.blow);

    public static void Add(Vector2 xz, in Now now, ref WeatherCells.Local l, ref float sized, ref float sizes)
    {
        var here = HereAt(xz, now);
        var off = xz - now.disc.at;
        float ahead = Vector2.Dot(off, now.way), radius = Storms.Radius(Size), front = S(-radius, radius, ahead);
        var seenAt = now.disc.at + off * (radius / (Speed * Mathf.Lerp(now.shape.Over - now.shape.Middle, now.shape.Middle, front)));
        var bright = new WeatherCells.Local();
        var dry = now.disc;
        dry.storm = 0f;
        float none = 0f, still = 0f, shut = 1f - here.open;
        Storms.SpreadOf(seenAt, now.disc, ref bright);
        Storms.AddDisc(seenAt, dry, ref bright, ref none, ref still);
        float storm = StormOf(here), wet = Mathf.Max(storm, here.rain * RainSheet);
        l.humidity *= 1f - here.open * now.disc.storm;
        l.overcast *= 1f - here.open * now.disc.storm;
        l.tops *= 1f - here.open * now.disc.storm;
        l.rainSheet *= 1f - here.open * now.disc.storm;
        l.storm = Mathf.Max(l.storm, storm);
        sized += storm;
        sizes += storm * SizeFor(here.blow);
        l.cirrus = Mathf.Max(l.cirrus, bright.cirrus * shut);
        l.high = Mathf.Max(l.high, bright.high * shut);
        l.mid = Mathf.Max(l.mid, bright.mid * shut);
        l.tops = Mathf.Max(l.tops, bright.tops * shut);
        l.overcast = Mathf.Max(l.overcast, Mathf.Max(storm * 0.7f, here.rain * Storms.DeckOvercast));
        l.humidity = Mathf.Max(l.humidity, Mathf.Max(bright.humidity * shut, wet));
        l.rainSheet = Mathf.Max(l.rainSheet, here.rain * RainSheet);
        l.spreadDeck = Mathf.Max(l.spreadDeck, bright.spreadDeck * shut);
        l.spreadRain = Mathf.Max(l.spreadRain, bright.spreadRain * shut * here.rain);
        l.spreadAnvil = Mathf.Max(l.spreadAnvil, bright.spreadAnvil * shut);
    }

    public static float StormAt(Vector2 xz, in Now now) => now.on ? StormOf(HereAt(xz, now)) : 0f;

    public static float HoldsAt(Vector2 xz, in Now now) => now.on ? HereAt(xz, now).holds : 0f;

    public static float Hushes(float storm, Vector2 xz, in Now now) => now.on ? Mathf.Max(storm, HoldsAt(xz, now)) : storm;

    public static float Stills(float still, Vector2 xz, in Now now)
    {
        if (!now.on) return still;
        var here = HereAt(xz, now);
        return Mathf.Lerp(still, here.open * (1f - Mathf.Clamp01(here.blow * 4f)), here.holds);
    }

    public static Vector2 Blown(Vector2 wind, Vector2 xz, in Now now)
    {
        if (!now.on) return wind;
        var here = HereAt(xz, now);
        return Vector2.Lerp(wind, here.way * (WindSpeed * here.blow), here.holds);
    }

    public static bool Raised(int seed, double weather, PaceSettings pace, Vector2 around, double before, double after, out Storms.Raised raised)
    {
        raised = default;
        if (!Begun(pace)) return false;
        double clock = Storms.Clock(weather, pace), overhead = clock - Since(pace, pace.WorldAt(weather));
        if (overhead < clock - after || overhead > clock + before) return false;
        raised = new Storms.Raised
        {
            key = Key, ground = World.Near(Village(seed), around), way = Way(seed), home = World.HomeCentre, overheadAt = overhead, size = Size, over = ShapeOf(pace).Middle * 2f, speed = Speed, homeShare = 1f,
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

        public override WeatherSetting[] Settings => new[] { RuinDay, RuinSignDays, RuinRise, RuinHeight, RuinEye, RuinSecond, RuinTail, RuinPushes, RuinPushesAfter, RuinWall, RuinLull };

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => SignSeconds(pace);

        public override bool Given(PaceSettings pace) => Begun(pace);

        public override string Say(PaceSettings pace) => Begun(pace) ? string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "the storm that ruins the village begun on day {0:0.##}, its signs {1:0.##} days, {2:0.#} min of it with an eye of {3:0.#}", pace[RuinDay], pace[RuinSignDays], Over(pace) / 60f, pace[RuinEye]) : null;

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
