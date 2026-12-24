using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cap landing's ways as a net somebody walks (CapTown).
public sealed class CapNet : TownNet<CapStreet>
{
    const float Every = 1.5f;

    public CapNet(CapLandingPlan p)
    {
        foreach (var w in p.ways)
        {
            float length = CapLanding.LengthOf(w.line);
            int parts = Mathf.Max(1, Mathf.CeilToInt(length / Every)), first = at.Count;
            for (int k = 0; k <= parts; k++)
            {
                Add(CapLanding.At(w.line, length * k / parts, out _), w);
                if (k > 0) Join(first + k - 1, first + k);
            }
        }
        for (int a = 0; a < at.Count; a++)
            for (int b = a + 1; b < at.Count; b++)
                if (way[a] != way[b] && Vector2.Distance(at[a], at[b]) <= Mathf.Max(0.8f, Mathf.Max(way[a].half, way[b].half) + 0.15f)) Join(a, b);
    }

    public float ShareInLoops()
    {
        var one = Enumerable.Range(0, at.Count).ToArray();
        int Root(int i) => one[i] == i ? i : one[i] = Root(one[i]);
        bool Counted(int i) => way[i].kind is not CapWay.Door and not CapWay.Quay;
        for (int i = 1; i < at.Count; i++)
            if (way[i].kind == CapWay.Stem && way[i - 1] == way[i]) one[Root(i)] = Root(i - 1);
        for (int i = 0; i < at.Count; i++)
            foreach (var (to, _) in next[i])
                if (way[to] != way[i] && Counted(i) && Counted(to)) one[Root(i)] = Root(to);
        var paths = new List<(int a, int b, float far)>();
        for (int i = 1; i < at.Count; i++)
            if (way[i - 1] == way[i] && Counted(i) && Root(i) != Root(i - 1)) paths.Add((Root(i - 1), Root(i), Vector2.Distance(at[i - 1], at[i])));
        float all = paths.Sum(q => q.far), looped = 0f;
        for (int cut = 0; cut < paths.Count; cut++)
        {
            var reached = new HashSet<int> { paths[cut].a };
            for (bool more = true; more && !reached.Contains(paths[cut].b);)
            {
                more = false;
                for (int k = 0; k < paths.Count; k++)
                    if (k != cut && reached.Contains(paths[k].a) != reached.Contains(paths[k].b)) more = reached.Add(reached.Contains(paths[k].a) ? paths[k].b : paths[k].a);
            }
            if (reached.Contains(paths[cut].b)) looped += paths[cut].far;
        }
        return looped / all;
    }
}
