// Places by their level, the lowest taken first and of two alike the one with the lower number (#1660): how water would fill a pit, for the scree that fills it instead.
using System.Collections.Generic;

public sealed class SortedLevels
{
    readonly List<(float level, int at)> all = new();

    public void Add(float level, int at)
    {
        all.Add((level, at));
        int k = all.Count - 1;
        while (k > 0 && Before(k, (k - 1) / 2))
        {
            Swap(k, (k - 1) / 2);
            k = (k - 1) / 2;
        }
    }

    public bool Take(out float level, out int at)
    {
        (level, at) = all.Count > 0 ? all[0] : default;
        if (all.Count == 0) return false;
        all[0] = all[all.Count - 1];
        all.RemoveAt(all.Count - 1);
        for (int k = 0; ;)
        {
            int least = k, l = 2 * k + 1;
            if (l < all.Count && Before(l, least)) least = l;
            if (l + 1 < all.Count && Before(l + 1, least)) least = l + 1;
            if (least == k) return true;
            Swap(k, least);
            k = least;
        }
    }

    bool Before(int a, int b) => all[a].level < all[b].level || (all[a].level == all[b].level && all[a].at < all[b].at);

    void Swap(int a, int b) => (all[a], all[b]) = (all[b], all[a]);
}
