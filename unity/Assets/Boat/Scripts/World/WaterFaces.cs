using UnityEngine;

// The water a hull floats in, as the hull asks of it (R29): the surface's height and the water's velocity at each of the first n places (IWaterSurface), and, where the water knows its breaking crests (IBreakingWater, B286), how hard it breaks at a place, how fast its crests run, and the breaking's parameters: how high over a gunwale a crest reaches, how fast it pours in, how hard it surges the water under a hull and how square a side must face it. BreakingWater holds a gale's parameters, a water that does not break answers with them, and the surge's fall with depth. The sea answers it in the game (Sea, SeaAhead, SeaInScene) and the core (OpenSea); HullWater asks it and names no sea.
public interface IWaterSurface
{
    void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity);
}

public interface ISteadyWater
{
    Vector3 SteadyFlow(Vector3 at);
}

public interface IBreakingWater
{
    bool Breaks { get; }
    float Reach { get; }
    float Inflow { get; }
    float Surge { get; }
    float Square { get; }
    float BreakingAt(Vector3 at);
    void BreakingMany(Vector3[] at, int n, float[] into);
    Vector3 CrestVelocity { get; }
}

public static class BreakingWater
{
    public const float Reach = 0.4f, Inflow = 0.3f, Surge = 0.6f, Square = 1f, SurgeDepth = 0.4f;

    public static float SurgeShare(float breaking, float depth, float surge = Surge) => surge * breaking * Mathf.Exp(-Mathf.Max(depth, 0f) / SurgeDepth);
}
