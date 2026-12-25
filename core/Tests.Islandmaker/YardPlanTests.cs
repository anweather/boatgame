// The yard plan (C148): every home of the valley's fishing quarter and the five village plans gets its outside things by household and trade; nothing blocks a lane or a door, stands in a building or on another home's ground; nothing stands on a steep slope unless chocked; a household without children has no toys; the table is by the door on the sunny side and the woodpile against the lee wall; the same plan gives the same things; the draft catalog is the brief's list.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class YardPlanTests
{
    static readonly Dictionary<string, (YardSite site, List<YardThing> things)> laid = new();

    static (YardSite site, List<YardThing> things) Of(string key)
    {
        if (laid.TryGetValue(key, out var got)) return got;
        var site = YardSites.Of(key);
        got = (site, YardPlan.Lay(site));
        laid[key] = got;
        return got;
    }

    static IEnumerable<string> Sites => YardSites.All;

    static bool Near(YardSite site, int home, ThingKind kind, List<YardThing> things) =>
        things.Any(t => t.home == home && t.kind == kind) || site.laid.Any(l => l.kind == kind && Vector2.Distance(l.at, site.homes[home].door) < 7f && YardPlan.Nearest(site, l.at) == home);

    [Test]
    public void TheDraftCatalogIsTheBriefsListInItsOrder()
    {
        var brief = "Table Bench Stool Chair BoxBed Cradle Chest Shelf Dresser Hearth Pot Kettle Loom SpinningWheel Barrel Basket Sack Crock Woodpile PeatStack Bucket WashTub WaterButt Spade Shovel Hoe Rake Pitchfork Scythe Axe ChoppingBlock Barrow Ladder Anvil Oar NetHeap NetFloat CrabPot FishBasket Broom Ball Hoop SpinningTop Doll ToyBoat Swing Kite Skittles Washline HenCoop Trough";
        Assert.AreEqual(brief, string.Join(" ", Enum.GetNames(typeof(ThingKind)).Take(brief.Split(' ').Length)));
    }

    [TestCaseSource(nameof(Sites))]
    public void EveryHomeIsFilledByItsHousehold(string key)
    {
        var (site, things) = Of(key);
        Assert.Greater(site.homes.Count, key == YardSites.Quarter ? 50 : 5);
        int woodpiles = 0;
        for (int i = 0; i < site.homes.Count; i++)
        {
            var h = site.homes[i];
            var mine = things.Where(t => t.home == i).ToList();
            Assert.GreaterOrEqual(mine.Count, 4, h.name);
            if (h.household.Lone) Assert.IsTrue(mine.Any(t => t.kind == ThingKind.Stool), $"{h.name}: one alone has a stool by the door");
            else Assert.IsTrue(Near(site, i, ThingKind.Bench, things) || Near(site, i, ThingKind.Table, things), $"{h.name}: a seat outside");
            if (Near(site, i, ThingKind.Woodpile, things)) woodpiles++;
        }
        TestContext.Out?.WriteLine($"{key}: {site.homes.Count} homes, {things.Count} things, woodpiles at {woodpiles}");
        Assert.GreaterOrEqual(woodpiles, site.homes.Count * 0.8f, "a woodpile by most homes");
    }

    [TestCaseSource(nameof(Sites))]
    public void NothingBlocksALaneOrADoor(string key)
    {
        var (site, things) = Of(key);
        foreach (var t in things)
        {
            var (a, b, r) = t.Body;
            if (t.kind == ThingKind.Washline)
            {
                foreach (var (line, half) in site.ways) Assert.Greater(YardPlan.ToWay(line, a, b), half, $"{key}: a washline over a way at {a}");
                continue;
            }
            foreach (var (line, half) in site.ways) Assert.GreaterOrEqual(YardPlan.ToWay(line, a, b), half + r + YardPlan.WayRoom - 1e-3f, $"{key}: {t.kind} on a way at {t.at}");
            foreach (var line in site.bounds) Assert.GreaterOrEqual(YardPlan.ToWay(line, a, b), r + YardPlan.BoundRoom - 1e-3f, $"{key}: {t.kind} on a wall or fence at {t.at}");
            if (t.use == YardUse.Stuck) continue;
            foreach (var h in site.homes)
            {
                var (d0, d1) = YardPlan.DoorWay(h);
                Assert.GreaterOrEqual(YardSite.SegmentToSegment(a, b, d0, d1), r + YardPlan.DoorHalf - 1e-3f, $"{key}: {t.kind} before {h.name}'s door");
            }
        }
    }

    [TestCaseSource(nameof(Sites))]
    public void NothingStandsInABuildingOrOnAnotherHomesGround(string key)
    {
        var (site, things) = Of(key);
        var walls = site.homes.Select(YardPlan.Building).Concat(site.buildings).ToList();
        foreach (var t in things)
        {
            var (a, b, r) = t.Body;
            foreach (var w in walls) Assert.GreaterOrEqual(YardPlan.Into(w, a, b, t.kind == ThingKind.Washline ? 0f : r), 0f, $"{key}: {t.kind} in a building at {t.at}");
            foreach (var p in t.kind == ThingKind.Washline ? new[] { a, b, (a + b) * 0.5f } : new[] { t.at }) Assert.AreEqual(t.home, YardPlan.Nearest(site, p), $"{key}: {t.kind} at {p} lies nearer another home");
            foreach (var line in site.bounds)
                for (int i = 1; i < line.Length; i++) Assert.IsFalse(YardSite.Crosses(a, b, line[i - 1], line[i]) && t.kind == ThingKind.Washline, $"{key}: a washline across a bound");
        }
    }

    [TestCaseSource(nameof(Sites))]
    public void NothingStandsOnASteepSlopeUnlessChocked(string key)
    {
        var (site, things) = Of(key);
        int chocked = 0;
        foreach (var t in things)
        {
            var (a, b, r) = t.Body;
            if (t.kind == ThingKind.Washline)
            {
                Assert.LessOrEqual(Mathf.Max(YardPlan.Grade(site, a, a, r), YardPlan.Grade(site, b, b, r)), YardPlan.Steepest + 1e-4f, $"{key}: a washline's post at {a}");
                continue;
            }
            float grade = YardPlan.Grade(site, a, b, r);
            Assert.LessOrEqual(grade, YardPlan.Steepest + 1e-4f, $"{key}: {t.kind} at {t.at}");
            if (grade > YardPlan.Chock && !YardSizes.Small(t.kind)) Assert.IsTrue(t.chocked, $"{key}: {t.kind} at {t.at} on 1 in {1f / grade:0.0} unchocked");
            if (YardSizes.Small(t.kind) && t.use != YardUse.Stuck) Assert.LessOrEqual(grade, YardPlan.Chock + 1e-4f, $"{key}: a small {t.kind} on a slope rolls");
            if (t.chocked) chocked++;
        }
        TestContext.Out?.WriteLine($"{key}: {chocked} of {things.Count} chocked");
        Assert.Less(chocked, things.Count / 4);
    }

    [TestCaseSource(nameof(Sites))]
    public void AHouseholdWithoutChildrenHasNoToys(string key)
    {
        var (site, things) = Of(key);
        int withChildren = 0, withToys = 0;
        for (int i = 0; i < site.homes.Count; i++)
        {
            int toys = things.Count(t => t.home == i && YardSizes.Toy(t.kind));
            if (site.homes[i].household.children == 0) Assert.AreEqual(0, toys, site.homes[i].name);
            else
            {
                withChildren++;
                if (toys > 0) withToys++;
                Assert.LessOrEqual(toys, site.homes[i].household.children + 1);
            }
        }
        Assert.GreaterOrEqual(withToys, withChildren * 0.85f, "toys where children live");
        Assert.IsTrue(things.Where(t => YardSizes.Toy(t.kind) && t.kind != ThingKind.Skittles).All(t => t.use == YardUse.Strayed), "a toy lies where it was left");
    }

    [TestCaseSource(nameof(Sites))]
    public void TheTradeDecidesTheWorkThings(string key)
    {
        var (site, things) = Of(key);
        var fishing = new[] { ThingKind.NetHeap, ThingKind.NetFloat, ThingKind.CrabPot, ThingKind.FishBasket, ThingKind.Oar, ThingKind.ToyBoat };
        var digging = new[] { ThingKind.Spade, ThingKind.Hoe, ThingKind.Shovel, ThingKind.Barrow };
        int fishers = 0, netted = 0;
        for (int i = 0; i < site.homes.Count; i++)
        {
            var trade = site.homes[i].household.trade;
            var mine = things.Where(t => t.home == i).Select(t => t.kind).ToList();
            if (trade == YardTrade.Fisher)
            {
                fishers++;
                if (mine.Any(k => fishing.Contains(k))) netted++;
            }
            else Assert.IsFalse(mine.Any(k => fishing.Contains(k)), $"{site.homes[i].name} ({trade}) has a fisher's gear");
            if (trade != YardTrade.Smith) Assert.IsFalse(mine.Contains(ThingKind.Anvil), site.homes[i].name);
            if (trade is YardTrade.Farmer or YardTrade.Quarryman or YardTrade.Miller) Assert.IsTrue(mine.Any(k => digging.Contains(k)), $"{site.homes[i].name} ({trade}) has no tool of its work");
            if (trade == YardTrade.Smith) Assert.IsTrue(mine.Contains(ThingKind.Anvil), site.homes[i].name);
        }
        Assert.AreEqual(fishers, netted, "every fisher's yard has its gear");
    }

    [TestCaseSource(nameof(Sites))]
    public void TheTableIsByTheDoorOnTheSunnySideAndTheWoodpileOnTheLeeWall(string key)
    {
        var (site, things) = Of(key);
        int tables = 0, sunny = 0, piles = 0, walled = 0, lee = 0;
        foreach (var t in things)
        {
            var h = site.homes[t.home];
            if (t.kind == ThingKind.Table && Vector2.Distance(t.at, h.door) < 4f && Mathf.Abs(Vector2.Dot(h.Across, YardSite.Sun)) >= 0.2f)
            {
                tables++;
                if (Vector2.Dot(t.at - h.door, h.Across) * Vector2.Dot(h.Across, YardSite.Sun) > 0f) sunny++;
            }
            if (t.kind == ThingKind.Woodpile)
            {
                piles++;
                var off = t.at - h.at;
                int side = 0;
                float best = float.MinValue;
                for (int s = 0; s < 4; s++)
                {
                    float d = Vector2.Dot(off, h.Wall(s)) - h.HalfOf(s);
                    if (d > best) { best = d; side = s; }
                }
                if (!t.onWall) continue;
                walled++;
                if (Vector2.Dot(h.Wall(side), YardSite.WindFrom) <= 0.1f) lee++;
            }
        }
        TestContext.Out?.WriteLine($"{key}: tables by the door {sunny} of {tables} on the sunny side; woodpiles {lee} of {walled} on a wall on a lee wall, {piles} in all");
        Assert.GreaterOrEqual(sunny, tables * 0.9f);
        Assert.GreaterOrEqual(walled, piles * 0.8f, "a woodpile stacked against a wall");
        Assert.GreaterOrEqual(lee, walled * 0.6f);
    }

    [Test]
    public void TheSamePlanGivesTheSameThings()
    {
        var site = YardSites.Of(YardSites.Fjord);
        var a = YardPlan.Lay(site);
        var b = YardPlan.Lay(site);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreEqual(a[i].kind, b[i].kind);
            Assert.AreEqual(a[i].at, b[i].at);
            Assert.AreEqual(a[i].turn, b[i].turn);
        }
        Assert.AreEqual(YardHousehold.Of(YardTrade.Fisher, 4242).ToString(), YardHousehold.Of(YardTrade.Fisher, 4242).ToString());
    }

    [Test]
    public void AHouseholdIsFixedByItsNumberAndOnlyTheHumbleLiveAlone()
    {
        int lone = 0, families = 0;
        for (int seed = 0; seed < 400; seed++)
        {
            var h = YardHousehold.Of(YardTrade.Cottager, seed);
            if (h.Lone) lone++;
            if (h.children > 0) families++;
            Assert.IsFalse(YardHousehold.Of(YardTrade.Farmer, seed).Lone);
            Assert.IsFalse(YardHousehold.Of(YardTrade.Gentry, seed).Lone);
            Assert.LessOrEqual(h.children, 5);
        }
        Assert.That(lone, Is.InRange(30, 90));
        Assert.That(families, Is.InRange(220, 310));
    }
}
