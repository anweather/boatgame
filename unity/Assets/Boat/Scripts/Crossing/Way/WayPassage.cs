using UnityEngine;

// One passage to find by sky and sea (#129, brief 535): from home's shore to a low island 8 to 12 km off that no eye on a raft's deck can see from there, fixed by the world's seed and the passage's number: where the island lies, how wide and high it is, whether a lagoon and a village are on it, the hour one casts off, the air, and when cloud hides the sun or the north. The belts, their streams, the sun, the stars and the swell are the game's own. A passage between two islands of a true world, in the cover its own weather gives, is made by the second way (brief 536). Everything about one's hands is in WayTools, everything seen in PassageSigns.
public sealed class WayPassage
{
    public const float Nearest = 8000f, Farthest = 12000f, LeastRadius = 250f, MostRadius = 750f, LeastTop = 9f, MostTop = 20f;
    public const float LeastReach = 1100f, MostReach = 2300f, CastsOffFrom = 6.6f, CastsOffTo = 8.4f, LagoonShare = 0.45f, LivedShare = 0.35f, OffTheBeach = 350f, HomeRadius = 700f, DaySeconds = GameDay.Minutes * 60f;
    const int Salt = 5350;

    public readonly int seed, number;
    public readonly Vector2 home, start, isle;
    public readonly float bearing, length, radius, top, reach, clock, moon;
    public readonly bool lagoon, lived, cloud;
    public readonly WindBelts belts;
    public readonly SeaCurrents currents;
    public readonly SwellBend.Island isleInSwell, homeInSwell;

    public sealed class Between
    {
        public Vector2 from, to;
        public float fromRadius, radius, top, reach;
        public bool lagoon, cloud, lived;
        public System.Func<float, float> covered, raised;
    }

    readonly Between between;

    public WayPassage(int seed, int number, Between between = null)
    {
        this.seed = seed;
        this.number = number;
        home = World.HomeCentre;
        bearing = Draw(1) * 360f;
        length = Mathf.Lerp(Nearest, Farthest, Draw(2));
        isle = home + Way(bearing) * length;
        start = home + Way(bearing) * (HomeRadius + OffTheBeach);
        radius = Mathf.Lerp(LeastRadius, MostRadius, Draw(3));
        top = Mathf.Lerp(LeastTop, MostTop, Draw(4));
        lagoon = Draw(5) < LagoonShare;
        lived = Draw(6) < LivedShare;
        reach = Mathf.Lerp(LeastReach, MostReach, Draw(7));
        clock = Mathf.Lerp(CastsOffFrom, CastsOffTo, Draw(8));
        moon = Draw(9);
        cloud = LandCloud.Stands(radius, top);
        float homeRadius = HomeRadius;
        if (between != null)
        {
            this.between = between;
            home = between.from;
            homeRadius = between.fromRadius;
            var offset = World.Offset(home, between.to);
            length = offset.magnitude;
            bearing = Bearing(offset);
            isle = home + offset;
            start = home + offset / length * Mathf.Min(homeRadius + OffTheBeach, length);
            (radius, top, reach) = (between.radius, between.top, between.reach);
            (lagoon, cloud, lived) = (between.lagoon, between.cloud, between.lived);
        }
        belts = new WindBelts(seed, WindBelts.WidthKm.byDefault, WindBelts.TradeLevel.byDefault, WindBelts.ReturnLevel.byDefault, WindBelts.Share.byDefault);
        currents = new SeaCurrents(belts, new (Vector2 centre, float radius)[0]);
        isleInSwell = Bends(isle, radius);
        homeInSwell = Bends(home, homeRadius);
    }

    public float Draw(int what) => Seeded.Unit(seed, number, what, Salt);

    static SwellBend.Island Bends(Vector2 centre, float wide)
    {
        float lee = SwellBend.LeeLength(wide);
        return new SwellBend.Island { centre = centre, width = wide, lee = lee, reach = lee * SwellBend.ReachPerLee };
    }

    public static Vector2 Way(float bearing) => new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    public static float Bearing(Vector2 way) => Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);

    public float ToShore(Vector2 at) => Mathf.Max(0f, (isle - at).magnitude - radius);

    public float SkyHour(float seconds) => SunPace.EverybodysHour(Mathf.Repeat(clock + seconds / DaySeconds * 24f, 24f));

    float Wave(float seconds, float period, int what) => Mathf.Sin((seconds / period + Draw(what)) * 2f * Mathf.PI);

    public float ReachAt(float seconds) => between != null ? between.raised(seconds) : reach;

    public float Overcast(float seconds) => between != null ? between.covered(seconds) : Mathf.Clamp01(0.42f + 0.33f * Wave(seconds, 1330f, 20) + 0.27f * Wave(seconds, 2170f, 21));

    public float NorthBank(float seconds) => between != null ? between.covered(seconds) : Mathf.Clamp01(0.4f + 0.3f * Wave(seconds, 1610f, 22) + 0.3f * Wave(seconds, 910f, 23));

    public Vector2 Wind(Vector2 at, float seconds)
    {
        float swings = 14f * Wave(seconds, 2900f, 24) + 9f * Wave(seconds, 1240f, 25), turn = swings * Mathf.Deg2Rad;
        var wind = belts.Wind(at, SkyHour(seconds));
        return new Vector2(wind.x * Mathf.Cos(turn) + wind.y * Mathf.Sin(turn), wind.y * Mathf.Cos(turn) - wind.x * Mathf.Sin(turn));
    }

    public float Quick(float seconds) => 1f + 0.16f * Wave(seconds, 2600f, 26) + 0.12f * Wave(seconds, 1100f, 27);
}
