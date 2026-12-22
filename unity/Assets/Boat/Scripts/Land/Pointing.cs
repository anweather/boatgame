using UnityEngine;

// Whether a hand's look falls on a thing within reach (R47, from the game post, the dock's bell, the world's switches and the village's new mast): the eye's line passing within a round of a point, or within a thickness of a rod, no farther along it than the reach.
public static class Pointing
{
    public static bool AtPoint(Vector3 eye, Vector3 forward, float reach, Vector3 at, float round)
    {
        var to = at - eye;
        float t = Vector3.Dot(to, forward);
        if (t < 0f || t > reach) return false;
        return (eye + forward * t - at).magnitude < round;
    }

    public static bool AtRod(Vector3 eye, Vector3 forward, float reach, Vector3 middle, Vector3 axis, float length, float thick, out Vector3 point)
    {
        var end = middle - axis * (length * 0.5f);
        var w = eye - end;
        float b = Vector3.Dot(axis, forward), d = Vector3.Dot(axis, w), e = Vector3.Dot(forward, w);
        float under = 1f - b * b;
        float s = under > 1e-4f ? Mathf.Clamp((d - b * e) / under, 0f, length) : 0f;
        point = end + axis * s;
        float t = Vector3.Dot(point - eye, forward);
        if (t < 0f || t > reach) return false;
        return (eye + forward * t - point).magnitude < thick + 0.3f;
    }
}
