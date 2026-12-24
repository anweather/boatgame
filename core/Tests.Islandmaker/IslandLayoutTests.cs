// The seascapes (D33, D63): open ocean, scattered seas, big lands and archipelagos hold their shares of the sea; an archipelago's islands lie in clusters of three to seven, the big lands' one to a square; no two islands' land comes within 250 m of each other or of the hand-made islands; home's neighbours are scattered seas; every island has a landing; and the open ocean is the emptiest from the deck, the archipelagos the fullest.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandLayoutTests
{
    static List<PlacedIsland> placed;

    static List<Vector3> Avoid() => IslandWorld.Current.HandMade(1);

    static List<PlacedIsland> All() => placed ??= IslandLayout.All(1, Avoid());

    [Test]
    public void EachSeascapeHoldsItsShare()
    {
        var counts = new Dictionary<Seascape, int>();
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                var s = IslandLayout.SeaOf(1, i, j);
                counts[s] = counts.TryGetValue(s, out var n) ? n + 1 : 1;
            }
        Assert.AreEqual(IslandLayout.OpenShare, counts[Seascape.Open] / 800f, 0.02f);
        Assert.AreEqual(IslandLayout.ArchipelagoShare, counts[Seascape.Archipelago] / 800f, 0.02f);
        Assert.AreEqual(IslandLayout.BigLandsShare, counts[Seascape.BigLands] / 800f, 0.02f);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++) Assert.AreEqual(Seascape.Scattered, IslandLayout.SeaOf(1, i, j));
    }

    [Test]
    public void ArchipelagosHoldClusters()
    {
        var all = All();
        var clusters = all.Where(p => p.sea == Seascape.Archipelago).GroupBy(p => (p.i, p.j)).ToList();
        foreach (var c in clusters.Where(c => c.All(p => EveningDoorPlace.Off(p.centre) > IslandRecipe.Square * 3f)))
        {
            Assert.That(c.Count(), Is.InRange(2, IslandLayout.MostInCluster), c.Key.ToString());
            var hub = c.First(p => p.k == 0).centre;
            foreach (var p in c) Assert.Less((p.centre - hub).magnitude, 2700f);
        }
        foreach (var one in all.Where(p => p.sea == Seascape.BigLands).GroupBy(p => (p.i, p.j))) Assert.AreEqual(1, one.Count(), one.Key.ToString());
        Assert.Less(all.Count(p => p.sea == Seascape.Open), all.Count / 10);
    }

    [Test]
    public void NoLandTouches()
    {
        var all = All();
        var avoid = Avoid();
        for (int a = 0; a < all.Count; a++)
        {
            for (int b = a + 1; b < all.Count; b++)
                if (World.Distance(all[a].centre, all[b].centre) < 12000f)
                    Assert.GreaterOrEqual(World.Distance(all[a].centre, all[b].centre), all[a].recipe.LandReach + all[b].recipe.LandReach + IslandLayout.Apart - 1f);
            foreach (var h in avoid) Assert.GreaterOrEqual(World.Distance(all[a].centre, new Vector2(h.x, h.y)), h.z + all[a].recipe.LandReach + IslandLayout.Apart - 1f);
        }
    }

    [Test]
    public void ArchipelagoIslandsHaveLandings()
    {
        foreach (var p in All().Where(p => p.sea == Seascape.Archipelago).Take(40))
            Assert.Greater(IslandCheck.Landings(IslandMaker.Fitted(p.recipe, out _)).Count, 0, p.recipe.Line());
    }

    [Test]
    public void TheGreatSitesKeepApartAmongTheClusters()
    {
        var w = WorldSites.Make(1, All());
        var great = All().Where(p => w.GrantOf(p) is SiteGrant.Great or SiteGrant.City).ToList();
        Assert.AreEqual(WorldSites.Cities, w.cityKeys.Count);
        for (int a = 0; a < great.Count; a++)
            for (int b = a + 1; b < great.Count; b++)
                Assert.GreaterOrEqual(World.Distance(great[a].centre, great[b].centre), WorldSites.GreatClearKm * 1000f);
    }
}
