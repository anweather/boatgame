// The far swell to steer by (H02, Swells.Far; unity/docs/sea-and-waves.md, "The swell to steer by"): within its height, length and way from the drift for every seed and hour, slow enough to keep on one quarter across a crossing, the same for the same seed and moment, and the swell dial scaling its height alone.
using NUnit.Framework;
using UnityEngine;

public class FarSwellTests
{
    static readonly int[] Seeds = { 1, 2, 7, 42, 1234, -5, 99991 };

    static float Bearing(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;

    static float Apart(Vector2 a, Vector2 b) => Mathf.Abs(Mathf.DeltaAngle(Bearing(a), Bearing(b)));

    [Test]
    public void ItsHeightLengthAndPeriodStayWithinTheirRanges()
    {
        foreach (int seed in Seeds)
            for (double h = 0; h < 72; h += 0.25)
            {
                var (_, height, length) = Swells.Far(seed, h * 3600.0);
                Assert.That(height, Is.InRange(1.1f - 1e-4f, 1.3f + 1e-4f), $"seed {seed}, hour {h}");
                Assert.That(length, Is.InRange(90f - 1e-3f, 110f + 1e-3f), $"seed {seed}, hour {h}");
                float period = Mathf.Sqrt(2f * Mathf.PI * length / 9.81f);
                Assert.That(period, Is.InRange(7.55f, 8.45f), $"seed {seed}, hour {h}");
            }
    }

    [Test]
    public void ItRunsTheWayTheSystemsDriftTurnedByNoMoreThanItsTurnAndWander()
    {
        float most = Swells.SwellTurn + Swells.SwellWander + Swells.SwellRipple;
        foreach (int seed in Seeds)
        {
            var drift = WeatherCells.Steering(seed);
            for (double h = 0; h < 72; h += 0.5)
            {
                var (toward, _, _) = Swells.Far(seed, h * 3600.0);
                Assert.AreEqual(1f, toward.magnitude, 1e-4f);
                Assert.LessOrEqual(Apart(toward, drift), most + 1e-3f, $"seed {seed}, hour {h}");
            }
        }
    }

    [Test]
    public void ItTurnsSlowlyEnoughToKeepOnOneQuarter()
    {
        foreach (int seed in Seeds)
            for (double m = 0; m < 48 * 60; m += 5)
            {
                var now = Swells.Far(seed, m * 60.0).toward;
                Assert.LessOrEqual(Apart(now, Swells.Far(seed, (m + 20) * 60.0).toward), 7f, $"seed {seed}, minute {m}, 20 minutes on");
                Assert.LessOrEqual(Apart(now, Swells.Far(seed, (m + 60) * 60.0).toward), 21f, $"seed {seed}, minute {m}, an hour on");
            }
    }

    [Test]
    public void TheSameSeedAndMomentGiveTheSameSwellAndSeedsDiffer()
    {
        var a = Swells.Far(42, 5000.0);
        var b = Swells.Far(42, 5000.0);
        Assert.AreEqual(a.toward, b.toward);
        Assert.AreEqual(a.height, b.height);
        Assert.AreEqual(a.length, b.length);
        int differ = 0;
        foreach (int seed in Seeds)
            if (Apart(Swells.Far(seed, 0.0).toward, a.toward) > 1f) differ++;
        Assert.GreaterOrEqual(differ, Seeds.Length - 2);
    }

    [Test]
    public void TheDialScalesItsHeightAndKeepsItsWayAndLength()
    {
        foreach (double t in new[] { 0.0, 4000.0, 90000.0 })
        {
            var whole = Swells.Far(3, t);
            var one = Swells.Far(3, t, 1f);
            Assert.AreEqual(whole.height, one.height, "1 is the swell exactly as before");
            Assert.AreEqual(whole.toward, one.toward);
            Assert.AreEqual(whole.length, one.length);
            var half = Swells.Far(3, t, 0.5f);
            Assert.AreEqual(whole.height * 0.5f, half.height, 1e-6f);
            Assert.AreEqual(whole.toward, half.toward);
            Assert.AreEqual(whole.length, half.length);
            Assert.AreEqual(0f, Swells.Far(3, t, 0f).height, "0 is none at all");
        }
    }
}
