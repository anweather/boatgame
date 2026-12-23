using UnityEngine;

// The trial wind of experiment #1181: the seeded gusts as they are, times a share by the heaped cloud overhead or just upwind (more under a thick heap, less in the clear between), the whole held under the gusts' own cap. The cloud's cover is the sky's own footprint, drifting as the sky's does, so it holds no state.
public static class CloudGustTrial
{
    public const float Under = 1.2f, Between = 0.85f, JustUpwind = 300f, Thick = 0.6f, DriftSpeed = 8f;

    static readonly CloudTrial clouds = new();

    public static Vector2 Drifted(int seed, double weather)
    {
        var way = WeatherCells.Steering(seed) * DriftSpeed;
        return new Vector2((float)(way.x * weather % Sky.MapSize), (float)(way.y * weather % Sky.MapSize));
    }

    public static float Cover(int seed, double weather, Vector2 p, float humidity) =>
        Mathf.SmoothStep(0f, 1f, clouds.Over(p - Drifted(seed, weather), humidity, 0f).solid / Thick);

    public static float Overhead(int seed, double weather, Vector2 p, float humidity) =>
        Mathf.Max(Cover(seed, weather, p, humidity), Cover(seed, weather, p - WeatherCells.Steering(seed) * JustUpwind, humidity));

    public static float Share(float cover) => Mathf.Lerp(Between, Under, cover);

    public static float Gust(float seeded, float cover) => Mathf.Min(seeded * Share(cover), WindGusts.MostOfTheWind);
}
