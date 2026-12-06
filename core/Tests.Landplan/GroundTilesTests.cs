// The ground's collider in tiles (I31): the valley isle's ground grid cut into tiles each under the physics' limit, every quad of the grid in one tile, neighbours sharing their edge row, each tile's points the grid's own (the same heights), and a smaller island's ground left whole.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GroundTilesTests
{
    static Vector3[] Grid(int n, float step)
    {
        var verts = new Vector3[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                verts[j * n + i] = new Vector3(i * step, Mathf.Sin(i * 0.37f) * 3f + Mathf.Cos(j * 0.21f) * 5f + i * 0.01f + j * 0.001f, j * step);
        return verts;
    }

    [Test]
    public void TheValleyIslesGroundIsCutInTilesUnderTheLimit()
    {
        var valley = IslandPlan.MakeValley(1, IsleFileGroundTests.Isle());
        int n = valley.GridPoints(out float step);
        int whole = (n - 1) * (n - 1) * 2;
        TestContext.Out?.WriteLine($"VALLEY ground {n} x {n} points, {whole:N0} triangles, {whole * 3:N0} indices whole");
        Assert.That(whole * 3, Is.GreaterThan(GroundTiles.MostIndices), "whole, it is over the limit");
        var verts = Grid(n, step);
        var tiles = GroundTiles.Cut(verts, n);
        Assert.That(tiles.Length, Is.GreaterThan(1));
        int sum = 0;
        foreach (var t in tiles)
        {
            TestContext.Out?.WriteLine($"  tile {t.tris.Length / 3:N0} triangles, {t.verts.Length:N0} points");
            Assert.That(t.tris.Length, Is.LessThan(GroundTiles.MostIndices), "a tile under the limit");
            sum += t.tris.Length / 3;
        }
        Assert.That(sum, Is.EqualTo(whole), "every quad in one tile");
        var seen = new HashSet<(Vector3, Vector3, Vector3)>();
        var grid = GroundTiles.Grid(n, n);
        for (int k = 0; k < grid.Length; k += 3) seen.Add((verts[grid[k]], verts[grid[k + 1]], verts[grid[k + 2]]));
        int matched = 0;
        foreach (var t in tiles)
            for (int k = 0; k < t.tris.Length; k += 3)
                if (seen.Remove((t.verts[t.tris[k]], t.verts[t.tris[k + 1]], t.verts[t.tris[k + 2]]))) matched++;
        Assert.That(matched, Is.EqualTo(whole), "each tile's triangles the whole grid's, the same points and winding");
        Assert.That(seen, Is.Empty);
    }

    [Test]
    public void NeighboursShareTheirEdgeRow()
    {
        int n = 649, across = GroundTiles.Across(n);
        Assert.That(GroundTiles.From(n, across, 0), Is.EqualTo(0));
        Assert.That(GroundTiles.To(n, across, across - 1), Is.EqualTo(n - 1));
        for (int k = 0; k + 1 < across; k++) Assert.That(GroundTiles.From(n, across, k + 1), Is.EqualTo(GroundTiles.To(n, across, k)), $"tile {k} and {k + 1}");
    }

    [Test]
    public void ASmallerIslandsGroundStaysWhole()
    {
        var forest = new IslandWorld().Forest(1);
        int n = forest.GridPoints(out _);
        Assert.That(GroundTiles.Across(n), Is.EqualTo(1), "the forest island");
        Assert.That(GroundTiles.Across(592), Is.EqualTo(1), "591 quads a side, 2,095,686 indices");
        Assert.That(GroundTiles.Across(593), Is.EqualTo(2), "592 quads a side");
    }
}
