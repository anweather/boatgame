using NUnit.Framework;
using UnityEngine;

// The grass in the shader (B98, GrassPlan): the bands' phases follow the game's clock alone and run on smoothly at
// each layer's speed; no grass in the village, on its way to the dock, on the hill path or round the shrine, and
// grass elsewhere; the hill path cut from it not by the grid's points but blade by blade in the shader, from the path's near map, which knows every place on and beside the path (B245, F63); the patch the shells are drawn on keeps near the view and is the same every time.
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
            Assert.Less(PathNear.Of(plan.WornPaths(), plan.centre).At(new Vector2(p.x, p.z) - plan.centre), HillPath.Worn, "on the path, cut by the shader from the path's near map");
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
        var heights = new float[n * n];
        var colors = new Color32[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                heights[j * n + i] = 5f;
                colors[j * n + i] = new Color32(0, 0, 0, 255);
            }
        var map = PathNear.Of(plan.WornPaths(), plan.centre);
        Assert.IsNotNull(map);
        int near = 0, grassedBefore = 0, unmapped = 0;
        for (int m = 0; m < plan.path.points.Count; m += 4)
        {
            var p = plan.path.points[m];
            var eye = new Vector2(p.x, p.z);
            var patch = GrassPlan.Near(plan, heights, colors, n, step, eye, 8f);
            for (int k = 0; k < patch.verts.Length; k++)
            {
                var at = plan.centre + new Vector2(patch.verts[k].x, patch.verts[k].z);
                if (plan.path.From(at) >= HillPath.Worn + step * 1.42f) continue;
                near++;
                float from = plan.path.From(at);
                if (patch.colors[k].a > 0f) grassedBefore++;
                if (Mathf.Abs(map.At(at - plan.centre) - Mathf.Min(from, PathNear.Range)) > PathNear.Cell) unmapped++;
            }
        }
        TestContext.Out?.WriteLine($"grid {step:0.00} m: {near} grid points whose triangles reach the path, {grassedBefore} with grass, {unmapped} the path's near map does not know");
        Assert.Greater(near, 0);
        Assert.AreEqual(0, unmapped, "the grass's shader cuts each blade by the path's near map (F63), so every point beside the path is in it at its distance");
    }

    [Test]
    public void BesideBareGroundTheGrassThinsOutAndEndsInNoRuledLine()
    {
        var plan = IslandPlan.Home(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        var colors = new Color32[n * n];
        System.Array.Fill(heights, 5f);
        System.Array.Fill(colors, new Color32(0, 0, 0, 255));
        var eye = plan.village + new Vector2(30f, 25f);
        int cut = Mathf.FloorToInt((eye.x - plan.centre.x + plan.half) / step);
        var patch = GrassPlan.Near(plan, heights, colors, n, step, eye, GrassPlan.Reach, bare: (i, _) => i >= cut);
        float edge = cut * step - plan.half;
        int beside = 0, grassed = 0;
        for (int k = 0; k < patch.verts.Length; k++)
        {
            Assert.LessOrEqual(patch.verts[k].x, edge + 1e-3f);
            if (patch.verts[k].x > edge - 1e-3f)
            {
                beside++;
                Assert.AreEqual(0f, patch.colors[k].a);
            }
            else if (patch.colors[k].a > 0f) grassed++;
        }
        Assert.Greater(beside, 0);
        Assert.Greater(grassed, 0);
    }

    [Test]
    public void ThePatchKeepsNearTheView()
    {
        var plan = IslandPlan.Home(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        var colors = new Color32[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                heights[j * n + i] = 5f;
                colors[j * n + i] = new Color32(0, 0, 0, 255);
            }
        var eye = plan.village + new Vector2(30f, 25f);
        float reach = GrassPlan.Reach + GrassPlan.MovedBy;
        var a = GrassPlan.Near(plan, heights, colors, n, step, eye, reach);
        var b = GrassPlan.Near(plan, heights, colors, n, step, eye, reach);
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

    [Test]
    public void AWallOnACoarseGridTurnsItsSlopeRoundAndAFineOneIsAsItWas()
    {
        const int n = 41;
        float[] Needle(float step)
        {
            var h = new float[n * n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++) h[j * n + i] = new Vector2((i - n / 2) * step, (j - n / 2) * step).magnitude < 6.5f * step ? 90f * step : 0f;
            return h;
        }
        float Turns(float step)
        {
            var h = Needle(step);
            float most = 0f;
            for (int i = 8; i < n - 8; i++) most = Mathf.Max(most, Vector3.Angle(GrassPlan.GroundNormal(h, n, step, i, n / 2 + 5), GrassPlan.GroundNormal(h, n, step, i + 1, n / 2 + 5)));
            return most;
        }
        Assert.Greater(Turns(1f), 80f);
        Assert.Less(Turns(GrassPlan.CoarseFrom), Turns(1f) * 0.6f);
        var flat = new float[n * n];
        Assert.AreEqual(Vector3.up, GrassPlan.GroundNormal(flat, n, 10f, 3, 3));
    }

    [Test]
    public void TheMapHoldsTheWholePatchAndItsDotsStayWhereTheyWere()
    {
        foreach (float step in new[] { 2f, 4f, 6f })
            foreach (bool few in new[] { false, true })
            {
                float reach = GrassPlan.Seen(few).reach + GrassPlan.MovedBy, texel = 0f;
                var at = new Vector2(431.7f, -218.3f);
                foreach (var walked in new[] { Vector2.zero, new Vector2(6.1f, 0.4f), new Vector2(-3.3f, 47.9f) })
                {
                    var place = GrassPlan.MapPlace(at + walked, reach, step);
                    texel = 1f / (place.z * GrassPlan.MapWide);
                    foreach (var corner in new[] { new Vector2(-1f, -1f), new Vector2(1f, 1f) })
                    {
                        var u = Vector2.Scale(at + walked + corner * (reach + 1.75f * step) - new Vector2(place.x, place.y), new Vector2(place.z, place.w));
                        Assert.That(u.x, Is.InRange(0f, 1f), $"step {step}");
                        Assert.That(u.y, Is.InRange(0f, 1f), $"step {step}");
                    }
                    Assert.AreEqual(Mathf.Round(place.x / texel), place.x / texel, 0.02f, "its dots lie on one lattice wherever the eye walks, so no blade changes when it is laid again");
                }
                Assert.Less(texel, 0.05f, "a dot of it is finer than the tufts' ragged edge");
            }
    }

    [Test]
    public void ByTheMapEverySecondLayerIsDrawnAndTheTopOneAlways()
    {
        foreach (int layers in new[] { GrassPlan.Shells, GrassPlan.FewShells })
        {
            int drawn = 0;
            for (int l = 1; l <= layers; l++)
            {
                Assert.IsTrue(GrassPlan.DrawnAt(l, false));
                if (GrassPlan.DrawnAt(l, true)) drawn++;
            }
            Assert.AreEqual(layers, drawn * GrassPlan.Depths);
            Assert.IsTrue(GrassPlan.DrawnAt(layers, true));
        }
    }
}
