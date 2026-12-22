// The lull before a great storm's rogue (#1521, RogueLull): the sea's own waves near the rogue's length stand lower over the last half-minute before it peaks and come back after; only near its path; only near its length; off, the sea is the same to the bit; the same lull every time from the same rogue. And the sea's height at the rogue's focus second by second through the lull and the wall, off against on.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RogueLullTests
{
    const int Seed = 1, Tps = 6;
    const double Start = 5000.0;

    static SeaWaves StormSea()
    {
        var waves = new SeaWaves();
        waves.Build(Seed, new SeaWeather { windStrength = 5.5f, windToward = new Vector2(0f, 1f) });
        waves.Advance(Start);
        return waves;
    }

    static WaveGroup Rogue(float hs) => StormRogues.At(0.0, 0.0, (long)(Start * Tps), 0.0, 1.0, hs, Tps);

    static RogueLull LullOf(WaveGroup w) => new(w.X, w.Z, w.Focus.WayX, w.Focus.WayZ, w.StartRadius, w.Length, w.PeakTick / w.TicksPerSecond);

    static RogueLull Plain => new(0.0, 0.0, 0.0, -1.0, 350.0, 100.0, 1000.0);

    [Test]
    public void TheLullIsThereBeforeThePeakAndGoneAfter()
    {
        var l = Plain;
        foreach (var t in new[] { -60.0, -45.0, -40.0, -34.0, -28.0, -10.0, 0.0, 10.0, 20.0, 30.0 })
            TestContext.Out?.WriteLine($"  {t,4:0} s from the peak: the long waves at the focus at {l.ShareAt(0, 0, 1000 + t, 100):0.00} of their height");
        Assert.AreEqual(1.0, l.ShareAt(0, 0, 1000 - 45, 100), "before it begins");
        Assert.AreEqual(RogueLull.Floor, l.ShareAt(0, 0, 1000 - 20, 100), 1e-12, "the lull, full");
        Assert.AreEqual(RogueLull.Floor, l.ShareAt(0, 0, 1000, 100), 1e-12, "at the peak");
        Assert.That(l.ShareAt(0, 0, 1000 + 10, 100), Is.InRange(RogueLull.Floor, 1.0), "coming back");
        Assert.AreEqual(1.0, l.ShareAt(0, 0, 1000 + RogueLull.Returns, 100), "back");
        Assert.IsTrue(l.Over(1000 + RogueLull.Returns));
        Assert.IsFalse(l.Over(1000 + RogueLull.Returns - 1));
    }

    [Test]
    public void ItLiesAlongThePathAlone()
    {
        var l = Plain;
        double t = 1000 - 15;
        Assert.AreEqual(RogueLull.Floor, l.ShareAt(0, 0, t, 100), 1e-12, "at the focus");
        Assert.AreEqual(RogueLull.Floor, l.ShareAt(0, -350, t, 100), 1e-12, "where it rises");
        Assert.AreEqual(RogueLull.Floor, l.ShareAt(120, -200, t, 100), 1e-12, "beside its path");
        Assert.That(l.ShareAt(220, -200, t, 100), Is.InRange(RogueLull.Floor, 1.0), "fading");
        Assert.AreEqual(1.0, l.ShareAt(300, -200, t, 100), "three lengths off");
        Assert.AreEqual(1.0, l.ShareAt(0, -700, t, 100), "far upwind of where it rises");
        Assert.AreEqual(1.0, l.ShareAt(0, 400, t, 100), "far down the wind of its focus");
    }

    [Test]
    public void OnlyTheWavesNearItsLengthStandLower()
    {
        var l = Plain;
        double t = 1000 - 15;
        foreach (var length in new[] { 20.0, 50.0, 60.0, 80.0, 100.0, 120.0, 145.0, 200.0 })
            TestContext.Out?.WriteLine($"  a wave {length,3:0} m long at {l.ShareAt(0, 0, t, length):0.00} of its height");
        Assert.AreEqual(1.0, l.ShareAt(0, 0, t, 30));
        Assert.AreEqual(1.0, l.ShareAt(0, 0, t, 160));
        Assert.Less(l.ShareAt(0, 0, t, 80), 0.9);
    }

    [Test]
    public void OffTheSeaIsTheSameToTheBit()
    {
        var off = StormSea();
        var on = StormSea();
        var lulls = new RogueLulls();
        lulls.Add(Plain);
        lulls.Step(2000.0);
        on.lulls = lulls;
        Assert.AreEqual(0, lulls.Count, "over, no lull drawn");
        for (int i = 0; i < 200; i++)
        {
            var xz = new Vector2(i * 7.3f - 700f, i * -3.1f + 300f);
            var a = off.Sample(xz);
            var b = on.Sample(xz);
            Assert.AreEqual(a.height, b.height, $"at {xz}");
            Assert.AreEqual(a.velocity, b.velocity, $"at {xz}");
            for (int w = 0; w < off.drawn; w++) Assert.AreEqual(off.Share(w, xz), on.Share(w, xz));
        }
        var places = new Vector3[50];
        for (int i = 0; i < places.Length; i++) places[i] = new Vector3(i * 11f, 0f, i * -5f);
        float[] ha = new float[50], hb = new float[50];
        Vector3[] va = new Vector3[50], vb = new Vector3[50];
        off.SampleMany(places, 50, ha, va, 0f);
        on.SampleMany(places, 50, hb, vb, 0f);
        Assert.AreEqual(ha, hb);
        Assert.AreEqual(va, vb);
    }

    [Test]
    public void TheSameRogueGivesTheSameLullEveryTime()
    {
        var sea = StormSea();
        var a = LullOf(Rogue(sea.SignificantHeight));
        var b = LullOf(Rogue(sea.SignificantHeight));
        Assert.AreEqual(a, b);
        var la = new RogueLulls();
        var lb = new RogueLulls();
        la.Add(a);
        la.Add(b);
        lb.Add(b);
        Assert.AreEqual(1, la.Raised, "raised twice, one lull");
        for (int i = 0; i < 100; i++)
        {
            double t = a.Peak - 50 + i * 0.7;
            la.Step(t);
            lb.Step(t);
            var at = new Vector2(i * 3f - 150f, -i * 4f);
            Assert.AreEqual(la.ShareAt(at, 0.06f), lb.ShareAt(at, 0.06f));
            Assert.AreEqual(a.ShareAt(at.x, at.y, t, 104.0), b.ShareAt(at.x, at.y, t, 104.0));
        }
    }

    [Test]
    public void AtTheFocusTheSeaGoesLowAndThenTheWallComes()
    {
        var sea = StormSea();
        float hs = sea.SignificantHeight;
        var rogue = Rogue(hs);
        var lull = LullOf(rogue);
        var lulls = new RogueLulls();
        lulls.Add(lull);
        double peak = lull.Peak;
        TestContext.Out?.WriteLine($"a great storm's sea, {hs:0.0} m significant; its rogue {rogue.Length:0} m long, rising {rogue.StartRadius:0} m upwind, peaking at the focus {peak - Start:0} s after it rises");
        TestContext.Out?.WriteLine("  s to peak   sea off   sea on   rogue   off+rogue   on+rogue");
        var off = new List<(double t, double h)>();
        var on = new List<(double t, double h)>();
        var at = new Vector2(0f, 0f);
        for (int s = -70; s <= 25; s++)
        {
            double t = peak + s;
            sea.Advance(t);
            sea.lulls = null;
            float hOff = sea.Sample(at).height;
            lulls.Step(t);
            sea.lulls = lulls.Count > 0 ? lulls : null;
            float hOn = sea.Sample(at).height;
            double r = rogue.HeightAt(at.x, at.y, t * Tps);
            off.Add((s, hOff));
            on.Add((s, hOn));
            TestContext.Out?.WriteLine($"  {s,8}   {hOff,7:0.00}   {hOn,6:0.00}   {r,5:0.00}   {hOff + r,9:0.00}   {hOn + r,8:0.00}");
        }
        double Spread(List<(double t, double h)> list, double from, double to)
        {
            double sum = 0;
            int n = 0;
            foreach (var (t, h) in list)
                if (t >= from && t <= to) { sum += h * h; n++; }
            return Math.Sqrt(sum / n);
        }
        double offBefore = Spread(off, -70, -41), onBefore = Spread(on, -70, -41);
        double offLull = Spread(off, -28, -1), onLull = Spread(on, -28, -1);
        double offAfter = Spread(off, 21, 25), onAfter = Spread(on, 21, 25);
        TestContext.Out?.WriteLine($"the sea's own height, root mean square: before the lull {offBefore:0.00} m off, {onBefore:0.00} m on; in the lull (28 s to 1 s before the peak) {offLull:0.00} m off, {onLull:0.00} m on ({onLull / offLull:0.00} of it); after {offAfter:0.00} off, {onAfter:0.00} on");
        Assert.AreEqual(offBefore, onBefore, "before the lull the sea is the same");
        Assert.AreEqual(offAfter, onAfter, "after it, the same again");
        Assert.Less(onLull, 0.85 * offLull, "in the lull the sea stands plainly lower");
    }
}
