// Home's asks written and read back (#1554): an ask half done goes on and pays once into the purse of whoever collects it, a lapsed one pays nothing, the same text comes back, the days go on as they would have, the text does not grow with the days, a newer version is refused, a broken one says so and an empty one is a new start.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class AsksSavedTests
{
    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static CrewAsks Reread(CrewAsks asks)
    {
        string text = AsksSaved.Write(asks);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, asks.worldSeed, asks.sea, out var back));
        Assert.AreEqual(text, AsksSaved.Write(back));
        Assert.AreEqual(asks.Coins, back.Coins);
        return back;
    }

    [Test]
    public void AnAskHalfDoneGoesOnAndPaysOnceIntoThePurseOfWhoCollects()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(At(0));
        var a = CrewAsksTests.OfKind(asks, "gather");
        asks.Take(a, "ann of the sea", At(0));
        asks.Tell(CrewAsksTests.Gave("coconut", 2, At(0)));
        asks.Purse("");
        var back = Reread(asks);
        var b = back.Find(a.id);
        Assert.AreEqual("ann of the sea", back.TakerOf(b));
        Assert.AreEqual((2, a.words, a.reward.coins), (b.steps[0].done, b.words, b.reward.coins));
        back.Tell(CrewAsksTests.Gave("coconut", 9, At(0)));
        back = Reread(back);
        b = back.Find(a.id);
        int asked = KeepSoon.Asked;
        Assert.AreEqual(a.reward.coins, back.Collect(b, "bo"));
        Assert.Greater(KeepSoon.Asked, asked, "a job paid is worth keeping at once");
        Assert.AreEqual(-1, back.Collect(b, "bo"));
        back = Reread(back);
        Assert.AreEqual(-1, back.Collect(back.Find(a.id), "bo"));
        Assert.AreEqual((a.reward.coins, 0), (back.Purse("bo").coins, back.Purse("ann of the sea").coins));
        back.Advance(At(1));
        Assert.Greater(Reread(back).journal.Standing(HomeSea.Home), 0);
    }

    [Test]
    public void HowLongAnAskLastsOnceTakenIsKeptAndAnOlderTextWithoutItReads()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(At(0));
        var a = asks.board[0];
        a.lasts = 1234.5;
        string text = AsksSaved.Write(asks);
        Assert.AreEqual(1234.5, Reread(asks).Find(a.id).lasts);
        var older = string.Join("\n", System.Array.ConvertAll(text.Split('\n'), l => l.StartsWith("ask ") ? l.Substring(0, l.LastIndexOf(' ')) : l));
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(older, 1, HomeBoardTests.SeaOf(1), out var back));
        Assert.IsTrue(double.IsPositiveInfinity(back.Find(a.id).lasts));
    }

    [Test]
    public void ALapsedOneReadBackPaysNothing()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(At(0));
        var a = CrewAsksTests.OfKind(asks, "catch");
        asks.Take(a, "ann", At(0));
        asks.Tell(CrewAsksTests.Gave("fish", 1, At(0)));
        var back = Reread(asks);
        var b = back.Find(a.id);
        Assert.AreEqual(a.until, b.until);
        back.Tell(CrewAsksTests.Gave("fish", 9, b.until + 1.0));
        Assert.AreEqual(AskState.Failed, b.state);
        Assert.AreEqual(-1, Reread(back).Collect(b, "ann"));
        Assert.AreEqual(0, back.Purse("ann").coins);
    }

    [Test]
    public void TheDaysGoOnAsTheyWouldHaveAndTheTextDoesNotGrow()
    {
        var asks = new CrewAsks(2, HomeBoardTests.SeaOf(2));
        asks.Advance(At(0));
        var back = Reread(asks);
        int longest = 0;
        for (int day = 1; day < 30; day++)
        {
            foreach (var one in new[] { asks, back })
            {
                one.Advance(At(day));
                var a = CrewAsksTests.OfKind(one, "gather");
                one.Take(a, "ann", At(day));
                if (day % 6 != 0) continue;
                one.Tell(CrewAsksTests.Gave("coconut", 99, At(day)));
                foreach (var done in one.Hanging().Where(x => x.state == AskState.Done).ToList()) one.Collect(done, "ann");
            }
            string text = AsksSaved.Write(asks);
            Assert.AreEqual(text, AsksSaved.Write(back), $"day {day}");
            back = Reread(back);
            longest = System.Math.Max(longest, text.Length);
        }
        TestContext.Out?.WriteLine($"the longest text of 30 days: {longest} characters");
        Assert.Less(longest, 4000);
    }

    [Test]
    public void CoinsLyingWhereTheyFellAreKept()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(At(0));
        asks.Home.chest.MoveCoins(asks.Purse("ann"), 31);
        asks.Purse("ann").Add("woven sail", 2);
        long coins = asks.Coins;
        asks.economy.Lies(asks.Purse("ann").WashedUp());
        Assert.AreEqual(coins, asks.Coins);
        var back = Reread(asks);
        Assert.AreEqual((16, 15, 1), (back.economy.lying.Single().coins, back.Purse("ann").coins, back.economy.lying.Single().Has("woven sail")));
    }

    [Test]
    public void TheChestTheStrongboxThePilesAndTheStallAreKept()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(At(0));
        asks.Home.chest.MoveCoins(asks.Purse("ann"), 300);
        var hoards = asks.hoards;
        hoards.Pour(asks.Purse("ann"), hoards.chest);
        hoards.Handful(hoards.chest, asks.Purse("ann"));
        hoards.Pour(asks.Purse("ann"), hoards.strongbox);
        hoards.ShipLost(new Vector3(1.25f, -30f, 1e-3f));
        hoards.Handful(hoards.chest, asks.Purse("ann"));
        hoards.WashedUp("ann", new[] { new Vector3(0.1f, 1f, 2f), new Vector3(5f, 1f, 2f) });
        asks.stall.Buy(asks.stall.ForSale()[0], "ann");
        hoards.PickUp(hoards.piles[1], "ann");
        hoards.Handful(hoards.chest, asks.Purse("bo"));
        hoards.Pour(asks.Purse("bo"), hoards.strongbox);
        var back = Reread(asks);
        Assert.AreEqual((0, 100, 27, 0), (back.hoards.chest.coins, back.hoards.strongbox.coins, back.Purse("ann").coins, back.stall.sails));
        CollectionAssert.AreEqual(new[] { (1, 100, new Vector3(1.25f, -30f, 1e-3f), true), (3, 25, new Vector3(5f, 1f, 2f), false) }, back.hoards.piles.Select(p => (p.number, p.hoard.coins, p.at, p.Sunk)));
        Assert.AreEqual(4, back.hoards.WashedUp("ann", new[] { Vector3.zero })[0].number, "a new pile takes no other's number");
    }

    [Test]
    public void ATextOfTheFirstVersionReadsWithAnEmptyChestAndTheStallsFirstSail()
    {
        const string first = "asks 1\nday 3\nplace 1 880 0 -1\nhas 140 'coconut\npurse 'ann 20\nstanding 1 2\n";
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(first, 1, HomeBoardTests.SeaOf(1), out var asks));
        Assert.AreEqual((3, 880, 20), (asks.day, asks.Home.chest.coins, asks.Purse("ann").coins));
        Assert.AreEqual((0, 0, 0, 1), (asks.hoards.chest.coins, asks.hoards.strongbox.coins, asks.hoards.piles.Count, asks.stall.sails));
        StringAssert.StartsWith($"asks {AsksSaved.Version}\n", AsksSaved.Write(asks));
    }

    [Test]
    public void AnEmptyOneIsNewANewerOneIsRefusedAndABrokenOneSaysSo()
    {
        var sea = HomeBoardTests.SeaOf(1);
        Assert.AreEqual(AsksSaved.Read.Empty, AsksSaved.Parse("", 1, sea, out var asks));
        Assert.IsTrue(asks.Advance(At(4)));
        Assert.AreEqual(AsksSaved.Read.Newer, AsksSaved.Parse($"asks {AsksSaved.Version + 1}\n", 1, sea, out _));
        foreach (var broken in new[] { "chart 1", "asks 1\nstep 1", "asks 1\nplace 77 1 1 1", "asks 1\nday 3\nask 1 'x" })
        {
            Assert.AreEqual(AsksSaved.Read.WillNotRead, AsksSaved.Parse(broken, 1, sea, out var fresh), broken);
            Assert.AreEqual(-1, fresh.day);
        }
    }
}
