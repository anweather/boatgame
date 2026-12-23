// The crew's own coins (#1561): ten thousand seeded moves among three purses, the chest, the strongbox and the piles with every coin kept, none below nothing and the ledger's flows summing to what moved; half a purse strewn in at most three piles and picked up whole again; a ship's strongbox lying where she sank; nothing taken out of the village's chest by hand; and a sum laid out as coins that add up to it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CrewHoardsTests
{
    static readonly string[] Crew = { "ann", "bo", "cy" };
    static readonly Vector3[] Beach = { new(3f, 1f, 4f), new(9f, 1.1f, 4f), new(3f, 1.2f, 10f), new(9f, 1.3f, 10f) };

    static CrewAsks With(params int[] purses)
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        for (int k = 0; k < purses.Length; k++) asks.Home.chest.MoveCoins(asks.Purse(Crew[k]), purses[k], "handed out");
        return asks;
    }

    [Test]
    public void TenThousandMovesKeepEveryCoinAndTheLedgerSumsThem()
    {
        var asks = With(400, 357, 1);
        var hoards = asks.hoards;
        asks.economy.ledger.Clear();
        long coins = asks.Coins, moved = 0;
        int Drawn(int step, int slot, int of) => Mathf.Min(of - 1, (int)(Seeded.Unit(7, step, slot) * of));
        var tried = new int[5];
        for (int step = 0; step < 10000; step++)
        {
            string who = Crew[Drawn(step, 1, 3)];
            var every = hoards.Kept();
            var other = every[Drawn(step, 2, every.Length)];
            int before = hoards.Purse(who).coins, move = Drawn(step, 3, 11);
            int kind = tried[3] < (step + 1) / 1000 && hoards.strongbox.coins > 0 ? 3 : move < 5 ? 0 : move < 7 ? 1 : move < 8 ? 2 : 4;
            int went = 0;
            switch (kind)
            {
                case 0:
                    went = hoards.Handful(other, hoards.Purse(who));
                    break;
                case 1:
                    went = hoards.Pour(hoards.Purse(who), other);
                    break;
                case 2:
                    var fell = hoards.WashedUp(who, Beach);
                    went = fell.Sum(p => p.hoard.coins);
                    Assert.LessOrEqual(fell.Count, CrewHoards.MostPiles);
                    Assert.AreEqual(before - before / 2, went);
                    break;
                case 3:
                    int aboard = hoards.strongbox.coins;
                    went = hoards.ShipLost(Beach[0])?.hoard.coins ?? 0;
                    Assert.AreEqual((aboard, 0), (went, hoards.strongbox.coins));
                    break;
                case 4:
                    if (hoards.piles.Count > 0) went = hoards.PickUp(hoards.piles[Drawn(step, 4, hoards.piles.Count)], who);
                    break;
            }
            if (went > 0) tried[kind]++;
            moved += went;
            Assert.AreEqual(coins, asks.Coins, $"step {step}");
            Assert.IsTrue(hoards.Kept().Concat(asks.economy.lying).All(h => h.coins >= 0), $"step {step}");
        }
        long flows = asks.economy.ledger.Flows().Sum(f => f.coins);
        TestContext.Out?.WriteLine($"moves that moved coins (handful, poured, washed up, ship lost, picked up): {string.Join(", ", tried)}; {moved} bronze moved, {flows} in the ledger, {coins} in the world");
        Assert.AreEqual(moved, flows);
        Assert.IsTrue(tried[0] > 1000 && tried[1] > 500 && tried[2] > 300 && tried[3] >= 5 && tried[4] > 500);
    }

    [Test]
    public void AHandfulIsAGoldsWorthOrAllThereIs()
    {
        var asks = With(250);
        var h = asks.hoards;
        Assert.AreEqual(250, h.Pour(h.Purse("ann"), h.chest));
        Assert.AreEqual(0, h.Pour(h.Purse("ann"), h.chest), "an empty purse pours nothing");
        Assert.AreEqual((100, 100, 50, 0), (h.Handful(h.chest, h.Purse("bo")), h.Handful(h.chest, h.Purse("bo")), h.Handful(h.chest, h.Purse("bo")), h.Handful(h.chest, h.Purse("bo"))));
        Assert.AreEqual(100, h.Handful(h.Purse("bo"), h.Purse("cy")), "from a friend's open purse");
        Assert.AreEqual((0, 150, 100), (h.chest.coins, h.Purse("bo").coins, h.Purse("cy").coins));
    }

    [Test]
    public void NoHandReachesIntoTheVillagesChestOrIntoItsOwnPurse()
    {
        var asks = With(50);
        var h = asks.hoards;
        int village = asks.Home.chest.coins;
        Assert.AreEqual(0, h.Handful(asks.Home.chest, h.Purse("ann")));
        Assert.AreEqual(0, h.Pour(h.Purse("ann"), asks.Home.chest));
        Assert.AreEqual(0, h.Handful(h.Purse("ann"), h.Purse("ann")));
        Assert.AreEqual(0, h.Handful(h.Purse("ann"), h.chest), "a handful goes into a purse");
        Assert.AreEqual(0, h.Pour(h.chest, h.Purse("ann")), "only a purse is poured");
        Assert.AreEqual((village, 50), (asks.Home.chest.coins, h.Purse("ann").coins));
    }

    [TestCase(57, 28, new[] { 10, 10, 9 })]
    [TestCase(0, 0, new int[0])]
    [TestCase(1, 0, new[] { 1 })]
    [TestCase(4, 2, new[] { 1, 1 })]
    public void HalfAPurseIsStrewnAndPickedUpAgainItIsWhole(int had, int kept, int[] strewn)
    {
        var asks = With(had);
        var h = asks.hoards;
        long coins = asks.Coins;
        var fell = h.WashedUp("ann", Beach);
        Assert.AreEqual(kept, h.Purse("ann").coins);
        CollectionAssert.AreEqual(strewn, fell.Select(p => p.hoard.coins));
        CollectionAssert.AreEqual(Beach.Take(strewn.Length), fell.Select(p => p.at));
        Assert.AreEqual(coins, asks.Coins);
        foreach (var pile in fell)
        {
            Assert.AreSame(pile, h.Pile(pile.number));
            Assert.AreEqual(pile.hoard.coins, h.PickUp(pile, "ann") + pile.hoard.coins);
            Assert.AreEqual(0, h.PickUp(pile, "bo"), "one pile is picked up once");
        }
        Assert.AreEqual(had, h.Purse("ann").coins);
        Assert.IsEmpty(h.piles);
        Assert.IsEmpty(asks.economy.lying);
    }

    [Test]
    public void WithNowhereToLieNothingFallsOut()
    {
        var h = With(57).hoards;
        Assert.IsEmpty(h.WashedUp("ann", new Vector3[0]));
        Assert.AreEqual(57, h.Purse("ann").coins);
        Assert.AreEqual(29, h.WashedUp("ann", Beach.Take(1).ToList()).Single().hoard.coins, "one place, one pile");
    }

    [Test]
    public void AShipLostLeavesHerStrongboxWhereSheSank()
    {
        var asks = With(120);
        var h = asks.hoards;
        Assert.IsNull(h.ShipLost(Beach[1]), "an empty strongbox leaves nothing");
        h.Pour(h.Purse("ann"), h.strongbox);
        long coins = asks.Coins;
        var wreck = h.ShipLost(Beach[1]);
        Assert.AreEqual((120, Beach[1], true, 0), (wreck.hoard.coins, wreck.at, wreck.Sunk, h.strongbox.coins));
        Assert.AreEqual(0, h.PickUp(wreck, "ann"), "no hand picks a wreck's strongbox off the sea's bottom");
        Assert.AreEqual(coins, asks.Coins);
    }

    [Test]
    public void EverySumIsLaidInCoinsThatAddUpToItAndFitAPalm()
    {
        int most = 0;
        foreach (int sum in Enumerable.Range(0, 1000).Append(2345))
        {
            var laid = new CoinsLaid(sum);
            Assert.AreEqual(sum, laid.discs.Sum(d => d.metal == CoinMetal.Gold ? Coins.Gold : d.metal == CoinMetal.Silver ? Coins.Silver : Coins.Bronze));
            Assert.IsTrue(laid.discs.GroupBy(d => d.part.at.x).All(stack => stack.Count() <= CoinsLaid.AStack && stack.Select(d => d.metal).Distinct().Count() == 1));
            if (sum > 999) continue;
            Assert.LessOrEqual(laid.discs.GroupBy(d => d.part.at.x).Count(), 3);
            foreach (var d in laid.discs)
            {
                Assert.LessOrEqual(Mathf.Abs(d.part.at.x) + d.part.size.x * 0.5f, 0.045f);
                Assert.LessOrEqual(Mathf.Abs(d.part.at.z) + d.part.size.y * 0.5f, 0.045f);
            }
            most = Mathf.Max(most, laid.discs.Sum(d => d.part.Triangles));
        }
        TestContext.Out?.WriteLine($"the most triangles for a sum to 999: {most}");
        Assert.Less(most, 4000);
    }
}
