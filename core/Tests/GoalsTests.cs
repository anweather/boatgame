// The goals module (D23): asks move only on the deeds they count, in order, fail when late and pay once at the asker's place; a purse loses half when washed up and a chest nothing; a stall pays less for a glut that wears off; hirelings leave when owed too long; the board is the same for the same seed, place and day.
using System.Collections.Generic;
using NUnit.Framework;

public class GoalsTests
{
    sealed class Sea : IAskWorld
    {
        public IReadOnlyList<int> Near(int place, int most) => new[] { 1, 2, 3, 4 };
        public bool Charted(int place) => place == 2;
        public bool Sighted(int place) => place != 4;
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
        a.reward.cowries = 45;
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

    [Test]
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
        Assert.AreEqual(0, chest.cowries);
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
        Assert.AreEqual(45, purse.cowries);
        Assert.AreEqual(1, j.Standing(1));
    }

    [Test]
    public void APurseLosesHalfWhenWashedUpAndAChestNothing()
    {
        var purse = new Hoard(HoardKind.Purse) { cowries = 11 };
        purse.Add("pearl", 3);
        var lost = purse.WashedUp();
        Assert.AreEqual(5, purse.cowries);
        Assert.AreEqual(6, lost.cowries);
        Assert.AreEqual(1, purse.Has("pearl"));
        Assert.AreEqual(2, lost.Has("pearl"));
        var chest = new Hoard(HoardKind.Chest) { cowries = 11 };
        chest.WashedUp();
        Assert.AreEqual(11, chest.cowries);
    }

    [Test]
    public void AStrongboxSunkLiesWholeInTheWreck()
    {
        var box = new Hoard(HoardKind.Strongbox) { cowries = 90 };
        box.Add("lens", 1);
        var wreck = box.Sunk();
        Assert.AreEqual(0, box.cowries);
        Assert.AreEqual(90, wreck.cowries);
        Assert.AreEqual(1, wreck.Has("lens"));
    }

    [Test]
    public void MovingMoreThanThereIsMovesNothing()
    {
        var a = new Hoard(HoardKind.Purse) { cowries = 5 };
        var b = new Hoard(HoardKind.Chest);
        Assert.IsFalse(a.MoveCowries(b, 6));
        Assert.AreEqual(5, a.cowries);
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
        var box = new Hoard(HoardKind.Strongbox) { cowries = h.wage };
        Assert.AreEqual(0, crew.PayDay(box, Stall.Day).Count);
        Assert.AreEqual(0, box.cowries);
        Assert.AreEqual(0, crew.PayDay(box, Stall.Day * 2.5).Count);
        Assert.AreEqual(1, crew.PayDay(box, Stall.Day * 4).Count);
        Assert.AreEqual(0, crew.hands.Count);
    }

    [Test]
    public void TheBoardIsTheSameForTheSameDayAndChangesWithTheDay()
    {
        var sea = new Sea();
        var a = AskBoard.For(1, 1, 5, sea);
        var b = AskBoard.For(1, 1, 5, sea);
        Assert.AreEqual(AskBoard.Slots, a.Count);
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
            Assert.Greater(ask.reward.cowries, 0, kind.Id);
            TestContext.Out?.WriteLine(ask.ToString());
        }
    }
}
