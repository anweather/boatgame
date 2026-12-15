// A made island's hill lakes (#1119): from the flood's filled heights, a hollow deeper than LakeDeep and wider than LakeLeast is a lake, flat at its spill level, its outlet the cell the flood left it by; smaller hollows are ground filled to their lip.
using System.Collections.Generic;
using UnityEngine;

public sealed class Lake
{
    public readonly List<int> cells = new();
    public float surface, deepest, area;
    public int outlet = -1, spill = -1;
}

public static class Lakes
{
    public const float LakeDeep = 1f, LakeLeast = 2000f, Wet = 0.01f;

    public static List<Lake> Of(Flood f, out int hollows)
    {
        int n = f.w * f.h;
        var seen = new bool[n];
        var lakes = new List<Lake>();
        hollows = 0;
        var rank = new int[n];
        for (int k = 0; k < f.order.Count; k++) rank[f.order[k]] = k;
        for (int c = 0; c < n; c++)
        {
            if (seen[c] || f.ground[c] <= 0f || f.filled[c] - f.ground[c] <= Wet) continue;
            var lake = new Lake();
            var stack = new Stack<int>();
            stack.Push(c);
            seen[c] = true;
            while (stack.Count > 0)
            {
                int at = stack.Pop();
                lake.cells.Add(at);
                lake.deepest = Mathf.Max(lake.deepest, f.filled[at] - f.ground[at]);
                lake.surface = Mathf.Max(lake.surface, f.filled[at]);
                if (lake.outlet < 0 || rank[at] < rank[lake.outlet]) lake.outlet = at;
                int x = at % f.w, y = at / f.w;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int ox = x + dx, oy = y + dy;
                        if (ox < 0 || oy < 0 || ox >= f.w || oy >= f.h) continue;
                        int o = oy * f.w + ox;
                        if (seen[o] || f.ground[o] <= 0f || f.filled[o] - f.ground[o] <= Wet) continue;
                        seen[o] = true;
                        stack.Push(o);
                    }
            }
            hollows++;
            lake.area = lake.cells.Count * f.cell * f.cell;
            lake.spill = f.flow[lake.outlet];
            if (lake.deepest > LakeDeep && lake.area > LakeLeast) lakes.Add(lake);
        }
        return lakes;
    }
}
