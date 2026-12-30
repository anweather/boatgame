// An island's making off the main thread in the core (R47): the raising steps' made halves run in order on a plan and give its grid, palms, rocks and plants, the same every run; and the plain rules beside them (which cliff level a chunk shows, which side of the palms' lines a square lies, the plants' kinds and slots, the path stones cut into squares, the flax's stands, the torches and moulds).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RaisingMadeTests
{
    static RaisedIsland Made(IslandPlan plan)
    {
        var b = new RaisedIsland(plan, 1);
        foreach (var s in RaisingStep.ByMake) s.Make(b);
        return b;
    }

    [Test]
    public void TheStepsAreFoundAndMadeInOrder()
    {
        var names = RaisingStep.ByMake.Select(s => s.GetType().Name).ToList();
        Assert.That(names, Is.SupersetOf(new[] { nameof(CliffsStep), nameof(GroundStep), nameof(PalmsStep), nameof(RocksStep), nameof(PlantsStep), nameof(PathStonesStep), nameof(GroundLookStep) }));
        var orders = RaisingStep.ByMake.Select(s => s.MakeOrder).ToList();
        Assert.That(orders, Is.Ordered);
        Assert.That(names.IndexOf(nameof(CliffsStep)), Is.LessThan(names.IndexOf(nameof(GroundStep))), "the cliffs before the ground, whose grid leaves out their hole");
        Assert.That(names.IndexOf(nameof(PalmsStep)), Is.LessThan(names.IndexOf(nameof(PlantsStep))), "the palms before the plants, which stand clear of them");
        Assert.That(RaisingStep.ByRaise.Select(s => s.RaiseOrder).ToList(), Is.Ordered);
        Assert.That(RaisingStep.DrawRounds, Is.Ordered.And.Unique);
    }

    [Test]
    public void TheWreckIslandIsMadeTheSameEveryRun()
    {
        var plan = IslandPlan.Wreck(1);
        var a = Made(plan);
        var b = Made(plan);
        int n = a.n;
        Assert.That(n, Is.GreaterThan(8));
        Assert.That(a.heights.Length, Is.EqualTo(n * n));
        Assert.That(a.verts[n * (n / 2) + n / 2].y, Is.EqualTo(a.heights[n * (n / 2) + n / 2]));
        Assert.That(a.heights, Is.EqualTo(b.heights));
        Assert.That(a.colorBytes.Length, Is.EqualTo(n * n));
        var ground = a.Of<GroundStep.Made>();
        Assert.That(ground.tris.Length % 3, Is.EqualTo(0));
        int m = (n - 1) / 4 + 1;
        Assert.That(ground.farVerts.Length, Is.EqualTo(m * m), "the far grid every fourth point");
        Assert.That(ground.farVerts[m + 1], Is.EqualTo(a.verts[4 * n + 4]));
        Assert.That(a.Of<PalmsStep.Made>().palms.Count, Is.EqualTo(b.Of<PalmsStep.Made>().palms.Count));
        Assert.That(a.standing.Count, Is.EqualTo(b.standing.Count));
        Assert.That(a.Of<RocksStep.Made>().rocks, Is.Not.Null);
        Assert.That(a.layers, Is.Not.Null);
        TestContext.Out?.WriteLine($"the wreck island: {n}x{n} points, {ground.tris.Length / 3} triangles, {a.Of<PalmsStep.Made>().palms.Count} palms, {a.standing.Count} standing");
    }

    [Test]
    public void ACliffChunkShowsFinerNearTheEyeAndLetsGoFurther()
    {
        Assert.That(CliffRockStep.Wanted(10f, ForestRock.Mid), Is.EqualTo(ForestRock.Fine));
        Assert.That(CliffRockStep.Wanted(CliffRockStep.FineReach + 1f, ForestRock.Mid), Is.EqualTo(ForestRock.Near));
        Assert.That(CliffRockStep.Wanted(CliffRockStep.FineReach + 1f, ForestRock.Fine), Is.EqualTo(ForestRock.Fine), "kept fine until FineLetGo");
        Assert.That(CliffRockStep.Wanted(CliffRockStep.FineLetGo + 1f, ForestRock.Fine), Is.EqualTo(ForestRock.Near));
        Assert.That(CliffRockStep.Wanted(CliffRockStep.NearReach + 1f, ForestRock.Mid), Is.EqualTo(ForestRock.Mid));
        Assert.That(CliffRockStep.Wanted(CliffRockStep.NearReach + 1f, ForestRock.Near), Is.EqualTo(ForestRock.Near));
        Assert.That(CliffRockStep.Wanted(CliffRockStep.NearLetGo + 1f, ForestRock.Near), Is.EqualTo(ForestRock.Mid));
    }

    [Test]
    public void ASquareOfPalmsLiesOnOneSideOfEachLevelsLine()
    {
        Assert.That(PalmStand.Side(1f, PalmStand.ShadowReach - 1f), Is.EqualTo(0), "all within the shadows' reach");
        Assert.That(PalmStand.Side(PalmStand.ShadowReach - 1f, PalmStand.ShadowReach + 1f), Is.EqualTo(-1), "across the line");
        Assert.That(PalmStand.Side(TreeLevels.PalmPlainTo + 1f, TreeLevels.PalmPlainTo + 50f), Is.EqualTo(7), "past every line");
        Assert.That(PalmStand.Shades(PalmStand.ShadowReach - 0.1f) && !PalmStand.Shades(PalmStand.ShadowReach));
    }

    [Test]
    public void ThePlantsKindsAndSlots()
    {
        Assert.That(PlantStand.Of(InlandPlants.Kind.Bush), Is.EqualTo(PlantStand.Kind.Bush));
        Assert.That(PlantStand.Of(InlandPlants.Kind.Thicket), Is.EqualTo(PlantStand.Kind.Thicket));
        Assert.That(PlantStand.Small(PlantStand.Kind.Vine) && !PlantStand.Small(PlantStand.Kind.Screwpine));
        Assert.That(PlantStand.Shadowless(PlantStand.Kind.Bush) && !PlantStand.Shadowless(PlantStand.Kind.FallenPalm));
        Assert.That(PlantStand.Flora(PlantStand.Kind.Driftwood), Is.Null);
        int slots = 0;
        foreach (var k in FloraStand.Kinds)
        {
            Assert.That(FloraStand.SlotOf(k, 0), Is.EqualTo(slots), k.ToString());
            Assert.That(FloraStand.SlotOf(k, int.MaxValue), Is.EqualTo(slots + FloraStand.ShapesOf(k) - 1), "a shape past the kind's last is its last");
            slots += FloraStand.ShapesOf(k);
        }
        Assert.That(FloraStand.SlotCount, Is.EqualTo(slots));
        Assert.That(FloraStand.WholeTo(FloraKind.Breadfruit), Is.LessThanOrEqualTo(FloraStand.FarTo(FloraKind.Breadfruit)));
    }

    [Test]
    public void PathStonesAreCutIntoSquaresAndGoFromAWayOff()
    {
        var stones = new PathStones();
        for (int i = 0; i < 40; i++)
        {
            int b = stones.verts.Count;
            for (int k = 0; k < 3; k++)
            {
                stones.verts.Add(new Vector3(i, k, 0f));
                stones.normals.Add(Vector3.up);
                stones.colors.Add(new Color(i / 40f, 0f, 0f));
            }
            stones.tris.AddRange(new[] { b, b + 1, b + 2 });
        }
        var pieces = PathStonesStep.Cut(stones);
        Assert.That(pieces.Count, Is.EqualTo(1));
        Assert.That(pieces[0].levels.Count, Is.EqualTo(PathStonesStep.From.Length + 1));
        Assert.That(pieces.Sum(p => p.levels[0].tris.Length), Is.EqualTo(stones.tris.Count));
        Assert.That(pieces[0].levels[0].verts, Is.EquivalentTo(stones.verts));
        Assert.That(pieces.All(p => p.levels[^1].tris.Length == 0), "none is drawn where the widest is a dot or two");
    }

    [Test]
    public void AStonesShadeIsThrownInSmallBlocksWithoutTheSideThatLiesInTheGround()
    {
        var stones = new PathStones();
        for (int i = 0; i < 40; i++)
            foreach (float up in new[] { 1f, -1f })
            {
                int b = stones.verts.Count;
                for (int k = 0; k < 3; k++)
                {
                    stones.verts.Add(new Vector3(i + 0.01f * k, up, 0.01f * k));
                    stones.normals.Add(Vector3.up * up);
                    stones.colors.Add(Color.white);
                }
                stones.tris.AddRange(new[] { b, b + 1, b + 2 });
            }
        var shade = PathStonesStep.Cut(stones).SelectMany(p => p.shade).ToList();
        Assert.That(shade.Count, Is.EqualTo(2));
        Assert.That(shade.Sum(s => s.tris.Length), Is.EqualTo(stones.tris.Count / 2));
        Assert.That(shade.SelectMany(s => s.verts), Is.EquivalentTo(stones.verts.Where(v => v.y > 0f)));
        foreach (var one in shade) Assert.That(one.verts.Max(v => v.x) - one.verts.Min(v => v.x), Is.LessThanOrEqualTo(PathStonesStep.ShadeSquare));
    }

    [Test]
    public void TheFlaxStandsApartOnTheFirstIslandItGrowsOn()
    {
        var plan = Flax.FirstIsland(1);
        Assert.That(plan, Is.Not.Null);
        var stands = Flax.Stands(plan);
        Assert.That(stands.Count, Is.InRange(1, Flax.MostStands));
        Assert.That(Flax.Stands(plan), Is.EqualTo(stands));
        for (int i = 0; i < stands.Count; i++)
            for (int j = i + 1; j < stands.Count; j++)
                Assert.That(new Vector2(stands[i].x - stands[j].x, stands[i].z - stands[j].z).magnitude, Is.GreaterThanOrEqualTo(Flax.StandsApart));
        Assert.That(Flax.Grows(IslandPlan.Home(1)), Is.False, "never on the home island");
    }

    [Test]
    public void TorchesDieInRainAndMouldsKeepTheirShelf()
    {
        Assert.That(Torches.Rained(1f, 0f, 10f), Is.EqualTo(1f), "no rain");
        Assert.That(Torches.Rained(1f, Torches.SteadyRain, Torches.RainOutDefault * 0.5f), Is.EqualTo(0.5f).Within(1e-5f));
        Assert.That(Torches.Rained(0.1f, Torches.SteadyRain, Torches.RainOutDefault), Is.EqualTo(0f));
        Assert.That(Moulds.ShelfPlaceOf(Moulds.AtTheVillage), Is.EqualTo(0));
        Assert.That(Moulds.ShelfPlaceOf(Moulds.ByTheWreck), Is.EqualTo(-1));
        Assert.That(Moulds.ShelfPlaceOf(3), Is.EqualTo(2));
    }
}
