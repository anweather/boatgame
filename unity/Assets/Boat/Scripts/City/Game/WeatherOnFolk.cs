using UnityEngine;

// The weather as the people of a place feel it now (-city-clothes, #566): the rain, the wind and the warmth of the air over it, looked at once a second. In a cave and over the clouds there is no rain (Dry).
public sealed class WeatherOnFolk
{
    const float LooksEvery = 1f, Mild = 20f, FallsAHundredMetres = 0.65f;

    static readonly ISky theSky = SkyInScene.Handed;

    readonly WeatherCells.Systems blows = new();
    float lookedAt = float.NegativeInfinity;
    (float rain, float wind, float degrees) last = (0f, 0f, Mild);

    public Vector2 Wind { get; private set; }

    public (float rain, float wind, float degrees) At(Vector2 place, float high = 0f)
    {
        if (!theSky.Here || GameClock.Time - lookedAt < LooksEvery) return last;
        lookedAt = GameClock.Time;
        var now = theSky.WeatherAt(place);
        float homeHour = Warmth.HomeHour, degrees = float.IsNaN(homeHour) ? Mild : Warmth.Air(place, homeHour, cloud: now.overcast);
        Wind = WeatherCells.Wind(theSky.Seed, place, blows, out _, out _);
        return last = (Dry(high) ? 0f : Mathf.Max(now.Rain, now.rainSheet), Wind.magnitude, degrees - high * 0.01f * FallsAHundredMetres);
    }

    static bool Dry(float high) => high > theSky.CloudBase;

    public FolkWeather Felt(Vector3 at)
    {
        var (rain, wind, degrees) = At(new Vector2(at.x, at.z), Mathf.Max(0f, at.y));
        return new FolkWeather { rain = rain, wind = FolkWeather.Blows(wind), cold = FolkWeather.Chills(degrees) };
    }
}
