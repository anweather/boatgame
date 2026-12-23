// A place's board does not ask for what its own stall sells (#1642): on 200 seeds, over three weeks of five settlements' own making and using, no fetch could be met by buying the thing at the asker's market; fetches still hang, and a good the place has run out of may be asked for again.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class BoardAndStallTests
{
    const int Seeds = 200, Weeks = 3;

    static readonly (SettlementKind kind, string[] goods, string[] fish, float km)[] Places =
    {
        (SettlementKind.Village, new[] { "flax", "coconut", "salted fish" }, new[] { "parrotfish", "reef snapper" }, 0f),
        (SettlementKind.SmallVillage, new[] { "timber", "resin", "honey", "flax" }, new[] { "reef snapper" }, 5f),
        (SettlementKind.Farmstead, new[] { "grain", "flax", "wool", "cheese" }, new[] { "cod" }, 7f),
        (SettlementKind.Hermit, new[] { "coconut", "pearl" }, new[] { "parrotfish" }, 12f),
        (SettlementKind.City, new[] { "coconut", "resin", "salt" }, new[] { "tuna" }, 20f),
    };

    sealed class Sea : IAskWorld
    {
        public IReadOnlyList<int> Near(int place, int most) => Enumerable.Range(0, Places.Length).Where(p => p != place).OrderBy(p => KmBetween(place, p)).Take(most).ToList();
        public bool Charted(int place) => false;
        public bool Sighted(int place) => true;
        public bool Peopled(int place) => true;
        public string[] GoodsOf(int place) => Places[place].goods;
        public string[] FishOf(int place) => Places[place].fish;
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];
        public float KmBetween(int a, int b) => System.Math.Abs(Places[a].km - Places[b].km);
    }

    static Economy World(int seed)
    {
        var e = new Economy(seed);
        for (int p = 0; p < Places.Length; p++) e.Add(Settlement.Make(seed, p, Places[p].kind, Places[p].goods, Places[p].fish));
        return e;
    }

    [Test]
    public void OnTwoHundredSeedsNoFetchCouldBeBoughtAtItsAskersOwnStall()
    {
        var sea = new Sea();
        int fetches = 0;
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var e = World(seed);
            for (; e.day < Weeks * Market.DaysOfNeed; e.Day())
                for (int p = 0; p < Places.Length; p++)
                    foreach (var a in AskBoard.For(seed, p, e.day, sea, AskBoard.Slots, null, e.BoardTerms(p, AskBoat.Raft)))
                    {
                        if (a.archetype != "fetch") continue;
                        fetches++;
                        Assert.AreEqual(-1, e.CostOf(p, a.steps[0].what, a.steps[0].need), $"seed {seed}, day {e.day}, place {p} has {e.At(p).Stock(a.steps[0].what)}: {a}");
                    }
        }
        TestContext.Out?.WriteLine($"{fetches} fetches on {Seeds} seeds");
        Assert.Greater(fetches, Seeds * Places.Length);
    }

    [Test]
    public void WhatThePlaceHasRunOutOfMayBeAskedFor()
    {
        bool AsksForResin(Economy e) => Enumerable.Range(0, 60).Any(day => AskBoard.For(1, 0, day, new Sea(), AskBoard.Slots, null, e.BoardTerms(0, AskBoat.Raft)).Any(a => a.archetype == "fetch" && a.steps[0].what == "resin"));
        var e = World(1);
        Assert.Greater(e.At(0).Stock("resin"), Trader.LeavesStock);
        Assert.IsFalse(AsksForResin(e));
        e.At(0).chest.Take("resin", e.At(0).Stock("resin"));
        Assert.IsTrue(AsksForResin(e));
    }
}
