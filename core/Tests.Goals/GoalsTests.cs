// The goals module (D25): asks move only on the deeds they count, in order, fail when late and pay once at the asker's place; a purse loses half when washed up and a chest nothing; a stall pays less for a glut that wears off; hirelings leave when owed too long; the board is the same for the same seed, place and day.
using System.Collections.Generic;
using NUnit.Framework;

public class GoalsTests
{
    sealed class Sea : IAskWorld
    {
        public IReadOnlyList<int> Near(int place, int most) => new[] { 1, 2, 3, 4 };
        public bool Charted(int place) => place == 2;
        public bool Sighted(int place) => place != 4;
        public bool Peopled(int place) => true;
        public string[] GoodsOf(int place) => place == 3 ? new[] { "timber", "resin" } : new[] { "coconut" };
        public string[] FishOf(int place) => new[] { "tuna" };
        public string[] BeastsOf(int place) => place == 3 ? new[] { "wolf" } : new string[0];
        public string[] WrecksOf(int place) => place == 2 ? new[] { "longship" } : new string[0];
        public float KmBetween(int a, int b) => a == b ? 0f : 6f * System.Math.Abs(a - b);
    }

    static Ask BringTen()
    {
        var a = new Ask { id = "t", archetype = "fetch", giver = 1, words = "Bring me 10 flax." };
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = "flax", where = 1, need = 10 });
        a.reward.coins = 45;
        a.reward.standing = 1;
        return a;
    }

    [Test]
    public void AFetchIsDoneByGivingEnoughAtTheAskersPlace()
    {
        var j = new Journal();
        var a = BringTen();
        Assert.IsTrue(j.Take(a, 0));
        j.Record(new Deed(DeedKind.Gave, "flax", 2, 10, 5));
        j.Record(new Deed(DeedKind.Gave, "timber", 1, 10, 6));
        Assert.AreEqual(AskState.Taken, a.state);
        j.Record(new Deed(DeedKind.Gave, "flax", 1, 6, 7));
        j.Record(new Deed(DeedKind.Gave, "flax", 1, 6, 8));
        Assert.AreEqual(AskState.Done, a.state);
        Assert.AreEqual(10, a.steps[0].done);
    }

    [Test, Category("Smoke")]
    public void StepsInOrderWaitTheirTurn()
    {
        var a = new Ask { id = "c", giver = 1 };
        a.steps.Add(new AskStep { kind = DeedKind.Got, what = "parcel", where = 1 });
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = "parcel", where = 2 });
        var j = new Journal();
        j.Take(a, 0);
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 1));
        Assert.AreEqual(0, a.steps[1].done);
        j.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 2));
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 3));
        Assert.AreEqual(AskState.Done, a.state);
    }

    [Test]
    public void ALateAskFailsAndPaysNothing()
    {
        var a = BringTen();
        a.until = 100;
        var j = new Journal();
        j.Take(a, 0);
        Assert.AreEqual(1, j.Lapse(101).Count);
        Assert.AreEqual(AskState.Failed, a.state);
        var chest = new Hoard(HoardKind.Chest);
        Assert.IsFalse(j.Claim(a, 1, chest));
        Assert.AreEqual(0, chest.coins);
    }

    [Test]
    public void ADoneAskPaysOnceAndOnlyAtTheAskersPlace()
    {
        var a = BringTen();
        var j = new Journal();
        j.Take(a, 0);
        j.Record(new Deed(DeedKind.Gave, "flax", 1, 10, 1));
        var purse = new Hoard(HoardKind.Purse);
        Assert.IsFalse(j.Claim(a, 2, purse));
        Assert.IsTrue(j.Claim(a, 1, purse));
        Assert.IsFalse(j.Claim(a, 1, purse));
        Assert.AreEqual(45, purse.coins);
        Assert.AreEqual(1, j.Standing(1));
    }

    [Test]
    public void APurseLosesHalfWhenWashedUpAndAChestNothing()
    {
        var purse = new Hoard(HoardKind.Purse) { coins = 11 };
        purse.Add("pearl", 3);
        var lost = purse.WashedUp();
        Assert.AreEqual(5, purse.coins);
        Assert.AreEqual(6, lost.coins);
        Assert.AreEqual(1, purse.Has("pearl"));
        Assert.AreEqual(2, lost.Has("pearl"));
        var chest = new Hoard(HoardKind.Chest) { coins = 11 };
        chest.WashedUp();
        Assert.AreEqual(11, chest.coins);
    }

    [Test]
    public void AStrongboxSunkLiesWholeInTheWreck()
    {
        var box = new Hoard(HoardKind.Strongbox) { coins = 90 };
        box.Add("lens", 1);
        var wreck = box.Sunk();
        Assert.AreEqual(0, box.coins);
        Assert.AreEqual(90, wreck.coins);
        Assert.AreEqual(1, wreck.Has("lens"));
    }

    [Test]
    public void MovingMoreThanThereIsMovesNothing()
    {
        var a = new Hoard(HoardKind.Purse) { coins = 5 };
        var b = new Hoard(HoardKind.Chest);
        Assert.IsFalse(a.MoveCoins(b, 6));
        Assert.AreEqual(5, a.coins);
        a.Add("salt", 2);
        Assert.IsFalse(a.MoveGood(b, "salt", 3));
        Assert.IsTrue(a.MoveGood(b, "salt", 2));
        Assert.AreEqual(0, a.Has("salt"));
        Assert.AreEqual(2, b.Has("salt"));
    }

    [Test]
    public void AGlutLowersThePriceAndWearsOff()
    {
        var stall = new Stall(1, 7, new[] { "coconut" });
        double now = 1000;
        int first = stall.Pays("timber", now);
        var hold = new Hoard(HoardKind.Strongbox);
        hold.Add("timber", 10);
        stall.Sell(hold, "timber", 10, now);
        Assert.Less(stall.Pays("timber", now), first);
        Assert.AreEqual(first, stall.Pays("timber", now + Stall.Day * 20));
        Assert.Less(stall.AsksFor("coconut"), stall.AsksFor("timber") / 4 + 2);
        Assert.Greater(stall.AsksFor("timber"), stall.Pays("timber", now + Stall.Day * 20));
    }

    [Test]
    public void AHirelingOwedTooLongLeaves()
    {
        var crew = new Crewing();
        var h = Crewing.ForHire(1, 3, 0, 0);
        crew.Hire(h, 0);
        var box = new Hoard(HoardKind.Strongbox) { coins = h.wage };
        Assert.AreEqual(0, crew.PayDay(box, Stall.Day).Count);
        Assert.AreEqual(0, box.coins);
        Assert.AreEqual(0, crew.PayDay(box, Stall.Day * 2.5).Count);
        Assert.AreEqual(1, crew.PayDay(box, Stall.Day * 4).Count);
        Assert.AreEqual(0, crew.hands.Count);
    }

    [Test]
    public void TenDocksATenthOfADayApartPayOneDaysWage()
    {
        var crew = new Crewing();
        var h = new Hireling { name = "Aru", knack = Knack.Rows, wage = 2 };
        crew.Hire(h, 0);
        var box = new Hoard(HoardKind.Strongbox) { coins = 100 };
        for (int k = 1; k <= 10; k++) crew.PayDay(box, Stall.Day * k / 10.0);
        Assert.AreEqual(100 - h.wage, box.coins);
        Assert.AreEqual(0, crew.Owed(Stall.Day));
    }

    [Test]
    public void APartOfABronzeIsOwedUntilItIsWhole()
    {
        var crew = new Crewing();
        var h = new Hireling { name = "Aru", knack = Knack.Rows, wage = 3 };
        crew.Hire(h, 0);
        var box = new Hoard(HoardKind.Strongbox) { coins = 100 };
        crew.PayDay(box, Stall.Day * 0.2);
        Assert.AreEqual(100, box.coins);
        crew.PayDay(box, Stall.Day * 0.5);
        Assert.AreEqual(99, box.coins);
        Assert.AreEqual(5, crew.Owed(Stall.Day * 2));
        crew.PayDay(box, Stall.Day * 2);
        Assert.AreEqual(100 - 6, box.coins);
    }

    [Test]
    public void TheBoardIsTheSameForTheSameDayAndChangesWithTheDay()
    {
        var sea = new Sea();
        var a = AskBoard.For(1, 1, 5, sea);
        var b = AskBoard.For(1, 1, 5, sea);
        Assert.AreEqual(AskBoard.Slots + AskPace.Default.nearAsks, a.Count);
        Assert.AreEqual(string.Join("|", a.ConvertAll(x => x.ToString())), string.Join("|", b.ConvertAll(x => x.ToString())));
        bool changed = false;
        for (int day = 6; day < 12 && !changed; day++)
            changed = string.Join("|", AskBoard.For(1, 1, day, sea).ConvertAll(x => x.ToString())) != string.Join("|", a.ConvertAll(x => x.ToString()));
        Assert.IsTrue(changed);
    }

    [Test]
    public void EveryArchetypeMakesAnAskThatCanBeDone()
    {
        var sea = new Sea();
        foreach (var kind in Archetype.All)
        {
            Ask ask = null;
            for (int day = 0; day < 40 && ask == null; day++) ask = kind.Make(new AskSeed(1, 1, day, 0), sea);
            Assert.IsNotNull(ask, kind.Id);
            var j = new Journal();
            j.Take(ask, ask.offered);
            foreach (var s in ask.steps) j.Record(new Deed(s.kind, s.what == AskStep.AnyThing ? "x" : s.what, s.where, s.need, ask.offered + 1));
            Assert.AreEqual(AskState.Done, ask.state, kind.Id);
            Assert.Greater(ask.reward.coins, 0, kind.Id);
            TestContext.Out?.WriteLine(ask.ToString());
        }
    }

    sealed class FewPeople : IAskWorld
    {
        public IReadOnlyList<int> Near(int place, int most) => new[] { 1, 2, 3, 4 };
        public bool Charted(int place) => true;
        public bool Sighted(int place) => true;
        public bool Peopled(int place) => place == 1 || place == 4;
        public string[] GoodsOf(int place) => new[] { "coconut" };
        public string[] FishOf(int place) => new[] { "tuna" };
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];
        public float KmBetween(int a, int b) => a == b ? 0f : 6f * System.Math.Abs(a - b);
    }

    static Ask CarryFrom1To2()
    {
        var a = new Ask { id = "c", archetype = "carry", giver = 1, onDelivery = true };
        a.steps.Add(new AskStep { kind = DeedKind.Got, what = "parcel", where = 1 });
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = "parcel", where = 2 });
        a.reward.coins = 30;
        a.reward.standing = 1;
        return a;
    }

    [Test]
    public void ACarryIsPaidWhereItIsDeliveredFromTheGiversChest()
    {
        var j = new Journal { deliveredStanding = 1 };
        var a = CarryFrom1To2();
        j.Take(a, 0);
        j.Record(new Deed(DeedKind.Got, "parcel", 1, 1, 1));
        j.Record(new Deed(DeedKind.Gave, "parcel", 2, 1, 2));
        var chest = new Hoard(HoardKind.Chest) { coins = 100 };
        var box = new Hoard(HoardKind.Strongbox);
        Assert.AreEqual(2, a.PaysAt);
        Assert.AreEqual(-1, j.Claim(a, 1, box, chest), "not back at the giver");
        Assert.AreEqual(30, j.Claim(a, 2, box, chest), "at the far end");
        Assert.AreEqual(70, chest.coins);
        Assert.AreEqual(1, j.Standing(1), "the giver's standing");
        Assert.AreEqual(1, j.Standing(2), "and the place it was delivered to");
        var old = CarryFrom1To2();
        old.onDelivery = false;
        Assert.AreEqual(1, old.PaysAt, "an ask not paid on delivery is paid back at its giver");
    }

    [Test]
    public void StandingCountsTimesWhatTheJournalIsToldWhenPaid()
    {
        var j = new Journal { standingTimes = 2f };
        var a = BringTen();
        j.Take(a, 0);
        j.Record(new Deed(DeedKind.Gave, "flax", 1, 10, 1));
        j.Claim(a, 1, new Hoard(HoardKind.Purse));
        j.standingTimes = 1f;
        Assert.AreEqual(2, j.Standing(1), "standing earned in the canoe counts double, and keeps what it was worth when paid");
    }

    [Test]
    public void ACarryOrAFerryGoesOnlyWherePeopleLive()
    {
        var w = new FewPeople();
        int made = 0;
        for (int day = 0; day < 200; day++)
            foreach (var kind in new Archetype[] { new CarryAsk(), new FerryAsk() })
            {
                var a = kind.Make(new AskSeed(1, 1, day, 0), w);
                if (a == null) continue;
                made++;
                Assert.IsTrue(w.Peopled(a.steps[a.steps.Count - 1].where), a.ToString());
                Assert.IsTrue(a.onDelivery);
                Assert.AreEqual(a.steps[a.steps.Count - 1].where, a.PaysAt);
            }
        Assert.Greater(made, 100);
    }

    [Test]
    public void TheBoardOffersMoreAsksLyingWithinARaftsReach()
    {
        var sea = new Sea();
        var none = new AskPace { nearAsks = 0 };
        int gathers = 0, near = 0;
        for (int day = 0; day < 60; day++)
        {
            var plain = AskBoard.For(1, 1, day, sea, AskBoard.Slots, none);
            var board = AskBoard.For(1, 1, day, sea);
            for (int k = 0; k < plain.Count; k++) Assert.AreEqual(plain[k].ToString(), board[k].ToString(), "the first asks are as before");
            Assert.LessOrEqual(board.Count, plain.Count + AskPace.Default.nearAsks);
            for (int k = plain.Count; k < board.Count; k++)
            {
                near++;
                if (board[k].archetype == "gather") gathers++;
                foreach (var st in board[k].steps)
                    if (st.where >= 0) Assert.LessOrEqual(sea.KmBetween(1, st.where), AskPace.Default.nearKm, board[k].ToString());
            }
        }
        Assert.Greater(near, 60 * 2);
        Assert.Greater(gathers, 0);
    }

    [Test]
    public void AGatherIsDoneOnTheGiversOwnShore()
    {
        Ask a = null;
        for (int day = 0; day < 40 && a == null; day++) a = new GatherAsk().Make(new AskSeed(1, 1, day, 0), new Sea());
        Assert.IsNotNull(a);
        Assert.AreEqual(1, a.steps[0].where);
        Assert.AreEqual(1, a.steps[1].where);
        Assert.AreEqual(DeedKind.Got, a.steps[0].kind);
        var j = new Journal();
        j.Take(a, a.offered);
        foreach (var s in a.steps) j.Record(new Deed(s.kind, s.what, s.where, s.need, a.offered + 1));
        Assert.AreEqual(AskState.Done, a.state);
        Assert.Greater(a.reward.coins, Goods.Value(a.steps[0].what) * a.steps[0].need, "pays the goods and the minutes gathering them");
    }
}
