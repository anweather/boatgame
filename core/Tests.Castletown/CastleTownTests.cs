using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What the castle town promises as it is drawn (#1824), asked of its very faces: what a person reaches on foot from the quay, that its walls are shut but for their gates, that the raft gets in, and what it costs to draw.
public class CastleTownTests
{
    static CastleTown kept;
    static CastleWalk walked;

    static CastleTown Town => kept ??= Whole();

    static CastleTown Whole()
    {
        var town = new CastleTown(new CastlePlan(CastleRecipe.Kept("castle")));
        new CastleRock(town.plan, town.mason).Lay();
        return town;
    }

    static CastlePlan Plan => Town.plan;
    static CastleWalk Walk => walked ??= new CastleWalk(Plan, Town.Faces, new Vector2(478f, -22f));

    static void Reaches(string what, Vector2 at, float y, float round = 0.9f) => Assert.That(Walk.Reached(at, y, round), Is.True, $"{what} at {at}, {y:F1} m up, is not reached on foot from the quay");

    [Test]
    public void EveryGateIsReachedAndPassed()
    {
        foreach (var g in Plan.gates)
        {
            Vector2 inside = g.at - g.outward * 6f, outside = g.at + g.outward * (g.spans + 6f);
            Reaches($"inside {g.name}", inside, Plan.ground.High(inside));
            Reaches($"outside {g.name}", outside, Plan.ground.High(outside));
        }
    }

    [Test]
    public void EveryStreetAndAlleyIsWalkedFromEndToEnd()
    {
        foreach (var w in Plan.ways)
            for (float t = 1f; t < w.line.Length; t += 3f)
            {
                Vector2 at = w.line.At(t);
                bool bridge = Plan.gates.Any(g => (g.at + g.outward * 5f - at).magnitude < 13f), beyond = Mathf.Abs(at.y) > 150f;
                if (!bridge && !beyond) Reaches($"{w.name}, {t:F0} m along", at, Plan.ground.High(at), 0.8f);
            }
    }

    [Test]
    public void OneWalksTheWholeOfBothWalls()
    {
        foreach (bool castle in new[] { true, false })
        {
            var wall = castle ? Plan.holdWall : Plan.townWall;
            for (int k = 0; k < wall.points.Length; k++)
            {
                if (castle && k == Plan.recipe.castle.gate) continue;
                Reaches($"tower {k} of the {(castle ? "castle" : "town")}'s wall", wall.points[k], CastleWalls.WalkHigh(Plan, castle, k), 1.6f);
            }
        }
    }

    [Test]
    public void TheStablesTheRangeTheGardensAndTheChurchAreReached()
    {
        float ground = Plan.recipe.castle.ground;
        Reaches("the stables' yard", CastleWard.StableYard, ground);
        Reaches("a stall", CastleWard.StableYard + new Vector2(-1.4f, 11.6f), ground, 1.6f);
        Reaches("the archers' line", CastleWard.RangeLine, ground);
        foreach (float butt in CastleWard.Butts) Reaches($"the butt at {butt} m", CastleWard.RangeLine + new Vector2(-butt + 1.6f, 13f - Array.IndexOf(CastleWard.Butts, butt) * 13f), ground, 1.2f);
        Reaches("the north garden", CastleWard.GardenNorth, ground, 2f);
        Reaches("the south garden", CastleWard.GardenSouth, ground, 2f);
        var church = Plan.plots.First(p => p.use == CastlePlan.Use.Church);
        Reaches("the church's nave", church.at, church.floor, 1.2f);
        Reaches("a jetty's end", new Vector2(520f, -40f), CastleGround.QuayTop);
    }

    static readonly float First = Plan.recipe.castle.ground + CastleHouse.Base;

    [Test]
    public void EveryHallOfTheCastleAndItsRoofAreReached()
    {
        for (int storey = 0; storey <= CastleHouse.Storeys; storey++)
            for (int q = 0; q < 4; q++)
                foreach (var (name, x, z) in new[] { ("the landing", 11.5f, 0f), ("a hall", 26f, 2f), ("a tower", 41f, 41f) })
                    if (name != "a tower" || storey == CastleHouse.Storeys || CastleHouse.UseOf(storey, q) != CastleUse.Shut)
                        Reaches($"{name} on floor {storey}", Plan.middle + CastleHouse.Turned(q, x, z), First + storey * CastleHouse.Storey, 1.3f);
    }

    [Test]
    public void EveryDoorOfTheEightRoomsIsPassedBothWaysByItself()
    {
        var doors = CastleHouse.Doorways().ToList();
        Assert.That(doors.Count, Is.EqualTo(8 * 7));
        foreach (var d in doors)
            foreach (var (from, to, way) in new[] { (d.beyond, d.within, "in"), (d.within, d.beyond, "out") })
            {
                Vector2 begin = Plan.middle + from, end = Plan.middle + to, mid = (begin + end) * 0.5f;
                var got = Walk.From(begin, p => (p - mid).magnitude > 2.4f);
                float y = First + d.storey * CastleHouse.Storey;
                int cell = CastleWalk.CellAt(end);
                bool passed = Enumerable.Range(Walk.starts[cell], Walk.starts[cell + 1] - Walk.starts[cell]).Any(k => got[k] && Mathf.Abs(Walk.floors[k] - y) < 0.5f);
                Assert.That(passed, Is.True, $"{d.name}, going {way}");
            }
    }

    [Test]
    public void EveryDoorOfTheTownsRoomsIsPassedBothWaysByItself()
    {
        var doors = Plan.rooms.SelectMany(r => r.doors.Select(d => (r.name, d.within, d.beyond))).ToList();
        Assert.That(doors.Select(d => d.name).Distinct(), Is.EquivalentTo(new[] { "the inn", "the bakery", "the smith's room", "a noble house" }));
        foreach (var (name, within, beyond) in doors)
            foreach (var (a, b) in new[] { (within, beyond), (beyond, within) })
            {
                Vector2 begin = new(a.x, a.z), end = new(b.x, b.z), mid = (begin + end) * 0.5f;
                var got = Walk.From(begin, p => (p - mid).magnitude > 4f);
                int cell = CastleWalk.CellAt(end);
                bool passed = Enumerable.Range(Walk.starts[cell], Walk.starts[cell + 1] - Walk.starts[cell]).Any(k => got[k] && Mathf.Abs(Walk.floors[k] - within.y) < 1.2f);
                Assert.That(passed, Is.True, $"{name}, from {begin} to {end}");
            }
    }

    [Test]
    public void BehindAShutDoorThereIsNothing()
    {
        for (int storey = 0; storey < CastleHouse.Storeys; storey++)
            for (int q = 0; q < 4; q++)
                if (CastleHouse.UseOf(storey, q) == CastleUse.Shut)
                    foreach (var p in new[] { new Vector2(12f, 16.5f), new Vector2(29f, 11.5f), new Vector2(11f, 27f), new Vector2(41f, 41f) })
                        Assert.That(Walk.Reached(Plan.middle + CastleHouse.Turned(q, p.x, p.y), First + storey * CastleHouse.Storey, 1f), Is.False, $"floor {storey}, quarter {q}, {p}");
    }

    [Test]
    public void TheTwoGalleriesAndTheRoomBehindTheBooksAreFoundOnFoot()
    {
        void In(string what, int storey, int quarter, float x, float z, float up) => Reaches(what, Plan.middle + CastleHouse.Turned(quarter, x, z), First + storey * CastleHouse.Storey + up, 0.7f);
        In("the hall's gallery", 0, 0, CastleRoomHall.From + 1.8f, 14f, CastleRoomHall.Rail);
        In("the library's gallery", CastleHouse.LibraryStorey, CastleHouse.LibraryQuarter, CastleHouse.RoomFrom + 6f, 8.1f, CastleRoomBooks.Rail);
        In("the room behind the books", CastleHouse.LibraryStorey, CastleHouse.LibraryQuarter, CastleHouse.SlitAt, 11f, 0f);
        In("the slit into the hall", CastleHouse.LibraryStorey, CastleHouse.LibraryQuarter, CastleHouse.SlitAt, 8.6f, 0f);
    }

    [Test]
    public void TheOneWindowLitInTheSmallTownIsTheMapRoomsOwn()
    {
        var room = Plan.rooms.Single(r => r.name == CastleHouse.NameOf(CastleUse.Maps));
        Vector3 lit = new(Plan.middle.x + CastleHouse.Half, First + CastleHouse.SmallStorey * CastleHouse.Storey + 2.5f, Plan.middle.y + 16.2f);
        Assert.That(room.panes.Min(p => (p.at - lit).magnitude), Is.LessThan(1.7f));
        Assert.That(Town.Faces.Count(f => f.room == room.number && f.stuff == CastleStuff.Water), Is.GreaterThan(0));
    }

    [Test]
    public void WhatStandsInARoomIsOnlyDrawnWhereOneMayLookIn()
    {
        Assert.That(Plan.rooms.Count, Is.LessThan(256));
        foreach (var r in Plan.rooms)
        {
            Vector3 mid = (r.low + r.high) * 0.5f;
            Assert.That(r.Seen(mid), Is.True, r.name);
            Assert.That(r.Seen(new Vector3(-92f, 88f, 27f)), Is.False, $"{r.name} from before the castle");
        }
        foreach (var f in Town.Faces) Assert.That(f.room > 0, Is.EqualTo((f.seen & (CastleSeen.Room | CastleSeen.Day | CastleSeen.Night)) != 0));
    }

    [Test]
    public void TheTwoFlightsNeverMeetButOnALanding()
    {
        for (float past = CastleHouse.DoorHalf; past < CastleHouse.Storeys * 360f; past += 3f)
        {
            float other = past + 180f, up = CastleHouse.StepHigh(other) - CastleHouse.StepHigh(past);
            Assert.That(up, Is.GreaterThan(2.9f), $"{past} degrees up, the other flight is {up} m above");
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void AWallIsShutButForItsGates(bool castle)
    {
        var gates = Plan.gates.Where(g => g.ofCastle == castle).ToList();
        var doors = Plan.WalkDoors;
        bool Shut(Vector2 p) => gates.Any(g => Mathf.Abs(Vector2.Dot(p - g.at, g.outward)) < 0.5f && Mathf.Abs(Vector2.Dot(p - g.at, CastleLine.Left(g.outward))) < 5.5f) || castle && doors.Any(d => (d - p).magnitude < 1.8f);
        var from = castle ? Plan.squares.First(s => s.name == "the market").Middle : new Vector2(478f, -22f);
        var got = Walk.From(from, Shut);
        int inside = 0;
        for (int cell = 0; cell < CastleWalk.Wide * CastleWalk.Deep; cell++)
            for (int k = Walk.starts[cell]; k < Walk.starts[cell + 1]; k++)
                if (got[k] && (castle ? Plan.InHold(CastleWalk.Middle(cell)) && Plan.holdWall.Off(CastleWalk.Middle(cell)) > 4f : Plan.InTown(CastleWalk.Middle(cell)) && Plan.townWall.Off(CastleWalk.Middle(cell)) > 4f)) inside++;
        Assert.That(got.Count(b => b), Is.GreaterThan(5000), "nobody walked outside it either");
        Assert.That(inside, Is.Zero, "somebody got in with the gates shut");
    }

    [Test]
    public void TheRoomsOfTheInnTheSmithyTheBakersAndOneNobleHouseAreWalkedInto()
    {
        foreach (var use in new[] { CastlePlan.Use.Inn, CastlePlan.Use.Smithy, CastlePlan.Use.Bakery })
            foreach (var plot in Plan.plots.Where(p => p.use == use)) Reaches($"the room of the {use}", plot.Spot(0f, use == CastlePlan.Use.Smithy ? -plot.deep * 0.5f + 2.4f : 0f), plot.floor, 2f);
        var noble = CastleHomes.OpenedNoble(Plan);
        Reaches("the noble house's hall", noble.Spot(0f, -noble.deep * 0.5f + 3.4f), noble.floor, 2f);
    }

    [Test]
    public void TheRaftFitsTheWaterGate()
    {
        const float half = 1.6f, mast = 5f;
        float z = Plan.recipe.docks.watergate;
        foreach (var f in Town.Faces)
        {
            Vector3 low = Vector3.Min(Vector3.Min(f.a, f.b), Vector3.Min(f.c, f.d)), high = Vector3.Max(Vector3.Max(f.a, f.b), Vector3.Max(f.c, f.d));
            bool meets = high.x > 464f && low.x < 512f && high.z > z - half && low.z < z + half && high.y > -0.7f && low.y < mast;
            Assert.That(meets, Is.False, $"a face of {f.stuff} at {f.a} stands in the raft's way");
        }
        for (float x = 440f; x < 512f; x += 2f) Assert.That(Plan.ground.High(new Vector2(x, z)), Is.LessThan(-1f), $"too shallow at {x}");
    }

    [Test]
    public void TheLanternStandsAsHighAsAskedAndTheTownStaysBelowIt()
    {
        float ground = Plan.recipe.castle.ground, castle = Town.Faces.Where(f => f.step == 1 && (new Vector2(f.a.x, f.a.z) - Plan.middle).magnitude < 60f).Max(f => f.a.y);
        Assert.That(castle - ground, Is.InRange(95f, 102f));
        var house = Town.Faces.Where(f => f.step == 1 && f.a.y > ground + 20f && (new Vector2(f.a.x, f.a.z) - Plan.middle).magnitude < 80f).ToList();
        Assert.That(house.Max(f => f.a.x) - house.Min(f => f.a.x), Is.InRange(105f, 115f));
        Assert.That(Town.Faces.Where(f => f.step == 3).Max(f => f.a.y), Is.LessThan(castle - 30f));
    }

    [Test]
    public void TheParapetOverTheOceanStandsOnRock()
    {
        var rock = new CastleRock(Plan, new CastleMason()).Rock;
        float ground = Plan.recipe.castle.ground;
        var bare = CastleWard.Brow(Plan).Where(p => rock.Spare(p.x, p.y).Holds(ground - 1f) < 0.7f).ToList();
        Assert.That(bare, Is.Empty, "the rock may break away under these");
    }

    [Test]
    public void TheShopsAreKeptAndTheRoomsAreLit()
    {
        Assert.That(Town.Faces.Count, Is.GreaterThan(0));
        Assert.That(Plan.folk.Count(p => p.room == CastleFolk.Shop), Is.GreaterThan(20));
        Assert.That(Plan.burning.Count, Is.GreaterThan(40));
    }

    [Test]
    public void ItIsLighterThanTodaysDearestCityWhereverOneStands()
    {
        const int dearest = 858000;
        var weight = new CastleWeight(Town.Faces, Plan.rooms);
        int most = 0;
        Vector3 where = default;
        void Ask(Vector2 p, float y)
        {
            int here = weight.From(new Vector3(p.x, y + 1.65f, p.y));
            if (here > most) (most, where) = (here, new Vector3(p.x, y, p.y));
        }
        foreach (var w in Plan.ways)
            for (float t = 0f; t < w.line.Length; t += 6f) Ask(w.line.At(t), Plan.ground.High(w.line.At(t)));
        foreach (float y in new[] { 0f, 8f, 16f, 24f, 32f })
            for (int k = 0; k < 8; k++) Ask(Plan.middle + CastleMason.Round(20f, k * 45f), Plan.recipe.castle.ground + CastleHouse.Base + y);
        foreach (var r in Plan.rooms) Ask(new Vector2((r.low.x + r.high.x) * 0.5f, (r.low.z + r.high.z) * 0.5f), r.low.y);
        TestContext.Out?.WriteLine($"the most is {most} triangles all round, at {where}; from 5 km {weight.From(new Vector3(-5400f, 4f, 0f))}");
        Assert.That(most, Is.LessThan(dearest));
        Assert.That(weight.From(new Vector3(-5400f, 4f, 0f)), Is.LessThan(60000));
    }
}
