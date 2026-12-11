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
            Assert.That(g.grassless[k], Is.GreaterThanOrEqualTo(g.earth[k]));
            if (d > 0.2f && d < 0.5f && g.verts[k].y > Floor + 0.3f && g.worked[k] >= 1f) face = Mathf.Max(face, g.earth[k]);
            Assert.That(g.colors[k].b, Is.GreaterThanOrEqualTo(g.earth[k]));
        }
        Assert.That(face, Is.GreaterThan(0.9f), "the cut face");
        Assert.That(floor, Is.EqualTo(0f), "the pad's floor");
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
}
