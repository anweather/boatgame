using System;
using System.Collections.Generic;
using UnityEngine;

// Farmland laid over an island's gentle ground (D30): round a farmstead or a market town, plots of a few tens of metres, set at a slant to each other and bent a little so no two rows line up, each its own crop (wheat, barley, green crop, ploughed earth, hay, flax), with a hedgerow along every edge. The patch's edge is ragged, and fields stop where the ground grows steep or turns to beach. A patch held to a city's hinterland (only, C96) lays whole plots, its rows straight: a plot is a field only where its middle is inside the patch and its corners and middle all lie on the hinterland's farmland, so its edges are the plot's own straight lines and its hedge runs round all four of them, never the hinterland's 8 m cells; the hinterland keeps the plots its patches so lay, none over another (Hinterland.plots), and one patch stands for them all (plotted). The fields of a city that asked what grew there before it (#1807) are laid whole too, each plot where all of it bears a plough (Squared, whole), with a balk one walks on inside its edge (Balks).
public sealed class FieldPatch
{
    public const float SteepestField = 0.3f, HedgeWidth = 1.4f, CornerIn = 0.04f;

    public Vector2 at;
    public float radius, plotLong = 46f, plotShort = 28f, turn, hole;
    public int seed;
    public Hinterland only;
    public bool plotted;
    public HashSet<long> whole;

    float Ragged(Vector2 p)
    {
        var d = p - at;
        float a = Mathf.Atan2(d.y, d.x);
        return radius * (1f + 0.22f * Mathf.Sin(a * 3f + seed % 7) + 0.12f * Mathf.Sin(a * 7f + seed % 13));
    }

    public bool Inside(Vector2 p)
    {
        float d = (p - at).magnitude;
        float ragged = Ragged(p);
        return d < ragged && d > hole * ragged / radius;
    }

    public bool Holds(Vector2 p)
    {
        if ((p - at).sqrMagnitude > radius * radius * 1.8f) return false;
        if (whole != null) return Laid(Cell(p));
        if (only != null) return plotted ? only.PlotAt(p) >= 0 : Whole(Cell(p));
        return Inside(p);
    }

    public readonly struct PlotCell
    {
        public readonly int row, column;
        public readonly float width, slant, fx, fy;

        public PlotCell(int row, int column, float width, float slant, float fx, float fy)
        {
            this.row = row;
            this.column = column;
            this.width = width;
            this.slant = slant;
            this.fx = fx;
            this.fy = fy;
        }
    }

    public PlotCell Cell(Vector2 p)
    {
        var d = p - at;
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        var q = new Vector2(d.x * c + d.y * s, -d.x * s + d.y * c);
        int row = Mathf.FloorToInt(q.y / plotShort);
        float slant = (Seeded.Grain(seed, row, 3) - 0.5f) * 0.5f;
        float along = q.x + q.y * slant + (only != null || whole != null ? 0f : Mathf.Sin(q.y * 0.03f + row) * 6f);
        float width = plotLong * (0.7f + 0.6f * Seeded.Grain(seed, row, 5));
        int column = Mathf.FloorToInt(along / width);
        return new PlotCell(row, column, width, slant, along / width - column, q.y / plotShort - row);
    }

    public Vector2 Corner(PlotCell cell, float u, float v)
    {
        float qy = (cell.row + v) * plotShort, qx = (cell.column + u) * cell.width - qy * cell.slant;
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        return at + new Vector2(qx * c - qy * s, qx * s + qy * c);
    }

    static long Key(int row, int column) => ((long)row << 32) ^ (uint)column;

    bool Laid(PlotCell cell) => whole.Contains(Key(cell.row, cell.column));

    public FieldPatch Squared(Func<Vector2, bool> bears)
    {
        whole = new HashSet<long>();
        int rows = Mathf.CeilToInt(radius * 1.35f / plotShort);
        var found = new HashSet<long>();
        for (int row = -rows; row < rows; row++)
        {
            var first = RowOf(row);
            int columns = Mathf.CeilToInt(radius * 1.35f / first.width) + 1;
            for (int column = -columns; column < columns; column++)
                if (Bears(new PlotCell(row, column, first.width, first.slant, 0f, 0f), bears)) found.Add(Key(row, column));
        }
        whole = found;
        return this;
    }

    PlotCell RowOf(int row) => Cell(at + new Vector2(-Mathf.Sin(turn), Mathf.Cos(turn)) * ((row + 0.5f) * plotShort));

    bool Bears(PlotCell cell, Func<Vector2, bool> bears)
    {
        if (!Inside(Corner(cell, 0.5f, 0.5f))) return false;
        for (int k = 0; k < 25; k++)
            if (!bears(Corner(cell, k % 5 * 0.25f, k / 5 * 0.25f))) return false;
        return true;
    }

    public IEnumerable<List<Vector2>> Balks(float inside)
    {
        foreach (long key in whole)
        {
            int row = (int)(key >> 32), column = (int)(key & uint.MaxValue);
            var first = RowOf(row);
            var cell = new PlotCell(row, column, first.width, first.slant, 0f, 0f);
            float u = inside / cell.width, v = inside / plotShort;
            yield return new List<Vector2> { Corner(cell, u, v), Corner(cell, 0.5f, v), Corner(cell, 1f - u, v), Corner(cell, 1f - u, 0.5f), Corner(cell, 1f - u, 1f - v), Corner(cell, 0.5f, 1f - v), Corner(cell, u, 1f - v), Corner(cell, u, 0.5f), Corner(cell, u, v) };
        }
    }

    public bool Whole(PlotCell cell)
    {
        if (!Inside(Corner(cell, 0.5f, 0.5f))) return false;
        foreach (var (u, v) in new[] { (0.5f, 0.5f), (CornerIn, CornerIn), (1f - CornerIn, CornerIn), (CornerIn, 1f - CornerIn), (1f - CornerIn, 1f - CornerIn) })
            if (only.UseAt(Corner(cell, u, v)) != HinterlandUse.Farmland) return false;
        return true;
    }

    public bool Plot(Vector2 p, out int crop, out bool hedge)
    {
        crop = 0;
        hedge = false;
        if (plotted)
        {
            int k = only.PlotAt(p);
            if (k < 0) return false;
            hedge = only.plots[k].Edge(p) < HedgeWidth * 0.5f;
            crop = only.plots[k].crop;
            return true;
        }
        if (!Holds(p)) return false;
        var cell = Cell(p);
        float wx = cell.fx * cell.width, wy = cell.fy * plotShort;
        hedge = only != null || whole != null
            ? Mathf.Min(wx, cell.width - wx) < HedgeWidth * 0.5f || Mathf.Min(wy, plotShort - wy) < HedgeWidth * 0.5f
            : wx < HedgeWidth || wy < HedgeWidth;
        crop = (int)(float)(Seeded.Grain(seed, cell.column * 31 + 7, cell.row) * 1000f);
        return true;
    }
}
