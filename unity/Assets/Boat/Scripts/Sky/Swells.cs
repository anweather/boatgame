using UnityEngine;

// The far swell (H02), the weather's own swell from far off, by the seed and the weather's time, and a wave's way and number fitted round the world's wrap: sums the sky's weather and the sea both read, out of SeaWaves (R19) so the sky reaches no higher than itself. With -find-the-way it stands a quarter taller (Taller), so that a raft's deck tells its side more plainly.
public static class Swells
{
    public const float SwellTurn = 40f, SwellWander = 18f, SwellWanderHours = 10f, SwellRipple = 4f, SwellRippleHours = 2.7f;
    public const float SwellHeight = 1.2f, SwellHeightWander = 0.1f, SwellHeightHours = 6.5f, SwellLength = 100f, SwellLengthWander = 10f, SwellLengthHours = 7.3f;

    public const float TallerToFindTheWay = 1.25f;
    public static readonly float Taller = CommandLine.Has(LandUnder.Flag) ? TallerToFindTheWay : 1f;

    public static (Vector2 toward, float height, float length) Far(int seed, double weather, float strength)
    {
        var far = Far(seed, weather);
        if (strength != 1f) far.height *= strength;
        return far;
    }

    public static (Vector2 toward, float height, float length) Far(int seed, double weather)
    {
        double hours = weather / 3600.0;
        var steering = WeatherCells.Steering(seed);
        float angle = Mathf.Atan2(steering.y, steering.x) * Mathf.Rad2Deg
            + Mathf.Lerp(-SwellTurn, SwellTurn, Seeded.Unit(seed, 5000))
            + SwellWander * Wander(hours, SwellWanderHours, Seeded.Unit(seed, 5001))
            + SwellRipple * Wander(hours, SwellRippleHours, Seeded.Unit(seed, 5002));
        float r = angle * Mathf.Deg2Rad;
        float height = SwellHeight + SwellHeightWander * Wander(hours, SwellHeightHours, Seeded.Unit(seed, 5003));
        float length = SwellLength + SwellLengthWander * Wander(hours, SwellLengthHours, Seeded.Unit(seed, 5004));
        return (new Vector2(Mathf.Cos(r), Mathf.Sin(r)), height, length);
    }

    static float Wander(double hours, float period, float start) =>
        (float)System.Math.Sin(2.0 * System.Math.PI * (hours / period + start));

    public static SeaWeather WithFar(SeaWeather w, int seed, double weather, float strength)
    {
        var (toward, height, length) = Far(seed, weather, strength);
        w.swellToward = toward;
        w.swellHeight = height;
        w.swellLength = length;
        return w;
    }

    public static (Vector2 dir, float k) AroundTheWorld(float length, float angle)
    {
        double k = 2.0 * System.Math.PI / length, r = angle * System.Math.PI / 180.0;
        double cycle = 2.0 * System.Math.PI / World.Around;
        double kx = System.Math.Round(k * System.Math.Cos(r) / cycle) * cycle, kz = k * System.Math.Sin(r);
        double whole = System.Math.Sqrt(kx * kx + kz * kz);
        return (new Vector2((float)(kx / whole), (float)(kz / whole)), (float)whole);
    }
}
