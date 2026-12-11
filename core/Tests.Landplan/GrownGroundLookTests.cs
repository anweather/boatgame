// The grown home island's ground look (C159): nothing for today's island or the forest, so neither moves; on the grown island grass up the steep ridge, earth not beach sand above the shore, and the noise round today's middle.
using NUnit.Framework;
using UnityEngine;

public class GrownGroundLookTests
{
    const int Seed = 1;

    [Test]
    public void TodaysHomeAndTheForestHaveNone()
    {
        Assert.AreEqual(Vector4.zero, GrownGroundLook.Of(IslandPlan.MakeHome(Seed)));
        Assert.AreEqual(Vector4.zero, GrownGroundLook.Of(IslandPlan.MakeForest(Seed, IslandPlan.MakeHome(Seed))));
    }

    [Test]
    public void WithNoneTheSandIsAsItWas()
    {
        for (float x = -60f; x <= 60f; x += 7.3f)
            for (float y = 0f; y <= 20f; y += 2.5f)
                foreach (float up in new[] { 0.3f, 0.5f, 0.6f, 0.9f })
                {
                    var at = new Vector2(x, x * 0.7f + 3f);
                    Assert.AreEqual(LandLook.SandAt(at, y, up), LandLook.SandAt(Vector4.zero, at, y, up));
                    Assert.AreEqual(LandLook.SandAt(at, y, up), LandLook.SandOn(null, at, y, up));
                }
    }

    [Test]
    public void TheGrownIslandsLookHasItsAnchorShift()
    {
        var grown = new IslandWorld(new IslandOptions(homeGrown: true)).Home(Seed);
        var look = GrownGroundLook.Of(grown);
        Assert.AreEqual(GrownGroundLook.GrassSteeper, look.x);
        Assert.AreEqual(1f, look.y);
        Assert.AreEqual(grown.AnchorShift, new Vector2(look.z, look.w));
        Assert.AreNotEqual(Vector2.zero, grown.AnchorShift);
    }

    [Test]
    public void OnTheGrownIslandASteepSlopeHighUpIsNeverBeachSand()
    {
        var grown = new IslandWorld(new IslandOptions(homeGrown: true)).Home(Seed);
        var at = new Vector2(-511f, 305f) - grown.centre;
        float mostToday = 0f;
        for (float up = 0.3f; up <= 1f; up += 0.025f)
        {
            mostToday = Mathf.Max(mostToday, LandLook.SandAt(at, 104f, up));
            Assert.Less(LandLook.SandOn(grown, at, 104f, up), 0.01f, $"the grown island's sums call no slope sand 104 m up, upright {up}");
        }
        Assert.Greater(mostToday, 0.3f, "today's sums call some slope 104 m up sand: the flank drawn as a beach");
    }

    [Test]
    public void OnTheGrownIslandTheBeachIsStillSand()
    {
        var grown = new IslandWorld(new IslandOptions(homeGrown: true)).Home(Seed);
        var beach = grown.DockHead - grown.villageWay * 30f - grown.centre;
        Assert.Greater(LandLook.SandOn(grown, beach, 1f, 0.98f), 0.5f);
    }
}
