// The keel holds a boat across the wind (B285): every boat's lateral plane, its hull and keel below its waterline (Fin.LateralPlane), and its rudder are foils with lift, Helmbold's slope for their aspect ratio to the stall and a flat plate after it, with induced drag and a stalled plate's drag, counted only as far as they are under the sea. Across the wind at speed the ship slides a few degrees, and on the wind the raft more than 20 and the village canoe less than the raft.
using NUnit.Framework;
using UnityEngine;

public class KeelLiftTests
{
    [Test, Category("Smoke")]
    public void TheLiftRisesWithTheAngleToTheStallAndMeetsAFlatPlateThere()
    {
        float slope = Fin.SlopeOf(3f, 25f), stall = Fin.StallAt * Mathf.Deg2Rad;
        Assert.AreEqual(slope * 0.05f, Fin.LiftOf(slope, 0.05f), 1e-5f);
        Assert.AreEqual(Fin.LiftOf(slope, stall - 1e-4f), Fin.LiftOf(slope, stall + 1e-4f), 1e-3f);
        Assert.Less(Fin.LiftOf(slope, 80f * Mathf.Deg2Rad), Fin.LiftOf(slope, 45f * Mathf.Deg2Rad));
        Assert.AreEqual(-Fin.LiftOf(slope, 0.1f), Fin.LiftOf(slope, -0.1f), 1e-6f);
    }

    [Test]
    public void ItsDragIsInducedBeforeTheStallAndAPlatesAfter()
    {
        float aspect = 4f, cl = 0.5f;
        Assert.AreEqual(cl * cl / (Mathf.PI * aspect * Fin.SpanEfficiency), Fin.DragOf(cl, aspect, 0.1f), 1e-6f);
        float past = 30f * Mathf.Deg2Rad;
        Assert.AreEqual(cl * cl / (Mathf.PI * aspect * Fin.SpanEfficiency) + Fin.StalledDrag * Mathf.Sin(past) * Mathf.Sin(past), Fin.DragOf(cl, aspect, past), 1e-6f);
    }

    [Test]
    public void AStripOutOfTheWaterPushesNothing()
    {
        var fin = new Fin(0f, -0.5f, 1f, 2f, 2f, 1f);
        float Pushed(float sea)
        {
            var body = new PlainBody { velocity = new Vector3(0.3f, 0f, 2f) };
            fin.Apply(body, Vector3.zero, _ => sea);
            return body.Force.magnitude;
        }
        Assert.AreEqual(0f, Pushed(-2f), 1e-6f);
        Assert.AreEqual(Pushed(0f) * 0.5f, Pushed(-0.5f), Pushed(0f) * 0.01f);
        Assert.Greater(Pushed(0f), 1f);
    }

    [Test]
    public void EveryBoatHasItsLateralPlaneFromItsHullAndKeelUnderItsWaterline()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Longship, BoatDesign.Ship })
        {
            float area = 0f;
            foreach (var f in d.fins) area += f.area;
            TestContext.Out?.WriteLine($"{d.name}: {d.fins.Length} strips, {area:0.00} m2, slope {d.fins[0].slope:0.000}, aspect {d.fins[0].aspect:0.000}");
            Assert.Greater(d.fins.Length, 0, d.name);
            Assert.Greater(area, 0f, d.name);
            Assert.Less(area, d.length * (d.depth + d.keelDepth), d.name);
        }
    }

    [Test]
    public void TheRudderLiftsByItsAspectRatioAsAStripDoes()
    {
        var d = BoatDesign.Canoe;
        var rudder = new Rudder(d);
        var body = new PlainBody { velocity = new Vector3(0f, 0f, 2f) };
        rudder.angle = 5f;
        rudder.Apply(body, Vector3.zero);
        float span = Mathf.Sqrt(d.rudderArea * BoatDesign.RudderAspect), chord = span / BoatDesign.RudderAspect;
        float lift = 0.5f * 1025f * 4f * d.rudderArea * Fin.LiftOf(Fin.SlopeOf(span, chord), 5f * Mathf.Deg2Rad);
        Assert.AreEqual(lift, Mathf.Abs(body.Force.x), lift * 0.01f);
    }

    const float RaftSlidesSinceB362 = 15f;

    [Test, Category("Long")]
    public void TheShipSlidesFewDegreesAtSpeedTheRaftManyAndTheCanoeLessThanTheRaft()
    {
        var offs = new[] { 40f, 60f, 75f, 90f };
        var sailed = new System.Collections.Generic.Dictionary<(int, float), System.Threading.Tasks.Task<QuickRun.Reach>>();
        foreach (float off in offs)
            foreach (int boat in off < 75f ? new[] { 0, 2 } : new[] { 0, 2, 3 })
            {
                int b = boat;
                float o = off;
                sailed[(b, o)] = System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.SailsAt(b, o), System.Threading.Tasks.TaskCreationOptions.LongRunning);
            }
        foreach (float off in offs)
        {
            var raft = sailed[(0, off)].Result;
            var canoe = sailed[(2, off)].Result;
            TestContext.Out?.WriteLine(raft.line + "\n" + canoe.line);
            Assert.Greater(raft.leeway, RaftSlidesSinceB362, "the raft (B367: faster since B362, she slides 18.4 degrees at 40 off, the user's ruling of 2026-11-30)");
            Assert.Less(canoe.leeway, raft.leeway, "the canoe");
            if (off < 75f) continue;
            var ship = sailed[(3, off)].Result;
            TestContext.Out?.WriteLine(ship.line);
            Assert.Less(ship.leeway, 8f, "the ship");
        }
    }
}
