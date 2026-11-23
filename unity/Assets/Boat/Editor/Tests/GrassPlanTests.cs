using NUnit.Framework;
using UnityEngine;

// The grass in the shader (B98, GrassPlan): the bands' phases follow the game's clock alone and run on smoothly at
// each layer's speed; no grass in the village, on its way to the dock, on the hill path or round the shrine, and
// grass elsewhere; none blended onto the path from the grid's points beside it (B245); the patch the shells are drawn on keeps near the view and is the same every time.
public class GrassPlanTests
{
    [Test]
    public void TheBandsFollowTheClock()
    {
        foreach (double now in new[] { 0.0, 12.5, 3600.0, 86400.0 * 3 + 0.25 })
        {
            Assert.AreEqual(GrassPlan.Bands(now), GrassPlan.Bands(now));
            for (int i = 0; i < GrassPlan.BandSpeeds.Length; i++)
            {
                float a = GrassPlan.Phase(now, GrassPlan.BandSpeeds[i]), b = GrassPlan.Phase(now + 0.1, GrassPlan.BandSpeeds[i]);
                float moved = Mathf.Repeat(b - a, GrassPlan.Period);
                Assert.That(a, Is.InRange(0f, GrassPlan.Period));
                Assert.AreEqual(GrassPlan.BandSpeeds[i] * 0.1f / GrassPlan.BandLength, moved, 1e-3f, $"layer {i} at {now}");
            }
        }
        TestContext.Out?.WriteLine($"bands at 3600 s: {GrassPlan.Bands(3600.0)}, flutter {GrassPlan.Flutter(3600.0):0.000}");
    }

    [Test]
    public void NoGrassInTheVillageOrOnThePath()
    {
        var plan = IslandPlan.Home(1);
        Assert.AreEqual(0f, GrassPlan.Clear(plan, plan.village), 1e-4f, "the village");
        Assert.AreEqual(0f, GrassPlan.Clear(plan, plan.village + plan.villageWay * 40f), 1e-4f, "the way to the dock");
        Assert.AreEqual(0f, GrassPlan.Clear(plan, plan.path.Top), 1e-4f, "the shrine");
        int onPath = 0;
        foreach (var p in plan.path.points)
        {
            Assert.AreEqual(0f, GrassPlan.Clear(plan, new Vector2(p.x, p.z)), 1e-4f, "on the path");
            onPath++;
        }
        int clear = 0, tried = 0;
        for (float x = -200f; x <= 200f; x += 20f)
            for (float z = -200f; z <= 200f; z += 20f)
            {
                var at = plan.centre + new Vector2(x, z);
                tried++;
                if (GrassPlan.Clear(plan, at) >= 1f) clear++;
            }
        TestContext.Out?.WriteLine($"{onPath} path points without grass; {clear} of {tried} places on a 20 m grid may have grass");
        Assert.Greater(clear, tried / 2);
    }

    [Test]
    public void NoGrassIsBlendedOntoThePath()
    {
        var plan = IslandPlan.Home(1);
        int n = plan.GridPoints(out float step);
        var verts = new Vector3[n * n];
        var normals = new Vector3[n * n];
        var colors = new Color[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                verts[j * n + i] = new Vector3(-plan.half + i * step, 5f, -plan.half + j * step);
                normals[j * n + i] = Vector3.up;
                colors[j * n + i] = new Color(0f, 0f, 0f, 1f);
            }
        int near = 0, grassedBefore = 0, grassedNow = 0;
        for (int m = 0; m < plan.path.points.Count; m += 4)
        {
            var p = plan.path.points[m];
            var eye = new Vector2(p.x, p.z);
            var patch = GrassPlan.Near(plan, verts, normals, colors, n, step, eye, 8f);
            for (int k = 0; k < patch.verts.Length; k++)
            {
                var at = plan.centre + new Vector2(patch.verts[k].x, patch.verts[k].z);
                if (plan.path.From(at) >= HillPath.Worn + step * 1.42f) continue;
                near++;
                if (GrassPlan.Clear(plan, at) > 0f) grassedBefore++;
                if (patch.colors[k].a > 0f) grassedNow++;
            }
        }
        TestContext.Out?.WriteLine($"grid {step:0.00} m: {near} grid points whose triangles reach the path; with grass on them before B245 {grassedBefore}, now {grassedNow}");
        Assert.Greater(near, 0);
        Assert.AreEqual(0, grassedNow, "no grid point that shares a triangle with the path has grass, so none is blended onto it");
    }

    [Test]
    public void ThePatchKeepsNearTheView()
    {
        var plan = IslandPlan.Home(1);
        int n = plan.GridPoints(out float step);
        var verts = new Vector3[n * n];
        var normals = new Vector3[n * n];
        var colors = new Color[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                verts[j * n + i] = new Vector3(-plan.half + i * step, 5f, -plan.half + j * step);
                normals[j * n + i] = Vector3.up;
                colors[j * n + i] = new Color(0f, 0f, 0f, 1f);
            }
        var eye = plan.village + new Vector2(30f, 25f);
        float reach = GrassPlan.Reach + GrassPlan.MovedBy;
        var a = GrassPlan.Near(plan, verts, normals, colors, n, step, eye, reach);
        var b = GrassPlan.Near(plan, verts, normals, colors, n, step, eye, reach);
        Assert.Greater(a.tris.Length, 0);
        Assert.AreEqual(a.verts, b.verts);
        Assert.AreEqual(a.colors, b.colors);
        Assert.AreEqual(a.tris, b.tris);
        float most = 0f;
        int cleared = 0;
        for (int k = 0; k < a.verts.Length; k++)
        {
            var at = plan.centre + new Vector2(a.verts[k].x, a.verts[k].z);
            most = Mathf.Max(most, (at - eye).magnitude);
            Assert.AreEqual(GrassPlan.Clear(plan, at, step), a.colors[k].a, 1e-5f);
            if (a.colors[k].a <= 0f) cleared++;
        }
        TestContext.Out?.WriteLine($"patch: {a.verts.Length} points, {a.tris.Length / 3} triangles, furthest {most:0.0} m, {cleared} points without grass");
        Assert.LessOrEqual(most, reach + step * 2f);
        Assert.IsFalse(GrassPlan.Moved(a, eye + new Vector2(GrassPlan.MovedBy * 0.9f, 0f)));
        Assert.IsTrue(GrassPlan.Moved(a, eye + new Vector2(GrassPlan.MovedBy * 1.1f, 0f)));
    }
}
