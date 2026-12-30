using UnityEngine;

// A lane or a stair that comes to a way of a fresh city at a slant (#1794, brief 606): how far it runs over that way before it is clear of it, and how much higher or lower than the way it lies there. The planner asks both before it chooses a lane, for one that comes squarely needs no wall along the street.
public static class Aslant
{
    public const float Least = 0.2f, Most = 14f, Costs = 7f, Steepest = 0.69f, Shoulder = 0.6f;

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
