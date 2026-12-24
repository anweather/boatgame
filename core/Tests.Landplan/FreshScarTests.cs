// The fresh scars held to their rules (#1661): few, far apart, on steep rock and never over a way; pale where the rock came away and nowhere else; and what comes down from one told beforehand, the same however the clock is stepped, and never farther out than its own stones lie.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class FreshScarTests
{
    const float Half = 1200f, Step = 4f;
    const int N = 601;
    static readonly Lazy<BrokenCliffs> coast = new(() => Coast(null));

    static BrokenCliffs Coast(List<KeptRound> kept)
    {
        var h = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                float x = i * Step - Half, z = j * Step - Half, inland = z + 14f * BrokenCliffs.Noise(x / 170f, 0f, 3);
                h[j * N + i] = inland < 0f ? Mathf.Max(-8f, inland * 0.3f) : 52f * Mathf.Clamp01(inland / 14f) + 0.02f * inland;
            }
        return new BrokenCliffs(h, N, Step, Half, 11, WallSets.Of(CliffHeadland.Folder, "basalt"), kept);
    }

    static FreshScar One => coast.Value.scars.all[0];

    [Test]
    public void FewAndFarApart()
    {
        var scars = coast.Value.scars;
        TestContext.Out.WriteLine($"{scars.all.Count} fresh of {scars.stretches} stretches");
        Assert.That(scars.all, Is.Not.Empty);
        Assert.That(scars.all.Count * 10, Is.LessThanOrEqualTo(scars.stretches));
        foreach (var a in scars.all)
            foreach (var b in scars.all)
                if (a != b) Assert.That((a.foot - b.foot).magnitude, Is.GreaterThan(FreshScars.Apart));
    }

    [Test]
    public void NoneOverAWay()
    {
        var before = coast.Value.scars.all;
        var way = before[0].foot + before[0].outward * 12f;
        var after = Coast(new List<KeptRound> { new(way, 2f, 3f) }).scars.all;
        Assert.That(before.Any(s => (s.foot - way).magnitude < 20f));
        Assert.That(after.Any(s => (s.foot - way).magnitude < 26f), Is.False);
    }

    [Test]
    public void PaleWhereTheRockCameAwayAndNowhereElse()
    {
        var of = coast.Value;
        var s = One;
        const float cell = 1f;
        int pale = 0, strays = 0, old = 0;
        float size = BrokenSkin.Size(cell);
        foreach (var (x, y, z) in BrokenSkin.Chunks(of, cell))
        {
            var middle = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * size;
            if ((middle - s.middle).magnitude > 60f) continue;
            var skin = BrokenSkin.Made(of, cell, x, y, z, false);
            for (int f = 0; f < skin.faces.Count; f++)
            {
                var at = (skin.at[skin.tris[3 * f]] + skin.at[skin.tris[3 * f + 1]] + skin.at[skin.tris[3 * f + 2]]) / 3f;
                if (!skin.faces[f].fresh)
                {
                    old++;
                    continue;
                }
                pale++;
                if (skin.faces[f].side == RockSide.Heap) continue;
                bool by = false;
                for (int k = 0; k < 27 && !by; k++) by = of.scars.Cut(at + new Vector3(k % 3 - 1, k / 3 % 3 - 1, k / 9 - 1) * 1.5f);
                if (!by) strays++;
            }
        }
        TestContext.Out.WriteLine($"{pale} pale faces, {old} old, {strays} strays");
        Assert.That(pale, Is.GreaterThan(200));
        Assert.That(old, Is.GreaterThan(pale));
        Assert.That(strays, Is.Zero);
    }

    [Test]
    public void ABlockIsToldOfBeforeItComes()
    {
        var s = One;
        double now = 5000.0;
        for (int k = 0; k < 40; k++)
        {
            var block = ScarFalls.NextBlock(s, now);
            Assert.That(block.at, Is.GreaterThan(now));
            Assert.That(block.at - now, Is.LessThan(2.0 * ScarFalls.BlockEvery));
            var told = new List<ScarFall>();
            ScarFalls.Rattle(s, block.at - ScarFalls.WarnsBefore, block.at - 0.01, told);
            Assert.That(told.Count, Is.GreaterThanOrEqualTo(5));
            Assert.That(told.All(t => !t.block));
            Assert.That(told.Min(t => t.at), Is.LessThan(block.at - 4.0));
            now = block.at + 1.0;
            Assert.That(ScarFalls.LastBlock(s, now).at, Is.EqualTo(block.at));
        }
    }

    [Test]
    public void TheSameHoweverTheClockIsStepped()
    {
        var s = One;
        List<double> Fell(double step)
        {
            var some = new List<ScarFall>();
            for (int k = 0; k * step < 3000.0; k++)
            {
                double from = 9000.0 + k * step, to = Math.Min(12000.0, from + step);
                ScarFalls.Pebbles(s, from, to, 0.5f, some);
                ScarFalls.Rattle(s, from, to, some);
                ScarFalls.Shaken(s, 9500.0, s.foot, from, to, some);
            }
            return some.Select(f => f.at).OrderBy(t => t).ToList();
        }
        var whole = Fell(3000.0);
        Assert.That(whole.Count, Is.GreaterThan(50));
        Assert.That(Fell(0.02 * 7), Is.EqualTo(Fell(1.0)));
        Assert.That(Fell(1.0).Count, Is.GreaterThanOrEqualTo(whole.Count));
    }

    [Test]
    public void MorePebblesInWildWeather()
    {
        int Of(float stirred)
        {
            var some = new List<ScarFall>();
            ScarFalls.Pebbles(One, 0.0, 6000.0, stirred, some);
            return some.Count;
        }
        int calm = Of(0f), wild = Of(1f);
        TestContext.Out.WriteLine($"in 100 minutes {calm} pebbles in a calm, {wild} in a storm");
        Assert.That(calm, Is.GreaterThan(20));
        Assert.That(wild, Is.GreaterThan(4 * calm));
        Assert.That(ScarFalls.Stirred(0f, 6f), Is.Zero);
        Assert.That(ScarFalls.Stirred(1f, 0f), Is.EqualTo(1f));
    }

    [Test]
    public void ABlockStaysWhereItsStonesLie()
    {
        var of = coast.Value;
        foreach (var s in of.scars.all)
            for (int slot = 0; slot < 60; slot++)
            {
                var block = ScarFalls.Block(s, slot);
                Assert.That(s.Strewn(block.Lies.x, block.Lies.z, out _), $"{block.Lies} of {s.foot}");
                float Ground(float x, float z) => of.TopAt(x, z, block.Meets.y + 3f);
                var before = block.Place(0f, Ground);
                Assert.That(before.y, Is.GreaterThan(s.foot.y + 2f));
                for (float t = 0.05f; t < block.drops; t += 0.05f)
                {
                    var at = block.Place(t, Ground);
                    Assert.That(at.y, Is.LessThan(before.y));
                    before = at;
                }
                Assert.That(block.Strikes(block.Lies, block.Lasts + 1f, block.Lies), Is.False, "a block at rest strikes nobody");
                Assert.That(block.Strikes(block.Meets, block.drops * 0.98f, block.Meets), "one coming down does");
            }
    }
}
