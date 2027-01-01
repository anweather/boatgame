// How a loose rock's triangles come to say the same of the wear where they meet (697; 711): at some places along every seam each says how deep the wear goes, and where two differ the edges that reach there are narrowed, a seam asked again only when an edge it knows was; and a peak where one face is still worn less than another is drawn in as deep as the deepest (DrawnIn), or that face would stand up as a spike.
using UnityEngine;

sealed partial class RockEdgesOfOne
{
    const float SpikeFrom = 0.012f;

    float Worn(int t, Vector3 p, bool less)
    {
        float high = 0f;
        for (int e = 0; e < RockEdges.Edges; e++)
        {
            int k = chosen[t, e];
            if (k < 0) continue;
            var edge = hard[k].edge;
            float sine = sines[k], soft = softens[k] * Mathf.Min(edge.wide, widest), under = -Mathf.Max(edge.Off(p), 0f) * sine, both = Mathf.Max(soft - Mathf.Abs(high - under), 0f);
            if (both <= 0f && under < high) continue;
            high = Mathf.Max(high, under) + 0.25f * both * both / Mathf.Max(soft, 1e-5f);
            if (less && edge.Off(p) > OnIt) Lessened(k);
        }
        return high;
    }

    void Lessened(int k)
    {
        hard[k] = (hard[k].triangle, hard[k].edge.Within(Mathf.Min(hard[k].edge.wide, widest) * Lessens));
        lessened[k] = ++changes;
        if (k >= 2 * twins || hard[k ^ 1].edge.wide <= hard[k].edge.wide) return;
        hard[k ^ 1] = (hard[k ^ 1].triangle, hard[k ^ 1].edge.Within(hard[k].edge.wide));
        lessened[k ^ 1] = changes;
    }

    void Agreed()
    {
        (lessened, sines, softens) = (new int[hard.Count], new float[hard.Count], new float[hard.Count]);
        for (int k = 0; k < hard.Count; k++)
        {
            sines[k] = Mathf.Sin(hard[k].edge.turn);
            softens[k] = Wears * Mathf.Sqrt(sines[k]);
        }
        var asked = new int[pairs.Count];
        System.Array.Fill(asked, -1);
        for (int round = 0; round < Rounds; round++)
        {
            bool all = true;
            for (int p = 0; p < asked.Length; p++)
            {
                var (k, other) = pairs[p];
                if (folded[k / 3] || folded[other / 3] || asked[p] >= 0 && !Lately(k / 3, asked[p]) && !Lately(other / 3, asked[p])) continue;
                asked[p] = changes;
                if (Agree(k, other)) continue;
                all = false;
                asked[p] = -1;
            }
            if (all) return;
        }
    }

    bool Lately(int t, int since)
    {
        for (int e = 0; e < RockEdges.Edges; e++)
            if (chosen[t, e] >= 0 && lessened[chosen[t, e]] > since) return true;
        return false;
    }

    bool Agree(int k, int other)
    {
        bool all = true;
        Vector3 from = verts[first + k], to = verts[first + Next(k)];
        for (int step = 1; step < Seams; step++)
        {
            var p = Vector3.Lerp(from, to, step / (float)Seams);
            if (Mathf.Abs(Worn(k / 3, p, false) - Worn(other / 3, p, false)) < Agrees) continue;
            Worn(k / 3, p, true);
            Worn(other / 3, p, true);
            all = false;
        }
        return all;
    }

    Vector3[] DrawnIn(int places)
    {
        var (peaks, ways) = (new Vector3[places], new Vector3[places]);
        var (least, most) = (new float[places], new float[places]);
        var held = new bool[places];
        System.Array.Fill(least, float.MaxValue);
        for (int k = 0; k < count; k++)
        {
            int v = at[k];
            peaks[v] = verts[first + k];
            if (folded[k / 3]) continue;
            float worn = Worn(k / 3, peaks[v], false);
            ways[v] += faces[first + k];
            (least[v], most[v]) = (Mathf.Min(least[v], worn), Mathf.Max(most[v], worn));
        }
        for (int k = 0; k < met.Count; k++)
            if (hard[k].edge.turn < 0f) held[ends[k].a] = held[ends[k].b] = true;
        for (int v = 0; v < places; v++)
            if (!held[v] && most[v] - least[v] > SpikeFrom) peaks[v] -= ways[v].normalized * most[v];
        return peaks;
    }
}
