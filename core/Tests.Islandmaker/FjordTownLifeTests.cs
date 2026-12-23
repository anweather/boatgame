// The fjord town's things out of doors (#1028): boats at the quay and between the boathouses, racks, stalls, goods, washing, woodpiles; each where its rule puts it, none in a doorway, across a way, through a wall or a fence, in a building or in another thing, the quay left open to walk from end to end, the boats on water they float in, and all of it the same on a second making.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FjordTownLifeTests
{
    static readonly FjordTownPlan plan = TestGroundVillages.Town;
    static readonly List<FjordTownThing> things = FjordTownLife.Of(plan, new Vector2[0]);

    static string Named(FjordTownThing t) => $"{t.recipe.type} at {t.at}";

    static int Count(string type) => things.Count(t => t.recipe.type.StartsWith(type));

    [Test]
    public void TheTownHasItsBoatsRacksStallsAndYardThings()
    {
        foreach (var g in things.GroupBy(t => t.recipe.type).OrderBy(g => g.Key)) TestContext.Out?.WriteLine($"{g.Count()} {g.Key}");
        Assert.AreEqual(1, Count("cargo boat"));
        Assert.GreaterOrEqual(Count("rowing boat"), 7);
        Assert.AreEqual(plan.works.Count(w => w.kind == FjordTownWorkKind.FishRack), Count("fish rack"));
        Assert.AreEqual(plan.works.Count(w => w.kind == FjordTownWorkKind.HayRack), Count("hay rack"));
        Assert.GreaterOrEqual(Count("market stall"), 5);
        foreach (var (type, least) in new[] { ("nets on poles", 2), ("sledge", 3), ("stacked boards", 2), ("stacked logs", 1), ("washing line", 10), ("woodpile", 25), ("bench by the door", 12), ("fish barrels", 4) }) Assert.GreaterOrEqual(Count(type), least, type);
        Assert.GreaterOrEqual(TestGroundVillages.Plan(FjordTown.Key).buildings.Count(FjordTownKit.BoatIn), 3, "boats in the boathouses");
    }

    [Test]
    public void NothingStandsInADoorwayOrAcrossAWayOrInAWall()
    {
        var doors = FjordTownLife.Doorways(plan).ToList();
        var bounds = plan.Bounds.ToList();
        foreach (var t in things)
            foreach (var p in t.Points(0.25f))
            {
                foreach (var (at, outward, half, before) in doors)
                {
                    float o = Vector2.Dot(p - at, outward), a = Mathf.Abs(Vector2.Dot(p - at, Vector2.Perpendicular(outward)));
                    Assert.IsFalse(o > 0f && o < before - 0.1f && a < half - 0.05f, $"{Named(t)} stands before the door at {at}");
                }
                foreach (var w in plan.ways)
                    if (w.kind != FjordTownWayKind.Quay || t.spot == FjordTownSpot.Ground) Assert.Greater(FjordVillage.ToLine(w.line, p), w.width * 0.5f, $"{Named(t)} stands in {w.name}");
                foreach (var b in plan.buildings) Assert.IsFalse(b.pad.Holds(p), $"{Named(t)} stands in {b.name}");
                foreach (var b in plan.village.buildings) Assert.IsFalse(b.pad.Holds(p), $"{Named(t)} stands in {b.name}");
                if (t.spot != FjordTownSpot.Water)
                    foreach (var b in bounds) Assert.Greater(FjordVillage.ToLine(new[] { b.a, b.b }, p), 0.05f, $"{Named(t)} stands in {b.of}'s {b.kind}");
            }
    }

    [Test]
    public void NoTwoThingsStandInOneAnother()
    {
        for (int i = 0; i < things.Count; i++)
            for (int k = i + 1; k < things.Count; k++)
            {
                if (Vector2.Distance(things[i].at, things[k].at) > things[i].half.magnitude + things[k].half.magnitude) continue;
                Assert.IsFalse(things[i].Points(0.2f).Any(p => things[k].Holds(p)) || things[k].Points(0.2f).Any(p => things[i].Holds(p)), $"{Named(things[i])} and {Named(things[k])}");
            }
    }

    [Test]
    public void TheQuayIsWalkedFromEndToEndPastItsGoods()
    {
        var quay = plan.ways.Single(w => w.kind == FjordTownWayKind.Quay);
        var on = things.Where(t => t.spot == FjordTownSpot.Quay).ToList();
        Assert.Greater(on.Count, 15);
        var cranes = plan.works.Where(w => w.kind == FjordTownWorkKind.Crane).Select(FjordTownWorks.CraneFoot).ToList();
        for (int i = 1; i < quay.line.Length; i++)
            for (float s = 0f; s < 1f; s += 0.2f)
            {
                var mid = Vector2.Lerp(quay.line[i - 1], quay.line[i], s);
                var across = Vector2.Perpendicular((quay.line[i] - quay.line[i - 1]).normalized);
                float run = 0f, most = 0f;
                for (float d = -2f; d <= 2f; d += 0.1f)
                {
                    var p = mid + across * d;
                    run = on.Any(t => t.Holds(p)) || cranes.Any(c => Vector2.Distance(c, p) < 0.45f) ? 0f : run + 0.1f;
                    most = Mathf.Max(most, run);
                }
                Assert.GreaterOrEqual(most, 1.1f, $"the quay is blocked at {mid}");
            }
    }

    [Test]
    public void TheBoatsAtTheQuayLieInTheRiverAndLeaveItOpen()
    {
        foreach (var t in things.Where(t => t.spot == FjordTownSpot.Water))
        {
            foreach (var p in t.Points(1f)) Assert.Less(FjordGround.Height(p.x, p.y), FjordGround.Water, $"{Named(t)} lies on land at {p}");
            float far = t.at.x + t.half.y + 0.5f, room = 0f;
            while (FjordGround.Height(far + room, t.at.y) < FjordGround.Water - 0.4f) room += 0.25f;
            Assert.Greater(room, 4f, $"{Named(t)} leaves {room:0.0} m of river to pass by");
        }
    }

    [Test]
    public void TheThingsAreLaidTheSameEveryTime()
    {
        var again = FjordTownLife.Of(plan, new Vector2[0]);
        Assert.AreEqual(things.Select(t => (t.recipe.type, t.at, t.turn)), again.Select(t => (t.recipe.type, t.at, t.turn)));
        foreach (var (a, b) in things.Zip(again, (a, b) => (a, b)))
            Assert.AreEqual(KindPicture.Fingerprint(KitMesh.Of(a.recipe)), KindPicture.Fingerprint(KitMesh.Of(b.recipe)), Named(a));
        foreach (var t in things)
            foreach (var s in t.recipe.near) Assert.IsTrue(CityLooks.Known(s.look), $"{Named(t)}: {s.look}");
    }
}
