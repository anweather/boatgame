// The pass through broken ledges walked by the player's own body (704): on both islands of a world that have it, as the game raises it, with all that is solid there and nothing to stand on but a strip along the way, from the hillside below its mouth up every step to the high place with the seat, and back down.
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

    [Test]
    public void NobodyIsHeldAmongTheLedges()
    {
        var now = IslandWorld.Current;
        bool was = now.LedgesPasses;
        (now.LedgesPasses, now.Assets) = (true, Assets());
        try
        {
            const int World = 2;
            int key = LedgesSites.In(MadeIslands.Use(now), World).Keys.First();
            var raised = HeldIsland.Raised(HeldAsked.Plan(World, key.ToString()), World);
            var land = LedgesGround.In(raised.plan.made);
            var under = PathStepsStep.UnderOf(raised);
            var asked = HeldIsland.Asked(raised, "the ledges", HeldAsked.Fine);
            var middle = land.spot.World(new Vector2(4f, 17f));
            (asked.lo, asked.hi, asked.edgeIsFree) = (middle - Vector2.one * 46f, middle + Vector2.one * 46f, true);
            asked.ground = (x, z) => raised.plan.DrawnFine(raised.plan.centre + new Vector2(x, z), out _, out _) - under(new Vector2(x, z));
            var held = new HeldPlaces(asked).Places();
            foreach (var h in held) TestContext.Out?.WriteLine($"held at {land.spot.Local(new Vector2(h.at.x, h.at.z))}, {h.at.y - land.spot.level:0.0} m up, {h.area:0.00} square metres");
            Assert.That(held, Is.Empty);
        }
        finally
        {
            now.LedgesPasses = was;
        }
    }

    [TestCase(1, 0)]
    [TestCase(1, 1)]
    [TestCase(2, 0)]
    [TestCase(2, 1)]
    public void ABodyGoesUpToTheSeatAndBack(int world, int which)
    {
        var now = IslandWorld.Current;
        bool was = now.LedgesPasses;
        (now.LedgesPasses, now.Assets) = (true, Assets());
        try
        {
            var source = MadeIslands.Use(now);
            int key = LedgesSites.In(source, world).Keys.ElementAt(which);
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
            now.LedgesPasses = was;
        }
    }
}
