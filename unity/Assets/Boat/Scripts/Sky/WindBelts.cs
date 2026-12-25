using UnityEngine;

// The wind belts (W14, W16, GLOSSARY): steady bands of wind lying east to west across the whole world, home too, each a seeded width (the pace's beltKm, 3 km either way) with a seeded wave in its edges that goes whole times round, in turn a trade belt (from the east-north-east, beltTrade wind levels) and a return belt (from the west-south-west, beltReturn), with a narrow slack of light air at each edge, the belt's own wind dying away over its inner quarter so it never leaps from one way to the other at the edge. The belt takes beltShare of the place of the weather's broad flow round its lows and highs (WeatherCells.Wind), none in a storm and none across a front's band (from 9 km ahead of a warm front to 3 km behind it, 6 km either side of a cold front), so a front's rising wind, its turn and a cold front's squall are read as before; a calm or a fog stills it all, and both are planned on the weather's wind without the belts (WeatherCells.Unbelted), so they keep their places and times; so every reader of the wind, the sea's memory of it included, takes the belts. Fixed by the seed and the settings (D2), read by the sky's signs: the belt's clouds in lines along its wind, the slack's still heaped cloud. At the world's edges the heat lays the great winds instead (W26, D57): toward the hot south the belts give way to one steady trade wind from the north-east (TradeWindFrom, a little stronger than a trade belt), whole from TradeFullKm south of the ice wall; before the wall a cold ice wind slides off it from the north, strongest before dawn and weakest in the afternoon (IceDawn, IceDay), whole within IceFullKm of it and gone by IceGoneKm; the middle, home with it, keeps its belts as they were.
public sealed class WindBelts
{
    public const float TradeFrom = 70f, ReturnFrom = 250f, SlackLevel = 0.6f, Still = 0.25f, WidthEitherWay = 3000f, Wave = 3000f, Slack = 1500f;

    public static readonly WeatherSetting TradeLevel = new("beltTrade", 2.2f, 0f, 4f, "the trade belts' wind, in wind levels (with beltReturn 0, or beltShare 0, no belts)", "trade belt {0:0.#}", 0.2f);
    public static readonly WeatherSetting ReturnLevel = new("beltReturn", 1.8f, 0f, 4f, "the return belts' wind, in wind levels", "return belt {0:0.#}", 0.2f);
    public static readonly WeatherSetting Share = new("beltShare", 0.65f, 0f, 1f, "how much of the weather's own wind's place the belt takes outside storms (0 takes the belts away)", "belt takes {0:0.##}", 0.05f);
    public static readonly WeatherSetting WidthKm = new("beltKm", 19f, 8f, 40f, "how wide a belt is, in km, each world's 3 km either way by its seed", "belts {0:0.#} km", 1f);

    public sealed class Belts : WeatherKind
    {
        public override string Name => "belts";

        public override int Order => 35;

        public override WeatherSetting[] Settings => new[] { TradeLevel, ReturnLevel, Share, WidthKm };

        public override bool Given(PaceSettings pace) => pace[Share] > 0f && (pace[TradeLevel] > 0f || pace[ReturnLevel] > 0f);

        public override string Say(PaceSettings p) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "trade belts at wind level {0:0.##} and return belts at {1:0.##}, {2:0.#} km wide, taking {3:0.##} of the weather's wind", p[TradeLevel], p[ReturnLevel], p[WidthKm], p[Share]);

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) =>
            Given(pace) ? For(seed, pace).Level(place, pace.HourAt(world, hourShift, place)) : 0f;
    }

    public readonly int seed;
    public readonly float width, offset, phase, tradeLevel, returnLevel, share;
    public readonly int waves;

    public WindBelts(int seed) : this(seed, PaceSettings.Default) { }

    public WindBelts(int seed, PaceSettings pace)
    {
        this.seed = seed;
        float mean = Mathf.Max(pace[WidthKm], 8f) * 1000f;
        width = Mathf.Lerp(mean - WidthEitherWay, mean + WidthEitherWay, Seeded.Cell(seed, 14, 0, 901));
        offset = Seeded.Cell(seed, 14, 1, 901) * width;
        phase = Seeded.Cell(seed, 14, 2, 901) * Mathf.PI * 2f;
        waves = 2 + Mathf.FloorToInt(Seeded.Cell(seed, 14, 3, 901) * 2.999f);
        tradeLevel = pace[TradeLevel];
        returnLevel = pace[ReturnLevel];
        share = tradeLevel > 0f || returnLevel > 0f ? pace[Share] : 0f;
    }

    [System.ThreadStatic] static WindBelts last;

    public static WindBelts For(int seed, PaceSettings pace)
    {
        var b = last;
        if (b != null && b.seed == seed && b.Fits(pace)) return b;
        return last = new WindBelts(seed, pace);
    }

    bool Fits(PaceSettings pace) => tradeLevel == pace[TradeLevel] && returnLevel == pace[ReturnLevel] && width == Width(seed, pace) &&
        share == (tradeLevel > 0f || returnLevel > 0f ? pace[Share] : 0f);

    static float Width(int seed, PaceSettings pace)
    {
        float mean = Mathf.Max(pace[WidthKm], 8f) * 1000f;
        return Mathf.Lerp(mean - WidthEitherWay, mean + WidthEitherWay, Seeded.Cell(seed, 14, 0, 901));
    }

    public float Edge(float x) => Wave * Mathf.Sin(x / World.Around * Mathf.PI * 2f * waves + phase);

    public float Steepest => Wave * Mathf.PI * 2f * waves / World.Around;

    public float Across(Vector2 at) => (at.y - offset - Edge(at.x)) / width;

    public int Band(Vector2 at) => Mathf.FloorToInt(Across(at));

    public bool Trade(Vector2 at) => (Band(at) & 1) == 0;

    public float FromEdge(Vector2 at)
    {
        float f = Across(at) - Band(at);
        return Mathf.Min(f, 1f - f) * width;
    }

    public static Vector2 Toward(float fromBearing)
    {
        float a = (fromBearing + 180f) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
    }

    public const float TradeWindFrom = 45f, TradeStronger = 1.15f, TradeFromKm = 74f, TradeFullKm = 94f;
    public const float IceWindFrom = 0f, IceDawn = 3.2f, IceDay = 1.4f, IceFullKm = 3f, IceGoneKm = 18f;

    public static float TradeShare(Vector2 at) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TradeFromKm, TradeFullKm, Warmth.FromWall(at.y)));

    public static float IceShare(Vector2 at) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(IceFullKm, IceGoneKm, Warmth.FromWall(at.y)));

    public static float IceLevel(float localHour) => Mathf.Lerp(IceDay, IceDawn, 0.5f * (1f - Warmth.DayCurve(localHour)));

    public static float EdgeShare(Vector2 at) => Mathf.Max(TradeShare(at), IceShare(at));

    public float TradeWindLevel => tradeLevel * TradeStronger;

    public float SlackShare(Vector2 at) => (1f - Mathf.SmoothStep(0f, 1f, FromEdge(at) / Slack)) * (1f - EdgeShare(at));

    public float BeltLevel(Vector2 at)
    {
        float belt = Trade(at) ? tradeLevel : returnLevel;
        float slack = 1f - Mathf.SmoothStep(0f, 1f, FromEdge(at) / Slack);
        return Mathf.Lerp(belt, Mathf.Min(SlackLevel, belt), slack) * Mathf.SmoothStep(0f, 1f, FromEdge(at) / (Still * Slack));
    }

    public const float MeanHour = 9.5f;

    public float Level(Vector2 at) => Level(at, MeanHour);

    public float Level(Vector2 at, float localHour) => EdgeShare(at) <= 0f ? BeltLevel(at) : LevelOf(Wind(at, localHour).magnitude);

    public Vector2 Wind(Vector2 at) => Wind(at, MeanHour);

    public Vector2 BeltWind(Vector2 at) => Toward(Trade(at) ? TradeFrom : ReturnFrom) * LandAndSeaBreeze.Speed(BeltLevel(at));

    public Vector2 Wind(Vector2 at, float localHour)
    {
        float trade = TradeShare(at), ice = IceShare(at);
        var wind = BeltWind(at);
        if (trade > 0f) wind = Vector2.Lerp(wind, Toward(TradeWindFrom) * LandAndSeaBreeze.Speed(TradeWindLevel), trade);
        if (ice > 0f) wind = Vector2.Lerp(wind, Toward(IceWindFrom) * LandAndSeaBreeze.Speed(IceLevel(localHour)), ice);
        return wind;
    }

    public static float LevelOf(float speed)
    {
        var at = SeaWeather.Speeds;
        if (speed <= at[1]) return speed / at[1];
        for (int i = 1; i < at.Length - 1; i++)
            if (speed <= at[i + 1]) return i + (speed - at[i]) / (at[i + 1] - at[i]);
        return at.Length - 1;
    }

    public Vector2 Blown(Vector2 own, Vector2 at, float storm, float localHour = MeanHour, float front = 0f) =>
        share <= 0f ? own : Vector2.Lerp(own, Wind(at, localHour), share * LandAndSeaBreeze.Stilled(storm) * (1f - Mathf.Clamp01(front)));
}
