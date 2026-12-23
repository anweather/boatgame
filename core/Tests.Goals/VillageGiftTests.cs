using NUnit.Framework;

// The village gives (#1655, VillageGift): not before a month and a half without a keel, nor before twelve days without a next piece; of an evening only; never a second while the first lies there, twice at most in a game, and never once the ship is afloat or where no ship can be ordered; the coins come out of the village's own chest, a chest that cannot spare a few gives none, and none is made or lost.
public class VillageGiftTests
{
    const int City = 7;

    static double Days(double n) => n * GameDay.Seconds;

    static (VillageGift gift, Shipyard yard, Settlement home) Begun() => (new VillageGift(), new Shipyard(City), Settlement.Home(1, 1, new[] { "coconut" }, new[] { "mullet" }));

    [Test]
    public void ItComesOnlyAfterLongWithoutAPiece()
    {
        var (gift, yard, _) = Begun();
        Assert.IsFalse(gift.Wanted(yard, Days(VillageGift.BeforeTheKeel - 1)));
        Assert.IsTrue(gift.Wanted(yard, Days(VillageGift.BeforeTheKeel)));
        yard.PaidByHand(Days(40));
        Assert.IsFalse(gift.Wanted(yard, Days(40 + VillageGift.BetweenPieces - 1)), "a piece paid for: they are not long without");
        Assert.IsTrue(gift.Wanted(yard, Days(40 + VillageGift.BetweenPieces)));
    }

    [Test]
    public void ACrewThatPaysAPieceEveryFewDaysNeverSeesOne()
    {
        var (gift, yard, _) = Begun();
        for (int day = 0, paid = 0; day < 80; day++)
        {
            Assert.IsFalse(gift.Wanted(yard, Days(day)), $"day {day}");
            if (day >= 38 && (day - 38) % 8 == 0 && paid++ < 5) yard.PaidByHand(Days(day));
        }
    }

    [Test]
    public void OfAnEveningOnly()
    {
        foreach (float hour in new[] { 0f, 6f, 12f, 17.9f, 22f }) Assert.IsFalse(VillageGift.Evening(hour), $"{hour}");
        foreach (float hour in new[] { 18f, 20f, 21.9f }) Assert.IsTrue(VillageGift.Evening(hour), $"{hour}");
    }

    [Test]
    public void OneLiesUntilItIsTakenAndThereAreTwoAtMost()
    {
        var (gift, yard, home) = Begun();
        var purse = new Hoard(HoardKind.Purse);
        int all = home.chest.coins;
        double now = Days(VillageGift.BeforeTheKeel);
        for (int k = 0; k < VillageGift.Most; k++)
        {
            Assert.IsTrue(gift.Wanted(yard, now));
            int laid = gift.Lay(home, home.chest.coins, now);
            Assert.AreEqual(home.people * VillageGift.FromEach, laid, "so many from everybody");
            Assert.IsTrue(gift.Lies);
            Assert.IsFalse(gift.Wanted(yard, now + Days(500)), "none beside one that lies there");
            Assert.AreEqual(laid, gift.Take(purse));
            Assert.AreEqual(0, gift.Take(purse), "and it is taken once");
            Assert.AreEqual(all, home.chest.coins + purse.coins + gift.cloth.coins);
            Assert.IsFalse(gift.Wanted(yard, now + Days(500)), "nor a second before a piece is paid for");
            now += Days(1);
            yard.PaidByHand(now);
            now += Days(VillageGift.BetweenPieces);
        }
        Assert.IsFalse(gift.Wanted(yard, now + Days(500)), "twice in a game and no more");
    }

    [Test]
    public void AVillageWithNothingToSpareGivesNothingAndIsAskedAgain()
    {
        var (gift, yard, home) = Begun();
        double now = Days(VillageGift.BeforeTheKeel);
        Assert.AreEqual(0, gift.Lay(home, VillageGift.LeastCoins - 1, now));
        Assert.AreEqual((0, false), (gift.given, gift.Lies));
        Assert.IsTrue(gift.Wanted(yard, now + Days(1)));
    }

    [Test]
    public void NoneOnceSheIsAfloatOrWhereNoShipIsBuilt()
    {
        var (gift, yard, _) = Begun();
        yard.launched = 1;
        Assert.IsFalse(gift.Wanted(yard, Days(500)));
        Assert.IsFalse(gift.Wanted(null, Days(500)));
        while (yard.PaidByHand(0.0)) { }
        yard.launched = 0;
        Assert.IsFalse(gift.Wanted(yard, Days(500)), "she is paid for whole");
        Assert.IsFalse(gift.Wanted(new Shipyard(City, null, null, YardOffers.Breaks("the hulks")), Days(500)));
    }
}
