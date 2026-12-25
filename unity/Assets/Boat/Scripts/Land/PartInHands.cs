using UnityEngine;

// What two hands do with a log or the raft's mast, as plain sums (cut from LooseThings, so that the page of the first ten minutes asks the same file): which way it is carried before the eyes (or, behind -hand-shown, where one sees it: strangers on a phone did not know that they held it), and how far off the line of sight a long thing lies, by which a hand finds it.
public static class PartInHands
{
    public static readonly Vector3 Carried = new Vector3(0f, -0.5f, 0.12f);
    public const float TakenWithin = 0.3f, TakenPastReach = 1.2f;

    public static readonly Vector3 InSight = new Vector3(0f, -0.64f, 0.85f);

    public static Vector3 InSightAt(Vector3 eyes, Quaternion look) => eyes + look * InSight;

    public static Vector3 At(Vector3 eyes, float yaw) => eyes + Quaternion.Euler(0f, yaw, 0f) * Carried;

    public static Quaternion Across(float yaw) => Quaternion.LookRotation(Vector3.Cross(Vector3.up, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward), Vector3.up);

    public static bool Toward(Vector3 eye, Vector3 sight, Vector3 a, Vector3 b, float reach, out Vector3 point, out float off)
    {
        var axis = b - a;
        float length = axis.magnitude;
        axis = length > 1e-4f ? axis / length : Vector3.forward;
        var w = eye - a;
        float d = Vector3.Dot(axis, sight), e = Vector3.Dot(axis, w), f = Vector3.Dot(sight, w);
        float under = 1f - d * d;
        float u = under > 1e-4f ? Mathf.Clamp((e - d * f) / under, 0f, length) : 0f;
        point = a + axis * u;
        float t = Vector3.Dot(point - eye, sight);
        off = (eye + sight * Mathf.Max(t, 0f) - point).magnitude;
        return t > 0f && t < reach;
    }
}
