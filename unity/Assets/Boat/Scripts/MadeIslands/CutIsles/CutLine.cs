using UnityEngine;

// A bent line on the ground (brief 421), from its first corner to its last: how far a place lies off it, how far along it the nearest place is, the place so far along, and, for a line that runs north, how far east it lies there. For the ways and valleys of the island cut in two.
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

    public static CutLine Rounded(int times, params Vector2[] at)
    {
        for (int n = 0; n < times; n++)
        {
            var next = new Vector2[2 * at.Length];
            next[0] = at[0];
            for (int k = 0; k + 1 < at.Length; k++) (next[2 * k + 1], next[2 * k + 2]) = (Vector2.Lerp(at[k], at[k + 1], k == 0 ? 0.5f : 0.25f), Vector2.Lerp(at[k], at[k + 1], k == at.Length - 2 ? 0.5f : 0.75f));
            next[next.Length - 1] = at[at.Length - 1];
            at = next;
        }
        return new CutLine(at);
    }

    public Vector2 First => at[0];
    public Vector2 Last => at[at.Length - 1];
    public float Length => upto[at.Length - 1];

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

    public float AcrossAt(float y)
    {
        for (int k = 1; k < at.Length; k++)
            if (y <= at[k].y || k == at.Length - 1) return Mathf.Lerp(at[k - 1].x, at[k].x, Mathf.Clamp01((y - at[k - 1].y) / (at[k].y - at[k - 1].y)));
        return Last.x;
    }

    public Vector2 Along(float s)
    {
        for (int k = 1; k < at.Length; k++)
            if (s <= upto[k] || k == at.Length - 1) return Vector2.Lerp(at[k - 1], at[k], (s - upto[k - 1]) / (upto[k] - upto[k - 1]));
        return Last;
    }
}
