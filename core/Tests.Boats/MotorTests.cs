// The sailing test's motor over the stern (Motor): it pushes along the hull and only while its propeller is under the water, its push falls off toward its top speed, it goes astern on a throttle below 0, and turned with the tiller it steers a boat with no way on; a boat with no motor gets no push.
using NUnit.Framework;
using UnityEngine;

public class MotorTests
{
    static readonly System.Func<Vector3, float> Calm = _ => 0f;
    static readonly System.Func<Vector3, float> Trough = _ => -5f;

    static PlainBody Afloat(float speed = 0f) => new PlainBody { velocity = new Vector3(0f, 0f, speed) };

    static Motor Run(float throttle) => new Motor(BoatDesign.MotorCanoe) { throttle = throttle };

    [Test]
    public void FullThrottleFromAStandstillPushesAheadWithTheWholePush()
    {
        var motor = Run(1f);
        var body = Afloat();
        motor.Apply(body, Calm, 0f);
        Assert.True(motor.InWater);
        Assert.AreEqual(BoatDesign.MotorCanoe.motorPush, body.Force.z, 1f);
        Assert.AreEqual(0f, body.Force.x, 1e-3f);
        Assert.AreEqual(0f, body.Force.y, 1e-3f);
    }

    [Test]
    public void ItPushesAtTheSternUnderTheHull()
    {
        var d = BoatDesign.MotorCanoe;
        var body = Afloat();
        Run(1f).Apply(body, Calm, 0f);
        Assert.AreEqual(1, body.Pushes.Count);
        var at = body.Pushes[0].at;
        Assert.AreEqual(-d.length * 0.5f, at.z, 1e-3f);
        Assert.Less(at.y, -d.depth);
    }

    [Test]
    public void ThrownClearOfTheWaterItCoasts()
    {
        var motor = Run(1f);
        var body = Afloat();
        motor.Apply(body, Trough, 0f);
        Assert.False(motor.InWater);
        Assert.AreEqual(0, body.Pushes.Count);
    }

    [Test]
    public void ItsPushFallsOffTowardItsTopSpeed()
    {
        var d = BoatDesign.MotorCanoe;
        var slow = Afloat(d.motorSpeed * 0.25f);
        var half = Afloat(d.motorSpeed * 0.5f);
        var top = Afloat(d.motorSpeed);
        Run(1f).Apply(slow, Calm, 0f);
        Run(1f).Apply(half, Calm, 0f);
        Run(1f).Apply(top, Calm, 0f);
        Assert.Greater(slow.Force.z, half.Force.z);
        Assert.Greater(half.Force.z, top.Force.z);
        Assert.AreEqual(0f, top.Force.z, 1e-2f, "at its top speed it adds nothing");
    }

    [Test]
    public void ABelowZeroThrottleGoesAstern()
    {
        var body = Afloat();
        Run(-1f).Apply(body, Calm, 0f);
        Assert.Less(body.Force.z, 0f);
    }

    [Test]
    public void ItsTillerTurnsTheBowWithNoWayOn()
    {
        var starboard = Afloat();
        var port = Afloat();
        Run(1f).Apply(starboard, Calm, 20f);
        Run(1f).Apply(port, Calm, -20f);
        Assert.Greater(starboard.Torque.y, 0f, "the rudder's angle + turns the bow to starboard");
        Assert.Less(port.Torque.y, 0f);
        Assert.AreEqual(starboard.Torque.y, -port.Torque.y, 1e-2f);
    }

    [Test]
    public void AtIdleOrWithNoMotorThereIsNoPush()
    {
        var idle = Afloat();
        var idling = Run(0f);
        idling.Apply(idle, Calm, 0f);
        Assert.True(idling.InWater);
        Assert.AreEqual(0, idle.Pushes.Count);

        var canoe = Afloat();
        var none = new Motor(BoatDesign.Canoe) { throttle = 1f };
        none.Apply(canoe, Calm, 0f);
        Assert.False(none.InWater);
        Assert.AreEqual(0, canoe.Pushes.Count);
    }
}
