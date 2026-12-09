// Every test ground behind the one face (C143's overnight biomes): its heights and its water finite or no water over the whole drawn square and the apron out to the haze, so the scene draws every one.
using NUnit.Framework;
using UnityEngine;

public class BiomeGroundsTests
{
    [Test]
    public void EveryGroundsHeightIsFiniteOverTheSquareAndOutToTheHaze([Values("valley", "forest", "tundra", "mountain", "coastal", "field", "fjord")] string key)
    {
        var g = TestGrounds.Of(key);
        var lines = TestGround.Lines(16f, 1600f, 1.05f, g.Size);
        foreach (float x in lines)
            foreach (float z in lines)
            {
                float h = g.Height(x, z);
                Assert.IsFalse(float.IsNaN(h) || float.IsInfinity(h), $"{key} at ({x}, {z}): {h}");
                Assert.IsFalse(float.IsNaN(g.WaterAt(x, z)), $"{key}'s water at ({x}, {z})");
            }
    }

    [Test]
    public void AFaceIsDarkerAtItsFootAndAtTheWatersMarkThanAtItsTopAndFlatGroundIsNot()
    {
        float foot = TestGrounds.FaceShade(10f, 10f, 2f, 100f, 180f, 100f, -1000f);
        float top = TestGrounds.FaceShade(10f, 10f, 2f, 180f, 180f, 100f, -1000f);
        Assert.Less(foot, top - 0.3f, "darker toward the foot");
        Assert.AreEqual(1f, TestGrounds.FaceShade(10f, 10f, 0.2f, 100f, 180f, 100f, -1000f), 1e-5f, "flat ground untouched");
        Assert.Less(TestGrounds.FaceShade(10f, 10f, 2f, 150.5f, 160f, 140f, 150f), TestGrounds.FaceShade(10f, 10f, 2f, 150.5f, 160f, 140f, 100f), "the water's mark");
    }

    [Test]
    public void TheMountainsKrummholzAndTheFjordsJuniperLieAsLowMatsAllCutTheOneWay([Values("mountain", "fjord")] string key)
    {
        var mats = TestGrounds.Of(key).Scatter().trees.FindAll(t => t.kind == TestTreeKind.Mat);
        Assert.Greater(mats.Count, 20, "mats");
        foreach (var t in mats)
        {
            Assert.LessOrEqual(t.height, 0.9f, "low");
            Assert.Greater(t.crown * 2f, t.height, "wider than high");
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(t.turn, BiomeGrounds.Lee)), 45f, "cut by the one wind");
        }
    }
}
