using System.Collections.Generic;
using UnityEngine;

// The corners of the fine skin that lie on the edge of a ledge cut in rock (brief 644): each was moved onto the edge's own line (LedgeLine), and here the face below gets those corners a second time for itself, so that the ledge is lit and painted as ground up to its edge and the face as rock from there, with no smear from the one into the other.
public sealed partial class FineGround
{
    const float FaceUnder = 0.72f;

    System.Func<Vector2, float, Vector2> edges;
    bool[] onAnEdge;
    Dictionary<int, int> twinOf;

    void Creased(ref Vector3[] coarse)
    {
        var (v, c, w, n) = (new List<Vector3>(verts), new List<Color>(colors), new List<float>(worked), new List<Vector3>(coarse));
        var twins = new Dictionary<int, int>();
        twinOf = new Dictionary<int, int>();
        for (int m = 0; m < tris.Length; m += 3)
        {
            if (!onAnEdge[tris[m]] && !onAnEdge[tris[m + 1]] && !onAnEdge[tris[m + 2]]) continue;
            var e = Vector3.Cross(verts[tris[m + 1]] - verts[tris[m]], verts[tris[m + 2]] - verts[tris[m]]);
            if (e.y > FaceUnder * e.magnitude) continue;
            for (int t = m; t < m + 3; t++)
            {
                int from = tris[t];
                if (!onAnEdge[from]) continue;
                if (!twins.TryGetValue(from, out int twin))
                {
                    twins[from] = twin = v.Count;
                    twinOf[twin] = from;
                    v.Add(v[from]);
                    c.Add(c[from]);
                    w.Add(w[from]);
                    n.Add(n[from]);
                }
                tris[t] = twin;
            }
        }
        (verts, colors, worked, coarse) = (v.ToArray(), c.ToArray(), w.ToArray(), n.ToArray());
    }
}
