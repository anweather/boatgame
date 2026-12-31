// The city's people moment by moment (K33) on a small town laid by hand with its ground (a house a home, a smithy, a play green, a wall with a gate, the sea at the quay's end; K36: an inn with its tables and lamp) and, long, on the bone city of seed 13 and the chalk city of seed 1: nobody shown stands or walks in the sea, in the wall or inside a building, no two stand in one place, a second apart nobody steps further than their own pace, the children play on the green by day and are in by dusk, the old sit, a keeper stands at their shop, the same seed and time give the same people in the same places on a second making, and a call for the 300 nearest gives the nearest within the reach and costs little. K36: the inn's evening company is part out of doors, at its tables or standing with a cup by its lamp, and all in under rain; a child plays on a green within their walk before an open plot, and a green holds its share; the day ends spread, lingering at doors, benches and the quay, so no minute sees more than a small share of those out of doors go in; workmates leave and arrive a little apart; the bone city's evening at its great building is as before. K37: the inn draws its evening company from farther (its own evening walk) and they stay to the evening's end; a child walks farther to a green and still takes the nearer one with room.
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

    public static TalkTown WithAnInn(int seed = 1)
    {
        var t = Little(seed);
        var g = t.ground;
        var inn = t.spots.Find(s => s.kind == TalkSpotKind.Inn);
        var box = new TalkBox { at = new Vector2(39f, -40f), front = Vector2.right, width = 8f, depth = 8f, what = "inn" };
        inn.at = box.at;
        inn.door = box.Door;
        inn.front = Vector2.right;
        g.buildings.Add(box);
        foreach (float y in new[] { -46f, -34f })
        {
            g.tables.Add(new TalkThing { at = new Vector2(45.5f, y), facing = Vector2.right, what = "inn table" });
            g.tableBenches.Add(new TalkThing { at = new Vector2(44.75f, y), facing = Vector2.right, what = "inn bench" });
            g.tableBenches.Add(new TalkThing { at = new Vector2(46.25f, y), facing = Vector2.left, what = "inn bench" });
        }
        g.innLights.Add(new TalkThing { at = new Vector2(45f, -38f), facing = Vector2.right, what = "inn lamp" });
        return t;
    }

    public static (float share, int went, int of, float at) MostGoingIn(CityCrowd c, float from, float to, int least, DaySky sky = null)
    {
        var best = (share: 0f, went: 0, of: 0, at: from);
        var before = c.Everyone(Day, from, sky);
        for (float h = from + 1f / 60f; h <= to + 1e-4f; h += 1f / 60f)
        {
            var now = c.Everyone(Day, h, sky);
            int of = before.Count(f => f.Shown), went = 0;
            for (int k = 0; k < now.Count; k++)
                if (before[k].Shown && !now[k].Shown) went++;
            float share = went / (float)System.Math.Max(least, of);
            if (share > best.share) best = (share, went, of, h);
            before = now;
        }
        return best;
    }

    public static (int fall, int of, float at) LargestFall(CityCrowd c, float from, float to, float minutes)
    {
        var outside = new List<int>();
        for (float h = from; h <= to + 1e-4f; h += 1f / 60f) outside.Add(c.Everyone(Day, h).Count(f => f.Shown));
        var most = (fall: 0, of: 0, at: from);
        int span = Mathf.RoundToInt(minutes);
        for (int k = 0; k + span < outside.Count; k++)
            if (outside[k] - outside[k + span] > most.fall) most = (outside[k] - outside[k + span], outside[k], from + k / 60f);
        return most;
    }

    public static (int together, int mostInAMinute, int same, int of) Apart(Folk folk, bool leaving)
    {
        var times = new Dictionary<TalkSpot, List<float>>();
        foreach (var p in folk.people)
        {
            if (p.work == null || p.atDoor || p.age == AgeBand.Child) continue;
            var d = folk.Day(p, Day);
            int k = leaving ? d.parts.FindLastIndex(x => x.doing == Doing.Work && x.spot == p.work) : d.parts.FindIndex(x => x.doing == Doing.Work && x.spot == p.work);
            int w = leaving ? k + 1 : k - 1;
            if (k < 0 || w < 0 || w >= d.parts.Count || !d.parts[w].Walking) continue;
            if (!times.TryGetValue(p.work, out var l)) times[p.work] = l = new List<float>();
            l.Add(leaving ? d.parts[w].from : d.parts[w].to);
        }
        int together = 0, most = 0, same = 0, of = 0;
        foreach (var l in times.Values)
        {
            if (l.Count < 3) continue;
            of += l.Count;
            if (l.Max() - l.Min() < 1f / 60f) together++;
            foreach (float t in l) most = System.Math.Max(most, l.Count(u => u >= t && u < t + 1f / 60f));
            var s = l.OrderBy(x => x).ToList();
            for (int k = 1; k < s.Count; k++)
                if (s[k] - s[k - 1] < 1e-4f) same++;
        }
        return (together, most, same, of);
    }

    [Test]
    public void TheInnsEveningSpillsOutOfDoorsToItsTablesAndLampAndGoesInUnderRain()
    {
        var t = WithAnInn();
        var c = Crowd(t);
        var inn = t.spots.Find(s => s.kind == TalkSpotKind.Inn);
        var g = t.ground;
        var cs = c.settings;
        int company = 0, outside = 0, sitting = 0, cups = 0;
        foreach (float h in new[] { 19f, 20f })
            foreach (var f in c.Everyone(Day, h))
            {
                var part = c.folk.Day(f.who, Day).PartAt(h);
                if (part.Walking || part.doing != Doing.Gather || part.spot != inn) continue;
                company++;
                Assert.AreEqual(part.outside, f.Shown, $"{f.who.name} at {h}: out of doors {part.outside}, shown {f.Shown}");
                Assert.AreEqual(DayPlanner.OutAtTheInn(c.folk, f.who), part.outside, $"{f.who.name}: the inn's share out of doors");
                if (!f.Shown) continue;
                outside++;
                Assert.IsNull(g.BuildingAt(f.at), $"{f.who.name} at {h} inside a building");
                if (f.pose == CrowdPose.Sitting)
                {
                    sitting++;
                    Assert.That(g.tableBenches.Min(b => (b.at - f.at).magnitude), Is.LessThan(cs.benchSeatMetres * cs.tableSeats * 0.5f + 0.2f), $"{f.who.name} sits at a table");
                }
                else
                {
                    Assert.AreEqual(CrowdPose.Standing, f.pose, $"{f.who.name} at the inn");
                    Assert.AreEqual(CityCrowd.Cup, f.thing, $"{f.who.name} stands with a cup");
                    cups++;
                    Assert.That((f.at - g.innLights[0].at).magnitude, Is.LessThan(cs.cupFromMetres + cs.cupSpreadMetres + 1f), $"{f.who.name} stands by the lamp");
                }
            }
        TestContext.Out?.WriteLine($"the inn at 19 and 20: {company} in its company, {outside} out of doors, {sitting} at a table, {cups} with a cup");
        Assert.That(company, Is.GreaterThan(3), "the inn has an evening company");
        Assert.That(outside, Is.GreaterThan(0).And.LessThan(company), "part of it out of doors, part in");
        Assert.That(sitting, Is.GreaterThan(0), "some sit at the tables");
        var rain = DaySky.Fair();
        for (int h = 17; h < 24; h++) rain.signs[h] = TalkSign.Rain;
        foreach (var f in c.Everyone(Day, 19.5f, rain))
        {
            var part = c.folk.Day(f.who, Day, rain).PartAt(19.5f);
            if (!part.Walking && part.spot == inn && part.doing == Doing.Gather) Assert.IsFalse(f.Shown, $"{f.who.name} out of doors at the inn in the rain");
        }
    }

    [Test]
    public void AChildPlaysOnAGreenWithinTheirWalkFirstAndAGreenHoldsItsShare()
    {
        var t = Little();
        t.ground.open.Add(new TalkBox { at = new Vector2(44f, -62f), front = Vector2.right, width = 6f, depth = 6f, what = "open plot" });
        var folk = new Folk(t);
        var c = new CityCrowd(folk);
        var ps = folk.settings;
        var green = t.ground.greens[0];
        var kids = folk.people.Where(p => p.age == AgeBand.Child && DayPlanner.Plays(folk, p)).ToList();
        int onGreen = folk.people.Count(p => folk.PlayPlace(p) == green), nearerOpen = 0;
        Assert.That(onGreen, Is.LessThanOrEqualTo(folk.Holds(green)), "a green holds its share");
        Assert.AreEqual(System.Math.Max(1, (int)(green.width * green.depth / ps.playSquareMetres)), folk.Holds(green));
        foreach (var p in kids)
        {
            var place = folk.PlayPlace(p);
            bool within = (green.at - p.home.at).magnitude <= ps.greenMetres && DayPlanner.WalkHours(folk, p.home.at, green.at) <= ps.greenWalkMostHours;
            if (within && onGreen < folk.Holds(green)) Assert.AreEqual(green, place, $"{p.name}: the green is within their walk and has room");
            if (place == green && (t.ground.open[0].at - p.home.at).magnitude < (green.at - p.home.at).magnitude) nearerOpen++;
            if (place != null && place != green) Assert.IsTrue(!within || onGreen >= folk.Holds(green), $"{p.name} on an open plot with the green in reach and room on it");
        }
        TestContext.Out?.WriteLine($"{kids.Count} children who play; {onGreen} on the green (holds {folk.Holds(green)}), {nearerOpen} of them with the open plot nearer");
        Assert.That(onGreen, Is.GreaterThan(0), "children on the green");
        Assert.That(nearerOpen, Is.GreaterThan(0), "the green first, though the open plot is nearer");
        foreach (float h in new[] { 10f, 15.5f })
            foreach (var f in c.Everyone(Day, h))
                if (f.pose == CrowdPose.Playing && folk.PlayPlace(f.who) is TalkBox b) Assert.IsTrue(b.Holds(f.at, 0.01f), $"{f.who.name} plays on their green at {h}");
    }

    [Test]
    public void InTheRainFewerAreOutAndWhoeverWalksHurriesWithoutAJump()
    {
        var c = Crowd(Little());
        var rain = DaySky.Fair();
        for (int h = 9; h < 17; h++) rain.signs[h] = TalkSign.Rain;
        float second = (float)(24.0 / c.folk.settings.daySeconds);
        int fair = 0, wet = 0;
        List<float> paces = new(), dry = new();
        var before = c.Everyone(Day, 9f, rain);
        for (float h = 9f + second; h < 18f; h += second)
        {
            var now = c.Everyone(Day, h, rain);
            var fine = c.Everyone(Day, h);
            fair += fine.Count(f => f.Shown);
            dry.AddRange(fine.Where(f => f.Shown && f.pose is CrowdPose.Walking or CrowdPose.Carrying).Select(f => f.pace));
            wet += now.Count(f => f.Shown);
            for (int k = 0; k < now.Count; k++)
            {
                if (now[k].Shown && now[k].pose is CrowdPose.Walking or CrowdPose.Carrying && h < 16.9f)
                {
                    paces.Add(now[k].pace);
                }
                if (before[k].Shown && now[k].Shown) Assert.LessOrEqual((now[k].at - before[k].at).magnitude, Mathf.Max(before[k].pace, now[k].pace) + 0.05f, $"{now[k].who.name} jumps at {h}");
            }
            before = now;
        }
        TestContext.Out?.WriteLine($"out on a fair day {fair}, in the rain {wet}; walking at {paces.Average():0.00} m/s, {dry.Average():0.00} on a fair day");
        Assert.Less(wet, fair * 0.96f);
        Assert.Greater(paces.Average(), dry.Average() * 1.15f);
        Assert.AreSame(c.Day(Day, rain), c.Day(Day, rain), "one sky's day is looked up, not made");
        Assert.AreSame(c.folk.Day(c.folk.people[0], Day, rain), c.folk.Day(c.folk.people[0], Day, rain));
    }

    [Test]
    public void TheInnDrawsItsEveningFromFartherAndItsCompanyStaysToTheEveningsEnd()
    {
        var t = WithAnInn();
        var inn = t.spots.Find(s => s.kind == TalkSpotKind.Inn);
        inn.at = new Vector2(-60f, -6f);
        inn.door = inn.at + Vector2.up * 4f;
        var folk = new Folk(t);
        var ps = folk.settings;
        var c = folk.customs;
        var before = new Folk(t, new PeopleSettings { innWalkMostHours = ps.duskWalkMostHours, innLateHours = ps.lateBedHours });
        int Company(Folk f) => f.people.Count(p => f.Day(p, Day).PartAt(19.5f) is DayPart x && !x.Walking && x.doing == Doing.Gather && x.spot == inn);
        int farther = 0;
        foreach (var p in folk.people)
        {
            var d = folk.Day(p, Day);
            Assert.LessOrEqual(d.WalkHours, DayPlanner.MostWalkHours(folk, p) + 1e-3f, $"{p.name} walks {d.WalkHours:0.00} h");
            int k = d.parts.FindIndex(x => !x.Walking && x.doing == Doing.Gather && x.spot == inn);
            if (k < 0) continue;
            Assert.AreEqual(inn, DayPlanner.InnOfAnEvening(folk, p) ?? inn, p.name);
            float home = DayPlanner.WalkHours(folk, p.home.at, inn.at);
            Assert.LessOrEqual(home, ps.innWalkMostHours + 1e-3f, $"{p.name} lives {home:0.00} h from the inn");
            if (home > ps.duskWalkMostHours) farther++;
            var walk = d.parts.FindIndex(k, x => x.Walking);
            float until = DayPlanner.InnUntil(folk), late = Mathf.Min(24f, until + ps.innLateHours);
            Assert.LessOrEqual(d.parts[walk].to, late + 1e-3f, $"{p.name} home from the inn at {d.parts[walk].to:0.00}");
            bool risesEarly = d.parts.Exists(x => x.doing != Doing.Asleep && x.from < c.wake - 1e-3f && x.to > 1e-3f && x.from < 12f);
            if (!risesEarly) Assert.GreaterOrEqual(d.parts[k].to, Mathf.Min(until - ps.apartHours, late - d.parts[walk].Hours) - 1e-3f, $"{p.name} leaves the inn at {d.parts[k].to:0.00}, before the inn's evening ends at {until:0.00} and with time to be home");
        }
        Assert.AreEqual(Mathf.Min(ps.innUntilHour, c.wake + 24f - ps.leastSleepHours - ps.innLateHours), DayPlanner.InnUntil(folk), "the inn's company stays to 23:00 where the city's dusk ends sooner, or as late as the night's sleep allows");
        Assert.Greater(DayPlanner.InnUntil(folk), c.duskTo, "later than the city's dusk");
        int at2230 = folk.people.Count(p => folk.Day(p, Day).PartAt(22.5f) is DayPart x && !x.Walking && x.doing == Doing.Gather && x.spot == inn);
        TestContext.Out?.WriteLine($"at 22:30 {at2230} at the inn");
        Assert.Greater(at2230, 0, "the inn has company at 22:30");
        TestContext.Out?.WriteLine($"the inn at 19:30: {Company(before)} with an evening walk of {ps.duskWalkMostHours} game hours, {Company(folk)} with {ps.innWalkMostHours}; {farther} live beyond the old walk");
        Assert.Greater(farther, 0, "some come from beyond the old evening walk");
        Assert.Greater(Company(folk), Company(before), "the inn's evening company is larger");
    }

    [Test]
    public void WhereTheEveningIsAtTheGreatBuildingTheInnHasItsRegularsAndTravellersLodgingThere()
    {
        var t = WithAnInn();
        t.voice = "bone";
        t.kind = SettlementKind.City;
        var folk = new Folk(t);
        var ps = folk.settings;
        var inn = t.spots.Find(s => s.kind == TalkSpotKind.Inn);
        var lodgers = folk.people.FindAll(p => p.lodger);
        int count = Townsfolk.LodgersAt(t, ps);
        Assert.That(count, Is.InRange(ps.lodgersFrom, ps.lodgersTo));
        Assert.AreEqual(count, lodgers.Count, "travellers lodge at the inn");
        Assert.AreEqual(t.people + count, folk.people.Count, "the town's own people and the travellers");
        Assert.AreEqual(folk.people.Count, folk.people.Select(p => p.name).Distinct().Count(), "every name its own");
        foreach (var p in lodgers)
        {
            Assert.AreEqual(inn.at, p.home.at, $"{p.name} lodges at the inn");
            Assert.IsNull(p.work, $"{p.name} is a traveller");
            Assert.IsTrue(DayPlanner.Regular(folk, p), p.name);
        }
        int regulars = 0;
        foreach (var p in folk.people)
        {
            if (p.lodger || !DayPlanner.Regular(folk, p)) continue;
            regulars++;
            foreach (var q in folk.HouseholdOf(p))
                if (q.age != AgeBand.Child) Assert.IsTrue(DayPlanner.Regular(folk, q), $"{q.name} shares {p.name}'s household's evening");
            Assert.LessOrEqual(DayPlanner.WalkHours(folk, p.home.at, inn.at), ps.innWalkMostHours + 1e-3f, $"{p.name} lives near the inn");
        }
        TestContext.Out?.WriteLine($"{regulars} regulars, {lodgers.Count} lodgers");
        foreach (var p in folk.people)
            foreach (var x in folk.Day(p, Day).parts)
            {
                if (x.Walking) continue;
                if (x.doing == Doing.Gather && x.spot == inn) Assert.IsTrue(DayPlanner.Regular(folk, p), $"{p.name} at the inn's evening is a regular or a traveller");
                if (x.doing == Doing.Great) Assert.IsFalse(DayPlanner.Regular(folk, p), $"{p.name} at the great building is no regular");
            }
        Assert.Greater(folk.people.Count(p => folk.Day(p, Day).PartAt(21f) is DayPart x && !x.Walking && x.doing == Doing.Gather && x.spot == inn), 0, "the inn has company at 21:00");
        var chalk = new Folk(WithAnInn());
        Assert.AreEqual(0, chalk.people.Count(p => p.lodger || DayPlanner.Regular(chalk, p)), "where the evening is at the inn, it is everyone's as before");
    }

    [Test]
    public void AChildWalksFartherToAGreenAndStillTakesTheNearerOne()
    {
        var t = Little();
        t.ground.greens.Clear();
        t.ground.greens.Add(new TalkBox { at = new Vector2(-14f, -9f), front = Vector2.up, width = 5f, depth = 4f, what = CityOpenGreen });
        t.ground.greens.Add(new TalkBox { at = new Vector2(-32f, -14f), front = Vector2.up, width = 12f, depth = 12f, what = CityOpenGreen });
        var folk = new Folk(t);
        var ps = folk.settings;
        var before = new Folk(t, new PeopleSettings { greenWalkMostHours = 0.75f, greenMetres = 150f });
        int OnGreens(Folk f) => f.people.Count(p => f.PlayPlace(p) is TalkBox b && t.ground.greens.Contains(b));
        int farther = 0;
        var count = new Dictionary<TalkBox, int>();
        foreach (var p in folk.people)
        {
            if (!(folk.PlayPlace(p) is TalkBox b) || !t.ground.greens.Contains(b)) continue;
            float h = DayPlanner.WalkHours(folk, p.home.at, b.at);
            Assert.LessOrEqual(h, ps.greenWalkMostHours + 1e-3f, $"{p.name}: their green {h:0.00} h off");
            Assert.LessOrEqual((b.at - p.home.at).magnitude, ps.greenMetres, p.name);
            if (h > 0.75f) farther++;
            foreach (var o in t.ground.greens)
                if (o != b && DayPlanner.WalkHours(folk, p.home.at, o.at) < h && (o.at - p.home.at).magnitude <= ps.greenMetres)
                    Assert.GreaterOrEqual(count.GetValueOrDefault(o), folk.Holds(o), $"{p.name} walks past a nearer green with room");
            count[b] = count.GetValueOrDefault(b) + 1;
            Assert.LessOrEqual(count[b], folk.Holds(b), "a green holds its share");
            Assert.LessOrEqual(folk.Day(p, Day).WalkHours, DayPlanner.MostWalkHours(folk, p) + 1e-3f, p.name);
            Assert.IsTrue(DayPlanner.WalksFar(folk, p), p.name);
        }
        TestContext.Out?.WriteLine($"children on the greens: {OnGreens(before)} with a walk of 0.75 game hours, {OnGreens(folk)} with {ps.greenWalkMostHours}; {farther} beyond the old walk; the greens hold {string.Join(", ", t.ground.greens.Select(folk.Holds))}");
        Assert.Greater(farther, 0, "some walk farther to a green");
        Assert.Greater(OnGreens(folk), OnGreens(before), "more children on the greens");
    }

    [Test]
    public void TheDaysEndSpreadsOverAnHourAndFewGoInWithinOneMinute()
    {
        var c = Crowd(WithAnInn());
        var ps = c.folk.settings;
        int doors = 0, quays = 0;
        foreach (var p in c.folk.people)
            foreach (var x in c.folk.Day(p, Day).parts)
            {
                if (x.doing != Doing.Linger) continue;
                Assert.That(x.Hours, Is.LessThanOrEqualTo(ps.lingerMostHours + 1e-4f), $"{p.name} lingers too long at {x.from:0.00}");
                if (p.age == AgeBand.Child) Assert.That(x.to, Is.LessThanOrEqualTo(c.folk.customs.duskFrom + 1e-4f), $"{p.name}, a child, lingers past dusk");
                if (x.spot == null) doors++;
                else quays++;
            }
        var most = MostGoingIn(c, 16f, 24f, ps.goInLeast);
        var fall = LargestFall(c, 16f, 22f, 10f);
        TestContext.Out?.WriteLine($"{doors} lingering at a door or bench, {quays} at their work by the water; going in within a minute at most {most.went} of {most.of} at {most.at:0.00}; the largest fall in ten minutes {fall.fall} of {fall.of} at {fall.at:0.00}");
        Assert.That(doors, Is.GreaterThan(0), "some linger at their door");
        Assert.That(most.share, Is.LessThanOrEqualTo(ps.goInMostShare), "no minute in which more than a small share go in");
        var rain = DaySky.Fair();
        for (int h = 16; h < 24; h++) rain.signs[h] = TalkSign.Rain;
        foreach (var p in c.folk.people)
            foreach (var x in c.folk.Day(p, Day, rain).parts)
                Assert.IsFalse(x.doing == Doing.Linger && x.to > 16f, $"{p.name} lingers in the rain at {x.from:0.00}");
    }

    [Test]
    public void WorkmatesLeaveAndArriveALittleApart()
    {
        var folk = new Folk(Little());
        var ps = folk.settings;
        foreach (bool leaving in new[] { true, false })
        {
            var (together, most, same, _) = Apart(folk, leaving);
            TestContext.Out?.WriteLine($"{(leaving ? "leaving" : "arriving")}: {together} workplaces all within a minute, the most within a minute {most}, {same} at the same moment");
            Assert.AreEqual(0, together, "no workplace's people all within one game minute");
            Assert.AreEqual(0, same, "no two of one workplace at the same moment");
        }
        var c = folk.customs;
        foreach (var p in folk.people)
        {
            if (p.work == null || p.atDoor || p.age == AgeBand.Child) continue;
            var d = folk.Day(p, Day);
            int k = d.parts.FindIndex(x => x.doing == Doing.Work && x.spot == p.work);
            if (k > 0 && d.parts[k - 1].Walking && d.parts[k - 1].from > c.wake + 0.5f) Assert.That(Mathf.Abs(d.parts[k - 1].to - c.work[0].from), Is.LessThanOrEqualTo(ps.apartHours + 1e-4f), $"{p.name} arrives within {ps.apartHours} of the hour");
        }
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
    public void AskingWhoIsSeenAgainMakesNoGarbage()
    {
        var c = Crowd(Little());
        var got = new List<CrowdFigure>();
        c.Seen(Day, 12f, Vector2.zero, 200f, got);
        long from = System.GC.GetAllocatedBytesForCurrentThread();
        for (int r = 0; r < 20; r++) c.Seen(Day, 12f + r * 0.01f, Vector2.zero, 200f, got);
        long made = (System.GC.GetAllocatedBytesForCurrentThread() - from) / 20;
        TestContext.Out?.WriteLine($"{got.Count} seen, {made} bytes made a call");
        Assert.That(got.Count, Is.GreaterThan(10));
        Assert.That(made, Is.LessThan(256), "the city's people ask every frame (C40: their garbage 22 KB a frame on the main street)");
    }

    [Test]
    public void AskingAPersonsFairDayAgainMakesNoGarbage()
    {
        var folk = new Folk(Little());
        foreach (var p in folk.people) folk.Day(p, Day);
        long from = System.GC.GetAllocatedBytesForCurrentThread();
        foreach (var p in folk.people) folk.Day(p, Day).PartAt(12f);
        long made = System.GC.GetAllocatedBytesForCurrentThread() - from;
        TestContext.Out?.WriteLine($"{folk.people.Count} people's days asked again, {made} bytes made");
        Assert.That(made, Is.LessThan(256), "the city's doors and windows ask every person's day every step (C40)");
        Assert.AreSame(folk.Day(folk.people[0], Day, DaySky.Fair()), folk.Day(folk.people[0], Day), "a fair sky asked by name is the same day");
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
    [TestCase(1, "bone")]
    [TestCase(6, "chalk")]
    public void InTheBoneAndChalkCitiesNobodyIsInTheSeaTheWallOrABuildingAndNobodyJumps(int seed, string which)
    {
        CityPlanTests.OnlyInPlay(seed, which);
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
    public void NobodySitsDownWhereAnotherOnlyTurnedRoundAndSatAgain([Values("chalk", "bone")] string which)
    {
        int seed = which == "chalk" ? 6 : 13;
        CityPlanTests.OnlyInPlay(seed, which);
        var (c, _) = City(seed, which);
        for (int day = 1; day <= 6; day++)
            for (float h = 0f; h < 24f; h += 0.5f) Assert.AreEqual(0, StillPairs(c.Everyone(day, h)), $"two in one place on day {day} at {h}");
    }

    [Test, Category("Long")]
    [TestCase(13, "bone")]
    [TestCase(1, "bone")]
    [TestCase(6, "chalk")]
    public void InTheBoneAndChalkCitiesTheDayEndsSpreadWorkmatesGoApartAndChildrenPlayOnTheGreens(int seed, string which)
    {
        CityPlanTests.OnlyInPlay(seed, which);
        var (c, _) = City(seed, which);
        var ps = c.folk.settings;
        var g = c.town.ground;
        var most = MostGoingIn(c, 0f, 24f, ps.goInLeast);
        var fall = LargestFall(c, 16f, 22f, 10f);
        TestContext.Out?.WriteLine($"{c.town.name}: going in within a minute at most {most.went} of {most.of} at {most.at:0.00}; the largest fall in ten minutes {fall.fall} of {fall.of} at {fall.at:0.00}");
        Assert.That(most.share, Is.LessThanOrEqualTo(ps.goInMostShare), "no minute in which more than a small share go in");
        Assert.That(fall.fall, Is.LessThanOrEqualTo(fall.of / 2), "the lanes never empty at once");
        foreach (bool leaving in new[] { true, false })
        {
            var (together, inAMinute, same, of) = Apart(c.folk, leaving);
            TestContext.Out?.WriteLine($"{c.town.name} {(leaving ? "leaving" : "arriving")}: {together} workplaces all within a minute, the most within a minute {inAMinute}, {same} of {of} at the same moment as another");
            Assert.AreEqual(0, together, "no workplace's people all within one game minute");
            Assert.That(inAMinute, Is.LessThanOrEqualTo(MostInAMinute), "the most of one workplace within one game minute");
            Assert.That(same, Is.LessThanOrEqualTo(of / 100), "two of one workplace at the same moment only by chance, when a walk is longer than the time to its hour");
        }
        var held = new Dictionary<TalkBox, int>();
        foreach (var p in c.folk.people)
            if (c.folk.PlayPlace(p) is TalkBox b) held[b] = held.GetValueOrDefault(b) + 1;
        foreach (var b in g.greens) Assert.That(held.GetValueOrDefault(b), Is.LessThanOrEqualTo(c.folk.Holds(b)), "a green holds its share");
        int onGreens = c.Everyone(Day, 15.5f).Count(f => f.pose == CrowdPose.Playing && g.greens.Any(b => b.Holds(f.at, 0.01f)));
        TestContext.Out?.WriteLine($"{c.town.name}: {onGreens} children on the greens at 15:30");
        if (which == "bone")
        {
            Assert.That(onGreens, Is.GreaterThan(0), "children on the greens");
            foreach (float h in new[] { 19f, 21f })
            {
                int great = c.folk.people.Count(p => c.folk.Day(p, Day).PartAt(h) is DayPart x && !x.Walking && x.doing == Doing.Great);
                TestContext.Out?.WriteLine($"{c.town.name}: {great} at the great building at {h}");
                var inn = c.town.Spot(TalkSpotKind.Inn);
                int atInn = c.folk.people.Count(p => c.folk.Day(p, Day).PartAt(h) is DayPart x && !x.Walking && x.doing == Doing.Gather && x.spot == inn);
                TestContext.Out?.WriteLine($"{c.town.name}: {atInn} at the inn at {h}");
                Assert.That(atInn, Is.GreaterThan(0), $"the inn's regulars and lodgers at {h}");
                if (seed == 13)
                {
                    Assert.AreEqual(h < 20f ? GreatEvening : GreatLater, great, $"the great building's evening at {h}: 5 before K36, 7 after K39 gave the households by the yard the boatwright's trade first, then K40's longer evening walk to it, 11 at 19 since C84 mended the streets, 9 at 19 and 10 at 21 since C97 laid places where the main roads meet (houses moved off them, the walks changed; not the places' wells), 8 at 19 and 15 at 21 since C97's main roads run to a place or meet a road near square (the rib hall's road laid again, the walks changed), 11 at 21 since C94's streets of 8, 6 and 3 m (the homes laid again, the walks changed: 10 sitting and 1 walking at 21 against 11 and 4), 8 at 21 since C99 kept Mawas's west row outside the wall as a suburb (its homes no longer laid again inside, the walks changed), 0 at 19 and 1 at 21 since B380 smoothed the ground round the island's middle (Mawas laid round a quay at the bay's head; the layout's city, C134, is to gather them again), 0 at both since the squares lie level (brief 489), 0 and 1 again since they stand on shelves (brief 491)");
                    Assert.AreEqual(h < 20f ? InnEvening : InnLater, atInn, $"the inn at {h}: 4 at 19 and 5 at 21, fewer than at the great building before B380; 5 at 19 and 6 at 21 since the squares lie level (brief 489, some streets and doors moved); 4 and 5 again since they stand on shelves (brief 491)");
                }
                else Assert.That(great, Is.GreaterThan(0), $"someone at the great building at {h}");
            }
        }
        Assert.That(g.tables.Count, Is.GreaterThan(0), "tables by the inn");
        Assert.That(g.innLights.Count, Is.EqualTo(1), "a light by the inn");
    }

    const int GreatEvening = 0, GreatLater = 1, InnEvening = 4, InnLater = 5, MostInAMinute = 4, NearestAtNoon = 248;
    const float NearestReach = 450f;

    [Test, Category("Long")]
    public void ACallForTheThreeHundredNearestCostsLittleAndIsTheSameOnASecondMaking()
    {
        var (c, _) = City(13, "bone");
        var eye = c.town.Spot(TalkSpotKind.Market).at;
        var got = new List<CrowdFigure>();
        c.Seen(Day, 12f, eye, NearestReach, got);
        Assert.AreEqual(NearestAtNoon, got.Count, "the nearest at noon (338 within 400 m before C94's narrower streets, 289 after: its homes lie farther out; 300 of 300 asked before B380 smoothed the ground round the island's middle, 247 since: Mawas laid round a quay at the bay's head; 248 since the squares lie level, brief 489)");
        var self = Process.GetCurrentProcess();
        var before = self.TotalProcessorTime;
        for (int r = 0; r < 200; r++) c.Seen(Day, 8f + r * 0.05f, eye, NearestReach, got);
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

    [Test]
    public void ThePeoplesGroundKnowsTheQuaysStoneAndNobodyStandsAtItsLip()
    {
        var (shape, sites) = CityPlanTests.Settle(6, "chalk");
        var plan = sites.city;
        var town = TalkTowns.From(6, 1, plan, Vector2.zero);
        TalkTowns.Land(town, shape);
        var (from, to) = CityPaving.QuayLine(plan);
        Vector2 way = (to - from).normalized, side = new(way.y, -way.x), middle = Vector2.Lerp(from, to, 0.8f);
        Assert.That(town.ground.laid(middle), Is.EqualTo(CityPaving.QuayDeck(0f)).Within(0.01f));
        Assert.That(town.ground.laid(middle + side * (CityPaving.QuayWide * 0.5f + 0.3f)), Is.Null);
        Assert.That(town.ground.stands(middle), Is.True, "in the middle of the pier");
        Assert.That(town.ground.stands(middle + side * (CityPaving.QuayWide * 0.5f - 0.1f)), Is.False, "at its lip");
    }
}
