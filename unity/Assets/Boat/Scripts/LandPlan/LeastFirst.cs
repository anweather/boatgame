// Numbers handed back the cheapest first: a heap, for searches over the ground (Unity's own C# has none).
using System.Collections.Generic;

public sealed class LeastFirst
{
    readonly List<(float cost, int what)> all = new();

    public void Add(float cost, int what)
    {
        int at = all.Count;
        all.Add((cost, what));
        while (at > 0 && all[(at - 1) / 2].cost > cost)
        {
            all[at] = all[(at - 1) / 2];
            at = (at - 1) / 2;
        }
        all[at] = (cost, what);
    }

    public bool Take(out float cost, out int what)
    {
        (cost, what) = (0f, 0);
        if (all.Count == 0) return false;
        (cost, what) = all[0];
        var last = all[all.Count - 1];
        all.RemoveAt(all.Count - 1);
        if (all.Count == 0) return true;
        int at = 0;
        while (2 * at + 1 < all.Count)
        {
            int next = 2 * at + 1;
            if (next + 1 < all.Count && all[next + 1].cost < all[next].cost) next++;
            if (all[next].cost >= last.cost) break;
            all[at] = all[next];
            at = next;
        }
        all[at] = last;
        return true;
    }
}
