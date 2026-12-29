using System;
using System.Collections.Generic;
using UnityEngine;

// The room one worker finds and paints far-off shapes in (AfarFitted, AfarSketch), used again for the next building (Begin): the corners and triangles of the shape being tried, what every shape kept so far covers, one after another in one array, the looks at the building and what is told of each dot. Made anew for each, they kept the workers and the game's own thread waiting on the collector's one lock while a city's shapes were found.
public sealed class AfarRoom
{
    const int MostCorners = 8, Begun = 1 << 14;

    public readonly List<Vector3> at = new();
    public readonly List<int> triangles = new();
    public readonly Vector3[] face = new Vector3[MostCorners];
    public uint[] covers = new uint[Begun];
    public readonly AfarProfile.Levels levels = new();
    readonly List<(int[] hit, float[] deep)> looks = new();
    readonly List<AfarTold> told = new();
    int used, looked, tellings;

    public int Triangles => triangles.Count / 3;

    public void Begin()
    {
        looked = 0;
        tellings = 0;
    }

    public void Clear()
    {
        used = 0;
        Another();
    }

    public (int[] hit, float[] deep) Look(int dots)
    {
        if (looked == looks.Count) looks.Add(default);
        if (looks[looked].hit is not { } had || had.Length < dots) looks[looked] = (new int[dots], new float[dots]);
        return looks[looked++];
    }

    public AfarTold Told()
    {
        if (tellings == told.Count) told.Add(new AfarTold(AfarLight.Suns));
        else told[tellings].Forget();
        return told[tellings++];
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
