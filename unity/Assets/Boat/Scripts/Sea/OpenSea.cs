using UnityEngine;

// The open sea as plain C# (T14): SeaWaves' sum of waves on a level, its breaking crests at the wind's strength when it is given one (B286), sampled one place at a time on the main thread, with no shore and no surf, and the whirlpools' water (B162) and the steady currents' (W18) when it has them, on the world's clock from worldFrom, its waves lower where shelter says so (0 flat, 1 the whole sea) for a shore it is told of; the core floats hulls on it; the game asks Sea (SeaSampler), which adds the surf.
public sealed class OpenSea : IWaterSurface, IBreakingWater, ISteadyWater
{
    public Vector3 SteadyFlow(Vector3 at) => currents != null ? currents.Flow(at) : Vector3.zero;

    public readonly SeaWaves waves;
    public float level;
    public WhirlpoolWaters whirlpools;
    public SeaCurrentWaters currents;
    public double worldFrom, now;
    public float strength = -1f;
    public System.Func<Vector2, float> shelter;

    public bool Breaks => strength >= 0f;
    public float Reach => Breakers.ReachAt(strength);
    public float Inflow => Breakers.InflowAt(strength);
    public float Surge => Breakers.SurgeAt(strength);
    public float Square => Breakers.SquareAt(strength);
    public float BreakingAt(Vector3 at) => Breaks ? Breakers.BreakingAt(waves, new Vector2(at.x, at.z), strength) : 0f;
    public Vector3 CrestVelocity => Breakers.CrestVelocity(waves);

    public void BreakingMany(Vector3[] at, int n, float[] into)
    {
        for (int i = 0; i < n; i++) into[i] = BreakingAt(at[i]);
    }

    public OpenSea(SeaWaves waves, float level = 0f)
    {
        this.waves = waves;
        this.level = level;
    }

    void Sheltered(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        for (int i = 0; i < n; i++)
        {
            var xz = new Vector2(places[i].x, places[i].z);
            var (h, v) = waves.Sample(xz, 4, shelter(xz));
            height[i] = level + h;
            velocity[i] = v;
        }
    }

    public double WorldTime => worldFrom + now;

    public float HeightAt(Vector3 at)
    {
        var xz = new Vector2(at.x, at.z);
        float h = level + (shelter != null ? waves.Sample(xz, 4, shelter(xz)) : waves.Sample(xz)).height;
        return whirlpools != null ? h + whirlpools.Dip(at, WorldTime) : h;
    }

    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (shelter != null) Sheltered(places, n, height, velocity);
        else waves.SampleMany(places, n, height, velocity, level);
        currents?.AddFlow(places, n, velocity);
        if (whirlpools == null) return;
        for (int i = 0; i < n; i++)
        {
            height[i] += whirlpools.Dip(places[i], WorldTime);
            velocity[i] += whirlpools.Flow(places[i], WorldTime);
        }
    }
}
