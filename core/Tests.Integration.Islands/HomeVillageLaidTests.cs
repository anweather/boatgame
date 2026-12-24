// The starting village laid as play lays it (C149, the review's fifth finding): with its hooks filled before the home island is made, as the game fills them when its assemblies load, the village is laid against the island's finished hill path, never a path still being tried, so each seed's village is the one laid with no hook at all; and the village's ground is not kept empty for good when it is asked for before the island is finished.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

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
            var plain = IslandPlan.MakeKeptHome(seed);
            var wanted = Lines(HomeVillage.Lay(HomeVillageLaid.Site(plain)));
            HomeVillageLaid.Fill();
            var island = IslandPlan.MakeKeptHome(seed);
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
            var island = IslandPlan.MakeKeptHome(1);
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

    [Test]
    public void EveryHutsFloorIsLevelInTheGroundAndTheGroundBeyondTheVillageIsUntouched()
    {
        var works = IslandPlan.VillageWorks;
        var ground = IslandPlan.VillageGroundOf;
        var fine = IslandPlan.FineAreasOf;
        var drawnFine = IslandPlan.VillageWorksDrawnFine;
        var reach = IslandPlan.VillageReachOf;
        try
        {
            IslandPlan.VillageWorks = null;
            var plain = IslandPlan.MakeKeptHome(1);
            var own = new Dictionary<Vector2, float>();
            for (float x = -150f; x <= 150f; x += 7f)
                for (float y = -150f; y <= 150f; y += 7f)
                {
                    var at = plain.village + new Vector2(x, y);
                    if (new Vector2(x, y).magnitude > HomeVillageLaid.Reach + 1f) own[at] = plain.Height(at);
                }
            HomeVillageLaid.Fill();
            var island = IslandPlan.MakeKeptHome(1);
            var plan = HomeVillageLaid.PlanOf(island);
            Assert.That(plan.pads, Is.Not.Empty);
            foreach (var p in plan.pads)
            {
                Vector3 right = Quaternion.Euler(0f, p.pad.turn, 0f) * Vector3.right, back = Quaternion.Euler(0f, p.pad.turn, 0f) * Vector3.forward;
                foreach (float a in new[] { -0.45f, 0f, 0.45f })
                    foreach (float b in new[] { -0.45f, 0f, 0.45f })
                    {
                        var at = p.pad.centre + new Vector2(right.x, right.z) * (a * p.pad.wide) + new Vector2(back.x, back.z) * (b * p.pad.deep);
                        Assert.That(island.Height(at), Is.EqualTo(p.pad.floor).Within(0.02f), $"{p.name}'s floor at {at}");
                    }
            }
            foreach (var (at, high) in own) Assert.That(island.Height(at), Is.EqualTo(high), $"the ground beyond the village at {at}");
            foreach (var h in plan.huts)
                if (h.form != HomeForm.Shed)
                    Assert.That((h.at - island.village).magnitude + 0.5f * Mathf.Min(h.wide, h.deep), Is.LessThan(island.VillageReach), $"{h} stands outside what the island calls its village");
            Assert.That(island.VillageReach, Is.LessThan(HomeVillageLaid.Reach));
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
    public void TheVillageKnowsTheWholeShoreACastawayMayWashUpOn()
    {
        var island = IslandPlan.MakeKeptHome(1);
        var site = HomeVillageLaid.Site(island);
        Assert.That(site.washUp.Count, Is.GreaterThan(20));
        foreach (var at in site.washUp)
        {
            Assert.That(island.Height(at), Is.InRange(0f, 2f), $"{at} is no shore");
            float next = float.MaxValue;
            foreach (var o in site.washUp)
                if (o != at) next = Mathf.Min(next, (o - at).magnitude);
            Assert.That(next, Is.LessThan(25f), $"{at} stands alone, the shore beside it missed");
        }
    }
}
