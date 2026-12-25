// The boat's force-makers on a plain body (T13): the sail, the oars, the rudder, the motor and the anchor each push as set cases work out by hand, where they should and as often.
using NUnit.Framework;
using UnityEngine;

public class BoatForceTests
{
    const float Step = 0.02f;
    static readonly float Root2 = Mathf.Sqrt(0.5f);

    static void Near(Vector3 expected, Vector3 actual, float within)
    {
        Assert.AreEqual(expected.x, actual.x, within, "x");
        Assert.AreEqual(expected.y, actual.y, within, "y");
        Assert.AreEqual(expected.z, actual.z, within, "z");
    }

    [Test]
    public void AWindFromAsternKeepsTheSailOnTheSideItWasUntilItIsSquaredAgain()
    {
        var sail = new Sail(BoatDesign.Raft) { sheet = 45f };
        var body = new PlainBody { mass = 820f };
        for (int i = 0; i < 60; i++) sail.Apply(body, new Vector3(-5f, 0f, 0f), Step);
        Assert.Less(sail.Boom, -40f, "a beam wind from the right swings her sail to the left");
        var astern = new Vector3(0.5f, 0f, 5f);
        for (int i = 0; i < 60; i++) sail.Apply(body, astern, Step);
        Assert.Less(sail.Boom, 0f, "a wind from nearly astern on the other quarter leaves it where it was");
        sail.Square();
        Assert.AreEqual(0f, sail.Boom);
        for (int i = 0; i < 60; i++) sail.Apply(body, astern, Step);
        Assert.Greater(sail.Boom, 40f, "squared, it swings to the side that wind wants");
    }

    [Test]
    public void ASquareSailOnABeamReachDrivesAheadAndPushesToLeeward()
    {
        var sail = new Sail(BoatDesign.Raft) { sheet = 45f };
        sail.Show(-45f);
        var body = new PlainBody { mass = 820f };
        sail.Apply(body, new Vector3(-5f, 0f, 0f), Step);

        float q = 0.5f * 1.225f * 25f, normal = q * BoatDesign.Raft.sailArea * 1.15f, along = q * BoatDesign.Raft.sailArea * 0.05f;
        Assert.AreEqual(-45f, sail.Boom, 1e-4f);
        Assert.AreEqual(45f, sail.AngleOfAttack, 1e-3f);
        Assert.AreEqual(2, body.Pushes.Count, "the cloth's push at the sail, the rest of its drive at her middle");
        Near(new Vector3(-normal * Root2 - along, 0f, normal * Root2 * Sail.Drives), body.Force, 0.05f);
        Near(sail.Force, body.Pushes[0].force, 0f);
        Near(new Vector3(0f, 1.9f, BoatDesign.Raft.mastForward), body.Pushes[0].at, 1e-5f);
        Assert.AreEqual(149.43f * Sail.Drives, body.Force.z, 0.05f);
    }

    [Test]
    public void ASailTurnsWithItsBoat()
    {
        var sail = new Sail(BoatDesign.Raft) { sheet = 45f };
        sail.Show(-45f);
        var body = new PlainBody { mass = 820f, rotation = Quaternion.Euler(0f, 90f, 0f), position = new Vector3(10f, 0f, -4f) };
        sail.Apply(body, new Vector3(0f, 0f, 5f), Step);

        float q = 0.5f * 1.225f * 25f, normal = q * BoatDesign.Raft.sailArea * 1.15f, along = q * BoatDesign.Raft.sailArea * 0.05f;
        Near(new Vector3(normal * Root2 * Sail.Drives, 0f, normal * Root2 + along), body.Force, 0.01f);
        Near(new Vector3(10f + BoatDesign.Raft.mastForward, 1.9f, -4f), body.Pushes[0].at, 1e-4f);
    }

    [Test]
    public void ASailRunningBeforeTheWindPushesAhead()
    {
        var sail = new Sail(BoatDesign.Raft) { sheet = 88f };
        sail.Show(88f);
        var body = new PlainBody { mass = 820f };
        sail.Apply(body, new Vector3(0f, 0f, 5f), Step);

        float q = 0.5f * 1.225f * 25f, rad = 88f * Mathf.Deg2Rad;
        float normal = q * BoatDesign.Raft.sailArea * 1.15f;
        Assert.AreEqual(88f, sail.AngleOfAttack, 1e-3f);
        Near(new Vector3(Mathf.Cos(rad) * normal, 0f, (Mathf.Sin(rad) * normal + q * BoatDesign.Raft.sailArea * 0.05f) * Sail.Drives), body.Force, 0.01f);
    }

    [Test]
    public void ASailPushesNothingSpilledFurledOrMovingWithTheWind()
    {
        var wind = new Vector3(-5f, 0f, 0f);
        var spilled = new Sail(BoatDesign.Raft) { Spilled = true };
        var furled = new Sail(BoatDesign.Raft) { set = 0f };
        var withIt = new Sail(BoatDesign.Raft);
        var a = new PlainBody();
        var b = new PlainBody();
        var c = new PlainBody { velocity = wind };
        spilled.Apply(a, wind, Step);
        furled.Apply(b, wind, Step);
        withIt.Apply(c, wind, Step);

        Assert.AreEqual(0, a.Pushes.Count + b.Pushes.Count + c.Pushes.Count);
        Assert.AreEqual(Vector3.zero, spilled.Force);
        Assert.AreEqual(0f, spilled.AngleOfAttack);
    }

    [Test]
    public void AStrokeAtItsHardestPushesEachSideAhead()
    {
        var oars = new Oars(BoatDesign.Canoe) { port = 1f, starboard = 1f };
        var body = new PlainBody { mass = 260f };
        oars.Apply(body, -0.21f, 1.3f / 4f);

        float perSide = 130f * Oars.Pulls * 2f * 0.5f * 1.85f;
        Assert.AreEqual(0.25f, oars.Stroke, 1e-5f);
        Assert.AreEqual(2, body.Pushes.Count);
        Near(new Vector3(0f, 0f, perSide), body.Pushes[0].force, 1e-3f);
        Near(new Vector3(-0.4f, -0.21f, 0f), body.Pushes[0].at, 1e-5f);
        Near(new Vector3(0.4f, -0.21f, 0f), body.Pushes[1].at, 1e-5f);
        Near(new Vector3(0f, 0f, 2f * perSide), body.Force, 1e-3f);
    }

    [Test]
    public void AStrokeGripsLessAtSpeedAndPushesAlongTheTurnedHull()
    {
        var oars = new Oars(BoatDesign.Canoe) { port = 1f, starboard = 1f };
        var body = new PlainBody { mass = 260f, rotation = Quaternion.Euler(0f, 90f, 0f), velocity = new Vector3(1.7f, 0f, 0f) };
        oars.Apply(body, 0f, 1.3f / 4f);

        float perSide = 130f * Oars.Pulls * 2f * 0.5f * 1.85f * (1f - 1.7f / (3.4f * HullWater.Swiftness));
        Near(new Vector3(2f * perSide, 0f, 0f), body.Force, 1e-2f);
    }

    [Test]
    public void OneSidePullingAndTheOtherBackingTurnsOnTheSpot()
    {
        var oars = new Oars(BoatDesign.Canoe) { port = 1f, starboard = -1f };
        var body = new PlainBody { mass = 260f };
        oars.Apply(body, 0f, 1.3f / 4f);

        float perSide = 130f * Oars.Pulls * 2f * 0.5f * 1.85f;
        Near(Vector3.zero, body.Force, 1e-3f);
        Assert.AreEqual(2f * 0.4f * perSide, body.Torque.y, 1e-2f);
    }

    [Test]
    public void InShallowWaterTheOarsBearOnTheBedAndShoveHarder()
    {
        var shallow = new Oars(BoatDesign.Raft) { port = -1f, starboard = -1f };
        var deep = new Oars(BoatDesign.Raft) { port = -1f, starboard = -1f };
        var onBed = new PlainBody { mass = 895f };
        var afloat = new PlainBody { mass = 895f };
        shallow.Apply(onBed, -0.2f, 2.2f / 4f, at => 0.5f);
        deep.Apply(afloat, -0.2f, 2.2f / 4f, at => 5f);

        float perSide = 150f * Oars.Pulls * 2f * 0.5f * 1.85f;
        Near(new Vector3(0f, 0f, -2f * perSide), afloat.Force, 1e-2f);
        Near(new Vector3(0f, 0f, -2f * perSide * Oars.PoleBy), onBed.Force, 1e-2f);
    }

    [Test]
    public void PolingNeverPushesLessThanRowing()
    {
        foreach (float speed in new[] { 0f, 0.5f, 1f, 1.5f, 2f, 2.5f })
        {
            var poled = new PlainBody { mass = 895f, velocity = new Vector3(0f, 0f, speed) };
            var rowed = new PlainBody { mass = 895f, velocity = new Vector3(0f, 0f, speed) };
            new Oars(BoatDesign.Raft) { port = 1f, starboard = 1f }.Apply(poled, -0.2f, 2.2f / 4f, at => 0.3f);
            new Oars(BoatDesign.Raft) { port = 1f, starboard = 1f }.Apply(rowed, -0.2f, 2.2f / 4f);
            Assert.GreaterOrEqual(poled.Force.z, rowed.Force.z - 1e-3f, $"at {speed} m/s");
        }
    }

    [Test]
    public void OarsAtRestPushNothingAndTheStrokeStartsAgain()
    {
        var oars = new Oars(BoatDesign.Canoe) { port = 1f, starboard = 1f };
        var body = new PlainBody();
        oars.Apply(body, 0f, 0.5f);
        oars.port = oars.starboard = 0f;
        body.Pushes.Clear();
        oars.Apply(body, 0f, 0.5f);

        Assert.AreEqual(0, body.Pushes.Count);
        Assert.AreEqual(0f, oars.Stroke);
    }

    [Test]
    public void TheRudderAmidshipsOnlyDrags()
    {
        var rudder = new Rudder(BoatDesign.Raft);
        var body = new PlainBody { mass = 820f, velocity = new Vector3(0f, 0f, 2f) };
        rudder.Apply(body, Vector3.zero);

        Assert.AreEqual(1, body.Pushes.Count);
        Near(new Vector3(0f, 0f, -0.5f * 1025f * 4f * BoatDesign.Raft.rudderArea * Rudder.Profile), body.Force, 1e-3f);
        Near(new Vector3(0f, -0.32f, -2f), body.Pushes[0].at, 1e-5f);
    }

    [Test]
    public void TheRudderOverAtSpeedTurnsTheBowToStarboard()
    {
        var rudder = new Rudder(BoatDesign.Raft) { angle = 20f };
        var body = new PlainBody { mass = 820f, velocity = new Vector3(0f, 0f, 2f) };
        rudder.Apply(body, Vector3.zero);

        float alpha = 20f * Mathf.Deg2Rad, qa = 0.5f * 1025f * 4f * BoatDesign.Raft.rudderArea;
        float cl = Fin.LiftOf(rudder.slope, alpha);
        Near(new Vector3(-qa * cl, 0f, -qa * (Rudder.Profile + Fin.DragOf(cl, rudder.aspect, alpha))), body.Force, 0.05f);
        Assert.AreEqual(-qa * rudder.slope * Fin.StallAt * Mathf.Deg2Rad / Mathf.Sin(2f * Fin.StallAt * Mathf.Deg2Rad) * Mathf.Sin(2f * alpha), body.Force.x, 0.1f);
        Assert.Greater(body.Torque.y, 0f);
    }

    [Test]
    public void TheRudderFeelsTheWaterMovingAndNothingWithoutWay()
    {
        var still = new Rudder(BoatDesign.Raft) { angle = 20f };
        var a = new PlainBody { velocity = new Vector3(0.5f, 0f, 1f) };
        still.Apply(a, new Vector3(0.5f, 0f, 1f));
        Assert.AreEqual(0, a.Pushes.Count);

        var b = new PlainBody { mass = 820f };
        new Rudder(BoatDesign.Raft).Apply(b, new Vector3(0f, 0f, -2f));
        Near(new Vector3(0f, 0f, -0.5f * 1025f * 4f * BoatDesign.Raft.rudderArea * Rudder.Profile), b.Force, 1e-3f);
    }

    [Test]
    public void TheMotorPushesAheadAndLessTowardItsTopSpeed()
    {
        var motor = new Motor(BoatDesign.MotorCanoe) { throttle = 1f };
        var body = new PlainBody { mass = 320f };
        motor.Apply(body, at => 0f, 0f);
        Assert.IsTrue(motor.InWater);
        Assert.AreEqual(1, body.Pushes.Count);
        Near(new Vector3(0f, 0f, 2600f), body.Force, 1e-3f);
        Near(new Vector3(0f, -0.75f, -2.75f), body.Pushes[0].at, 1e-5f);

        var fast = new PlainBody { mass = 320f, velocity = new Vector3(0f, 0f, 8f) };
        motor.Apply(fast, at => 0f, 0f);
        Near(new Vector3(0f, 0f, 1300f), fast.Force, 1e-2f);
    }

    [Test]
    public void TheMotorAsternTurnedAndOutOfTheWater()
    {
        var astern = new Motor(BoatDesign.MotorCanoe) { throttle = -1f };
        var a = new PlainBody();
        astern.Apply(a, at => 0f, 0f);
        Near(new Vector3(0f, 0f, -0.35f * 2600f), a.Force, 1e-2f);

        var turned = new Motor(BoatDesign.MotorCanoe) { throttle = 1f };
        var b = new PlainBody();
        turned.Apply(b, at => 0f, 35f);
        float rad = -35f * 0.7f * Mathf.Deg2Rad;
        Near(new Vector3(Mathf.Sin(rad) * 2600f, 0f, Mathf.Cos(rad) * 2600f), b.Force, 0.05f);
        Assert.Greater(b.Torque.y, 0f);

        var flying = new Motor(BoatDesign.MotorCanoe) { throttle = 1f };
        var c = new PlainBody();
        flying.Apply(c, at => -10f, 0f);
        Assert.IsFalse(flying.InWater);
        Assert.AreEqual(0, c.Pushes.Count);
    }

    static (Anchor anchor, PlainBody body) Anchored(float lineOut)
    {
        var anchor = new Anchor { cleat = new Vector3(0f, 0.2f, 2f) };
        anchor.Restore(new Vector3(0f, -4.85f, 30f), lineOut, true);
        return (anchor, new PlainBody { mass = 820f });
    }

    [Test]
    public void TheAnchorsTautLinePullsTheBowTowardTheStone()
    {
        var (anchor, body) = Anchored(28.35f);
        anchor.Step(body, 0f, xz => -5f, Step);

        var to = new Vector3(0f, -5.05f, 28f);
        float far = to.magnitude, pull = 820f * 6f * (far - 28.35f);
        Assert.IsFalse(anchor.Dragging);
        Assert.IsTrue(anchor.Holding);
        Assert.AreEqual(pull, anchor.Pull, 0.05f);
        Assert.AreEqual(4100f, anchor.Holds, 1e-2f);
        Assert.AreEqual(1, body.Pushes.Count);
        Near(to / far * pull, body.Force, 0.05f);
        Near(new Vector3(0f, 0.2f, 2f), body.Pushes[0].at, 1e-5f);
    }

    [Test]
    public void TheAnchorsLineIsDampedByTheBowsMotion()
    {
        var (anchor, body) = Anchored(28.35f);
        body.velocity = new Vector3(0f, 0f, 0.05f);
        anchor.Step(body, 0f, xz => -5f, Step);

        var to = new Vector3(0f, -5.05f, 28f);
        float far = to.magnitude;
        float pull = 820f * 6f * (far - 28.35f) - 820f * 3.5f * (0.05f * 28f / far);
        Assert.AreEqual(pull, anchor.Pull, 0.05f);
    }

    [Test]
    public void TheAnchorDragsPastWhatItHolds()
    {
        var (anchor, body) = Anchored(20f);
        anchor.Step(body, 0f, xz => -5f, Step);

        var f = body.Force;
        Assert.IsTrue(anchor.Dragging);
        Assert.AreEqual(4100f, Mathf.Sqrt(f.x * f.x + f.z * f.z), 0.1f);
        Assert.AreEqual(30f - 3f * Step, anchor.Stone.z, 1e-4f);
        Assert.AreEqual(-4.85f, anchor.Stone.y, 1e-5f);
    }

    [Test]
    public void TheAnchorSlackOrLetGoPullsNothing()
    {
        var (slack, a) = Anchored(30f);
        slack.Step(a, 0f, xz => -5f, Step);
        Assert.AreEqual(0, a.Pushes.Count);
        Assert.AreEqual(0f, slack.Pull);

        var letGo = new Anchor { cleat = new Vector3(0f, 0.2f, 2f) };
        var b = new PlainBody { mass = 820f };
        letGo.Step(b, 1f, xz => -5f, 0.5f);
        Assert.AreEqual(2.5f, letGo.Out, 1e-5f);
        Assert.IsFalse(letGo.OnBed);
        Near(new Vector3(0f, -2.3f, 2f), letGo.Stone, 1e-5f);
        Assert.AreEqual(0, b.Pushes.Count);
    }
}
