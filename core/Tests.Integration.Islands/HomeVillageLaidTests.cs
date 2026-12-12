// The starting village laid as play lays it (C149, the review's fifth finding): with its hooks filled before the home island is made, as the game fills them when its assemblies load, the village is laid against the island's finished hill path, never a path still being tried, so each seed's village is the one laid with no hook at all; and the village's ground is not kept empty for good when it is asked for before the island is finished.
using System.Collections.Generic;
using NUnit.Framework;

[NonParallelizable]
public class HomeVillageLaidTests
{
    static List<string> Lines(HomeVillagePlan p)
    {
        var lines = new List<string>();
        foreach (var h in p.huts) lines.Add($"{h} at {h.at.x:0.000},{h.at.y:0.000} turned {h.doorTo:0.00}");
        foreach (var pad in p.pads) lines.Add(pad.ToString());
        foreach (var w in p.ways) lines.Add($"{w.name}: {w.line.Length} points, ending {w.line[w.line.Length - 1].x:0.000},{w.line[w.line.Length - 1].y:0.000}");
        return lines;
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void WithItsHooksFilledFirstTheVillageIsLaidOnTheFinishedPath(int seed)
    {
        var works = IslandPlan.VillageWorks;
        var ground = IslandPlan.VillageGroundOf;
        var fine = IslandPlan.FineAreasOf;
        var drawnFine = IslandPlan.VillageWorksDrawnFine;
        var reach = IslandPlan.VillageReachOf;
        try
        {
            IslandPlan.VillageWorks = null;
            IslandPlan.VillageGroundOf = null;
            var plain = IslandPlan.MakeHome(seed);
            var wanted = Lines(HomeVillage.Lay(HomeVillageLaid.Site(plain)));
            HomeVillageLaid.Fill();
            var island = IslandPlan.MakeHome(seed);
            Assert.That(island.Finished, Is.True);
            Assert.That(Lines(HomeVillageLaid.PlanOf(island)), Is.EqualTo(wanted));
        }
        finally
        {
            IslandPlan.VillageWorks = works;
            IslandPlan.VillageGroundOf = ground;
            IslandPlan.FineAreasOf = fine;
            IslandPlan.VillageWorksDrawnFine = drawnFine;
            IslandPlan.VillageReachOf = reach;
        }
    }

    [Test]
    public void TheVillagesGroundAskedForBeforeTheIslandIsFinishedIsGivenOnceItIs()
    {
        var works = IslandPlan.VillageWorks;
        var ground = IslandPlan.VillageGroundOf;
        var fine = IslandPlan.FineAreasOf;
        var drawnFine = IslandPlan.VillageWorksDrawnFine;
        var reach = IslandPlan.VillageReachOf;
        try
        {
            HomeVillageLaid.Fill();
            var island = IslandPlan.MakeHome(1);
            island.Finished = false;
            Assert.That(island.VillageGround, Is.Null);
            island.Finished = true;
            Assert.That(island.VillageGround, Is.Not.Null);
        }
        finally
        {
            IslandPlan.VillageWorks = works;
            IslandPlan.VillageGroundOf = ground;
            IslandPlan.FineAreasOf = fine;
            IslandPlan.VillageWorksDrawnFine = drawnFine;
            IslandPlan.VillageReachOf = reach;
        }
    }
}
