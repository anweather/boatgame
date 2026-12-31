using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The village's meshes boxed by its squares (SquaresBoxed): a mesh is out of the picture only when none of its triangles is in it, and one lying all round the eye is out when all of it lies behind.
public class SquaresBoxedTests
{
    static (Vector3[] at, int[] tris) Houses(params Vector3[] places)
    {
        List<Vector3> at = new();
        List<int> tris = new();
        foreach (var p in places)
        {
            at.AddRange(new[] { p, p + Vector3.up * 3f, p + Vector3.right * 2f });
            foreach (int k in new[] { 3, 2, 1 }) tris.Add(at.Count - k);
        }
        return (at.ToArray(), tris.ToArray());
    }

    static BoxesSeen Ahead(Vector3 eye, Vector3 way, float half)
    {
        var by = new BoxesSeen();
        Vector3 side = Vector3.Cross(Vector3.up, way).normalized, up = Vector3.Cross(way, side);
        float sin = Mathf.Sin(half * Mathf.Deg2Rad), cos = Mathf.Cos(half * Mathf.Deg2Rad);
        var inward = new[] { way, way * sin + side * cos, way * sin - side * cos, way * sin + up * cos, way * sin - up * cos, way };
        for (int k = 0; k < 6; k++) by.Plane(k, inward[k], -Vector3.Dot(inward[k], eye));
        return by;
    }

    [Test]
    public void AMeshRoundTheEyeIsOutWhenAllOfItIsBehind()
    {
        var boxed = new SquaresBoxed(new[] { Houses(new Vector3(-40f, 0f, -10f), new Vector3(40f, 0f, -30f)), Houses(new Vector3(-40f, 0f, -30f), new Vector3(0f, 0f, 30f)) }, Vector3.zero);
        var seen = new (int from, int count)[2];
        var eye = new Vector3(0f, 1.6f, 0f);
        boxed.Look(Ahead(eye, Vector3.forward, 30f), eye, seen);
        Assert.That(System.Array.ConvertAll(seen, s => s.count > 0), Is.EqualTo(new[] { false, true }));
        boxed.Look(Ahead(eye, Vector3.back, 60f), eye, seen);
        Assert.That(System.Array.ConvertAll(seen, s => s.count > 0), Is.EqualTo(new[] { true, true }));
        boxed.Look(Ahead(eye, new Vector3(0f, -0.9f, 0.3f).normalized, 30f), eye, seen);
        Assert.That(System.Array.ConvertAll(seen, s => s.count > 0), Is.EqualTo(new[] { false, false }));
    }

    [Test]
    public void NoCornerInThePictureIsEverLeftOut()
    {
        var places = new List<Vector3>();
        for (int k = 0; k < 60; k++) places.Add(new Vector3((k * 37) % 101 - 50, k % 7, (k * 53) % 97 - 48));
        var meshes = new List<(Vector3[] at, int[] tris)>();
        for (int k = 0; k < 60; k += 3) meshes.Add(Houses(places[k], places[k + 1], places[k + 2]));
        var boxed = new SquaresBoxed(meshes, Vector3.zero);
        var seen = new (int from, int count)[meshes.Count];
        int left = 0, part = 0;
        for (int turn = 0; turn < 360; turn += 10)
        {
            var eye = new Vector3(3f, 2f, -4f);
            var way = Quaternion.Euler(turn % 50, turn, 0f) * Vector3.forward;
            boxed.Look(Ahead(eye, way, 30f), eye, seen);
            for (int m = 0; m < meshes.Count; m++)
            {
                var handed = new HashSet<int>(new System.ArraySegment<int>(boxed.Ring(m), seen[m].from, seen[m].count));
                for (int v = 0; v < meshes[m].at.Length; v++)
                    if (InCone(meshes[m].at[v] - eye, way)) Assert.That(handed, Does.Contain(v), $"mesh {m} at {turn}");
                if (seen[m].count == 0) left++;
                if (seen[m].count is 3 or 6) part++;
            }
        }
        Assert.That(left, Is.GreaterThan(100));
        Assert.That(part, Is.GreaterThan(100), "of a mesh partly seen only a part is handed over");
    }

    static bool InCone(Vector3 to, Vector3 way) => Vector3.Dot(to.normalized, way) > Mathf.Cos(30f * Mathf.Deg2Rad);

    [Test]
    public void AMeshWithNothingInItIsNeverInThePicture()
    {
        var boxed = new SquaresBoxed(new[] { (new Vector3[0], new int[0]) }, Vector3.zero);
        var seen = new[] { (from: 0, count: 3) };
        boxed.Look(Ahead(Vector3.zero, Vector3.forward, 30f), Vector3.zero, seen);
        Assert.That(seen[0].count, Is.Zero);
    }

    [Test]
    public void WhatIsSeenAcrossTheRingsEndIsOneStretch()
    {
        var places = new List<Vector3>();
        for (int k = 0; k < 24; k++) places.Add(new Vector3(40f * Mathf.Cos(k * Mathf.PI / 12f), 0f, 40f * Mathf.Sin(k * Mathf.PI / 12f)));
        var boxed = new SquaresBoxed(new[] { Houses(places.ToArray()) }, Vector3.zero);
        var seen = new (int from, int count)[1];
        var eye = new Vector3(0f, 1.6f, 0f);
        for (int turn = 0; turn < 360; turn += 5)
        {
            boxed.Look(Ahead(eye, Quaternion.Euler(0f, turn, 0f) * Vector3.forward, 30f), eye, seen);
            Assert.That(seen[0].count, Is.InRange(9, 27), $"{turn}: a sixth of the ring and a little");
            Assert.That(seen[0].from + seen[0].count, Is.LessThanOrEqualTo(boxed.Ring(0).Length));
        }
    }
}
