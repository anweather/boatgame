// The bridge's weather (D50, K31), for the core's tests and tools only: the sign a town's people read in the weather here now and in ten minutes (WeatherHereNow, which play does not compile), the rest of TalkTowns being in the city's game folder (C57: play makes its crowd from it).
using UnityEngine;

public static partial class TalkTowns
{
    public static float WindLevel(WeatherHereNow n) => n.ownWind.magnitude;

    public static TalkSign Sign(WeatherHereNow now, WeatherHereNow later)
    {
        if (now.stormOverhead > StormOverhead || now.nearestStorm.any && now.nearestStorm.km < StormKm || later.nearestStorm.any && later.nearestStorm.km < StormKm * 0.5f) return TalkSign.Storm;
        if (now.fog.look > FogLook) return TalkSign.Fog;
        float w = WindLevel(now), w2 = WindLevel(later);
        if (w2 - w > RisingBy || w2 >= RisingTo && w2 > w) return TalkSign.WindRising;
        if (now.rain > RainFrom) return TalkSign.Rain;
        if (w < CalmBelow) return TalkSign.Calm;
        return TalkSign.Fair;
    }

    public static WeatherHereNow Here(int seed, Vector2 at, double world, float hour)
    {
        var pace = PaceSettings.Default;
        return WeatherHereNow.Of(new WeatherHereNow.Asked
        {
            seed = seed,
            at = at,
            world = world,
            weather = pace.Weather(world),
            hour = hour,
            latitude = Sky.DefaultLatitude,
            drift = 1f,
            pace = pace,
            skyLight = new WeatherHereNow.SkyLight { horizon = new Vector3(0.6f, 0.7f, 0.8f), adapt = 1f },
            sunThroughCloud = 1f,
            firstBreeze = new WeatherHere.FirstBreeze { until = double.NegativeInfinity, gustStrikes = double.NaN },
        });
    }

    public static TalkSign SignAt(int seed, Vector2 at, double world, TalkSettings s) => Sign(Here(seed, at, world, s.HourAt(world, at)), Here(seed, at, world + RisingSeconds, s.HourAt(world + RisingSeconds, at)));
}
