using UnityEngine;

// The sky's figures that need no engine (T08): the weather map's size, the sky's own settings as the scene is built with them, the way to the sun at an hour (on an equinox the sun rises due east at 6 and sets due west at 18; x east, z north), and the wind a place feels under the weather and a storm of a size, and the wind its sea follows (the same, but at a great storm's heart, which blows harder than the sea it raises, B107). Pure arithmetic, so the .NET build (core/) works the weather out as the game does.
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

    public static float FeltStrength(Vector2 wind, WeatherCells.Local h, float calm = 0f) => Strength(wind, h, calm, StormWind(h.size));

    public static float SeaStrength(Vector2 wind, WeatherCells.Local h, float calm = 0f) => Strength(wind, h, calm, StormSeaWind(h.size));

    static float Strength(Vector2 wind, WeatherCells.Local h, float calm, float storm)
    {
        float own = WeatherCells.Strength(wind.magnitude);
        return Mathf.Clamp(Mathf.Lerp(own, Mathf.Max(own, storm), Mathf.SmoothStep(0f, 1f, h.storm / 0.75f)), 0.5f * (1f - calm), SeaWeather.MaxStrength);
    }

    static readonly float[] StormSizes = { 0f, 1f / 3f, 0.55f, 0.75f, 0.8f, 1f }, StormWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.5f, 5.9f },
        StormSeaWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.05f, 5.08f };

    public static float StormWind(float size) => BySize(StormWinds, size);

    public static float StormSeaWind(float size) => BySize(StormSeaWinds, size);

    static float BySize(float[] winds, float size)
    {
        size = Mathf.Clamp01(size);
        for (int i = 1; i < StormSizes.Length; i++)
            if (size <= StormSizes[i]) return Mathf.Lerp(winds[i - 1], winds[i], (size - StormSizes[i - 1]) / (StormSizes[i] - StormSizes[i - 1]));
        return winds[winds.Length - 1];
    }
}
