// The ship under oars (B273, B343, B349): every oar of the plan is a blade pulled through the water from its port; her rowing station commands every oar she has (B349), so one player there rows her with her whole complement, a second player adds nothing, and the raft's and canoe's oars are as they were; one side pulling and the other backing turns her within two of her lengths; backing every oar stops her within a minute; she makes way rowed into a fresh wind; in a 1 m swell nearly every blade is in the water at mid-stroke. The wheel steers the oars (B343): under the speed her rudder grips at, its turn holds and then backs the oars on the side the bow turns toward, fading out as she gathers way; the station's strength goes into the oars it works.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipOarsTests
{
    [Test]
    public void EveryPortHasABladeOutsideHerSideAndUnderStillWater()
    {
        var d = BoatDesign.Ship;
        var ports = ShipPlan.OarPorts().ToArray();
        Assert.That(d.oarBlades.Length, Is.EqualTo(ports.Length));
        for (int i = 0; i < ports.Length; i++)
        {
            var b = d.oarBlades[i];
            Assert.Greater(Mathf.Abs(b.x), HullPlan.HalfWidth(d, b.z) + 1f, $"blade {i} clear of her side");
            Assert.Less(b.y, ShipPlan.Waterline, $"blade {i} under still water");
            Assert.That((b - ports[i]).magnitude, Is.EqualTo(ShipPlan.OarLength - ShipPlan.OarInboard).Within(1e-3f), $"blade {i} an oar's outboard from its port");
        }
    }

    static PlainBody Pulled(float port, float starboard)
    {
        var d = BoatDesign.Ship;
        var oars = new Oars(d) { manned = true, port = port, starboard = starboard };
        var body = new PlainBody { mass = d.mass, centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f) };
        oars.ApplyBlades(body, 0.2f, at => 0f, Vector3.zero);
        return body;
    }

    [Test]
    public void BothSidesPullingDriveHerAheadAndOneBackingTurnsHer()
    {
        var ahead = Pulled(1f, 1f);
        Assert.Greater(ahead.Force.z, 0f, "ahead");
        Assert.That(ahead.Torque.y, Is.EqualTo(0f).Within(1f), "straight");
        var astern = Pulled(-1f, -1f);
        Assert.Less(astern.Force.z, 0f, "astern");
        var turning = Pulled(1f, -1f);
        Assert.That(turning.Force.z, Is.EqualTo(0f).Within(1f), "on the spot");
        Assert.Greater(Mathf.Abs(turning.Torque.y), 1000f, "turning");
        Assert.That(Pulled(-1f, 1f).Torque.y, Is.EqualTo(-turning.Torque.y).Within(1f), "the other way");
        TestContext.Out?.WriteLine($"from a standstill, one player: {ahead.Force.z:0} N ahead, {turning.Torque.y:0} N m turning");
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void OnePlayerAtTheStationRowsHerWithHerWholeComplementAndASecondAddsNothing()
    {
        var speeds = Enumerable.Range(1, 2).Select(n => System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipRowedInACalm(BoatDesign.Ship, n), System.Threading.Tasks.TaskCreationOptions.LongRunning)).ToArray();
        foreach (var s in speeds) TestContext.Out?.WriteLine(s.Result.line);
        Assert.That(speeds[0].Result.knots, Is.InRange(CalmKnots - 0.3f, CalmKnots + 0.3f), "one player at the station");
        Assert.That(speeds[1].Result.knots, Is.EqualTo(speeds[0].Result.knots).Within(0.05f), "a second player adds nothing");
    }

    public const float CalmKnots = 6.27f, FreshKnots = 2f, RaftRowed = 4.789f, CanoeRowed = 8.960f;

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void TheRaftsAndTheCanoesRowingIsAsItWas()
    {
        var rowed = SideBySide.Each(new[] { BoatDesign.Raft, BoatDesign.Canoe }, QuickRun.RowedInACalm);
        var (raft, canoe) = (rowed[0], rowed[1]);
        TestContext.Out?.WriteLine(raft.line);
        TestContext.Out?.WriteLine(canoe.line);
        Assert.That(raft.knots, Is.EqualTo(RaftRowed).Within(0.005f), "the raft");
        Assert.That(canoe.knots, Is.EqualTo(CanoeRowed).Within(0.005f), "the canoe");
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void SheTurnsAndStopsByOarsAndMakesWayIntoTheWind()
    {
        int crew = QuickRun.ShipCrew;
        var runs = SideBySide.Runs(
            () => QuickRun.ShipTurnedByOars(BoatDesign.Ship, crew),
            () => QuickRun.ShipStoppedByOars(BoatDesign.Ship, players: crew),
            () => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 0f, players: crew),
            () => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 40f, players: crew),
            () => QuickRun.ShipRowedInASwell(BoatDesign.Ship, 90f, players: crew));
        var (turn, stop, upwind, close, swell) = (runs[0], runs[1], runs[2], runs[3], runs[4]);
        foreach (var r in runs) TestContext.Out?.WriteLine(r.line);
        Assert.Greater(turn.turnTime, 0f, "round");
        Assert.LessOrEqual(turn.turnWidth, 2f * ShipPlan.Length, "within two of her lengths");
        Assert.Less(stop.stopTime, 60f, "stopped within a minute");
        Assert.Greater(upwind.knots, FreshKnots, "way made straight into the wind by her crew");
        Assert.Greater(close.knots, 0.5f, "way made 40 degrees off the wind");
        Assert.Greater(swell.dipShare, 0.9f, "the blades in the water in a 1 m swell");
    }
    static Oars Steered(float port, float starboard, float wheel, float speed)
    {
        var oars = new Oars(BoatDesign.Ship) { manned = true, port = port, starboard = starboard };
        oars.SteerBy(wheel, speed);
        return oars;
    }

    [Test]
    public void TheWheelHoldsThenBacksTheOarsOnTheSideTheBowTurnsTowardAndFadesAsTheRudderGrips()
    {
        Assert.That(Steered(1f, 1f, 0f, 0f).starboard, Is.EqualTo(1f), "amidships: both pull");
        Assert.That(Steered(1f, 1f, 0.5f, 0f).starboard, Is.EqualTo(0f).Within(1e-5f), "half over to starboard: the starboard oars held");
        Assert.That(Steered(1f, 1f, 1f, 0f).starboard, Is.EqualTo(-1f), "hard over to starboard: the starboard oars backed");
        Assert.That(Steered(1f, 1f, 1f, 0f).port, Is.EqualTo(1f), "the port oars pull");
        Assert.That(Steered(1f, 1f, -1f, 0f).port, Is.EqualTo(-1f), "hard over to port: the port oars backed");
        Assert.That(Steered(1f, 1f, 1f, Oars.RudderGrips).starboard, Is.EqualTo(1f), "at the rudder's grip the wheel leaves the oars");
        Assert.That(Steered(1f, 1f, 1f, Oars.RudderGrips * 0.5f).starboard, Is.EqualTo(-0.5f).Within(1e-5f), "half the grip speed: three quarters of the ease");
        Assert.That(Steered(0f, 1f, -1f, 0f).port, Is.EqualTo(0f), "an oar nobody holds is never worked");
        Assert.That(Steered(0f, 1f, 1f, 0f).starboard, Is.EqualTo(-1f), "one side rowed alone: the wheel holds or backs it");
        Assert.That(Steered(-1f, -1f, 1f, 0f).starboard, Is.EqualTo(-1f), "rowed astern the eased side stays backed");
    }

    [Test]
    public void ARowersStrengthGoesIntoTheOarsHeWorks()
    {
        var oars = new Oars(BoatDesign.Ship) { port = 1f, starboard = 1f };
        Assert.That(oars.Strength(1f), Is.EqualTo(0.5f), "both sides: half each");
        oars.starboard = 0f;
        Assert.That(oars.Strength(1f), Is.EqualTo(1f), "one side held: the other takes it all");
        oars.port = 0.5f;
        oars.starboard = 0.5f;
        Assert.That(oars.Strength(0.5f), Is.EqualTo(0.25f), "half effort both sides: a quarter each, as before");
        oars.port = 1f;
        oars.starboard = -1f;
        Assert.That(oars.Strength(-1f), Is.EqualTo(0.5f), "pulling and backing: half each");
    }

    [Test]
    public void HerRudderHardOverGripsAsHardAsTheStationsOarsAtTheGripSpeed()
    {
        var d = BoatDesign.Ship;
        var centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f);
        var rudder = new PlainBody { mass = d.mass, centre = centre, velocity = Vector3.forward * Oars.RudderGrips };
        new Rudder(d) { angle = Rudder.Most }.Apply(rudder, Vector3.zero);
        var oared = new PlainBody { mass = d.mass, centre = centre, velocity = Vector3.forward * Oars.RudderGrips };
        new Oars(d) { manned = true, port = 1f, starboard = -1f }.ApplyBlades(oared, 0.2f, at => 0f, Vector3.zero);
        float oars = Mathf.Abs(oared.Torque.y) * Oars.Drive;
        TestContext.Out?.WriteLine($"at {Oars.RudderGrips * 1.94384f:0.00} knots: the rudder hard over {Mathf.Abs(rudder.Torque.y):0} N m, the station's oars pulling and backing {oars:0} N m over a stroke");
        Assert.That(Mathf.Abs(rudder.Torque.y) / oars, Is.InRange(0.9f, 1.1f));
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void ASecondPlayerAddsNothingIntoAFreshWindAndOneTurnsHerByTheWheel()
    {
        var runs = SideBySide.Runs(
            () => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 0f, 2f, 1),
            () => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 0f, 2f, 2),
            () => QuickRun.ShipTurnedByOarsAndWheel(BoatDesign.Ship));
        var (one, two, turn) = (runs[0], runs[1], runs[2]);
        foreach (var r in runs) TestContext.Out?.WriteLine(r.line);
        Assert.That(two.knots, Is.EqualTo(one.knots).Within(0.05f), "a second player into the wind adds nothing");
        Assert.Greater(turn.turnTime, 0f, "round by the wheel");
        Assert.LessOrEqual(turn.turnWidth, 2f * ShipPlan.Length, "within two of her lengths");
    }
}
