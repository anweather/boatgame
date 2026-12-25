// A split mast shared between machines (B511): the host's bits split and mend a copy's sails only when they change, so a strike the copy heard first stays split until the host's own bits say it was mended.
using NUnit.Framework;

public class SplitMastsTests
{
    static Sail[] Sails(int n)
    {
        var d = new BoatDesign { sailArea = 12f };
        var sails = new Sail[n];
        for (int m = 0; m < n; m++) sails[m] = new Sail(d);
        return sails;
    }

    [Test]
    public void TheBitsAreTheSplitMasts()
    {
        var sails = Sails(3);
        sails[0].SplitMast();
        sails[2].SplitMast();
        Assert.AreEqual(0b101, SplitMasts.Of(sails));
    }

    [Test]
    public void AStrikeHeardBeforeTheHostsBitsStaysSplit()
    {
        var sails = Sails(2);
        sails[1].SplitMast();
        SplitMasts.Show(sails, 0, 0);
        Assert.IsTrue(sails[1].Split);
        SplitMasts.Show(sails, 0, 0b10);
        Assert.IsTrue(sails[1].Split);
        Assert.AreEqual(0f, sails[1].area);
    }

    [Test]
    public void TheHostsBitsSplitAndMendACopy()
    {
        var sails = Sails(2);
        SplitMasts.Show(sails, 0, 0b01);
        Assert.IsTrue(sails[0].Split);
        Assert.IsFalse(sails[1].Split);
        SplitMasts.Show(sails, 0b01, 0);
        Assert.IsFalse(sails[0].Split);
        Assert.AreEqual(12f, sails[0].area);
    }
}
