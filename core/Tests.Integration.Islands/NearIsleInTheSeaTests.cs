// The near isle in a game world's sea (#1571, D61): nothing of the other islands changes with it handed in; it is where D61 has it on every seed, seen from far off with its own palms, drawn on the chart once it is seen, and raised by the islands' own steps. Its village's board and stall stand on its own pieces, their mats clear of everything and apart, on the height the isle's plan has there, which is where a thing let go lies on a machine that has not raised it (#1728).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearIsleInTheSeaTests
{
    static IslandWorld was;

    [SetUp]
    public void Fresh()
    {
        was = IslandWorld.Current;
        IslandWorld.Use(new IslandWorld());
    }

    [TearDown]
    public void Back() => IslandWorld.Use(was);

    [Test]
    public void HandedInItChangesNoOtherIslandAndWorksNothingOut()
    {
        List<string> Around(int seed)
        {
            var near = new List<IslandPlan>();
            IslandPlan.NearInWorld(seed, IslandPlan.NearIsleCentre, 15000f, near);
            return near.Select(p => $"{p.kind} {p.seed} {p.centre} {p.half} {p.peak} {p.palms}").ToList();
        }
        var before = new[] { 1, 7, 13 }.Select(Around).ToList();
        var laid = NearIsleHanded.HandInLaid(IslandWorld.Current);
        int k = 0;
        foreach (int seed in new[] { 1, 7, 13 })
        {
            var after = Around(seed);
            Assert.AreEqual(before[k].Count + 1, after.Count, $"seed {seed}");
            CollectionAssert.IsSubsetOf(before[k++], after);
            Assert.Less((IslandPlan.NearIsle(seed).centre - IslandPlan.NearIsleCentre).magnitude, 0.01f);
        }
        Assert.IsFalse(laid.Asked, "no village is laid before one is near");
    }

    [Test]
    public void TheNearVillagesMatsLieOnTheHeightItsPlanHasWhereNothingIsRaised()
    {
        var plan = NearIsleHanded.HandInLaid(IslandWorld.Current).Plan;
        var centre = IslandPlan.NearIsleCentre;
        var isle = new Vector3(centre.x, 0f, centre.y);
        TradeFrame board = VillageTrade.Board(plan, isle), stall = VillageTrade.Stall(plan, isle);
        Assert.Less((new Vector2(board.at.x, board.at.z) - centre - plan.Piece(HomePieceKind.AskBoard).at).magnitude, 0.01f);
        foreach (var (frame, mat) in new[] { (board, TradePlaces.Giving), (stall, TradePlaces.Trading) })
        {
            var laid = VillageTrade.Laid(plan, frame, mat, isle);
            foreach (var h in plan.huts) Assert.Greater(h.Outside(new Vector2(frame.Point(mat.middle).x, frame.Point(mat.middle).z) - centre), 1.5f, h.name);
            foreach (var (recipe, corner, turn) in NearVillageWorks.Of(plan))
                foreach (var solid in recipe.near)
                {
                    var at = frame.Local(isle + corner + Quaternion.Euler(0f, turn, 0f) * solid.at);
                    float up = laid.Up(at.x, at.z);
                    if (laid.Holds(new Vector3(at.x, up, at.z), 0f) && at.y > up + 0.12f && at.y < up + 1.5f) Assert.Fail($"{recipe.type}: {solid.look} stands on the mat at {at}");
                }
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    var p = frame.Point(mat.middle + new Vector3(i * mat.wide * 0.45f, 0f, j * mat.deep * 0.45f));
                    var xz = new Vector2(p.x, p.z);
                    var on = Strewn.On(1, xz);
                    Assert.IsNotNull(on);
                    var lies = new Vector3(p.x, on.Height(xz) + 0.1f, p.z);
                    Assert.IsTrue(laid.Holds(frame.Local(lies)), $"{frame.Local(lies)} is not on its mat");
                    Assert.Less(Mathf.Abs(frame.Local(lies).y - 0.1f - laid.Up(mat.middle.x + i * mat.wide * 0.45f, mat.middle.z + j * mat.deep * 0.45f)), 0.12f);
                }
        }
        Assert.IsFalse(VillageTrade.Laid(plan, stall, TradePlaces.Trading, isle).Holds(stall.Local(board.Point(TradePlaces.Giving.middle))), "two mats");
    }

    [Test]
    public void ItIsRaisedByTheIslandsOwnSteps()
    {
        var laid = NearIsleHanded.HandInLaid(IslandWorld.Current);
        var plan = IslandPlan.NearIsle(1);
        var b = new RaisedIsland(plan, 1);
        foreach (var s in RaisingStep.ByMake)
            s.Make(b);
        var palms = b.Of<PalmsStep.Made>().palms;
        var plants = b.Of<PlantsStep.Made>();
        TestContext.Out?.WriteLine($"{b.n} by {b.n} points {b.step:0.00} m apart, {palms.Count} palms, {plants.beach.Count} beach plants, {plants.inland.Count} inland, {plants.flora.Count} flora, {plants.fallen.Count} fallen palms, {b.Of<FlaxStep.Made>().flax.Count} wild flax stands");
        Assert.AreEqual(laid.Palms(1).Count, palms.Count);
        Assert.AreSame(laid.Trodden, plan.VillageGround);
        Assert.IsNotNull(b.Of<GroundLookStep.Made>().pathNear);
        var village = laid.Plan;
        foreach (var f in b.Of<FlaxStep.Made>().flax) Assert.IsFalse(laid.Bare(new Vector2(f.x, f.z) - plan.centre));
        foreach (var p in plants.beach) Assert.IsFalse(laid.Bare(p.Local), $"a beach plant at {village.site.Local(p.Local)}");
        foreach (var p in plants.flora) Assert.IsFalse(laid.Bare(p.Local), $"flora at {village.site.Local(p.Local)}");
        foreach (var p in plants.inland) Assert.IsFalse(laid.Bare(p.Local), $"an inland plant at {village.site.Local(p.Local)}");
        foreach (var f in plants.fallen)
            foreach (float k in new[] { -0.5f, -0.25f, 0f, 0.25f, 0.5f })
                Assert.IsFalse(village.ways.Exists(w => w.Distance(f.Middle + f.Way * (f.length * k)) < w.wide * 0.5f), $"a fallen palm over a way at {village.site.Local(f.Middle)}");
        float lagoon = plan.Height(plan.centre + village.site.At(0f, 90f)), gap = plan.Height(plan.centre + village.site.At(0f, 143f)), reef = plan.Height(plan.centre + village.site.At(40f, 141f));
        Assert.Less(lagoon, -1.5f);
        Assert.Less(gap, -2f);
        Assert.Greater(reef, -0.9f);
    }

    [Test]
    public void SeenFromTheSeaItIsDrawnOnTheChart()
    {
        NearIsleHanded.HandInLaid(IslandWorld.Current);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, World.HomeCentre, 7500f, near);
        var isle = near.Single(p => p.centre == IslandPlan.NearIsleCentre);
        Assert.IsTrue(isle.kind == IslandKind.High && isle.made is NearIsleLaid && !isle.outline && !isle.coarse);
        Assert.AreEqual(NearIsle.Peak, isle.Extent.peak, 0.5f);
        var chart = new Chart(1);
        long key = Chart.KeyOf(isle.centre);
        Assert.IsFalse(chart.islands.ContainsKey(key));
        chart.Look(isle.centre + HomeVillageSite.Compass(150f) * 3000f, 2f, 12000f);
        Assert.AreEqual(Charted.Glimpsed, chart.islands[key].Best, "3 km off");
        for (int turn = 0; turn < 360; turn += 20) chart.Look(isle.centre + HomeVillageSite.Compass(turn) * 260f, 2f, 12000f);
        Assert.IsTrue(chart.islands[key].sides.All(side => side == Charted.Aloft), "sailed round");
        Assert.AreEqual(AskPlaces.Near, AskPlaces.PlaceOf(1, Chart.KeyOf(isle.centre), AskPlaces.Named(1)));
    }
}
