// A drawn skin's lone small facets that stand against all round them (692): in the roof of a hollow one such catches the sun and hangs there as a bright shard. Each corner of one is laid back onto the middle plane of what surrounds it, a few times over; corners at an open edge are held, so neighbours join. Upright rock and floors are left alone.
using UnityEngine;

public static class SkinShards
{
    const int Passes = 4;
    const float Against = 0.3f, AgainstSmall = 0.85f, Farthest = 2.5f, Own = 9f, Counts = 4f, Roofs = -0.2f;

    public static int Flatten(Vector3[] at, int[] tris, bool[] held, float widest)
    {
        int found = Once(at, tris, held, widest);
        for (int pass = 1, left = found; pass < Passes && left > 0; pass++) left = Once(at, tris, held, widest);
        return found;
    }

    static int Once(Vector3[] at, int[] tris, bool[] held, float widest)
    {
        Round(at, tris, out var ways, out var middles, out var shares);
        var moved = (Vector3[])at.Clone();
        int now = 0;
        for (int t = 0; t < tris.Length; t += 3)
        {
            if (!Stands(at, tris, t, ways, widest, out var up)) continue;
            now++;
            for (int c = 0; c < 3; c++)
            {
                int v = tris[t + c];
                float off = held[v] || shares[v] <= 0f ? 0f : Vector3.Dot(at[v] - middles[v] / shares[v], up);
                if (Mathf.Abs(off) < Farthest) moved[v] = at[v] - up * off;
            }
        }
        System.Array.Copy(moved, at, at.Length);
        return now;
    }

    public static int Count(Vector3[] at, int[] tris, float widest)
    {
        Round(at, tris, out var ways, out _, out _);
        int found = 0;
        for (int t = 0; t < tris.Length; t += 3)
            if (Stands(at, tris, t, ways, widest, out _)) found++;
        return found;
    }

    static bool Stands(Vector3[] at, int[] tris, int t, Vector3[] ways, float widest, out Vector3 round)
    {
        var way = Way(at, tris, t);
        round = (ways[tris[t]] + ways[tris[t + 1]] + ways[tris[t + 2]] - way * Own).normalized;
        return round.y < Roofs && way.magnitude <= 2f * widest && way.sqrMagnitude > 1e-12f && Vector3.Dot(way.normalized, round) <= Turned(way, widest);
    }

    static void Round(Vector3[] at, int[] tris, out Vector3[] ways, out Vector3[] middles, out float[] shares)
    {
        Vector3[] near = new Vector3[at.Length], among = new Vector3[at.Length];
        var share = new float[at.Length];
        for (int t = 0; t < tris.Length; t += 3)
        {
            var way = Way(at, tris, t);
            float much = Mathf.Min(way.magnitude, Counts);
            var middle = (at[tris[t]] + at[tris[t + 1]] + at[tris[t + 2]]) * (much / 3f);
            for (int c = 0; c < 3; c++)
            {
                near[tris[t + c]] += way.normalized * much;
                among[tris[t + c]] += middle;
                share[tris[t + c]] += much;
            }
        }
        (ways, middles, shares) = (new Vector3[at.Length], new Vector3[at.Length], new float[at.Length]);
        for (int t = 0; t < tris.Length; t += 3)
            for (int c = 0; c < 3; c++)
                for (int o = 0; o < 3; o++)
                {
                    ways[tris[t + c]] += near[tris[t + o]];
                    middles[tris[t + c]] += among[tris[t + o]];
                    shares[tris[t + c]] += share[tris[t + o]];
                }
    }

    static float Turned(Vector3 way, float widest) => Mathf.Lerp(AgainstSmall, Against, way.magnitude / (2f * widest));

    static Vector3 Way(Vector3[] at, int[] tris, int t) => Vector3.Cross(at[tris[t + 1]] - at[tris[t]], at[tris[t + 2]] - at[tris[t]]);
}
