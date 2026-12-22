using UnityEngine;

// A tow line's shape and where a towed log is laid when the line runs out (R47, from Tow): the line's points sagging by its slack between the boat's stern and the log's end, and the log laid a line's length astern, its tied end toward the boat.
public static class TowLine
{
    public static Vector3 Point(Vector3 from, Vector3 to, int i, int count)
    {
        float slack = Mathf.Max(0f, Haul.TowLine - (to - from).magnitude);
        float f = i / (count - 1f);
        return Vector3.Lerp(from, to, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 1.5f));
    }

    public static Vector3 Back(Vector3 boatForward)
    {
        var back = Vector3.ProjectOnPlane(-boatForward, Vector3.up).normalized;
        if (back.sqrMagnitude < 1e-4f) back = Vector3.back;
        return back;
    }

    public static Vector3 Astern(Vector3 stern, Vector3 back) => stern + back * (Haul.TowLine + Haul.TimberLength * 0.5f);
}
