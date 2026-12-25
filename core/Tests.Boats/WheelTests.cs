// The ship's wheel (B262): a hand on it turns the rudder at the wheel's own rate, hard over to hard over in a stated time, and it stays where it is left; under sail across a fresh wind with the wheel set and let go, the wheel holds for a minute and her heading's drift is read; the wheel turns a turn and a quarter each way, and the hand is on its rim where it is held, the rim turning through it.
using NUnit.Framework;
using UnityEngine;

public class WheelTests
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

    static CoreBoat Ship(out Hand hand)
    {
        var weather = new SeaWeather { windStrength = 2f, windToward = new Vector2(1f, 0f) };
        var waves = new SeaWaves();
        waves.Build(7, weather);
        var boat = new CoreBoat(BoatDesign.Ship, new OpenSea(waves), Vector3.zero, 0f) { wind = weather.Wind };
        hand = new Hand { Place = ShipPlan.Helm, HasTiller = true };
        boat.crew.Add(hand);
        boat.LayOnSea();
        foreach (var sail in boat.step.Sails)
        {
            sail.set = 1f;
            sail.sheet = 45f;
        }
        return boat;
    }

    static float Run(CoreBoat boat, Hand hand, float seconds, float until = float.NaN)
    {
        float t = 0f;
        for (int i = 0; i < Mathf.RoundToInt(seconds / CoreBody.PhysicsStep); i++)
        {
            boat.Tick();
            t += CoreBody.PhysicsStep;
            if (!float.IsNaN(until) && Mathf.Abs(boat.step.Rudder.angle - until) < 0.01f) return t;
        }
        return t;
    }

    static float Yaw(CoreBoat b)
    {
        var f = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up);
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
    }

    [Test]
    public void FromTheHelmEachHandReachesItsOwnSideOfTheRim()
    {
        foreach (float side in new[] { -1f, 1f })
        {
            var shoulder = ShipPlan.HelmEye + new Vector3(0.19f * side, -0.25f, 0f);
            var grip = ShipPlan.WheelGripBy(shoulder);
            Assert.Greater(grip.x * side, 0.3f);
            Assert.Less((grip - shoulder).magnitude, 0.72f);
            Assert.AreEqual(ShipPlan.WheelDiameter * 0.5f, (grip - ShipPlan.WheelHub).magnitude, 1e-4f);
        }
    }

    [Test]
    public void TheWheelGoesHardOverToHardOverInFiveSecondsAndTheTillerInUnderTwo()
    {
        var boat = Ship(out var hand);
        hand.Steer = -1f;
        Run(boat, hand, 10f);
        Assert.AreEqual(-Rudder.Most, boat.step.Rudder.angle, 0.01f);
        hand.Steer = 1f;
        float t = Run(boat, hand, 20f, Rudder.Most);
        float tiller = 2f * Rudder.Most / Rudder.TillerRate;
        TestContext.Out?.WriteLine($"B262 the wheel from hard over to port to hard over to starboard: {t:0.00} s (the tiller's rate: {tiller:0.00} s)");
        Assert.AreEqual(2f * Rudder.Most / Rudder.WheelRate, t, 0.1f);
        Assert.Greater(t, 2f * tiller);
    }

    [Test]
    [Category("Long")]
    public void LetGoTheWheelHoldsAMinuteAndHerHeadingIsRead()
    {
        var boat = Ship(out var hand);
        hand.Steer = 1f;
        Run(boat, hand, 5f / Rudder.WheelRate);
        hand.Steer = 0f;
        hand.HasTiller = false;
        Run(boat, hand, 30f);
        float set = boat.step.Rudder.angle, from = Yaw(boat);
        Run(boat, hand, 60f);
        float drift = Mathf.DeltaAngle(from, Yaw(boat));
        TestContext.Out?.WriteLine($"B262 the wheel set to {set:0.00} degrees of rudder and let go: a minute on {boat.step.Rudder.angle:0.00}; her heading moved {drift:0.0} degrees in the minute");
        Assert.AreEqual(5f, set, 0.2f);
        Assert.AreEqual(set, boat.step.Rudder.angle, 0.01f, "the wheel let go");
    }

    [Test]
    public void TheWheelTurnsATurnAndAQuarterEachWayAndTheHandStaysOnItsRim()
    {
        Assert.AreEqual(-ShipPlan.WheelTurnsOver * 360f, ShipPlan.WheelTurn(Rudder.Most, Rudder.Most), 1e-3f, "to starboard the wheel's top goes to starboard");
        for (float turn = -450f; turn <= 450f; turn += 7f)
        {
            var g = ShipPlan.WheelGrip(turn) - ShipPlan.WheelHub;
            Assert.AreEqual(ShipPlan.WheelHeldAt, Mathf.Atan2(g.y, g.x) * Mathf.Rad2Deg, 1e-3f, $"turned {turn}");
            Assert.AreEqual(ShipPlan.WheelDiameter * 0.5f, g.magnitude, 1e-4f, "on the rim");
        }
    }
}
