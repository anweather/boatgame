// How much of a merged village a picture is handed when each of its meshes gives only the stretch of its list with something in the picture (602, SquaresBoxed): `where <seed> --in-runs`.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class RunsSaid
{
    public static void Said(List<Batch> meshes, Vector3 middle, Vector3 eye, Vector3 way)
    {
        var boxed = new SquaresBoxed(meshes.Select(m => (m.corners.ToArray(), m.tris.ToArray())).ToList(), middle);
        var by = new BoxesSeen();
        Vector3 ahead = way.normalized, right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        float high = Mathf.Tan(30f * Mathf.Deg2Rad), wide = high * 16f / 9f;
        var planes = new[] { ahead, ahead * wide + right, ahead * wide - right, ahead * high + up, ahead * high - up, ahead };
        for (int k = 0; k < planes.Length; k++) by.Plane(k, planes[k].normalized, -Vector3.Dot(planes[k].normalized, eye));
        var seen = new (int from, int count)[meshes.Count];
        var clock = System.Diagnostics.Stopwatch.StartNew();
        for (int k = 0; k < 100; k++) boxed.Look(by, eye, seen);
        Console.WriteLine($"in the picture {seen.Sum(s => (long)s.count) / 3000}k of the village's {meshes.Sum(m => m.Triangles) / 1000}k triangles in {seen.Count(s => s.count > 0)} draws; {boxed.Boxes} boxes looked at in {clock.Elapsed.TotalMilliseconds / 100.0:0.000} ms");
    }
}
