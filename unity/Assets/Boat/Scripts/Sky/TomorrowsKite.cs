using UnityEngine;

// Tomorrow's kite (D67, proposed; GLOSSARY): the wind a kite stands in, the one there is or the one that will blow at the same place a day later, asked of the game's own weather and of nothing else (D2); how a kite stands in such a wind (too little and it hangs, more and it climbs and pulls); how far apart two of them are to the eye; and a wet sheet hung out over the rock's edge, which takes a day to dry and then streams free, hangs, or is blown in over the rock and lost. Plain sums: the page of the kite maker's rock, the counts and the game ask the same.
public static class TomorrowsKite
{
    public struct Air
    {
        public Vector2 toward;
        public float speed, gusts, storm, rain;
    }

    public const float DaysAhead = 1f, Latitude = Sky.DefaultLatitude;
    public const float LiftsFrom = 2.2f, LiftsWhole = 6.5f, HangsAt = -84f, StandsAt = 56f, LiesFlatter = 0.75f, BlownFrom = 16f, LeastStands = 24f;
    public const float SeesStorms = 90000f;
    public const float SeenTurn = 40f, SeenRise = 18f;
    public const float DriesFrom = 0.92f, DriesBy = 1f, LostInto = 0.25f, FreeOut = 0.5f;

    public static Air Now(int seed, Vector2 place, double world, PaceSettings pace, WeatherCells.Systems systems, float hourShift = 0f)
    {
        var m = WeatherAhead.At(seed, place, world, pace, hourShift, Latitude, systems);
        var w = WeatherHere.Felt(SeaWeather.Default, m.wind, m.local, m.still, seed, m.weather, pace);
        return new Air { toward = w.windToward.normalized, speed = w.FeltSpeed, gusts = w.gusts, storm = m.storm, rain = m.local.Rain };
    }

    public static Air Tomorrow(int seed, Vector2 place, double world, PaceSettings pace, WeatherCells.Systems systems, float hourShift = 0f) => Now(seed, place, world + DaysAhead * pace.DaySeconds, pace, systems, hourShift);

    public static int StormsSeen(int seed, Vector2 place, double world, PaceSettings pace, WeatherCells.Systems systems, Vector4[] into, Vector4[] life)
    {
        double weather = pace.Weather(world);
        WeatherCells.Pressures(seed, weather, pace, place, systems, SeesStorms);
        Storms.Gather(seed, weather, pace, place, SeesStorms, systems, 0f);
        return StormsAfar.Find(systems, place, Vector2.zero, into, life);
    }

    public static float Rise(float speed)
    {
        float up = Mathf.Lerp(HangsAt, StandsAt, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LiftsFrom, LiftsWhole, speed)));
        return speed <= BlownFrom ? up : Mathf.Max(LeastStands, up - (speed - BlownFrom) * LiesFlatter);
    }

    public static bool Flies(float speed) => Rise(speed) > 0f;

    public static float Dry(float daysHung) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DriesFrom, DriesBy, daysHung));

    public static bool Lost(Air air, Vector2 outward) => Flies(air.speed) && Vector2.Dot(air.toward, outward) < -LostInto;

    public static bool Free(Air air, Vector2 outward) => Flies(air.speed) && Vector2.Dot(air.toward, outward) > FreeOut;

    public static bool Apart(Air a, Air b)
    {
        float up = Mathf.Abs(Rise(a.speed) - Rise(b.speed));
        return up > SeenRise || (Flies(a.speed) && Flies(b.speed) && Vector2.Angle(a.toward, b.toward) > SeenTurn);
    }
}
