using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The castle town as the game is handed it (#1824): its place in the sea, its ground the very ground it was laid on, its cliff in the west and nowhere else, its wood off its streets, and its shapes cut into pieces that hold every face, face outward, stay under the dearest city and are shut to a body where the page's are.
public class CastleInWorldTests
{
    static readonly Lazy<CastlePlan> plan = new(() => new CastlePlan(CastleRecipe.Kept("castle")));

    static readonly Lazy<CastleTown> town = new(() =>
    {
        var made = new CastleTown(plan.Value);
        new CastlePaving(plan.Value, made.mason).Lay();
        return made;
    });

    static readonly Lazy<CastlePieces> pieces = new(() =>
    {
        var cut = new CastlePieces(town.Value.Faces);
        foreach (var s in cut.squares)
            for (int level = 0; level < CastlePieces.Levels; level++) s.skins[level].AddRange(cut.Cut(s, level));
        return cut;
    });

    static readonly Lazy<Dictionary<byte, List<(int triangles, int draws)>>> rooms = new(() => pieces.Value.within.ToDictionary(w => w.room, w => pieces.Value.CutRoom(w).Select(part => (part.Sum(s => s.tris.Count / 3), part.Count)).ToList()));

    static readonly Lazy<(CastleHanded.Isle isle, float[] high, int n, float step, float half, CastleShore rock)> raised = new(() =>
    {
        var isle = new CastleHanded.Isle(1, Vector2.zero, () => plan.Value);
        var island = IslandPlan.MakeSpireIsle(isle.Stood(), 1);
        int n = island.GridPoints(out float step);
        var high = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = isle.Ground.Shape(new Vector2(i * step - island.half, j * step - island.half), out _, out _, out _);
        });
        return (isle, high, n, step, island.half, new CastleShore(plan.Value, high, n, step, island.half));
    });

    [Test]
    public void EveryWorldHasAPlaceForItClearOfEverythingElse([Values(1, 2, 3, 4)] int seed)
    {
        var kept = new IslandWorld().HandMade(seed);
        var placed = IslandLayout.All(seed, kept);
        var others = PoolPlaces.Of(seed, placed, kept).ConvertAll(p => p.centre);
        var at = CastlePlace.Of(seed, placed, kept, others);
        Assert.That(at, Is.Not.Null);
        Assert.That(CastlePlace.Of(seed, placed, kept, others), Is.EqualTo(at));
        Assert.That(World.Distance(at.Value, World.HomeCentre), Is.InRange(12000f, 70000f));
        foreach (var p in placed) Assert.That(World.Distance(at.Value, p.centre), Is.GreaterThan(CastleIsleLand.Reach + p.recipe.LandReach + 200f));
        foreach (var o in others) Assert.That(World.Distance(at.Value, o), Is.GreaterThanOrEqualTo(CastlePlace.Apart));
    }

    [Test]
    public void TheIslandIsRaisedOnTheGroundTheTownWasLaidOn()
    {
        var (_, high, n, step, half, _) = raised.Value;
        Assert.That(step, Is.EqualTo(CastleIsleLand.Step).Within(1e-4f));
        float worst = 0f;
        var where = Vector2.zero;
        for (int j = 0; j < CastleGround.Deep; j++)
            for (int i = 0; i < CastleGround.Wide; i++)
            {
                int x = Mathf.RoundToInt((CastleGround.West + i * CastleGround.Cell + half) / step), z = Mathf.RoundToInt((CastleGround.South + j * CastleGround.Cell + half) / step);
                float own = plan.Value.ground.High(new Vector2(x * step - half, z * step - half)), off = Mathf.Max(own, high[z * n + x]) < 0f ? 0f : Mathf.Abs(high[z * n + x] - own);
                if (off > worst) (worst, where) = (off, new Vector2(x * step - half, z * step - half));
            }
        Assert.That(worst, Is.LessThan(0.02f), $"at {where}, where the town's own is {plan.Value.ground.High(where):F2}");
        for (int k = 0; k < n; k++) Assert.That(Mathf.Max(high[k], high[(n - 1) * n + k]), Is.LessThan(-0.5f), "the island's edge is not under water");
    }

    [Test]
    public void ItsCliffStandsOverTheOceanAndNoRockInTheTown()
    {
        var rock = raised.Value.rock;
        int over = 0, tris = 0;
        foreach (var key in rock.Chunks.At(CliffKey.Coarsest))
        {
            var piece = rock.Piece(key, out _);
            tris += piece.Triangles;
            foreach (var c in piece.rock.corners)
            {
                if (c.at.y > 40f && c.at.x < CastleRock.East) over++;
                var at = new Vector2(c.at.x, c.at.z);
                if (!plan.Value.InTown(at) && !(plan.Value.InHold(at) && at.x > CastleRock.East + 6f)) continue;
                Assert.That(rock.InHole(at.x, at.y), Is.False, $"the ground is gone at {at} in the town");
                Assert.That(c.at.y, Is.LessThan(plan.Value.ground.High(at) - 0.3f), $"rock stands out of the town's ground at {at}");
            }
        }
        TestContext.Out.WriteLine($"{tris} triangles of rock from afar, {over} corners over 40 m");
        Assert.That(over, Is.GreaterThan(2000));
        foreach (var plot in plan.Value.plots) Assert.That(rock.InHole(plot.at.x, plot.at.y), Is.False, $"a hole under the {plot.use} at {plot.at}");
        var far = CastleFar.Rock(plan.Value);
        Assert.That(far.tris.Length / 3, Is.InRange(5000, 120000));
        Assert.That(far.at.Max(p => p.y), Is.GreaterThan(60f));
    }

    [Test]
    public void ItsWoodIsPineAndNoTreeStandsInAStreet()
    {
        var (isle, high, n, step, half, _) = raised.Value;
        var planted = isle.Wood();
        var laid = IslandPlanting.Lay(planted, isle.Ground, high, n, step, half, new List<Vector3>(), true);
        var wood = planted.wild(new List<Vector3>(), null);
        wood.Grown(laid.pieces, laid.Height);
        var trees = laid.pieces.Where(p => p.stem > 0f).ToList();
        TestContext.Out.WriteLine($"{trees.Count} trees, {trees.Count(p => p.kind == IslandPlant.RedPine)} pines, {trees.Count(p => p.kind == IslandPlant.Oak)} oaks");
        Assert.That(trees.Count(p => p.kind == IslandPlant.RedPine), Is.GreaterThan(600));
        Assert.That(trees.Count(p => p.kind == IslandPlant.Oak), Is.GreaterThan(25));
        Assert.That(laid.pieces.Where(p => p.kind == IslandPlant.StormLeft).Any(p => isle.Paved.Kept(p.Local)), Is.False, "the storm's leavings lie on the quay");
        foreach (var t in trees)
            foreach (var w in plan.Value.ways) Assert.That(w.line.Off(t.Local), Is.GreaterThan(w.half * 0.8f), $"a {t.kind} in {w.name} at {t.Local}");
    }

    [Test]
    public void NoGrassGrowsInAStreetOrASquareAndItGrowsInTheWood()
    {
        var bare = CastlePaving.Bare(plan.Value);
        foreach (var w in plan.Value.ways)
            for (float t = 1f; t < w.line.Length; t += 1f)
                if (CastleGround.Near(w.line.At(t)) && plan.Value.ground.High(w.line.At(t)) > 0.4f) Assert.That(bare.Kept(w.line.At(t)), $"grass in {w.name} at {w.line.At(t)}");
        foreach (var s in plan.Value.squares) Assert.That(bare.Kept(s.Middle), $"grass in {s.name}");
        Assert.That(bare.Kept(new Vector2(260f, 260f)), Is.False);
    }

    [Test]
    public void AnAlleyIsPavedAlongItsWholeMiddle()
    {
        var laid = new CastleMason();
        new CastlePaving(plan.Value, laid).Lay();
        var over = new Dictionary<(int, int), List<CastleFace>>();
        foreach (var f in laid.faces.Where(f => (f.seen & CastleSeen.Near) != 0))
        {
            Vector3 lo = Vector3.Min(f.a, Vector3.Min(f.b, f.c)), hi = Vector3.Max(f.a, Vector3.Max(f.b, f.c));
            for (int x = Mathf.FloorToInt(lo.x); x <= hi.x; x++)
                for (int z = Mathf.FloorToInt(lo.z); z <= hi.z; z++)
                {
                    if (!over.TryGetValue((x, z), out var its)) over[(x, z)] = its = new List<CastleFace>();
                    its.Add(f);
                }
        }
        int asked = 0, open = 0;
        foreach (var w in plan.Value.ways.Where(w => w.alley))
            for (float t = 1f; t < w.line.Length - 1f; t += 0.5f)
            {
                var p = w.line.At(t);
                asked++;
                if (!over.TryGetValue((Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y)), out var its) || !its.Any(f => CastleLine.Holds(new[] { new Vector2(f.a.x, f.a.z), new Vector2(f.b.x, f.b.z), new Vector2(f.c.x, f.c.z) }, p))) open++;
            }
        TestContext.Out.WriteLine($"{open} of {asked} places in alleys open, {laid.faces.Count} faces of paving");
        Assert.That(open, Is.LessThan(asked / 200));
    }

    [Test]
    public void ThePiecesHoldEveryFaceOnceAtItsOwnDistances()
    {
        var asked = new int[CastlePieces.Levels];
        var within = new int[256];
        int solid = 0;
        foreach (var f in town.Value.Faces)
        {
            if (f.room > 0) within[f.room] += f.triangle ? 1 : 2;
            for (int k = 0; k < asked.Length; k++)
                if (((int)f.seen >> k & 1) == 1) asked[k] += f.triangle ? 1 : 2;
            if (f.solid && (f.seen & CastleWeight.Solid) != 0) solid += f.triangle ? 1 : 2;
        }
        for (int k = 0; k < asked.Length; k++) Assert.That(pieces.Value.squares.Sum(s => s.Triangles(k)), Is.EqualTo(asked[k]), $"at fineness {k}");
        foreach (var w in pieces.Value.within) Assert.That(pieces.Value.CutRoom(w).Sum(part => part.Sum(s => s.tris.Count / 3)), Is.EqualTo(within[w.room]), $"in room {w.room}");
        Assert.That(pieces.Value.within.Count, Is.EqualTo(plan.Value.rooms.Count));
        Assert.That(pieces.Value.squares.Sum(s => CastlePieces.SolidOf(s).tris.Count / 3), Is.EqualTo(solid));
    }

    [Test]
    public void AFaceIsKeptSmallAndComesBackToTheBit()
    {
        var faces = town.Value.Faces;
        var its = Enumerable.Range(0, faces.Count).Where(k => k % 7 == 0).ToList();
        var kept = new CastleFacesKept(faces, its);
        int k = 0;
        foreach (var f in kept.All())
        {
            var was = faces[its[k++]];
            was.step = f.step;
            if (!f.Equals(was)) Assert.Fail($"face {its[k - 1]} came back another");
        }
        Assert.That(k, Is.EqualTo(its.Count));
        TestContext.Out.WriteLine($"{kept.Bytes / (float)k:0} bytes a face");
        Assert.That(kept.Bytes / k, Is.LessThan(100));
    }

    [Test]
    public void TheWholeTownIsKeptInHalfTheRoomItsFacesTookOneByOne()
    {
        float each = pieces.Value.Kept / (float)town.Value.Faces.Count;
        TestContext.Out.WriteLine($"{pieces.Value.Kept / 1048576f:0} MB, {each:0} bytes a face");
        Assert.That(each, Is.LessThan(50f));
    }

    [Test]
    public void ARoomIsTheSameCutAgainByAnotherWorker()
    {
        foreach (var w in pieces.Value.within)
        {
            var (one, other) = (pieces.Value.CutRoom(w), System.Threading.Tasks.Task.Run(() => pieces.Value.CutRoom(w)).Result);
            for (int part = 0; part < CastlePieces.RoomParts; part++)
            {
                Assert.That(other[part].Select(s => (s.look, s.tone)), Is.EqualTo(one[part].Select(s => (s.look, s.tone))));
                Assert.That(other[part].Zip(one[part], (a, b) => a.at.SequenceEqual(b.at) && a.ways.SequenceEqual(b.ways) && a.uvs.SequenceEqual(b.uvs) && a.tris.SequenceEqual(b.tris)).All(same => same), $"room {w.room}");
            }
        }
    }

    [Test]
    public void TogetherASquaresLooksAreTheSameTrianglesInOneShape()
    {
        var skins = pieces.Value.squares.OrderByDescending(s => s.Triangles(CastlePieces.Near)).First().skins[CastlePieces.Near];
        var one = CastlePieces.Together(skins);
        Assert.That(one.tris.Select(t => (one.at[t], one.ways[t])), Is.EqualTo(skins.SelectMany(s => s.tris.Select(t => (s.at[t], s.ways[t])))));
    }

    [Test]
    public void EveryTriangleIsSeenFromItsOwnSide()
    {
        int wrong = 0, all = 0;
        foreach (var skins in pieces.Value.squares.SelectMany(s => s.skins).Concat(pieces.Value.within.SelectMany(w => pieces.Value.CutRoom(w))))
            foreach (var skin in skins)
                for (int t = 0; t < skin.tris.Count; t += 3)
                {
                    Vector3 a = skin.at[skin.tris[t]], faces = Vector3.Cross(skin.at[skin.tris[t + 1]] - a, skin.at[skin.tris[t + 2]] - a), way = skin.ways[skin.tris[t]] + skin.ways[skin.tris[t + 1]] + skin.ways[skin.tris[t + 2]];
                    all++;
                    if (faces.magnitude > 1e-5f && Vector3.Dot(faces.normalized, way.normalized) < -0.05f) wrong++;
                }
        TestContext.Out.WriteLine($"{wrong} of {all} triangles against their own way");
        Assert.That(wrong, Is.LessThan(all / 500));
    }

    static (int triangles, int draws) From(Vector3 eye)
    {
        int triangles = 0, draws = 0;
        foreach (var s in pieces.Value.squares)
        {
            float away = s.Away(eye);
            foreach (int level in CastlePieces.Shown(away))
            {
                triangles += s.Triangles(level);
                draws += s.skins[level].Count;
            }
        }
        foreach (var w in pieces.Value.within.Where(w => plan.Value.rooms[w.room - 1].Seen(eye)))
            foreach (var (faces, looks) in rooms.Value[w.room])
            {
                triangles += faces;
                draws += looks;
            }
        return (triangles, draws);
    }

    [Test]
    public void ItCostsLessThanTheDearestCityFromAnywhereInIt()
    {
        (int triangles, int draws) dearest = default;
        foreach (var w in plan.Value.ways)
            for (float t = 0f; t < w.line.Length; t += 12f)
            {
                Vector2 at = w.line.At(t);
                var here = From(new Vector3(at.x, plan.Value.ground.High(at) + 1.7f, at.y));
                dearest = (Mathf.Max(dearest.triangles, here.triangles), Mathf.Max(dearest.draws, here.draws));
            }
        foreach (var r in plan.Value.rooms)
        {
            var here = From((r.low + r.high) * 0.5f);
            dearest = (Mathf.Max(dearest.triangles, here.triangles), Mathf.Max(dearest.draws, here.draws));
        }
        TestContext.Out.WriteLine($"dearest {dearest.triangles} triangles, {dearest.draws} draws, all round");
        Assert.That(dearest.triangles, Is.LessThan(858000));
        Assert.That(dearest.draws, Is.LessThan(2200));
        var far = CastleFar.Of(town.Value.Faces);
        Assert.That(far.tris.Length / 3, Is.LessThan(60000));
        Assert.That(far.highest, Is.GreaterThan(150f));
    }

    [Test]
    public void ItsColoursStayItsOwnAndItsStuffsAreTheKits()
    {
        var looks = pieces.Value.looks;
        foreach (CastleStuff stuff in Enum.GetValues(typeof(CastleStuff)))
        {
            string look = CastleLooks.Of(stuff);
            if (look == CastleLooks.Plain || CastleLooks.AtEveryDistance(look)) continue;
            Assert.That(KitGrain.StuffOf(look), Is.Not.Null, $"{stuff} is drawn as {look}, which has no painting");
        }
        double off = 0, weight = 0;
        foreach (var f in town.Value.Faces.Where(f => f.room == 0))
        {
            var c = CastleLooks.Worn(f);
            var p = looks.Colours[looks.InPalette(c)];
            double much = Vector3.Cross(f.b - f.a, f.c - f.a).magnitude;
            off += much * (Math.Abs(p.r - c.r) + Math.Abs(p.g - c.g) + Math.Abs(p.b - c.b)) / 3.0;
            weight += much;
        }
        TestContext.Out.WriteLine($"{looks.Colours.Count} colours, {off / weight:F2} of 255 off");
        Assert.That(off / weight, Is.LessThan(5.0));
    }

    [Test]
    public void ARoomIsBrightAtItsWindowsByDayDarkInItsCornersAndLitByItsCandlesAtNight()
    {
        foreach (string name in new[] { "the nursery", "the kitchen" })
        {
            var faces = town.Value.Faces;
            var room = plan.Value.rooms.Single(r => r.name == name);
            var box = CastleRoomLight.Lay(room, faces);
            var pane = room.panes[0].at;
            var middle = (room.low + room.high) * 0.5f;
            var toward = new Vector3(middle.x - pane.x, 0f, middle.z - pane.z).normalized;
            float near = box.At(pane + toward * 1.6f).sky, far = box.At(middle + toward * 4f).sky;
            TestContext.Out.WriteLine($"{name}: {near:F3} of the sky by the window, {far:F4} deep in the room, {box.Count} cells");
            Assert.That(near, Is.GreaterThan(far * 4f));
            Assert.That(room.flames.Count(f => !f.allDay), Is.GreaterThan(0));
            Assert.That(LaidLight.Bright(box.At(middle).Lamps), Is.GreaterThan(0.02f));
        }
    }

    static readonly Lazy<CastleLightKept> light = new(() =>
    {
        var at = new DirectoryInfo(AppContext.BaseDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        return CastleLightKept.Read(File.ReadAllBytes(Path.Combine(at.FullName, "unity", "Assets", "Resources", CastleLightKept.Folder, CastleLightKept.File + ".bytes")));
    });

    static CastleRoom Built(string name) => town.Value.Faces.Count > 0 ? plan.Value.rooms.First(r => r.name == name) : null;

    const string LayAnew = "lay it anew: dotnet run --project core/Experiments/E1824 -c Release -- light unity/Assets/Resources/CastleLight";

    [Test]
    public void TheLightKeptForItsRoomsWasLaidFromTheRoomsAsTheyAreBuilt()
    {
        var faces = town.Value.Faces;
        var laid = plan.Value.rooms.Where(r => r.laid).ToList();
        Assert.That(light.Value.Fits(plan.Value.rooms), LayAnew);
        Assert.That(light.Value.Count, Is.EqualTo(laid.Count));
        foreach (var r in laid) Assert.That(CastleLightKept.Off(light.Value.Of(r).mark, CastleLightKept.Mark(r, CastleRoomLight.LitBy(r, faces))), Is.LessThan(CastleLightKept.SameMark), $"{r.name}: {LayAnew}");
    }

    [Test]
    public void AChangedRoomIsFoundByItsMark()
    {
        var room = Built("the smithy");
        var its = CastleRoomLight.LitBy(room, town.Value.Faces);
        var mark = CastleLightKept.Mark(room, its);
        var one = its[its.Count / 2];
        (one.a.x, one.b.x, one.c.x, one.d.x) = (one.a.x + 0.3f, one.b.x + 0.3f, one.c.x + 0.3f, one.d.x + 0.3f);
        its[its.Count / 2] = one;
        Assert.That(CastleLightKept.Off(mark, CastleLightKept.Mark(room, its)), Is.GreaterThan(CastleLightKept.SameMark));
    }

    [Test]
    public void TheLightKeptIsWhatIsLaidAnew()
    {
        var room = Built("the smithy");
        var kept = light.Value.Of(room).Box();
        var anew = CastleRoomLight.Lay(room, town.Value.Faces);
        Assert.That((kept.across, kept.up, kept.deep), Is.EqualTo((anew.across, anew.up, anew.deep)), LayAnew);
        Assert.That(kept.Indoors, Is.EqualTo(anew.Indoors), LayAnew);
        foreach (var groups in new float[][] { new[] { 1f, 1f, 0f }, new[] { 1f, 1f, 1f } })
        {
            kept.Sum(groups);
            anew.Sum(groups);
            double off = 0;
            for (int i = 0; i < kept.Count; i++) off += Math.Abs(kept.light[i].r - anew.light[i].r) + Math.Abs(kept.light[i].a - anew.light[i].a);
            Assert.That(off / kept.Count, Is.LessThan(3.0), LayAnew);
        }
    }

    [Test]
    public void NoWallOfTheGreatHallIsBlackByDayNorHasItsShadowAnEdge()
    {
        var room = Built("the great hall");
        var box = light.Value.Of(room).Box();
        Vector3 At(float x, float y, float z) => new(room.frame.origin.x + room.frame.across.x * x + room.frame.ahead.x * z, room.frame.origin.y + y, room.frame.origin.z + room.frame.across.y * x + room.frame.ahead.y * z);
        float ByDay(Vector3 p)
        {
            var c = box.At(p);
            return (c.firstGroup == CastleRoomLight.AllDay ? LaidLight.Bright(c.first) : 0f) + (c.secondGroup == CastleRoomLight.AllDay ? LaidLight.Bright(c.second) : 0f);
        }
        var wall = new List<float>();
        float steepest = 1f;
        for (float y = 2.9f; y < 7f; y += 0.5f)
            for (float z = 0.5f; z < room.size.z - 0.4f; z += 0.5f)
            {
                float here = ByDay(At(room.size.x - 0.3f, y, z)), next = ByDay(At(room.size.x - 0.3f, y, z + 0.5f));
                wall.Add(here);
                steepest = Mathf.Max(steepest, Mathf.Max(here / next, next / here));
            }
        wall.Sort();
        TestContext.Out.WriteLine($"the wall behind the lord's table by day: darkest {wall[0]:F3}, middle {wall[wall.Count / 2]:F3}, steepest step in half a metre {steepest:F2}");
        Assert.That(wall[0], Is.GreaterThan(wall[wall.Count / 2] * 0.25f));
        Assert.That(steepest, Is.LessThan(2.5f));
    }

    [Test]
    public void NothingIsHandedInWithoutTheSwitch()
    {
        Assert.That(CastleSwitch.On, Is.False);
        Assert.That(new IslandWorld().Beside<CastleHanded>(), Is.Null);
        Assert.That(CastleHanded.Current, Is.Null);
    }

    [Test]
    public void TheIslandsPlanHoldsItWithItsRock()
    {
        var world = new IslandWorld();
        var castles = new CastleHanded(world, () => plan.Value);
        try
        {
            castles.HandIn();
            var isle = castles.Of(1);
            var near = new List<IslandPlan>();
            world.NearInWorld(1, isle.centre, 500f, near);
            var held = near.Single(p => ReferenceEquals(p.made, isle.Ground));
            Assert.That(RockHanded.Of(held), Is.Not.Null);
            Assert.That(held.half, Is.EqualTo(CastleIsleLand.Half));
        }
        finally
        {
            RockHanded.Beside(null);
        }
    }

    [Test]
    public void ALanternsGlassIsOnlyGlassByDayAndComesUpAtDusk()
    {
        Assert.That(CastleLooks.Burns(-1f, true, 0.02f), Is.Zero);
        Assert.That(CastleLooks.Burns(-1f, false, 0.02f), Is.EqualTo(1f));
        float burns = 0f;
        for (int k = 0; k < 100; k++) burns = CastleLooks.Burns(burns, false, 0.02f);
        Assert.That(burns, Is.InRange(0.2f, 0.5f), "not in one picture");
        for (int k = 0; k < 400; k++) burns = CastleLooks.Burns(burns, false, 0.02f);
        Assert.That(burns, Is.EqualTo(1f));
        for (int k = 0; k < 400; k++) burns = CastleLooks.Burns(burns, true, 0.02f);
        Assert.That(burns, Is.Zero);
    }
}
