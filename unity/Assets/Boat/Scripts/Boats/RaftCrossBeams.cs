// The raft's two cross beams lashed over her logs, in plain sums in her own frame (R28, from Boat): a place moved off them by a room, and the height of their tops over a place.
using UnityEngine;

public static class RaftCrossBeams
{
    public const float At = 0.32f;

    public static float Middle(int i, float length) => length * (i == 0 ? -At : At);

    public static Vector3 Away(Vector3 local, float room, float toward, float log, float beam, float length)
    {
        if (log <= 0f || Mathf.Abs(local.x) > beam * 0.52f + room) return local;
        float r = log * 0.25f + room;
        for (int i = 0; i < 2; i++)
        {
            float middle = Middle(i, length), dz = local.z - middle;
            if (Mathf.Abs(dz) < r) local.z = middle + ((float.IsNaN(toward) ? dz : toward - middle) < 0f ? -r : r);
        }
        return local;
    }

    public static float TopOver(Vector3 local, float round, float log, float beam, float length)
    {
        if (log <= 0f || Mathf.Abs(local.x) > beam * 0.52f) return float.NegativeInfinity;
        float r = log * 0.25f + round, top = float.NegativeInfinity;
        for (int i = 0; i < 2; i++)
        {
            float dz = local.z - Middle(i, length);
            if (Mathf.Abs(dz) < r) top = Mathf.Max(top, log * 0.12f + Mathf.Sqrt(r * r - dz * dz));
        }
        return top;
    }
}
