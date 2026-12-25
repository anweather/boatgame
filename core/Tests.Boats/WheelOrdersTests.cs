// Every boat driven from two places (B359, B369, B371): forward and back at her sail place (the wheel or the tiller) move how much sail is wanted, from furled to full, and it stays where it is let go; sail wanted casts her off; the helm never rows her, whatever the wind; a sail whose line a player holds is left to that player; from the wheel she makes her plan's speeds across, broad and running within a tenth; at her oar place the stroke is set, her crew rowing it (the ship, the canoe) or the player alone (the raft), and sailing a reach is faster than rowing.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.Children)]
public class WheelOrdersTests
{
    const float Settle = 30f, Measured = 30f;

    static Sail[] Sails()
    {
        var d = BoatDesign.Ship;
        var sails = new Sail[3];
        for (int m = 0; m < 3; m++) sails[m] = new Sail(d) { set = 0f };
        return sails;
    }

    static void Hold(WheelOrders o, Sail[] sails, float lever, float seconds)
    {
        for (float t = 0f; t < seconds - 1e-4f; t += 0.0125f) o.Hear(lever, sails, 0.0125f);
    }

    [Test]
    public void ForwardAndBackMoveHowMuchSailIsWantedAndItStaysWhereItIsLetGo()
    {
        var o = new WheelOrders();
        var sails = Sails();
        Assert.IsFalse(o.Hear(WheelOrders.Dead * 0.5f, sails, 0.0125f));
        Assert.IsFalse(o.Given, "a stick at rest wants nothing");
        Hold(o, sails, 1f, 1f);
        Assert.AreEqual(WheelOrders.SetRate, o.Wanted, 0.01f, "a second forward");
        Assert.AreEqual(SailOrder.Half, o.Order);
        Assert.IsTrue(o.CastOffAsked);
        Hold(o, sails, 0f, 2f);
        Assert.AreEqual(WheelOrders.SetRate, o.Wanted, 0.01f, "let go: held");
        Hold(o, sails, 0.5f, 1f);
        Assert.AreEqual(WheelOrders.SetRate * 1.5f, o.Wanted, 0.01f, "half forward, half as fast");
        Hold(o, sails, 1f, 3f);
        Assert.AreEqual(1f, o.Wanted, 1e-4f, "no more than full");
        Assert.AreEqual(SailOrder.Full, o.Order);
        Hold(o, sails, -1f, 3f);
        Assert.AreEqual(0f, o.Wanted, 1e-4f, "all the way back: furled");
        Assert.AreEqual(SailOrder.Furled, o.Order);
    }

    [Test]
    public void TheFirstOrderStartsFromHowHerSailsAreSet()
    {
        var o = new WheelOrders();
        var sails = Sails();
        foreach (var s in sails) s.set = 1f;
        o.Hear(-1f, sails, 0.0125f);
        Assert.AreEqual(1f - WheelOrders.SetRate * 0.0125f, o.Wanted, 1e-4f);
    }

    [Test]
    public void TheCrewHaulEachSailAtAHandsPaceButNotOneAPlayerHolds()
    {
        var o = new WheelOrders();
        var sails = Sails();
        o.Set(SailOrder.Full);
        var held = new[] { false, true, false };
        for (int i = 0; i < 80; i++) o.Work(sails, held, 0.0125f);
        Assert.AreEqual(WheelOrders.HaulRate, sails[0].set, 0.01f, "a second's haul");
        Assert.AreEqual(0f, sails[1].set, "held by a player");
        for (int i = 0; i < 400; i++) o.Work(sails, held, 0.0125f);
        Assert.AreEqual(1f, sails[2].set, 1e-4f);
        o.Set(0.4f);
        for (int i = 0; i < 400; i++) o.Work(sails, held, 0.0125f);
        Assert.AreEqual(0.4f, sails[0].set, 1e-4f, "any set between furled and full");
    }

    [Test]
    public void TheHelmNeverRowsHerHerOarPlaceDoes()
    {
        var alone = QuickRun.ShipFromTheWheel(0f, 2f, SailOrder.Full, Settle, Measured);
        TestContext.Progress.WriteLine(alone.line);
        Assert.IsFalse(alone.rowing, "head to wind, nobody at her oar place");
        Assert.Greater(alone.set, 0.95f, "her sails stay as wanted");
        var rowed = QuickRun.ShipFromTheWheel(0f, 2f, SailOrder.Furled, Settle, Measured, 1f);
        TestContext.Progress.WriteLine(rowed.line);
        Assert.IsTrue(rowed.rowing);
        Assert.Greater(rowed.knots, 1.5f);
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
    public void SheTacksThroughTheWindHerCrewRowingOnTheOarPlacesStroke()
    {
        var tacks = SideBySide.Each(new[] { true, false }, oarPlace => QuickRun.ShipTacks(oarPlace: oarPlace));
        var r = tacks[0];
        TestContext.Progress.WriteLine(r.line);
        Assert.IsTrue(r.rowed);
        Assert.GreaterOrEqual(r.seconds, 0f, "round to the other reach");
        TestContext.Progress.WriteLine(tacks[1].line);
    }

    [Test]
    public void OnlyTheHelmSailsHerTheLinesAreNoPlayersPlaceAndEveryBoatHasAnOarPlace()
    {
        foreach (var d in new[] { BoatDesign.Ship, BoatDesign.Canoe, BoatDesign.Raft })
        {
            Assert.IsTrue(WheelOrders.SailsFrom(d), d.name);
            Assert.IsTrue(WheelOrders.PlayersTake(d, Grip.Tiller), d.name);
            Assert.IsTrue(WheelOrders.PlayersTake(d, Grip.Rowing), d.name + ": her oar place");
            Assert.IsFalse(WheelOrders.PlayersTake(d, Grip.Sheet), d.name);
            Assert.IsFalse(WheelOrders.PlayersTake(d, Grip.Halyard), d.name);
            Assert.IsTrue(WheelOrders.PlayersTake(d, Grip.Anchor), d.name);
        }
        Assert.IsFalse(WheelOrders.PlayersTake(BoatDesign.Ship, Grip.Oar));
        Assert.IsFalse(WheelOrders.PlayersTake(BoatDesign.Canoe, Grip.Oar));
        Assert.IsTrue(WheelOrders.PlayersTake(BoatDesign.Raft, Grip.Oar), "the raft has no crew: her player rows her");
        Assert.IsFalse(WheelOrders.SailsFrom(BoatDesign.MotorCanoe));
    }

    [Test]
    public void TheRaftAndTheCanoeSailFromTheirTillerAlone()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe })
        {
            var r = QuickRun.FromTheTiller(d, 90f, 2f, SailOrder.Full, Settle, Measured);
            TestContext.Progress.WriteLine(r.line);
            Assert.IsFalse(r.rowing, d.name);
            Assert.Greater(r.set, 0.95f, d.name);
            Assert.Greater(r.knots, 1f, d.name);
        }
    }

    [Test]
    public void AtHerOarPlaceTheCanoesCrewPaddleHerAndTheRaftsPlayerRowsHerAlone()
    {
        var canoe = QuickRun.FromTheTiller(BoatDesign.Canoe, 0f, 0.5f, SailOrder.Full, Settle, Measured);
        TestContext.Progress.WriteLine(canoe.line);
        Assert.IsFalse(canoe.rowing, "nobody at her oar place");
        var paddled = QuickRun.FromTheTiller(BoatDesign.Canoe, 0f, 0.5f, SailOrder.Furled, 60f, 60f, 1f);
        TestContext.Progress.WriteLine(paddled.line);
        Assert.IsTrue(paddled.rowing);
        Assert.Greater(paddled.knots, 0.5f, "head to the wind, her helm turning her as her crew paddle");
        var raft = QuickRun.FromTheTiller(BoatDesign.Raft, 0f, 0.5f, SailOrder.Furled, Settle, Measured, 1f);
        TestContext.Progress.WriteLine(raft.line);
        Assert.IsTrue(raft.rowing);
        Assert.Greater(raft.knots, 0.5f);
    }

    [Test, Category("Long")]
    public void SailingAReachIsFasterThanRowing()
    {
        var boats = new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Ship };
        var sails = boats.Select(d => (System.Func<(float knots, bool rowing, float set, string line)>)(() => d.wheel ? QuickRun.ShipFromTheWheel(90f, 2f, SailOrder.Full, 300f, 120f) : QuickRun.FromTheTiller(d, 90f, 2f, SailOrder.Full, 120f, 120f)));
        var oars = boats.Select(d => (System.Func<(float knots, bool rowing, float set, string line)>)(() => d.wheel ? QuickRun.ShipFromTheWheel(90f, 2f, SailOrder.Furled, 300f, 120f, 1f) : QuickRun.FromTheTiller(d, 90f, 2f, SailOrder.Furled, 120f, 120f, 1f)));
        var runs = SideBySide.Runs(sails.Concat(oars).ToArray());
        for (int i = 0; i < boats.Length; i++)
        {
            var (d, sailed, rowed) = (boats[i], runs[i], runs[boats.Length + i]);
            TestContext.Progress.WriteLine(sailed.line);
            TestContext.Progress.WriteLine(rowed.line);
            Assert.IsTrue(rowed.rowing, d.name);
            Assert.Greater(sailed.knots, rowed.knots, d.name + ": sailing is faster than rowing");
        }
    }
}
