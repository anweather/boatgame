// The lines on a skin made light (#1770): where faces of two kinds meet the line between them holds as a skin's own edge does, and a point on a seam goes into another of that seam, or onto the straight between two, when SkinSeams says so.
using UnityEngine;

public sealed partial class LightSkin
{
    void Parted(bool[] kinds)
    {
        for (int t = 0; t < dead.Length; t++)
            for (int k = 0; k < 3 && !dead[t]; k++)
            {
                int a = corner[3 * t + k], b = corner[3 * t + (k + 1) % 3], o = Beyond(t, a, b);
                if (o < 0 || kinds[o] == kinds[t]) continue;
                var along = at[b] - at[a];
                var m = Vector3.Cross(along, Vector3.Cross(at[corner[3 * t + 1]] - at[corner[3 * t]], at[corner[3 * t + 2]] - at[corner[3 * t]])).normalized;
                Plane(a, m, at[a], along.sqrMagnitude);
                Plane(b, m, at[a], along.sqrMagnitude);
            }
    }

    int Beyond(int t, int a, int b)
    {
        for (int c = head[a]; c >= 0; c = next[c])
        {
            int o = c / 3;
            if (o != t && !dead[o] && (corner[3 * o] == b || corner[3 * o + 1] == b || corner[3 * o + 2] == b)) return o;
        }
        return -1;
    }

    public bool Gone(int v) => head[v] < 0;

    public void Put(int v, Vector3 to)
    {
        at[v] = to;
        ages[v]++;
        Ring(v, ringA);
        foreach (int o in ringA) Offer(v, o);
    }

    public bool Into(int gone, int stays) => head[gone] >= 0 && head[stays] >= 0 && held[stays] && Close(stays, gone);
}
