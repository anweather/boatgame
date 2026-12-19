// The furniture kit holds the brief's bar (C146): every kind of the catalog in its order, three or four variations each with a worn and a mended one, each different, the same every time, standing on the ground, sized by the body (seat, table, grip, rung, bed, reach), made by hand of near stuff, fresh wood only as a mend and paint only on a toy.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThingKitTests
{
    const string Catalog = "Table, Bench, Stool, Chair, BoxBed, Cradle, Chest, Shelf, Dresser, Hearth, Pot, Kettle, Loom, SpinningWheel, " +
        "Barrel, Basket, Sack, Crock, Woodpile, PeatStack, Bucket, WashTub, WaterButt, " +
        "Spade, Shovel, Hoe, Rake, Pitchfork, Scythe, Axe, ChoppingBlock, Barrow, Ladder, Anvil, Oar, NetHeap, NetFloat, CrabPot, FishBasket, Broom, " +
        "Ball, Hoop, SpinningTop, Doll, ToyBoat, Swing, Kite, Skittles, " +
        "Washline, HenCoop, Trough, " +
        "SleepingMat, CarvedBowl, Gourd, FishTrap, NetFrame, Paddle, CoconutGrater, Mortar, FishRack";

    static IEnumerable<ThingRecipe> Every => ThingKit.Every();

    static IEnumerable<ThingRecipe> Of(ThingKind kind)
    {
        for (int v = 0; v < ThingKit.Variations(kind); v++) yield return ThingKit.Make(kind, v);
    }

    static float Off(Quaternion q) => 2f * Mathf.Acos(Mathf.Min(1f, Mathf.Abs(q.w))) * Mathf.Rad2Deg;

    static float Top(ThingRecipe r, params string[] names) => names.Select(r.HighestOf).Max();

    [Test]
    public void TheCatalogIsTheBriefsInItsOrder()
    {
        Assert.AreEqual(Catalog, string.Join(", ", ThingKinds.All.Select(k => k.ToString())));
        Assert.AreEqual(ThingGroup.Furniture, ThingKinds.GroupOf(ThingKind.SpinningWheel));
        Assert.AreEqual(ThingGroup.Stores, ThingKinds.GroupOf(ThingKind.Barrel));
        Assert.AreEqual(ThingGroup.Tools, ThingKinds.GroupOf(ThingKind.Broom));
        Assert.AreEqual(ThingGroup.Toys, ThingKinds.GroupOf(ThingKind.Ball));
        Assert.AreEqual(ThingGroup.Yard, ThingKinds.GroupOf(ThingKind.Trough));
    }

    [Test]
    public void EveryKindHasThreeOrFourVariationsWithAWornAndAMendedOne()
    {
        foreach (var kind in ThingKinds.All)
        {
            Assert.IsTrue(ThingKit.Has(kind), $"{kind} has no recipe");
            int n = ThingKit.Variations(kind);
            Assert.That(n, Is.InRange(3, 4), kind.ToString());
            var all = Of(kind).ToList();
            Assert.IsTrue(all.Any(r => r.Is(ThingWear.Worn)), $"{kind} has no worn variation");
            Assert.IsTrue(all.Any(r => r.Is(ThingWear.Mended)), $"{kind} has no mended variation");
            Assert.IsTrue(all.All(r => r.tells.Length > 10), $"{kind} has a variation without its words");
        }
    }

    [Test]
    public void AMendShowsAndOnlyAMendedVariationHasOne()
    {
        foreach (var r in Every)
            Assert.AreEqual(r.Is(ThingWear.Mended), r.parts.Any(p => p.mend), $"{r.Name}: {r.tells}");
    }

    static string Signature(ThingRecipe r) => string.Join(";", r.parts.Select(p => $"{p.name}{p.stuff}{Mathf.Round(p.at.x * 50)},{Mathf.Round(p.at.y * 50)},{Mathf.Round(p.at.z * 50)},{Mathf.Round(p.size.y * 50)}"));

    [Test]
    public void NoTwoVariationsOfAKindAreAlike()
    {
        foreach (var kind in ThingKinds.All)
        {
            var seen = Of(kind).Select(Signature).ToList();
            Assert.AreEqual(seen.Count, seen.Distinct().Count(), kind.ToString());
        }
    }

    [Test]
    public void TheSameKindAndVariationIsTheSameThingEveryTime()
    {
        foreach (var r in Every)
        {
            var again = ThingKit.Make(r.kind, r.variation, r.wall);
            Assert.AreEqual(r.parts.Count, again.parts.Count);
            for (int i = 0; i < r.parts.Count; i++)
            {
                Assert.AreEqual(r.parts[i].at, again.parts[i].at, r.Name);
                Assert.AreEqual(r.parts[i].size, again.parts[i].size, r.Name);
            }
        }
    }

    [Test]
    public void EveryThingStandsOnTheGroundAndNothingFloats()
    {
        var wrong = new List<string>();
        foreach (var r in Every)
        {
            r.Bounds(out var lo, out var hi);
            if (r.rest == ThingRest.Hangs ? lo.y <= ThingBody.Seat : lo.y < -0.02f || lo.y > 0.02f) wrong.Add($"{r.Name} lowest at {lo.y:0.000}");
            Assert.That(r.sink, Is.InRange(0f, 0.05f), r.Name);
            foreach (var p in r.parts)
                Assert.IsTrue(float.IsFinite(p.at.x) && float.IsFinite(p.at.y) && float.IsFinite(p.at.z) && p.size.x > 0f && p.size.y > 0f && p.size.z > 0f, $"{r.Name}: {p.name}");
        }
        Assert.IsEmpty(wrong, string.Join("; ", wrong));
    }

    [Test]
    public void SeatsAreAtTheBodysSeat()
    {
        var seated = new[] { ThingKind.Bench, ThingKind.Stool, ThingKind.Chair, ThingKind.BoxBed, ThingKind.Swing };
        foreach (var r in Every.Where(r => seated.Contains(r.kind)))
        {
            Assert.IsTrue(r.HasSeat, r.Name);
            Assert.AreEqual(ThingBody.Seat, r.seat, 1e-5f, r.Name);
            float top = Top(r, "seat", "log end", "edge board", "stick seat");
            Assert.AreEqual(ThingBody.Seat, top, ThingBody.Within, $"{r.Name}: its seat's top at {top}");
        }
    }

    [Test]
    public void WorkTopsAreAtTheBodysTable()
    {
        foreach (var r in Of(ThingKind.Table)) Assert.AreEqual(ThingBody.Table, Top(r, "top"), ThingBody.Within, r.Name);
        foreach (var r in Of(ThingKind.Dresser)) Assert.AreEqual(ThingBody.Table, Top(r, "top", "board"), ThingBody.Within, r.Name);
        foreach (var r in Of(ThingKind.Anvil)) Assert.AreEqual(ThingBody.Table, Top(r, "face", "stone"), ThingBody.Within, r.Name);
        foreach (var r in Of(ThingKind.Table).Concat(Of(ThingKind.Dresser)).Concat(Of(ThingKind.Anvil))) Assert.AreEqual(ThingBody.Table, r.top, 1e-5f);
    }

    [Test]
    public void HandlesFitAHand()
    {
        var held = new[] { "shaft", "handle", "haft", "grip", "snath", "nib" };
        int handles = 0;
        foreach (var r in Every)
            foreach (var p in r.parts.Where(p => held.Contains(p.name) && p.shape == ThingShape.Round))
            {
                handles++;
                Assert.That(p.Thinnest, Is.InRange(ThingBody.GripLeast, ThingBody.GripMost), $"{r.Name}: its {p.name} {p.Thinnest} thick");
            }
        Assert.Greater(handles, 40);
    }

    [Test]
    public void LongToolsComeToTheBody()
    {
        foreach (var kind in new[] { ThingKind.Spade, ThingKind.Shovel, ThingKind.Hoe, ThingKind.Rake, ThingKind.Pitchfork, ThingKind.Scythe, ThingKind.Broom, ThingKind.Axe, ThingKind.Oar })
            foreach (var r in Of(kind))
            {
                Assert.AreEqual(ThingRest.Leans, r.rest, r.Name);
                r.Bounds(out _, out var hi);
                Assert.AreEqual(r.grip, hi.y, 0.12f, $"{r.Name}: the grip is its top");
                float least = kind switch
                {
                    ThingKind.Spade => ThingBody.Hip - 0.1f,
                    ThingKind.Axe => ThingBody.Seat * 0.9f,
                    ThingKind.Oar => ThingBody.Reach,
                    _ => ThingBody.Hip + 0.2f,
                };
                float most = kind switch
                {
                    ThingKind.Spade => ThingBody.Hip + 0.15f,
                    ThingKind.Axe => ThingBody.Hip,
                    ThingKind.Oar => ThingBody.Reach + 1f,
                    _ => ThingBody.Reach,
                };
                Assert.That(r.grip, Is.InRange(least, most), r.Name);
            }
    }

    [Test]
    public void LadderRungsAreAStepApart()
    {
        foreach (var r in Of(ThingKind.Ladder))
        {
            var steps = r.parts.Where(p => p.name == "rung" || p.name == "notch").Select(p => p.at.y).OrderBy(y => y).ToList();
            Assert.Greater(steps.Count, 6, r.Name);
            Assert.AreEqual(ThingBody.Rung, steps[0], 0.04f, r.Name);
            for (int i = 1; i < steps.Count; i++)
                Assert.That(steps[i] - steps[i - 1], Is.InRange(ThingBody.Rung - 0.03f, 2f * ThingBody.Rung + 0.03f), r.Name);
        }
    }

    [Test]
    public void ABoxBedHoldsALyingBodyAndACradleABaby()
    {
        foreach (var r in Of(ThingKind.BoxBed))
        {
            r.Bounds(out var lo, out var hi);
            Assert.GreaterOrEqual(hi.x - lo.x - 0.06f, ThingBody.Lying, r.Name);
            Assert.AreEqual(ThingBody.Door, Top(r, "back"), ThingBody.Within, r.Name);
            Assert.AreEqual(ThingRest.Backed, r.rest);
        }
        foreach (var r in Of(ThingKind.Cradle))
        {
            r.Bounds(out var lo, out var hi);
            Assert.That(hi.x - lo.x, Is.InRange(0.7f, 1.1f), r.Name);
            Assert.That(r.top, Is.InRange(ThingBody.Seat - 0.05f, ThingBody.Seat + 0.1f), r.Name);
        }
    }

    [Test]
    public void NothingIsHungOrStackedOutOfReach()
    {
        foreach (var r in Of(ThingKind.Washline).Concat(Of(ThingKind.Shelf)).Concat(Of(ThingKind.Dresser)).Concat(Of(ThingKind.Loom)))
        {
            float top = Top(r, "line", "board", "rack top", "cloth beam");
            Assert.LessOrEqual(top, ThingBody.Reach + 0.05f, r.Name);
        }
        foreach (var r in Every.Where(r => r.kind != ThingKind.Ladder && r.kind != ThingKind.Oar))
        {
            r.Bounds(out var lo, out var hi);
            Assert.LessOrEqual(hi.y, ThingBody.Reach + 0.4f, r.Name);
            Assert.LessOrEqual(Mathf.Max(hi.x - lo.x, hi.z - lo.z), 3.6f, r.Name);
        }
    }

    [Test]
    public void AChildsToyIsAChildsSize()
    {
        foreach (var kind in new[] { ThingKind.Ball, ThingKind.Hoop, ThingKind.SpinningTop, ThingKind.Doll, ThingKind.ToyBoat })
            foreach (var r in Of(kind))
            {
                r.Bounds(out var lo, out var hi);
                Assert.LessOrEqual(Mathf.Max(hi.x - lo.x, Mathf.Max(hi.y - lo.y, hi.z - lo.z)), ThingBody.Child + 0.15f, r.Name);
            }
    }

    static readonly KitLook[] Near = { KitLook.WornPlank, KitLook.FreshPlank, KitLook.Log, KitLook.Pole, KitLook.Rope, KitLook.Mat, KitLook.Cloth, KitLook.Thatch, KitLook.Earth, KitLook.Stone, KitLook.Tarred, KitLook.Flax };

    [Test]
    public void MadeByHandFromWhatIsNear()
    {
        foreach (var r in Every)
        {
            foreach (var p in r.parts)
            {
                Assert.Contains(p.Look, Near, $"{r.Name}: {p.name}");
                if (p.stuff == ThingStuff.NewWood) Assert.IsTrue(p.mend, $"{r.Name}: its {p.name} is fresh wood but no mend");
                if (p.Painted) Assert.AreEqual(ThingGroup.Toys, r.Group, $"{r.Name}: its {p.name} is painted");
            }
            if (r.parts.Count >= 3)
                Assert.IsTrue(r.parts.Any(p => Off(p.turn) > 0.3f && p.shape == ThingShape.Box || p.shape != ThingShape.Box), $"{r.Name} is all true and square");
        }
        Assert.IsTrue(Of(ThingKind.Ball).Concat(Of(ThingKind.Kite)).Any(r => r.parts.Any(p => p.Painted)));
    }

    [Test]
    public void NoTwoBoxesAreQuiteTrue()
    {
        foreach (var r in Every)
        {
            var boxes = r.parts.Where(p => p.shape == ThingShape.Box).ToList();
            if (boxes.Count < 3) continue;
            int off = boxes.Count(p => Off(p.turn) > 0.2f);
            Assert.Greater(off, boxes.Count / 2, $"{r.Name}: {off} of {boxes.Count} boxes out of true");
        }
    }

    [Test]
    public void TheGroundIsWornWhereItIsUsed()
    {
        foreach (var kind in new[] { ThingKind.Table, ThingKind.Bench, ThingKind.ChoppingBlock, ThingKind.Swing, ThingKind.Anvil, ThingKind.HenCoop, ThingKind.Trough, ThingKind.Hearth, ThingKind.Washline })
            foreach (var r in Of(kind)) Assert.Greater(r.trodden, 0f, r.Name);
        foreach (var kind in new[] { ThingKind.Barrel, ThingKind.WashTub, ThingKind.WaterButt })
            foreach (var r in Of(kind)) Assert.Greater(r.ring, 0f, r.Name);
        foreach (var kind in new[] { ThingKind.Table, ThingKind.Bench, ThingKind.Stool, ThingKind.Chair, ThingKind.ChoppingBlock, ThingKind.Washline, ThingKind.Swing })
            foreach (var r in Of(kind)) Assert.Greater(r.sink, 0f, r.Name);
        Assert.Greater(Of(ThingKind.Swing).First(r => r.Is(ThingWear.Worn)).trodden, Of(ThingKind.Swing).First().trodden);
    }

    [Test]
    public void ABenchAgainstAWallKeepsItsBackToTheWall()
    {
        Assert.IsTrue(ThingKit.CanBackOntoWall(ThingKind.Bench));
        Assert.IsFalse(ThingKit.Make(ThingKind.Table, 0, true).wall);
        for (int v = 0; v < ThingKit.Variations(ThingKind.Bench); v++)
        {
            var free = ThingKit.Make(ThingKind.Bench, v);
            var walled = ThingKit.Make(ThingKind.Bench, v, true);
            Assert.IsTrue(walled.wall);
            Assert.AreEqual(ThingRest.Backed, walled.rest);
            walled.Bounds(out _, out var hi);
            free.Bounds(out _, out var freeHi);
            Assert.LessOrEqual(hi.z, 0.17f, walled.Name);
            Assert.LessOrEqual(hi.z, freeHi.z + 0.01f, walled.Name);
            Assert.IsFalse(walled.parts.Any(p => p.name == "leg" && p.at.z > 0.02f), $"{walled.Name} keeps a back leg");
        }
    }

    [Test]
    public void EveryPartMakesTriangles()
    {
        foreach (var r in Every)
        {
            var mesh = ThingMesh.Of(r);
            Assert.AreEqual(mesh.Triangles, mesh.partOf.Count);
            Assert.AreEqual(r.parts.Count, mesh.partOf.Distinct().Count(), r.Name);
            Assert.IsTrue(mesh.points.All(p => float.IsFinite(p.x) && float.IsFinite(p.y) && float.IsFinite(p.z)), r.Name);
        }
    }
}
