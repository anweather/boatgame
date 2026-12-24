// Home's hill and woods planted as six places (#202, -home-planted) on the grown home raised by the game's own steps: what must stay stays (the hill path, the streams, the village and its palms, the terns' trees, the shore a swimmer comes up on, the seat's and the bends' views), what the people say is true (forty-two rows of taro, no tree taller than Kas's, one uncut tree in the old wood), each place has its own plants, the same island however many cores lay it, its plants at most about a third of today's cost from the six places it is counted at, and with the switch off nothing is told to it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "fills the islands' plan's hooks for the roosts and the village, which every island fixture reads")]
public class HomePlantedTests
{
    const float TodayMiddle = 1544000f, TodayFar = 2230000f, TodayAll = 2806000f, TodayNear = 58000f;

    static readonly Dictionary<int, RaisedIsland> raised = new();
    Func<IslandPlan, List<Vector2>> roostsWere;

    [SetUp]
    public void Mine()
    {
        roostsWere = HomePlanted.RoostsOf;
        HomePlanted.RoostsOf = Colony.RoostsOf;
    }

    [TearDown]
    public void PutBack() => HomePlanted.RoostsOf = roostsWere;

    [OneTimeTearDown]
    public void LetGo() => raised.Clear();

    static RaisedIsland Raise(int seed, bool planted)
    {
        var island = new RaisedIsland(IslandPlan.MakeHome(seed, false, planted), seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    static RaisedIsland Planted(int seed)
    {
        if (!raised.TryGetValue(seed, out var island)) raised[seed] = island = Raise(seed, true);
        return island;
    }

    static List<PlantedPiece> Pieces(RaisedIsland island) => island.Of<IslandPlantsStep.Made>().planting.pieces;

    static HomePlanted Home(RaisedIsland island) => island.plan.planted.home;

    static float Top(PlantedPiece p) => IslandPlantStand.ShapesOf(IslandPlantStand.Slot(p.kind, p.shape))[0].verts.Max(v => v.y) * p.high;

    static void Clear(int seed)
    {
        var island = Planted(seed);
        var plan = island.plan;
        var home = Home(island);
        foreach (var p in Pieces(island))
        {
            if (p.kind is IslandPlant.Cairn or IslandPlant.StepLog or IslandPlant.LaidBranch) continue;
            string said = $"seed {seed}: a {p.kind} at {p.at}";
            var world = plan.centre + p.Local;
            Assert.Greater(plan.path.From(world), 0.3f, said + " on the hill path");
            Assert.Greater((world - plan.village).magnitude, plan.VillageReach, said + " in the village");
            Assert.Greater(plan.Grown.StreamDistance(world), 1.6f, said + " in a stream");
            Assert.Greater(p.at.y, 0.3f, said + " in the sea");
            if (p.stem <= 0f) continue;
            Assert.Greater((world - plan.path.Top).magnitude, HillPath.Pad, said + " by the shrine");
            Assert.Greater((world - FallsShape.GrownPoolAt(plan.Grown, out _)).magnitude, HomePlanted.CaveDoor, said + " before the cave");
            Assert.Greater(home.Ashore(p.Local), HomePlanted.SwimmersShore - 3f, said + " where a swimmer comes up");
        }
    }

    static void Rows(int seed)
    {
        var home = Home(Planted(seed));
        Assert.AreEqual(HomeGardens.Rows, home.gardens.beds.Sum(b => b.rows), $"seed {seed}: two rows down, forty up");
        Assert.IsTrue(home.gardens.beds.Any(b => b.lazy) && home.gardens.beds.Any(b => !b.lazy), $"seed {seed}: one bed lazy, one trying");
    }

    static void Tallest(int seed)
    {
        var island = Planted(seed);
        var pieces = Pieces(island);
        var kas = pieces.Single(p => p.kind == IslandPlant.TallBreadfruit);
        float high = Top(kas);
        foreach (var kind in pieces.Where(p => p.stem > 0f && p.kind != kas.kind).GroupBy(p => (p.kind, p.shape)))
            Assert.Less(Top(kind.OrderByDescending(p => p.high).First()), high, $"seed {seed}: a {kind.Key} taller than Kas's");
        Assert.Less(island.Of<PalmsStep.Made>().palms.Max(p => p.height), high);
        Assert.Less((kas.Local - Home(island).walk.village).magnitude, HomeGardens.TreeFar + 1f, "near enough to see what is cooking");
        Assert.AreEqual(1, pieces.Count(p => p.kind == IslandPlant.UncutTree));
    }

    static void Views(int seed)
    {
        var island = Planted(seed);
        var home = Home(island);
        Assert.GreaterOrEqual(home.walk.bends.Count, 3, $"seed {seed}: its path bends");
        foreach (var p in Pieces(island))
        {
            if (p.stem <= 0f || p.kind is IslandPlant.TallBreadfruit or IslandPlant.UncutTree or IslandPlant.Cairn) continue;
            foreach (var s in home.walk.sights)
                if ((new Vector2(s.from.x, s.from.z) - p.Local).magnitude < 0.9f * (new Vector2(s.from.x, s.from.z) - new Vector2(s.to.x, s.to.z)).magnitude) Assert.IsFalse(s.Hides(p.Local, 0.5f, p.at.y + Top(p) * 0.85f), $"seed {seed}: a {p.kind} at {p.at} hides {s.name}");
        }
    }

    [Test]
    public void NothingStandsInTheWay() => Clear(1);

    [Test]
    public void FortyTwoRowsOfTaro() => Rows(1);

    [Test]
    public void NoTreeIsTallerThanKassAndOneIsUncut() => Tallest(1);

    [Test]
    public void TheTopAndTheBendsKeepTheirViews() => Views(1);

    [Test]
    public void TheVillagesPalmsAndTheTernsTreesStay()
    {
        var island = Planted(1);
        var home = Home(island);
        var kept = new HashSet<int>(island.Of<PalmsStep.Made>().palms.Select(p => p.number));
        var before = PalmGroves.Place(island.plan, 1);
        foreach (var p in before)
            if ((p.Foot - home.walk.village).magnitude < HomePlanted.VillageTrees) Assert.IsTrue(kept.Contains(p.number), $"the village's palm at {p.at}");
        var roosts = Colony.RoostsOf(island.plan);
        Assert.IsNotEmpty(roosts);
        foreach (var roost in roosts)
        {
            var at = roost - island.plan.centre;
            int trees = Pieces(island).Count(p => p.stem > 0f && (p.Local - at).magnitude < 60f) + island.Of<PalmsStep.Made>().palms.Count(p => (p.Foot - at).magnitude < 60f);
            Assert.Greater(trees, 12, $"trees for the birds at {at}");
        }
    }

    [Test]
    public void EachPlaceHasItsOwnPlants()
    {
        var island = Planted(1);
        var home = Home(island);
        void Most(IslandPlant kind, Func<HomeShares, float> share, string where) => Assert.Greater(Pieces(island).Where(p => p.kind == kind).Average(p => share(home.At(p.Local))), 0.45f, $"{kind} in {where}");
        Most(IslandPlant.Breadfruit, s => s.grove, "the grove");
        Most(IslandPlant.ButtressTree, s => s.wood, "the old wood");
        Most(IslandPlant.Orchid, s => s.wood, "the old wood");
        Most(IslandPlant.Ironwood, s => s.weather + s.top, "the weather side");
        Most(IslandPlant.SpiderLily, s => s.shore, "the shore");
        var trees = Pieces(island).Where(p => p.stem > 0f).ToList();
        foreach (var kind in new[] { IslandPlant.HillTree, IslandPlant.Candlenut, IslandPlant.ButtressTree, IslandPlant.Ironwood }) Assert.Greater(trees.Count(p => p.kind == kind), 100, $"a green of its own: {kind}");
    }

    [Test]
    public void TheSameHillHoweverManyCoresLayIt()
    {
        var a = Pieces(Planted(1));
        var b = Pieces(GridRows.Serially(() => Raise(1, true)));
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++) Assert.IsTrue(a[i].kind == b[i].kind && a[i].shape == b[i].shape && a[i].at.Equals(b[i].at) && a[i].size.Equals(b[i].size) && a[i].turn.Equals(b[i].turn), $"piece {i}, a {a[i].kind}");
    }

    [Test]
    public void WithTheSwitchOffHomeIsToldNothing()
    {
        var plan = IslandPlan.MakeHome(1);
        Assert.IsNull(plan.planted);
        Assert.IsEmpty(HomePlanted.FarCrowns(plan));
        Assert.IsFalse(new IslandOptions().homePlanted);
        Assert.IsTrue(new IslandOptions().WithHomePlanted(true).WithRocksHidden(true).homePlanted);
    }

    [Test]
    public void FromFarOffTheSameCrownsStand()
    {
        var island = Planted(1);
        var near = HomePlanted.FarCrowns(island.plan);
        var alone = HomePlanted.FarCrowns(IslandPlan.MakeHome(1, false, true));
        Assert.Greater(near.Count, 3000);
        Assert.AreEqual(near.Count, alone.Count, near.Count * 0.12f, "but for those the rocks keep off");
    }

    [Test]
    public void ItsPlantsCostAThirdOfTodays()
    {
        var island = Planted(1);
        var plan = island.plan;
        var home = Home(island);
        var middle = home.walk.village;
        var way = plan.villageWay;
        var tris = Pieces(island).Select(p => IslandPlantStand.Slot(p.kind, p.shape)).Distinct().ToDictionary(s => s, s => IslandPlantStand.ShapesOf(s).Select(x => x.Tris).ToArray());
        var things = new List<(Vector2 at, float[] to, int[] tris)>();
        foreach (var p in Pieces(island))
        {
            var to = IslandPlantShapes.LevelsOf(p.kind);
            things.Add((p.Local, new[] { to.whole, to.low, to.far }, tris[IslandPlantStand.Slot(p.kind, p.shape)]));
        }
        foreach (var p in island.Of<PalmsStep.Made>().palms) things.Add((p.Foot, new[] { TreeLevels.PalmWholeTo, TreeLevels.PalmPlainTo, 1e9f }, new[] { 2850, 800, 352 }));
        float half = Mathf.Atan(Mathf.Tan(30f * Mathf.Deg2Rad) * 16f / 9f);
        foreach (var eye in new[] { middle, middle + way * 40f, middle - way * 60f, middle - way * 160f, middle - way * 320f, home.walk.top })
        {
            var sums = new float[12, 3];
            foreach (var t in things)
            {
                var off = t.at - eye;
                float away = off.magnitude, turn = Mathf.Atan2(off.x, off.y);
                int level = Array.FindIndex(t.to, x => away < x);
                if (level < 0) continue;
                for (int w = 0; w < 12; w++)
                    if (Mathf.Abs(Mathf.Repeat(turn - w * Mathf.PI / 6f + Mathf.PI, 2f * Mathf.PI) - Mathf.PI) < half || away < 4f) sums[w, away < 30f ? 0 : away < 300f ? 1 : 2] += t.tris[level];
            }
            for (int w = 0; w < 12; w++)
            {
                Assert.Less(sums[w, 0], TodayNear, $"near {eye}");
                Assert.Less(sums[w, 1], TodayMiddle / 3f, $"middle {eye}");
                Assert.Less(sums[w, 2], TodayFar / 3f, $"far {eye}");
                Assert.Less(sums[w, 0] + sums[w, 1] + sums[w, 2], TodayAll * 0.36f, $"all {eye}");
            }
        }
    }

    [Test]
    public void AnOutlineHardlyChangesFromLevelToLevel()
    {
        foreach (var kind in new[] { IslandPlant.Breadfruit, IslandPlant.TallBreadfruit, IslandPlant.Candlenut, IslandPlant.HillTree, IslandPlant.UncutTree, IslandPlant.Ironwood, IslandPlant.Bamboo })
            for (int shape = 0; shape < IslandPlantShapes.ShapesOf(kind); shape++)
            {
                var made = IslandPlantStand.ShapesOf(IslandPlantStand.Slot(kind, shape));
                float High(int l) => made[l].verts.Max(v => v.y);
                float Wide(int l) => made[l].verts.Max(v => new Vector2(v.x, v.z).magnitude);
                for (int l = 1; l < 3; l++)
                {
                    Assert.AreEqual(1f, High(l) / High(l - 1), 0.2f, $"{kind} {shape}: its height at level {l}");
                    Assert.AreEqual(1f, Wide(l) / Wide(l - 1), 0.35f, $"{kind} {shape}: its width at level {l}");
                    Assert.Less(made[l].Tris, made[l - 1].Tris);
                }
            }
    }

    [Test, Category("Long")]
    public void OnOtherSeedsToo([Values(2, 3, 5, 8, 13, 20)] int seed)
    {
        Clear(seed);
        Rows(seed);
        Tallest(seed);
        Views(seed);
        raised.Remove(seed);
    }
}
