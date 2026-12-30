using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What is heard on the castle island (#1823): canes knock only in a wind and more in a hard one; the bell rings at dusk alone, seven times; frogs sing in the dark and hush for whoever comes close; the spout knocks when it is seen to; and asked in small steps or in one, the same is heard.
public class CastleHeardTests
{
    static CastleHeard heard;
    static CastleIsle isle;

    [OneTimeSetUp]
    public void Made() => heard = new CastleHeard(isle = new CastleIsle());

    static List<CastleHeard.Heard> During(double from, double seconds, float hour, Vector3 ear, float wind, double each = 0.1)
    {
        var all = new List<CastleHeard.Heard>();
        for (double t = from; t < from + seconds - 1e-6; t += each)
        {
            float h = Mathf.Repeat(hour + (float)((t - from) / GameDay.Seconds * 24.0), 24f), then = h + (float)(each / GameDay.Seconds * 24.0);
            heard.Now(t, t + each, h, then, ear, wind, all);
        }
        return all;
    }

    [Test]
    public void ThereAreGrovesPoolsAndPerches()
    {
        TestContext.Out?.WriteLine($"{heard.groves.Count} groves, {heard.pools.Count} pools, {heard.perches.Count} perches; the bell at {heard.bell}, the spout at {heard.spout}");
        Assert.Greater(heard.groves.Count, 5);
        Assert.Greater(heard.pools.Count, 10);
        Assert.GreaterOrEqual(heard.perches.Count, CastleHeard.Crows);
        Assert.Less(Mathf.Abs(heard.spout.y - isle.land.Height(new Vector2(heard.spout.x, heard.spout.z)) - CastleSpout.High), 0.2f);
        foreach (var w in isle.land.plan.ways) Assert.Greater(w.Off(new Vector2(heard.spout.x, heard.spout.z), out _), w.half + 1f, $"the spout stands in {w.name}");
    }

    [Test]
    public void CanesKnockInTheWindAlone()
    {
        var ear = heard.groves.OrderByDescending(g => g.canes).First().at;
        int Knocks(float wind) => During(500, 60, 12f, ear, wind).Count(h => h.name.StartsWith(CastleHeard.Bamboo));
        int still = Knocks(0.5f), breeze = Knocks(6f), hard = Knocks(13f);
        TestContext.Out?.WriteLine($"in a minute: {still} in a calm, {breeze} in a breeze, {hard} in a hard wind");
        Assert.AreEqual(0, still);
        Assert.That(breeze, Is.InRange(4, 160));
        Assert.Greater(hard, breeze);
    }

    [Test]
    public void TheBellRingsSevenTimesAtDuskAndAtNoOtherHour()
    {
        var rung = During(0, GameDay.Seconds, 6f, heard.bell + Vector3.right * 200f, 0f).Where(h => h.name == CastleHeard.Bell).ToArray();
        Assert.AreEqual(CastleHeard.Strokes, rung.Length);
        Assert.AreEqual(0, During(0, 500, 6f, heard.bell, 0f).Count(h => h.name == CastleHeard.Bell), "by day");
    }

    [Test]
    public void FrogsSingInTheDarkAndHushForWhoeverComes()
    {
        var pool = heard.pools[heard.pools.Count / 2];
        int Frogs(float hour, Vector3 ear) => During(1000, 40, hour, ear, 0f).Count(h => h.name.StartsWith(CastleHeard.Frogs));
        Assert.AreEqual(0, Frogs(12f, pool));
        int night = Frogs(20f, pool + Vector3.right * 12f);
        TestContext.Out?.WriteLine($"{night} calls in forty seconds of the night");
        Assert.That(night, Is.InRange(12, 80));
        foreach (var h in During(1000, 40, 20f, pool, 0f).Where(h => h.name.StartsWith(CastleHeard.Frogs))) Assert.Greater((h.at - pool).magnitude, 1f, "the one at one's feet is still");
    }

    [Test]
    public void CrowsCallBeforeDark()
    {
        int Crows(float hour) => During(3000, 60, hour, heard.perches[0] + Vector3.right * 30f, 0f).Count(h => h.name.StartsWith(CastleHeard.Crow));
        Assert.AreEqual(0, Crows(11f));
        Assert.AreEqual(0, Crows(22f));
        Assert.That(Crows(16.5f), Is.InRange(2, 12));
    }

    [Test]
    public void TheSpoutIsHeardWhenItIsSeenToKnock()
    {
        double before = 0;
        for (double t = 0; t < CastleSpout.Every; t += 0.01)
        {
            Assert.That(CastleSpout.Lean(t + 0.01) - CastleSpout.Lean(t), Is.InRange(-3.5f, 5.5f), $"it jumps at {t}");
            if (CastleSpout.Lean(t) < CastleSpout.Up - 3f && CastleSpout.Lean(t + 0.01) >= CastleSpout.Up - 3f && t < 5) before = t;
        }
        Assert.AreEqual(CastleSpout.KnocksAt, before, 0.06);
        var all = During(0, 230, 12f, heard.spout + Vector3.right * 5f, 0f);
        Assert.AreEqual(10, all.Count(h => h.name == CastleHeard.Knocks));
        Assert.AreEqual(10, all.Count(h => h.name == CastleHeard.Pours));
    }

    [Test]
    public void SmallStepsAndLargeHearTheSame()
    {
        string[] Told(double each) => During(700, 30, 17.5f, heard.groves[0].at, 8f, each).Where(h => h.name != CastleHeard.Bell && !h.name.StartsWith(CastleHeard.Frogs)).Select(h => $"{h.name} {h.at} {h.pitch}").OrderBy(s => s).ToArray();
        CollectionAssert.AreEqual(Told(0.05), Told(0.5));
    }
}
