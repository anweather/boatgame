// The grass patch built again into kept lists (T86): the same patch as GrassPlan.Near makes, with no garbage once its lists have grown, and off the main thread in the game (GrassShells); the garbage of a rebuild each way is printed.
using NUnit.Framework;
using UnityEngine;

public class GrassBuilderTests
{
    [Test]
    public void AKeptBuilderMakesTheSamePatchWithNoGarbage()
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
        float reach = GrassPlan.Reach + GrassPlan.MovedBy;
        var b = new GrassPlan.Builder();
        var eye = plan.village + new Vector2(30f, 25f);
        b.Build(plan, heights, colors, n, step, eye, reach);
        long before = System.GC.GetAllocatedBytesForCurrentThread();
        var whole = GrassPlan.Near(plan, heights, colors, n, step, eye + new Vector2(6f, 0f), reach);
        long nearBytes = System.GC.GetAllocatedBytesForCurrentThread() - before;
        before = System.GC.GetAllocatedBytesForCurrentThread();
        b.Build(plan, heights, colors, n, step, eye + new Vector2(6f, 0f), reach);
        long keptBytes = System.GC.GetAllocatedBytesForCurrentThread() - before;
        TestContext.Out?.WriteLine($"a rebuild 6 m on: {whole.verts.Length} points, {whole.tris.Length / 3} triangles; made whole {nearBytes / 1024} KB, into the kept lists {keptBytes / 1024} KB (on a worker in the game)");
        Assert.AreEqual(whole.verts, b.verts.ToArray());
        Assert.AreEqual(whole.normals, b.normals.ToArray());
        Assert.AreEqual(whole.colors, b.colors.ToArray());
        Assert.AreEqual(whole.tris, b.tris.ToArray());
        Assert.Less(keptBytes, 4096, "no garbage once the lists have grown");
    }

    [Test]
    public void ThePatchIsLaidNearestFirstAndNoneIsLost()
    {
        var plan = IslandPlan.Home(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        var colors = new Color32[n * n];
        for (int k = 0; k < n * n; k++) heights[k] = 5f;
        var eye = plan.village + new Vector2(30f, 25f);
        float reach = GrassPlan.Reach;
        var patch = GrassPlan.Near(plan, heights, colors, n, step, eye, reach);
        var met = new System.Collections.Generic.HashSet<(int, int, int)>();
        float ring = (reach + 2f * step) / 64f, before = 0f;
        for (int t = 0; t < patch.tris.Length; t += 3)
        {
            var middle = (patch.verts[patch.tris[t]] + patch.verts[patch.tris[t + 1]] + patch.verts[patch.tris[t + 2]]) / 3f;
            float away = (new Vector2(middle.x, middle.z) - (eye - plan.centre)).magnitude;
            Assert.Greater(away, before - ring * 1.01f, "one far off is laid before one near by");
            before = Mathf.Max(before, away);
            Assert.IsTrue(met.Add((patch.tris[t], patch.tris[t + 1], patch.tris[t + 2])));
        }
        Assert.Greater(met.Count, 300);
    }

    [Test]
    public void OnlyGroundWhereNoBladeCanGrowIsLeftOut()
    {
        var plan = IslandPlan.Home(1);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        var colors = new Color32[n * n];
        for (int k = 0; k < n * n; k++) heights[k] = 1f + 3f * (k % n % 9) / 8f;
        var eye = plan.village + new Vector2(30f, 25f);
        var some = GrassPlan.Near(plan, heights, colors, n, step, eye, 20f);
        for (int k = 0; k < n * n; k++) heights[k] += 6f;
        var all = GrassPlan.Near(plan, heights, colors, n, step, eye, 20f);
        var kept = new System.Collections.Generic.HashSet<(float, float)>();
        foreach (var v in some.verts) kept.Add((v.x, v.z));
        var today = plan.Grown == null ? Vector2.zero : plan.AnchorShift;
        int left = 0;
        foreach (var v in all.verts)
        {
            if (kept.Contains((v.x, v.z))) continue;
            left++;
            Assert.LessOrEqual(LandLook.GreenAt(new Vector2(v.x, v.z) - today, v.y - 6f, 1f), GrassPlan.GreenFrom, "a blade could stand there");
        }
        Assert.Greater(left, 20);
    }
}
