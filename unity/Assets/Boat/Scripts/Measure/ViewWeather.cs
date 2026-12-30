using UnityEngine;

// The weather a view is drawn in (BenchView, ViewTaker), set directly and not from the seed's storms: the wind, the sky overhead, a storm in sight, the swell, a glassy sea, fog.
public struct ViewWeather
{
    public float wind;
    public WeatherCells.Local sky;
    public float stormKm, stormBearing, stormSize;
    public Vector2 windToward;
    public float swellHeight, swellLength;
    public Vector2 swellToward;
    public float glass;
    public float fog;

    public const float NoStorm = -1f;

    public static readonly Vector2 FairWindToward = new(0.8f, 0.6f), FairSwellToward = new(1f, -0.2f);

    public static ViewWeather Fair(float wind, float cloud) => new()
    {
        wind = wind,
        sky = new WeatherCells.Local { humidity = cloud },
        stormKm = NoStorm,
        windToward = FairWindToward,
        swellHeight = 0.6f,
        swellLength = 90f,
        swellToward = FairSwellToward,
    };

    public static ViewWeather Under(float wind, WeatherCells.Local sky)
    {
        var w = Fair(wind, sky.humidity);
        w.sky = sky;
        return w;
    }

    public static ViewWeather StormOverhead => new()
    {
        wind = 5.4f,
        sky = CastawayPlaces.StormSky,
        stormKm = 0f,
        stormSize = 1f,
        windToward = new Vector2(-0.6f, -0.8f),
        swellHeight = 6f,
        swellLength = 260f,
        swellToward = new Vector2(-0.6f, -0.8f),
    };

    public readonly ViewWeather WithStorm(float km, float bearing, float size)
    {
        var w = this;
        w.stormKm = km;
        w.stormBearing = bearing;
        w.stormSize = size;
        return w;
    }

    public readonly ViewWeather Glassy()
    {
        var w = this;
        w.wind = 0f;
        w.glass = 1f;
        return w;
    }

    public readonly ViewWeather WithSwell(float height, float length)
    {
        var w = this;
        w.swellHeight = height;
        w.swellLength = length;
        return w;
    }

    public readonly ViewWeather InFog()
    {
        var w = this;
        w.fog = 1f;
        return w;
    }

    public readonly bool Overhead => stormKm == 0f;

    public readonly bool InSight => stormKm > 0f;

    public readonly Vector2 StormFrom(Vector2 eye)
    {
        float b = stormBearing * Mathf.Deg2Rad;
        return eye + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (stormKm * 1000f);
    }

    public readonly void Hold(int seed, Vector2 eye, WeatherCells.Systems into)
    {
        WeatherCells.Hold(seed, eye, Overhead ? default : sky, into);
        if (InSight) Storms.Hold(seed, StormFrom(eye), stormSize, into);
    }

    public readonly SeaWeather Sea => new()
    {
        windStrength = wind,
        gusts = Mathf.Clamp01(0.15f + 0.55f * sky.storm + 0.25f * sky.rainSheet),
        windToward = windToward,
        swellHeight = swellHeight,
        swellLength = swellLength,
        swellToward = swellToward,
    };
}
