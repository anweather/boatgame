using NUnit.Framework;
using UnityEngine;

// A timber log adrift in the core (X51, experiment #1104): lifted at three points along it, it pitches with a 1.5 m swell's slope under it and drifts with the water, not against the waves, with the sea's drift on, and stays about where it lies with it off; held at its middle alone it lay level; a short thing floats on one point; out of the water nothing lifts it.
public class FlotsamFloatTests
{
    const float Dt = CoreBody.PhysicsStep;

    sealed class Watched
    {
        public float pitchRms, slopeRms, pitchWithSlope, drift;
    }

    static OpenSea Swell(bool drifts = false)
    {
        var waves = new SeaWaves { drifts = drifts };
        waves.Build(1104, new SeaWeather { windStrength = 0f, swellHeight = 1.5f, swellLength = 60f, swellToward = new Vector2(1f, 0f) });
        return new OpenSea(waves);
    }

    static CoreBody Log(OpenSea sea)
    {
        float m = Haul.TimberMass, r = Haul.TimberRadius, l = Haul.TimberLength;
        float across = m * (3f * r * r + l * l) / 12f;
        var body = new CoreBody { mass = m, linearDamping = 0.4f, angularDamping = 3f, maxAngularVelocity = 7f };
        body.inertiaTensor = new Vector3(across, across, 0.5f * m * r * r);
        body.rotation = Quaternion.Euler(0f, 90f, 0f);
        sea.waves.Advance(0.0);
        sea.now = 0.0;
        body.position = new Vector3(0f, sea.HeightAt(Vector3.zero), 0f);
        return body;
    }

    static Watched Drift(float settle, float watched, bool drifts = false)
    {
        var sea = Swell(drifts);
        var body = Log(sea);
        var afloat = new FlotsamFloat(Haul.TimberRadius, Vector3.zero, new Vector3(0f, 0f, Haul.TimberLength * 0.5f));
        Assert.AreEqual(3, afloat.Points);
        int steps = Mathf.RoundToInt((settle + watched) / Dt);
        double time = 0.0;
        float startX = 0f, pitch2 = 0f, slope2 = 0f, both = 0f;
        int n = 0;
        for (int s = 0; s < steps; s++)
        {
            sea.waves.Advance(time);
            sea.now = time;
            float wet = afloat.Step(body, sea, !drifts, Dt);
            body.AddTorque(FlotsamFloat.SpinSlowing(wet, body.mass, body.angularVelocity));
            body.Integrate(Dt);
            time += Dt;
            if (time < settle) { startX = body.position.x; continue; }
            sea.waves.Advance(time);
            var f = body.Forward;
            var c = body.WorldCenterOfMass;
            var along = new Vector3(f.x, 0f, f.z).normalized;
            float half = Haul.TimberLength * 0.5f;
            float slope = Mathf.Atan((sea.HeightAt(c + along * half) - sea.HeightAt(c - along * half)) / Haul.TimberLength) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg;
            pitch2 += pitch * pitch;
            slope2 += slope * slope;
            both += pitch * slope;
            n++;
        }
        return new Watched
        {
            pitchRms = Mathf.Sqrt(pitch2 / n),
            slopeRms = Mathf.Sqrt(slope2 / n),
            pitchWithSlope = both / Mathf.Sqrt(pitch2 * slope2),
            drift = body.position.x - startX,
        };
    }

    [Test]
    public void ALogPitchesWithTheSwellUnderIt()
    {
        var w = Drift(10f, 60f);
        TestContext.Out?.WriteLine($"pitch rms {w.pitchRms:0.00} deg, the slope's {w.slopeRms:0.00} deg, together {w.pitchWithSlope:0.000}");
        Assert.Greater(w.pitchRms, 0.6f * w.slopeRms, "it rides the slope, not lying level");
        Assert.Greater(w.pitchWithSlope, 0.9f, "its pitch follows the slope under it");
    }

    [Test]
    public void OverFiveMinutesALogDoesNotCreepAgainstTheWaves()
    {
        var w = Drift(10f, 300f, true);
        TestContext.Out?.WriteLine($"drift along the swell's travel {w.drift:0.00} m in 300 s");
        Assert.Greater(w.drift, -1f, "with the sea's drift (B418) it goes with the waves");
        Assert.Less(w.drift, 30f, "it drifts slowly, not running with the crests");
    }

    [Test]
    public void WithTheSeasDriftOffALogStaysAboutWhereItLies()
    {
        var w = Drift(10f, 300f);
        TestContext.Out?.WriteLine($"drift along the swell's travel {w.drift:0.00} m in 300 s, the sea's drift off");
        Assert.Less(Mathf.Abs(w.drift), 3f, "the water's backward mean is taken off while the sea does not drift");
        Assert.Greater(w.pitchWithSlope, 0.9f, "it still pitches with the slope under it");
    }

    [Test]
    public void AShortThingFloatsOnOnePoint()
    {
        Assert.AreEqual(1, new FlotsamFloat(0.2f, Vector3.zero, new Vector3(0f, 0f, 0.35f)).Points);
        Assert.IsFalse(FlotsamFloat.IsLong(0.2f, 0.8f));
        Assert.IsTrue(FlotsamFloat.IsLong(Haul.TimberRadius, Haul.TimberLength));
    }

    [Test]
    public void OutOfTheWaterNothingLiftsIt()
    {
        var sea = Swell();
        var body = Log(sea);
        body.position += Vector3.up * 5f;
        var afloat = new FlotsamFloat(Haul.TimberRadius, Vector3.zero, new Vector3(0f, 0f, Haul.TimberLength * 0.5f));
        Assert.AreEqual(0f, afloat.Step(body, sea, true, Dt));
    }
}
