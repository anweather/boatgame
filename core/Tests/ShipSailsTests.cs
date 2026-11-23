// The ship's sails only for speed (B259) and her course held by her own shape (B269): each of her sails pushes only along her line, whatever the wind; a strip of her lateral plane pushes against the water's slant across it in proportion to the slant; and, with the helm left centred under way in a fresh wind (QuickRun.ShipHolds), her heading drifts under 5 degrees a minute broad and running with every set of her sails.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipSailsTests
{
    public const float MostDrift = 5f;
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
        Assert.That(fins.Sum(f => f.area * f.forward) / fins.Sum(f => f.area), Is.LessThan(0f), "its centre aft of her middle");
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

    [Test]
    [Category("Long")]
    public void BroadAndRunningEverySetHoldsHerHeadingWithTheHelmCentred()
    {
        var jobs = new List<System.Threading.Tasks.Task<QuickRun.Hold>>();
        foreach (float off in QuickRun.HoldOffs)
            foreach (var sails in QuickRun.HoldSets)
            {
                float o = off;
                string s = sails;
                jobs.Add(System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipHolds(BoatDesign.Ship, o, s), System.Threading.Tasks.TaskCreationOptions.LongRunning));
            }
        var holds = jobs.Select(j => j.Result).ToList();
        foreach (var h in holds) TestContext.Out?.WriteLine(h.line);
        foreach (var h in holds.Where(h => h.off >= 135f))
            Assert.Less(h.net, MostDrift, h.line);
    }
}
