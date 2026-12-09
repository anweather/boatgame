// What lies on the test ground (C143's overnight rounds): stones where water and slope put them, tussocks and rushes in the lush and wet grass, grass blades round the eye the same for any eye, nothing under the water, nothing evenly spaced, the same every time.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class TestGroundScatterTests
{
    static readonly TestGroundScatter scatter = TestGroundScatter.Make();

    [Test]
    public void StonesLieWhereWaterAndSlopePutThemAndTuftsWhereTheGrassIsWet()
    {
        int gully = 0, gullyStones = 0, flat = 0, flatStones = 0;
        foreach (var s in scatter.stones)
        {
            Assert.GreaterOrEqual(s.at.y, TestGround.Water - 0.15f, "no stone placed under the water");
            if (TestGround.Gullied(s.at.x, s.at.z) < -1f) gullyStones++;
            else if (s.at.z < 150f && TestGround.FromRiver(s.at.x, s.at.z) > TestGround.RiverReach) flatStones++;
        }
        for (float x = 0f; x < TestGround.Size; x += 2f)
            for (float z = 0f; z < TestGround.Size; z += 2f)
            {
                if (TestGround.Gullied(x, z) < -1f) gully++;
                else if (z < 150f && TestGround.FromRiver(x, z) > TestGround.RiverReach) flat++;
            }
        float inGullies = gullyStones / (gully * 4f), onTheFlat = flatStones / (flat * 4f);
        TestContext.Out?.WriteLine($"{scatter.stones.Count} stones, {scatter.tufts.Count} tufts; stones a square metre in the gullies {inGullies:0.000}, on the flat {onTheFlat:0.0000}");
        Assert.Greater(inGullies, onTheFlat * 5f, "stones gather in the gullies");
        int rushes = 0, byWater = 0;
        foreach (var t in scatter.tufts)
        {
            Assert.Greater(t.at.y, TestGround.Water, "no tuft in the water");
            if (t.kind == TestTuftKind.Rush) rushes++;
            if (TestGround.RiverAt(t.at.x, t.at.z).PastEdge < 6f) byWater++;
        }
        Assert.Greater(rushes, 200, "rushes");
        Assert.Greater(scatter.tufts.Count, 5000, "tussocks");
        Assert.Greater(byWater, 300, "tufts along the water");
    }

    [Test]
    public void NothingIsEvenlySpacedOrSizedAndItIsTheSameEveryTime()
    {
        var sizes = new List<float>();
        foreach (var s in scatter.stones) sizes.Add(s.size);
        sizes.Sort();
        Assert.Greater(sizes[sizes.Count * 99 / 100], sizes[sizes.Count / 2] * 3f, "many small stones, a few large");
        var again = TestGroundScatter.Make();
        Assert.AreEqual(scatter.stones.Count, again.stones.Count);
        Assert.AreEqual(scatter.tufts[100].at, again.tufts[100].at, "fixed, no seed");
    }

    [Test]
    public void GrassBladesStandOnTheGrassAndTheSameBladeStandsForAnyEye()
    {
        var a = TestGroundBlades.Around(new Vector2(214f, 140f), 20f);
        var b = TestGroundBlades.Around(new Vector2(214.8f, 140.6f), 20f);
        TestContext.Out?.WriteLine($"{a.Count} blades round the eye");
        Assert.Greater(a.Count, 20000, "a sward, not a few blades");
        var seen = new HashSet<Vector3>();
        foreach (var blade in b) seen.Add(blade.foot);
        int shared = 0, near = 0;
        foreach (var blade in a)
        {
            Assert.Greater(blade.foot.y, TestGround.Water, "no blade in the water");
            if (Vector2.Distance(new Vector2(blade.foot.x, blade.foot.z), new Vector2(214.8f, 140.6f)) > 4f) continue;
            near++;
            if (seen.Contains(blade.foot)) shared++;
        }
        Assert.Greater(shared, near * 0.95f, "where two eyes' grass overlaps it is the same grass");
    }
}
