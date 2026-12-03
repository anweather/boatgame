// The home island's groves' floor (B212, FallenPalms): fallen palms lie on dry ground clear of the village, its way to the dock and the hill path, never across a standing palm's foot; ferns stand under the palms' crowns, clear of their feet; the same every run; and every plant's shape is cheap and moves in the wind where it has leaves (PlantShapes).
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GroveFloorTests
{
    [Test]
    public void FallenPalmsAndFernsUnderTheGroves()
    {
        var plan = IslandPlan.Home(1);
        var palms = PalmGroves.Place(plan, 1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var logs = FallenPalms.Place(plan, palms, heights, n, step);
        var ferns = FallenPalms.Ferns(plan, palms, logs, heights, n, step);
        TestContext.Out?.WriteLine($"home island: {palms.Count} palms, {logs.Count} fallen ({logs.Count(l => l.rotten)} rotting), {ferns.Count} ferns under them");
        Assert.That(logs.Count, Is.GreaterThanOrEqualTo(5));
        Assert.That(ferns.Count, Is.GreaterThan(palms.Count));
        foreach (var l in logs)
        {
            Assert.IsFalse(PalmGroves.InTheWay(plan, plan.centre + l.Middle), "out of the village's and the path's way");
            Assert.That(BeachPlants.GroundAt(heights, n, step, plan.half, l.Middle), Is.GreaterThan(FallenPalms.Dry - 0.01f));
            foreach (var p in palms) Assert.That(ForestTrees.FromLine(p.Foot, l.Middle - l.Way * (l.length * 0.5f), l.Middle + l.Way * (l.length * 0.5f)), Is.GreaterThanOrEqualTo(FallenPalms.ClearOfFoot - 1e-3f));
        }
        foreach (var f in ferns)
            foreach (var p in palms) Assert.That((p.Foot - f.Local).magnitude, Is.GreaterThanOrEqualTo(FallenPalms.FernClear - 1e-3f));
        var again = FallenPalms.Ferns(plan, palms, FallenPalms.Place(plan, palms, heights, n, step), heights, n, step);
        CollectionAssert.AreEqual(ferns.Select(f => f.at).ToList(), again.Select(f => f.at).ToList());
    }

    [Test]
    public void EachPlantIsCheapAndItsLeavesMove()
    {
        var shapes = new[] { PlantShapes.Vine(), PlantShapes.SeaGrass(), PlantShapes.Driftwood(), PlantShapes.Weed(), PlantShapes.Shells(), PlantShapes.Bush(false), PlantShapes.Bush(true), PlantShapes.Screwpine(), PlantShapes.Fern(), PlantShapes.Thicket(), PlantShapes.FallenPalm(false), PlantShapes.FallenPalm(true) };
        foreach (var s in shapes)
        {
            Assert.AreEqual(s.verts.Count, s.sway.Count);
            Assert.AreEqual(s.verts.Count, s.colors.Count);
            Assert.That(s.Tris, Is.LessThan(1500));
        }
        Assert.That(PlantShapes.Fern().sway.Any(w => !w.Equals(Vector4.zero)), "the fern's fronds move");
        Assert.That(PlantShapes.Driftwood().sway.All(w => w.Equals(Vector4.zero)), "driftwood is still");
    }
}
