// What washes ashore never lies by the village or on its dock's walk (B57, Strewn.ByTheVillage): on the starting island the village's middle, the dock's root and head and the walk between are no place for it; an island with no village has no such place, and the beach well away from the village is still open.
using NUnit.Framework;
using UnityEngine;

public class StrewnVillageTests
{
    [Test]
    public void NothingLiesByTheVillageOrOnItsDock()
    {
        var home = IslandPlan.Home(1);
        Assume.That(home.villageRound, Is.GreaterThan(0f), "the starting island has its village");
        Assert.IsTrue(Strewn.ByTheVillage(home, home.village), "the village's middle");
        Assert.IsTrue(Strewn.ByTheVillage(home, home.dockFrom), "the dock's root");
        Assert.IsTrue(Strewn.ByTheVillage(home, home.DockHead), "the dock's head");
        Assert.IsTrue(Strewn.ByTheVillage(home, Vector2.Lerp(home.dockFrom, home.DockHead, 0.5f)), "half way out the dock");
        Assert.IsFalse(Strewn.DrySand(home, home.village, out _, out _), "the village is no dry sand to strew on");
    }

    [Test]
    public void TheBeachAwayFromTheVillageIsOpen()
    {
        var home = IslandPlan.Home(1);
        var away = home.village - (home.DockHead - home.village).normalized * (home.villageRound * 1.7f + 30f);
        Assert.IsFalse(Strewn.ByTheVillage(home, away));
    }

    [Test]
    public void AnIslandWithNoVillageHasNoVillageToKeepOff()
    {
        int seen = 0;
        for (int i = -2; i <= 2; i++)
            for (int j = -2; j <= 2; j++)
            {
                var p = IslandPlan.For(1, i, j);
                if (p == null || p.villageRound > 0f) continue;
                Assert.IsFalse(Strewn.ByTheVillage(p, p.village));
                Assert.IsFalse(Strewn.ByTheVillage(p, p.Anchor));
                seen++;
            }
        Assert.Greater(seen, 0, "seed 1 has islands with no village");
    }
}
