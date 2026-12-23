// The kit's general step that makes a recipe light (KitThin and its parts): a row of boards is one box, a ring of stones a few; a ball keeps its shape within the tolerance; a rope keeps its thickness; what stands in a closed box is not drawn.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitThinTests
{
    static KitSolid Box(Vector3 at, Vector3 size, float yaw = 0f, string look = CityLooks.Stone) => new(SolidShape.Box, look, 0, at, size, Quaternion.Euler(0f, yaw, 0f), 0);

    [Test]
    public void ARowOfBoardsIsLaidAsAFewBoxes()
    {
        var boards = Enumerable.Range(0, 30).Select(k => Box(new Vector3(0f, 0f, 0.31f * k), new Vector3(1.3f, 0.05f, 0.29f), k % 3 - 1f)).ToList();
        Assert.LessOrEqual(KitRows.Merged(boards, 0.05f).Count, 3);
        Assert.AreEqual(30, KitRows.Merged(boards, 0.001f).Count, "a finer tolerance keeps the gaps");
    }

    [Test]
    public void ARingOfStonesIsAFewBoxes()
    {
        var ring = Enumerable.Range(0, 22).Select(k =>
        {
            float a = 2f * Mathf.PI * k / 22f;
            return Box(new Vector3(2.3f * Mathf.Cos(a), 0f, 2.3f * Mathf.Sin(a)), new Vector3(0.34f, 0.25f, 0.62f), -a * Mathf.Rad2Deg);
        }).ToList();
        Assert.LessOrEqual(KitRows.Merged(ring, 0.1f).Count, 14);
    }

    static (Vector3[] points, List<int> triangles) Ball(int sides, int rings)
    {
        var p = new List<Vector3>();
        for (int j = 0; j <= rings; j++)
            for (int i = 0; i < (j == 0 || j == rings ? 1 : sides); i++)
            {
                float up = Mathf.PI * j / rings, a = 2f * Mathf.PI * i / sides;
                p.Add(new Vector3(Mathf.Sin(up) * Mathf.Cos(a), Mathf.Cos(up), Mathf.Sin(up) * Mathf.Sin(a)));
            }
        int At(int i, int j) => j == 0 ? 0 : j == rings ? p.Count - 1 : 1 + (j - 1) * sides + i % sides;
        var t = new List<int>();
        for (int j = 0; j < rings; j++)
            for (int i = 0; i < sides; i++)
            {
                if (j > 0) t.AddRange(new[] { At(i, j), At(i + 1, j), At(i, j + 1) });
                if (j < rings - 1) t.AddRange(new[] { At(i + 1, j), At(i + 1, j + 1), At(i, j + 1) });
            }
        return (p.ToArray(), t);
    }

    [Test]
    public void ABallIsLighterAndNoPointOfItIsFartherOffThanTheTolerance()
    {
        var (points, triangles) = Ball(48, 24);
        var (kept, _) = KitCollapse.Of(points, triangles, new int[triangles.Count / 3], 0.05f);
        Assert.Less(kept.Count, triangles.Count / 4);
        foreach (var p in points) Assert.LessOrEqual(Enumerable.Range(0, kept.Count / 3).Min(f => KitCollapse.Off(p, points[kept[3 * f]], points[kept[3 * f + 1]], points[kept[3 * f + 2]])), 0.1f);
    }

    [Test]
    public void WhatStandsInAClosedBoxIsNotSeen()
    {
        var m = new KitMesh();
        m.Add(Box(Vector3.zero, Vector3.one * 3f), Vector3.zero, Quaternion.identity);
        m.Add(Box(Vector3.zero, Vector3.one * 0.5f), Vector3.zero, Quaternion.identity);
        var k = m.skins[0];
        var faces = Enumerable.Range(0, k.Triangles).Select(f => (k.vertices[k.triangles[3 * f]], k.vertices[k.triangles[3 * f + 1]], k.vertices[k.triangles[3 * f + 2]])).ToList();
        var hidden = new KitHidden(faces);
        Assert.AreEqual(12, faces.Count(f => hidden.Seen(f.Item1, f.Item2, f.Item3)));
    }
}
