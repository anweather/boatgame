using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The village's gift and what is owed the wright in the crew's one book (#1655): two machines that read the same book agree about them to the letter; a save in the middle, with the cloth on the board or a piece begun on the crew's word, goes on where it was, and the cloth is paid once whoever closes on it first; what home has promised its asks is not given away; a book from before the gift has none. And the cloth itself (GiftCloth): no bigger than two hands, its coins inside it, never more drawn than are there.
public class VillageGiftInTheBookTests
{
    const string Ann = "ann", Bo = "bo";
    const float Dusk = 19f;

    static readonly ShipCity City = new(4711, new[] { "grain", "wool" }, new[] { "cod" });

    static double Day(double n) => n * GameDay.Seconds;

    static CrewBook Opened()
    {
        var book = new CrewBook();
        book.Open(1, HomeBoardTests.SeaOf(1), City);
        return book;
    }

    static CrewBook Read(string text)
    {
        var book = Opened();
        Assert.AreEqual(AsksSaved.Read.Read, book.Take(text, 1));
        Assert.AreEqual(text, book.Text);
        return book;
    }

    [Test]
    public void ASaveWithTheClothOnTheBoardGoesOnAndPaysOnce()
    {
        var book = Opened();
        long all = book.Asks.Coins;
        Assert.IsFalse(book.Asks.VillageGives(Day(44), Dusk));
        Assert.IsFalse(book.Asks.VillageGives(Day(46), 12f), "not at noon");
        Assert.IsTrue(book.Asks.VillageGives(Day(46), Dusk));
        Assert.IsFalse(book.Asks.VillageGives(Day(46), Dusk), "one cloth");
        int coins = book.Asks.gift.cloth.coins;
        var back = Read(book.Text);
        Assert.AreEqual((true, 1, coins, true), (back.Asks.gift.Lies, back.Asks.gift.given, back.Asks.gift.cloth.coins, back.Asks.gift.WhyUnsaid));
        Assert.AreEqual(all, back.Asks.Coins, "the cloth's coins are among the world's");
        Assert.AreEqual(coins, back.Asks.TakeTheCloth(Bo));
        Assert.AreEqual(0, back.Asks.TakeTheCloth(Ann), "both closed at once: one is paid");
        Assert.AreEqual((coins, 0), (back.Asks.Purse(Bo).coins, back.Asks.Purse(Ann).coins));
        back.Asks.gift.whySaid = 1;
        back = Read(back.Text);
        Assert.AreEqual((false, 1, false), (back.Asks.gift.Lies, back.Asks.gift.given, back.Asks.gift.WhyUnsaid));
        Assert.IsFalse(back.Asks.VillageGives(Day(200), Dusk), "no second before a piece is paid for");
        back.PayAPieceByHand(Day(50));
        Assert.IsFalse(back.Asks.VillageGives(Day(61), Dusk));
        Assert.IsTrue(back.Asks.VillageGives(Day(62), Dusk));
        Assert.AreEqual(all, back.Asks.Coins);
    }

    [Test]
    public void TwoMachinesAgreeToTheLetter()
    {
        var host = Opened();
        var friend = Opened();
        for (int day = 40; day < 90; day++)
        {
            bool gives = host.Asks.VillageGives(Day(day), Dusk);
            if (day == 61) host.PayAPieceByHand(Day(day));
            if (day == 60) host.Asks.TakeTheCloth(Ann);
            friend.Take(host.Text, 1);
            Assert.AreEqual(host.Text, friend.Text, $"day {day}");
            Assert.AreEqual((host.Asks.gift.Lies, host.Asks.gift.given, host.Yard.vouched), (friend.Asks.gift.Lies, friend.Asks.gift.given, friend.Yard.vouched));
            if (gives) Assert.AreEqual(host.Asks.VillageGives(Day(day), Dusk), friend.Asks.VillageGives(Day(day), Dusk));
        }
        Assert.AreEqual(2, host.Asks.gift.given);
    }

    [Test]
    public void WhatIsPromisedIsNotGivenAway()
    {
        var asks = Opened().Asks;
        asks.Advance(Day(46));
        int promised = asks.Hanging().Sum(a => a.reward.coins);
        Assert.Greater(promised, 0);
        var home = asks.Home.chest;
        home.MoveCoins(asks.Purse(Ann), home.coins - promised);
        Assert.IsFalse(asks.VillageGives(Day(46), Dusk));
        Assert.AreEqual(promised, home.coins);
    }

    [Test]
    public void WhoeverTheVillageGaveToTheWrightTrustsForOnePieceAtATime()
    {
        var asks = Opened().Asks;
        asks.journal.Stands(City.place, 5);
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 10);
        Assert.AreEqual(-1, asks.BeginOnTheirWord(Ann, Day(46)), "nobody has vouched for them");
        asks.VillageGives(Day(46), Dusk);
        Assert.AreEqual(-1, asks.BeginOnTheirWord(Ann, Day(46)), "nor while the cloth still hangs there");
        asks.TakeTheCloth(Ann);
        long all = asks.Coins;
        int had = asks.Purse(Ann).coins, owes = asks.BeginOnTheirWord(Ann, Day(47));
        Assert.Greater(owes, had, "she begins what they cannot pay");
        Assert.AreEqual((had, 1, owes, all), (asks.Purse(Ann).coins, asks.yard.paidAt.Count, asks.yard.owed, asks.Coins), "nothing is taken for it");
        Assert.AreEqual(-1, asks.BeginOnTheirWord(Ann, Day(48)), "one at a time");
        Assert.AreEqual(-1, asks.PayTheYard(Ann, Day(48)), "and no other piece before it is settled");
        Assert.AreEqual(-1, asks.SettleWithTheWright(Ann));
        AsksSaved.Parse(AsksSaved.Write(asks), 1, asks.sea, out var back, null, City);
        Assert.AreEqual((owes, true), (back.yard.owed, back.yard.vouched), "a save in the middle of a debt");
        back.Home.chest.MoveCoins(back.Purse(Ann), owes);
        Assert.AreEqual(owes, back.SettleWithTheWright(Ann));
        Assert.AreEqual((0, -1), (back.yard.owed, back.SettleWithTheWright(Ann)));
        Assert.Greater(back.BeginOnTheirWord(Ann, Day(50)), 0, "and she trusts them for the next");
    }

    [Test]
    public void WhoCanPayIsNotTrustedButPays()
    {
        var asks = Opened().Asks;
        asks.journal.Stands(City.place, 5);
        asks.VillageGives(Day(46), Dusk);
        asks.TakeTheCloth(Ann);
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 300);
        Assert.AreEqual(-1, asks.BeginOnTheirWord(Ann, Day(47)));
        Assert.Greater(asks.PayTheYard(Ann, Day(47)), 0);
    }

    [Test]
    public void ABookThatWillNotReadIsNotGivenTo()
    {
        var book = Opened();
        Assert.IsTrue(book.Reads);
        book.Take("asks 99\n", 1);
        Assert.IsFalse(book.Reads, "a newer game's book is held as it came");
        Assert.AreEqual("asks 99\n", book.Text);
    }

    [Test]
    public void TheClothIsNoBiggerThanTwoHandsAndItsCoinsLieInIt()
    {
        foreach (int coins in new[] { 3, 24, 72 })
            foreach (int seed in new[] { 1, 7, 42 })
            {
                var mesh = KitMesh.Of(GiftCloth.Of(coins, seed));
                Vector3 least = Vector3.one * 9f, most = Vector3.one * -9f;
                int corners = 0;
                foreach (var skin in mesh.skins)
                    foreach (var v in skin.vertices)
                    {
                        Assert.IsFalse(float.IsNaN(v.x + v.y + v.z));
                        least = Vector3.Min(least, v);
                        most = Vector3.Max(most, v);
                        corners++;
                    }
                Assert.Greater(corners, 100);
                Assert.Less(most.y, 0.02f, "it hangs from its peg");
                Assert.Greater(least.y, -0.34f);
                Assert.Less(Mathf.Max(most.x - least.x, most.z - least.z), 0.26f);
                Assert.Less(mesh.skins.Sum(s => s.triangles.Count) / 3, 5000);
                var laid = GiftCloth.CoinsAt(coins, seed);
                Assert.AreEqual(Mathf.Min(coins, GiftCloth.Shown), laid.Count);
                foreach (var (at, _) in laid) Assert.Less(new Vector2(at.x, at.z).magnitude + GiftCloth.CoinRound, GiftCloth.Round * 1.02f);
                Assert.IsTrue(mesh.skins.Any(s => s.look == CityLooks.Bronze && s.vertices.Count > 0), "coins one can see");
            }
    }
}
