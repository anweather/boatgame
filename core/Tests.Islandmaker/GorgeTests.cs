// Rivers, gorges and the rope bridge (D35): a river runs downhill to the sea; at a gorge the falls' lip stands about 20 m over the bridge's deck and the river lies about twice as far below, both in sight from the middle of the bridge; the bridge leaves the ground under it alone; a trail leads from a landing along the rim to the bridge; and a gorge site with no gorge becomes another major site, so no island promises what it lacks.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class GorgeTests
{
    static IEnumerable<IslandShape> Gorges()
    {
        int found = 0;
        for (int k = 0; k < 60 && found < 8; k++)
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(k % 2 == 0 ? "jungle" : "bamboo"), 300 + k * 17, k % 3 == 0 ? IslandScale.Huge : IslandScale.Large), out _);
            var plan = SitePlanner.Plan(shape, SiteGrant.Own);
            if (!plan.sites.Any(x => x.type.work == SiteWork.Gorge)) continue;
            IslandMaker.Shape(shape, plan);
            if (shape.gorge == null) continue;
            found++;
            yield return shape;
        }
    }

    [Test]
    public void TheFallsStandAboveTheBridgeAndTheRiverTwiceAsFarBelow()
    {
        int n = 0;
        foreach (var shape in Gorges())
        {
            var g = shape.gorge;
            Assert.GreaterOrEqual(g.aboveDeck, Gorge.LeastAbove, shape.recipe.Line());
            Assert.That(g.belowDeck / g.aboveDeck, Is.InRange(1.6f, 2.6f), shape.recipe.Line());
            Assert.IsTrue(Gorge.Sees(shape, Gorge.Eye(g), Gorge.Lip(g)), "the falls' lip in sight: " + shape.recipe.Line());
            Assert.IsTrue(Gorge.Sees(shape, Gorge.Eye(g), Gorge.Pool(g)), "the pool in sight: " + shape.recipe.Line());
            n++;
        }
        Assert.GreaterOrEqual(n, 5);
    }

    [Test]
    public void TheBridgeSpansTheGorgeAndLeavesTheGroundAlone()
    {
        foreach (var shape in Gorges())
        {
            var g = shape.gorge;
            var bridge = shape.ways.Single(w => w.kind == WayKind.Bridge);
            Assert.That((g.bridgeA - g.bridgeB).magnitude, Is.InRange(15f, 90f));
            var middle = (g.bridgeA + g.bridgeB) * 0.5f;
            Assert.Less(shape.Height(middle), g.deck - g.belowDeck * 0.8f, "the gorge is open under the bridge");
            Assert.AreEqual(shape.Height(middle), bridge.Apply(middle, shape.Height(middle)));
            Assert.AreEqual(IslandGround.River, shape.GroundAt(middle, 1f));
        }
    }

    [Test]
    public void ARiverRunsDownhillToTheSea()
    {
        foreach (var shape in Gorges())
        {
            var r = shape.gorge.river;
            for (int k = 1; k < r.Count; k++) Assert.LessOrEqual(r[k].bed, r[k - 1].bed + 1e-3f);
            Assert.LessOrEqual(r[r.Count - 1].bed, 0.5f);
        }
    }

    [Test]
    public void ATrailLeadsAlongTheRimToTheBridge()
    {
        foreach (var shape in Gorges())
        {
            var g = shape.gorge;
            var paths = shape.ways.Where(w => w.kind == WayKind.Path).ToList();
            Assert.IsTrue(paths.Any(w => Mathf.Min((new Vector2(w.points[w.points.Count - 1].x, w.points[w.points.Count - 1].z) - g.bridgeA).magnitude, (new Vector2(w.points[w.points.Count - 1].x, w.points[w.points.Count - 1].z) - g.bridgeB).magnitude) < 12f), "the rim walk reaches the bridge");
            Assert.IsTrue(paths.Any(w => (new Vector2(w.points[w.points.Count - 1].x, w.points[w.points.Count - 1].z) - g.rimWalkFrom).magnitude < 12f), "a trail reaches the rim");
            Assert.IsTrue(IslandCheck.Fit(shape));
        }
    }

    [Test]
    public void AGorgeSiteWithNoGorgeBecomesAnother()
    {
        for (int k = 0; k < 60; k++)
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(k % 2 == 0 ? "jungle" : "pines"), 300 + k * 17), out _);
            var plan = SitePlanner.Plan(shape, SiteGrant.Own);
            IslandMaker.Shape(shape, plan);
            Assert.AreEqual(shape.gorge != null, plan.sites.Any(x => x.type.work == SiteWork.Gorge), shape.recipe.Line());
            Assert.IsEmpty(SiteRules.Faults(plan), shape.recipe.Line());
        }
    }
}
