// Broken rock that would hold a player is choked with fallen stone (brief 601, HollowsChoked): a pit gets a heap one can step out over and no more than that, a pocket under an overhang is found too, a gully however long is one hollow, what one can leave is left as it was, and a hollow nobody can see is filled whole.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class HollowsChokedTests
{
    const int Wide = 24;

    static HollowsChoked Of(Func<int, int, (float floor, float roof)[]> column)
    {
        var first = new int[Wide * Wide + 1];
        var free = new bool[Wide * Wide];
        List<float> floor = new(), roof = new();
        for (int c = 0; c < Wide * Wide; c++)
        {
            foreach (var (f, r) in column(c % Wide, c / Wide))
            {
                floor.Add(f);
                roof.Add(r);
            }
            first[c + 1] = floor.Count;
            free[c] = c % Wide == 0 || c / Wide == 0 || c % Wide == Wide - 1 || c / Wide == Wide - 1;
        }
        return new HollowsChoked(Wide, Wide, first, floor.ToArray(), roof.ToArray(), free);
    }

    static (float, float)[] Open(float floor) => new[] { (floor, float.MaxValue) };

    static bool In(int x, int z, int x0, int x1, int z0, int z1) => x >= x0 && x <= x1 && z >= z0 && z <= z1;

    [Test]
    public void APitGetsAHeapOneStepsOutOverAndNoMore()
    {
        var of = Of((x, z) => Open(In(x, z, 8, 14, 8, 14) ? 0f : 4f));
        Assert.That(of.left, Is.Zero);
        Assert.That(of.heaped.Values.Max(), Is.InRange(3f, 4f));
        Assert.That(of.heaped.Count, Is.LessThan(49), "the whole pit was filled");
        foreach (int c in of.heaped.Keys) Assert.That(In(c % Wide, c / Wide, 8, 14, 8, 14), Is.True, "stone lies outside the pit");
    }

    [Test]
    public void WhatOneCanLeaveIsLeftAsItWas()
    {
        Assert.That(Of((x, z) => Open(In(x, z, 8, 14, 8, 14) ? 3.2f : 4f)).heaped, Is.Empty, "a hollow of 0.8 m");
        Assert.That(Of((x, z) => Open(In(x, z, 8, 14, 8, 14) ? 0f : In(x, z, 1, 7, 10, 11) ? (8 - x) * 0.6f : 4.2f)).heaped, Is.Empty, "a pit with a ramp");
        Assert.That(Of((x, z) => Open(z > 12 ? 9f : 0f)).heaped, Is.Empty, "a cliff's foot");
    }

    [TestCase(false)]
    [TestCase(true)]
    public void AWayOutATownHasWalledUpIsNotCalledSure(bool walled)
    {
        var of = Of((x, z) => Open(In(x, z, 8, 14, 8, 14) ? 0f : In(x, z, 1, 7, 8, 14) ? (8 - x) * 0.3f : 2.4f));
        Assert.That(of.Doubts(0.4f, 2.5f, 1, false, walled ? (x, z, _) => x == 5 : null), walled ? Is.Not.Empty : Is.Empty);
        Assert.That(of.Surely(11, 11, 0f), Is.EqualTo(!walled));
    }

    [Test]
    public void APocketUnderAnOverhangIsFoundToo()
    {
        var of = Of((x, z) => In(x, z, 8, 9, 8, 12) ? Open(0f) : In(x, z, 10, 14, 8, 12) ? new[] { (0f, 3f), (6f, float.MaxValue) } : Open(6f));
        Assert.That(of.left, Is.Zero);
        Assert.That(of.heaped.Count, Is.GreaterThan(0));
    }

    [Test]
    public void AGullyIsOneHollowHoweverLong()
    {
        var of = Of((x, z) => Open(In(x, z, 2, 21, 10, 11) ? 1f : 5f));
        Assert.That(of.left, Is.Zero);
        Assert.That(of.heaped.Count, Is.LessThan(20), "one heap is enough");
    }

    [Test]
    public void AHollowWithNoLipIsFilledWhole()
    {
        var of = Of((x, z) => In(x, z, 9, 12, 9, 12) ? new[] { (2f, 5f), (9f, float.MaxValue) } : Open(9f));
        Assert.That(of.heaped.Count, Is.EqualTo(16));
        Assert.That(of.heaped.Values.Min(), Is.GreaterThanOrEqualTo(5f));
    }

    [Test]
    public void PackedWhileItWaitsItDoubtsTheSame()
    {
        Func<int, int, (float, float)[]> rock = (x, z) => In(x, z, 3, 9, 3, 9) ? new[] { (0f, 2.6f), (3f, 5.1f), (6f, float.MaxValue) } : In(x, z, 14, 20, 12, 20) ? Open((x + z) % 3 * 0.8f) : x == 11 && z > 3 ? Array.Empty<(float, float)>() : Open(3f + x % 4 * 0.3f);
        var kept = Of(rock);
        var again = new HollowsChoked.Packed(Of(rock)).Whole();
        var doubts = kept.Doubts(0.7f, 2.5f, 3);
        Assert.That(doubts, Is.Not.Empty);
        Assert.That(again.Doubts(0.7f, 2.5f, 3), Is.EqualTo(doubts));
        for (int c = 0; c < Wide * Wide; c++)
            for (float y = 0f; y < 9f; y += 0.5f) Assert.That(again.Surely(c % Wide, c / Wide, y), Is.EqualTo(kept.Surely(c % Wide, c / Wide, y)));
    }

    [Test]
    public void AWayOutUnderARoofOfRockIsDoubtedAndOneUnderTheSkyIsNot()
    {
        Func<int, int, (float, float)[]> shaft = (x, z) => In(x, z, 9, 12, 9, 12) ? Open(0f) : In(x, z, 9, 12, 13, 23) ? new[] { (0f, 6f), (12f, float.MaxValue) } : In(x, z, 0, 23, 0, 23) && z < 23 ? Open(12f) : Open(0f);
        Assert.That(Of(shaft).Doubts(0.4f, 2.5f, 1), Is.Empty, "by the metre cubes one walks out through the tunnel");
        Assert.That(Of(shaft).Doubts(0.4f, 2.5f, 1, true), Is.Not.Empty);
        Assert.That(Of((_, _) => Open(3f)).Doubts(0.4f, 2.5f, 1, true), Is.Empty);
    }
}
