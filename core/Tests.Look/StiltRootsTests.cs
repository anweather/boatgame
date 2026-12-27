// The palms on stilt roots (the beach's screwpine, the islands' pandanus) stand on their trunk and are only propped by their roots: the trunk goes into the ground, and no root's foot is further out than a tenth of the plant's height. They stood on thin splayed legs with the trunk's end in the air, which the user took for a spider's.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StiltRootsTests
{
    static IEnumerable<(string, ForestShapes.Shape)> Plants()
    {
        yield return ("screwpine", PlantShapes.Screwpine());
        for (int shape = 0; shape < 2; shape++)
            foreach (var level in new[] { IslandPlantShapes.Level.Whole, IslandPlantShapes.Level.Low }) yield return ($"pandanus {shape} {level}", IslandPlantShapes.Make(IslandPlant.Pandanus, shape, level));
    }

    [Test]
    public void TheTrunkStandsInTheGroundAndTheRootsKeepClose()
    {
        foreach (var (name, plant) in Plants())
        {
            float high = plant.verts.Max(p => p.y);
            var trunk = plant.verts.Where(p => new Vector2(p.x, p.z).magnitude < high * 0.05f && p.y < high * 0.3f).ToList();
            float ends = trunk.Min(p => p.y), reach = plant.verts.Where(p => p.y < high * 0.03f).Max(p => new Vector2(p.x, p.z).magnitude) / high;
            TestContext.Out.WriteLine($"{name}: {high:0.00} high, the trunk ends at {ends:0.00}, the roots' feet {reach:0.00} of the height out");
            Assert.Less(ends, 0f, name);
            Assert.Less(reach, 0.16f, name);
        }
    }
}
