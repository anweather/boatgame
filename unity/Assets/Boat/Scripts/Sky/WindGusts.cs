using UnityEngine;

// The wind's gusts as plain C# (D12, T16): a few long waves of "more wind, less wind" fixed by the seed, drifting the way the clouds do on the shared clock; Sea sets them each frame for the shader and the sails, and the core's quick run asks the same. However gusty the weather, a gust tops out at MostOfTheWind times the steady wind (B327, the user: about 1.4), its lulls shallower with it.
public sealed class WindGusts
{
    public const int Count = 5;
    public const float MostOfTheWind = 1.4f, Highest = 1.4f, Swing = 2.4f, DriftSpeed = 11f;
    static readonly float[] Length = { 310f, 190f, 125f, 80f, 52f }, Share = { 0.3f, 0.25f, 0.2f, 0.14f, 0.11f };

    public readonly Vector4[] waves = new Vector4[Count];
    int seedOf = int.MinValue;
    Vector2[] way;
    float[] phase0;

    public void Set(int seed, double now)
    {
        if (seedOf != seed || way == null)
        {
            way = new Vector2[Count];
            phase0 = new float[Count];
            for (int i = 0; i < Count; i++)
            {
                var (dir, k) = Swells.AroundTheWorld(Length[i], Unit(seed, 500 + i) * 360f);
                way[i] = dir * k;
                phase0[i] = Unit(seed, 520 + i) * Mathf.PI * 2f;
            }
            seedOf = seed;
        }
        var drift = Drift(seed);
        for (int i = 0; i < Count; i++)
        {
            double p = phase0[i] - (way[i].x * (double)drift.x + way[i].y * (double)drift.y) * now;
            p -= System.Math.Floor(p / (2.0 * System.Math.PI)) * (2.0 * System.Math.PI);
            waves[i] = new Vector4(way[i].x, way[i].y, (float)p, Share[i]);
        }
    }

    public float At(Vector3 at, float gusts)
    {
        float n = 0f;
        for (int i = 0; i < Count; i++) n += waves[i].w * Mathf.Sin(waves[i].x * at.x + waves[i].y * at.z + waves[i].z);
        return Mathf.Max(0.35f, 1f + Capped(gusts) * Mathf.Clamp(n * Swing, -1f, Highest));
    }

    public static Vector2 Drift(int seed) => WeatherCells.Steering(seed) * DriftSpeed;

    public static float Capped(float gusts) => Mathf.Min(gusts, (MostOfTheWind - 1f) / Highest);

    public static float Peak(float gusts) => 1f + Capped(gusts) * Highest;

    static float Unit(int seed, int i) => Seeded.Unit(seed, unchecked(i + 7918));
}
