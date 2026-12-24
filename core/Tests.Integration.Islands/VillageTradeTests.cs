// The board, the stall and their mats in the made home village and at the near isle (#1560, #1564), and the coconuts under the palms (#1559), on seeds 1 to 5: nothing of the village stands through a mat, the ground under them is nowhere steep (a nut on it is kept from rolling, TradeInPlay), the keeper stands clear of his counter, a body walks from the dock to both, and at least a dozen nuts lie within 80 m of the fire, none on a way, in a house or under the sea, the same twice. The near village's board and stall stand on its own pieces, their mats clear of everything and apart, on the height the isle's plan has there, which is where a thing let go lies on a machine that has not raised it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class VillageTradeTests
{
    bool wasMade, wasTraded, wasTrades;

    [OneTimeSetUp]
    public void Traded()
    {
        (wasMade, wasTraded, wasTrades) = (HomeVillageLaid.Made, HomeVillageWorks.Traded, HomeVillageLaid.Trades);
        HomeVillageLaid.Made = HomeVillageLaid.Trades = true;
        HomeVillageLaid.Fill();
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        (HomeVillageLaid.Made, HomeVillageLaid.Trades) = (wasMade, wasTrades);
        HomeVillageLaid.Fill();
        HomeVillageWorks.Traded = wasTraded;
    }

    static IEnumerable<string> Through(HomeVillagePlan plan, TradeFrame frame, TradeMat mat)
    {
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
            foreach (var s in recipe.near)
            {
                var at = frame.Local(corner + Quaternion.Euler(0f, turn, 0f) * s.at);
                if (mat.Holds(new Vector3(at.x, mat.Up(at.x, at.z), at.z), 0.02f) && at.y < mat.Up(at.x, at.z) + 1.5f) yield return $"{recipe.type}: {s.look} at {at}";
            }
    }

    [Test]
    public void NothingStandsThroughAMatAndItLiesOnNoSteepGround([NUnit.Framework.Range(1, 5)] int seed)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        TradeFrame board = VillageTrade.Board(plan), stall = VillageTrade.Stall(plan);
        foreach (var (frame, mat) in new[] { (board, TradePlaces.Giving), (stall, TradePlaces.Trading) })
        {
            var laid = VillageTrade.Laid(plan, frame, mat);
            CollectionAssert.IsEmpty(Through(plan, frame, laid).ToList(), $"seed {seed}");
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    float up = laid.Up(mat.middle.x + i * mat.wide * 0.5f, mat.middle.z + j * mat.deep * 0.5f);
                    (low, high) = (Mathf.Min(low, up), Mathf.Max(high, up));
                }
            TestContext.Out?.WriteLine($"seed {seed}: the ground under the mat rises {high - low:0.00} m");
            Assert.Less(high - low, 0.85f, $"seed {seed}");
        }
        Assert.Less((frameTo(board) - plan.site.dockFrom).magnitude, 30f);
        Assert.Greater(HomeVillageWalks.Walk(plan, plan.site.DockHead, frameTo(stall)), 1f);
        static Vector2 frameTo(TradeFrame f) => new(f.at.x, f.at.z);
    }

    [Test]
    public void TheNearVillagesMatsLieOnTheHeightItsPlanHasWhereNothingIsRaised()
    {
        var was = IslandWorld.Current;
        IslandWorld.Use(new IslandWorld());
        try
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
        finally { IslandWorld.Use(was); }
    }

    [Test]
    public void TheKeeperStandsBehindHisCounter([Values(HomeWhen.Morning, HomeWhen.After)] HomeWhen when)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        var post = HomePosts.Of(HomeCast.Viri, when);
        var at = plan.site.At(post.u, post.v);
        var local = VillageTrade.Stall(plan).Local(new Vector3(at.x, 0f, at.y));
        Assert.Less(local.z, TradePlaces.StallBack - 0.2f);
        Assert.Less(Mathf.Abs(local.x), TradePlaces.StallHalf - 0.3f);
    }

    [Test]
    public void CoconutsLieUnderThePalmsTheSameTwice([NUnit.Framework.Range(1, 5)] int seed)
    {
        var island = IslandPlan.Home(seed);
        var plan = HomeVillageLaid.PlanOf(island);
        var nuts = Coconuts.Lying(island, seed);
        CollectionAssert.AreEqual(nuts, Coconuts.Lying(island, seed));
        int near = nuts.Count(n => (new Vector2(n.x, n.z) - plan.site.middle).magnitude < 80f);
        TestContext.Out?.WriteLine($"seed {seed}: {nuts.Count} nuts, {near} within 80 m");
        Assert.GreaterOrEqual(near, 12);
        foreach (var n in nuts)
        {
            var p = new Vector2(n.x, n.z);
            Assert.Greater(n.y, 0.7f);
            Assert.IsTrue(plan.huts.All(h => h.Outside(p) > 0f), $"in a house at {p}");
        }
    }

    [Test]
    public void TheRaftsStepsAreTheBoatsOwn()
    {
        Assert.AreEqual(RaftSteps.All.Length, RaftEarned.Count);
        Assert.AreEqual((int)RaftStep.MatAndBox, RaftEarned.Mat);
        Assert.AreEqual((int)RaftStep.CargoRack, RaftEarned.Rack);
        Assert.AreEqual((int)RaftStep.Shelter, RaftEarned.Shelter);
        Assert.AreEqual((int)RaftStep.Lamp, RaftEarned.Lamp);
        Assert.AreEqual((int)RaftStep.FishLine, RaftEarned.FishLine);
        Assert.AreEqual((int)RaftStep.PaintedSail, RaftEarned.Paint);
        Assert.AreEqual((int)RaftStep.CarvedPost, RaftEarned.Post);
        Assert.AreEqual((int)RaftStep.SmallThings, RaftEarned.Small);
        StringAssert.Contains($"{RaftEarned.RackPrice} bronze", RaftSteps.Of(RaftStep.CargoRack).earned);
        StringAssert.Contains($"{RaftEarned.ShelterPrice} bronze", RaftSteps.Of(RaftStep.Shelter).earned);
    }
}
