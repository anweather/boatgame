using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What rain does to the ground that drains to a place (RunOff, RainPast, #1748, #1749): a small steep catchment answers in minutes and is dry within the hour, a broad one rises after the rain is over and falls slowly, its ford dry before and to the knee after; and whoever begins to look late has the same water as who was there.
public class RunOffTests
{
    const double Begins = 40000.0;

    static Catchment Of(float drains, float longest)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(longest / Catchment.Bin));
        var late = new float[n];
        for (int k = 0; k < n; k++) late[k] = (2f * k + 1f) / (n * n);
        return new Catchment(drains, late, Vector2.zero);
    }

    static readonly Catchment Gully = Of(2500f, 60f), Small = Of(50000f, 330f), Hill = Of(150000f, 600f), Broad = Of(1.5e6f, 2450f);

    static Func<double, float> Rains(float minutes) => t => t >= Begins && t < Begins + minutes * 60.0 ? 1f : 0f;

    static float After(Catchment of, float rain, float after)
    {
        double now = Begins + (rain + after) * 60.0;
        return RunOff.Flow(of, RainPast.At(now, Rains(rain)), now);
    }

    static (float flow, float minutes) Most(Catchment of, float rain)
    {
        float most = 0f, at = 0f;
        for (float m = -rain; m < 90f; m += 0.5f)
            if (After(of, rain, m) is var f && f > most) (most, at) = (f, m);
        return (most, at);
    }

    [Test]
    public void DryWeatherIsThin()
    {
        Assert.That(After(Broad, 18f, -40f), Is.EqualTo(0.075f).Within(0.002f));
        Assert.That(RunOff.Depth(0.075f, 5f, 0.02f), Is.EqualTo(0.04f).Within(0.01f));
        Assert.That(RunOff.Shown(After(Gully, 18f, -40f)), Is.EqualTo(0f));
        Assert.That(RunOff.Brown(1f), Is.EqualTo(0f));
    }

    [Test]
    public void ASmallSteepGullyAnswersInMinutesAndIsDryWithinTheHour()
    {
        Assert.That(RunOff.Shown(After(Gully, 18f, -15f)), Is.GreaterThan(0.9f));
        Assert.That(After(Gully, 18f, 4f), Is.LessThan(0.3f * After(Gully, 18f, 0f)));
        Assert.That(RunOff.Shown(After(Gully, 18f, 20f)), Is.EqualTo(0f));
        Assert.That(After(Small, 18f, 60f), Is.LessThan(0.02f * After(Small, 18f, 0f)));
    }

    [TestCase(9f, 14f)]
    [TestCase(18f, 8f)]
    [TestCase(38f, 2f)]
    public void ABroadIslandsStreamIsHighestAfterTheRainHasGone(float rain, float noted)
    {
        var (flow, minutes) = Most(Broad, rain);
        Assert.That(minutes, Is.GreaterThan(1f));
        Assert.That(minutes, Is.LessThan(34f), $"the note says {noted}");
        Assert.That(flow, Is.InRange(2.5f, 15f));
        Assert.That(After(Broad, rain, 90f), Is.LessThan(0.1f * flow));
    }

    [Test]
    public void ItsFordIsDryBeforeAndToTheKneeForHalfAnHourAndMore()
    {
        FordState Ford(float after) => RunOff.Ford(RunOff.Depth(After(Broad, 18f, after), 5f, 0.02f));
        Assert.That(Ford(-18f), Is.EqualTo(FordState.Dry));
        Assert.That(Enumerable.Range(-18, 100).Count(m => Ford(m) >= FordState.ToTheKnee), Is.InRange(20, 50));
        Assert.That(Ford(90f), Is.LessThan(FordState.ToTheKnee));
        Assert.That(RunOff.Hinders(0f), Is.EqualTo(1f));
        Assert.That(RunOff.Hinders(3f), Is.GreaterThan(0.3f));
    }

    [Test]
    public void ItIsHeardAndBrownWellBeforeItIsToTheKnee()
    {
        float brown = float.NaN, heard = float.NaN, knee = float.NaN;
        for (float m = -18f; m < 40f; m += 0.25f)
        {
            float flow = After(Broad, 18f, m), times = RunOff.Times(flow, Broad.drains);
            if (float.IsNaN(brown) && RunOff.Brown(times) > 0.4f) brown = m;
            if (float.IsNaN(heard) && RunOff.Rumble(flow, times) > 0.1f) heard = m;
            if (float.IsNaN(knee) && RunOff.Depth(flow, 5f, 0.02f) > RunOff.Knee) knee = m;
        }
        Assert.That(knee - brown, Is.GreaterThan(2f));
        Assert.That(knee - heard, Is.GreaterThan(2f));
    }

    [Test]
    public void WhoComesLateHasTheSameWater()
    {
        float Weather(double t) => Mathf.Clamp01(Mathf.Sin((float)(t / 700.0)));
        double now = 52345.6;
        RainPast there = null;
        for (double t = now - 5000.0; t < now; t += 7.3) there = RainPast.At(t, Weather, there);
        there = RainPast.At(now, Weather, there);
        var late = RainPast.At(now, Weather);
        foreach (var of in new[] { Gully, Small, Hill, Broad }) Assert.That(RunOff.Flow(of, there, now), Is.EqualTo(RunOff.Flow(of, late, now)));
        Assert.That(RunOff.FanOf(Hill, there, now).reach, Is.EqualTo(RunOff.FanOf(Hill, late, now).reach));
    }

    [Test]
    public void ItNeverJumpsFromOneMomentToTheNext()
    {
        float was = -1f, most = Most(Small, 9f).flow;
        RainPast past = null;
        for (double t = Begins - 60.0; t < Begins + 3000.0; t += 1.0)
        {
            past = RainPast.At(t, Rains(9f), past);
            float flow = RunOff.Flow(Small, past, t);
            if (was >= 0f) Assert.That(Mathf.Abs(flow - was), Is.LessThan(0.02f * most), $"{t - Begins} s");
            was = flow;
        }
    }

    [Test]
    public void TheFanGrowsWithTheWaterAndIsGoneAfterAFewHours()
    {
        Fan At(Catchment of, float after)
        {
            double now = Begins + (18f + after) * 60.0;
            return RunOff.FanOf(of, RainPast.At(now, Rains(18f)), now);
        }
        Assert.That(At(Hill, -19f).strength, Is.EqualTo(0f));
        Assert.That(At(Hill, 10f).reach, Is.InRange(60f, 400f));
        Assert.That(At(Broad, 30f).reach, Is.GreaterThan(At(Hill, 30f).reach));
        Assert.That(At(Hill, 60f).strength, Is.LessThan(At(Hill, 10f).strength));
        Assert.That(At(Hill, 60f).drifted, Is.GreaterThan(At(Hill, 10f).drifted));
        Assert.That(At(Hill, 200f).strength, Is.LessThan(0.05f));
    }

    [Test]
    public void FarOffTheFanGoesBySlowDegreesAndNotAtOnce()
    {
        Assert.That(RunOff.FanSeen(-50f), Is.EqualTo(1f));
        Assert.That(RunOff.FanSeen(2000f), Is.EqualTo(1f));
        Assert.That(RunOff.FanSeen(3000f), Is.EqualTo(0f));
        for (float off = 2000f; off < 3100f; off += 10f) Assert.That(RunOff.FanSeen(off) - RunOff.FanSeen(off + 10f), Is.InRange(0f, 0.03f));
    }

    [Test]
    public void TheEarHasTheStreamItHearsBestAndNoneOnceItIsDry()
    {
        var one = new Vector2(1f, 2f);
        RunOffHeard.Tell(one, new() { (new[] { new Vector3(0f, 0f, 0f), new Vector3(50f, 0f, 0f) }, 1f), (new[] { new Vector3(60f, 0f, 0f) }, 0.05f) });
        Assert.That(RunOffHeard.Nearest(new Vector3(58f, 0f, 0f), out var at, out float share), Is.True);
        Assert.That(at.x, Is.EqualTo(50f));
        Assert.That(share, Is.GreaterThan(0.9f));
        Assert.That(RunOffHeard.Nearest(new Vector3(500f, 0f, 0f), out _, out _), Is.False);
        RunOffHeard.Tell(one, null);
        Assert.That(RunOffHeard.Nearest(new Vector3(58f, 0f, 0f), out _, out _), Is.False);
    }
}
