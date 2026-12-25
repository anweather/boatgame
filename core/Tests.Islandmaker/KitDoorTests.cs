// A door on every entered building (C62, the owner: "We need doors on the houses that opens if you interact and it's unlocked"): every bone kind with a walled room has a leaf in each framed or walled doorway and each store a barred one; every leaf is its own recipe in the city's stuff, swings clear of everything drawn, never over the street, and rests out of the room's walking space and the thresholds; the locked sign stands outside; and the rules of a door's day (CityDoors): a store always locked, a shop open only while one works in it, a home unlocked only while one of its people is in and awake, opened by its people passing, the same from the same seed.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitDoorTests
{
    public static readonly string[] Leafed = { "rib house", "kelp hut", "bone carver", "oil seller", "baleen maker", "baleen screen-house", "inn" };
    public static readonly string[] Stores = { "oil store", "bone store" };
    public const float SquareTo = 90f;

    static string Named(KitRecipe r) => $"{r.type} ({r.variant}, seed {r.seed}, {r.frontage:0.0} x {r.depth:0.0})";

    [Test]
    public void EveryWalledBoneKindHasALeafInItsDoorwayAndEveryStoreABarredOne()
    {
        foreach (var r in KitRoomTests.Every(BoneKit.City))
        {
            var leaves = r.Leaves;
            if (Leafed.Contains(r.type)) Assert.That(leaves.Count(l => !l.store), Is.GreaterThan(0), Named(r));
            else if (Stores.Contains(r.type))
            {
                Assert.That(leaves.Count, Is.EqualTo(1), Named(r));
                Assert.That(leaves[0].store && leaves[0].opens == 0f && leaves[0].bar.Count > 0 && leaves[0].cord.Count == 0, Is.True, Named(r));
            }
            else Assert.That(leaves.Count, Is.EqualTo(0), $"{Named(r)}: open, or in the open, it has no door to hang");
            foreach (var l in leaves.Where(l => !l.store))
                Assert.That(r.thresholds.Any(t => l.hinge.x >= t.lo.x - 1f && l.hinge.x <= t.hi.x + 1f && Mathf.Abs(l.hinge.z - t.Face) < 1f), Is.True, $"{Named(r)}: a leaf at {l.hinge} in no doorway");
        }
    }

    [Test]
    public void EveryLeafSwingsClearOfAllDrawnNeverOverTheStreetAndRestsOutOfTheWay()
    {
        foreach (var r in KitRoomTests.Every(BoneKit.City))
            foreach (var l in r.Leaves.Where(l => !l.store))
            {
                Assert.That(l.opens, Is.GreaterThanOrEqualTo(l.swing > 0 ? SquareTo : BoneDoors.OutEnough), $"{Named(r)}: a leaf opens only {l.opens} degrees");
                var near = l.Near(r);
                for (float a = 0f; a <= l.opens + 1e-3f; a += KitLeaf.Step)
                    Assert.That(l.FirstHit(near, a), Is.Null, $"{Named(r)}: its leaf at {a} degrees");
                Assert.That(l.OverTheStreet(), Is.LessThan(1e-3f), $"{Named(r)}: its leaf swings over the street");
                l.Bounds(l.opens, out var lo, out var hi);
                float b = KitRecipe.Body;
                foreach (var q in r.rooms)
                    Assert.That(hi.x <= q.lo.x - b || lo.x >= q.hi.x + b || hi.z <= q.lo.z - b || lo.z >= q.hi.z + b, Is.True, $"{Named(r)}: its leaf open stands in a room's walking space ({lo} to {hi})");
                foreach (var t in r.thresholds)
                    Assert.That(hi.x <= t.lo.x || lo.x >= t.hi.x || hi.z <= t.lo.z || lo.z >= t.hi.z, Is.True, $"{Named(r)}: its leaf open stands in a threshold");
                foreach (var s in r.rests)
                    Assert.That(s.at.x < lo.x - b || s.at.x > hi.x + b || s.at.z < lo.z - b || s.at.z > hi.z + b, Is.True, $"{Named(r)}: its leaf open stands where one sits");
                Assert.That(lo.x >= 0f && hi.x <= r.frontage && lo.z >= 0f && hi.z <= r.depth, Is.True, $"{Named(r)}: its leaf open leaves its plot");
            }
    }

    [Test]
    public void ALeafShutFillsItsDoorwayAndItsLockedSignsStandOutside()
    {
        foreach (var r in KitRoomTests.Every(BoneKit.City))
        {
            if (r.Hung > 0) Assert.That(r.Leaves.Count(l => l.bar.Count > 0), Is.GreaterThanOrEqualTo(r.Leaves.Count(l => l.cord.Count > 0 || l.store) / 1), $"{Named(r)}: a doorway with no bar");
            foreach (var l in r.Leaves)
            {
                l.Bounds(0f, out var lo, out var hi);
                Assert.That(hi.y - lo.y, Is.GreaterThan(l.store ? 1f : 1.6f), Named(r));
                foreach (var s in l.bar)
                {
                    s.Bounds(out var a, out var c);
                    Assert.That(c.z <= Mathf.Min(l.face, lo.z) + 1e-3f, Is.True, $"{Named(r)}: its bar inside its doorway");
                }
                if (l.bar.Count > 0)
                {
                    l.bar[0].Bounds(out var ba, out var bc);
                    Assert.That(bc.x - ba.x, Is.GreaterThan(hi.x - lo.x), $"{Named(r)}: its bar does not reach across");
                }
                foreach (var s in l.At(0f).Except(l.At(0f, false)))
                {
                    s.Bounds(out var a, out var c);
                    Assert.That(l.swing > 0 ? c.z <= lo.z + 0.03f : a.z <= lo.z + 1e-3f, Is.True, $"{Named(r)}: its latch cord hangs inside");
                }
            }
        }
    }

    [Test]
    public void EachLeafIsARecipeOfTheBoneCitysStuff()
    {
        var bone = new HashSet<string>(CityLooks.For("bone").Select(c => c.id).Concat(CityLooks.Shared));
        foreach (BoneDoors.Stuff stuff in System.Enum.GetValues(typeof(BoneDoors.Stuff)))
        {
            var r = BoneDoors.Leaf(stuff, 0.86f, 1.8f, 13);
            Assert.That(r.near.Count, Is.GreaterThan(3), stuff.ToString());
            r.Footprint(out var lo, out var hi);
            Assert.That(lo.x >= -1e-3f && hi.x <= 0.86f + 1e-3f && lo.y >= -1e-3f && hi.y <= 1.8f + 1e-3f && lo.z >= -BoneDoors.Thick - 1e-3f && hi.z <= 1e-3f, Is.True, $"{stuff}: {lo} to {hi}");
            Assert.That(r.Looks.All(bone.Contains), Is.True, $"{stuff}: {string.Join(", ", r.Looks)} of {string.Join(", ", bone)}");
            var main = stuff switch { BoneDoors.Stuff.Mat => "bone.rye", BoneDoors.Stuff.Planks => CityLooks.WornPlank, _ => "bone.baleen" };
            Assert.That(r.Looks.Contains(main) && r.Looks.Contains("bone.rib"), Is.True, $"{stuff}: {string.Join(", ", r.Looks)}");
        }
        Assert.That(BoneDoors.StuffOf(KitBuildings.Make(BoneKit.City, BoneKit.City.types.First(t => t.name == "kelp hut"), 1, 0)), Is.EqualTo(BoneDoors.Stuff.Mat));
        Assert.That(BoneDoors.StuffOf(KitBuildings.Make(BoneKit.City, BoneKit.City.types.First(t => t.name == "bone store"), 1, 0)), Is.EqualTo(BoneDoors.Stuff.Planks));
        Assert.That(BoneDoors.StuffOf(KitBuildings.Make(BoneKit.City, BoneKit.City.types.First(t => t.name == "inn"), 1, 0)), Is.EqualTo(BoneDoors.Stuff.Plates));
    }

    [Test]
    public void TheSameRecipeHangsTheSameLeaves()
    {
        foreach (var name in Leafed.Concat(Stores))
        {
            var t = BoneKit.City.types.First(k => k.name == name);
            var a = KitBuildings.Make(BoneKit.City, t, 5, 7).Leaves;
            var b = KitBuildings.Make(BoneKit.City, t, 5, 7).Leaves;
            Assert.That(a.Select(l => (l.hinge, l.side, l.opens, l.wide, l.high)), Is.EqualTo(b.Select(l => (l.hinge, l.side, l.opens, l.wide, l.high))), name);
        }
    }

    [Test]
    public void TheMeshDrawsTheLeavesOpenNearButNotFar()
    {
        var r = KitBlueprints.Make(BoneKit.City.id, "rib house", 5f, 9f, 13, BoneCityHouses.LowEndOn);
        int leaf = r.Leaves.Sum(l => l.Open.Count());
        Assert.That(r.Leaves.Sum(l => l.As(KitLeaf.Drawn.Barred).Count()), Is.GreaterThan(leaf));
        Assert.That(leaf, Is.GreaterThan(0));
        var near = new KitMesh();
        near.Add(r, Vector3.zero, Quaternion.identity);
        var far = new KitMesh { plainBones = true, leavesWithin = true };
        far.Add(r, Vector3.zero, Quaternion.identity);
        Assert.That(near.solids - far.solids, Is.EqualTo(r.within.Count + leaf));
        Assert.That(r.near.Any(s => s.look == "bone.rye" && s.shape == SolidShape.Round), Is.False, "the rolled mat over the lintel is gone where a leaf replaces it");
    }
}
