using UnityEngine;

// The way the world's weather drifts, fixed by the seed (D2): the one sum the islands' plan and the sky both read, so the lee and weather sides of an island are where the sky's weather comes from.
public static class WeatherSteering
{
    public static Vector2 Of(int seed)
    {
        float a = Seeded.Cell(seed, 0, 0, 900) * Mathf.PI * 2f;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }
}
