using UnityEngine;

// A lane or a stair that comes to a way of a fresh city at a slant (#1794, brief 606): how far it runs over that way before it is clear of it, and how much higher or lower than the way it lies there. The planner asks both before it chooses a lane, for one that comes squarely needs no wall along the street.
public static class Aslant
{
    public const float Least = 0.2f, Most = 14f, Costs = 7f, Steepest = 0.69f, Shoulder = 0.6f, OverItsStreet = 1.2f, Spare = 1f;

    public static bool Hugs(FreshWay from, Vector2 a, float ya, FreshWay to, Vector2 b, float yb, float half) => Apart(from, a, ya, b, yb, half) > OverItsStreet || Apart(to, b, yb, a, ya, half) > OverItsStreet;

    public static bool OverAnother(Levelled level, Vector2 p, float y, float half) => level.ways.Exists(w => w.Within(p, w.half + half + Spare) && w.Nearest(p, out float on) >= 0f && Mathf.Abs(on - y) > OverItsStreet);

    public static bool CrossesAnother(Levelled level, FreshWay w)
    {
        for (int k = 1; k < w.line.Count; k++)
            for (float t = 0f; t < 1f; t += 0.25f)
                if (Vector3.Lerp(w.line[k - 1], w.line[k], t) is var p && OverAnother(level, new Vector2(p.x, p.z), p.y, w.half - Spare)) return true;
        return false;
    }

    public static float Over(FreshWay on, Vector2 from, Vector2 way, float half)
    {
        on.Nearest(from, out _, out int k, out _);
        if (k < 1) return 0f;
        var along = (on.Flat(k) - on.Flat(k - 1)).normalized;
        return Mathf.Min(Most, (on.half + SideStreets.PastTheEdge + half * Shoulder) / Mathf.Max(Least, Mathf.Abs(along.x * way.y - along.y * way.x)));
    }

    public static float Apart(FreshWay on, Vector2 from, float y, Vector2 to, float yTo, float half)
    {
        float far = (to - from).magnitude;
        if (far < 1f) return 0f;
        var way = (to - from) / far;
        float most = 0f, over = Mathf.Min(far, Over(on, from, way, half));
        for (float t = 1f; t <= over; t += 1f)
            if (on.Nearest(from + way * t, out float under) < on.half + half) most = Mathf.Max(most, Mathf.Abs(Mathf.Lerp(y, yTo, t / far) - under));
        return most;
    }
}
