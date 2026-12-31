// The order in which the open sea is filled (SeaOnTheWay, SeaLaid) on worlds 1 to 3: the same whoever lays it, in no shore's waters, one thing soon after another on every way out of home, what can be heard at home's end, the middle left to what lies half way, nothing on the first crossing, a row to the lee and gulls to windward; and what lies on the way is never written in the crew's book.
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaOnTheWayTests
{
    static readonly ConcurrentDictionary<int, System.Lazy<(KnownIsles isles, SeaLaid laid)>> worlds = new();

    static (KnownIsles isles, SeaLaid laid) Of(int seed) => worlds.GetOrAdd(seed, s => new System.Lazy<(KnownIsles, SeaLaid)>(() => Laid(s))).Value;

    static (KnownIsles, SeaLaid) Laid(int seed)
    {
        var isles = new KnownIsles(seed, PaceSettings.Default);
        return (isles, SeaLaid.Of(isles, isles.Lanes(), WindBelts.For(seed, PaceSettings.Default), _ => float.PositiveInfinity));
    }

    static List<SeaOnTheWay.Way> HomesWays(KnownIsles isles)
    {
        var home = isles.isles[0];
        var shores = isles.isles.Where(i => !i.stormy && i != isles.isles[1]).Select(i => new LaidShore { key = i.key, at = i == home ? IslandPlan.Home(isles.seed).DockHead : i.centre, half = i.half, home = i == home }).ToList();
        return SeaOnTheWay.Ways(shores).Where(w => w.often).ToList();
    }

    [Test]
    public void TwoMachinesLayTheSameSea([Values(1, 2, 3)] int seed)
    {
        var (_, once) = Of(seed);
        var (_, again) = Laid(seed);
        CollectionAssert.AreEqual(once.all.Select(l => (l.number, l.what, l.order, l.at, l.turn, l.birds, l.large)), again.all.Select(l => (l.number, l.what, l.order, l.at, l.turn, l.birds, l.large)));
        Assert.Greater(once.all.Count, 300);
    }

    [Test]
    public void NothingLiesInAShoresWaters([Values(1, 2, 3)] int seed)
    {
        var (isles, laid) = Of(seed);
        foreach (var l in laid.all) Assert.GreaterOrEqual(isles.isles.Min(i => KnownIsles.FromShore(i, l.at)), SeaOnTheWay.Clear - 400f, $"{l.what} of a {l.order} at {l.at}");
    }

    [Test]
    public void OnEveryWayOutOfHomeTheNextIsSoonSeen([Values(1, 2, 3)] int seed)
    {
        var (isles, laid) = Of(seed);
        var ways = HomesWays(isles);
        Assert.Greater(ways.Count, 2);
        foreach (var w in ways)
        {
            var along = World.Offset(w.from.at, w.to.at) / w.length;
            float last = -1f, longest = 0f;
            for (float s = 0f; s <= w.length; s += 50f)
            {
                var at = World.Wrap(w.from.at + along * s);
                if (isles.isles.Min(i => KnownIsles.FromShore(i, at)) < SeaOnTheWay.Clear) last = s;
                else if (laid.all.Any(l => World.Distance(l.at, at) < 500f)) last = s;
                longest = Mathf.Max(longest, s - last);
            }
            TestContext.Out?.WriteLine($"{w.length:0} m to {w.to.key}: {longest:0} m with nothing within 500 m");
            Assert.Less(longest, 1500f);
        }
    }

    [Test]
    public void WhatCanBeHeardStandsAtHomesEnd([Values(1, 2, 3)] int seed)
    {
        var (_, laid) = Of(seed);
        var dock = IslandPlan.Home(seed).DockHead;
        var near = laid.all.Where(l => World.Distance(l.at, dock) < 2300f).ToList();
        Assert.IsTrue(near.Any(l => l.what is LaidThing.Seals or LaidThing.Mast));
        Assert.Greater(laid.all.Count(l => l.what == LaidThing.Rock), laid.all.Count(l => l.what == LaidThing.Seals));
    }

    [Test]
    public void TheMiddleIsLeftToWhatLiesHalfWay([Values(1, 2, 3)] int seed)
    {
        var (isles, laid) = Of(seed);
        var home = isles.isles[0];
        foreach (var w in HomesWays(isles))
        {
            var told = new ShoreTold { from = home.key, to = w.to.key, at = home.centre, toward = w.to.at };
            var (thing, at, _) = isles.Way(told, new HashSet<string>(), false);
            if (thing == null) continue;
            var nearest = laid.all.OrderBy(l => World.Distance(l.at, at)).First();
            Assert.Greater(World.Distance(nearest.at, at), 40f, $"{nearest.what} in {thing}");
        }
    }

    [Test]
    public void NothingLiesOnTheFirstCrossing([Values(1, 2, 3)] int seed)
    {
        var home = IslandPlan.Home(seed);
        var cay = IslandPlan.MakeWreck(seed, home, true);
        var (_, laid) = Of(seed);
        for (float t = 0f; t <= 1f; t += 0.05f)
            foreach (var l in laid.all) Assert.Greater(World.Distance(l.at, Vector2.Lerp(cay.dockFrom, home.DockHead, t)), 400f);
    }

    static List<SeaOnTheWay.Laid> OneWay(Vector2 windFrom)
    {
        var shores = new[] { new LaidShore { key = 1, at = Vector2.zero, half = 300f, home = true }, new LaidShore { key = 2, at = new Vector2(0f, 7000f), half = 300f } };
        return SeaOnTheWay.Lay(4, shores, new SeaOnTheWay.Waters { open = at => Mathf.Min(at.magnitude, (at - shores[1].at).magnitude) - 300f, free = _ => true, fish = _ => 0f, windFrom = _ => windFrom });
    }

    [Test]
    public void ThingsAnswerToTheWind()
    {
        var east = OneWay(new Vector2(0.8f, 0.6f));
        Assert.Greater(east.Count, 4);
        Assert.IsTrue(east.Where(l => l.what == LaidThing.Gulls).All(l => l.at.x > 100f), "gulls to windward");
        var row = east.Where(l => l.order == LaidOrder.Row).ToList();
        Assert.IsNotEmpty(row);
        Assert.IsTrue(row.All(l => l.at.x < 0f), "the row to the lee");
        Assert.Less(row[^1].at.y, row[0].at.y, "its far end down the wind");
        var west = OneWay(new Vector2(-0.8f, 0.6f)).Where(l => l.order == LaidOrder.Row).ToList();
        Assert.IsTrue(west.All(l => l.at.x > 0f), "the row to the lee of the other wind");
    }

    [Test]
    public void AFisherLiesWhereACrewComesHomeInTheDark([Values(1, 2, 3)] int seed)
    {
        var (isles, laid) = Of(seed);
        var dock = IslandPlan.Home(seed).DockHead;
        var fishers = laid.all.Where(l => l.what == LaidThing.Fisher).ToList();
        Assert.IsTrue(fishers.Any(f => World.Distance(f.at, dock) < 3500f));
        foreach (var f in fishers)
            foreach (var l in laid.all.Where(l => l.what is LaidThing.Rock or LaidThing.Arch or LaidThing.Seals)) Assert.Greater(World.Distance(l.at, f.at), 40f, "a boat at anchor lies clear of stone");
        Assert.Greater(laid.all.Count(l => l.what == LaidThing.Arch), 3);
    }

    [Test]
    public void ABoatOnTheWayTouchesNothing() => Assert.IsTrue(OneWay(Vector2.right).All(l => Mathf.Abs(l.at.x) > SeaOnTheWay.RockHalf * l.large + 15f));

    [Test]
    public void NothingOnTheWayIsTakenAndARockIsBareOrHasItsSeals()
    {
        var things = Of(1).laid.all.Select(LaidLook.Of).ToList();
        Assert.IsTrue(things.All(m => m.stage == ThingMet.Used && m.laid > 0));
        Assert.IsTrue(things.Where(m => m.bare).All(m => HalfWay.Things[m.thing] == HalfWay.Seals));
        CollectionAssert.AreEquivalent(new[] { HalfWay.Seals, HalfWay.Gulls, HalfWay.Mast }, things.Where(m => !m.fisher).Select(m => HalfWay.Things[m.thing]).Distinct());
        CollectionAssert.AreEquivalent(new[] { 100, 116, 132, 148 }, things.Select(m => LaidLook.OwnOf(m.laid)).Distinct());
    }

    [Test]
    public void SquaresFindOverTheSeamOfTheWorld()
    {
        var squares = new SeaSquares<int>(1500f);
        squares.Add(new Vector2(World.West + 100f, 50f), 7);
        var found = new List<int>();
        squares.Near(new Vector2(World.West + World.Around - 100f, 50f), 300f, found);
        CollectionAssert.AreEqual(new[] { 7 }, found);
        Assert.IsFalse(squares.Any(new Vector2(World.West + World.Around - 100f, 50f), 150f));
    }
}
