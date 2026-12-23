// The hulk landing as a town (docs/design/studies/city-from-ground/quarters/hulks/town/; the checklist .claude/skills/make-a-place/town.md): fresh water within 100 m of every home and a children's green too, work for every household that goes out, the works downwind, lamps close enough on the main street and elsewhere, the flagship's mark seen from most of the streets, two ways up to the market, no way that ends nowhere; and no hull or butt in a street.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HulkTownTests
{
    static readonly HulkLandingPlan plan = HulkLanding.Plan;
    static readonly HulkTown town = new(plan, TestGroundVillages.Plan(HulkLanding.Key));

    [Test]
    public void WaterAndAGreenAreAShortWalkFromEveryHome()
    {
        foreach (var walk in new[] { HulkWalk.Water, HulkWalk.Green })
        {
            var (median, worst, whose, over, count) = town.Told(walk);
            TestContext.Out?.WriteLine($"{walk}: median {median:0} m, worst {worst:0} m ({whose})");
            Assert.AreEqual(plan.buildings.Count(b => HulkHousehold.Of(b.household.name) != null), count);
            Assert.AreEqual(0, over, $"{walk}: {whose} walks {worst:0} m");
        }
        Assert.GreaterOrEqual(plan.places.Count(p => p.use == HulkUse.Green), 3);
    }

    [Test]
    public void EveryWorkIsThereAndTheWorksLieDownwind()
    {
        Assert.IsEmpty(town.workless);
        float middle = plan.buildings.Average(b => b.at.x);
        foreach (var b in plan.buildings.Where(b => b.kit == HulkLandingKit.CutHull)) Assert.Greater(b.at.x, middle + 30f, b.household.name);
        Assert.Greater(plan.places.Find(p => p.use == HulkUse.Works).at.x, middle + 30f);
    }

    [Test]
    public void TheStreetsAreLitAndTheMarkIsSeen()
    {
        Assert.Greater(town.Lit(w => w.kind == HulkWayKind.Street, 7.5f).share, 0.98f);
        Assert.Greater(town.Lit(w => w.Afloat && w.name != "the island causeway", 12.5f).share, 0.95f);
        var seen = town.MarkSeen();
        Assert.Greater(seen.Count(s => s.seen) / (float)seen.Count, 0.7f);
    }

    [Test]
    public void TheMarketHasTwoGangwaysAndNoWayEndsNowhere()
    {
        Assert.AreEqual(2, plan.ways.Count(w => w.kind == HulkWayKind.Gangway));
        foreach (var g in HulkLanding.Gangways) Assert.Greater(town.Busiest(plan.Way(g.name)), 20f, g.name);
        Assert.IsEmpty(town.DeadEnds().Where(d => !new[] { "the finger", "the fire float", "the island causeway" }.Any(d.StartsWith)));
    }

    [Test]
    public void ThePlainQuarterIsUnderTheBarForASettlement()
    {
        int Plain(KitRecipe r)
        {
            var m = new KitMesh { plain = true, leavesWithin = true };
            m.Add(r, Vector3.zero, Quaternion.identity);
            return m.Triangles;
        }
        int all = plan.buildings.AsParallel().Sum(b => Plain(HulkLandingKit.Make(b))) + TestGroundVillages.Plan(HulkLanding.Key).pieces.AsParallel().Sum(p => Plain(p.recipe));
        TestContext.Out?.WriteLine($"{all} plain");
        Assert.Less(all, 150000);
    }
}
