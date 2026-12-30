// The night waits (NightWaits): only in its deep hours, only for a crew that is at something and stirs, eased in and out, never more than its most; the hour never turns back and never jumps; who lies down till morning, or hurries the world, has no longer night.
using NUnit.Framework;

public class NightWaitsTests
{
    const double Day = 1200.0;

    static (NightWaits night, float hours) Goes(float fromHour, float seconds, bool going, bool stirs, float step = 0.25f)
    {
        var night = new NightWaits();
        float hour = fromHour, gone = 0f, pace = 1f;
        for (float s = 0f; s < seconds; s += step)
        {
            if (stirs) night.Stirred();
            float held = night.Step(step, hour % 24f, going, Day), on = (step - held) / (float)Day * 24f;
            Assert.That(on, Is.GreaterThan(0f), "the hour never turns back nor stands");
            Assert.That(System.Math.Abs(night.Pace - pace), Is.LessThan(0.05f), "nor jumps");
            pace = night.Pace;
            hour += on;
            gone += on;
        }
        return (night, gone);
    }

    [Test]
    public void TheDeepNightGoesByAtAThirdForACrewThatIsAtIt()
    {
        var (night, hours) = Goes(24f, 120f, true, true);
        Assert.AreEqual(NightWaits.Slowest, night.Pace, 1e-4f);
        Assert.Less(hours, 120f / 50f * 0.45f);
        Assert.AreEqual(hours - 120f / 50f, night.Behind, 0.01f);
    }

    [TestCase(20f, true, true)]
    [TestCase(6f, true, true)]
    [TestCase(24f, false, true)]
    [TestCase(24f, true, false)]
    public void ElseItGoesOn(float from, bool going, bool stirs) => Assert.AreEqual(0f, Goes(from, 60f, going, stirs).night.Behind);

    [Test]
    public void NeverMoreThanItsMostAndThenLaidOnce()
    {
        var night = Goes(24f, 1500f, true, true).night;
        Assert.That(night.Waited, Is.InRange(200f, NightWaits.Most + 12f));
        Assert.IsTrue(night.Done(6f, true));
        float behind = night.Behind;
        Assert.AreEqual(behind, night.Laid());
        Assert.AreEqual((0f, 0f, 1f), (night.Behind, night.Waited, night.Pace));
    }

    [Test]
    public void AHurriedWorldIsNotHeld() => Assert.AreEqual(0f, Goes(24f, 100f, true, true, 2f).night.Behind);
}
