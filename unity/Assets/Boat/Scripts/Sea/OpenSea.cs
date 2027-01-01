using UnityEngine;

// The open sea as plain C# (T14): SeaWaves' sum of waves on a level, its breaking crests at the wind's strength when it is given one (B286), sampled one place at a time on the main thread, with no shore and no surf, and the whirlpools' water (B162) and the steady currents' (W18) when it has them, on the world's clock from worldFrom, asked every step or every few with what lies between carried on (every); the core floats hulls on it; the game asks Sea (SeaSampler), which adds the surf.
public sealed class OpenSea : IWaterSurface, IBreakingWater, ISteadyWater
{
    public Vector3 SteadyFlow(Vector3 at) => CavesHere.Water(at, out _, out var carries) ? carries : currents != null ? currents.Flow(at) : Vector3.zero;

    public readonly SeaWaves waves;
    public float level;
    public WhirlpoolWaters whirlpools;
    public SeaCurrentWaters currents;
    public double worldFrom, now;
    public float strength = -1f;
    public int every = 1;
    int step;
    float[] height0 = new float[0], height1 = new float[0], breaking0 = new float[0];
    Vector3[] velocity0 = new Vector3[0], velocity1 = new Vector3[0];
    int asked, apart = 1;

    public bool Breaks => strength >= 0f;
    public float Reach => Breakers.ReachAt(strength);
    public float Inflow => Breakers.InflowAt(strength);
    public float Surge => Breakers.SurgeAt(strength);
    public float Square => Breakers.SquareAt(strength);
    public float BreakingAt(Vector3 at) => Breaks ? Breakers.BreakingAt(waves, new Vector2(at.x, at.z), strength) : 0f;
    public Vector3 CrestVelocity => Breakers.CrestVelocity(waves);

    public void BreakingMany(Vector3[] at, int n, float[] into)
    {
        if (every > 1 && step != 0 && breaking0.Length == n)
        {
            System.Array.Copy(breaking0, into, n);
            return;
        }
        BreakingEach(at, n, into);
        if (every <= 1) return;
        if (breaking0.Length != n) breaking0 = new float[n];
        System.Array.Copy(into, breaking0, n);
    }

    void BreakingEach(Vector3[] at, int n, float[] into)
    {
        if (Breaks) Breakers.Many(waves, at, n, into, strength);
        else System.Array.Clear(into, 0, n);
    }

    public OpenSea(SeaWaves waves, float level = 0f)
    {
        this.waves = waves;
        this.level = level;
    }

    public double WorldTime => worldFrom + now;

    public float HeightAt(Vector3 at)
    {
        if (CavesHere.Water(at, out float inside, out _)) return inside;
        float h = level + waves.Sample(new Vector2(at.x, at.z)).height;
        return whirlpools != null ? h + whirlpools.Dip(at, WorldTime) : h;
    }

    public void AsksAnew() => asked = 0;

    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (every > 1) Carried(places, n, height, velocity);
        else Asked(places, n, height, velocity);
    }

    void Carried(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (height0.Length != n)
        {
            height0 = new float[n];
            height1 = new float[n];
            velocity0 = new Vector3[n];
            velocity1 = new Vector3[n];
            asked = 0;
        }
        step = asked < 2 ? 0 : (step + 1) % every;
        if (step == 0)
        {
            Asked(places, n, height, velocity);
            for (int i = 0; i < n; i++)
            {
                height1[i] = asked == 0 ? height[i] : height0[i];
                velocity1[i] = asked == 0 ? velocity[i] : velocity0[i];
                height0[i] = height[i];
                velocity0[i] = velocity[i];
            }
            apart = asked < 2 ? 1 : every;
            asked = asked < 2 ? asked + 1 : asked;
            return;
        }
        float on = 1f + step / (float)apart;
        for (int i = 0; i < n; i++)
        {
            height[i] = height1[i] + (height0[i] - height1[i]) * on;
            velocity[i] = Vector3.LerpUnclamped(velocity1[i], velocity0[i], on);
        }
    }

    void Asked(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        waves.SampleMany(places, n, height, velocity, level);
        currents?.AddFlow(places, n, velocity);
        for (int i = 0; whirlpools != null && i < n; i++)
        {
            height[i] += whirlpools.Dip(places[i], WorldTime);
            velocity[i] += whirlpools.Flow(places[i], WorldTime);
        }
        CavesHere.Over(places, n, height, velocity);
    }
}
