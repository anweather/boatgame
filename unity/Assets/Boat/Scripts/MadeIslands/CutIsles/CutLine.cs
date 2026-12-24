using UnityEngine;

// A bent line on the ground (brief 421), from its first corner to its last: how far a place lies off it, how far along it the nearest place is, and the place so far along. For the ways and valleys of the island cut in two.
public sealed class CutLine
{
    readonly Vector2[] at;
    readonly float[] upto;

    public CutLine(params Vector2[] at)
    {
        this.at = at;
        upto = new float[at.Length];
        for (int k = 1; k < at.Length; k++) upto[k] = upto[k - 1] + (at[k] - at[k - 1]).magnitude;
    }

    public Vector2 First => at[0];
    public Vector2 Last => at[at.Length - 1];
    public float Length => upto[at.Length - 1];
    public float Upto(int corner) => upto[corner];

    public (float off, float along) Near(Vector2 p)
    {
        float best = float.MaxValue, s = 0f;
        for (int k = 1; k < at.Length; k++)
        {
            Vector2 a = at[k - 1], way = at[k] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, way) / way.sqrMagnitude), off = (p - a - way * t).sqrMagnitude;
            if (off >= best) continue;
            best = off;
            s = Mathf.Lerp(upto[k - 1], upto[k], t);
        }
        return (Mathf.Sqrt(best), s);
    }

    public Vector2 Along(float s)
    {
        for (int k = 1; k < at.Length; k++)
            if (s <= upto[k] || k == at.Length - 1) return Vector2.Lerp(at[k - 1], at[k], (s - upto[k - 1]) / (upto[k] - upto[k - 1]));
        return Last;
    }
}
