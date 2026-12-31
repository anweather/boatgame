using UnityEngine;

// How far a stair that comes to a way at a slant runs over it before it is clear, so that what is left can be asked whether it is long enough to climb (brief 630); and whether a walked link of a fresh city (#1794, brief 606) would lie over or under another way: closer to it than both are broad, and more than a step higher or lower. In a face of rock no link is laid so.
public static class Aslant
{
    public const float OverItsStreet = 1.2f, Spare = 1f, Least = 0.2f, Shoulder = 0.6f;

    public static bool OverAnother(Levelled level, Vector2 p, float y, float half) => level.ways.Exists(w => w.Within(p, w.half + half + Spare) && w.Nearest(p, out float on) >= 0f && Mathf.Abs(on - y) > OverItsStreet);

    public static bool CrossesAnother(Levelled level, FreshWay w)
    {
        for (int k = 1; k < w.line.Count; k++)
            for (float t = 0f; t < 1f; t += 0.25f)
                if (Vector3.Lerp(w.line[k - 1], w.line[k], t) is var p && OverAnother(level, new Vector2(p.x, p.z), p.y, w.half - Spare)) return true;
        return false;
    }

    public static float Over(FreshWay on, Vector2 to, Vector2 way, float half)
    {
        on.Nearest(to, out _, out int k, out _);
        if (k < 1) return 0f;
        var along = (on.Flat(k) - on.Flat(k - 1)).normalized;
        return (on.half + SideStreets.PastTheEdge + half * Shoulder) / Mathf.Max(Least, Mathf.Abs(along.x * way.y - along.y * way.x));
    }
}
