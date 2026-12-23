// Home's board over thirty game days on seeds 1 to 5 (#1554): two to five asks a day, one at least needing no voyage, the same on a second run, none for more than eight of a thing, for more than four fish or for a thing no hand can bring; a day's board and a write are quick; and the sea it asks about holds only what lies within a raft's reach.
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeBoardTests
{
    public const int Days = 30, Seeds = 5;

    public static bool FlaxGrows(IslandPlan p) => p.kind == IslandKind.High && p.villageRound <= 0f && p.radius > 0f;

    public static HomeSea SeaOf(int seed, bool flax = true) => new(HomePlaces.Of(seed, flax ? FlaxGrows : null));

    public static double At(int day, double minutes = 1.0) => (day * GameDay.Minutes + minutes) * 60.0;

    public static bool NoVoyage(Ask a, HomeSea sea)
    {
        string what = a.steps[^1].what;
        return a.archetype != "fetch" && (sea.GoodsOf(HomeSea.Home).Contains(what) || sea.FishOf(HomeSea.Home).Contains(what));
    }

    static double CpuMs() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static List<string> Boards(int seed, bool flax)
    {
        var sea = SeaOf(seed, flax);
        var asks = new CrewAsks(seed, sea);
        var brought = sea.Places.SelectMany(p => p.goods.Concat(p.fish)).ToHashSet();
        var days = new List<string>();
        for (int day = 0; day < Days; day++)
        {
            asks.Advance(At(day));
            string board = string.Join(" | ", asks.board);
            Assert.That(asks.board.Count, Is.InRange(2, 5), $"seed {seed} day {day}: {board}");
            Assert.IsTrue(asks.board.Any(a => NoVoyage(a, sea)), $"seed {seed} day {day} needs a voyage: {board}");
            foreach (var a in asks.board)
            {
                var wanted = a.steps.Single();
                Assert.That(wanted.need, Is.InRange(1, wanted.what == HomePlaces.FishGood ? CrewAsks.MostFish : CrewAsks.MostEach), a.ToString());
                Assert.IsTrue(brought.Contains(wanted.what), a.ToString());
                Assert.AreEqual(DeedKind.Gave, wanted.kind);
                Assert.AreEqual(HomeSea.Home, wanted.where);
                Assert.Greater(a.reward.coins, 0);
                Assert.IsEmpty(a.reward.goods, "coins alone");
                StringAssert.Contains($"{wanted.need} {wanted.what}", a.words);
            }
            Assert.LessOrEqual(asks.board.Sum(a => a.reward.coins), asks.economy.Spare(asks.Home));
            days.Add(board);
        }
        return days;
    }

    [Test]
    public void EveryBoardOfThirtyDaysCanBeDoneAndPaidAndIsTheSameTwice([NUnit.Framework.Range(1, Seeds)] int seed, [Values] bool flax)
    {
        var first = Boards(seed, flax);
        CollectionAssert.AreEqual(first, Boards(seed, flax));
        Assert.Greater(first.Distinct().Count(), Days / 2, "the days differ");
    }

    [Test]
    public void ADaysBoardAndAWriteAreEachUnderAMillisecond()
    {
        var asks = new CrewAsks(1, SeaOf(1));
        var written = new System.Text.StringBuilder();
        double Spent(System.Action<int> work)
        {
            const int warm = 200, measured = 2000;
            for (int k = 0; k < warm; k++) work(k);
            double before = CpuMs();
            for (int k = warm; k < warm + measured; k++) work(k);
            return (CpuMs() - before) / measured;
        }
        double board = Spent(k => asks.Advance(At(k)));
        foreach (var a in asks.board.ToList()) asks.Take(a, "a", At(asks.day));
        double write = Spent(_ => AsksSaved.Into(asks, written));
        TestContext.Out?.WriteLine($"a day's board {board:0.0000} ms, a write {write:0.0000} ms");
        Assert.Less(board, 1.0);
        Assert.Less(write, 1.0);
    }

    [Test]
    public void TheSeaHoldsHomeAndWhatLiesWithinARaftsReach([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var all = HomePlaces.Of(seed, FlaxGrows, 20f);
        var sea = new HomeSea(all);
        CollectionAssert.IsSubsetOf(new[] { HomePlaces.Home, HomePlaces.Wreck, HomePlaces.Forest }, sea.Places.Select(p => p.key).ToArray());
        Assert.AreEqual(all.Count, all.Select(p => p.key).Distinct().Count());
        foreach (var p in sea.Places) Assert.LessOrEqual(sea.KmBetween(HomePlaces.Home, p.key), 8f);
        Assert.Greater(all.Count, sea.Places.Count(), "a far place is left out");
        CollectionAssert.AreEqual(new[] { HomePlaces.ResinGood }, sea.GoodsOf(HomePlaces.Forest));
        Assert.IsFalse(all.Any(p => p.goods.Contains("timber")));
        var near = sea.Near(HomePlaces.Home, 99);
        for (int k = 1; k < near.Count; k++) Assert.LessOrEqual(sea.KmBetween(1, near[k - 1]), sea.KmBetween(1, near[k]));
        Assert.AreEqual(1, sea.Near(HomePlaces.Home, 1).Count);
        Assert.IsFalse(sea.Peopled(HomePlaces.Forest));
        Assert.IsEmpty(sea.GoodsOf(-7));
    }

    [Test]
    public void AnIslandIsSightedAndChartedByTheCrewsChart()
    {
        var chart = new Chart(1);
        var sea = new HomeSea(HomePlaces.Of(1, null), chart: chart);
        Assert.IsFalse(sea.Sighted(HomePlaces.Forest));
        var plan = IslandPlan.Forest(1);
        chart.Landed(plan.centre);
        Assert.IsTrue(sea.Sighted(HomePlaces.Forest));
        var island = chart.islands[Chart.KeyOf(plan.centre)];
        island.sides[3] = Charted.Glimpsed;
        Assert.IsTrue(sea.Sighted(HomePlaces.Forest));
        Assert.IsFalse(sea.Charted(HomePlaces.Forest));
        for (int s = 0; s < ChartedIsland.Sides; s++) island.sides[s] = Charted.Walked;
        Assert.IsTrue(sea.Charted(HomePlaces.Forest));
        Assert.IsTrue(sea.Charted(HomePlaces.Home));
    }
}
