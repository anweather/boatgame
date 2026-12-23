// The near isle (#1571, D61): the village's ground kept in it to the centimetre and met by the isle's own without a step, one way in by the reef's gap to the beach that faces home, out of the wind both ways along the home belts, deep water at the edge of its square, its reach the reach the islands' plan keeps clear, and the ground a maker is handed the ground the isle has.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class NearIsleTests
{
    static NearIsle Isle => NearIsle.Isle;

    [Test]
    public void TheVillagesGroundIsKeptToTheCentimetre()
    {
        var site = Isle.site;
        var handed = Isle.VillageGround(1);
        float worst = 0f, worstHanded = 0f;
        int count = 0;
        for (float x = site.keptMin.x; x <= site.keptMax.x; x += 0.7f)
            for (float z = site.keptMin.y; z <= site.keptMax.y; z += 0.7f)
            {
                var s = new Vector2(x, z);
                if (site.Outside(s) > -0.01f) continue;
                count++;
                worst = Mathf.Max(worst, Mathf.Abs(Isle.Height(site.ToIsland(s)) - NearVillageGround.Height(x, z)));
                worstHanded = Mathf.Max(worstHanded, Mathf.Abs(handed.Height(x, z) - NearVillageGround.Height(x, z)));
            }
        TestContext.Out?.WriteLine($"{count} heights in the kept ground, the worst {worst * 1000f:0.000} mm off the village's own on the isle, {worstHanded * 1000f:0.000} mm as handed to its maker");
        Assert.Greater(count, 15000);
        Assert.Less(worst, 0.01f);
        Assert.Less(worstHanded, 0.01f);
    }

    [Test]
    public void TheIsleMeetsTheVillagesGroundWithoutAStep()
    {
        var site = Isle.site;
        float steepest = 0f;
        foreach (float grow in new[] { -0.5f, 0.5f, 8f, 16f, 24f, site.blend - 0.5f, site.blend + 0.5f })
            foreach (var p in site.Outline(1f, grow))
                foreach (var way in new[] { Vector2.right, Vector2.up })
                    steepest = Mathf.Max(steepest, Mathf.Abs(Isle.Height(p + way * 0.25f) - Isle.Height(p - way * 0.25f)) / 0.5f);
        TestContext.Out?.WriteLine($"the steepest ground over the blend rises {steepest:0.00} m a metre");
        Assert.Less(steepest, HillPath.Walkable, "ground a player walks up");
        var handed = Isle.VillageGround(1);
        for (float d = 1f; d < site.blend + 20f; d += 3f)
            Assert.AreEqual(Isle.Height(site.ToIsland(new Vector2(site.keptMax.x + d, 0f))), handed.Height(site.keptMax.x + d, 0f), 0.01f, "past the kept ground too the maker is handed the isle's own");
    }

    [Test]
    public void OneLandingByTheReefsGapFacesHomeAndARaftFloatsAllTheWayIn()
    {
        var landings = IslandCheck.Landings(Isle.shape);
        Assert.AreEqual(1, landings.Count, "the reef closes every other way in");
        var l = landings[0];
        Assert.Less(Mathf.Abs(Mathf.DeltaAngle(l.bearing, NearIsle.HomeBearing)), 3.1f);
        var site = Isle.site.ToSite(l.shore);
        var way = IslandShape.Compass(NearIsle.HomeBearing);
        float shore = Isle.site.ToIsland(new Vector2(0f, NearVillageGround.Shore)).magnitude, shoalest = float.MinValue, wide = 0f;
        for (float t = shore + 24f; t < NearIsle.Half; t += 0.5f) shoalest = Mathf.Max(shoalest, Isle.Height(way * t));
        var across = new Vector2(way.y, -way.x);
        for (float side = -1f; side <= 1f; side += 2f)
            for (float w = 0f; w < 60f; w += 0.25f)
            {
                bool deep = true;
                for (float t = shore + 60f; t < NearIsle.Half - 10f; t += 1f) deep &= Isle.Height(way * t + across * (side * w)) < -IslandCheck.Draft;
                if (!deep) break;
                wide += 0.25f;
            }
        TestContext.Out?.WriteLine($"in at {l.bearing:0} degrees over {l.arc:0}, ashore {(site - new Vector2(0f, NearVillageGround.Shore)).magnitude:0.0} m from the beach's middle; {-shoalest:0.0} m deep or more to 24 m off, the gap {wide:0} m wide at a boat's draft");
        Assert.Less((site - new Vector2(0f, NearVillageGround.Shore)).magnitude, 10f);
        Assert.Less(shoalest, -IslandCheck.Draft);
        Assert.Greater(wide, 20f);
    }

    [Test]
    public void DeepWaterLiesAtTheEdgeOfItsSquareAndTheIsleIsFit()
    {
        float edge = float.MinValue, reach = 0f, highest = 0f;
        for (float t = -NearIsle.Half; t <= NearIsle.Half; t += 2f)
            foreach (var p in new[] { new Vector2(t, NearIsle.Half), new Vector2(t, -NearIsle.Half), new Vector2(NearIsle.Half, t), new Vector2(-NearIsle.Half, t) })
                edge = Mathf.Max(edge, Isle.Height(p));
        for (float x = -NearIsle.Half; x <= NearIsle.Half; x += 2f)
            for (float z = -NearIsle.Half; z <= NearIsle.Half; z += 2f)
            {
                float h = Isle.Height(new Vector2(x, z));
                highest = Mathf.Max(highest, h);
                if (h > -5f) reach = Mathf.Max(reach, new Vector2(x, z).magnitude);
            }
        TestContext.Out?.WriteLine($"the shoalest water at its square's edge {-edge:0.0} m deep; nothing shoaler than 5 m lies past {reach:0} m; highest {highest:0.0} m");
        Assert.Less(edge, -6f);
        Assert.Less(reach, IslandPlan.NearIsleReach, "the reach the islands' plan keeps the others off");
        Assert.AreEqual(NearIsle.Half, IslandPlan.NearIsleHalf);
        Assert.That(highest, Is.InRange(15f, 40f), "a small isle");
        Assert.IsTrue(IslandCheck.Fit(Isle.shape, out var faults), string.Join("; ", faults));
    }

    [Test]
    public void ItsBeachFacesHome()
    {
        Assert.Less(Mathf.Abs(Mathf.DeltaAngle(IslandPlan.NearIsleBearing + 180f, NearIsle.HomeBearing)), 0.1f);
    }

    [Test]
    public void AnIslandWithNoSiteGroundIsAsItWas()
    {
        var recipe = NearIsle.Recipe();
        var bare = new IslandShape(recipe);
        var site = Isle.site;
        for (float b = 0f; b < 360f; b += 7f)
            for (float t = 10f; t < NearIsle.Half; t += 9f)
            {
                var p = IslandShape.Compass(b) * t;
                if (site.Reaches(p)) continue;
                Assert.AreEqual(bare.Height(p), Isle.Height(p), "past the blend the isle is its recipe's");
            }
    }
}
