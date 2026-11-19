using UnityEngine;

// The wind's gusts as plain C# (D12, T16): a few long waves of "more wind, less wind" fixed by the seed, drifting the way the clouds do on the shared clock; Sea sets them each frame for the shader and the sails, and the core's quick run asks the same.
public sealed class WindGusts
{
    public const int Count = 5;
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
                float a = Unit(seed, 500 + i) * Mathf.PI * 2f;
                way[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (2f * Mathf.PI / Length[i]);
                phase0[i] = Unit(seed, 520 + i) * Mathf.PI * 2f;
            }
            seedOf = seed;
        }
        var drift = WeatherCells.Steering(seed) * 11f;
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
        return Mathf.Max(0.35f, 1f + gusts * Mathf.Clamp(n * 2.4f, -1f, 1.4f));
    }

    static float Unit(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 7919) * 0x85EBCA77u;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }
}
