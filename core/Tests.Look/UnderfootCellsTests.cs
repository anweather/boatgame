// A mesh of ground laid cell by cell for its near part (UnderfootCells, #1709): the triangles are the same ones, the runs cover them all once, whatever is near the eye lies in a near run, and there are never more than two such runs.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class UnderfootCellsTests
{
    const int N = 129;

    static (Vector3[] at, int[] tris) Grid(float step)
    {
        var at = new Vector3[N * N];
        for (int k = 0; k < at.Length; k++) at[k] = new Vector3(k % N * step - 100f, Mathf.Sin(k * 0.01f) * 5f, k / N * step - 60f);
        var tris = new List<int>();
        for (int j = 0; j + 1 < N; j++)
            for (int i = 0; i + 1 < N; i++) tris.AddRange(new[] { j * N + i, (j + 1) * N + i, j * N + i + 1, j * N + i + 1, (j + 1) * N + i, (j + 1) * N + i + 1 });
        return (at, tris.ToArray());
    }

    static IEnumerable<(int, int, int)> Threes(int[] tris) => Enumerable.Range(0, tris.Length / 3).Select(t => (tris[3 * t], tris[3 * t + 1], tris[3 * t + 2]));

    [Test]
    public void TheTrianglesAreTheSameOnes()
    {
        var (at, tris) = Grid(2f);
        var was = Threes(tris).ToHashSet();
        UnderfootCells.Sort(at, tris);
        Assert.AreEqual(was.Count, tris.Length / 3);
        Assert.IsTrue(was.SetEquals(Threes(tris)));
    }

    [Test]
    public void WhatIsNearIsInANearRunAndTheRunsCoverAll()
    {
        var (at, tris) = Grid(2f);
        var cells = UnderfootCells.Sort(at, tris);
        Assert.Greater(cells.Count, 60);
        for (int walk = 0; walk < 60; walk++)
        {
            var eye = new Vector3(-90f + 4f * walk, 2f, 70f + 60f * Mathf.Sin(walk * 0.4f));
            cells.Look(eye, true);
            int next = 0;
            foreach (var run in cells.Runs)
            {
                Assert.AreEqual(next, run.first);
                next += run.count;
                if (run.near) continue;
                for (int t = run.first; t < run.first + run.count; t++) Assert.Greater((at[tris[t]] - eye).magnitude, UnderfootNear.FloorTo);
            }
            Assert.AreEqual(tris.Length, next);
            Assert.IsTrue(cells.AnyNear);
            Assert.LessOrEqual(cells.Runs.Count(r => r.near), UnderfootCells.Most);
        }
        int near = cells.Runs.Where(r => r.near).Sum(r => r.count);
        Assert.Less(near, tris.Length * 0.6f);
    }

    [Test]
    public void FarOffOrSwitchedOffItIsOneRunAndNotNear()
    {
        var (at, tris) = Grid(2f);
        var cells = UnderfootCells.Sort(at, tris);
        Assert.IsTrue(cells.Look(Vector3.zero, true));
        Assert.IsFalse(cells.Look(Vector3.zero, true));
        Assert.IsTrue(cells.Look(Vector3.zero, false));
        Assert.AreEqual(1, cells.Runs.Count);
        Assert.IsFalse(cells.AnyNear);
        Assert.IsFalse(cells.Look(new Vector3(900f, 0f, 0f), true));
    }

    [Test]
    public void TheCurveGoesFromACellToOneBesideIt()
    {
        var at = new (int x, int z)[64];
        for (int x = 0; x < 8; x++)
            for (int z = 0; z < 8; z++) at[UnderfootCells.Along(8, x, z)] = (x, z);
        for (int k = 1; k < 64; k++) Assert.AreEqual(1, Mathf.Abs(at[k].x - at[k - 1].x) + Mathf.Abs(at[k].z - at[k - 1].z));
    }

    [Test]
    public void ACellByAStreamIsDrawnApart()
    {
        var (at, tris) = Grid(4f);
        var sorted = tris.ToArray();
        bool Streamed(int x, int z) => z == 5;
        var cells = UnderfootCells.Sort(at, sorted, null, Streamed);
        CollectionAssert.AreEquivalent(tris.Where((_, k) => k % 3 == 0), sorted.Where((_, k) => k % 3 == 0));
        foreach (float x in new[] { 10f, 200f, 380f })
        {
            cells.Look(new Vector3(x, 2f, 40f), true);
            int next = 0;
            foreach (var run in cells.Runs)
            {
                Assert.AreEqual(next, run.first);
                next += run.count;
                for (int t = run.first; run.near && t < next; t += 3)
                {
                    var middle = (at[sorted[t]] + at[sorted[t + 1]] + at[sorted[t + 2]]) / 3f;
                    Assert.AreEqual(run.streams, Streamed(0, Mathf.FloorToInt(middle.z / UnderfootCells.Wide)));
                }
            }
            Assert.AreEqual(sorted.Length, next);
            Assert.IsTrue(cells.Runs.Any(r => r.near && r.streams) && cells.Runs.Any(r => r.near && !r.streams));
        }
        cells.Look(Vector3.zero, false);
        Assert.IsFalse(cells.AnyNear);
    }
}
