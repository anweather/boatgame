// The ship under oars (B273): every oar of the plan is a blade pulled through the water from its port, worked from the rowing places; one player rows her at about 3 knots in a calm and each further player adds; one side pulling and the other backing turns her within two of her lengths; backing every oar stops her from 3 knots in under a minute; she makes way rowed into a fresh wind where her square sails cannot drive her; and in a 1 m swell nearly every blade is in the water at mid-stroke.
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
        var oars = new Oars(d) { pullers = 1, port = port, starboard = starboard };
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

    [Test]
    [Category("Long")]
    public void OnePlayerRowsHerAtAboutThreeKnotsAndMoreAdd()
    {
        var speeds = Enumerable.Range(1, 3).Select(n => System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipRowedInACalm(BoatDesign.Ship, n), System.Threading.Tasks.TaskCreationOptions.LongRunning)).ToArray();
        foreach (var s in speeds) TestContext.Out?.WriteLine(s.Result.line);
        Assert.That(speeds[0].Result.knots, Is.InRange(2.7f, 3.3f), "one player");
        Assert.Greater(speeds[1].Result.knots, speeds[0].Result.knots, "a second adds");
        Assert.Greater(speeds[2].Result.knots, speeds[1].Result.knots, "a third adds");
    }

    [Test]
    [Category("Long")]
    public void SheTurnsAndStopsByOarsAndMakesWayIntoTheWind()
    {
        var turn = QuickRun.ShipTurnedByOars(BoatDesign.Ship);
        var stop = QuickRun.ShipStoppedByOars(BoatDesign.Ship);
        var upwind = QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 0f);
        var close = QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 40f);
        var swell = QuickRun.ShipRowedInASwell(BoatDesign.Ship, 90f);
        foreach (var r in new[] { turn, stop, upwind, close, swell }) TestContext.Out?.WriteLine(r.line);
        Assert.Greater(turn.turnTime, 0f, "round");
        Assert.LessOrEqual(turn.turnWidth, 2f * ShipPlan.Length, "within two of her lengths");
        Assert.Less(stop.stopTime, 60f, "stopped within a minute");
        Assert.Greater(upwind.knots, 0.5f, "way made straight into the wind");
        Assert.Greater(close.knots, 0.5f, "way made 40 degrees off the wind");
        Assert.Greater(swell.dipShare, 0.9f, "the blades in the water in a 1 m swell");
    }
}
