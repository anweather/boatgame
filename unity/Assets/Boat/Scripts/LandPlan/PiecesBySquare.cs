using System.Collections.Generic;
using UnityEngine;

// An island's trunks in the order of the squares they stand in (#1727), so those round a walker are found without looking at the rest: Of names a square's run in the list, which stays the one list everybody else reads.
public sealed class PiecesBySquare
{
    readonly List<PlantedPiece> all;
    readonly float wide;
    readonly Dictionary<(int x, int z), (int from, int count)> runs = new();

    public PiecesBySquare(List<PlantedPiece> all, float wide)
    {
        this.all = all;
        this.wide = wide;
        all.Sort(InOrder);
        for (int k = 0; k < all.Count; k++)
        {
            var at = Of(all[k]);
            runs[at] = runs.TryGetValue(at, out var run) ? (run.from, run.count + 1) : (k, 1);
        }
    }

    (int x, int z) Of(PlantedPiece p) => (Mathf.FloorToInt(p.at.x / wide), Mathf.FloorToInt(p.at.z / wide));

    int InOrder(PlantedPiece a, PlantedPiece b)
    {
        var (p, q) = (Of(a), Of(b));
        if (p.z != q.z) return p.z < q.z ? -1 : 1;
        if (p.x != q.x) return p.x < q.x ? -1 : 1;
        if (a.at.z != b.at.z) return a.at.z < b.at.z ? -1 : 1;
        if (a.at.x != b.at.x) return a.at.x < b.at.x ? -1 : 1;
        return a.at.y == b.at.y ? 0 : a.at.y < b.at.y ? -1 : 1;
    }

    public List<PlantedPiece> In(int x, int z)
    {
        if (!runs.TryGetValue((x, z), out var run)) return null;
        var found = new List<PlantedPiece>(run.count);
        for (int k = run.from; k < run.from + run.count; k++) found.Add(all[k]);
        return found;
    }
}
