// How the skin of an island's broken cliffs fills the squares left out of the ground's grid, to their very edge (451). A cell is made wherever one of its faces can lie over such a square, and a face that lies over none is left away; where the skin is the old ground still, the points along the hole's edge are put on that edge, at the grid's own corners where there is one, so the skin and the grid's ground share one line and nothing dark shows between them. A piece of skin that lies wholly inside its chunk is a stone in the air, and let go, only if it is closed all round: one with an open edge is ground, all of a small island's cliff at times.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class BrokenSkin
{
    readonly List<bool> rims = new(), farther = new();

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

    List<int> OpenEdges(Func<int, bool> asked)
    {
        var open = new HashSet<(int, int)>();
        for (int k = 0; k < tris.Count; k++)
        {
            int a = tris[k], b = tris[k - k % 3 + (k + 1) % 3];
            if (asked(a) && !open.Remove((b, a))) open.Add((a, b));
        }
        var ends = new List<int>();
        foreach (var (a, _) in open) ends.Add(a);
        return ends;
    }

    const float AsDrawn = 0.12f;

    bool OldGround(Span<Vector3> hits, int count)
    {
        float off = (AsDrawn + cell / 16f) * 1.5f;
        for (int k = 0; k < count; k++)
            if (Mathf.Abs(hits[k].y - of.Drawn(hits[k].x, hits[k].z)) > off) return false;
        return true;
    }

    Vector3 OnTheRim(Span<Vector3> hits, int count, Vector3 corner, Vector3 met, out bool rim)
    {
        rim = false;
        if (!Edge(corner, ref met) || !OldGround(hits, count)) return met;
        float up = of.Drawn(met.x, met.z);
        if (up < corner.y - 0.5f * cell || up > corner.y + 1.5f * cell) return met;
        rim = true;
        met.y = up;
        return met;
    }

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
