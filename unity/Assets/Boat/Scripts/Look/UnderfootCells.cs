using System;
using System.Collections.Generic;
using UnityEngine;

// A mesh of ground whose triangles lie cell by cell (#1709, UnderfootNear): each Wide metres square, in the order of a curve that goes from cell to cell beside it (Hilbert's), so the few cells near the eye are one or two runs of its triangles and the near material is given to those runs alone, with nothing of the mesh written again. Where they are more runs than Most, the shortest gaps between them count as near too: such a cell shows the same picture and only costs a little. The triangles where nothing can lie (bare, UnderfootBare) are in no cell: they stand last, all together, and are never near.
public sealed class UnderfootCells
{
    public const float Wide = 32f;
    public const int Most = 2;

    public struct Run
    {
        public int first, count;
        public bool near;
    }

    readonly Vector3[] lo, hi;
    readonly int[] first;
    readonly int end;
    readonly bool[] near;
    readonly List<Run> runs = new();

    public int Count => lo.Length;
    public IReadOnlyList<Run> Runs => runs;
    public bool AnyNear => runs.Count > 1 || runs.Count == 1 && runs[0].near;

    UnderfootCells(Vector3[] lo, Vector3[] hi, int[] first, int end)
    {
        (this.lo, this.hi, this.first, this.end) = (lo, hi, first, end);
        near = new bool[lo.Length];
        Write();
    }

    public static UnderfootCells Sort(IReadOnlyList<Vector3> at, int[] tris, Func<int, int, int, bool> bare = null)
    {
        int count = Apart(tris, bare) / 3;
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
        var start = new int[side * side + 1];
        for (int t = 0; t < count; t++)
        {
            key[t] = Along(side, cell[t].x - x0, cell[t].z - z0);
            start[key[t] + 1] = start[key[t] + 1] + 1;
        }
        for (int k = 0; k < side * side; k++) start[k + 1] += start[k];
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
        for (int k = 0; k < count; k++)
        {
            if (k == 0 || key[order[k]] != key[order[k - 1]])
            {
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
        first.Add(3 * count);
        return new UnderfootCells(lo.ToArray(), hi.ToArray(), first.ToArray(), tris.Length);
    }

    static int Apart(int[] tris, Func<int, int, int, bool> bare)
    {
        if (bare == null) return tris.Length;
        var last = new List<int>();
        int kept = 0;
        for (int t = 0; t + 2 < tris.Length; t += 3)
        {
            var (a, b, c) = (tris[t], tris[t + 1], tris[t + 2]);
            if (bare(a, b, c))
            {
                last.Add(a);
                last.Add(b);
                last.Add(c);
                continue;
            }
            (tris[kept], tris[kept + 1], tris[kept + 2]) = (a, b, c);
            kept += 3;
        }
        for (int k = 0; k < last.Count; k++) tris[kept + k] = last[k];
        return kept;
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

    public bool Look(Vector3 eye, bool shows)
    {
        bool changed = false;
        for (int k = 0; k < near.Length; k++)
        {
            bool now = shows && UnderfootNear.At(UnderfootNear.Away(eye, lo[k], hi[k]), near[k]);
            changed |= now != near[k];
            near[k] = now;
        }
        if (changed) Write();
        return changed;
    }

    void Write()
    {
        runs.Clear();
        Near();
        int cells = first[near.Length];
        if (cells == end) return;
        if (runs.Count > 0 && !runs[runs.Count - 1].near) runs[runs.Count - 1] = new Run { first = runs[runs.Count - 1].first, count = end - runs[runs.Count - 1].first };
        else runs.Add(new Run { first = cells, count = end - cells });
    }

    void Near()
    {
        for (int k = 0; k < near.Length; k++)
            if (runs.Count > 0 && runs[runs.Count - 1].near == near[k]) runs[runs.Count - 1] = new Run { first = runs[runs.Count - 1].first, count = first[k + 1] - runs[runs.Count - 1].first, near = near[k] };
            else runs.Add(new Run { first = first[k], count = first[k + 1] - first[k], near = near[k] });
        while (true)
        {
            int nears = 0, gap = -1;
            for (int r = 0; r < runs.Count; r++)
                if (runs[r].near) nears++;
                else if (r > 0 && r + 1 < runs.Count && (gap < 0 || runs[r].count < runs[gap].count)) gap = r;
            if (nears <= Most) return;
            runs[gap - 1] = new Run { first = runs[gap - 1].first, count = runs[gap + 1].first + runs[gap + 1].count - runs[gap - 1].first, near = true };
            runs.RemoveRange(gap, 2);
        }
    }
}
