using System.Collections.Generic;
using UnityEngine;

// The people of a village are solid to the player on foot (-people-make-way, -village-weather): whoever draws them says where those near this eye stand (Stand), and the player's own step is bent round them (Step): it never ends nearer than Round to anybody it was not already nearer to, slides along them rather than stopping dead, and never pushes the player about. Empty, a step is left to the bit as it was.
public static class SolidFolk
{
    public const float Round = 0.46f, HighApart = 1.4f, Near = 5f;

    static readonly Dictionary<object, List<Vector3>> stand = new();

    public static bool Any => stand.Count > 0;

    public static void Stand(object whose, List<Vector3> at)
    {
        if (at == null || at.Count == 0) stand.Remove(whose);
        else stand[whose] = at;
    }

    public static void Forget() => stand.Clear();

    public static Vector3 Step(Vector3 at, Vector3 step)
    {
        if (stand.Count == 0) return step;
        foreach (var all in stand.Values)
            foreach (var p in all) step = About(at, step, p);
        return step;
    }

    static Vector3 About(Vector3 at, Vector3 step, Vector3 body)
    {
        if (Mathf.Abs(body.y - at.y) > HighApart) return step;
        var from = new Vector2(at.x - body.x, at.z - body.z);
        var by = new Vector2(step.x, step.z);
        float was = from.magnitude, along = by.sqrMagnitude;
        if (along < 1e-10f || Vector2.Dot(from, by) >= 0f) return step;
        float u = Mathf.Clamp01(-Vector2.Dot(from, by) / along), least = (from + by * u).magnitude, keep = Mathf.Min(Round, was);
        if (least >= keep - 1e-5f) return step;
        var away = was > 1e-4f ? from / was : -by.normalized;
        var side = new Vector2(away.y, -away.x);
        float slides = Vector2.Dot(by, side);
        if (Mathf.Abs(slides) < 0.2f * by.magnitude) slides = 0.2f * by.magnitude * (slides < 0f ? -1f : 1f);
        var to = from + side * slides;
        if (to.magnitude < keep) to = to.normalized * keep;
        var bent = to - from;
        if (bent.magnitude > by.magnitude) bent = bent.normalized * by.magnitude;
        return new Vector3(bent.x, step.y, bent.y);
    }
}
