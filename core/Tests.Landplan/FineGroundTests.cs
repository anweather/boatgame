// The ground's fine skin (C149, the review's point 3): a levelled pad on a slope, which a 3 m grid draws sloping into its floor, drawn every half metre as the true worked ground, meeting the grid's own surface at the hole's outline with no seam, and the grid's mesh left with a hole just where the skin is.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FineGroundTests
{
    const int N = 41;
    const float GridStep = 3f, Half = 60f, Floor = 4f;
    static readonly Vector2 Centre = new(100f, 200f);
    static readonly FineArea Pad = new(Centre + new Vector2(3.4f, -5.1f), 7.8f, 7.8f, 63.6f);

    static float Worked(Vector2 xz, out float coral, out float rock)
    {
        coral = 0.2f;
        rock = 0.1f;
        float natural = Floor + (xz.x - Pad.centre.x) * 0.25f + (xz.y - Pad.centre.y) * 0.1f;
        float d = Pad.Outside(xz);
        if (d <= 0f) return Floor;
        return natural >= Floor ? Mathf.Min(natural, Floor + d * 1.2f) : Mathf.Max(natural, Floor - d * 0.6f);
    }

    static FineGround Made(out float[] heights)
    {
        heights = new float[N * N];
        var colors = new Color[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                heights[j * N + i] = Worked(Centre + new Vector2(-Half + i * GridStep, -Half + j * GridStep), out float c, out float r);
                colors[j * N + i] = new Color(c, r, 0f, 1f);
            }
        return FineGround.Of(new List<FineArea> { Pad }, heights, colors, N, GridStep, Half, Centre, Worked);
    }

    [Test]
    public void NoAreaMakesNoSkin()
    {
        var g = FineGround.Of(new List<FineArea>(), new float[N * N], new Color[N * N], N, GridStep, Half, Centre, Worked);
        Assert.That(g.Any, Is.False);
    }

    [Test]
    public void TheHoleCoversThePadAndItsMargin()
    {
        var g = Made(out _);
        Assert.That(g.Any, Is.True);
        for (float a = -9f; a <= 9f; a += 0.5f)
            for (float b = -9f; b <= 9f; b += 0.5f)
            {
                var xz = Pad.centre + new Vector2(a, b);
                if (Pad.Outside(xz) > FineGround.Margin) continue;
                var l = xz - Centre;
                Assert.That(g.Holds(Mathf.FloorToInt((l.x + Half) / GridStep), Mathf.FloorToInt((l.y + Half) / GridStep)), Is.True, $"{xz} is {Pad.Outside(xz):F2} m off the pad");
            }
    }

    [Test]
    public void TheSkinMeetsTheGridAtItsOutline()
    {
        var g = Made(out var heights);
        int met = 0;
        foreach (var v in g.verts)
        {
            var l = new Vector2(v.x, v.z);
            if (g.Inside(l) > 1e-4f) continue;
            float fx = (l.x + Half) / GridStep, fz = (l.y + Half) / GridStep;
            int i = Mathf.Min(Mathf.FloorToInt(fx), N - 2), j = Mathf.Min(Mathf.FloorToInt(fz), N - 2);
            float drawn = IslandPlan.Between(heights[j * N + i], heights[j * N + i + 1], heights[(j + 1) * N + i], heights[(j + 1) * N + i + 1], fx - i, fz - j);
            Assert.That(v.y, Is.EqualTo(drawn).Within(1e-4f), $"at {l}");
            met++;
        }
        Assert.That(met, Is.GreaterThan(20));
    }

    [Test]
    public void InsideTheSkinIsTheWorkedGroundAndThePadIsFlat()
    {
        var g = Made(out var h);
        float worst = 0f, worstGrid = 0f;
        for (int k = 0; k < g.verts.Length; k++)
        {
            var v = g.verts[k];
            var world = Centre + new Vector2(v.x, v.z);
            if (g.Inside(new Vector2(v.x, v.z)) >= FineGround.Blend) Assert.That(v.y, Is.EqualTo(Worked(world, out _, out _)).Within(1e-4f));
            if (Pad.Outside(world) <= 0f) worst = Mathf.Max(worst, Mathf.Abs(v.y - Floor));
        }
        for (float a = -3.9f; a <= 3.9f; a += 0.3f)
            for (float b = -3.9f; b <= 3.9f; b += 0.3f)
            {
                var l = Pad.centre + new Vector2(a, b) - Centre;
                if (Pad.Outside(Centre + l) > 0f) continue;
                float fx = (l.x + Half) / GridStep, fz = (l.y + Half) / GridStep;
                int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fz);
                worstGrid = Mathf.Max(worstGrid, Mathf.Abs(IslandPlan.Between(h[j * N + i], h[j * N + i + 1], h[(j + 1) * N + i], h[(j + 1) * N + i + 1], fx - i, fz - j) - Floor));
            }
        TestContext.Out?.WriteLine($"FINE pad's floor off by {worst:F3} m in the skin, {worstGrid:F3} m on the grid");
        Assert.That(worst, Is.LessThan(1e-4f));
        Assert.That(worstGrid, Is.GreaterThan(0.1f), "the grid alone does not draw the pad flat");
    }

    [Test]
    public void TheCutFaceIsBareEarthAndTheFloorIsNot()
    {
        var g = Made(out _);
        float face = 0f, floor = 0f;
        for (int k = 0; k < g.verts.Length; k++)
        {
            var world = Centre + new Vector2(g.verts[k].x, g.verts[k].z);
            float d = Pad.Outside(world);
            if (d < -0.6f) floor = Mathf.Max(floor, g.earth[k]);
            if (d < -0.6f) Assert.That(g.grassless[k], Is.EqualTo(1f), "no grass on the pad's floor");
            Assert.That(g.grassless[k], Is.GreaterThanOrEqualTo(g.earth[k] * (1f - FineGround.LipGrass * g.Lip(k)) - 1e-6f));
            if (d > 0.2f && d < 0.5f && g.verts[k].y > Floor + 0.3f && g.worked[k] >= 1f) face = Mathf.Max(face, g.earth[k]);
            Assert.That(g.colors[k].b, Is.GreaterThanOrEqualTo(g.earth[k]));
        }
        Assert.That(face, Is.GreaterThan(0.9f), "the cut face");
        Assert.That(floor, Is.EqualTo(0f), "the pad's floor");
    }

    [Test]
    public void TheCutFacesTopIsARaggedLipOfGrass()
    {
        var g = Made(out _);
        int top = 0, lipped = 0;
        for (int k = 0; k < g.verts.Length; k++)
        {
            if (g.earth[k] < 0.5f || !g.Top(k)) continue;
            top++;
            if (g.grassless[k] < g.earth[k]) lipped++;
        }
        TestContext.Out?.WriteLine($"FINE the face's top row {top} points, {lipped} with grass hanging over");
        Assert.That(top, Is.GreaterThan(10));
        Assert.That(lipped, Is.GreaterThan(top / 4));
        Assert.That(lipped, Is.LessThan(top), "ragged, not a whole fringe");
    }

    [Test]
    public void HeightAtIsTheSkinsOwnAndOnlyWhereItHolds()
    {
        var g = Made(out _);
        int found = 0;
        foreach (var v in g.verts)
        {
            if (!g.HeightAt(new Vector2(v.x, v.z) + new Vector2(0.001f, 0.001f), out float h)) continue;
            Assert.That(h, Is.EqualTo(v.y).Within(0.01f));
            found++;
        }
        Assert.That(found, Is.GreaterThan(g.verts.Length * 0.9f));
        Assert.That(g.HeightAt(Pad.centre - Centre + new Vector2(30f, 30f), out _), Is.False);
    }

    [Test]
    public void TheBankIsSetWithPathStonesAndRootsAndTheFloorIsNot()
    {
        var g = Made(out _);
        var stones = new PathStones();
        g.Bank(stones);
        int onFace = 0;
        foreach (var at in stones.stones)
        {
            var world = Centre + new Vector2(at.x, at.z);
            Assert.That(Pad.Outside(world), Is.GreaterThan(-0.3f), $"a stone on the pad's floor at {world}");
            Assert.That(g.HeightAt(new Vector2(at.x, at.z), out float h), Is.True);
            Assert.That(at.y, Is.LessThan(h + 0.01f), "sunk, not set on top");
            if (Pad.Outside(world) > 0f) onFace++;
        }
        int rootFaces = 0;
        foreach (var c in stones.colors) if (c.b > 0.5f) rootFaces++;
        TestContext.Out?.WriteLine($"FINE the bank's stones {stones.stones.Count}, root triangles {rootFaces / 3}");
        Assert.That(onFace, Is.GreaterThan(20));
        Assert.That(rootFaces, Is.GreaterThan(0));
    }

    [Test]
    public void TheSkinFacesUp()
    {
        var g = Made(out _);
        foreach (var nn in g.normals) Assert.That(nn.y, Is.GreaterThan(0.3f));
        Assert.That(g.tris.Length % 3, Is.EqualTo(0));
    }

    [Test]
    public void TheGridLeavesAHoleWhereTheSkinIs()
    {
        var g = Made(out _);
        var tris = GroundTiles.Grid(N, N, g.Holds);
        Assert.That(tris.Length, Is.EqualTo(((N - 1) * (N - 1) - g.cells.Count) * 6));
        var tiles = GroundTiles.Cut(new Vector3[N * N], N, g.Holds);
        Assert.That(tiles[0].tris.Length, Is.EqualTo(tris.Length));
    }

    [Test]
    public void ATurnedPadLiesAsABuildingTurnedTheSame()
    {
        foreach (float turn in new[] { 0f, 30f, 90f, 200f })
        {
            var pad = new FineArea(Centre, 10f, 4f, turn);
            Vector3 along = Quaternion.Euler(0f, turn, 0f) * Vector3.right, back = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            Vector2 Off(float a, float b) => Centre + new Vector2(along.x, along.z) * a + new Vector2(back.x, back.z) * b;
            Assert.AreEqual(0f, pad.Outside(Off(5f, 0f)), 1e-3f, $"its side, turned {turn}");
            Assert.AreEqual(3f, pad.Outside(Off(8f, 0f)), 1e-3f, $"3 m past its side, turned {turn}");
            Assert.AreEqual(3f, pad.Outside(Off(0f, -5f)), 1e-3f, $"3 m past its front, turned {turn}");
            Assert.AreEqual(5f, pad.Outside(Off(8f, 6f)), 1e-3f, $"off its corner, turned {turn}");
            Assert.AreEqual(-2f, pad.Outside(Centre), 1e-3f, $"its middle, turned {turn}");
        }
    }

    static float Hill(Vector2 xz, out float coral, out float rock)
    {
        coral = rock = 0f;
        return 6f + 3f * Mathf.Sin(xz.x * 0.21f) + 2f * Mathf.Cos(xz.y * 0.33f) + 0.3f * Mathf.Sin(xz.x * 2.7f + xz.y);
    }

    static FineGround Cells(float step, out Vector3[] grid)
    {
        float half = (N - 1) * step * 0.5f;
        grid = new Vector3[N * N];
        for (int k = 0; k < grid.Length; k++)
        {
            float x = -half + k % N * step, z = -half + k / N * step;
            grid[k] = new Vector3(x, Hill(Centre + new Vector2(x, z), out _, out _), z);
        }
        var areas = new List<FineArea>();
        foreach (var (i, j, every) in new[] { (12, 12, 2), (13, 12, 1), (13, 13, 2), (14, 13, 2), (12, 14, 1), (20, 20, 1), (21, 20, 2), (21, 21, 1), (22, 21, 1), (22, 22, 2) })
            areas.Add(new FineArea(Centre + new Vector2(-half + (i + 0.5f) * step, -half + (j + 0.5f) * step), step * 0.5f, step * 0.5f, 0f, true, every));
        return FineGround.Of(areas, System.Array.ConvertAll(grid, p => p.y), new Color[N * N], N, step, half, Centre, Hill);
    }

    static HashSet<(Vector3, Vector3)> Open(FineGround g)
    {
        var open = new HashSet<(Vector3, Vector3)>();
        for (int t = 0; t < g.tris.Length; t++)
        {
            Vector3 a = g.verts[g.tris[t]], b = g.verts[g.tris[t % 3 == 2 ? t - 2 : t + 1]];
            if (!open.Remove((b, a))) open.Add((a, b));
        }
        return open;
    }

    [TestCase(4f), TestCase(3.9875f)]
    public void NoSlitOpensRoundTheSkinNorBetweenItsCells(float step)
    {
        var g = Cells(step, out var grid);
        var beside = new HashSet<(Vector3, Vector3)>();
        for (int j = 0; j < N - 1; j++)
            for (int i = 0; i < N - 1; i++)
            {
                if (g.Holds(i, j)) continue;
                Vector3 a = grid[j * N + i], b = grid[j * N + i + 1], c = grid[(j + 1) * N + i], d = grid[(j + 1) * N + i + 1];
                foreach (var edge in new[] { (a, c), (c, d), (d, b), (b, a) }) beside.Add(edge);
            }
        var open = Open(g);
        Assert.That(open.Count, Is.EqualTo(26), "the skin's outline, an edge for each of the grid's");
        foreach (var (a, b) in open) Assert.That(beside, Does.Contain((b, a)), $"the grid has the edge {a} to {b} too, to the bit");
    }

    [Test]
    public void TheSkinCoversItsCellsAndFacesUp()
    {
        var g = Cells(4f, out _);
        float laid = 0f;
        for (int t = 0; t < g.tris.Length; t += 3)
        {
            float up = Vector3.Cross(g.verts[g.tris[t + 1]] - g.verts[g.tris[t]], g.verts[g.tris[t + 2]] - g.verts[g.tris[t]]).y;
            Assert.That(up, Is.GreaterThan(0f));
            laid += up * 0.5f;
        }
        Assert.That(laid, Is.EqualTo(g.cells.Count * 16f).Within(0.01f));
    }

    [Test]
    public void ABanksSquaresArePartedAlongTheBank()
    {
        const int n = 9;
        const float step = 3f, half = (n - 1) * step / 2f;
        static float Bank(float x, float z) => (x - z) * 0.5f;
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = Bank(-half + k % n * step, -half + k / n * step);
        float Truth(Vector2 at, out float coral, out float rock)
        {
            coral = rock = 0f;
            return Bank(at.x, at.y);
        }
        var g = FineGround.Of(new[] { new FineArea(Vector2.zero, 12f, 12f, 0f, alongBanks: true) }, heights, new Color[n * n], n, step, half, Vector2.zero, Truth);
        int parted = 0;
        for (int t = 0; t < g.tris.Length; t += 3)
        {
            var corners = new[] { g.verts[g.tris[t]], g.verts[g.tris[t + 1]], g.verts[g.tris[t + 2]] };
            if (!System.Array.TrueForAll(corners, c => Mathf.Abs(c.x) < 5.9f && Mathf.Abs(c.z) < 5.9f)) continue;
            float least = Mathf.Min(Mathf.Abs(corners[0].y - corners[1].y), Mathf.Min(Mathf.Abs(corners[1].y - corners[2].y), Mathf.Abs(corners[2].y - corners[0].y)));
            Assert.That(least, Is.LessThan(0.001f), "a side of every triangle runs level along the bank");
            parted++;
        }
        Assert.That(parted, Is.GreaterThan(50));
    }

    const float Edge = 101.3f, Drops = 8f;

    static float Ledged(Vector2 xz, out float coral, out float rock)
    {
        coral = rock = 0f;
        return xz.x - (xz.y - 200f) * 0.37f <= Edge + 0.25f ? 10f : 10f - Drops;
    }

    static Vector2 OntoTheEdge(Vector2 local, float cell)
    {
        var way = new Vector2(1f, -0.37f).normalized;
        float off = Vector2.Dot(local + Centre - new Vector2(Edge, 200f), way);
        return Mathf.Abs(off) <= 0.5f * cell * way.x ? way * -off : Vector2.zero;
    }

    static FineGround Skin(System.Func<Vector2, float, Vector2> edges)
    {
        var heights = new float[N * N];
        for (int k = 0; k < heights.Length; k++) heights[k] = Ledged(Centre + new Vector2(-Half + k % N * GridStep, -Half + k / N * GridStep), out _, out _);
        return FineGround.Of(new List<FineArea> { new(Centre, 24f, 24f, 0f) }, heights, k => default, N, GridStep, Half, Centre, Ledged, edges);
    }

    [Test]
    public void TheEdgeOfALedgeIsOneLineAndCostsNoTriangle()
    {
        FineGround was = Skin(null), now = Skin(OntoTheEdge);
        Assert.That(now.tris.Length, Is.EqualTo(was.tris.Length));
        int rims = 0, creased = 0;
        for (int m = 0; m < now.tris.Length; m += 3)
            for (int t = 0; t < 3; t++)
            {
                Vector3 a = now.verts[now.tris[m + t]], b = now.verts[now.tris[m + (t + 1) % 3]];
                if (a.y < 9.9f || b.y < 9.9f || new Vector2(a.x, a.z).magnitude > 9f || now.verts[now.tris[m + (t + 2) % 3]].y > 9.9f) continue;
                rims++;
                foreach (var p in new[] { a, b }) Assert.That(Mathf.Abs(OntoTheEdge(new Vector2(p.x, p.z), 10f).magnitude), Is.LessThan(0.01f), $"{p}");
                if (now.normals[now.tris[m + t]].y < 0.5f) creased++;
            }
        Assert.That(rims, Is.GreaterThan(10));
        Assert.That(creased, Is.EqualTo(rims), "the face under an edge has the edge's corners for itself, so it is drawn as rock right up to it");
    }
}
