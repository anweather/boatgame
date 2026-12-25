// The wind on a boat's hull (B287, B307): it pushes her hull and rigging as far as her sails are down (the user, 2026-11-24: counted always, she hardly worked to windward); from ahead it finds what her design says (the ship her beam over her length of what it finds abeam, every other boat the same as abeam). The ship in a great storm is judged over many starts in ShipInAStormTests (B338), in place of the one start this held.
using NUnit.Framework;
using UnityEngine;

public class HullWindTests
{
    sealed class Hand : ICrew
    {
        public Vector3 Place => Vector3.zero;
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static readonly BoatDesign[] All = { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Longship, BoatDesign.Ship };

    static Vector3 Felt(BoatDesign d, Vector3 wind, float set)
    {
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero) { wind = wind };
        boat.crew.Add(new Hand());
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
        Assert.AreEqual(ShipPlan.Breadth / ShipPlan.Length, BoatDesign.Ship.WindageAhead / BoatDesign.Ship.windage, 1e-4f, "the ship");
    }

    static float Drifted(BoatDesign d, float set, float seconds)
    {
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero, 90f) { wind = new Vector3(0f, 0f, 8f) };
        boat.step.SetAll(set);
        boat.LayOnSea();
        for (float t = 0f; t < seconds; t += CoreBody.PhysicsStep) boat.Tick();
        return boat.body.position.z;
    }

    [Test]
    public void ABoatLeftWithHerSailUpGoesDownwindAtLeastAsFastAsWithItDown()
    {
        foreach (var d in All)
        {
            float up = Drifted(d, 1f, 60f), down = Drifted(d, 0f, 60f);
            TestContext.Out?.WriteLine($"{d.name}: a minute in 8 m/s abeam, left with her sail up {up:0.0} m, left with it down {down:0.0} m");
            Assert.Greater(up, 3f, d.name + ": her crew see her go");
            Assert.GreaterOrEqual(up, down * 0.95f, d.name);
        }
    }

    [Test]
    public void ALooseSheetDrawsLittleAndNeverBreaksHerMast()
    {
        foreach (var d in All)
        {
            var sail = new Sail(d) { Spilled = true, Flaps = true };
            var body = new PlainBody { mass = d.mass };
            sail.Apply(body, new Vector3(0f, 0f, 20f), 0.02f);
            Assert.AreEqual(0.5f * 1.225f * 400f * d.sailArea * Sail.FlapDrag, sail.Force.magnitude, 1f, d.name);
            Assert.Greater(sail.Force.z, 0f, d.name + ": down the wind");
            var left = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero) { wind = new Vector3(37f, 0f, 0f) };
            left.step.SetAll(1f);
            left.LayOnSea();
            for (float t = 0f; t < 10f; t += CoreBody.PhysicsStep) left.Tick();
            Assert.IsFalse(left.step.MastBroken, d.name + ": a hurricane");
        }
    }
}
