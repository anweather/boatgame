// The bridge's weather (D50, K31): the sign a town's people read in the weather here now and in ten minutes (WeatherHereNow), and a whole day of it by the hour (DaySky), which sends them in from the rain (#1567, in play).
using UnityEngine;

public static partial class TalkTowns
{
    public static float WindLevel(WeatherHereNow n) => n.ownWind.magnitude;

    public static TalkSign Sign(WeatherHereNow now, WeatherHereNow later)
    {
        if (now.stormOverhead > StormOverhead) return TalkSign.Storm;
        if (now.fog.look > FogLook) return TalkSign.Fog;
        float w = WindLevel(now), w2 = WindLevel(later);
        if (later.stormOverhead > StormOverhead || w2 - w > RisingBy || w2 >= RisingTo && w2 > w) return TalkSign.WindRising;
        if (now.rain > RainFrom) return TalkSign.Rain;
        if (w < CalmBelow) return TalkSign.Calm;
        return TalkSign.Fair;
    }

    public static WeatherHereNow Here(int seed, Vector2 at, double world, float hour, PaceSettings? asked = null, WeatherCells.Systems systems = null, float hourShift = 0f)
    {
        var pace = asked ?? PaceSettings.Default;
        return WeatherHereNow.Of(new WeatherHereNow.Asked
        {
            seed = seed,
            at = at,
            world = world,
            weather = pace.Weather(world),
            hour = hour,
            hourShift = hourShift,
            latitude = Sky.DefaultLatitude,
            drift = 1f,
            pace = pace,
            systems = systems,
            skyLight = new WeatherHereNow.SkyLight { horizon = new Vector3(0.6f, 0.7f, 0.8f), adapt = 1f },
            sunThroughCloud = 1f,
            firstBreeze = new WeatherHere.FirstBreeze { until = double.NegativeInfinity, gustStrikes = double.NaN },
        });
    }

    public static TalkSign SignAt(int seed, Vector2 at, double world, TalkSettings s, PaceSettings? pace = null, float hourShift = 0f) => Sign(Here(seed, at, world, s.HourAt(world, at), pace, null, hourShift), Here(seed, at, world + RisingSeconds, s.HourAt(world + RisingSeconds, at), pace, null, hourShift));

    public static DaySky SkyOf(int seed, Vector2 at, int day, TalkSettings s, PaceSettings? pace = null, float hourShift = 0f)
    {
        var sky = new DaySky();
        double east = Warmth.DaysEast(at.x) * s.daySeconds;
        for (int h = 0; h < 24; h++) sky.signs[h] = SignAt(seed, at, s.TimeOf(day, h + 0.5f) - east, s, pace, hourShift);
        return sky;
    }
}
