// The first top of a drawn skin under a place (#1660): its triangles that look up, in bins by where they lie; what a fallen stone is laid on when a file is made, and what the tests ask whether it touches.
using System.Collections.Generic;
using UnityEngine;

public sealed class SkinBed
{
    const float Bin = 2f;
    public const float Nothing = -1000f;

    readonly List<(Vector3 a, Vector3 b, Vector3 c)> faces = new();
    readonly Dictionary<(int, int), List<int>> bins = new();

    public void Add(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, int from = 0, int to = int.MaxValue)
    {
        for (int t = from; t < Mathf.Min(to, tris.Count); t += 3)
        {
            Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]], lo = Vector3.Min(a, Vector3.Min(b, c)), hi = Vector3.Max(a, Vector3.Max(b, c));
            if ((b.z - a.z) * (c.x - a.x) - (b.x - a.x) * (c.z - a.z) < 1e-7f) continue;
            for (int k = Mathf.FloorToInt(lo.z / Bin); k <= Mathf.FloorToInt(hi.z / Bin); k++)
                for (int i = Mathf.FloorToInt(lo.x / Bin); i <= Mathf.FloorToInt(hi.x / Bin); i++)
                {
                    if (!bins.TryGetValue((i, k), out var some)) bins[(i, k)] = some = new List<int>();
                    some.Add(faces.Count);
                }
            faces.Add((a, b, c));
        }
    }

    public float Under(float x, float z, float from)
    {
        float most = Nothing;
        if (!bins.TryGetValue((Mathf.FloorToInt(x / Bin), Mathf.FloorToInt(z / Bin)), out var some)) return most;
        foreach (int t in some)
        {
            var (a, b, c) = faces[t];
            float ux = b.x - a.x, uz = b.z - a.z, vx = c.x - a.x, vz = c.z - a.z, det = uz * vx - ux * vz;
            float px = x - a.x, pz = z - a.z, u = (pz * vx - px * vz) / det, v = (uz * px - ux * pz) / det;
            if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
            float y = a.y + (b.y - a.y) * u + (c.y - a.y) * v;
            if (y <= from) most = Mathf.Max(most, y);
        }
        return most;
    }
}
