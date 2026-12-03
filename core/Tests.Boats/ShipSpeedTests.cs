// The ship's speed has a limit (B278): the drag of the waves she makes rises steeply as she nears the speed her waterline allows (a Froude number of 0.4 on the plan's own waterline at half her speed since B362, about 24.6 knots), so in a strong wind, a gale and a storm, on any wind and under one sail or all three, her speed through the water over any 10 s stays at 26 knots or less (13 before B362) (the sea itself may carry her faster over the ground); every other boat has no such wall and is as it was.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipSpeedTests
{
    [Test]
    public void OnlyTheShipHasAWallAndHerWaterlineIsThePlans()
    {
        var d = BoatDesign.Ship;
        Assert.That(d.WaterlineLength, Is.InRange(24f, 27f), "her waterline from her plan");
        Assert.Greater(d.speedWall, 0f);
        foreach (var o in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.MotorCanoe, BoatDesign.Longship, BoatDesign.Float })
        {
            Assert.That(o.speedWall, Is.EqualTo(0f), o.name);
            Assert.That(o.WaterlineLength, Is.EqualTo(o.length * (o.endSharpness > 0f ? 0.9f : 1f)), o.name);
        }
        TestContext.Out?.WriteLine($"the ship's waterline {d.WaterlineLength:0.00} m, her hull speed {0.4f * Mathf.Sqrt(9.81f * d.WaterlineLength) * 1.94384f:0.0} knots");
    }

    [Test]
    [Category("Long")]
    public void InAStrongWindAGaleAndAStormSheMakesTwentySixKnotsAtMost()
    {
        var jobs = (from wind in new[] { 3f, 4f, 5f }
                    from sails in new[] { "m", "mf", "mfa" }
                    from off in new[] { 90f, 135f, 180f }
                    select System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipSailsInto(BoatDesign.Ship, wind, sails, off), System.Threading.Tasks.TaskCreationOptions.LongRunning)).ToArray();
        foreach (var j in jobs) TestContext.Out?.WriteLine(j.Result.line);
        foreach (var j in jobs) Assert.LessOrEqual(j.Result.knots, 13f * HullWater.Swiftness, j.Result.line);
    }
}
