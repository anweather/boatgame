using UnityEngine;

// When the castle town's squares need no look (#1824): once all of them hang and stand, none changes until the eye has gone at least as far as the nearest line at which one of them would, so a crew that stands still, or is far off, asks nothing of any.
public sealed class CastleAtRest
{
    static readonly float[] lines =
    {
        CastleWeight.HandTo, CastleWeight.NearTo, CastleWeight.MidTo, CastleWeight.FarTo,
        CastleWeight.HandTo * KeptTimes, CastleWeight.NearTo * KeptTimes, CastleWeight.MidTo * KeptTimes,
    };

    public const float KeptTimes = 2.5f;
    const float Sure = 0.01f;

    Vector3 from;
    float free;

    public static float Till(int level) => level == CastlePieces.Hand ? CastleWeight.HandTo : level == CastlePieces.Near ? CastleWeight.NearTo : level == CastlePieces.Mid ? CastleWeight.MidTo : float.MaxValue;

    public static float ToALine(float away)
    {
        float least = float.MaxValue;
        foreach (float line in lines) least = Mathf.Min(least, Mathf.Abs(away - line));
        return least;
    }

    public bool Rests(Vector3 eye) => free > Sure && (eye - from).magnitude < free - Sure;

    public void Begin(Vector3 eye) => (from, free) = (eye, float.MaxValue);

    public void Saw(float away, bool done) => free = Mathf.Min(free, done ? ToALine(away) : 0f);

    public void Stir() => free = 0f;
}
