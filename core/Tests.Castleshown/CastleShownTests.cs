using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The castle island as the game takes it (#1823, -castle-isle): off, nothing of it stands; on, one stands in every world, on free water; its ground is the island's own; every built shape comes whole and nothing wild grows on what people trod them all; every firm thing becomes a box or a wedge just where the island's walker meets it; its plants come in the leaf shader's own numbers, near ones all round and far ones only ahead.
public class CastleShownTests
{
    static CastleIsle isle => CastleIslesHanded.Whole;

    [Test]
    public void OffNothingStandsAndNothingIsAsked()
    {
        Assert.IsFalse(CastleIsleSwitch.On);
        Assert.IsNull(CastleIslesHanded.Current);
        Assert.IsFalse(KindsApart.Asked.HasFlag(NewKinds.Castle));
        Assert.IsEmpty(new IslandWorld().Spires(1));
    }

    [Test]
    public void OneStandsInEveryWorldOnFreeWaterAndTheSameEachTime()
    {
        for (int world = 1; world <= 3; world++)
        {
            var at = new CastleIslesHanded(new IslandWorld()).Of(world);
            Assert.IsNotNull(at, $"world {world}");
            Assert.AreEqual(at.place.centre, new CastleIslesHanded(new IslandWorld()).Of(world).place.centre);
            float home = World.Distance(at.place.centre, World.HomeCentre);
            Assert.That(home, Is.InRange(20000f, 110000f), $"world {world}");
            foreach (var p in IslandLayout.All(world, new IslandWorld().HandMade(world))) Assert.Greater(World.Distance(p.centre, at.place.centre) - p.recipe.LandReach, CastleIslesHanded.Reach, $"world {world}");
        }
    }

    [Test]
    public void HandedInItIsAnIslandOfTheWorldWithItsOwnGround()
    {
        var world = new IslandWorld();
        var handed = new CastleIslesHanded(world);
        world.StandBeside(handed);
        var plan = world.Spires(3).Single();
        var stands = handed.Of(3);
        Assert.AreEqual(stands.place.centre, plan.centre);
        Assert.AreSame(stands, handed.Under(plan.made));
        foreach (var p in new[] { new Vector2(0f, 100f), new Vector2(-150f, 0f), new Vector2(64f, -36f), new Vector2(-41f, 60f), new Vector2(-100f, -260f) })
            Assert.AreEqual(isle.land.Height(p), plan.made.Shape(p, out _, out _, out _), 0.5f, $"the ground at {p}");
        Assert.AreEqual(CastleIslePlan.CourtHigh, plan.made.Shape(new Vector2(40f, -60f), out _, out _, out _), 0.4f);
        var far = CastleIslesHanded.FarOf(isle.far);
        Assert.AreEqual(far.at.Length, far.ways.Length);
        Assert.Less(far.tris.Length / 3, 2000);
        var wooded = CastleFarWoods.With(far, isle.woods);
        TestContext.Out?.WriteLine($"{wooded.tris.Length / 3} far triangles; {isle.woods.all.Count(s => s.tree == CastleIsleTree.Bamboo)} bamboo");
        Assert.AreEqual(wooded.at.Length, wooded.ways.Length);
        Assert.Less(wooded.tris.Length / 3, 60000);
        Vector3 a = wooded.at[wooded.tris[^6]], b = wooded.at[wooded.tris[^5]], c = wooded.at[wooded.tris[^4]];
        Assert.Greater(Vector3.Cross(b - a, c - a).y, 0f, "a crown's upper faces look up");
    }

    [Test]
    public void AskedWhetherAnotherIslandIsItTheIslandIsNotMadeForIt()
    {
        var handed = new CastleIslesHanded(new IslandWorld());
        var isle = handed.Of(3);
        bool Made() => ((Lazy<MadeGround>)typeof(CastleIslesHanded.Isle).GetField("ground", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(isle)).IsValueCreated;
        Assert.IsNull(handed.Under(new MadeGround(CastleIsleGround.Shape(CastleIslesHanded.Whole), CastleIsleRock.Half, CastleIsleGround.Step)));
        Assert.IsFalse(Made());
        Assert.AreSame(isle, handed.Under(isle.Ground));
    }

    [Test]
    public void TheShipBeginsBeforeTheSeaGateInDeepWaterAndLooksThroughItToTheShrine()
    {
        var from = new Vector2(CastleStandsIn.BeforeTheGate.x, CastleStandsIn.BeforeTheGate.z);
        var ahead = new Vector2(Mathf.Sin(CastleStandsIn.ToTheGate * Mathf.Deg2Rad), Mathf.Cos(CastleStandsIn.ToTheGate * Mathf.Deg2Rad));
        Vector2 Off(Vector2 to) => to - from - ahead * Vector2.Dot(to - from, ahead);
        Assert.Less(Off(CastleIslePlan.SeaGate).magnitude, 2.5f);
        Assert.Less(Off(isle.land.plan.Of("the shrine").at).magnitude, 8f);
        Assert.Less(isle.land.Height(from), -5f);
    }

    [Test]
    public void EveryBuiltShapeIsDrawnWholeWithItsStuffAndHowOpenItIs()
    {
        var pieces = new CastleIslePieces(isle);
        TestContext.Out?.WriteLine($"{pieces.pieces.Count} pieces");
        Assert.Less(pieces.pieces.Count, 120);
        Assert.AreEqual(isle.built.Sum(b => b.shape.tris.Count), pieces.pieces.Sum(p => p.tris.Count), "nothing lost");
        Assert.AreEqual(isle.waters.Sum(b => b.shape.tris.Count), pieces.waters.Sum(p => p.tris.Count));
        Assert.IsTrue(pieces.pieces.Any(p => p.solid));
        foreach (var p in pieces.pieces)
        {
            Assert.AreEqual(p.at.Count, p.laid.Count);
            Assert.AreEqual(p.at.Count, p.colour.Count);
            Assert.IsTrue(p.laid.TrueForAll(l => System.Enum.IsDefined(typeof(CastleIsleStuff), (int)l.z)), p.name);
        }
        var box = pieces.pieces.First(p => p.name == "castle");
        foreach (var at in box.at) Assert.IsTrue(at.x >= box.low.x && at.x <= box.high.x && at.y >= box.low.y && at.y <= box.high.y);
        Assert.IsTrue(pieces.pieces.First(p => p.name == "rooms").colour.Exists(c => c.a < 0.5f), "the rooms lie in shade");
    }

    [Test]
    public void NothingWildGrowsOrBreaksOnTheWaysThePlacesTheFieldsOrTheWaters()
    {
        var stood = new CastleIslesHanded(new IslandWorld()).Of(1).Stood();
        var plan = isle.land.plan;
        foreach (var w in plan.ways)
            for (int k = 0; k < w.at.Length; k += 5) Assert.IsTrue(stood.bare.Kept(w.at[k]), $"{w.name} at {k}");
        foreach (string name in new[] { "the shrine", "the temple", "the landing" }) Assert.IsTrue(stood.bare.Kept(plan.Of(name).at), name);
        Assert.IsTrue(stood.bare.Kept(CastlePond.At));
        Assert.IsTrue(stood.bare.Kept((CastleIslePlan.CourtMin + CastleIslePlan.CourtMax) * 0.5f));
        foreach (var (at, _) in isle.land.fields.planted) Assert.IsTrue(stood.bare.Kept(new Vector2(at.x, at.z)));
        Assert.IsFalse(stood.bare.Kept(new Vector2(60f, 160f)), "the mountain's wood is left");
        var rounds = stood.spared();
        TestContext.Out?.WriteLine($"{rounds.Count} rounds no cliff breaks in");
        foreach (var w in plan.ways)
            for (int k = 0; k < w.at.Length; k += 5) Assert.IsTrue(rounds.Exists(r => (new Vector2(r.x, r.z) - w.at[k]).magnitude < r.whole), $"{w.name} at {k}");
    }

    [Test]
    public void TheTroddenGroundLiesOnTheIslandsOwnAndCoversEveryWay()
    {
        var treads = new CastleTreads(isle, new CastleSpared(isle));
        TestContext.Out?.WriteLine($"{treads.pieces.Count} pieces of trodden ground, {treads.pieces.Sum(p => p.tris.Count) / 3000} thousand triangles");
        Assert.Less(treads.pieces.Sum(p => p.tris.Count) / 3, 160000);
        foreach (var p in treads.pieces.Where(p => !p.held))
            for (int k = 0; k < p.at.Count; k += 50)
            {
                var at = new Vector2(p.at[k].x, p.at[k].z);
                if (isle.land.waters.OffCrossing(at) > 10f) Assert.AreEqual(isle.land.Height(at) + CastleTreads.Over, p.at[k].y, 0.001f);
            }
        var first = treads.pieces[0];
        for (int k = 0; k < 300; k += 3)
        {
            Vector3 a = first.at[first.tris[k]], b = first.at[first.tris[k + 1]], c = first.at[first.tris[k + 2]];
            Assert.Greater(Vector3.Cross(b - a, c - a).y, 0f, "its faces look up");
        }
        foreach (var w in isle.land.plan.ways)
            for (int k = 3; k < w.at.Length; k += 11)
                Assert.IsTrue(treads.pieces.Exists(p => p.at.Exists(v => (new Vector2(v.x, v.z) - w.at[k]).sqrMagnitude < 1.2f)) || isle.land.fields.Holds(w.at[k], 1f) || isle.Crossed(w.at[k]), $"{w.name} at {k}");
    }

    [Test]
    public void EveryFirmThingStandsWhereTheWalkerMeetsIt()
    {
        var solids = isle.Solids().ToArray();
        var firm = CastleFirm.All(solids);
        Assert.AreEqual(solids.Length, firm.Count);
        for (int k = 0; k < firm.Count; k++)
        {
            var (s, f) = (solids[k], firm[k]);
            Assert.IsTrue(f.size.x > 0f && f.size.y > 0f && f.size.z > 0f);
            var turn = Quaternion.Euler(0f, f.yaw, 0f);
            foreach (float u in new[] { -0.45f, 0f, 0.45f })
            {
                var at = f.middle + turn * new Vector3(u * f.size.x, 0f, 0f);
                Assert.IsTrue(s.Over(at.x, at.z, 0.01f, out float top), $"solid {k} at {at}");
                float drawn = f.slopes ? f.middle.y + Mathf.Lerp(f.Corners()[4].y, f.Corners()[5].y, u + 0.5f) : f.middle.y + f.size.y * 0.5f;
                Assert.AreEqual(top, drawn, 0.02f, $"the top of solid {k}");
            }
        }
        Assert.IsTrue(firm.Any(f => f.slopes));
    }

    [Test]
    public void AWedgesFacesAllLookOutward()
    {
        var f = CastleFirm.All(isle.Solids()).First(x => x.slopes);
        var at = f.Corners();
        var middle = at.Aggregate(Vector3.zero, (a, b) => a + b) * (1f / 8f);
        for (int t = 0; t < CastleFirm.Faces.Length; t += 3)
        {
            Vector3 a = at[CastleFirm.Faces[t]], b = at[CastleFirm.Faces[t + 1]], c = at[CastleFirm.Faces[t + 2]];
            Assert.Greater(Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) * (1f / 3f) - middle), 0f, $"face {t / 3}");
        }
    }

    [Test]
    public void TurningTheHeadOnTheCastleIslandLeavesNothingToSweepUp()
    {
        var stands = new CastleStands(isle.woods, isle.lamps.ConvertAll(l => l.at));
        var eye = new Vector3(-81f, 12f, -91f);
        stands.Pick(eye, Vector3.forward, 50f, 1f);
        var near = stands.kinds.SelectMany(k => k.levels.SelectMany((l, n) => l.places.Select(m => (k, n, m)))).ToList();
        long was = System.GC.GetAllocatedBytesForCurrentThread();
        stands.Pick(eye, Vector3.forward, 50f, 1f);
        Assert.Less(System.GC.GetAllocatedBytesForCurrentThread() - was, 2000);
        foreach (var (k, n, m) in near)
        {
            float size = k.sizes[k.stands.IndexOf(m)];
            float far = new Vector3(m.m03 - eye.x, m.m13 + k.high * size * 0.5f - eye.y, m.m23 - eye.z).magnitude / size;
            Assert.IsTrue(far < k.levels[n].upto && (n == 0 || far >= k.levels[n - 1].upto), $"{k.tree} at {far}");
        }
    }

    [Test]
    public void PlantsComeInTheLeafShadersNumbersAndOnlyWhatIsSeenIsDrawn()
    {
        var stands = new CastleStands(isle.woods, isle.lamps.ConvertAll(l => l.at));
        foreach (var kind in stands.kinds)
            foreach (var l in kind.levels)
                for (int k = 0; k < l.cut.Length; k++)
                {
                    float u = l.cut[k].x - Mathf.Floor(l.cut[k].x), v = l.cut[k].y - Mathf.Floor(l.cut[k].y);
                    Assert.AreEqual(l.plant.on[k].x, u, 0.0005f);
                    Assert.AreEqual(l.plant.on[k].y, v, 0.0005f);
                    Assert.That(Mathf.Floor(l.cut[k].x), Is.InRange(0f, CastleStands.CutSteps));
                }
        var eye = new Vector3(-81f, 12f, -91f);
        stands.Pick(eye, Vector3.forward, 50f, 1f);
        Assert.IsFalse(stands.Stale(eye + Vector3.right, Vector3.forward));
        Assert.IsTrue(stands.Stale(eye + Vector3.right * 2f, Vector3.forward));
        int drawn = 0, behind = 0;
        float triangles = 0f;
        foreach (var kind in stands.kinds)
            for (int l = 0; l < kind.levels.Length; l++)
                foreach (var m in kind.levels[l].places)
                {
                    drawn++;
                    triangles += kind.levels[l].plant.Triangles;
                    if (m.m23 < eye.z - 60f) behind++;
                    Assert.AreEqual(0f, m.m30);
                    Assert.AreEqual(0f, m.m31);
                }
        TestContext.Out?.WriteLine($"{drawn} plants, {triangles / 1000f:0} thousand triangles");
        Assert.Greater(drawn, 800);
        Assert.AreEqual(0, behind, "nothing far behind the eye");
        Assert.Less(triangles, 330000f);
    }

    [Test]
    public void APlantByALanternTakesItsLightAndBlossomAloneIsPetal()
    {
        var lamps = isle.lamps.ConvertAll(l => l.at);
        Assert.LessOrEqual(lamps.Count, CastleStands.LampsMost);
        var stands = new CastleStands(isle.woods, lamps);
        int lit = stands.kinds.Sum(k => k.stands.Count(m => m.m32 > 0f)), all = stands.kinds.Sum(k => k.stands.Count);
        Assert.That(lit, Is.InRange(100, all - 100));
        var near = CastleStands.Lamplit(Matrix4x4.identity, new[] { new Vector3(9f, 0f, 0f), new Vector3(30f, 0f, 0f), new Vector3(2f, 0f, 0f) }, Vector3.zero);
        Assert.AreEqual((3f, 1f), (near.m32, near.m33));
        foreach (var kind in stands.kinds)
            Assert.AreEqual(kind.tree is CastleIsleTree.Cherry or CastleIsleTree.CherryTall or CastleIsleTree.OldCherry or CastleIsleTree.WildCherry, kind.levels[0].cut.Any(c => c.z > 0f), $"{kind.tree}");
    }

    [Test]
    public void EveryClothIsSeenFromBothSides()
    {
        int banners = 0;
        foreach (var piece in new CastleIslePieces(isle).pieces)
            foreach (var cloth in Enumerable.Range(0, piece.tris.Count / 3).Where(t => (int)piece.laid[piece.tris[t * 3]].z == (int)CastleIsleStuff.Cloth && piece.name == "court" && piece.at[piece.tris[t * 3]].y > CastleIslePlan.CourtHigh + 0.8f).GroupBy(t => Mathf.RoundToInt(piece.at[piece.tris[t * 3]].x * 2f)))
            {
                var ways = cloth.Select(t => piece.up[piece.tris[t * 3]]).Where(u => Mathf.Abs(u.x) > 0.8f).ToArray();
                if (ways.Length == 0) continue;
                banners++;
                Assert.IsTrue(ways.Any(u => u.x > 0f) && ways.Any(u => u.x < 0f), $"cloth of {piece.name} at {piece.at[piece.tris[cloth.First() * 3]]}");
            }
        Assert.Greater(banners, 2);
    }

    [Test]
    public void NoLooseRockOfTheGamesReachesIntoAWay()
    {
        var world = new IslandWorld();
        world.StandBeside(new CastleIslesHanded(world));
        var plan = world.Spires(1).Single();
        int n = IslandPlan.PointsOf(CastleIsleRock.Half, CastleIsleGround.Step, out float step);
        var heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, heights.Length, k => heights[k] = plan.made.Shape(new Vector2(k % n * step - CastleIsleRock.Half, k / n * step - CastleIsleRock.Half), out _, out _, out _));
        var rocks = IslandRocks.Build(world.Options, plan, heights, n, step, new List<Vector2>(), Vector2.up);
        var wrong = new List<string>();
        for (int k = 0; k < rocks.verts.Length; k++)
        {
            var p = new Vector2(rocks.verts[k].x, rocks.verts[k].z);
            foreach (var w in isle.land.plan.ways)
                if (w.Off(p, out float at) is var off && off < w.half && rocks.verts[k].y > w.HighAt(at) - 0.05f) wrong.Add($"{w.name} at {at:0}: a rock's corner {off:0.0} m from its middle, {rocks.verts[k].y - w.HighAt(at):0.0} over it");
        }
        TestContext.Out?.WriteLine($"{rocks.rocks.Count} rocks");
        Assert.IsEmpty(wrong, $"{wrong.Count}\n" + string.Join("\n", wrong.Take(12)));
    }

    [Test]
    public void EverythingFirmIsJoinedIntoAFewShapesWithNothingLost()
    {
        var firm = CastleFirm.All(isle.Solids());
        var laid = new CastleFirmLaid(firm);
        TestContext.Out?.WriteLine($"{firm.Count} firm things in {laid.cells.Count} shapes of {laid.cells.Sum(c => c.tris.Count) / 3} triangles");
        Assert.AreEqual(firm.Count, laid.cells.Sum(c => c.things));
        Assert.AreEqual(firm.Count * CastleFirm.Faces.Length, laid.cells.Sum(c => c.tris.Count));
        Assert.Less(laid.cells.Count, 250);
        foreach (var cell in laid.cells)
        {
            Assert.Less(cell.at.Count, 65000);
            for (int k = 0; k < cell.at.Count; k += 8)
            {
                var middle = Enumerable.Range(k, 8).Aggregate(Vector3.zero, (sum, i) => sum + cell.at[i]) * (1f / 8f);
                for (int t = k / 8 * CastleFirm.Faces.Length; t < (k / 8 + 1) * CastleFirm.Faces.Length; t += 3)
                {
                    Vector3 a = cell.at[cell.tris[t]], b = cell.at[cell.tris[t + 1]], c = cell.at[cell.tris[t + 2]];
                    Assert.GreaterOrEqual(Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) * (1f / 3f) - middle), -1e-5f, "a face looks inward");
                }
            }
        }
    }

    [Test]
    public void APlantStandsTurnedAsTheIslandTurnsIt()
    {
        var s = isle.woods.all.First(t => t.tree == CastleIsleTree.BlackPine && t.when != CastleIsleWoods.Before);
        var m = CastleStands.Placed(s);
        var p = m.MultiplyPoint3x4(new Vector3(1f, 2f, 0f));
        Assert.AreEqual(s.at.x + s.size * Mathf.Cos(s.turn), p.x, 0.001f);
        Assert.AreEqual(s.at.y + s.size * 2f, p.y, 0.001f);
        Assert.AreEqual(s.at.z + s.size * Mathf.Sin(s.turn), p.z, 0.001f);
    }
}
