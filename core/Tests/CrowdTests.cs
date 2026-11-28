// The city's people moment by moment (K33) on a small town laid by hand with its ground (a house a home, a smithy, a play green, a wall with a gate, the sea at the quay's end) and, long, on the bone city of seed 13 and the chalk city of seed 1: nobody shown stands or walks in the sea, in the wall or inside a building, no two stand in one place, a second apart nobody steps further than their own pace, the children play on the green by day and are in by dusk, the old sit, a keeper stands at their shop, the same seed and time give the same people in the same places on a second making, and a call for the 300 nearest gives the nearest within the reach and costs little.
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CrowdTests
{
    const int Day = 3;
    const float Sea = -104f;

    public static TalkTown Little(int seed = 1)
    {
        var t = TalkTests.Little("chalk", seed);
        foreach (var st in t.streets) st.half = st.rank == 0 ? 6f : st.rank == 1 ? 4f : 2f;
        var g = new TownGround();
        foreach (var h in t.homes)
        {
            h.front = Vector2.left;
            var box = new TalkBox { at = h.at + Vector2.right * 1f, front = Vector2.left, width = 6f, depth = 6f, what = "house" };
            h.door = box.Door;
            g.buildings.Add(box);
        }
        var smithy = t.spots.Find(s => s.name == "Fal's smithy");
        var shop = new TalkBox { at = new Vector2(-70f, 16f), front = Vector2.down, width = 8f, depth = 8f, what = "smithy" };
        smithy.at = shop.at;
        smithy.door = shop.Door;
        smithy.front = Vector2.down;
        g.buildings.Add(shop);
        g.greens.Add(new TalkBox { at = new Vector2(30f, -40f), front = Vector2.right, width = 12f, depth = 12f, what = CityOpenGreen });
        var wall = new TalkWall { inner = 1f, outer = 3f };
        wall.line.Add(new Vector2(-120f, 85f));
        wall.line.Add(new Vector2(120f, 85f));
        g.walls.Add(wall);
        g.gates.Add(new TalkGate { at = new Vector2(0f, 85f), along = Vector2.right, width = 8f });
        g.stalls.Add(new TalkThing { at = new Vector2(-6f, 18f), facing = Vector2.down });
        g.stalls.Add(new TalkThing { at = new Vector2(2f, 18f), facing = Vector2.down });
        g.benches.Add(new TalkThing { at = new Vector2(-9f, 6f), facing = Vector2.right });
        g.Lattice(new Vector2(-160f, -140f), new Vector2(160f, 140f));
        for (int j = 0; j < g.up; j++)
            for (int i = 0; i < g.across; i++) g.dry[j * g.across + i] = g.Point(i, j).y > Sea;
        t.ground = g;
        return t;
    }

    const string CityOpenGreen = "play green";

    static CityCrowd Crowd(TalkTown t) => new CityCrowd(new Folk(t));

    public static (int sea, int wall, int inside) Faults(CityCrowd c, System.Func<Vector2, bool> wet, float stepHours)
    {
        var g = c.town.ground;
        int sea = 0, wall = 0, inside = 0;
        for (float h = 0f; h < 24f; h += stepHours)
            foreach (var f in c.Everyone(Day, h))
            {
                if (!f.Shown) continue;
                if (wet(f.at)) sea++;
                if (g.InWall(f.at)) wall++;
                if (g.BuildingAt(f.at) != null) inside++;
            }
        return (sea, wall, inside);
    }

    public static (float largest, int over) Steps(CityCrowd c)
    {
        float second = (float)(24.0 / c.folk.settings.daySeconds);
        var before = c.Everyone(Day, 0f);
        float largest = 0f;
        int over = 0;
        for (float h = second; h <= 24f; h += second)
        {
            var now = c.Everyone(Day, h);
            for (int k = 0; k < now.Count; k++)
            {
                if (!before[k].Shown || !now[k].Shown) continue;
                float d = (now[k].at - before[k].at).magnitude;
                largest = Mathf.Max(largest, d);
                if (d > Mathf.Max(before[k].pace, now[k].pace) + 0.01f) over++;
            }
            before = now;
        }
        return (largest, over);
    }

    public static int StillPairs(List<CrowdFigure> all)
    {
        var still = all.Where(f => f.Shown && f.pace <= 0f).ToList();
        int n = 0;
        for (int a = 0; a < still.Count; a++)
            for (int b = a + 1; b < still.Count; b++)
                if ((still[a].at - still[b].at).magnitude < 0.5f) n++;
        return n;
    }

    [Test]
    public void NobodyShownIsInTheSeaTheWallOrABuildingAndNoTwoStandInOnePlace()
    {
        var c = Crowd(Little());
        var (sea, wall, inside) = Faults(c, p => p.y <= Sea, 1f / 60f);
        Assert.AreEqual(0, sea, "in the sea");
        Assert.AreEqual(0, wall, "in the wall");
        Assert.AreEqual(0, inside, "inside a building");
        for (float h = 0f; h < 24f; h += 0.25f) Assert.AreEqual(0, StillPairs(c.Everyone(Day, h)), $"two in one place at {h}");
        Assert.That(c.Day(Day).stuck, Is.EqualTo(0), "a way round everything");
    }

    [Test]
    public void ASecondApartNobodyStepsFurtherThanTheirPace()
    {
        var c = Crowd(Little());
        var (largest, over) = Steps(c);
        Assert.AreEqual(0, over, "steps longer than their pace");
        Assert.That(largest, Is.LessThan(c.folk.settings.WalkMetresASecond * 2f), "the largest step a second apart");
        Assert.That(largest, Is.GreaterThan(0.5f), "people walk");
    }

    [Test]
    public void ChildrenPlayOnTheGreenByDayAndAreInByDuskTheOldSitAndAKeeperStandsAtTheShop()
    {
        var t = Little();
        var c = Crowd(t);
        var green = t.ground.greens[0];
        var cd = c.folk.customs;
        int playing = 0, onGreen = 0;
        for (float h = 0f; h < 24f; h += 0.25f)
            foreach (var f in c.Everyone(Day, h))
            {
                if (f.who.age == AgeBand.Child && f.pose == CrowdPose.Playing)
                {
                    playing++;
                    if (green.Holds(f.at)) onGreen++;
                    else Assert.That((f.at - f.who.home.at).magnitude, Is.LessThan(c.folk.settings.outsideMetres + c.folk.settings.outsideSpreadMetres + 6f), $"{f.who.name} plays off the green but by the house");
                }
                if (f.who.age == AgeBand.Child && h >= cd.duskFrom) Assert.IsFalse(f.Shown && f.pace <= 0f, $"{f.who.name}, a child, out at {h} ({f.pose})");
                if (f.who.age == AgeBand.Old && (f.pose == CrowdPose.AtWork || f.pose == CrowdPose.Buying)) Assert.Fail($"{f.who.name}, old, {f.pose} at {h}: the old sit");
            }
        Assert.That(playing, Is.GreaterThan(0), "children play");
        Assert.That(onGreen, Is.GreaterThan(playing / 3), "the children near it play on the green");
        var keeper = c.folk.people.First(p => p.keeper && p.work?.name == "Fal's smithy");
        var noon = c.Of(keeper, Day, 10f);
        Assert.That(noon.pose == CrowdPose.AtWork || noon.pose == CrowdPose.Sitting, $"{keeper.name} at the smithy at ten: {noon.pose}");
        Assert.That((noon.at - t.spots.Find(s => s.name == "Fal's smithy").door).magnitude, Is.LessThan(8f), "by its door");
        Assert.That(t.ground.BuildingAt(noon.at), Is.Null, "outside it");
    }

    [Test]
    public void TheSameSeedAndTimeGiveTheSameCrowdOnASecondMaking()
    {
        var a = Crowd(Little());
        var b = Crowd(Little());
        var other = Crowd(Little(2));
        bool differs = false;
        foreach (float h in new[] { 0f, 6.3f, 9.5f, 12f, 15.7f, 18.2f, 21f })
        {
            var x = a.Everyone(Day, h);
            var y = b.Everyone(Day, h);
            for (int k = 0; k < x.Count; k++)
            {
                Assert.AreEqual(x[k].at, y[k].at, $"{x[k].who.name} at {h}");
                Assert.AreEqual(x[k].pose, y[k].pose, $"{x[k].who.name} at {h}");
                Assert.AreEqual(x[k].heading, y[k].heading, $"{x[k].who.name} at {h}");
            }
            var z = other.Everyone(Day, h);
            for (int k = 0; k < System.Math.Min(x.Count, z.Count); k++)
                if (x[k].at != z[k].at) differs = true;
        }
        Assert.IsTrue(differs, "another seed, another crowd");
        double world = a.folk.talk.TimeOf(Day, 10.5f);
        var byTime = new List<CrowdFigure>();
        var byHour = new List<CrowdFigure>();
        a.Seen(world, Vector2.zero, 80f, byTime);
        a.Seen(Day, 10.5f, Vector2.zero, 80f, byHour);
        Assert.AreEqual(byHour.Select(f => f.at), byTime.Select(f => f.at), "the game time and the day and hour give the same");
    }

    [Test]
    public void TheNearestWithinTheReachAreTheOnesSeen()
    {
        var c = Crowd(Little());
        var got = new List<CrowdFigure>();
        foreach (float h in new[] { 7f, 10f, 12.5f, 16f, 19f })
            foreach (var (eye, reach, most) in new[] { (Vector2.zero, 60f, 300), (new Vector2(50f, -40f), 25f, 300), (Vector2.zero, 200f, 7) })
            {
                c.Seen(Day, h, eye, reach, got, most: most);
                var want = c.Everyone(Day, h).Where(f => f.Shown && (f.at - eye).magnitude <= reach).OrderBy(f => (f.at - eye).sqrMagnitude).ThenBy(f => f.who.index).Take(most).ToList();
                Assert.AreEqual(want.Select(f => f.who.index), got.Select(f => f.who.index), $"at {h}, {reach} m of {eye}");
            }
    }

    [Test]
    public void AWalkerFacesTheWayTheyGoAndAStanderHasAHeading()
    {
        var c = Crowd(Little());
        for (float h = 6f; h < 22f; h += 0.1f)
            foreach (var f in c.Everyone(Day, h))
            {
                if (!f.Shown) continue;
                Assert.AreEqual(1f, f.heading.magnitude, 1e-3f, $"{f.who.name} {f.pose} at {h}");
                if (f.pace <= 0f) continue;
                var next = c.Of(f.who, Day, h + 0.0002f);
                var moved = next.at - f.at;
                if (next.Shown && moved.magnitude > 0.005f) Assert.That(Vector2.Dot(moved.normalized, f.heading), Is.GreaterThan(0f), $"{f.who.name} walking at {h}");
            }
    }

    static readonly Dictionary<string, (CityCrowd crowd, IslandShape shape)> cities = new();

    static (CityCrowd crowd, IslandShape shape) City(int seed, string which)
    {
        string key = seed + which;
        lock (cities)
        {
            if (cities.TryGetValue(key, out var got)) return got;
            var (placed, ws) = CityThemesTests.World1(seed);
            var (shape, sites) = CityPlanTests.Settle(seed, which);
            int place = ws.cityKeys.First(k => ws.ThemeOf(k).id == sites.city.theme.id);
            var town = TalkTowns.From(seed, place, sites.city);
            TalkTowns.Land(town, shape);
            got = (new CityCrowd(new Folk(town)), shape);
            cities[key] = got;
            return got;
        }
    }

    static bool Wet(TalkTown t, IslandShape shape, Vector2 p)
    {
        if (t.ground.Dry(p)) return false;
        float h = shape.Height(p, out _, out bool lake);
        if (h >= 0f && !lake) return false;
        return !t.streets.Any(st => st.Distance(p) <= st.half);
    }

    [Test, Category("Long")]
    [TestCase(13, "bone")]
    [TestCase(1, "chalk")]
    public void InTheBoneAndChalkCitiesNobodyIsInTheSeaTheWallOrABuildingAndNobodyJumps(int seed, string which)
    {
        var (c, shape) = City(seed, which);
        Assert.That(c.town.ground.walls.Count, Is.GreaterThan(0), "a walled city");
        Assert.That(c.town.ground.greens.Count + c.town.ground.open.Count, Is.GreaterThan(0), "greens and open plots");
        var (sea, wall, inside) = Faults(c, p => Wet(c.town, shape, p), 5f / 60f);
        TestContext.Out?.WriteLine($"{c.town.name}: sea {sea}, wall {wall}, inside {inside}; {c.Day(Day).detours} detours, {c.Day(Day).stuck} stuck");
        Assert.AreEqual(0, sea, "in the sea");
        Assert.AreEqual(0, wall, "in the wall");
        Assert.AreEqual(0, inside, "inside a building");
        Assert.AreEqual(0, c.Day(Day).stuck, "a way round everything");
        foreach (float h in new[] { 0f, 9f, 12f, 18f, 21f }) Assert.AreEqual(0, StillPairs(c.Everyone(Day, h)), $"two in one place at {h}");
        var (largest, over) = Steps(c);
        TestContext.Out?.WriteLine($"{c.town.name}: the largest step a second apart {largest:0.00} m");
        Assert.AreEqual(0, over, "steps longer than their pace");
        Assert.That(largest, Is.LessThan(c.folk.settings.WalkMetresASecond * 2f), "never a run");
    }

    [Test, Category("Long")]
    public void ACallForTheThreeHundredNearestCostsLittleAndIsTheSameOnASecondMaking()
    {
        var (c, _) = City(13, "bone");
        var eye = c.town.Spot(TalkSpotKind.Market).at;
        var got = new List<CrowdFigure>();
        c.Seen(Day, 12f, eye, 400f, got);
        Assert.AreEqual(300, got.Count, "the 300 nearest at noon");
        var self = Process.GetCurrentProcess();
        var before = self.TotalProcessorTime;
        for (int r = 0; r < 200; r++) c.Seen(Day, 8f + r * 0.05f, eye, 400f, got);
        self.Refresh();
        double ms = (self.TotalProcessorTime - before).TotalMilliseconds / 200;
        TestContext.Out?.WriteLine($"a call for the 300 nearest: {ms:0.000} ms");
        Assert.That(ms, Is.LessThan(5.0), "a call's cost");
        var (placed, ws) = CityThemesTests.World1(13);
        var (shape, sites) = CityPlanTests.Settle(13, "bone");
        var town = TalkTowns.From(13, c.town.place, sites.city);
        TalkTowns.Land(town, shape);
        var again = new CityCrowd(new Folk(town));
        foreach (float h in new[] { 3f, 9.25f, 12f, 17.9f, 21.5f })
        {
            var a = c.Everyone(Day, h);
            var b = again.Everyone(Day, h);
            for (int k = 0; k < a.Count; k++) Assert.AreEqual(a[k].at, b[k].at, $"{a[k].who.name} at {h}");
        }
    }
}
