// The hull's water asks only its contract (R29): a hull floats on a made water with no sea at all, two kinds of still water that answer alike give the same pushes to the bit, a hull dropped on still water comes to rest at its waterline, a breaking water's crests, reach, inflow and square reach the hull as given, the tuning's limits are held (each number out of its range named), and the same inputs give the same results.
using System;
using NUnit.Framework;
using UnityEngine;

public class HullWaterContractTests
{
    const float Step = 0.02f;

    sealed class LevelWater : IWaterSurface
    {
        public float level;
        public Vector3 flow;

        public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
        {
            for (int i = 0; i < n; i++)
            {
                height[i] = level;
                velocity[i] = flow;
            }
        }
    }

    sealed class BreakingLevelWater : IWaterSurface, IBreakingWater
    {
        public float level, breaking = 1f;
        public Vector3 crest = new Vector3(3f, 0f, 0f);

        public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
        {
            for (int i = 0; i < n; i++)
            {
                height[i] = level;
                velocity[i] = Vector3.zero;
            }
        }

        public bool Breaks => true;
        public float Reach => 1.7f;
        public float Inflow => 0.9f;
        public float Surge => 0.5f;
        public float Square => 2.5f;
        public float BreakingAt(Vector3 at) => breaking;
        public Vector3 CrestVelocity => crest;

        public void BreakingMany(Vector3[] at, int n, float[] into)
        {
            for (int i = 0; i < n; i++) into[i] = breaking;
        }
    }

    static HullWater Water(BoatDesign d, HullWaterParameters tuning)
    {
        var (verts, tris) = HullPlan.Shell(d);
        float min = float.MaxValue, max = float.MinValue;
        foreach (var v in verts)
        {
            min = Mathf.Min(min, v.z);
            max = Mathf.Max(max, v.z);
        }
        var w = new HullWater { Parameters = tuning };
        w.Load(verts.ToArray(), tris.ToArray(), max - min);
        return w;
    }

    static HullWaterParameters TuningOf(BoatDesign d)
    {
        var t = HullWaterParameters.Default;
        t.waterlineLength = d.WaterlineLength;
        t.dragMass = d.mass;
        t.planingDrag = d.planingDrag;
        t.speedWall = d.speedWall;
        t.slips = d.slips;
        t.slipsAcross = d.slipsAcross;
        return t;
    }

    static HullWater Water(BoatDesign d) => Water(d, TuningOf(d));

    static PlainBody Body(BoatDesign d, float height) => new PlainBody
    {
        mass = d.mass,
        position = new Vector3(0f, height, 0f),
        centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f),
    };

    static PlainBody Moving(BoatDesign d, float height)
    {
        var body = Body(d, height);
        body.rotation = Quaternion.Euler(4f, 20f, -6f);
        body.velocity = new Vector3(0.7f, -0.2f, 2.3f);
        body.angularVelocity = new Vector3(0.3f, -0.1f, 0.4f);
        return body;
    }

    static (Vector3 force, Vector3 torque) Pushed(HullWater w, PlainBody body, IWaterSurface water, int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            body.Pushes.Clear();
            w.Step(body, water, true, Step);
        }
        return (body.Force, body.Torque);
    }

    [TestCase("Raft"), TestCase("Canoe"), TestCase("Longship")]
    public void AHullFloatsOnAMadeWaterWithNoSea(string name)
    {
        var d = name == "Raft" ? BoatDesign.Raft : name == "Canoe" ? BoatDesign.Canoe : BoatDesign.Longship;
        var w = Water(d);
        float level = 12f;
        float height = w.Afloat(d.mass);
        var body = Body(d, level + height);
        var (force, _) = Pushed(w, body, new LevelWater { level = level }, 1);
        TestContext.Out?.WriteLine($"{d.name} on a made water at {level} m: held up by {force.y:0.0} N of its {d.mass * HullWater.Gravity:0.0} N");
        Assert.AreEqual(d.mass * HullWater.Gravity, force.y, d.mass * HullWater.Gravity * 0.01f);
        Assert.Greater(w.Submerged, 0f);
        Assert.IsFalse(w.Breaking);
    }

    [TestCase(0), TestCase(1), TestCase(40)]
    public void TwoKindsOfStillWaterAreTheSameToTheHull(int steps)
    {
        var d = BoatDesign.Canoe;
        var made = Water(d);
        var sea = Water(d);
        float height = made.Afloat(d.mass);
        var (madeForce, madeTorque) = Pushed(made, Moving(d, height), new LevelWater(), steps + 1);
        var (seaForce, seaTorque) = Pushed(sea, Moving(d, height), new OpenSea(new SeaWaves()), steps + 1);
        TestContext.Out?.WriteLine($"after {steps + 1} steps: a made level {madeForce} {madeTorque}, the open sea becalmed {seaForce} {seaTorque}");
        Assert.AreEqual(madeForce, seaForce);
        Assert.AreEqual(madeTorque, seaTorque);
        Assert.AreEqual(made.WaterVelocity, sea.WaterVelocity);
        Assert.IsFalse(made.Breaking);
        Assert.IsFalse(sea.Breaking);
    }

    [Test]
    public void AHullDroppedOnStillWaterComesToRestAtItsWaterline()
    {
        var d = BoatDesign.Canoe;
        var w = Water(d);
        var still = new LevelWater();
        float height = w.Afloat(d.mass);
        var body = Body(d, height + 0.15f);
        for (int i = 0; i < 6000; i++)
        {
            body.Pushes.Clear();
            w.Step(body, still, true, Step);
            body.velocity.y += (body.Force.y / d.mass - HullWater.Gravity) * Step;
            body.position.y += body.velocity.y * Step;
        }
        TestContext.Out?.WriteLine($"dropped 0.15 m above its waterline {-height:0.0000} m, after 120 s at {-body.position.y:0.0000} m, heaving {body.velocity.y:0.00000} m/s");
        Assert.AreEqual(height, body.position.y, 2e-3f);
        Assert.AreEqual(0f, body.velocity.y, 1e-3f);
        Assert.AreEqual(0f, w.Force.x, d.mass * 1e-3f);
        Assert.AreEqual(0f, w.Force.z, d.mass * 1e-3f);
        Assert.AreEqual(Vector3.zero, w.WaterVelocity);
    }

    [Test]
    public void ABreakingWatersCrestsReachTheHullAsGiven()
    {
        var d = BoatDesign.Canoe;
        var w = Water(d);
        float height = w.Afloat(d.mass);
        var water = new BreakingLevelWater();
        Pushed(w, Body(d, height), water, 1);
        TestContext.Out?.WriteLine($"breaking {water.breaking} with crests at {water.crest}: the hull's water {w.WaterVelocity}, reach {w.Reach}, inflow {w.Inflow}, square {w.Square}");
        Assert.IsTrue(w.Breaking);
        Assert.AreEqual(water.crest, w.CrestVelocity);
        Assert.AreEqual(water.Reach, w.Reach);
        Assert.AreEqual(water.Inflow, w.Inflow);
        Assert.AreEqual(water.Square, w.Square);
        Assert.AreEqual(water.breaking, w.BreakingAt(Vector3.zero));
        Assert.AreEqual(water.breaking, w.BreakingOf(0));
        Assert.Greater(w.WaterVelocity.x, 0f);
        Assert.Less(w.WaterVelocity.x, BreakingWater.SurgeShare(water.breaking, 0f, water.Surge) * water.crest.x);
        Assert.AreEqual(0f, w.WaterVelocity.z, 1e-6f);

        water.breaking = 0f;
        Pushed(w, Body(d, height), water, 1);
        Assert.AreEqual(Vector3.zero, w.WaterVelocity, "a water that breaks nowhere near does not surge");

        var calm = Water(d);
        Pushed(calm, Body(d, height), new LevelWater(), 1);
        Assert.IsFalse(calm.Breaking);
        Assert.AreEqual(Vector3.zero, calm.CrestVelocity);
        Assert.AreEqual(BreakingWater.Reach, calm.Reach, "a water that knows no crests has a gale's reach");
        Assert.AreEqual(BreakingWater.Inflow, calm.Inflow);
        Assert.AreEqual(BreakingWater.Square, calm.Square);
        Assert.AreEqual(0f, calm.BreakingAt(Vector3.zero));
    }

    [Test]
    public void TheDefaultTuningIsTheHullsOldOneAndHoldsItsLimits()
    {
        var d = HullWaterParameters.Default;
        var w = new HullWater();
        Assert.AreEqual(d, w.Parameters);
        Assert.IsNull(d.Fault());
        Assert.AreEqual(1f, d.slips);
        Assert.AreEqual(-1f, d.slipsAcross);
        Assert.AreEqual(100f, d.pressureLinear);
        Assert.AreEqual(520f, d.pressureQuadratic);
        Assert.AreEqual(2f, d.pressureFalloff);
        Assert.AreEqual(100f, d.suctionLinear);
        Assert.AreEqual(200f, d.suctionQuadratic);
        Assert.AreEqual(2f, d.suctionFalloff);
        Assert.AreEqual(0.5f, d.eddy);
        Assert.AreEqual(160f, d.slamAt);
        Assert.AreEqual(2f, d.slamPower);
        Assert.AreEqual(8f, d.slamMost);
        Assert.AreEqual(5f, d.waterlineLength);
        Assert.AreEqual(0.03f, d.waveDragAtHullSpeed);
        Assert.AreEqual(1f, d.referenceSpeed);
        Assert.AreEqual(0f, d.dragMass);
        Assert.AreEqual(0f, d.planingDrag);
        Assert.AreEqual(0f, d.speedWall);
    }

    static readonly string[] AtLeastNothing = { "slips", "pressureLinear", "pressureQuadratic", "suctionLinear", "suctionQuadratic", "eddy", "slamMost", "waterlineLength", "waveDragAtHullSpeed", "dragMass", "planingDrag", "speedWall" };
    static readonly string[] OverNothing = { "pressureFalloff", "suctionFalloff", "slamAt", "slamPower", "referenceSpeed" };

    static HullWaterParameters With(string field, float value)
    {
        object t = HullWaterParameters.Default;
        typeof(HullWaterParameters).GetField(field).SetValue(t, value);
        return (HullWaterParameters)t;
    }

    [Test]
    public void EachNumberOutOfItsRangeIsNamedAndRefused()
    {
        Assert.AreEqual(18, typeof(HullWaterParameters).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Length, "every tuning number has its limit here");
        foreach (var field in AtLeastNothing)
        {
            Assert.IsNull(With(field, 0f).Fault(), field + " may be 0");
            foreach (var bad in new[] { -0.01f, float.NaN, float.PositiveInfinity })
            {
                var fault = With(field, bad).Fault();
                Assert.IsNotNull(fault, $"{field} = {bad}");
                StringAssert.StartsWith(field + " ", fault);
                var e = Assert.Throws<ArgumentOutOfRangeException>(() => With(field, bad).Validated());
                StringAssert.Contains(field, e.Message);
                Assert.Throws<ArgumentOutOfRangeException>(() => new HullWater { Parameters = With(field, bad) });
            }
        }
        foreach (var field in OverNothing)
        {
            Assert.IsNull(With(field, 0.01f).Fault(), field + " may be small");
            foreach (var bad in new[] { 0f, -1f, float.NaN, float.NegativeInfinity })
            {
                var fault = With(field, bad).Fault();
                Assert.IsNotNull(fault, $"{field} = {bad}");
                StringAssert.StartsWith(field + " ", fault);
            }
        }
        Assert.IsNull(With("slipsAcross", -1f).Fault(), "slipsAcross under 0: as along");
        Assert.IsNull(With("slipsAcross", 0f).Fault());
        Assert.IsNotNull(With("slipsAcross", float.NaN).Fault());
        Assert.Throws<ArgumentOutOfRangeException>(() => new HullWater { referenceSpeed = 0f });
        Assert.Throws<ArgumentOutOfRangeException>(() => new HullWater { slamAt = float.NaN });
        var w = new HullWater { slips = 0.5f };
        Assert.Throws<ArgumentOutOfRangeException>(() => w.eddy = -1f);
        Assert.AreEqual(0.5f, w.Parameters.eddy, "a refused number leaves the tuning as it was");
        Assert.AreEqual(0.5f, w.slips);
    }

    [Test]
    public void TheSameInputsGiveTheSameResults()
    {
        var d = BoatDesign.Longship;
        float height = Water(d).Afloat(d.mass);
        var waves = new SeaWaves();
        waves.Build(7, new SeaWeather { windStrength = 4.5f, swellHeight = 1.5f, swellLength = 60f, swellToward = new Vector2(1f, 0f) });
        waves.Advance(3.0);
        var sea = new OpenSea(waves) { strength = 4.5f };
        var a = Water(d);
        var b = Water(d);
        var ba = Moving(d, height);
        var bb = Moving(d, height);
        for (int i = 0; i < 200; i++)
        {
            ba.Pushes.Clear();
            bb.Pushes.Clear();
            a.Step(ba, sea, true, Step);
            b.Step(bb, sea, true, Step);
            Assert.AreEqual(ba.Force, bb.Force, $"step {i}");
            Assert.AreEqual(ba.Torque, bb.Torque, $"step {i}");
            Assert.AreEqual(a.Slam, b.Slam, $"step {i}");
            Assert.AreEqual(a.Capped, b.Capped, $"step {i}");
            ba.velocity += ba.Force / d.mass * Step + ba.gravity * Step;
            bb.velocity += bb.Force / d.mass * Step + bb.gravity * Step;
            ba.position += ba.velocity * Step;
            bb.position += bb.velocity * Step;
        }
        TestContext.Out?.WriteLine($"200 steps on a breaking swell, twice: the last push {ba.Force} both times, breaking {a.Breaking}");
        Assert.IsTrue(a.Breaking);
    }
}
