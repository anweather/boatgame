using NUnit.Framework;

// A mate who sits waiting on a beach agrees to the hurry (#1662): with the rule off nothing changes; with it on a crew sitting aboard and a mate sitting ashore hurry, anyone on their feet stops it, a danger still stops it, and the open sea's top holds until land is 1 km off.
public class HurryAshoreTests
{
    const float Frame = 0.02f, Raft = BoatPace.Raft;

    static float After(bool on, int players, int aboard, int seated, int waiting, Hurry.Why why = Hurry.Why.None)
    {
        var hurry = new Hurry();
        for (int i = 0; i < 500; i++) HurryAshore.Step(hurry, on, players, aboard, seated, waiting, why, Frame, Hurry.Top);
        return hurry.Times;
    }

    [Test]
    public void ItIsOffUnlessAskedFor() => Assert.IsFalse(HurryAshore.On);

    [Test]
    public void AMateSittingAshoreLetsTheCrewHurryOnlyWithTheRuleOn()
    {
        Assert.AreEqual(1f, After(false, 3, 2, 2, 1));
        Assert.AreEqual(Hurry.Top, After(true, 3, 2, 2, 1), 1e-3f);
    }

    [Test]
    public void AnyoneNotSittingHoldsTheCommonPace()
    {
        Assert.AreEqual(1f, After(true, 3, 2, 2, 0), "the mate ashore is on their feet");
        Assert.AreEqual(1f, After(true, 3, 2, 1, 1), "one aboard stands");
        Assert.AreEqual(1f, After(true, 1, 0, 0, 1), "nobody aboard");
        Assert.AreEqual(1f, After(true, 3, 2, 2, 1, Hurry.Why.Land), "land ahead");
    }

    [Test]
    public void OnlyASittingMateOnDryLandWaits()
    {
        Assert.IsTrue(HurryAshore.Waits(true, true, false, false));
        Assert.IsFalse(HurryAshore.Waits(true, false, false, false));
        Assert.IsFalse(HurryAshore.Waits(true, true, true, false));
        Assert.IsFalse(HurryAshore.Waits(true, true, false, true));
        Assert.IsFalse(HurryAshore.Waits(false, true, false, false));
    }

    [Test]
    public void TheTopHoldsToAKilometreOffLandWhileOneWaits()
    {
        Assert.AreEqual(Hurry.OpenSea, HurryAshore.TopFor(true, 1, 1100f, float.PositiveInfinity, Raft));
        Assert.AreEqual(Hurry.Top, HurryAshore.TopFor(true, 1, 900f, float.PositiveInfinity, Raft));
        Assert.AreEqual(Hurry.Top, HurryAshore.TopFor(true, 1, 5000f, 500f, Raft), "a boat near");
        foreach (float land in new[] { 500f, 1500f, 2500f, 5000f })
        {
            Assert.AreEqual(Hurry.TopFor(land, 9000f, Raft), HurryAshore.TopFor(true, 0, land, 9000f, Raft), "nobody waits");
            Assert.AreEqual(Hurry.TopFor(land, 9000f, Raft), HurryAshore.TopFor(false, 1, land, 9000f, Raft), "the rule off");
        }
    }
}
