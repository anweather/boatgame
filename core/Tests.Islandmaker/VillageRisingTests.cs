// What stands of the new village when (S09): everyone under a sail from the first evening and under a roof at the end, for a crew that brings timber and one that brings none, the first the sooner; a home at a time, the old folk's first and none for a household that has not come; a household leaves its sail the moment its home is whole; the same at any moment however it is asked, and written and read back half built it goes on; the smoke moves from the camp to the village; and the works are the ladder's own, in its order.
using System.Linq;
using NUnit.Framework;

public class VillageRisingTests
{
    const double Day = 1200.0;

    static RisingDeeds Brings(int loads, int each = 4)
    {
        var d = new RisingDeeds().Land(5000.0);
        for (int k = 0; k < loads; k++) d.Bring(5000.0 + (k + 1) * Day, each);
        return d;
    }

    static double Housed(RisingDeeds d) => (VillageRising.At(1e7, d).things.Where(t => t.kind == RisingKind.Home).Max(t => t.done) - 5000.0) / Day;

    [Test]
    public void EveryoneIsHousedWithTimberBroughtAndWithNoneAndSoonerWithIt()
    {
        double with = Housed(Brings(6)), without = Housed(Brings(0));
        TestContext.Out?.WriteLine($"everyone under a roof on day {with:0.0} with timber, {without:0.0} without");
        Assert.Less(with, without - 3.0);
        Assert.That(with, Is.InRange(4.0, 10.0));
        Assert.That(without, Is.InRange(8.0, 20.0));
        foreach (var d in new[] { Brings(6), Brings(0) })
        {
            var end = VillageRising.At(1e7, d);
            Assert.IsTrue(end.EveryoneHoused);
            Assert.AreEqual(Settlement.HomeVillagePeople, end.PeopleHoused);
            Assert.IsTrue(end.things.All(t => t.Whole));
            Assert.IsFalse(Enumerable.Range(0, end.sails.Count).Any(end.SailUp), "the sails are down");
        }
    }

    [Test]
    public void EveryoneHasASailTheFirstEveningAndKeepsItUntilTheirHomeIsWhole()
    {
        var d = Brings(3);
        for (double at = 5000.0 + Day * 0.25; at < 5000.0 + 20.0 * Day; at += Day / 24.0)
        {
            var r = VillageRising.At(at, d);
            for (int i = 0; i < HomeVillageData.Huts.Length; i++)
                if (r.Landed(i)) Assert.IsTrue(r.Housed(i) || r.SailUp(r.Under(i)), $"household {i} with nothing over it on day {r.DaysSinceLanding:0.0}");
        }
    }

    [Test]
    public void AHomeAtATimeAndNeverBackwards()
    {
        var d = Brings(2);
        VillageRising before = null;
        for (double at = 4000.0; at < 5000.0 + 16.0 * Day; at += Day / 10.0)
        {
            var r = VillageRising.At(at, d);
            Assert.LessOrEqual(r.things.Count(t => t.Begun && !t.Whole), 1);
            if (before != null)
                for (int k = 0; k < r.things.Count; k++)
                {
                    Assert.GreaterOrEqual((int)r.things[k].stage, (int)before.things[k].stage, r.things[k].name);
                    Assert.GreaterOrEqual(r.things[k].share, before.things[k].share - 1e-4f);
                    if (before.things[k].Whole) Assert.AreEqual(before.things[k].done, r.things[k].done, 1e-6 * Day);
                }
            before = r;
        }
        Assert.AreEqual(HomeVillageData.Elders, before.things.First(t => t.kind == RisingKind.Home).which);
    }

    [Test]
    public void AHouseholdThatHasNotComeHasNoHomeRaisedAndOneThatComesLateHas()
    {
        const int others = ~(1 << HomeVillageData.Weaver);
        var stayed = new RisingDeeds().Land(0.0, others);
        var end = VillageRising.At(1e7, stayed);
        Assert.AreEqual(RisingStage.NotBegun, end.Home(HomeVillageData.Weaver));
        Assert.IsTrue(end.EveryoneHoused, "everyone who came");
        Assert.AreEqual(Settlement.HomeVillagePeople - 2, end.PeopleAshore);
        var late = VillageRising.At(1e7, stayed.Land(40.0 * Day, 1 << HomeVillageData.Weaver));
        Assert.Greater(late.Thing(RisingKind.Home, HomeVillageData.Weaver).done, 40.0 * Day);
        Assert.AreEqual(Settlement.HomeVillagePeople, late.PeopleHoused);
    }

    [Test]
    public void WrittenAndReadBackHalfBuiltItGoesOn()
    {
        var d = Brings(3);
        d.works = 0b101;
        d.saved = RisingDeeds.All & ~(1 << (int)SavedThing.Loom);
        double half = 5000.0 + 3.7 * Day;
        Assert.IsTrue(RisingDeeds.TryRead(d.Text, out var read));
        Assert.AreEqual(d.Text, read.Text);
        Assert.IsTrue(VillageRising.At(half, d).things.Exists(t => t.Begun && !t.Whole));
        d.Bring(half + 100.0, 5);
        read.Bring(half + 100.0, 5);
        foreach (double at in new[] { half, half + 0.3 * Day, half + 2.0 * Day, 1e7 })
            CollectionAssert.AreEqual(VillageRising.At(at, d).things.Select(t => (t.name, t.stage, t.share, t.done)), VillageRising.At(at, read).things.Select(t => (t.name, t.stage, t.share, t.done)));
        Assert.IsTrue(VillageRising.At(1e7, read).Thing(RisingKind.Remade, (int)SavedThing.Loom).Whole, "a loom left behind is made anew");
        Assert.IsTrue(RisingDeeds.TryRead("", out var none));
        Assert.IsFalse(VillageRising.At(1e7, none).FireLit);
        foreach (string bad in new[] { "rising0;0;0;;", "rising1;0;0;5;", "rising1;x;0;;", "rising1;0;0;NaN:1;" }) Assert.IsFalse(RisingDeeds.TryRead(bad, out _), bad);
    }

    [Test]
    public void TheSmokeGoesFromTheCampToTheVillage()
    {
        var d = Brings(6);
        bool camp = false, both = false;
        VillageRising r = null;
        for (double at = 4900.0; at < 5000.0 + 12.0 * Day; at += 60.0)
        {
            r = VillageRising.At(at, d);
            if (at < 5000.0) Assert.IsFalse(r.SmokeOverTheCamp || r.SmokeOverTheVillage);
            camp |= r.SmokeOverTheCamp && !r.SmokeOverTheVillage;
            both |= r.SmokeOverTheCamp && r.SmokeOverTheVillage;
            if (r.FireLit) Assert.IsTrue(r.SmokeOverTheCamp || r.SmokeOverTheVillage, "never without smoke");
        }
        Assert.IsTrue(camp && both && r.SmokeOverTheVillage && !r.SmokeOverTheCamp);
    }

    [Test]
    public void TheWorksAreTheLaddersOwnAndOnlyThosePaidForComeOver()
    {
        Assert.AreEqual(VillageWorks.Ladder.Length, NewVillage.Works);
        Assert.AreEqual(VillageWorks.Ladder.Length, VillageRising.WorkNames.Length);
        for (int k = 0; k < NewVillage.Works; k++)
        {
            string Plain(string s) => s.Replace("the ", "").Replace("'", "").Replace(" ", "").ToLowerInvariant();
            StringAssert.EndsWith(Plain(VillageRising.WorkNames[k]), VillageWorks.Ladder[k].work.ToString().ToLowerInvariant());
            StringAssert.EndsWith(NewVillage.WorkPiece(k).ToString(), VillageWorks.Ladder[k].work.ToString());
            Assert.AreEqual(VillageWorks.Ladder[k].goods.First(g => g.good == "timber").count, RisingSettings.Default.workTimber[k]);
        }
        var d = Brings(6);
        d.works = 0b11;
        CollectionAssert.AreEqual(new[] { 0, 1 }, VillageRising.At(1e7, d).things.Where(t => t.kind == RisingKind.Work).Select(t => t.which));
        Assert.IsEmpty(VillageRising.At(1e7, d, new RisingSettings { worksThatCome = 0 }).things.Where(t => t.kind == RisingKind.Work));
        Assert.AreEqual(new AskPace().DaySeconds, RisingSettings.Default.daySeconds);
    }
}
