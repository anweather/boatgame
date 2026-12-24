// The hull in the water and the water in the hull without Unity (T14): each design floats at rest in still water where its weight is the water it puts aside, the drag grows with speed, a swamped hull holds its water and floats awash, water comes over a gunwale under the sea, and bailing takes it out a scoop at a time; in a swell the water under it moves with the waves' orbit.
using NUnit.Framework;
using UnityEngine;

public class HullWaterTests
{
    const float Step = 0.02f;
    static readonly OpenSea Still = new OpenSea(new SeaWaves());

    static BoatDesign Design(string name) => name switch
    {
        "Raft" => BoatDesign.Raft,
        "Canoe" => BoatDesign.Canoe,
        "MotorCanoe" => BoatDesign.MotorCanoe,
        "Float" => BoatDesign.Float,
        _ => BoatDesign.Longship,
    };

    static HullWater Water(BoatDesign d)
    {
        var (verts, tris) = HullPlan.Shell(d);
        float min = float.MaxValue, max = float.MinValue;
        foreach (var v in verts)
        {
            min = Mathf.Min(min, v.z);
            max = Mathf.Max(max, v.z);
        }
        var w = new HullWater
        {
            waterlineLength = d.length * (d.endSharpness > 0f ? 0.9f : 1f),
            dragMass = d.mass,
            planingDrag = d.planingDrag,
            slips = d.slips,
        };
        w.Load(verts.ToArray(), tris.ToArray(), max - min);
        return w;
    }

    static PlainBody Body(BoatDesign d, float height) => new PlainBody
    {
        mass = d.mass,
        position = new Vector3(0f, height, 0f),
        centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f),
    };

    static float Lift(HullWater w, BoatDesign d, float height)
    {
        var body = Body(d, height);
        w.Step(body, Still, true, Step);
        return body.Force.y;
    }

    static float Afloat(HullWater w, BoatDesign d, float weight)
    {
        float low = -3f, high = 3f;
        for (int i = 0; i < 60; i++)
        {
            float mid = (low + high) * 0.5f;
            if (Lift(w, d, mid) > weight) low = mid;
            else high = mid;
        }
        return (low + high) * 0.5f;
    }

    static float VolumeUnder(HullWater w)
    {
        float v = 0f;
        for (int i = 0; i < w.PieceCount; i++)
        {
            var p = w.PieceAt(i);
            v += Vector3.Dot(p.a, Vector3.Cross(p.b, p.c)) / 6f;
        }
        return v;
    }

    [TestCase("Raft"), TestCase("Canoe"), TestCase("MotorCanoe"), TestCase("Float"), TestCase("Longship")]
    public void AHullAtRestInStillWaterFloatsAtItsDesignsWaterline(string name)
    {
        var d = Design(name);
        var w = Water(d);
        float weight = d.mass * HullWater.Gravity;
        float height = Afloat(w, d, weight);
        float waterline = -height;

        Lift(w, d, height);
        float displaced = VolumeUnder(w);
        TestContext.Out?.WriteLine($"{d.name}: {d.mass} kg, waterline {waterline:0.000} m (bottom {-d.depth}), draws {d.depth + waterline:0.000} m, puts aside {displaced:0.0000} m3 of {w.Volume:0.000}, {w.Submerged:P0} of its skin wet");
        Assert.AreEqual(d.mass / HullWater.WaterDensity, displaced, d.mass / HullWater.WaterDensity * 1e-3f);
        Assert.Greater(waterline, -d.depth);
        Assert.Less(waterline, 0f);

        var body = Body(d, height + 0.1f);
        for (int i = 0; i < 6000; i++)
        {
            body.Pushes.Clear();
            w.Step(body, Still, true, Step);
            body.velocity.y += (body.Force.y / d.mass - HullWater.Gravity) * Step;
            body.position.y += body.velocity.y * Step;
        }
        TestContext.Out?.WriteLine($"  dropped 0.1 m above it, after 120 s: {-body.position.y:0.0000} m, heaving {body.velocity.y:0.00000} m/s");
        Assert.AreEqual(height, body.position.y, 1e-3f);
        Assert.AreEqual(0f, body.velocity.y, 1e-3f);
        Assert.AreEqual(0f, w.Torque.x, d.mass * 0.05f);
        Assert.AreEqual(0f, w.Torque.z, d.mass * 0.05f);
    }

    [Test]
    public void DragGrowsWithSpeedAndSidewaysIsHarderThanAhead()
    {
        var d = BoatDesign.Canoe;
        var w = Water(d);
        float height = Afloat(w, d, d.mass * HullWater.Gravity);
        float Drag(Vector3 velocity)
        {
            var body = Body(d, height);
            body.velocity = velocity;
            w.Step(body, Still, true, Step);
            body.Pushes.Clear();
            w.Step(body, Still, true, Step);
            return -Vector3.Dot(body.Force, velocity.normalized);
        }

        float[] speeds = { 0.5f, 1f, 2f, 3f, 4f };
        float before = 0f;
        foreach (var s in speeds)
        {
            float drag = Drag(new Vector3(0f, 0f, s));
            TestContext.Out?.WriteLine($"{s} m/s ahead: {drag:0.0} N");
            Assert.Greater(drag, before);
            before = drag;
        }
        Assert.Greater(Drag(new Vector3(0f, 0f, 2f)), 2f * Drag(new Vector3(0f, 0f, 1f)));
        float aside = Drag(new Vector3(1f, 0f, 0f)), ahead = Drag(new Vector3(0f, 0f, 1f));
        TestContext.Out?.WriteLine($"1 m/s sideways: {aside:0.0} N, ahead {ahead:0.0} N");
        Assert.Greater(aside, 5f * ahead);
        Assert.AreEqual(Vector3.zero, w.WaterVelocity);
    }

    [Test]
    public void ASwampedHullHoldsItsWaterAndFloatsAwash()
    {
        var d = BoatDesign.Canoe;
        var w = Water(d);
        var bilge = new Bilge(d, w);
        bilge.Pour(10f);
        Assert.AreEqual(w.Volume - d.mass / HullWater.WaterDensity, bilge.Hold, 1e-6f);
        Assert.AreEqual(bilge.Hold, bilge.Water);
        Assert.IsTrue(bilge.Swamped);
        Assert.AreEqual(1f, bilge.Fill);

        float height = Afloat(w, d, (d.mass + bilge.Mass) * HullWater.Gravity);
        TestContext.Out?.WriteLine($"swamped: {bilge.Water:0.000} m3 aboard ({bilge.Mass:0} kg), {bilge.Depth:0.000} m deep in it, the sea {-height:0.000} m over the gunwale's middle");
        Assert.GreaterOrEqual(-height, -1e-3f);
        Assert.AreEqual(1f, w.Submerged, 0.02f);

        var body = Body(d, 1f);
        w.Step(body, Still, true, Step);
        for (int i = 0; i < 500; i++) bilge.Step(body, w, Step);
        var (level, width, length) = bilge.Surface;
        TestContext.Out?.WriteLine($"its water's surface {level:0.000} m (gunwale 0, bottom {-d.depth}), {width:0.00} m by {length:0.00} m, its middle {bilge.Centre}");
        Assert.AreEqual(bilge.Hold, bilge.Water);
        Assert.AreEqual(0f, bilge.Centre.x, 1e-4f);
        Assert.Greater(level, -d.depth);
        Assert.LessOrEqual(level, 0f);
        Assert.Greater(level, -d.depth * 0.5f);
    }

    [Test]
    public void WaterComesOverAGunwaleUnderTheSea()
    {
        var d = BoatDesign.Canoe;
        var w = Water(d);
        var bilge = new Bilge(d, w);
        var body = Body(d, -0.05f);
        w.Step(body, Still, true, Step);
        for (int i = 0; i < 150; i++) bilge.Step(body, w, Step);
        Assert.AreEqual(0f, bilge.Water, "a boat just put in the water ships none");
        bilge.Step(body, w, Step);
        TestContext.Out?.WriteLine($"gunwale's middle 5 cm under: {bilge.Inflow * 1000f:0.0} L/s in");
        Assert.Greater(bilge.Inflow, 0.01f);
        Assert.AreEqual(bilge.Inflow * Step, bilge.Water, 1e-6f);

        var high = Body(d, 0.3f);
        w.Step(high, Still, true, Step);
        bilge.Step(high, w, Step);
        Assert.AreEqual(0f, bilge.Inflow);
    }

    [Test]
    public void OverADeckedShipsSideAQuarterGoesBelowWithHerHatchOpenAndLittleBattened()
    {
        var d = BoatDesign.Ship;
        var w = Water(d);
        var open = new Bilge(d, w);
        var battened = new Bilge(d, w) { Battened = true };
        var body = Body(d, -0.3f);
        w.Step(body, Still, true, Step);
        for (int i = 0; i < 150; i++)
        {
            open.Step(body, w, Step);
            battened.Step(body, w, Step);
        }
        open.Step(body, w, Step);
        battened.Step(body, w, Step);
        TestContext.Out?.WriteLine($"the ship's gunwale 30 cm under: {open.Inflow * 1000f:0} L/s below with her hatch open, {battened.Inflow * 1000f:0} L/s battened");
        Assert.AreEqual(Bilge.DeckedShare, open.DownTheHatch);
        Assert.AreEqual(Bilge.BattenedShare, battened.DownTheHatch);
        Assert.Greater(open.Inflow, 0f);
        Assert.AreEqual(open.Inflow * Bilge.BattenedShare / Bilge.DeckedShare, battened.Inflow, open.Inflow * 0.01f);
    }

    [Test]
    public void BailingTakesOutAScoopAtATime()
    {
        var d = BoatDesign.Canoe;
        var w = Water(d);
        var bilge = new Bilge(d, w);
        var body = Body(d, 1f);
        w.Step(body, Still, true, Step);
        bilge.Pour(0.3f);
        for (int i = 0; i < 200; i++) bilge.Step(body, w, Step);
        Assert.AreEqual(0.3f, bilge.Water, 1e-6f, "nobody bailing");

        bilge.bailers = 2;
        int scoops = 0;
        for (int i = 0; i < 640; i++)
        {
            bilge.Step(body, w, Step);
            if (bilge.Outflow > 0f)
            {
                scoops++;
                Assert.AreEqual(bilge.scoop / Step, bilge.Outflow, 1e-3f);
            }
        }
        TestContext.Out?.WriteLine($"two bailers, 12.8 s: {scoops} scoops, {bilge.Water:0.000} m3 left");
        Assert.AreEqual(19, scoops);
        Assert.AreEqual(0.3f - 19 * bilge.scoop, bilge.Water, 1e-5f);
    }

    [Test]
    public void ARaftNeverHoldsWater()
    {
        var d = BoatDesign.Raft;
        var w = Water(d);
        var bilge = new Bilge(d, w);
        var body = Body(d, -0.3f);
        w.Step(body, Still, true, Step);
        bilge.Pour(1f);
        for (int i = 0; i < 300; i++) bilge.Step(body, w, Step);
        Assert.AreEqual(0f, bilge.Hold);
        Assert.AreEqual(0f, bilge.Water);
        Assert.IsFalse(bilge.Swamped);
    }

    [Test]
    public void TheWaterUnderAHullInASwellMovesWithItsOrbit()
    {
        var d = BoatDesign.Canoe;
        var w = Water(d);
        var waves = new SeaWaves();
        waves.Build(7, new SeaWeather { windStrength = 0f, swellHeight = 1.5f, swellLength = 60f, swellToward = new Vector2(1f, 0f) });
        waves.Advance(3.0);
        var sea = new OpenSea(waves);
        float height = Afloat(w, d, d.mass * HullWater.Gravity);
        var body = Body(d, height + waves.Sample(Vector2.zero).height);
        w.Step(body, sea, true, Step);
        var (_, under) = waves.Sample(Vector2.zero);
        TestContext.Out?.WriteLine($"swell 1.5 m: the water under the hull {w.WaterVelocity}, at its middle's surface {under}");
        Assert.Greater(w.WaterVelocity.magnitude, 0.05f);
        Assert.AreEqual(under.x, w.WaterVelocity.x, 0.25f * under.magnitude + 0.02f);
        Assert.Greater(w.Submerged, 0f);
    }

    [Test]
    public void HowHighSheFloatsIsAskedAgainOnlyWhenHerWeightHasChangedByAKilogram([Values("Raft", "Longship")] string name)
    {
        var d = Design(name);
        HullWater kept = Water(d), asked = Water(d);
        float before = kept.AfloatWithinAKilogram(d.mass);
        Assert.That(before, Is.EqualTo(asked.Afloat(d.mass)));

        var body = Body(d, 0f);
        kept.Step(body, Still, true, Step);
        float corner = kept.DepthOf(0);
        int pieces = kept.PieceCount;
        Assert.That(kept.AfloatWithinAKilogram(d.mass + 0.9f), Is.EqualTo(before));
        Assert.That((kept.DepthOf(0), kept.PieceCount), Is.EqualTo((corner, pieces)), "the hull's own cut was left as it was: nothing was asked");
        Assert.That(before, Is.EqualTo(asked.Afloat(d.mass + 0.9f)).Within(0.001f), "a kilogram is under a millimetre");
        Assert.That(kept.AfloatWithinAKilogram(d.mass + 40f), Is.EqualTo(asked.Afloat(d.mass + 40f)));

        var (verts, tris) = HullPlan.Shell(BoatDesign.Canoe);
        kept.Load(verts.ToArray(), tris.ToArray(), BoatDesign.Canoe.length);
        Assert.That(kept.AfloatWithinAKilogram(d.mass + 40f), Is.Not.EqualTo(asked.Afloat(d.mass + 40f)), "another hull is asked afresh");
    }
}
