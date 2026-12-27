using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What holds a stone in a broken cliff and what lets it fall (#1660), on plain made-up rock: a block a third out stays, a long arm breaks near its root and leaves a stub, a neck lets go of what it cannot carry, a loose piece falls, a tower stands; and a stone laid on a slope, a step or another stone touches in three places with its middle between them.
public sealed class RockHoldTests
{
    const int N = 48, Tall = 64;

    static ulong[] Rock(Func<int, int, int, bool> solid)
    {
        var bits = new ulong[N * N];
        for (int z = 0; z < N; z++)
            for (int x = 0; x < N; x++)
                for (int y = 0; y < Tall; y++)
                    if (solid(x, y, z)) bits[z * N + x] |= 1UL << y;
        return bits;
    }

    static bool At(ulong[] bits, int x, int y, int z) => (bits[z * N + x] >> y & 1UL) != 0UL;

    static bool Wall(int x, int y, int z) => x < 20;

    static List<(int cubes, Vector3 middle)> Fallen(ulong[] rock)
    {
        var hold = new RockHold(N, Tall, N);
        hold.Fall(rock, 1f);
        var fell = hold.fell.ToList();
        Assert.That(new RockHold(N, Tall, N).Fall(rock, 1f), Is.Zero, "asked again nothing more falls");
        return fell;
    }

    [Test]
    public void ABlockAThirdOutStays()
    {
        var rock = Rock((x, y, z) => Wall(x, y, z) || x < 22 && y >= 30 && y < 34 && z >= 20 && z < 26);
        Assert.That(Fallen(rock), Is.Empty);
    }

    [Test]
    public void ALongArmBreaksNearItsRoot()
    {
        var rock = Rock((x, y, z) => Wall(x, y, z) || x < 32 && y >= 30 && y < 33 && z >= 20 && z < 23);
        Assert.That(Fallen(rock).Sum(f => f.cubes), Is.GreaterThan(80));
        Assert.That(At(rock, 20, 31, 21), "a stub is left");
        Assert.That(At(rock, 26, 31, 21), Is.False);
    }

    [Test]
    public void ANeckLetsGoOfWhatItCannotCarry()
    {
        var rock = Rock((x, y, z) => Wall(x, y, z) || x == 20 && y == 30 && z == 21 || x > 20 && x < 26 && y >= 28 && y < 33 && z >= 19 && z < 24);
        Assert.That(Fallen(rock).Sum(f => f.cubes), Is.GreaterThan(120));
        Assert.That(At(rock, 23, 30, 21), Is.False);
    }

    [Test]
    public void WhatTouchesNothingFalls()
    {
        var rock = Rock((x, y, z) => Wall(x, y, z) || x >= 30 && x < 34 && y >= 30 && y < 34 && z >= 20 && z < 24);
        Assert.That(Fallen(rock).Sum(f => f.cubes), Is.GreaterThanOrEqualTo(64));
        Assert.That(At(rock, 31, 31, 21), Is.False);
    }

    [Test]
    public void ATowerStandsAndItsTopBesideItDoesNot()
    {
        bool Tower(int x, int y, int z) => x >= 30 && x < 33 && z >= 30 && z < 33 && y < 40 || y < 4;
        Assert.That(Fallen(Rock(Tower)), Is.Empty);
        var rock = Rock((x, y, z) => Tower(x, y, z) || x >= 33 && x < 39 && z >= 30 && z < 33 && y >= 38 && y < 44);
        Assert.That(Fallen(rock).Sum(f => f.cubes), Is.GreaterThan(60));
    }

    [Test]
    public void ABroadArchStandsByItsHeart()
    {
        var rock = Rock((x, y, z) => z >= 10 && z < 30 && (x < 8 || x >= 40 || y >= 36 && y < 56));
        Assert.That(Fallen(rock), Is.Empty);
    }

    [Test]
    public void AWallCutOffBelowTheBoxHoldsNothing()
    {
        static bool Slab(int x, int y, int z) => x >= 30 && x < 34 && z >= 20 && z < 24;
        Assert.That(new RockHold(N, Tall, N).Fall(Rock((x, y, z) => Wall(x, y, z) || Slab(x, y, z)), 1f), Is.Zero, "to the box's floor it stands");
        var hangs = new bool[N * N];
        for (int c = 0; c < hangs.Length; c++) hangs[c] = Slab(c % N, 0, c / N);
        var hold = new RockHold(N, Tall, N);
        hold.Fall(Rock((x, y, z) => Wall(x, y, z) || Slab(x, y, z)), 1f, 1f, hangs);
        Assert.That(hold.fell.Sum(f => f.cubes), Is.EqualTo(4 * 4 * Tall), "told that it hangs, it falls whole");
    }

    [TestCase(0f)]
    [TestCase(0.5f)]
    [TestCase(-1f)]
    public void AStoneLiesOnThreePlacesRoundItsMiddle(float kind)
    {
        float Bed(float x, float z, float from) => kind < 0f ? (x > 0.3f ? 0.5f : 0f) + 0.1f * (z - 12f * Mathf.Round(z / 12f)) : kind * x;
        int lies = 0;
        var laid = new List<RestingStone>();
        for (int k = 0; k < 60; k++)
        {
            float U(int what) => Seeded.Unit(k, what, 41);
            var rock = CliffStones.Cut[k % CliffStones.PlainFrom];
            rock.Volume(out var middle);
            var s = RestingStone.Of(rock, middle, 0.4f + 1.4f * U(1));
            s.Tip(new Vector3(U(2) - 0.5f, U(3) - 0.5f, U(4) - 0.5f).normalized, 6f * U(5));
            s.at = new Vector3(6f * (U(6) - 0.5f), 0f, 12f * k);
            s.at.y = Bed(s.at.x, s.at.z, 0f) + s.round;
            if (!new StoneRest(Bed).Settle(s, 2f * s.round)) continue;
            StoneRest.Press(s);
            lies++;
            laid.Add(s);
        }
        var said = StonesLie.Of(laid, Bed);
        TestContext.Out.WriteLine($"{said}");
        Assert.That(lies, Is.GreaterThan(50));
        Assert.That(said.faults, Is.Empty);
    }

    [Test]
    public void StonesThrownOnOnePlaceLieOnOneAnother()
    {
        float Bed(float x, float z, float from) => 0f;
        var rest = new StoneRest(Bed);
        for (int k = 0; k < 12; k++)
        {
            var rock = CliffStones.Cut[k];
            rock.Volume(out var middle);
            var s = RestingStone.Of(rock, middle, 1.4f - 0.08f * k);
            s.at = new Vector3(0.6f * (k % 3), 3f, 0.7f * (k / 3));
            if (!rest.Settle(s, 1f)) continue;
            StoneRest.Press(s);
            s.Stand();
            rest.near.Add(s);
        }
        var said = StonesLie.Of(rest.near, Bed);
        TestContext.Out.WriteLine($"{said}");
        Assert.That(rest.near.Count, Is.GreaterThan(6));
        Assert.That(said.faults, Is.Empty);
    }
}
