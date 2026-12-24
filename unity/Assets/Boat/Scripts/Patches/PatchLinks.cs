using System.Collections.Generic;
using UnityEngine;

// Which patches touch which (D38): each pair linked once, told by the skins or by how near they lie (Within), then laid out as each patch's neighbours in one run, in the order they were linked, for the step to walk.
sealed class PatchLinks
{
    readonly List<(int from, int to)> pending = new();
    readonly HashSet<long> linked = new();

    public bool Add(int a, int b)
    {
        if (a < 0 || b < 0 || a == b) return false;
        long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
        if (!linked.Add(key)) return false;
        pending.Add((a, b));
        pending.Add((b, a));
        return true;
    }

    public int Within(List<Vector3> places, int fromFirst, int fromEnd, int toFirst, int toEnd, float reach)
    {
        var cells = new Dictionary<(int, int, int), List<int>>();
        (int, int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x / reach), Mathf.FloorToInt(p.y / reach), Mathf.FloorToInt(p.z / reach));
        for (int j = toFirst; j < toEnd; j++)
        {
            var k = Cell(places[j]);
            if (!cells.TryGetValue(k, out var list)) cells[k] = list = new List<int>();
            list.Add(j);
        }
        int made = 0;
        for (int i = fromFirst; i < fromEnd; i++)
        {
            var (cx, cy, cz) = Cell(places[i]);
            for (int x = cx - 1; x <= cx + 1; x++)
                for (int y = cy - 1; y <= cy + 1; y++)
                    for (int z = cz - 1; z <= cz + 1; z++)
                        if (cells.TryGetValue((x, y, z), out var list))
                            made += Near(places, i, list, reach * reach);
        }
        return made;
    }

    int Near(List<Vector3> places, int i, List<int> others, float reach2)
    {
        int made = 0;
        foreach (int j in others)
            if ((places[j] - places[i]).sqrMagnitude <= reach2 && Add(i, j)) made++;
        return made;
    }

    public (int[] start, int[] to) Laid(int count)
    {
        var start = new int[count + 1];
        foreach (var l in pending) start[l.from + 1]++;
        for (int i = 0; i < count; i++) start[i + 1] += start[i];
        var to = new int[pending.Count];
        var fill = new int[count];
        foreach (var l in pending) to[start[l.from] + fill[l.from]++] = l.to;
        return (start, to);
    }
}
