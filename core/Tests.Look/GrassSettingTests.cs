// The cheaper grass on trial (F64): the setting read from the game's start, today's when none or an unknown one is asked; the patch parted at GrassPlan.NearFrom from where it was built, every triangle in one part or the other, the near part all within it.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GrassSettingTests
{
    [Test]
    public void TheSettingIsReadFromTheStartAndIsTodaysOtherwise()
    {
        Assert.AreEqual(GrassSetting.Today, GrassPlan.SettingFrom(new string[0]));
        Assert.AreEqual(GrassSetting.Today, GrassPlan.SettingFrom(new[] { "-grass-setting" }));
        Assert.AreEqual(GrassSetting.Today, GrassPlan.SettingFrom(new[] { "-grass-setting", "lots" }));
        Assert.AreEqual(GrassSetting.HalfShells, GrassPlan.SettingFrom(new[] { "-home-grown", "-grass-setting", "half" }));
        Assert.AreEqual(GrassSetting.FarHalf, GrassPlan.SettingFrom(new[] { "-grass-setting", "far-half" }));
        Assert.AreEqual(GrassSetting.TopNear, GrassPlan.SettingFrom(new[] { "-grass-setting", "top-near" }));
        Assert.IsFalse(GrassPlan.Split(GrassSetting.Today));
        Assert.IsFalse(GrassPlan.Split(GrassSetting.HalfShells));
        Assert.IsTrue(GrassPlan.Split(GrassSetting.FarHalf));
        Assert.IsTrue(GrassPlan.Split(GrassSetting.TopNear));
    }

    [Test]
    public void ThePatchIsPartedNearAndFarWithNothingLost()
    {
        var plan = IslandPlan.Home(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        var colors = new Color32[n * n];
        for (int k = 0; k < n * n; k++)
        {
            heights[k] = 5f;
            colors[k] = new Color32(40, 120, 30, 255);
        }
        var b = new GrassPlan.Builder();
        var eye = plan.village + new Vector2(30f, 25f);
        b.Build(plan, heights, colors, n, step, eye, GrassPlan.Reach + GrassPlan.MovedBy);
        List<int> near = new(), far = new();
        var local = eye - plan.centre;
        GrassPlan.SplitNear(b.verts, b.tris, local, near, far);
        TestContext.Out?.WriteLine($"{b.tris.Count / 3} triangles: {near.Count / 3} within {GrassPlan.NearFrom} m, {far.Count / 3} past it");
        Assert.Greater(near.Count, 0);
        Assert.Greater(far.Count, near.Count);
        Assert.AreEqual(b.tris.Count, near.Count + far.Count);
        var all = new List<int>(near);
        all.AddRange(far);
        CollectionAssert.AreEquivalent(Triangles(b.tris), Triangles(all));
        for (int t = 0; t < near.Count; t += 3)
        {
            var mid = (b.verts[near[t]] + b.verts[near[t + 1]] + b.verts[near[t + 2]]) / 3f;
            Assert.LessOrEqual((new Vector2(mid.x, mid.z) - local).magnitude, GrassPlan.NearFrom + 1e-3f);
        }
        for (int t = 0; t < far.Count; t += 3)
        {
            var mid = (b.verts[far[t]] + b.verts[far[t + 1]] + b.verts[far[t + 2]]) / 3f;
            Assert.Greater((new Vector2(mid.x, mid.z) - local).magnitude, GrassPlan.NearFrom - 1e-3f);
        }
    }

    static List<(int, int, int)> Triangles(List<int> tris)
    {
        var list = new List<(int, int, int)>();
        for (int t = 0; t < tris.Count; t += 3) list.Add((tris[t], tris[t + 1], tris[t + 2]));
        return list;
    }
}
