// An island's sites (D28): across the world's squares and every biome, no island has two great sites, majors stay within what its size allows, minors within their range, sites keep clear of each other, and every island has a draw worth the trip; the same island always gets the same sites; a city has its four quarters.
using System.Collections.Generic;
using NUnit.Framework;

[Category("Long")]
public class SiteTests
{
    static IEnumerable<IslandShape> Islands()
    {
        for (int j = -3; j <= 3; j++)
            for (int i = -4; i <= 4; i++)
                if (!(i == 0 && j == 0)) yield return IslandMaker.For(1, i, j);
        foreach (var b in Biomes.All)
            for (int k = 0; k < 3; k++) yield return IslandMaker.Fitted(IslandRecipe.Of(b, 500 + k * 61), out _);
    }

    [Test]
    public void EveryIslandKeepsTheSiteRules()
    {
        var profiles = new HashSet<IslandProfile>();
        foreach (var shape in Islands())
        {
            var plan = SitePlanner.Plan(shape);
            var faults = SiteRules.Faults(plan);
            Assert.IsEmpty(faults, shape.recipe.Line() + ": " + string.Join("; ", faults));
            Assert.LessOrEqual(plan.Count(SiteTier.Great), 1);
            Assert.IsNotNull(plan.draw, shape.recipe.Line());
            Assert.GreaterOrEqual(plan.Points, SiteRules.LeastPoints);
            profiles.Add(plan.profile);
        }
        Assert.AreEqual(3, profiles.Count, "barren, outposts and destinations all occur");
    }

    [Test]
    public void TheSameIslandGetsTheSameSites()
    {
        var a = SitePlanner.Plan(IslandMaker.For(1, 2, 1));
        var b = SitePlanner.Plan(IslandMaker.For(1, 2, 1));
        Assert.AreEqual(a.sites.Count, b.sites.Count);
        for (int k = 0; k < a.sites.Count; k++)
        {
            Assert.AreEqual(a.sites[k].Line(), b.sites[k].Line());
            Assert.AreEqual(a.sites[k].at, b.sites[k].at);
        }
    }

    [Test]
    public void TheDrawIsTheHighestTier()
    {
        foreach (var shape in Islands())
        {
            var plan = SitePlanner.Plan(shape);
            foreach (var s in plan.sites) Assert.LessOrEqual(s.type.tier, plan.draw.type.tier);
        }
    }

    [Test]
    public void ACityHasItsFourQuartersAndAPort()
    {
        var city = SiteTypes.Find("city");
        CollectionAssert.IsSubsetOf(new[] { "port", "commercial quarter", "residential quarter", "industrial quarter" }, city.parts);
        Assert.AreEqual(SiteTier.Great, city.tier);
        Assert.AreEqual(SiteNeed.Landing, city.need);
    }

    [Test]
    public void EveryTierHasSitesForAnyBiome()
    {
        foreach (var tier in new[] { SiteTier.Minor, SiteTier.Major, SiteTier.Great })
        {
            int any = 0;
            foreach (var t in SiteTypes.All)
                if (t.tier == tier && t.biomes.Length == 0) any++;
            Assert.Greater(any, tier == SiteTier.Minor ? 10 : 4, tier.ToString());
        }
    }
}
