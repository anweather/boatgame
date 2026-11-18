using UnityEngine;

// The sky's figures that need no engine (T08): the weather map's size, the sky's own settings as the scene is built with them, the way to the sun at an hour (on an equinox the sun rises due east at 6 and sets due west at 18; x east, z north), where the sun rises and sets on a day (its hours and its bearings from north, for the sky and the tools; with no seasons yet, H01, the sun keeps one path: up at 6 due east, down at 18 due west), and the wind a place feels under the weather and a storm of a size. Pure arithmetic, so the .NET build (core/) works the weather out as the game does.
public partial class Sky
{
    public const float MapSize = 120000f;
    public const int DefaultSeed = 1;
    public const float DefaultLatitude = 15f, DefaultCloudBase = 1500f, DefaultCloudTop = 11000f;

    public static Vector3 SunDirection(float hour, float latitude)
    {
        float h = (hour - 12f) * 15f * Mathf.Deg2Rad, phi = latitude * Mathf.Deg2Rad;
        return new Vector3(-Mathf.Sin(h), Mathf.Cos(phi) * Mathf.Cos(h), -Mathf.Sin(phi) * Mathf.Cos(h)).normalized;
    }

    public const float SeasonTilt = 0f;

    public struct SunOnHorizon
    {
        public float riseHour, riseBearing, setHour, setBearing;
    }

    public static float SunDeclination(double day, float yearDays, float tilt = SeasonTilt) => tilt * Mathf.Sin((float)(day / yearDays % 1.0) * 2f * Mathf.PI);

    public static Vector3 SunDirection(float hour, float latitude, float declination)
    {
        float h = (hour - 12f) * 15f * Mathf.Deg2Rad, phi = latitude * Mathf.Deg2Rad, dec = declination * Mathf.Deg2Rad;
        return new Vector3(-Mathf.Cos(dec) * Mathf.Sin(h), Mathf.Sin(phi) * Mathf.Sin(dec) + Mathf.Cos(phi) * Mathf.Cos(dec) * Mathf.Cos(h),
            Mathf.Cos(phi) * Mathf.Sin(dec) - Mathf.Sin(phi) * Mathf.Cos(dec) * Mathf.Cos(h)).normalized;
    }

    public static SunOnHorizon SunRiseAndSet(double day, float latitude, float yearDays, float tilt = SeasonTilt)
    {
        float phi = latitude * Mathf.Deg2Rad, dec = SunDeclination(day, yearDays, tilt) * Mathf.Deg2Rad;
        float half = Mathf.Acos(Mathf.Clamp(-Mathf.Tan(phi) * Mathf.Tan(dec), -1f, 1f)) * Mathf.Rad2Deg / 15f;
        float rise = Mathf.Acos(Mathf.Clamp(Mathf.Sin(dec) / Mathf.Cos(phi), -1f, 1f)) * Mathf.Rad2Deg;
        return new SunOnHorizon { riseHour = 12f - half, riseBearing = rise, setHour = 12f + half, setBearing = 360f - rise };
    }

    public static float SunBearingAt(float altitude, bool rising, float latitude, float declination = 0f)
    {
        float phi = latitude * Mathf.Deg2Rad, dec = declination * Mathf.Deg2Rad;
        float cosH = (Mathf.Sin(altitude * Mathf.Deg2Rad) - Mathf.Sin(phi) * Mathf.Sin(dec)) / (Mathf.Cos(phi) * Mathf.Cos(dec));
        float hours = Mathf.Acos(Mathf.Clamp(cosH, -1f, 1f)) * Mathf.Rad2Deg / 15f;
        var d = SunDirection(12f + (rising ? -hours : hours), latitude, declination);
        return Mathf.Repeat(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 360f);
    }

    public static float FeltStrength(Vector2 wind, WeatherCells.Local h, float calm = 0f)
    {
        float own = WeatherCells.Strength(wind.magnitude);
        return Mathf.Clamp(Mathf.Lerp(own, Mathf.Max(own, StormWind(h.size)), Mathf.SmoothStep(0f, 1f, h.storm / 0.75f)), 0.5f * (1f - calm), SeaWeather.MaxStrength);
    }

    static readonly float[] StormSizes = { 0f, 1f / 3f, 0.55f, 0.75f, 1f }, StormWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.35f };

    public static float StormWind(float size)
    {
        size = Mathf.Clamp01(size);
        for (int i = 1; i < StormSizes.Length; i++)
            if (size <= StormSizes[i]) return Mathf.Lerp(StormWinds[i - 1], StormWinds[i], (size - StormSizes[i - 1]) / (StormSizes[i] - StormSizes[i - 1]));
        return StormWinds[StormWinds.Length - 1];
    }
}
