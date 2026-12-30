using System.Collections.Generic;
using UnityEngine;

// The points a made gamepad flies by (PadPilot, PlayedPad): a smooth line through them, how far along it the flight is, and the place a little ahead to look at, with the speed wanted here in metres a second; and where a thing led straight from one place to another is after some seconds (RaftLed), at its end the very place it was led to.
public sealed class PadWay
{
    readonly List<Vector3> points;
    readonly List<float> speeds;
    float along;

    public PadWay(List<Vector3> points, List<float> speeds)
    {
        if (points.Count < 2 || speeds.Count != points.Count) throw new System.ArgumentException("a way needs two points or more, each with its speed");
        this.points = points;
        this.speeds = speeds;
    }

    public float Along => along;
    public bool Done => along >= points.Count - 1.02f;

    public Vector3 At(float s)
    {
        int k = Mathf.Clamp((int)s, 0, points.Count - 2);
        float t = Mathf.Clamp01(s - k), tt = t * t, ttt = tt * t;
        Vector3 b = points[k], c = points[k + 1], a = k > 0 ? points[k - 1] : 2f * b - c, d = k + 2 < points.Count ? points[k + 2] : 2f * c - b;
        return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * tt + (3f * b - a - 3f * c + d) * ttt);
    }

    float Speed(float s)
    {
        int k = Mathf.Clamp((int)s, 0, points.Count - 2);
        return Mathf.Lerp(speeds[k], speeds[k + 1], s - k);
    }

    public Vector3 Ahead(Vector3 at, float speed, out float wanted)
    {
        float last = points.Count - 1;
        while (along < last && (At(along + PadPilot.WayStep) - at).magnitude <= (At(along) - at).magnitude) along = Mathf.Min(along + PadPilot.WayStep, last);
        float lead = Mathf.Max(PadPilot.LeadsLeast, speed * PadPilot.Leads), s = along;
        while (s < last && (At(s) - at).magnitude < lead) s += PadPilot.WayStep;
        wanted = Speed(along);
        return At(Mathf.Min(s, last));
    }

    public static Vector2 Led(Vector2 from, Vector2 to, float speed, double seconds)
    {
        var way = to - from;
        double share = seconds * speed / Mathf.Max(way.magnitude, 1e-3f);
        return share >= 1.0 ? to : from + way * Mathf.Max((float)share, 0f);
    }
}
