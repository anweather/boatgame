// The rudder stays where you leave it (B191): a hand on the tiller moves it while A or D is held and it stays there when the keys or the tiller are let go; the raft under sail in a steady wind with the tiller set and let go, its crew gone forward to the mast, holds the rudder where it was set, the sea and the wind still pushing the raft.
using NUnit.Framework;
using UnityEngine;

public class TillerTests
{
    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static CoreBoat Raft(out Hand hand, float level = 2f)
    {
        var weather = new SeaWeather { windStrength = level, windToward = new Vector2(1f, 0f) };
        var waves = new SeaWaves();
        waves.Build(7, weather);
        var boat = new CoreBoat(BoatDesign.Raft, new OpenSea(waves), Vector3.zero, 0f) { wind = weather.Wind };
        hand = new Hand { Place = new Vector3(0f, 0f, -1.2f), HasTiller = true };
        boat.crew.Add(hand);
        boat.LayOnSea();
        boat.step.Sail.set = 1f;
        boat.step.Sail.sheet = 70f;
        return boat;
    }

    static void Run(CoreBoat boat, float seconds)
    {
        for (int i = 0; i < Mathf.RoundToInt(seconds / CoreBody.PhysicsStep); i++) boat.Tick();
    }

    [Test]
    public void HoldingAOrDMovesTheTillerAndLettingGoLeavesItThere()
    {
        var boat = Raft(out var hand);
        hand.Steer = 1f;
        Run(boat, 10f / Rudder.TillerRate);
        hand.Steer = 0f;
        Run(boat, 1f);
        TestContext.Out?.WriteLine($"A held {10f / Rudder.TillerRate:0.00} s: the rudder at {boat.step.Rudder.angle:0.00} deg, set {boat.step.Rudder.set:0.00}");
        Assert.AreEqual(10f, boat.step.Rudder.angle, 0.3f);
        hand.HasTiller = false;
        Run(boat, 2f);
        Assert.AreEqual(10f, boat.step.Rudder.angle, 0.3f, "the tiller let go");
        hand.HasTiller = true;
        hand.Steer = -1f;
        Run(boat, 20f / Rudder.TillerRate);
        hand.Steer = 0f;
        Run(boat, 1f);
        TestContext.Out?.WriteLine($"taken up again and D held {20f / Rudder.TillerRate:0.00} s: the rudder at {boat.step.Rudder.angle:0.00} deg");
        Assert.AreEqual(-10f, boat.step.Rudder.angle, 0.3f, "steered from where it was left");
        hand.Steer = 1f;
        Run(boat, 3f);
        Assert.AreEqual(Rudder.Most, boat.step.Rudder.angle, 1e-3f, "no further than hard over");
    }

    [Test]
    [Category("Long")]
    public void SetTenDegreesAndLetGoTheTillerHoldsForAMinute()
    {
        var boat = Raft(out var hand);
        Run(boat, 15f);
        hand.Steer = 1f;
        Run(boat, 10f / Rudder.TillerRate);
        hand.Steer = 0f;
        hand.HasTiller = false;
        hand.Place = new Vector3(0f, 0f, BoatDesign.Raft.mastForward);
        float set = boat.step.Rudder.angle, least = float.MaxValue, most = float.MinValue, heading0 = boat.Yaw;
        float turned = 0f, last = heading0;
        for (int i = 0; i < Mathf.RoundToInt(60f / CoreBody.PhysicsStep); i++)
        {
            boat.Tick();
            least = Mathf.Min(least, boat.step.Rudder.angle);
            most = Mathf.Max(most, boat.step.Rudder.angle);
            turned += Mathf.DeltaAngle(last, boat.Yaw);
            last = boat.Yaw;
        }
        var free = Raft(out var freeHand);
        Run(free, 15f);
        freeHand.HasTiller = false;
        freeHand.Place = hand.Place;
        float freeFrom = free.Yaw, freeTurned = 0f, freeLast = freeFrom;
        for (int i = 0; i < Mathf.RoundToInt(60f / CoreBody.PhysicsStep); i++)
        {
            free.Tick();
            freeTurned += Mathf.DeltaAngle(freeLast, free.Yaw);
            freeLast = free.Yaw;
        }
        TestContext.Out?.WriteLine($"the tiller set to {set:0.00} deg and let go, the crew at the mast, a wind level 2 abeam: over a minute the rudder from {least:0.00} to {most:0.00} deg; the raft turned {turned:0} deg (+ to starboard; with the rudder amidships {freeTurned:0}), heading {boat.Yaw:0} at the end");
        Assert.AreEqual(10f, set, 0.3f);
        Assert.Less(most - set, 1f);
        Assert.Less(set - least, 1f);
    }
}
