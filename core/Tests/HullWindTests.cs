// The wind on a boat's hull (B287, B307): it pushes her hull and rigging as far as her sails are down (the user, 2026-11-24: counted always, she hardly worked to windward); from ahead it finds what her design says (the ship her beam over her length of what it finds abeam, every other boat the same as abeam); and in a great storm the ship left beam-on with nobody bailing is lost in 8 to 12 minutes, but lives the 12 minutes turned head to sea, on her sea anchor, or bailed.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HullWindTests
{
    public const float LostFrom = 480f, LostBy = 720f;

    static Vector3 Felt(BoatDesign d, Vector3 wind, float set)
    {
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero) { wind = wind };
        boat.step.SetAll(set);
        boat.Tick(CoreBody.PhysicsStep);
        return boat.body.InverseTransformDirection(boat.step.WindageForce);
    }

    [Test]
    public void TheWindPushesHerHullAsFarAsHerSailsAreDown()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Longship, BoatDesign.Ship })
        {
            var abeam = new Vector3(10f, 0f, 0f);
            var down = Felt(d, abeam, 0f);
            var half = Felt(d, abeam, 0.5f);
            var set = Felt(d, abeam, 1f);
            Assert.Greater(down.x, 0f, d.name + ": pushed downwind");
            Assert.AreEqual(down.x * 0.5f, half.x, Mathf.Abs(down.x) * 0.02f, d.name + ": half with her sails half set");
            Assert.AreEqual(0f, set.x, Mathf.Abs(down.x) * 0.001f, d.name + ": none with her sails set");
        }
    }

    [Test]
    public void FromAheadTheWindFindsHerHeadOnArea()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Longship, BoatDesign.Ship })
        {
            float abeam = Felt(d, new Vector3(10f, 0f, 0f), 0f).x;
            float ahead = -Felt(d, new Vector3(0f, 0f, -10f), 0f).z;
            TestContext.Out?.WriteLine($"{d.name}: {d.windage:0.0} m2 abeam, {abeam:0} N in 10 m/s abeam, {ahead:0} N ahead");
            Assert.AreEqual(d.WindageAhead / d.windage, ahead / abeam, 0.03f, d.name);
        }
        Assert.AreEqual(ShipPlan.Beam / ShipPlan.Length, BoatDesign.Ship.WindageAhead / BoatDesign.Ship.windage, 1e-4f, "the ship");
    }

    [Test]
    [Category("Long")]
    public void LeftBeamOnInAGreatStormSheIsLostAndHandledSheLives()
    {
        var jobs = Enumerable.Range(0, QuickRun.StormWays.Length).Select(w => System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipLeftInAStorm(w), System.Threading.Tasks.TaskCreationOptions.LongRunning)).ToArray();
        foreach (var j in jobs) TestContext.Out?.WriteLine(j.Result.line);
        var left = jobs[0].Result;
        Assert.IsFalse(left.lived, left.line);
        Assert.That(left.lostAt, Is.InRange(LostFrom, LostBy), left.line);
        foreach (var j in jobs.Skip(1)) Assert.IsTrue(j.Result.lived, j.Result.line);
    }
}
