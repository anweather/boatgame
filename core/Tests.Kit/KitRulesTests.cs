// The building kit's plain rules its CLAUDE.md, unity/docs/building-kit.md and its files' heads say, a test a rule: the kit's hash from -1 to 1 and its noise smooth between, the 48 seeded variants each its own and the door at its side, a shape's own triangles and its block no dearer, a solid moved and bounded, a part sunk a hair settled on the ground, a piece placed turned with its rests, a block turned a quarter, a look's indoor, sheltered and sooted shades and paint, an aged tint keeping its alpha, every shared look painted, the courses of a gabled thatch, a seat's heights and a doorway's sill.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitRulesTests
{
    [Test]
    public void TheKitsHashIsFromMinusOneToOneAndItsNoiseSmoothBetween()
    {
        var seen = new HashSet<float>();
        for (int x = 0; x < 80; x++)
            for (int y = 0; y < 80; y++)
            {
                float h = KitNoise.Hash(x, y, 17);
                Assert.That(h, Is.InRange(-1f, 1f));
                Assert.AreEqual(h, KitNoise.Hash(x, y, 17), "the same whole coordinates the same number");
                Assert.AreEqual(h, KitNoise.Noise(x, y, 17), 1e-6f, "the noise is the hash at whole coordinates");
                seen.Add(h);
            }
        Assert.Greater(seen.Count, 6000, "the hash spread, not a few numbers");
        int differ = 0;
        for (int x = 0; x < 100; x++)
            if (KitNoise.Hash(x, 3, 1) != KitNoise.Hash(x, 3, 2)) differ++;
        Assert.Greater(differ, 95, "another salt another roughness");
        for (int k = 0; k < 2000; k++)
        {
            float x = k * 0.0137f - 7f, y = k * 0.0071f + 2f;
            float n = KitNoise.Noise(x, y, 5);
            Assert.That(n, Is.InRange(-1f, 1f));
            Assert.That(Mathf.Abs(KitNoise.Noise(x + 1e-3f, y, 5) - n), Is.LessThan(0.01f), $"a step at {x}, {y}");
        }
    }

    [Test]
    public void EveryOneOfTheFortyEightVariantsIsItsOwnAndItsDoorStandsAtItsSide()
    {
        Assert.AreEqual(48, KitVariant.Count);
        var seen = new HashSet<string>();
        for (int i = 0; i < KitVariant.Count; i++)
        {
            var v = new KitVariant(i);
            Assert.AreEqual(i, v.Index);
            Assert.IsTrue(seen.Add(v.ToString()), $"variant {i} says the same as another: {v}");
            Assert.AreEqual(i, new KitVariant(i + KitVariant.Count).Index, "a seeded index past the count wraps");
            Assert.AreEqual(i, new KitVariant(i - 3 * KitVariant.Count).Index, "a negative seeded index wraps");
        }
        const float from = 0f, to = 8f, wide = 1.2f;
        float Door(int door)
        {
            for (int i = 0; i < KitVariant.Count; i++)
                if (new KitVariant(i).door == door) return new KitVariant(i).DoorAt(from, to, wide);
            return float.NaN;
        }
        float left = Door(0), middle = Door(1), right = Door(2);
        Assert.Less(left, middle);
        Assert.Less(middle, right);
        Assert.AreEqual(4f, middle, 1e-5f);
        foreach (float at in new[] { left, middle, right })
        {
            Assert.GreaterOrEqual(at - wide * 0.5f, from, "the door within its wall");
            Assert.LessOrEqual(at + wide * 0.5f, to, "the door within its wall");
        }
    }

    [Test]
    public void AShapeCostsItsOwnTrianglesAndItsBlockNoMore()
    {
        foreach (SolidShape shape in System.Enum.GetValues(typeof(SolidShape)))
        {
            Assert.AreEqual(KitCost.Of(shape), new KitSolid(shape, CityLooks.Stone, 0, Vector3.zero, Vector3.one, Quaternion.identity, 0).tris, shape + " asked at no cost costs its own");
            Assert.AreEqual(40, new KitSolid(shape, CityLooks.Stone, 0, Vector3.zero, Vector3.one, Quaternion.identity, 40).tris, shape + " at a cost given");
            Assert.LessOrEqual(KitCost.Block(shape), KitCost.Of(shape), shape + "'s block dearer than its whole");
        }
    }

    [Test]
    public void ASolidMovedIsWhereItsPieceIsAndBoundedByItsCorners()
    {
        var s = new KitSolid(SolidShape.Box, CityLooks.Stone, 2, new Vector3(1f, 0.5f, 2f), new Vector3(2f, 1f, 4f), Quaternion.identity, 0);
        s.Bounds(out var lo, out var hi);
        Assert.AreEqual(new Vector3(0f, 0f, 0f), lo);
        Assert.AreEqual(new Vector3(2f, 1f, 4f), hi);
        var by = Quaternion.Euler(0f, 90f, 0f);
        var to = new Vector3(10f, 0f, 5f);
        var moved = s.Moved(by, to, 7);
        Assert.AreEqual(7, moved.part);
        Assert.AreEqual(s.look, moved.look);
        Assert.AreEqual(s.tris, moved.tris);
        var points = s.Points();
        var movedPoints = moved.Points();
        for (int i = 0; i < points.Length; i++)
            Assert.That((movedPoints[i] - (to + by * points[i])).magnitude, Is.LessThan(1e-4f), $"corner {i}");
        var looked = s.Looked("kit.slate");
        Assert.AreEqual("kit.slate", looked.look);
        Assert.AreEqual(s.at, looked.at);
        Assert.AreEqual(s.part, looked.part);
    }

    static KitRecipe Plot() => new("chalk", "house", BuildingRole.House, false, 6f, 8f, 1);

    [Test]
    public void ARecipeRestyledIsTheSameRecipeInOtherLooks()
    {
        var r = Plot();
        r.floor = 0.4f;
        r.sign = "the anchor";
        r.Begin(KitPart.Wall, CityLooks.Cob);
        r.Box(CityLooks.Cob, new Vector3(0f, 0f, 0f), new Vector3(6f, 2.5f, 0.4f));
        r.Block(SolidShape.Box, CityLooks.Cob, Vector3.zero, new Vector3(6f, 2.5f, 8f));
        r.Inside = true;
        r.Box(CityLooks.Stone, new Vector3(1f, 0f, 1f), new Vector3(2f, 1f, 2f));
        r.Inside = false;
        r.Room(new Vector3(0.4f, 0.4f, 0.4f), new Vector3(5.6f, 0.4f, 7.6f));
        r.Threshold(new Vector3(2.5f, 0.4f, 0f), new Vector3(3.5f, 0.4f, 0.4f));
        r.Door(3f, 1f, 2f);
        r.Rest(new Vector3(1f, 0.45f, 3f), 0f, RestPose.Seat);
        r.Window(new Vector3(4f, 1f, -0.01f), new Vector3(5f, 2f, 0f));
        r.thatches.Add(new GabledThatch.Laid(6f, 8f, 2.5f, 2f, 0.4f, 0.3f, 1, false));
        var restyled = r.Restyled(look => look == CityLooks.Cob ? CityLooks.Limewash : look);
        Assert.AreEqual(CityLooks.Limewash, restyled.near[0].look);
        Assert.AreEqual(CityLooks.Limewash, restyled.block[0].look);
        Assert.AreEqual(CityLooks.Limewash, restyled.partLooks[0]);
        Assert.AreEqual(CityLooks.Stone, restyled.inside[0].look);
        Assert.AreEqual(r.near[0].at, restyled.near[0].at);
        Assert.AreEqual(r.NearTriangles, restyled.NearTriangles);
        Assert.AreEqual(r.floor, restyled.floor);
        Assert.AreEqual(r.sign, restyled.sign);
        Assert.AreEqual(r.Signature, restyled.Signature);
        Assert.AreEqual(r.rooms.Count, restyled.rooms.Count);
        Assert.AreEqual(r.thresholds.Count, restyled.thresholds.Count);
        Assert.AreEqual(r.doors.Count, restyled.doors.Count);
        Assert.AreEqual(r.rests.Count, restyled.rests.Count);
        Assert.AreEqual(r.thatches.Count, restyled.thatches.Count, "its thatch");
        Assert.AreEqual(r.windows.Count, restyled.windows.Count);
    }

    [Test]
    public void APartSunkAHairIsSettledOnTheGroundAndOneSunkDeeperIsLeft()
    {
        var r = Plot();
        r.Begin(KitPart.Post, CityLooks.Pole);
        r.Box(CityLooks.Pole, new Vector3(0f, -0.1f, 0f), new Vector3(0.2f, 2f, 0.2f));
        r.Box(CityLooks.Pole, new Vector3(1f, -0.5f, 0f), new Vector3(1.2f, 2f, 0.2f));
        r.Box(CityLooks.Pole, new Vector3(2f, 0.3f, 0f), new Vector3(2.2f, 2f, 0.2f));
        r.near[0].Bounds(out var lo0, out var hi0);
        Assert.AreEqual(0f, lo0.y, 1e-5f, "sunk under Settles: stood on the ground");
        Assert.AreEqual(2.1f, hi0.y, 1e-5f, "moved up whole, not stretched");
        r.near[1].Bounds(out var lo1, out _);
        Assert.AreEqual(-0.5f, lo1.y, 1e-5f, "sunk deeper: set in the ground as asked");
        r.near[2].Bounds(out var lo2, out _);
        Assert.AreEqual(0.3f, lo2.y, 1e-5f, "above the ground: as asked");
        Assert.AreEqual(0, r.near[0].part, "each solid the part begun");
    }

    [Test]
    public void APiecePlacedStandsCentredWhereAskedTurnedWithItsRests()
    {
        var bench = new KitRecipe("chalk", "bench", BuildingRole.House, true, 2f, 0.6f, 3);
        bench.Begin(KitPart.Plank, CityLooks.FreshPlank);
        bench.Box(CityLooks.FreshPlank, new Vector3(0f, 0.4f, 0f), new Vector3(2f, 0.45f, 0.6f));
        bench.Rest(new Vector3(1f, 0.45f, 0.3f), 0f, RestPose.Seat, 2);
        var room = Plot();
        room.floor = 0.5f;
        room.Begin(KitPart.Floor, CityLooks.EarthFloor);
        room.Place(bench, 3f, 4f, 90f);
        Assert.AreEqual(2, room.Parts, "the piece's part joins the recipe's");
        Assert.AreEqual(KitPart.Plank, room.parts[1]);
        Assert.AreEqual(1, room.near[0].part, "its solid points at its part in the recipe");
        Assert.AreEqual(new[] { "bench" }, room.placed.ToArray());
        room.near[0].Bounds(out var lo, out var hi);
        Assert.That(((lo + hi) * 0.5f - new Vector3(3f, 0.925f, 4f)).magnitude, Is.LessThan(1e-4f), "centred at x, z on the floor");
        Assert.AreEqual(0.6f, hi.x - lo.x, 1e-4f, "turned a quarter: its length across");
        Assert.AreEqual(2f, hi.z - lo.z, 1e-4f);
        var rest = room.rests.Single();
        Assert.AreEqual(90f, rest.facing, 1e-4f, "its rest turned with it");
        Assert.AreEqual(2, rest.takes);
        Assert.AreEqual(RestPose.Seat, rest.pose);
        Assert.AreEqual("bench", rest.piece);
        Assert.That((rest.at - new Vector3(3f, 0.95f, 4f)).magnitude, Is.LessThan(1e-4f), "its seat where the bench stands");
    }

    [Test]
    public void ABlockTurnedAQuarterKeepsItsPlanAsDrawn()
    {
        var r = Plot();
        r.Block(SolidShape.Prism, CityLooks.Thatch, new Vector3(0f, 0f, 0f), new Vector3(6f, 3f, 8f), 90f);
        r.block[0].Bounds(out var lo, out var hi);
        Assert.That((lo - Vector3.zero).magnitude, Is.LessThan(1e-4f));
        Assert.That((hi - new Vector3(6f, 3f, 8f)).magnitude, Is.LessThan(1e-4f), "a ridge along z still fills its lo to hi");
        Assert.AreEqual(KitCost.Block(SolidShape.Prism), r.block[0].tris);
        Assert.AreEqual(r.BlockTriangles, r.block[0].tris);
        Assert.AreEqual(0, r.NearTriangles, "a block is not drawn near");
    }

    [Test]
    public void AnIndoorLookIsAShadeOfItsOwnByItsDistanceFromTheDoor()
    {
        const string look = CityLooks.Stone;
        Assert.AreEqual(look + KitMesh.Indoors, KitMesh.IndoorLook(look, 0f));
        Assert.AreEqual(look + KitMesh.Far + KitMesh.Indoors, KitMesh.IndoorLook(look, KitMesh.FarFrom));
        Assert.AreEqual(look + KitMesh.Farthest + KitMesh.Indoors, KitMesh.IndoorLook(look, KitMesh.FarthestFrom + 1f));
        var outside = KitMesh.ColourOf(look);
        float last = 1f;
        foreach (float from in new[] { 0f, KitMesh.FarFrom, KitMesh.FarthestFrom })
        {
            var indoor = KitMesh.IndoorLook(look, from);
            Assert.AreEqual(look, KitMesh.Outdoors(indoor), "its look indoors is its look");
            Assert.AreEqual(KitMesh.PaintOf(look), KitMesh.PaintOf(indoor), "painted as its look");
            float shade = KitMesh.ShadeOf(indoor);
            Assert.Less(shade, last, $"darker away from the door, at {from} m");
            last = shade;
            var c = KitMesh.ColourOf(indoor);
            Assert.AreEqual(outside.r * shade, c.r, 1e-6f);
            Assert.AreEqual(outside.g * shade, c.g, 1e-6f);
            Assert.AreEqual(outside.b * shade, c.b, 1e-6f);
            Assert.AreEqual(outside.a, c.a);
        }
        Assert.AreEqual(look, KitMesh.Outdoors(look));
    }

    [Test]
    public void AThingIndoorsIsAShadeDarkerAndOneByTheHearthSootedButPaintedAsItsLook()
    {
        const string look = CityLooks.OldPlank;
        var c = KitMesh.ColourOf(look);
        var sheltered = KitMesh.ColourOf(look + KitMesh.Sheltered);
        Assert.AreEqual(c.r * KitMesh.ShelteredShade, sheltered.r, 1e-6f);
        Assert.AreEqual(c.b * KitMesh.ShelteredShade, sheltered.b, 1e-6f);
        var sooted = KitMesh.ColourOf(look + KitMesh.Sooted);
        Assert.Less(Mathf.Abs(sooted.r - KitMesh.Soot.r), Mathf.Abs(c.r - KitMesh.Soot.r), "sooted toward the soot");
        Assert.AreEqual(Mathf.Lerp(c.g, KitMesh.Soot.g, KitMesh.SootShare), sooted.g, 1e-6f);
        foreach (var suffix in new[] { KitMesh.Sheltered, KitMesh.Sooted })
        {
            Assert.IsTrue(KitMesh.IsSheltered(look + suffix));
            Assert.AreEqual(look, KitMesh.Unsheltered(look + suffix));
            Assert.AreEqual(KitMesh.PaintOf(look), KitMesh.PaintOf(look + suffix), suffix + " painted as its look");
            Assert.AreEqual(KitMesh.PaintOf(look), KitMesh.PaintOf(KitMesh.IndoorLook(look + suffix, 3f)), suffix + " in a walled room painted as its look");
        }
        Assert.IsFalse(KitMesh.IsSheltered(look));
        Assert.AreEqual("WornPlank", KitMesh.PaintOf(look));
    }

    [Test]
    public void AWornOrFineLookIsItsLookAgedAndPaintedTheSame()
    {
        foreach (var id in CityLooks.Shared)
        {
            Assert.AreEqual(id, KitMesh.Unworn(id + KitMesh.Worn));
            Assert.AreEqual(id, KitMesh.Unworn(id + KitMesh.Fine));
            Assert.AreEqual(KitMesh.PaintOf(id), KitMesh.PaintOf(id + KitMesh.Worn), id);
            Assert.AreEqual(KitMesh.WornOf(id, KitMesh.ColourOf(id)), KitMesh.ColourOf(id + KitMesh.Worn), id);
            Assert.AreEqual(KitMesh.ColourOf(id), KitMesh.ColourOf(id + KitMesh.Fine), id + ": a shared look gives no fine tint");
        }
    }

    [Test]
    public void TheMissingLookIsTheLibrarysMagentaOnItsStone()
    {
        Assert.AreEqual(Swatches.Missing.colour, KitMesh.ColourOf(CityLooks.Missing));
        Assert.AreEqual("Stone", KitMesh.PaintOf(CityLooks.Missing));
    }

    [Test]
    public void AnAgedTintTimesOrToKeepsItsAlpha()
    {
        var c = new Color(0.5f, 0.4f, 0.2f, 0.6f);
        Assert.AreEqual(new Color(0.25f, 0.4f, 0.1f, 0.6f), AgedTint.Times(0.5f, 1f, 0.5f).On(c));
        Assert.AreEqual(new Color(0.1f, 0.2f, 0.3f, 0.6f), AgedTint.To(0.1f, 0.2f, 0.3f).On(c));
    }

    [Test]
    public void EverySharedLookIsPaintedAndKnownAndEveryCityLookItsCitysOwn()
    {
        Assert.AreEqual(CityLooks.Shared.Length, CityLooks.Shared.Distinct().Count(), "a shared look named twice");
        Assert.IsEmpty(CityLooks.Coloured.Except(CityLooks.Shared), "a look with a colour that is not named among the shared ones is drawn in the missing one's magenta");
        foreach (var id in CityLooks.Shared)
        {
            Assert.DoesNotThrow(() => CityLooks.SharedPaint(id), id + " has no paint");
            Assert.IsTrue(CityLooks.Known(id), id);
            Assert.IsNull(CityLooks.Of(id), id + " is shared, no city's");
            Assert.That(id, Does.StartWith("kit."), "a shared look names no city");
        }
        Assert.AreEqual(CityLooks.All.Length, CityLooks.All.Select(l => l.id).Distinct().Count(), "two city looks share an id: the later hides the earlier");
        foreach (var l in CityLooks.All)
        {
            Assert.AreSame(l, CityLooks.Of(l.id));
            Assert.IsTrue(CityLooks.Known(l.id));
            Assert.IsFalse(CityLooks.IsShared(l.id), l.id + " is a city's and shared");
            Assert.AreEqual(l.city + "." + l.Name, l.id);
            Assert.DoesNotThrow(() => _ = l.Painted, l.id + "'s paint is no kit look");
            Assert.Contains(l, CityLooks.For(l.city));
        }
        Assert.IsFalse(CityLooks.Known("nowhere.nothing"));
    }

    [Test]
    public void AGabledThatchIsLaidInFiveToEightCoursesAndATurfOneInFourOrMore()
    {
        foreach (float deep in new[] { 2f, 4f, 6f, 9f, 14f })
            foreach (float rise in new[] { 1f, 2.5f, 5f })
            {
                var straw = new GabledThatch.Laid(6f, deep, 2.5f, rise, 0.4f, 0.3f, 1, false);
                Assert.That(straw.Courses, Is.InRange(5, 8), $"{deep} m deep, {rise} m rise");
                var turf = new GabledThatch.Laid(6f, deep, 2.5f, rise, 0.4f, 0.3f, 1, false, true);
                Assert.GreaterOrEqual(turf.Courses, 4);
                Assert.Greater(straw.Pitch, 0f);
                Assert.Less(straw.Pitch, Mathf.PI * 0.5f);
                Assert.GreaterOrEqual(straw.Slope, deep * 0.5f, "a slope no shorter than half its depth");
            }
        Assert.AreEqual(0, new GabledThatch.Laid(6f, 4f, 2.5f, 2f, 0.4f, 0.3f, 1, false).Row, "fresh straw");
        Assert.AreEqual(GabledThatch.OldRow, new GabledThatch.Laid(6f, 4f, 2.5f, 2f, 0.4f, 0.3f, 1, true).Row, "old straw");
        Assert.AreEqual(GabledThatch.TurfRow, new GabledThatch.Laid(6f, 4f, 2.5f, 2f, 0.4f, 0.3f, 1, true, true).Row, "turf");
        for (int column = -2; column < GabledThatch.StrawColumns + 2; column++)
            for (int row = 0; row < GabledThatch.StrawRows; row++)
            {
                var uv = GabledThatch.Straw(column, row);
                Assert.That(uv.x, Is.InRange(0f, 1f));
                Assert.That(uv.y, Is.InRange(0f, 1f));
            }
    }

    [Test]
    public void EveryPoseHasItsHeightsLowToHighAndALyingRestIsLying()
    {
        foreach (RestPose pose in System.Enum.GetValues(typeof(RestPose)))
            Assert.Less(KitRest.Lowest(pose), KitRest.Highest(pose), pose.ToString());
        Assert.AreEqual(RestPose.Lying, new KitRest(Vector3.zero, 0f, true, 1, "bed").pose);
        Assert.AreEqual(RestPose.Seat, new KitRest(Vector3.zero, 0f, false, 1, "bench").pose);
        Assert.IsTrue(new KitRest(Vector3.zero, 0f, RestPose.Lying, 1, "bed").lying);
        Assert.That((new KitRest(Vector3.zero, 90f, RestPose.Seat, 1, "bench").Way - Vector3.right).magnitude, Is.LessThan(1e-5f));
    }

    [Test]
    public void AnOpeningWithNoSillIsADoorAndOpenedIsTheSameHole()
    {
        Assert.IsTrue(new KitOpening(2f, 1f, 2f).IsDoor);
        Assert.IsFalse(new KitOpening(2f, 1f, 1f, 0.9f).IsDoor);
        var opened = new KitOpening(2f, 1f, 1f, 0.9f).Opened();
        Assert.IsTrue(opened.open);
        Assert.AreEqual(2f, opened.at);
        Assert.AreEqual(1f, opened.wide);
        Assert.AreEqual(1f, opened.high);
        Assert.AreEqual(0.9f, opened.sill);
    }

    [Test]
    public void ARoomsFaceIsItsStreetSideUnlessGivenAndItHoldsItsFloor()
    {
        var room = new KitRoom(new Vector3(1f, 0f, 2f), new Vector3(4f, 0f, 6f), true);
        Assert.AreEqual(2f, room.Face);
        Assert.AreEqual(5f, new KitRoom(room.lo, room.hi, true, 5f).Face);
        Assert.AreEqual(new Vector3(2.5f, 0f, 4f), room.Middle);
        Assert.IsTrue(room.Holds(1f, 6f));
        Assert.IsFalse(room.Holds(0.9f, 4f));
        Assert.IsTrue(room.Holds(0.9f, 4f, 0.1f));
    }

    [Test]
    public void AFaceInsideAWalledRoomIsIndoorAndOneFacingTheStreetIsNot()
    {
        var room = new KitRoom(new Vector3(1f, 0f, 1f), new Vector3(5f, 0f, 7f), true);
        Assert.IsTrue(KitMesh.Indoor(room, new Vector3(3f, 1f, 4f), Vector3.up), "anything standing in the room");
        Assert.IsTrue(KitMesh.Indoor(room, new Vector3(0.8f, 1.5f, 4f), Vector3.right), "a wall's inner face");
        Assert.IsFalse(KitMesh.Indoor(room, new Vector3(0.4f, 1.5f, 4f), Vector3.left), "the same wall's outer face");
        Assert.IsFalse(KitMesh.Indoor(room, new Vector3(-1f, 1.5f, 4f), Vector3.right), "past IndoorReach");
        Assert.IsTrue(KitMesh.Indoor(room, new Vector3(3f, 3f, 4f), Vector3.down), "the roof's inner face");
        Assert.IsFalse(KitMesh.Indoor(room, new Vector3(3f, 3f, 4f), Vector3.up), "the roof's outer face");
        Assert.IsFalse(KitMesh.Indoor(room, new Vector3(3f, KitMesh.IndoorOver + 1f, 4f), Vector3.down), "above IndoorOver");
    }

    [Test]
    public void ARecipesDoorsAreHungOnceWhicheverThreadAsksFirst()
    {
        for (int round = 0; round < 200; round++)
        {
            var r = new KitRecipe("test", "hung", default, false, 6f, 5f, 1);
            var leaf = new KitRecipe("test", "leaf", default, false, 0.9f, 0.05f, 1);
            for (int d = 0; d < 6; d++)
            {
                var c = new KitLeaf.Choice();
                c.ways.Add(new[] { new KitLeaf(leaf, new Vector3(d, 0.2f, 0f), 1, 1, 0.9f, 2f, 0.05f, 0f, false) });
                r.Hang(c);
            }
            var counted = new int[8];
            System.Threading.Tasks.Parallel.For(0, counted.Length, k => counted[k] = r.Leaves.Count(l => l != null));
            CollectionAssert.AreEqual(Enumerable.Repeat(6, counted.Length), counted, "round " + round);
        }
    }

    [Test]
    public void ARecipesOwnPlainShapesStandForItsFineSolidsAtADistance()
    {
        var r = new KitRecipe("plain", "wall", BuildingRole.House, false, 4f, 1f, 1);
        r.Fine();
        for (int k = 0; k < 10; k++) r.Box(CityLooks.WornPlank, new Vector3(0f, 0.3f * k, 0f), new Vector3(4f, 0.3f * k + 0.28f, 0.2f));
        r.FineTo();
        r.Box(CityLooks.Stone, new Vector3(1f, 3f, 0f), new Vector3(2f, 5f, 1f));
        int Laid(KitLevel level) => KitMesh.LaidAs(level, () => { var m = KitMesh.Made(); m.Add(r, Vector3.zero, Quaternion.identity); return m; }).Triangles;
        var near = new KitLevel(0f, 0f, null, null, false);
        var plain = new KitLevel(0f, 0f, null, null, true);
        var far = new KitLevel(0f, 0f, null, null, true, 1.6f);
        Assert.AreEqual(11 * 12, Laid(plain), "with no plain shape of its own every large solid is kept");
        r.PlainBox(CityLooks.WornPlank, Vector3.zero, new Vector3(4f, 3f, 0.2f));
        Assert.AreEqual(11 * 12, Laid(near), "whole, it is as it was");
        Assert.AreEqual(2 * 12, Laid(plain), "plain, one box stands for the boards and the chimney stays");
        r.Block(SolidShape.Box, CityLooks.WornPlank, Vector3.zero, new Vector3(4f, 3f, 1f));
        Assert.AreEqual(12, Laid(far), "far, its block alone");
        Assert.AreEqual(2 * 12, KitMesh.LaidAs(plain, () => { var m = KitMesh.Made(); m.Add(r.Restyled(l => l), Vector3.zero, Quaternion.identity); return m; }).Triangles, "a recipe restyled keeps them");
    }

    [Test]
    public void ATurfLaidAsALawnIsTheSameRoofOnFewerTriangles()
    {
        var turf = new GabledThatch.Laid(9f, 6f, 2.4f, 2f, 0.45f, 0.3f, 5, false, true);
        GabledThatch whole = GabledThatch.Of(turf), lawn = GabledThatch.Of(turf.Lawn());
        Assert.Less(lawn.triangles.Count, whole.triangles.Count / 5);
        Assert.IsFalse(new GabledThatch.Laid(9f, 6f, 2.4f, 2f, 0.45f, 0.3f, 5, false).Lawn().lawn, "straw is no lawn");
        foreach (System.Func<Vector3, float> of in new System.Func<Vector3, float>[] { v => v.x, v => v.y, v => v.z })
        {
            Assert.AreEqual(whole.vertices.Max(of), lawn.vertices.Max(of), 0.2f);
            Assert.AreEqual(whole.vertices.Min(of), lawn.vertices.Min(of), 0.2f);
        }
    }
}
