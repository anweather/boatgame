// How the skin of an island's broken cliffs fills the squares left out of the ground's grid, to their very edge (451). A cell is made wherever one of its faces can lie over such a square, and a face that lies over none is left away; where the skin is the old ground still, the points along the hole's edge are put on that edge, at the grid's own corners where there is one (by cells no wider than the grid's squares, and only so far as leaves the skin's chunks meeting), two cells put on one place sharing one point and a face with three points in a row kept though it has no width, for an edge left open there would be hung with a curtain, so the skin and the grid's ground share one line and nothing dark shows between them. A piece of skin that lies wholly inside its chunk is a stone in the air, and let go, only if no face beside it was left away for lying past the hole: one that ends there is ground, all of a small island's cliff at times.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class BrokenSkin
{
    readonly List<bool> rims = new(), farther = new();
    readonly List<int> leftOff = new();

    readonly Dictionary<Vector3, int> rimAt = new();

    readonly List<byte> borders = new();

    public const byte OnTheRimOf = 8;

    public Dictionary<Vector3, byte> Borders()
    {
        var all = new Dictionary<Vector3, byte>();
        for (int k = 0; k < at.Count; k++)
            if (borders[k] != 0) all[at[k]] = (byte)(all.GetValueOrDefault(at[k]) | borders[k]);
        return all;
    }

    int Point(Vector3 p, byte border, bool rim, bool far)
    {
        bool side = border != 0;
        if (rim && rimAt.TryGetValue(p, out int had))
        {
            sides[had] |= side;
            borders[had] |= border;
            farther[had] &= far;
            return had;
        }
        if (rim) rimAt[p] = at.Count;
        sides.Add(side);
        borders.Add((byte)(border | (rim ? OnTheRimOf : 0)));
        rims.Add(rim);
        farther.Add(far);
        at.Add(p);
        return at.Count - 1;
    }

    bool BesideTheHole(int a, int b, int c, int d)
    {
        if (!farther[a] && !farther[b] && !farther[c] && !farther[d]) return false;
        Vector3 lo = Vector3.Min(Vector3.Min(at[a], at[b]), Vector3.Min(at[c], at[d])), hi = Vector3.Max(Vector3.Max(at[a], at[b]), Vector3.Max(at[c], at[d]));
        return !of.HoleWithin(lo.x, lo.z, hi.x, hi.z);
    }

    List<bool> Fixed()
    {
        for (int k = 0; k < sides.Count; k++) rims[k] |= sides[k];
        return rims;
    }

    void LeaveOff(int a, int b, int c, int d)
    {
        foreach (int k in stackalloc[] { a, b, c, d })
            if (k >= 0) leftOff.Add(k);
    }

    void LetGo()
    {
        int n = at.Count;
        var up = new int[n];
        for (int k = 0; k < n; k++) up[k] = k;
        int Root(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        for (int k = 0; k < tris.Count; k += 3)
        {
            int a = Root(tris[k]);
            up[Root(tris[k + 1])] = a;
            up[Root(tris[k + 2])] = a;
        }
        var held = new bool[n];
        bool all = true;
        for (int k = 0; k < n; k++) held[Root(k)] |= sides[k];
        for (int k = 0; k < tris.Count && all; k += 3) all = held[Root(tris[k])];
        if (all) return;
        foreach (int k in leftOff) held[Root(k)] = true;
        int kept = 0;
        for (int f = 0; f < faces.Count; f++)
        {
            if (!held[Root(tris[3 * f])]) continue;
            for (int c = 0; c < 3; c++) tris[3 * kept + c] = tris[3 * f + c];
            faces[kept++] = faces[f];
        }
        tris.RemoveRange(3 * kept, tris.Count - 3 * kept);
        faces.RemoveRange(kept, faces.Count - kept);
    }

    const float AsDrawn = 0.12f, MostMoved = 0.6f, WholeCell = 1.1f, LowStep = 0.55f;

    bool OldGround(Span<Vector3> hits, int count)
    {
        float off = Mathf.Max((AsDrawn + cell / 16f) * 1.5f, of.shut ? LowStep : 0f);
        for (int k = 0; k < count; k++)
            if (Mathf.Abs(hits[k].y - of.Drawn(hits[k].x, hits[k].z)) > off) return false;
        return true;
    }

    Vector3 OnTheRim(Span<Vector3> hits, int count, Vector3 corner, Vector3 met, out bool rim)
    {
        rim = false;
        if (cell > of.step * WholeCell || !OldGround(hits, count)) return met;
        var to = met;
        bool edge = Edge(corner, ref to);
        if (!edge && !BesideTheEdge(met)) return met;
        to.y = of.Drawn(to.x, to.z);
        if (Mathf.Abs(to.y - met.y) > Mathf.Max(MostMoved * cell, of.shut ? LowStep : 0f)) return met;
        rim = true;
        return to;
    }

    bool BesideTheEdge(Vector3 p) => of.InHole(p.x, p.z) && !(of.InHole(p.x - cell, p.z) && of.InHole(p.x + cell, p.z) && of.InHole(p.x, p.z - cell) && of.InHole(p.x, p.z + cell));

    bool Edge(Vector3 corner, ref Vector3 met)
    {
        bool acrossX = Line(corner.x, out int i), acrossZ = Line(corner.z, out int j);
        if (!acrossX && !acrossZ) return false;
        float x = acrossX ? i * of.step - of.half : met.x, z = acrossZ ? j * of.step - of.half : met.z, by = 0.25f * of.step;
        bool first = of.InHole(x - by, z - by);
        if (first == of.InHole(x + by, z - by) && first == of.InHole(x - by, z + by) && first == of.InHole(x + by, z + by)) return false;
        met = new Vector3(x, met.y, z);
        return true;
    }

    bool Line(float from, out int line)
    {
        line = Mathf.CeilToInt((from + of.half) / of.step);
        return line * of.step - of.half < from + cell;
    }
}
