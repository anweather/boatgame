// Where a sound whose owner works out its loudness is heard from: its true bearing at every hour of the compass, across the world's seam from both sides, and its lean to one ear less the wider it is.
using NUnit.Framework;
using UnityEngine;

public class HeardFromTests
{
    static float Bearing(Vector3 ear, Vector3 at) => Mathf.Atan2(at.x - ear.x, at.z - ear.z) * Mathf.Rad2Deg;

    [Test]
    public void TheBearingIsTrueAtEveryHourOfTheCompassAndAcrossTheSeam()
    {
        foreach (float x in new[] { 0f, World.East - 200f, World.West + 200f })
            foreach (float far in new[] { 500f, 5000f, 40000f })
                for (int hour = 0; hour < 12; hour++)
                {
                    var ear = new Vector3(x, 2f, 300f);
                    float turn = hour * 30f * Mathf.Deg2Rad;
                    var real = new Vector3(x + Mathf.Sin(turn) * far, 900f, 300f + Mathf.Cos(turn) * far);
                    foreach (var told in new[] { real, new Vector3(World.Wrap(real.x), real.y, real.z) })
                    {
                        var heard = HeardFrom.Place(ear, told);
                        Assert.That(Mathf.Abs(Mathf.DeltaAngle(Bearing(ear, heard), hour * 30f)), Is.LessThan(0.1f), $"{hour} o'clock, {far} m, from x {x}");
                        Assert.That((heard - real).magnitude, Is.LessThan(0.1f));
                    }
                }
    }

    [Test]
    public void APointLeansWhollyAndAllRoundNotAtAll()
    {
        Assert.That(HeardFrom.Lean(0f), Is.EqualTo(1f));
        Assert.That(HeardFrom.Lean(360f), Is.EqualTo(0f).Within(1e-5f));
        for (int w = 10; w <= 360; w += 10) Assert.That(HeardFrom.Lean(w), Is.LessThan(HeardFrom.Lean(w - 10)));
    }

    [Test]
    public void ARoundThingIsAllRoundInItsMiddleHalfTheWorldAtItsEdgeAndNarrowFarOff()
    {
        Assert.That(HeardFrom.RoundWide(0f, 28f), Is.EqualTo(360f));
        Assert.That(HeardFrom.RoundWide(28f, 28f), Is.EqualTo(180f).Within(0.1f));
        Assert.That(HeardFrom.RoundWide(27.99f, 28f), Is.EqualTo(180f).Within(0.2f));
        Assert.That(HeardFrom.RoundWide(560f, 28f), Is.LessThan(6f));
        var (place, lean) = HeardFrom.Round(new Vector3(World.East - 100f, 2f, 0f), new Vector3(World.West + 200f, 0f, 0f), 28f);
        Assert.That(place.x, Is.EqualTo(World.East + 200f).Within(0.05f));
        Assert.That(lean, Is.EqualTo(HeardFrom.Lean(HeardFrom.RoundWide(300f, 28f))).Within(1e-4f));
    }
}
