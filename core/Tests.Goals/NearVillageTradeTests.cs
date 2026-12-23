// The near village's trade (#1571): a raft's load of home's goods sells there for half as much again or more as home pays for it, and a load of the village's at home too, on the first day and after the world has run; what its chest can pay for of a load is said beside what the load is worth; it lacks what home has and has what home lacks, holds its plan's people, keeps coins and never barters, and lies within a raft's reach.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class NearVillageTradeTests
{
    const int Home = 0, Near = 5;
    const float RaftKg = 150f;

    static Economy World(int seed, int days)
    {
        var e = new Economy(seed);
        e.Add(Settlement.Home(seed, Home, new[] { "flax", "coconut", "salted fish" }, new[] { "parrotfish", "reef snapper" }));
        e.Add(Settlement.Near(seed, Near));
        for (int d = 0; d < days; d++) e.Day();
        return e;
    }

    static List<KeyValuePair<string, int>> RaftLoad(params string[] goods)
    {
        var load = new List<KeyValuePair<string, int>>();
        foreach (var g in goods) load.Add(new(g, (int)(RaftKg / goods.Length / Goods.Of(g).kg)));
        return load;
    }

    static int Worth(Settlement to, List<KeyValuePair<string, int>> load) => load.Sum(g => Enumerable.Range(0, g.Value).Sum(k => Market.PriceAt(to, g.Key, to.Stock(g.Key) + 1 + k)));

    static int Sold(int seed, int days, int place, List<KeyValuePair<string, int>> load)
    {
        var e = World(seed, days);
        var hold = new Hoard(HoardKind.Strongbox);
        foreach (var g in load) hold.Add(g.Key, g.Value);
        return load.Sum(g => e.Sell(hold, place, g.Key, g.Value));
    }

    static readonly int[] Days = { 0, 1, 5, 20, 60 };

    [Test]
    public void ALoadEachWayIsPricedHalfAsMuchAgainOrMoreWhereItIsLacked()
    {
        var loads = new[] { RaftLoad("coconut", "salted fish"), RaftLoad("coconut"), RaftLoad("salted fish"), RaftLoad("parrotfish"), RaftLoad("coconut", "parrotfish", "reef snapper") };
        var theirs = new[] { RaftLoad("salt", "flax"), RaftLoad("salt") };
        foreach (var (list, from, to, way) in new[] { (loads, Home, Near, "out"), (theirs, Near, Home, "back") })
            foreach (var load in list)
            {
                float least = float.MaxValue;
                int leastPaid = int.MaxValue, mostPaid = 0;
                foreach (int days in Days)
                    for (int seed = 1; seed <= 20; seed++)
                    {
                        var e = World(seed, days);
                        least = System.Math.Min(least, Worth(e.At(to), load) / (float)Worth(e.At(from), load));
                        int paid = Sold(seed, days, to, load);
                        leastPaid = System.Math.Min(leastPaid, paid);
                        mostPaid = System.Math.Max(mostPaid, paid);
                    }
                TestContext.Out?.WriteLine($"{way}: {string.Join(" and ", load.Select(g => $"{g.Value} {g.Key}"))}: {least:0.0} times at the least over seeds 1 to 20 and days {string.Join(", ", Days)}; its buyer's chest pays {leastPaid} to {mostPaid} coins of it in one call");
                Assert.GreaterOrEqual(least, 1.5f, $"{way}: {string.Join(", ", load.Select(g => g.Key))}");
            }
    }

    [Test]
    public void WhatItsChestCanPayForFetchesHalfAsMuchAgainOrMoreAsAtHome()
    {
        float least = float.MaxValue;
        int fewest = int.MaxValue, most = 0;
        foreach (string good in new[] { "coconut", "salted fish", "parrotfish" })
            foreach (int days in Days)
                for (int seed = 1; seed <= 20; seed++)
                {
                    var e = World(seed, days);
                    var hold = new Hoard(HoardKind.Strongbox);
                    int had = RaftLoad(good)[0].Value;
                    hold.Add(good, had);
                    int paid = e.Sell(hold, Near, good, had);
                    int athome = Sold(seed, days, Home, new List<KeyValuePair<string, int>> { new(good, had - hold.Has(good)) });
                    least = System.Math.Min(least, paid / (float)athome);
                    if (good != "coconut") continue;
                    fewest = System.Math.Min(fewest, had - hold.Has(good));
                    most = System.Math.Max(most, had - hold.Has(good));
                }
        TestContext.Out?.WriteLine($"what its chest takes of one good fetches {least:0.0} times or more what home pays for the same; it takes {fewest} to {most} coconuts before its spare coins are gone");
        Assert.GreaterOrEqual(least, 1.5f);
    }

    [Test]
    public void ARaftGoingToAndFroEarnsMoreThanItWouldByStayingAtHomeForTwentyTrips()
    {
        for (int seed = 1; seed <= 3; seed++)
        {
            var e = World(seed, 1);
            var box = new Hoard(HoardKind.Strongbox) { coins = 60 };
            long world = e.Coins(box);
            var made = new List<int>();
            for (int trip = 0; trip < 20; trip++)
            {
                int before = box.coins;
                box.Add("coconut", 20);
                box.Add("parrotfish", 8);
                foreach (var g in new[] { "coconut", "parrotfish" }) e.Sell(box, Near, g, box.Has(g));
                e.Buy(box, Near, "salt", 15);
                e.Buy(box, Near, "flax", 9);
                foreach (var g in new[] { "coconut", "parrotfish" }) e.Sell(box, Near, g, box.Has(g));
                e.Day();
                foreach (var g in new[] { "salt", "flax", "coconut", "parrotfish" }) e.Sell(box, Home, g, box.Has(g));
                made.Add(box.coins - before);
                Assert.AreEqual(world, e.Coins(box), "every coin kept");
            }
            var stay = World(seed, 1);
            var stayed = new Hoard(HoardKind.Strongbox) { coins = 60 };
            for (int trip = 0; trip < 20; trip++)
            {
                stayed.Add("coconut", 20);
                stayed.Add("parrotfish", 8);
                foreach (var g in new[] { "coconut", "parrotfish" }) stay.Sell(stayed, Home, g, stayed.Has(g));
                stay.Day();
            }
            TestContext.Out?.WriteLine($"seed {seed}: 20 coconuts and 8 parrotfish out and salt and flax back, coins a trip: {string.Join(" ", made)}; {box.coins - 60} in all, against {stayed.coins - 60} for the same coconuts and fish sold at home; the village's chest {e.At(Near).chest.coins} of {e.At(Near).StartCoins}, home's {e.At(Home).chest.coins} of {e.At(Home).StartCoins}");
            Assert.Greater(box.coins, stayed.coins);
        }
    }

    [Test]
    public void EachSideHasWhatTheOtherLacks()
    {
        foreach (int days in Days)
        {
            var e = World(1, days);
            var n = e.At(Near);
            var h = e.At(Home);
            foreach (var g in new[] { "salt", "flax" }) Assert.Greater(n.Stock(g), Market.NeedAWeek(n, g), $"{g} to spare on day {days}");
            foreach (var g in new[] { "coconut", "salted fish" }) Assert.AreEqual(0, n.Stock(g), $"no {g} on day {days}");
            CollectionAssert.DoesNotContain(n.wares, "resin");
            CollectionAssert.DoesNotContain(h.wares, "salt");
            Assert.AreEqual(0, n.hungryDays, $"nobody hungry by day {days}");
        }
    }

    [Test]
    public void ItIsASmallVillageOfItsPlansPeopleThatKeepsCoins()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var n = World(seed, 0).At(Near);
            Assert.AreEqual(SettlementKind.SmallVillage, n.kind);
            Assert.AreEqual(Settlement.NearVillagePeople, n.people);
            Assert.That(n.Counted, Is.InRange(14, 24));
            Assert.IsFalse(n.barters);
        }
        Assert.Less(7.4f, AskPace.Default.raftReachKm, "within a raft's reach, so home's board can send a raft there");
    }
}
