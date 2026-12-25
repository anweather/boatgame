// The ship's sails only for speed (B259), her course held by her own shape (B269) and a wheel held at its balance (B270): each of her sails pushes only along her line, whatever the wind; a strip of her lateral plane pushes against the water's slant across it in proportion to the slant; the rudder's grip against her lateral plane's, measured from their own sums; with the wheel held where it balances her (QuickRun.ShipBalanced), within 10 degrees, her heading drifts under 5 degrees a minute across, broad and running with every set of her sails; and hard over at 6 knots she turns in five of her lengths.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipSailsTests
{
    public const float MostDrift = 5f, AcrossOrOff = 90f;
    static readonly float[] Winds = { 40f, 60f, 90f, 135f, 180f };

    [Test]
    public void EachOfTheShipsSailsPushesOnlyAlongHerLine()
    {
        var d = BoatDesign.Ship;
        foreach (float off in Winds)
            for (int m = 0; m < d.masts; m++)
            {
                var sail = new Sail(d) { area = d.sailArea / d.masts, forward = d.mastForward + BoatStep.MastOffset(d, m), drivesAlong = true };
                float from = off * Mathf.Deg2Rad;
                var wind = new Vector3(-Mathf.Sin(from), 0f, -Mathf.Cos(from)) * 8f;
                var body = new PlainBody { mass = d.mass, velocity = Vector3.forward * 3f };
                for (int i = 0; i < 40; i++)
                {
                    body.Pushes.Clear();
                    sail.Apply(body, wind, 0.05f);
                    sail.sheet = sail.BestSheet();
                }
                Assert.That(body.Force.x, Is.EqualTo(0f).Within(1e-3f), $"the {m} sail at {off} degrees: across her");
                Assert.That(body.Torque.y, Is.EqualTo(0f).Within(1e-2f), $"the {m} sail at {off} degrees: turning her");
            }
    }

    [Test]
    public void AStripOfHerLateralPlanePushesAgainstTheSlantInProportionToIt()
    {
        var fins = BoatDesign.Ship.fins;
        Assert.That(fins.Length, Is.GreaterThan(6), "her lateral plane in strips along her");
        Assert.That(fins.Sum(f => f.area * f.forward) / fins.Sum(f => f.area), Is.InRange(-1f, 1f), "its centre by her middle");
        var fin = fins[fins.Length / 2];
        float Across(float slant)
        {
            float r = slant * Mathf.Deg2Rad;
            var body = new PlainBody { velocity = new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)) * 3f };
            fin.Apply(body, Vector3.zero);
            return body.Force.x;
        }
        float one = Across(1f), two = Across(2f);
        TestContext.Out?.WriteLine($"a strip of {fin.area:0.00} m2 at {fin.forward:0.0} m, sliding at 3 m/s: {one:0} N across at 1 degree, {two:0} N at 2");
        Assert.Less(one, 0f, "against the slide");
        Assert.That(two / one, Is.InRange(1.8f, 2.2f), "in proportion to the slant");
    }

    public static (float perDegree, float rudderTurn, float planeTurn, float planeSlide) Grip(BoatDesign d, float speed)
    {
        var centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f);
        float Turn(float angle, float rate, bool rudder, bool plane, out float across)
        {
            var body = new PlainBody { mass = d.mass, centre = centre, velocity = Vector3.forward * speed, angularVelocity = new Vector3(0f, rate, 0f) };
            if (rudder) new Rudder(d) { angle = angle }.Apply(body, Vector3.zero);
            if (plane) foreach (var f in d.fins) f.Apply(body, Vector3.zero);
            across = body.Force.x;
            return body.Torque.y;
        }
        float perDegree = (Turn(1f, 0f, true, false, out _) - Turn(-1f, 0f, true, false, out _)) / 2f;
        float rudderTurn = (Turn(0f, 0.01f, true, false, out _) - Turn(0f, -0.01f, true, false, out _)) / 0.02f;
        float planeTurn = (Turn(0f, 0.01f, false, true, out _) - Turn(0f, -0.01f, false, true, out _)) / 0.02f;
        var slid = new PlainBody { mass = d.mass, centre = centre, velocity = new Vector3(Mathf.Sin(Mathf.Deg2Rad), 0f, Mathf.Cos(Mathf.Deg2Rad)) * speed };
        foreach (var f in d.fins) f.Apply(slid, Vector3.zero);
        return (perDegree, rudderTurn, planeTurn, slid.Torque.y);
    }

    [Test]
    public void TheRuddersGripAgainstHerLateralPlane()
    {
        var d = BoatDesign.Ship;
        foreach (float knots in new[] { 6f, 8f })
        {
            var (perDegree, rudderTurn, planeTurn, planeSlide) = Grip(d, knots / 1.94384f);
            TestContext.Out?.WriteLine($"at {knots:0} knots: the rudder ({d.rudderArea:0.0} m2) turns her {perDegree:0} N m a degree; against a turn of a radian a second the rudder pushes back {rudderTurn:0} N m, her lateral plane {planeTurn:0} N m; sliding a degree, the plane turns her {planeSlide:0} N m");
            Assert.Less(rudderTurn, 0f, "the rudder resists a turn");
            Assert.Less(planeTurn, 0f, "her lateral plane resists a turn");
            Assert.That(perDegree, Is.Not.EqualTo(0f), "the rudder turns her");
        }
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void AWheelHeldAtItsBalanceHoldsHerOnEveryWindSheSailsAcrossOrOff()
    {
        var jobs = new List<System.Threading.Tasks.Task<QuickRun.Hold>>();
        foreach (float off in QuickRun.HoldOffs.Where(o => o >= AcrossOrOff))
            foreach (var sails in QuickRun.HoldSets)
            {
                float o = off;
                string s = sails;
                jobs.Add(System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipBalanced(BoatDesign.Ship, o, s), System.Threading.Tasks.TaskCreationOptions.LongRunning));
            }
        var holds = jobs.Select(j => j.Result).ToList();
        foreach (var h in holds) TestContext.Out?.WriteLine(h.line);
        foreach (var h in holds)
        {
            Assert.Greater(h.knots, 2f, h.line);
            Assert.LessOrEqual(Mathf.Abs(h.wheel), QuickRun.WheelMost, h.line);
            Assert.Less(h.net, MostDrift, h.line);
        }
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void HardOverAtTenKnotsSheTurnsInFiveOfHerLengths()
    {
        var t = QuickRun.ShipTurns(BoatDesign.Ship, QuickRun.TurnWind, "mfa", 90f, QuickRun.TurnSet);
        TestContext.Out?.WriteLine(t.line);
        Assert.That(t.knots, Is.InRange(9.5f, 11.5f), "about 10 knots at the set that made 6 before B362");
        Assert.LessOrEqual(t.tactical, 5f * ShipPlan.Length, t.line);
    }
}
