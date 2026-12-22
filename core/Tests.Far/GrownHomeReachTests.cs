// How far the grown home island is seen (C154): its tallest is its 300 m ridge, not today's 27 m hill, so it is looked for from as far as a ridge that high stands over the horizon; today's home is looked for as it was.
using NUnit.Framework;
using UnityEngine;

public class GrownHomeReachTests
{
    [Test]
    public void TheFarReachLooksFarEnoughForTheRidge()
    {
        var p = new IslandSeen(IslandPlan.MakeGrownHome(1));
        var today = new IslandSeen(IslandPlan.MakeHome(1));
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
}
