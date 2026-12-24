using System.Collections.Generic;
using UnityEngine;

// The field plots of a city's hinterland (C95): a patch of plots over each part of its farmland, whole ones and then halves, none over another, a village or land of another use; and by which cells a place on one is found.
internal sealed class HinterlandFields
{
    const float FieldRadius = 110f, FieldCover = 66f;

    readonly IslandShape shape;
    readonly Hinterland h;
    readonly Dictionary<long, List<int>> near = new();

    public HinterlandFields(IslandShape shape, Hinterland h)
    {
        this.shape = shape;
        this.h = h;
    }

    public void Lay()
    {
        h.plots.Clear();
        foreach (var f in Patches())
        {
            float reach = f.radius * 1.35f;
            int rows = Mathf.CeilToInt(reach / f.plotShort);
            for (int row = -rows; row <= rows; row++)
            {
                var first = f.Cell(f.at + Turned(f, new Vector2(0f, (row + 0.5f) * f.plotShort)));
                int columns = Mathf.CeilToInt((reach * 1.3f) / first.width);
                for (int column = -columns; column <= columns; column++)
                {
                    var cell = new FieldPatch.PlotCell(row, column, first.width, first.slant, 0f, 0f);
                    int crop = (int)(float)(Seeded.Grain(f.seed, column * 31 + 7, row) * 1000f);
                    if (Lays(f, cell, 0f, 1f, crop)) continue;
                    Lays(f, cell, 0f, 0.5f, crop);
                    Lays(f, cell, 0.5f, 1f, (crop + 397) % 1000);
                }
            }
        }
        Index();
        if (h.plots.Count > 0) shape.fields.Add(new FieldPatch { at = Vector2.zero, radius = 1e5f, only = h, plotted = true });
    }

    List<FieldPatch> Patches()
    {
        int seed = shape.recipe.seed;
        var patches = new List<FieldPatch>();
        for (int c = 0; c < h.uses.Length; c++)
        {
            if (h.uses[c] != HinterlandUse.Farmland) continue;
            var p = h.At(c % h.cells, c / h.cells);
            if (h.InAVillage(p) || patches.Exists(f => (f.at - p).sqrMagnitude < FieldCover * FieldCover)) continue;
            int k = patches.Count;
            patches.Add(new FieldPatch { at = p, radius = FieldRadius, turn = Seeded.Plan(seed, 1300 + k) * Mathf.PI, seed = seed + 1301 + k * 7919, plotLong = Mathf.Lerp(34f, 64f, Seeded.Plan(seed, 1400 + k)), only = h });
        }
        return patches;
    }

    bool Lays(FieldPatch f, FieldPatch.PlotCell cell, float u0, float u1, int crop)
    {
        var plot = new FieldPlot { a = f.Corner(cell, u0, 0f), b = f.Corner(cell, u1, 0f), c = f.Corner(cell, u1, 1f), d = f.Corner(cell, u0, 1f), crop = crop };
        float i0 = Mathf.Lerp(u0, u1, FieldPatch.CornerIn), i1 = Mathf.Lerp(u0, u1, 1f - FieldPatch.CornerIn), mid = (u0 + u1) * 0.5f;
        if (!f.Inside(f.Corner(cell, mid, 0.5f))) return false;
        foreach (var (u, v) in new[] { (mid, 0.5f), (i0, FieldPatch.CornerIn), (i1, FieldPatch.CornerIn), (i0, 1f - FieldPatch.CornerIn), (i1, 1f - FieldPatch.CornerIn) })
            if (h.UseAt(f.Corner(cell, u, v)) != HinterlandUse.Farmland) return false;
        if (h.InAVillage(plot.a) || h.InAVillage(plot.b) || h.InAVillage(plot.c) || h.InAVillage(plot.d) || Overlaps(plot)) return false;
        h.plots.Add(plot);
        foreach (long key in Keys(plot)) (near.TryGetValue(key, out var l) ? l : near[key] = new List<int>()).Add(h.plots.Count - 1);
        return true;
    }

    static Vector2 Turned(FieldPatch f, Vector2 q)
    {
        float c = Mathf.Cos(f.turn), s = Mathf.Sin(f.turn);
        return new Vector2(q.x * c - q.y * s, q.x * s + q.y * c);
    }

    IEnumerable<long> Keys(FieldPlot p)
    {
        var lo = Vector2.Min(Vector2.Min(p.a, p.b), Vector2.Min(p.c, p.d));
        var hi = Vector2.Max(Vector2.Max(p.a, p.b), Vector2.Max(p.c, p.d));
        for (int j = Mathf.FloorToInt(lo.y / Hinterland.PlotCell); j <= Mathf.FloorToInt(hi.y / Hinterland.PlotCell); j++)
            for (int i = Mathf.FloorToInt(lo.x / Hinterland.PlotCell); i <= Mathf.FloorToInt(hi.x / Hinterland.PlotCell); i++)
                yield return ((long)i << 32) ^ (uint)j;
    }

    bool Overlaps(FieldPlot p)
    {
        var seen = new HashSet<int>();
        foreach (long key in Keys(p))
            if (near.TryGetValue(key, out var l))
                foreach (int k in l)
                    if (seen.Add(k) && FieldPlot.Overlap(p, h.plots[k])) return true;
        return false;
    }

    void Index()
    {
        var (origin, plots, across) = (h.origin, h.plots, Mathf.CeilToInt(h.cells * Hinterland.Step / Hinterland.PlotCell) + 1);
        int n = across * across;
        var lists = new List<int>[n];
        for (int k = 0; k < plots.Count; k++)
        {
            var p = plots[k];
            var lo = Vector2.Min(Vector2.Min(p.a, p.b), Vector2.Min(p.c, p.d)) - origin;
            var hi = Vector2.Max(Vector2.Max(p.a, p.b), Vector2.Max(p.c, p.d)) - origin;
            for (int j = Mathf.Max(0, Mathf.FloorToInt(lo.y / Hinterland.PlotCell)); j <= Mathf.Min(across - 1, Mathf.FloorToInt(hi.y / Hinterland.PlotCell)); j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt(lo.x / Hinterland.PlotCell)); i <= Mathf.Min(across - 1, Mathf.FloorToInt(hi.x / Hinterland.PlotCell)); i++)
                    (lists[j * across + i] ??= new List<int>()).Add(k);
        }
        var start = new int[n + 1];
        var all = new List<int>();
        for (int c = 0; c < n; c++)
        {
            start[c] = all.Count;
            if (lists[c] != null) all.AddRange(lists[c]);
        }
        start[n] = all.Count;
        h.plotOrigin = origin;
        h.plotAcross = across;
        h.plotStart = start;
        h.plotIndex = all.ToArray();
    }
}
