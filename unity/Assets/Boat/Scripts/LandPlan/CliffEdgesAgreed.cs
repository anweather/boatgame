// How two neighbours of a cliff's skin come to say the same of the wear at the seam between them (711): how deep each says it goes at some places along the seam, chips and all, and where they differ the edges that reach there are narrowed at the end that is near, until they agree or little is left; along an inner corner nobody was told of, and along the chunk's own side, hardly any may be worn.
using UnityEngine;

public sealed partial class CliffEdges
{
    int[] narrowed;
    int changes;

    float Gone(int t, Vector3 p, int beside, bool less)
    {
        float own = Over(t, p), most = own, more = 0f, chipped = own;
        for (int k = t * Planes; k < (t + 1) * Planes && told[k] >= 0; k++)
        {
            float soft = Reaches * edges[told[k] >> 1].Wide(p), other = Over(PlaneOf(told[k]), p), both = Mathf.Max(soft - Mathf.Abs(other - own), 0f);
            if (both <= 0f || beside != t && !Bounds(PlaneOf(told[k]), beside)) continue;
            most = Mathf.Max(most, other);
            float worn = 0.25f * both * both / Mathf.Max(soft, 1e-5f);
            more += worn * worn;
            chipped = Mathf.Max(chipped, (own + other) * Broken + ChipMost * soft);
            if (less) Narrow(told[k] >> 1, p);
        }
        return Mathf.Max(chipped, most + Mathf.Sqrt(more));
    }

    void Narrow(int e, Vector3 p)
    {
        var edge = edges[e];
        float along = Mathf.Clamp01(edge.Along(p));
        edge.first *= Mathf.Lerp(Lessens, 1f, along);
        edge.last *= Mathf.Lerp(1f, Lessens, along);
        edges[e] = edge;
        narrowed[e] = ++changes;
    }

    void Agreed()
    {
        narrowed = new int[edges.Count];
        var asked = new int[tris.Length];
        System.Array.Fill(asked, -1);
        for (int round = 0; round < Rounds; round++)
        {
            bool all = true;
            for (int k = 0; k < tris.Length; k++)
            {
                if (asked[k] >= 0 && !Lately(k / 3, asked[k]) && (beside[k] < k || !Lately(beside[k] / 3, asked[k]))) continue;
                asked[k] = changes;
                if (Side(k)) continue;
                asked[k] = -1;
                all = false;
            }
            if (all) return;
        }
    }

    bool Lately(int t, int since)
    {
        for (int k = t * Planes; k < (t + 1) * Planes && told[k] >= 0; k++)
            if (narrowed[told[k] >> 1] > since) return true;
        return false;
    }

    bool Side(int k)
    {
        int o = beside[k], t = k / 3;
        if (o >= 0 && !Nook(k, o)) return o < k || told[t * Planes] < 0 && told[o / 3 * Planes] < 0 || Seam(k, t, o / 3);
        return told[t * Planes] < 0 || o >= 0 && nook[t] >= 0 && Same(nook[t], o / 3, at[tris[k]]) || Kept(k, t);
    }

    bool Nook(int k, int o) => Vector3.Dot(ways[k / 3], ways[o / 3]) < NookFrom && Over(k / 3, at[tris[Next(Next(o))]]) > 0f;

    bool Seam(int k, int t, int u)
    {
        bool all = true;
        Vector3 from = at[tris[k]], to = at[tris[Next(k)]];
        for (int s = 0; s <= Spots; s++)
        {
            var p = Vector3.Lerp(from, to, s / (float)Spots);
            if (Mathf.Abs(Gone(t, p, u, false) - Gone(u, p, t, false)) < Agrees) continue;
            Gone(t, p, u, true);
            Gone(u, p, t, true);
            all = false;
        }
        return all;
    }

    bool Kept(int k, int t)
    {
        bool all = true;
        Vector3 from = at[tris[k]], to = at[tris[Next(k)]];
        for (int s = 0; s <= Spots; s++)
        {
            var p = Vector3.Lerp(from, to, s / (float)Spots);
            if (Gone(t, p, t, false) < (beside[k] < 0 ? AtASide : InNook)) continue;
            Gone(t, p, t, true);
            all = false;
        }
        return all;
    }
}
