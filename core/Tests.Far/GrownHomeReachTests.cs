// How far the grown home island is seen (C154): its tallest is its 300 m ridge, not today's 27 m hill, so it is looked for from as far as a ridge that high stands over the horizon; today's home is looked for as it was. How high its smoke stands is told without laying its village (#1818).
using NUnit.Framework;
using UnityEngine;

public class GrownHomeReachTests
{
    [Test]
    public void TheFarReachLooksFarEnoughForTheRidge()
    {
        var p = new IslandSeen(IslandPlan.MakeHome(1));
        var today = new IslandSeen(IslandPlan.MakeKeptHome(1));
        float tallest = Reach.Tallest(p);
        TestContext.Out?.WriteLine($"REACH: tallest {tallest:0} m (today's {Reach.Tallest(today):0}), looked for to {Reach.LooksTo(p, 2f):0} m (today's {Reach.LooksTo(today, 2f):0})");
        Assert.GreaterOrEqual(tallest, p.GrownHighest + Reach.PalmsTallest);
        Assert.Greater(tallest, 300f);
        Assert.Greater(Reach.LooksTo(p, 2f), Reach.LowSeenTo, "looked for further than any low island, as far as its ridge's top stands over the horizon");
        Assert.AreEqual(Reach.TallSeenTo, Reach.MostSeen(p), 0f, "seen as far as the tall islands");
        Assert.AreEqual(Reach.LowSeenTo, Reach.MostSeen(today), 0f);
        Assert.Greater(Reach.LooksTo(p, 2f), Reach.LooksTo(today, 2f) * 1.5f);
        Assert.AreEqual(Mathf.Max(today.peak, 4f) + Reach.PalmsTallest, Reach.Tallest(today), 0f, "today's home as it was");
    }

    [Test]
    public void HowFarHomeIsLookedForAsksNothingOfItsVillage()
    {
        var (shown, ground) = (FarSights.Shown, IslandPlan.VillageGroundOf);
        int laid = 0;
        try
        {
            FarSights.Shown = FarSightsShown.All;
            var home = new IslandSeen(IslandPlan.MakeHome(26, false, true));
            IslandPlan.VillageGroundOf = _ =>
            {
                laid++;
                return null;
            };
            var moved = home.Moved(new Vector2(42000f, 6000f));
            float tallest = Reach.Tallest(moved);
            Assert.AreEqual(0, laid, "the home village laid only to say how tall its island is");
            Assert.AreEqual(moved.Smoke.top, moved.SmokeTop, 0f);
            Assert.AreEqual(Mathf.Max(moved.Extent.peak, HearthSmokeTop), tallest - Reach.PalmsTallest, 1e-3f);
            Assert.AreEqual(1, laid, "its smoke itself still asks where its great tree stands");
        }
        finally
        {
            (FarSights.Shown, IslandPlan.VillageGroundOf) = (shown, ground);
        }
    }

    const float HearthSmokeTop = 260f;
}
