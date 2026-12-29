using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The castle island as the game takes it (#1823, -castle-isle): off, nothing of it stands; on, one stands in every world, on free water; its ground is the island's own; every stuff has a look of the material library and few materials serve them all; every firm thing becomes a box or a wedge just where the island's walker meets it; its plants come in the leaf shader's own numbers, near ones all round and far ones only ahead.
public class CastleShownTests
{
    static CastleIsle isle => CastleIslesHanded.Whole;

    [Test]
    public void OffNothingStandsAndNothingIsAsked()
    {
        Assert.IsFalse(CastleSwitch.On);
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
    public void EveryStuffWearsAKeptLookAndFewMaterialsServeThemAll()
    {
        foreach (CastleStuff s in System.Enum.GetValues(typeof(CastleStuff)))
            if (!CastleWear.Wet(s)) Assert.DoesNotThrow(() => CastleWear.LookOf(s), s.ToString());
        var pieces = new CastlePieces(isle);
        int wears = pieces.pieces.Select(p => p.wear).Distinct().Count();
        TestContext.Out?.WriteLine($"{pieces.pieces.Count} pieces in {wears} looks");
        Assert.Less(wears, 90);
        Assert.Less(pieces.pieces.Count, 420);
        Assert.AreEqual(isle.built.Sum(b => b.shape.tris.Count), pieces.pieces.Sum(p => p.tris.Count), "nothing lost");
        Assert.AreEqual(isle.waters.Sum(b => b.shape.tris.Count), pieces.waters.Sum(p => p.tris.Count));
        Assert.IsTrue(pieces.pieces.Any(p => p.solid));
        var box = pieces.pieces.First(p => p.name == "castle");
        foreach (var at in box.at) Assert.IsTrue(at.x >= box.low.x && at.x <= box.high.x && at.y >= box.low.y && at.y <= box.high.y);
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
    public void PlantsComeInTheLeafShadersNumbersAndOnlyWhatIsSeenIsDrawn()
    {
        var stands = new CastleStands(isle.woods);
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
    public void APlantStandsTurnedAsTheIslandTurnsIt()
    {
        var s = isle.woods.all.First(t => t.tree == CastleTree.BlackPine && t.when != CastleWoods.Before);
        var m = CastleStands.Placed(s);
        var p = m.MultiplyPoint3x4(new Vector3(1f, 2f, 0f));
        Assert.AreEqual(s.at.x + s.size * Mathf.Cos(s.turn), p.x, 0.001f);
        Assert.AreEqual(s.at.y + s.size * 2f, p.y, 0.001f);
        Assert.AreEqual(s.at.z + s.size * Mathf.Sin(s.turn), p.z, 0.001f);
    }
}
