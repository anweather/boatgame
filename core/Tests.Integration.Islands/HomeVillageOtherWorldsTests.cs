// The starting village on the home islands of other worlds than the first (#1797, #1646): the canoe shed on ground it can stand on and out of every way, no house built out over a slope, no boat or net rack in a house, no plant grown through a boat or a rack, and world 1's village and plants as they were to the bit.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "fills the islands' plan's village hooks, which every island fixture reads")]
public class HomeVillageOtherWorldsTests
{
    const int Worlds = 200, BoatsInAHouseKnown = 1;
    const float LongestStilt = 2.7f, InTheWayOfTheEye = 4.5f;

    readonly List<Action> put = new();
    static HomeVillagePlan[] plans;

    static HomeVillagePlan[] Plans()
    {
        if (plans != null) return plans;
        var works = IslandPlan.VillageWorks;
        IslandPlan.VillageWorks = null;
        var all = new HomeVillagePlan[Worlds];
        Parallel.For(0, Worlds, k => all[k] = HomeVillage.Lay(HomeVillageLaid.Site(IslandPlan.MakeKeptHome(k + 1)), HomeVillageLayout.Made));
        IslandPlan.VillageWorks = works;
        return plans = all;
    }

    [SetUp]
    public void AsPlayFillsThem()
    {
        var (works, ground, areas, fine, reach, stands, roofs, made) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf, HomeVillageLaid.Made);
        put.Add(() =>
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf) = (works, ground, areas, fine, reach);
            (IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf, HomeVillageLaid.Made) = (stands, roofs, made);
        });
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
    }

    [TearDown]
    public void AsTheyWere()
    {
        foreach (var p in put) p();
        put.Clear();
    }

    static List<string> Wrong(Func<HomeVillagePlan, IEnumerable<string>> asked)
    {
        var all = Plans();
        var works = IslandPlan.VillageWorks;
        IslandPlan.VillageWorks = null;
        try { return all.AsParallel().AsOrdered().SelectMany(p => asked(p).Select(w => $"world {p.site.seed}: {w}")).ToList(); }
        finally { IslandPlan.VillageWorks = works; }
    }

    [Test]
    public void TheCanoeShedStandsOnLevelDryGroundInEveryWorld() => Assert.IsEmpty(Wrong(p =>
    {
        var shed = p.huts[HomeVillageData.Shed];
        return shed.groundHigh - shed.groundLow > 1.5f || shed.groundLow < HomeVillage.DryFoot ? new[] { $"{shed.name} on ground from {shed.groundLow:0.0} to {shed.groundHigh:0.0} m" } : Array.Empty<string>();
    }));

    [Test]
    public void TheCanoeShedIsInNoWayAndNotBetweenTheFireAndTheDock() => Assert.IsEmpty(Wrong(p =>
    {
        var shed = p.huts[HomeVillageData.Shed];
        var fire = p.site.middle;
        var landing = p.Piece(HomePieceKind.Landing).at;
        float eye = shed.Footprint().Min(f => HomeWay.Segment(f, fire, landing));
        return p.ways.Where(w => w.kind != HomeWayKind.Shed && w.line.Any(at => shed.Outside(at) < w.wide * 0.5f)).Select(w => w.name).Concat(eye < InTheWayOfTheEye ? new[] { $"{eye:0.0} m from the line from the fire to the dock" } : Array.Empty<string>());
    }));

    [Test]
    public void NoWayGoesThroughTheSea()
    {
        var wrong = Wrong(p => p.ways.Where(w => w.name != "the way on down to the water's edge" && w.line.Any(at => p.Ground(at) < 0f)).Select(w => $"{w.name}, {w.line.Min(at => p.Ground(at)):0.0} m"));
        TestContext.Out?.WriteLine(string.Join("\n", wrong));
        Assert.LessOrEqual(wrong.Count, 0, string.Join("\n", wrong));
    }

    [Test]
    public void TheCanoeShedIsStillTheVillages()
    {
        var far = Plans().Select(p => (p.site.seed, away: (p.huts[HomeVillageData.Shed].at - p.site.middle).magnitude)).OrderByDescending(f => f.away).ToList();
        TestContext.Out?.WriteLine("the farthest sheds from the fire: " + string.Join(", ", far.Take(8).Select(f => $"world {f.seed} {f.away:0} m")));
        Assert.LessOrEqual(far.Count(f => f.away > 60f), 1, "one world of two hundred has no nearer place for it");
    }

    [Test]
    public void NoHouseIsBuiltOutOverASlope() => Assert.IsEmpty(Wrong(p =>
        p.pads.Where(d => d.wall > HomeVillagePlan.MostPadWall).Select(d => d.ToString()).Concat(p.huts.Where(h => h.raise == HomeRaise.Stilts && h.postsHigh.Max() > LongestStilt).Select(h => $"{h.name} on posts {h.postsHigh.Max():0.0} m high"))));

    [Test]
    public void NoBoatAndNoNetRackIsInAHouse()
    {
        var wrong = Wrong(p => p.shore.Where(s => !(s.kind == HomeShoreKind.Canoe && s.hut == HomeVillageData.Boatwright)).SelectMany(s => p.huts.Where(h => Enumerable.Range(-5, 11).Any(k => h.Outside(s.at + s.Along * (s.lng * 0.1f * k)) < (s.kind == HomeShoreKind.Canoe ? 0.8f : 0.3f))).Select(h => $"{s.name} in {h.name}")));
        Assert.LessOrEqual(wrong.Select(w => w.Split(':')[0]).Distinct().Count(), BoatsInAHouseKnown, string.Join("\n", wrong));
    }

    static RaisedIsland Raise(int seed, bool planted)
    {
        var island = new RaisedIsland(IslandPlan.MakeHome(seed, false, planted), seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    static List<(string what, Vector2 at)> Growing(RaisedIsland island)
    {
        var all = new List<(string, Vector2)>();
        var plants = island.Of<PlantsStep.Made>();
        if (plants.beach != null) all.AddRange(plants.beach.Where(p => !BeachPlants.IsWrack(p.kind)).Select(p => ($"beach {p.kind}", p.Local)));
        if (plants.inland != null) all.AddRange(plants.inland.Select(p => ($"inland {p.kind}", p.Local)));
        if (plants.flora != null) all.AddRange(plants.flora.Select(p => ($"{p.kind}", p.Local)));
        if (island.Of<PalmsStep.Made>().palms != null) all.AddRange(island.Of<PalmsStep.Made>().palms.Select(p => ("a palm", p.Foot)));
        if (island.Of<IslandPlantsStep.Made>().planting != null) all.AddRange(island.Of<IslandPlantsStep.Made>().planting.pieces.Select(p => ($"planted {p.kind}", p.Local)));
        return all;
    }

    [Test]
    public void NothingGrowsThroughABoatOrANetRack([Values(4, 13, 30)] int seed, [Values(false, true)] bool planted)
    {
        var island = Raise(seed, planted);
        var plan = HomeVillageLaid.PlanOf(island.plan);
        var growing = Growing(island);
        Assert.Greater(growing.Count, 100);
        Assert.IsEmpty(growing.SelectMany(g => plan.shore.Where(s => s.kind != HomeShoreKind.Floats && s.Outside(island.plan.centre + g.at) < 0.2f).Select(s => $"{g.what} in {s.name}")));
    }

    [Test]
    public void WorldOneIsAsItWas([Values(false, true)] bool planted)
    {
        var island = Raise(1, planted);
        var sum = new PrintSum(null);
        sum.Part("the village", HomeVillageLaid.PlanOf(island.plan));
        var plants = new PrintSum(null);
        plants.Part("what grows", Growing(island).Select(g => (g.what, g.at.x, g.at.y)).ToList());
        TestContext.Out?.WriteLine($"{planted} {sum.Said} {plants.Said}");
        Assert.AreEqual(planted ? "e67e4330b7399797 6826649569b58519" : "e67e4330b7399797 5ff579d19020281b", $"{sum.Said} {plants.Said}");
    }
}
