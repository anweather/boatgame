using UnityEngine;

// The one place the scene's sea is found (R27): Handed is given to everything that uses the sea, and answers for whichever sea the scene has now, or calm water at level 0 while it has none. The lint fails Sea.Instance anywhere else.
public sealed class SeaInScene : ISea
{
    public static readonly ISea Handed = new SeaInScene();

    SeaInScene() { }

    public Sea InScene => Sea.Instance != null ? Sea.Instance : null;
    public bool Here => Sea.Instance != null;
    public float Level => Here ? Sea.Instance.level : 0f;
    public int Seed => Here ? Sea.Instance.seed : 1;
    public SeaWeather Weather => Here ? Sea.Instance.weather : default;
    public float HeightAt(Vector3 at) => Here ? Sea.Instance.HeightAt(at) : 0f;
    public (float height, Vector3 velocity) Sample(Vector3 at) => Here ? Sea.Instance.Sample(at) : (0f, Vector3.zero);
    public Vector3 WindAt(Vector3 at) => Here ? Sea.Instance.WindAt(at) : Vector3.zero;
    public float Gust(Vector3 at) => Here ? Sea.Instance.Gust(at) : 1f;
    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity) => Sea.Instance.SampleMany(places, n, height, velocity);
    public bool Breaks => Sea.Instance.Breaks;
    public float Reach => ((IBreakingSea)Sea.Instance).Reach;
    public float Inflow => ((IBreakingSea)Sea.Instance).Inflow;
    public float Surge => ((IBreakingSea)Sea.Instance).Surge;
    public float Square => ((IBreakingSea)Sea.Instance).Square;
    public float BreakingAt(Vector3 at) => Sea.Instance.BreakingAt(at);
    public void BreakingMany(Vector3[] at, int n, float[] into) => Sea.Instance.BreakingMany(at, n, into);
    public Vector3 CrestVelocity => Sea.Instance.CrestVelocity;
}
