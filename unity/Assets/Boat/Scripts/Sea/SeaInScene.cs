using UnityEngine;

// The one place the scene's sea is found (R27): Handed is given to everything that uses the sea, and answers for whichever sea the scene has now, or calm water at level 0 while it has none; what only a drawn sea can answer (the many places at once, the breaking crests) throws, naming it, while there is none (R31). The lint fails Sea.Instance anywhere else.
public sealed class SeaInScene : ISea
{
    public static readonly ISea Handed = new SeaInScene();

    SeaInScene() { }

    static Sea Drawn => Sea.Instance is { } sea ? sea : throw new System.InvalidOperationException("SeaInScene.Handed is asked what only a drawn sea answers, and the scene has no sea");

    public Sea InScene => Sea.Instance != null ? Sea.Instance : null;
    public bool Here => Sea.Instance != null;
    public float Level => Here ? Sea.Instance.level : 0f;
    public int Seed => Here ? Sea.Instance.seed : 1;
    public SeaWeather Weather => Here ? Sea.Instance.weather : default;
    public float HeightAt(Vector3 at) => Here ? Sea.Instance.HeightAt(at) : 0f;
    public (float height, Vector3 velocity) Sample(Vector3 at) => Here ? Sea.Instance.Sample(at) : (0f, Vector3.zero);
    public Vector3 SteadyFlow(Vector3 at) => Here ? Sea.Instance.SteadyFlow(at) : Vector3.zero;
    public Vector3 WindAt(Vector3 at) => Here ? Sea.Instance.WindAt(at) : Vector3.zero;
    public float Gust(Vector3 at) => Here ? Sea.Instance.Gust(at) : 1f;
    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity) => Drawn.SampleMany(places, n, height, velocity);
    public bool Breaks => Drawn.Breaks;
    public float Reach => ((IBreakingWater)Drawn).Reach;
    public float Inflow => ((IBreakingWater)Drawn).Inflow;
    public float Surge => ((IBreakingWater)Drawn).Surge;
    public float Square => ((IBreakingWater)Drawn).Square;
    public float BreakingAt(Vector3 at) => Drawn.BreakingAt(at);
    public void BreakingMany(Vector3[] at, int n, float[] into) => Drawn.BreakingMany(at, n, into);
    public Vector3 CrestVelocity => Drawn.CrestVelocity;
}
