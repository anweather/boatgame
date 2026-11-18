using UnityEngine;

// The open sea as plain C# (T14): SeaWaves' sum of waves on a level, sampled one place at a time on the main thread, with no shore and no surf. The core floats hulls on it; the game asks Sea (SeaSampler), which adds the surf.
public sealed class OpenSea : ISeaSurface
{
    public readonly SeaWaves waves;
    public float level;

    public OpenSea(SeaWaves waves, float level = 0f)
    {
        this.waves = waves;
        this.level = level;
    }

    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        for (int i = 0; i < n; i++)
        {
            var (h, v) = waves.Sample(new Vector2(places[i].x, places[i].z));
            height[i] = level + h;
            velocity[i] = v;
        }
    }
}
