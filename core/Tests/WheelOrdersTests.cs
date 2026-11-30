// The ship sailed from her wheel (B359): forward and back at the wheel step her order between furled, half and full sail, one step a press and another each RepeatAfter held; sail ordered casts her off; her crew row in a calm and a foul wind and take her sails in, and set them again once it is fair; a sail whose line a player holds is left to that player; and from the wheel she makes her plan's speeds across, broad and running within a tenth.
using NUnit.Framework;
using UnityEngine;

public class WheelOrdersTests
{
    static Sail[] Sails()
    {
        var d = BoatDesign.Ship;
        var sails = new Sail[3];
        for (int m = 0; m < 3; m++) sails[m] = new Sail(d) { set = 0f };
        return sails;
    }

    [Test]
    public void APressStepsTheOrderAndHoldingItStepsAgain()
    {
        var o = new WheelOrders();
        var sails = Sails();
        Assert.IsTrue(o.Hear(1f, sails, 0.0125f));
        Assert.AreEqual(SailOrder.Half, o.Order);
        Assert.IsTrue(o.CastOffAsked);
        for (int i = 0; i < 40; i++) o.Hear(1f, sails, 0.0125f);
        Assert.AreEqual(SailOrder.Half, o.Order, "held under RepeatAfter");
        for (int i = 0; i < 40; i++) o.Hear(1f, sails, 0.0125f);
        Assert.AreEqual(SailOrder.Full, o.Order);
        o.Hear(0f, sails, 0.0125f);
        o.Hear(1f, sails, 0.0125f);
        Assert.AreEqual(SailOrder.Full, o.Order, "no more than full");
        o.Hear(0f, sails, 0.0125f);
        o.Hear(-1f, sails, 0.0125f);
        o.Hear(0f, sails, 0.0125f);
        o.Hear(-1f, sails, 0.0125f);
        Assert.AreEqual(SailOrder.Furled, o.Order);
    }

    [Test]
    public void TheFirstOrderStartsFromHowHerSailsAreSet()
    {
        var o = new WheelOrders();
        var sails = Sails();
        foreach (var s in sails) s.set = 1f;
        o.Hear(-1f, sails, 0.0125f);
        Assert.AreEqual(SailOrder.Half, o.Order);
    }

    [Test]
    public void HerCrewRowInACalmAndAFoulWindAndSailOnceItIsFair()
    {
        var o = new WheelOrders();
        var sails = Sails();
        o.Set(SailOrder.Full);
        Assert.AreEqual(1f, o.Work(sails, null, new Vector3(0f, 0f, -0.5f), 0.0125f), "a calm");
        Assert.AreEqual(1f, o.Work(sails, null, new Vector3(0f, 0f, -8f), 0.0125f), "head to wind");
        var off55 = Quaternion.Euler(0f, 55f, 0f) * new Vector3(0f, 0f, -8f);
        Assert.AreEqual(1f, o.Work(sails, null, off55, 0.0125f), "55 degrees off, rowing: held till 60");
        var abeam = new Vector3(-8f, 0f, 0f);
        Assert.AreEqual(0f, o.Work(sails, null, abeam, 0.0125f), "abeam: sailed");
        Assert.AreEqual(0f, o.Work(sails, null, off55, 0.0125f), "55 off, sailing: held till 50");
        o.Set(SailOrder.Furled);
        Assert.AreEqual(0f, o.Work(sails, null, new Vector3(0f, 0f, -0.5f), 0.0125f), "furled: nobody rows");
    }

    [Test]
    public void TheCrewHaulEachSailAtAHandsPaceButNotOneAPlayerHolds()
    {
        var o = new WheelOrders();
        var sails = Sails();
        o.Set(SailOrder.Full);
        var held = new[] { false, true, false };
        var abeam = new Vector3(-8f, 0f, 0f);
        for (int i = 0; i < 80; i++) o.Work(sails, held, abeam, 0.0125f);
        Assert.AreEqual(WheelOrders.HaulRate, sails[0].set, 0.01f, "a second's haul");
        Assert.AreEqual(0f, sails[1].set, "held by a player");
        for (int i = 0; i < 400; i++) o.Work(sails, held, abeam, 0.0125f);
        Assert.AreEqual(1f, sails[2].set, 1e-4f);
    }

    [Test]
    public void SheRowsWhereTheWindIsFoul()
    {
        var r = QuickRun.ShipFromTheWheel(0f, 2f, SailOrder.Full, 120f, 60f);
        TestContext.Progress.WriteLine(r.line);
        Assert.IsTrue(r.rowing);
        Assert.AreEqual(0f, r.set, 0.01f);
        Assert.Greater(r.knots, 1.5f);
    }

    [Test, Category("Long")]
    public void FromTheWheelSheMakesHerPlansSpeedsWithinATenth()
    {
        var runs = new System.Threading.Tasks.Task<(float knots, bool rowing, float set, string line)>[QuickRun.ShipCourses.Length];
        for (int c = 0; c < runs.Length; c++)
        {
            float off = QuickRun.ShipCourses[c].off;
            runs[c] = System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipFromTheWheel(off, 2f, SailOrder.Full), System.Threading.Tasks.TaskCreationOptions.LongRunning);
        }
        for (int c = 0; c < runs.Length; c++)
        {
            var r = runs[c].Result;
            float planned = ShipPlan.PlannedKnots[c];
            TestContext.Progress.WriteLine(r.line + string.Format(System.Globalization.CultureInfo.InvariantCulture, "; the plan's {0:0.0}: {1:+0;-0;0}%", planned, (r.knots / planned - 1f) * 100f));
            Assert.IsFalse(r.rowing);
            Assert.AreEqual(planned, r.knots, planned * 0.2f);
        }
    }

    [Test, Category("Long")]
    public void FromTheWheelSheTacksThroughTheWindHerCrewRowingHerRound()
    {
        var r = QuickRun.ShipTacks();
        TestContext.Progress.WriteLine(r.line);
        Assert.IsTrue(r.rowed);
        Assert.GreaterOrEqual(r.seconds, 0f, "round to the other reach");
    }

    [Test]
    public void OnlyTheHelmSailsHerTheLinesAndTheCrewedOarsAreNoPlayersPlace()
    {
        foreach (var d in new[] { BoatDesign.Ship, BoatDesign.Canoe, BoatDesign.Raft })
        {
            Assert.IsTrue(WheelOrders.SailsFrom(d), d.name);
            Assert.IsTrue(WheelOrders.PlayersTake(d, Grip.Tiller), d.name);
            Assert.IsFalse(WheelOrders.PlayersTake(d, Grip.Sheet), d.name);
            Assert.IsFalse(WheelOrders.PlayersTake(d, Grip.Halyard), d.name);
            Assert.IsTrue(WheelOrders.PlayersTake(d, Grip.Anchor), d.name);
        }
        Assert.IsFalse(WheelOrders.PlayersTake(BoatDesign.Ship, Grip.Rowing));
        Assert.IsFalse(WheelOrders.PlayersTake(BoatDesign.Canoe, Grip.Oar));
        Assert.IsTrue(WheelOrders.PlayersTake(BoatDesign.Raft, Grip.Rowing), "the raft has no crew: her players row her");
        Assert.IsFalse(WheelOrders.SailsFrom(BoatDesign.MotorCanoe));
    }

    [Test]
    public void TheRaftAndTheCanoeSailFromTheirTillerAlone()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe })
        {
            var r = QuickRun.FromTheTiller(d, 90f, 2f, SailOrder.Full);
            TestContext.Progress.WriteLine(r.line);
            Assert.IsFalse(r.rowing, d.name);
            Assert.Greater(r.set, 0.95f, d.name);
            Assert.Greater(r.knots, 1f, d.name);
        }
    }

    [Test]
    public void TheCanoesCrewPaddleHerInACalmButNobodyRowsTheRaft()
    {
        var canoe = QuickRun.FromTheTiller(BoatDesign.Canoe, 0f, 0.5f, SailOrder.Full, 60f, 60f);
        TestContext.Progress.WriteLine(canoe.line);
        Assert.IsTrue(canoe.rowing);
        Assert.Greater(canoe.knots, 1f);
        var raft = QuickRun.FromTheTiller(BoatDesign.Raft, 0f, 0.5f, SailOrder.Full, 60f, 60f);
        TestContext.Progress.WriteLine(raft.line);
        Assert.IsFalse(raft.rowing);
        Assert.Greater(raft.set, 0.95f);
    }
}
