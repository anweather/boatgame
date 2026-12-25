using UnityEngine;

// The sea's spray's faces as plain code (Spray and SprayClouds throw it through them): the water it is thrown from, which the drawn sea answers, and where a speck or a puff goes, which a particle system shows; and the fixed scatter every speck starts from (no dice, D2), an xorshift from its seed, laid still from the clock and the eye for a view.
public interface ISprayedSea
{
    float Gust(Vector3 at);
    float UndrawnHeight(Vector3 at);
    float UndrawnMost(Vector3 eye, float within);
    void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity);
    void BreakingMany(Vector3[] at, int n, float[] into);
}

public interface ISprayDrawn
{
    void Emit(int system, Vector3 at, Vector3 velocity, float life, float size, float alpha, float rotation);
}

public struct SprayScatter
{
    public uint scatter;

    public SprayScatter(uint seed) => scatter = seed;

    public float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    public static uint Mixed(uint seed, int step, int look)
    {
        unchecked
        {
            uint u = seed ^ (uint)step * 2654435761u ^ (uint)look * 2246822519u;
            u = (u ^ (u >> 16)) * 2246822507u;
            u = (u ^ (u >> 13)) * 3266489909u;
            u ^= u >> 16;
            return u == 0u ? 2891336453u : u;
        }
    }

    public static uint StillScatter(double now, Vector3 eye)
    {
        unchecked
        {
            ulong h = 1469598103934665603UL;
            foreach (long part in new[] { System.BitConverter.DoubleToInt64Bits(now), (long)Mathf.RoundToInt(eye.x * 10f), (long)Mathf.RoundToInt(eye.y * 10f), (long)Mathf.RoundToInt(eye.z * 10f) })
                h = (h ^ (ulong)part) * 1099511628211UL;
            uint u = (uint)(h ^ (h >> 32));
            return u == 0u ? 2891336453u : u;
        }
    }
}
