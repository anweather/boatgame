// What a boat's next runner takes from the one before (#1360, #1361, #1362): the lashed course as NetBoat sends it, and her leaks (a reef's hole, the fire's, a ram's), so the machine that takes her over steers and floods as she did.
using NUnit.Framework;
using UnityEngine;

public class HandoverTests
{
    [Test]
    public void TheLashedCourseSentIsTheCourseTaken()
    {
        var (on, heading, byWheel) = PegPlan.Taken(PegPlan.Sent(true, 200f, false));
        Assert.IsTrue(on);
        Assert.AreEqual(200f, heading, 1e-4f);
        Assert.IsFalse(byWheel);

        (on, heading, byWheel) = PegPlan.Taken(PegPlan.Sent(true, 0f, true));
        Assert.IsTrue(on, "a course due north is still lashed");
        Assert.AreEqual(0f, heading, 1e-4f);
        Assert.IsTrue(byWheel, "the wheel's held course keeps skipping the land check");

        (on, _, byWheel) = PegPlan.Taken(PegPlan.Sent(false, 200f, true));
        Assert.IsFalse(on);
        Assert.IsFalse(byWheel);
    }

    [Test]
    public void TheNextRunnerLeaksAsSheDidAndKeepsTheReefsHoleUnderTheFire()
    {
        var d = BoatDesign.Ship;
        var hull = BoatFireTests.WaterOf(d);
        var body = new PlainBody { position = Vector3.up * 50f };
        var runner = new Bilge(d, hull);
        runner.holed += Bilge.HoledBy(4f);
        float reef = runner.holed;
        BoatFire.Give(runner, 3f);
        runner.Fought(2f);

        var next = new Bilge(d, hull);
        next.ShowLeaks(runner.Leaks);
        var fresh = new Bilge(d, hull);
        runner.Step(body, hull, 0.02f);
        next.Step(body, hull, 0.02f);
        fresh.Step(body, hull, 0.02f);
        TestContext.Out?.WriteLine($"the reef's hole {reef:0.00} L/s; in: the runner {runner.Inflow * 1000f:0.00} L/s, the next {next.Inflow * 1000f:0.00} L/s, one told nothing {fresh.Inflow * 1000f:0.00} L/s");
        Assert.That(reef, Is.GreaterThan(0f));
        Assert.AreEqual(runner.Inflow, next.Inflow, 1e-6f);
        Assert.That(next.Inflow, Is.GreaterThan(fresh.Inflow + 0.004f), "told nothing, she leaks only her seams");

        BoatFire.Give(next, 1f);
        Assert.AreEqual(reef, next.holed - next.burnt, 1e-4f, "the fire's leak worked out again on the next runner leaves the reef's hole");
        Assert.AreEqual(1f, next.burnt, 1e-4f);
    }
}
