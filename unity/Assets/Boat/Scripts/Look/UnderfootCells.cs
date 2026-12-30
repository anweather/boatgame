using System;
using System.Collections.Generic;
using UnityEngine;

// A mesh of ground whose triangles lie cell by cell (#1709, UnderfootNear): each Wide metres square, in the order of a curve that goes from cell to cell beside it (Hilbert's), so the few cells near the eye are one or two runs of its triangles and the near material is given to those runs alone, with nothing of the mesh written again. Where they are more runs than Most, the shortest gaps between them count as near too: such a cell shows the same picture and only costs a little. The triangles where only rain shows anything (UnderfootBare) are in cells of their own behind the others, near only while the ground is wet; those where nothing ever lies are in no cell: they stand last, all together, and are never near. The cells a stream runs through (GravelFine) stand together behind the other cells, and are near from StreamsFurther metres farther off; a run holds either such cells or none.
public sealed class UnderfootCells
{
    public const float Wide = 32f;
    public const int Most = 2;

    public struct Run
    {
        public int first, count;
        public bool near, streams;
    }

    readonly Vector3[] lo, hi;
    readonly int[] first;
    readonly int rain, streams, end;
    readonly bool[] near;
    readonly List<Run> runs = new();

    public int Count => lo.Length;
    public IReadOnlyList<Run> Runs => runs;
    public bool AnyNear => runs.Count > 1 || runs.Count == 1 && runs[0].near;

    UnderfootCells(Vector3[] lo, Vector3[] hi, int[] first, int rain, int streams, int end)
    {
        (this.lo, this.hi, this.first, this.rain, this.streams, this.end) = (lo, hi, first, rain, streams, end);
        near = new bool[lo.Length];
        Write();
    }

    public static UnderfootCells Sort(IReadOnlyList<Vector3> at, int[] tris, Func<int, int, int, UnderfootLies> lies = null, Func<int, int, bool> streamed = null)
    {
        var (something, cells) = Apart(tris, lies);
        int count = cells / 3;
        var cell = new (int x, int z)[count];
        int x0 = int.MaxValue, z0 = int.MaxValue, most = 0;
        for (int t = 0; t < count; t++)
        {
            var middle = (at[tris[3 * t]] + at[tris[3 * t + 1]] + at[tris[3 * t + 2]]) / 3f;
            cell[t] = (Mathf.FloorToInt(middle.x / Wide), Mathf.FloorToInt(middle.z / Wide));
            (x0, z0) = (Math.Min(x0, cell[t].x), Math.Min(z0, cell[t].z));
        }
        foreach (var (x, z) in cell) most = Math.Max(most, Math.Max(x - x0, z - z0));
        int side = 1;
        while (side <= most) side *= 2;
        var key = new int[count];
        var start = new int[3 * side * side + 1];
        for (int t = 0; t < count; t++)
        {
            key[t] = Along(side, cell[t].x - x0, cell[t].z - z0) + (3 * t >= something ? 2 * side * side : streamed != null && streamed(cell[t].x, cell[t].z) ? side * side : 0);
            start[key[t] + 1] = start[key[t] + 1] + 1;
        }
        for (int k = 0; k < 3 * side * side; k++) start[k + 1] += start[k];
        var order = new int[count];
        for (int t = 0; t < count; t++)
        {
            order[start[key[t]]] = t;
            start[key[t]] = start[key[t]] + 1;
        }
        var was = new int[3 * count];
        for (int k = 0; k < 3 * count; k++) was[k] = tris[k];
        var lo = new List<Vector3>();
        var hi = new List<Vector3>();
        var first = new List<int>();
        int wet = -1;
        for (int k = 0; k < count; k++)
        {
            if (k == 0 || key[order[k]] != key[order[k - 1]])
            {
                if (wet < 0 && key[order[k]] >= side * side) wet = first.Count;
                first.Add(3 * k);
                lo.Add(Vector3.one * float.MaxValue);
                hi.Add(Vector3.one * float.MinValue);
            }
            for (int c = 0; c < 3; c++)
            {
                int v = tris[3 * k + c] = was[3 * order[k] + c];
                lo[lo.Count - 1] = Vector3.Min(lo[lo.Count - 1], at[v]);
                hi[hi.Count - 1] = Vector3.Max(hi[hi.Count - 1], at[v]);
            }
        }
        int dry = first.FindIndex(f => f >= something);
        first.Add(3 * count);
        return new UnderfootCells(lo.ToArray(), hi.ToArray(), first.ToArray(), dry < 0 ? lo.Count : dry, wet < 0 ? lo.Count : wet, tris.Length);
    }

    static (int something, int cells) Apart(int[] tris, Func<int, int, int, UnderfootLies> lies)
    {
        if (lies == null) return (tris.Length, tris.Length);
        var rain = new List<int>();
        var nothing = new List<int>();
        int kept = 0;
        for (int t = 0; t + 2 < tris.Length; t += 3)
        {
            var (a, b, c) = (tris[t], tris[t + 1], tris[t + 2]);
            var here = lies(a, b, c);
            if (here == UnderfootLies.Something)
            {
                (tris[kept], tris[kept + 1], tris[kept + 2]) = (a, b, c);
                kept += 3;
                continue;
            }
            var to = here == UnderfootLies.OnlyRain ? rain : nothing;
            to.Add(a);
            to.Add(b);
            to.Add(c);
        }
        for (int k = 0; k < rain.Count; k++) tris[kept + k] = rain[k];
        for (int k = 0; k < nothing.Count; k++) tris[kept + rain.Count + k] = nothing[k];
        return (kept, kept + rain.Count);
    }

    public static int Along(int side, int x, int z)
    {
        int d = 0;
        for (int s = side / 2; s > 0; s /= 2)
        {
            int rx = (x & s) > 0 ? 1 : 0, rz = (z & s) > 0 ? 1 : 0;
            d += s * s * (3 * rx ^ rz);
            if (rz != 0) continue;
            if (rx == 1) (x, z) = (side - 1 - x, side - 1 - z);
            (x, z) = (z, x);
        }
        return d;
    }

    bool Streamed(int k) => k >= streams && k < rain;

    public bool Look(Vector3 eye, bool shows, bool wet = false, float further = 0f)
    {
        bool changed = false;
        for (int k = 0; k < near.Length; k++)
        {
            bool now = shows && (wet || k < rain) && UnderfootNear.At(UnderfootNear.Away(eye, lo[k], hi[k]), near[k], Mathf.Max(further, Streamed(k) ? UnderfootNear.StreamsFurther : 0f));
            changed |= now != near[k];
            near[k] = now;
        }
        if (changed) Write();
        return changed;
    }

    void Write()
    {
        runs.Clear();
        bool any = streams < rain;
        Near(0, any ? streams : near.Length);
        if (any)
        {
            Near(streams, rain);
            Near(rain, near.Length);
        }
        int cells = first[near.Length];
        if (cells == end) return;
        if (runs.Count > 0 && !runs[runs.Count - 1].near) runs[runs.Count - 1] = Longer(runs[runs.Count - 1], end);
        else runs.Add(new Run { first = cells, count = end - cells });
    }

    void Near(int from, int to)
    {
        int began = runs.Count;
        for (int k = from; k < to; k++)
            if (Goes(k, began)) runs[runs.Count - 1] = Longer(runs[runs.Count - 1], first[k + 1]);
            else runs.Add(new Run { first = first[k], count = first[k + 1] - first[k], near = near[k], streams = Streamed(k) });
        while (true)
        {
            int nears = 0, gap = -1;
            for (int r = began; r < runs.Count; r++)
                if (runs[r].near) nears++;
                else if (r > began && r + 1 < runs.Count && (gap < 0 || runs[r].count < runs[gap].count)) gap = r;
            if (nears <= Most) return;
            runs[gap - 1] = Longer(runs[gap - 1], runs[gap + 1].first + runs[gap + 1].count);
            runs.RemoveRange(gap, 2);
        }
    }

    bool Goes(int k, int began)
    {
        if (runs.Count == 0) return false;
        var last = runs[runs.Count - 1];
        return last.near == near[k] && (runs.Count > began || !near[k]);
    }

    static Run Longer(Run run, int to)
    {
        run.count = to - run.first;
        return run;
    }
}
