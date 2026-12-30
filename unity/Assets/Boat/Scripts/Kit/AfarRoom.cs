using System;
using System.Collections.Generic;
using UnityEngine;

// The room one worker finds and paints far-off shapes in (AfarFitted, AfarSketch), used again for the next building: the corners and triangles of the shape being tried, what every shape kept so far covers, one after another in one array, and the looks at the building (AfarLooks). Made anew for each, they kept the workers and the game's own thread waiting on the collector's one lock while a city's shapes were found.
public sealed class AfarRoom
{
    const int MostCorners = 8, Begun = 1 << 14;

    public readonly List<Vector3> at = new();
    public readonly List<int> triangles = new();
    public readonly Vector3[] face = new Vector3[MostCorners];
    public uint[] covers = new uint[Begun];
    public readonly AfarProfile.Levels levels = new();
    public readonly AfarLooks looks = new();
    int used;

    public int Triangles => triangles.Count / 3;

    public void Clear()
    {
        used = 0;
        Another();
    }

    public void Another()
    {
        at.Clear();
        triangles.Clear();
    }

    public void Face(int corners)
    {
        int first = at.Count;
        for (int i = 0; i < corners; i++)
            if (AfarShape.Apart(face[i], face[(i + 1) % corners])) at.Add(face[i]);
        int kept = at.Count - first;
        if (kept < 3)
        {
            at.RemoveRange(first, kept);
            return;
        }
        for (int i = 1; i + 1 < kept; i++)
        {
            triangles.Add(first);
            triangles.Add(first + i);
            triangles.Add(first + i + 1);
        }
    }

    public void Take(AfarSolid solid)
    {
        Another();
        foreach (var p in solid.at) at.Add(p);
        foreach (int t in solid.triangles) triangles.Add(t);
    }

    public int Keep(uint[] from, int first, int count)
    {
        if (used + count > covers.Length) Array.Resize(ref covers, Math.Max(covers.Length * 2, used + count));
        Array.Copy(from, first, covers, used, count);
        used += count;
        return used - count;
    }
}
