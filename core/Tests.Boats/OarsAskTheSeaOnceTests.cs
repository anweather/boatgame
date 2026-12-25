// The ship's blades ask the sea once a step for all of them, and nothing on the back stroke (#1674): rowed two strokes and a half on seed 1's sea, ahead, astern and turning, every push, catch and dip is what it was asked blade by blade, to the bit.
using NUnit.Framework;
using UnityEngine;

public class OarsAskTheSeaOnceTests
{
    const float Step = 0.02f, Strokes = 2.5f;

    static OpenSea Swell()
    {
        var waves = new SeaWaves();
        waves.Build(1, SeaWaves.WithFarSwell(new SeaWeather { windStrength = 4f, windToward = new Vector2(0.6f, 0.8f) }, 1, 0.0, 1f));
        return new OpenSea(waves);
    }

    static PlainBody Hull(BoatDesign d) => new() { mass = d.mass, centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f) };

    [TestCase(1f, 1f), TestCase(-1f, -1f), TestCase(1f, -1f)]
    public void EveryPushIsWhatItWasAskedBladeByBlade(float port, float starboard)
    {
        var d = BoatDesign.Ship;
        var sea = Swell();
        var flow = new Vector3[d.oarBlades.Length];
        Oars alone = new(d) { manned = true, port = port, starboard = starboard }, once = new(d) { manned = true, port = port, starboard = starboard };
        int singles = 0, batches = 0, driven = 0, steps = Mathf.RoundToInt(Strokes * d.strokePeriod / Step);
        float most = 0f;
        for (int k = 0; k < steps; k++)
        {
            sea.waves.Advance(k * Step, 0.0, 0.0);
            PlainBody a = Hull(d), b = Hull(d);
            int singlesBefore = singles, batchesBefore = batches;
            alone.ApplyBlades(a, Step, at => { singles++; return sea.HeightAt(at); }, Vector3.zero);
            once.ApplyBlades(b, Step, at => throw new AssertionException("asked for one blade"), Vector3.zero, (at, n, into) => { batches++; sea.SampleMany(at, n, into, flow); });
            Assert.That(b.Force, Is.EqualTo(a.Force), $"step {k}");
            Assert.That(b.Torque, Is.EqualTo(a.Torque), $"step {k}");
            Assert.That((once.Pull, once.Catches, once.Dips), Is.EqualTo((alone.Pull, alone.Catches, alone.Dips)), $"step {k}");
            bool drive = once.Stroke < Oars.Drive;
            if (drive) driven++;
            Assert.That(batches - batchesBefore, Is.EqualTo(drive ? 1 : 0), $"step {k}: one asking in the drive, none on the back stroke");
            Assert.That(singles - singlesBefore, Is.EqualTo(drive ? d.oarBlades.Length : 0), $"step {k}");
            most = Mathf.Max(most, a.Force.magnitude + a.Torque.magnitude);
        }
        TestContext.Out?.WriteLine($"{steps} steps, {driven} in the drive, up to {most:0} N and N m, {once.Dips} of {once.Catches} blades dipped");
        Assert.That(most, Is.GreaterThan(1000f));
        Assert.That(once.Catches, Is.EqualTo(3 * d.oarBlades.Length));
    }
}
