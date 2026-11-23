using UnityEngine;

// The eyes kept out of a boat's hull (B41, B34): swimming beside a raft, under its deck's edge, hanging on to its side or climbing aboard, the view is moved out to Clear from the hull's nearest point (out through the nearest side of its box when the eyes are already in it), measured against the hull as drawn, as it is now and as it will be by the next frame, again until no hull moves it (Settled), since moving out of one can move it into another. Only the view and the body drawn under it move; where the player is and what it does stay as they were. Pure arithmetic, built and tested in the core; Sailor finds the hull's nearest point.
public static class ViewClear
{
    public const float Clear = 0.17f, Search = 1.2f, Ahead = 0.25f, Still = 1e-5f;
    public const int Rounds = 4;

    public static Vector3 Out(Vector3 eye, Vector3 nearest, Vector3 outward, float depth, float clear)
    {
        var off = eye - nearest;
        float gap = off.magnitude;
        if (gap > 1e-4f) return gap >= clear ? eye : nearest + off / gap * clear;
        return eye + outward.normalized * (depth + clear);
    }

    public static Vector3 OutOfBox(Vector3 p, Vector3 min, Vector3 max, out float depth)
    {
        float[] gaps = { p.x - min.x, max.x - p.x, p.y - min.y, max.y - p.y, p.z - min.z, max.z - p.z };
        Vector3[] ways = { Vector3.left, Vector3.right, Vector3.down, Vector3.up, Vector3.back, Vector3.forward };
        int least = 0;
        for (int i = 1; i < gaps.Length; i++)
            if (gaps[i] < gaps[least]) least = i;
        depth = Mathf.Max(gaps[least], 0f);
        return ways[least];
    }

    public static Vector3 Settled(Vector3 eye, System.Func<Vector3, Vector3> round)
    {
        for (int i = 0; i < Rounds; i++)
        {
            var next = round(eye);
            if ((next - eye).sqrMagnitude < Still * Still) return next;
            eye = next;
        }
        return eye;
    }

    public static Vector3 Coming(Vector3 hullVelocity, float step) => -hullVelocity * Mathf.Min(step, Ahead);
}
