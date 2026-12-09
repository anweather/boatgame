// The interior plan (C147): every lived-in cottage of the valley's fishing quarter and the five village plans is furnished for its household; the hearth stands on its gable wall, the box bed in the warm corner, the table under a window; from the door a person reaches the hearth, every bed, the table, the chest and the chamber; nothing passes through a wall or another thing; the household rules are kept (one stool for one alone, toys only where children live, a cradle for a baby, a bed for every sleeper, a seat for each, the trade's things by the door); things stand as used, not arranged; the same plan lays the same rooms.
using System.Collections.Generic;
using System.Linq;
using Draft;
using NUnit.Framework;
using UnityEngine;

public class InteriorPlanTests
{
    static readonly ThingKind[] Toys = { ThingKind.Ball, ThingKind.Hoop, ThingKind.SpinningTop, ThingKind.Doll, ThingKind.ToyBoat, ThingKind.Kite, ThingKind.Skittles };
    static readonly ThingKind[] Movable = { ThingKind.Table, ThingKind.Bench, ThingKind.Stool, ThingKind.Chair, ThingKind.Cradle, ThingKind.Chest, ThingKind.Basket, ThingKind.Bucket, ThingKind.Sack, ThingKind.NetHeap, ThingKind.CrabPot, ThingKind.FishBasket, ThingKind.SpinningWheel };

    static IEnumerable<InteriorLayout> All => CottageInteriors.All();

    static (float u0, float u1, float v0, float v1) Room(InteriorLayout lay, int room)
    {
        var c = lay.cottage;
        return room == 0 ? (0f, lay.twoRooms ? lay.partitionFrom : c.InsideWide, 0f, c.InsideDeep) : (lay.partitionTo, c.InsideWide, 0f, c.InsideDeep);
    }

    [Test]
    public void EveryCottageOfTheQuarterAndTheFiveVillagesIsFurnished()
    {
        var quarter = FishingQuarter.Plan(TestGrounds.Of(TestGrounds.Valley));
        Assert.AreEqual(quarter.houses.Count, CottageInteriors.Of(CottageInteriors.Quarter).Count, "every house of the quarter");
        foreach (var place in CottageInteriors.Places)
        {
            var lays = CottageInteriors.Of(place);
            TestContext.Out?.WriteLine($"{place}: {lays.Count} cottages, {lays.Sum(l => l.things.Count)} things, {lays.Count(l => l.twoRooms)} of two rooms");
            Assert.Greater(lays.Count, 4, place);
            foreach (var lay in lays)
            {
                string who = $"{place} {lay.cottage.name}";
                Assert.IsEmpty(lay.missing, who);
                Assert.AreEqual(1, lay.Count(ThingKind.Hearth), who);
                Assert.GreaterOrEqual(lay.Count(ThingKind.BoxBed), 1, who);
                Assert.GreaterOrEqual(lay.Count(ThingKind.Table), 1, who);
                Assert.GreaterOrEqual(lay.Count(ThingKind.Chest), 1, who);
                Assert.GreaterOrEqual(lay.Count(ThingKind.Shelf), 1, who);
                Assert.GreaterOrEqual(lay.Count(ThingKind.Crock), 2, who);
                Assert.AreEqual(1, lay.Count(ThingKind.Pot), who);
            }
        }
    }

    [Test]
    public void ThePathsFromTheDoorStayClear()
    {
        int checkedPlaces = 0;
        foreach (var lay in All)
        {
            var framed = lay.things.Select(t => InteriorPlan.InFrame(lay, t)).ToList();
            var seen = InteriorPlan.Walked(lay, framed, out int nu, out int nv, out _, out _);
            string who = lay.cottage.name;
            var keep = new InteriorThing { at = new Vector2((lay.door.from + lay.door.to) * 0.5f, InteriorPlan.KeepIn * 0.5f), size = new Vector2(lay.door.to - lay.door.from + 0.2f, InteriorPlan.KeepIn) };
            foreach (var t in framed)
            {
                if (t.lift > 0f || t.on) continue;
                Assert.IsFalse(t.Overlaps(keep), $"{who}: {t.kind} stands in the door's keep");
                if (t.kind is ThingKind.Hearth or ThingKind.BoxBed or ThingKind.Table or ThingKind.Chest)
                {
                    Assert.IsTrue(InteriorPlan.Reached(seen, nu, nv, t.use), $"{who}: the {t.kind} at {t.at} is not reached from the door");
                    checkedPlaces++;
                }
            }
            if (lay.twoRooms)
            {
                var other = new Vector2(lay.partitionTo + 0.5f, lay.gap.x + InteriorPlan.GapWide * 0.5f);
                Assert.IsTrue(InteriorPlan.Reached(seen, nu, nv, other), $"{who}: the second room is not reached");
            }
        }
        Assert.Greater(checkedPlaces, 500);
    }

    [Test]
    public void NothingPassesThroughAWallOrAnotherThing()
    {
        foreach (var lay in All)
        {
            var framed = lay.things.Select(t => (lay: InteriorPlan.InFrame(lay, t), t)).ToList();
            foreach (var (f, t) in framed)
                Assert.IsTrue(InteriorPlan.Inside(Room(lay, t.room), f), $"{lay.cottage.name}: {t} leaves room {t.room}");
            for (int i = 0; i < framed.Count; i++)
                for (int j = i + 1; j < framed.Count; j++)
                {
                    var a = framed[i];
                    var b = framed[j];
                    if (a.t.on || b.t.on) continue;
                    if (a.t.lift + a.t.high <= b.t.lift || b.t.lift + b.t.high <= a.t.lift) continue;
                    if (a.t.why == InteriorPlan.Tucked && b.t.kind == ThingKind.Table || b.t.why == InteriorPlan.Tucked && a.t.kind == ThingKind.Table) continue;
                    Assert.IsFalse(a.lay.Overlaps(b.lay), $"{lay.cottage.name}: {a.t} and {b.t} overlap");
                }
        }
    }

    [Test]
    public void TheHearthIsOnTheGableTheBedInTheWarmCornerAndTheTableUnderAWindow()
    {
        int tables = 0, underWindow = 0, warm = 0, beds = 0;
        foreach (var lay in All)
        {
            var c = lay.cottage;
            var hearth = InteriorPlan.InFrame(lay, lay.things.First(t => t.kind == ThingKind.Hearth));
            Assert.Less(hearth.Corners().Min(p => p.x), 0.02f, $"{c.name}: the hearth stands against its gable");
            Assert.AreEqual(c.InsideDeep * 0.5f, hearth.at.y, 0.05f, $"{c.name}: the hearth under its chimney");
            var bed = InteriorPlan.InFrame(lay, lay.things.First(t => t.kind == ThingKind.BoxBed && t.room == 0));
            beds++;
            if (bed.Corners().Min(p => p.x) < hearth.size.y + 0.3f) warm++;
            var table = lay.things.First(t => t.kind == ThingKind.Table);
            tables++;
            if (table.why == "under the window") underWindow++;
        }
        TestContext.Out?.WriteLine($"warm beds {warm} of {beds}, tables under a window {underWindow} of {tables}");
        Assert.Greater(warm, beds * 0.85f);
        Assert.Greater(underWindow, tables * 0.85f);
    }

    [Test]
    public void TheHouseholdRulesAreKept()
    {
        int alone = 0, withChildren = 0, toys = 0;
        foreach (var lay in All)
        {
            var hh = lay.household;
            string who = $"{lay.cottage.name} ({hh})";
            int toyCount = lay.things.Count(t => Toys.Contains(t.kind));
            Assert.GreaterOrEqual(lay.Count(ThingKind.BoxBed), hh.BedsWanted, $"{who}: a bed for every sleeper");
            Assert.AreEqual(hh.babies > 0 ? 1 : 0, lay.Count(ThingKind.Cradle), $"{who}: a cradle for a baby");
            if (hh.Alone)
            {
                alone++;
                Assert.AreEqual(1, lay.Count(ThingKind.Stool), $"{who}: one alone has one stool");
                Assert.AreEqual(0, lay.Count(ThingKind.Bench) + lay.Count(ThingKind.Chair), who);
            }
            else Assert.GreaterOrEqual(lay.Seats, hh.Sitters, $"{who}: a seat for each");
            if (!hh.HasChildren) Assert.AreEqual(0, toyCount, $"{who}: no toys without children");
            if (hh.children > 0)
            {
                withChildren++;
                if (toyCount > 0) toys++;
            }
            var door = new Vector2((lay.door.from + lay.door.to) * 0.5f, 0.3f);
            var wanted = Gear(hh.trade);
            var gear = lay.things.Where(t => wanted.Contains(t.kind) && t.why == "by the door").ToList();
            Assert.IsNotEmpty(gear, $"{who}: the trade's things");
            foreach (var t in gear) Assert.LessOrEqual(Vector2.Distance(InteriorPlan.InFrame(lay, t).at, door), InteriorPlan.DoorReach + 0.01f, $"{who}: {t} by the door");
        }
        TestContext.Out?.WriteLine($"{alone} alone, {withChildren} with children, {toys} of them with toys about");
        Assert.Greater(alone, 5);
        Assert.Greater(toys, withChildren * 0.9f);
    }

    static ThingKind[] Gear(CottageTrade trade) => trade switch
    {
        CottageTrade.Fisher => new[] { ThingKind.NetHeap, ThingKind.Oar, ThingKind.FishBasket, ThingKind.CrabPot, ThingKind.NetFloat },
        CottageTrade.Farmer => new[] { ThingKind.Spade, ThingKind.Pitchfork, ThingKind.Sack, ThingKind.Scythe, ThingKind.Basket },
        CottageTrade.Labourer => new[] { ThingKind.Spade, ThingKind.Hoe, ThingKind.Basket },
        CottageTrade.Smith => new[] { ThingKind.Anvil, ThingKind.Bucket, ThingKind.Basket },
        CottageTrade.Miller => new[] { ThingKind.Sack, ThingKind.Basket },
        CottageTrade.Woodman or CottageTrade.Forester => new[] { ThingKind.Axe, ThingKind.Basket, ThingKind.Sack, ThingKind.Barrel },
        CottageTrade.Collier => new[] { ThingKind.Sack, ThingKind.Rake, ThingKind.Shovel },
        CottageTrade.Quarrier => new[] { ThingKind.Shovel, ThingKind.Bucket, ThingKind.Basket },
        _ => new[] { ThingKind.Barrel, ThingKind.Crock },
    };

    [Test]
    public void ThingsStandAsUsedNotArranged()
    {
        int movable = 0, offSquare = 0, pushed = 0, leaning = 0, tipped = 0;
        foreach (var lay in All)
        {
            var c = lay.cottage;
            var framed = lay.things.Where(t => !t.on && t.lift <= 0f).Select(t => (f: InteriorPlan.InFrame(lay, t), t)).ToList();
            foreach (var (f, t) in framed)
            {
                if (Movable.Contains(t.kind))
                {
                    movable++;
                    if (Mathf.Abs(Mathf.DeltaAngle(t.facing, Mathf.Round(t.facing / 90f) * 90f)) > 0.5f) offSquare++;
                    if (t.pushed > 0.02f) pushed++;
                }
                if (t.kind is ThingKind.Spade or ThingKind.Hoe or ThingKind.Oar or ThingKind.Broom or ThingKind.Axe or ThingKind.Pitchfork or ThingKind.Rake or ThingKind.Shovel or ThingKind.Scythe or ThingKind.Ladder)
                {
                    leaning++;
                    if (t.tipped > 5f) tipped++;
                }
                if (Toys.Contains(t.kind)) continue;
                var r = Room(lay, t.room);
                float fromWall = f.Corners().Min(p => Mathf.Min(Mathf.Min(p.x - r.u0, r.u1 - p.x), Mathf.Min(p.y - r.v0, r.v1 - p.y)));
                if (fromWall < 0.6f) continue;
                bool byAPiece = framed.Any(o => o.t != t && o.t.kind is ThingKind.Table or ThingKind.Hearth or ThingKind.BoxBed or ThingKind.SpinningWheel && o.f.Past(f.at) < 1.3f);
                Assert.IsTrue(byAPiece, $"{c.name}: {t} stands alone in the middle of the room");
            }
        }
        TestContext.Out?.WriteLine($"movable {movable}: off square {offSquare}, pushed {pushed}; leaning tools {leaning}, tipped {tipped}");
        Assert.Greater(offSquare, movable * 0.85f);
        Assert.Greater(pushed, movable * 0.5f);
        Assert.AreEqual(leaning, tipped);
    }

    [Test]
    public void ThingsAreSizedByTheBody()
    {
        foreach (var lay in All)
            foreach (var t in lay.things)
            {
                if (t.kind == ThingKind.Stool && t.tipped == 0f || t.kind == ThingKind.Bench) Assert.AreEqual(InteriorPlan.Seat, t.high, 1e-4f);
                if (t.kind == ThingKind.Table) Assert.AreEqual(InteriorPlan.TableHigh, t.high, 1e-4f);
                Assert.Less(t.lift + t.high * Mathf.Cos(t.tipped * Mathf.Deg2Rad), 2.4f, $"{t} under the eaves");
            }
    }

    [Test]
    public void TheSamePlanLaysTheSameRooms()
    {
        foreach (var place in CottageInteriors.Places)
        {
            var cottages = CottageInteriors.Cottages(place);
            var kept = CottageInteriors.Of(place);
            for (int i = 0; i < cottages.Count; i++)
            {
                var again = InteriorPlan.Lay(cottages[i]);
                Assert.AreEqual(kept[i].things.Count, again.things.Count, cottages[i].name);
                for (int k = 0; k < again.things.Count; k++)
                {
                    Assert.AreEqual(kept[i].things[k].kind, again.things[k].kind);
                    Assert.AreEqual(kept[i].things[k].world, again.things[k].world);
                    Assert.AreEqual(kept[i].things[k].worldFacing, again.things[k].worldFacing);
                }
            }
        }
    }

    [Test]
    public void TheThingsStandInsideTheirCottageInTheWorld()
    {
        foreach (var lay in All)
        {
            var c = lay.cottage;
            foreach (var t in lay.things)
            {
                var back = t.world - c.corner;
                float r = -c.turn * Mathf.Deg2Rad;
                var local = new Vector2(back.x * Mathf.Cos(r) + back.y * Mathf.Sin(r), -back.x * Mathf.Sin(r) + back.y * Mathf.Cos(r));
                Assert.AreEqual(t.at.x, local.x, 1e-3f, $"{c.name}: {t}");
                Assert.AreEqual(t.at.y, local.y, 1e-3f, $"{c.name}: {t}");
                Assert.Greater(local.x, c.thick - 0.01f);
                Assert.Less(local.x, c.wide - c.thick + 0.01f);
                Assert.Greater(local.y, c.thick - 0.01f);
                Assert.Less(local.y, c.deep - c.thick + 0.01f);
            }
        }
    }
}
