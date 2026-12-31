// The pass through broken ledges walked by the player's own body (704): on the first island of a world that has it, as the game raises it, with all that is solid there and nothing to stand on but a strip along the way, from the hillside below its mouth up every step to the high place with the seat, and back down.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Category("Long"), Property("Alone", "turns the pass through broken ledges on, which every made island's making reads")]
public class LedgesWalkTests
{
    static string Assets()
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/StreamingAssets"))) at = at.Parent;
        return Path.Combine(at.FullName, "unity/Assets/StreamingAssets");
    }

    [TestCase(1)]
    [TestCase(2)]
    public void ABodyGoesUpToTheSeatAndBack(int world)
    {
        var now = IslandWorld.Current;
        (now.LedgesPasses, now.Assets) = (true, Assets());
        try
        {
            var source = MadeIslands.Use(now);
            int key = LedgesSites.In(source, world).Keys.First();
            var raised = HeldIsland.Raised(HeldAsked.Plan(world, key.ToString()), world);
            var land = LedgesGround.In(raised.plan.made);
            Assert.That(land, Is.Not.Null);
            var steps = raised.Of<PathStepsStep.Made>().flights.Last().laid;
            var way = GreatFallWalkTests.Evenly(land.Way(1).line);
            var island = HeldIsland.Asked(raised, "the ledges", 0.25f);
            Vector3 At(Vector2 p) => new(p.x, steps.Height(p), p.y);
            bool all = true;
            foreach (bool back in new[] { false, true })
            {
                var along = back ? Enumerable.Reverse(way).ToList() : way;
                var walked = GreatFallWalkTests.Walked(island, along, At(along[0]) + Vector3.up * 0.2f);
                int come = 0;
                while (come < along.Count && GreatFallWalkTests.Comes(walked, At(along[come]))) come++;
                TestContext.Out?.WriteLine($"world {world}, {raised.plan.planted?.biome}, {(back ? "back" : "there")}: {come} of {along.Count}{(come < along.Count ? $", stopped at {land.spot.Local(along[come])}; there: {GreatFallWalkTests.Stands(walked, At(along[come]))}" : "")}");
                all &= come == along.Count;
            }
            Assert.That(all, "the whole way up and back");
        }
        finally
        {
            now.LedgesPasses = false;
        }
    }
}
