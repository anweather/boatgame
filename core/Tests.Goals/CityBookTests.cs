using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// The crew's book of the three far towns (CityBook, CityWants, CityMarks, SeaTook): what is laid down is taken while there is room, what it changes, what is given for it and once, which wreck a hand under the sea points to, and all of it the same again out of its text.
public class CityBookTests
{
    static CityBook Peaked(int fish, double day = 10.0)
    {
        var b = new CityBook();
        b.There(FarTown.Peak, day);
        for (int k = 0; k < fish; k++) b.Lay(FarTown.Peak, Brought.Fish, day, "ann");
        return b;
    }

    [Test]
    public void AVisitIsCountedOnceUntilOneHasBeenAway()
    {
        var b = new CityBook();
        Assert.IsTrue(b.There(FarTown.Hollow, 4.0));
        Assert.IsFalse(b.There(FarTown.Hollow, 4.2));
        Assert.IsFalse(b.There(FarTown.Hollow, 4.6), "still there: she was last seen at 4.2");
        Assert.IsTrue(b.There(FarTown.Hollow, 9.0));
        Assert.AreEqual(2, b.Of(FarTown.Hollow).visits);
        Assert.AreEqual(4.0, b.Of(FarTown.Hollow).first);
    }

    [Test]
    public void OneFishIsThanksAndTwoAreAKite()
    {
        Assert.AreEqual(TownGift.None, Peaked(1).Due(FarTown.Peak));
        var b = Peaked(2);
        Assert.AreEqual(TownGift.Kite, b.Due(FarTown.Peak));
        b.Gave(FarTown.Peak, TownGift.Kite);
        Assert.AreEqual(TownGift.None, b.Due(FarTown.Peak), "one kite, not one for every fish");
    }

    [Test]
    public void TheRackFillsIsEatenAndHasRoomAgainAndTheFireBurnsOn()
    {
        var b = Peaked(12);
        Assert.AreEqual(8, b.OnRack(FarTown.Peak, Brought.Fish, 10.0), "a full rack takes no ninth");
        Assert.IsFalse(b.RoomFor(FarTown.Peak, Brought.Fish, 10.0));
        Assert.AreEqual(6, CityMarks.Of(b, FarTown.Peak, 13.0).fish);
        var later = CityMarks.Of(b, FarTown.Peak, 60.0);
        Assert.AreEqual(0, later.fish);
        Assert.IsTrue(later.oilFire, "what one sees from the sea the next time stays");
        Assert.IsTrue(b.Lay(FarTown.Peak, Brought.Fish, 60.0, "ben"));
        Assert.AreEqual(1, b.OnRack(FarTown.Peak, Brought.Fish, 60.0));
    }

    [Test]
    public void EveryWantIsForOneTownAndNoTownTakesWhatItDoesNotWant()
    {
        var b = new CityBook();
        Assert.IsFalse(b.Lay(FarTown.Peak, Brought.Flame, 1.0, "ann"));
        Assert.IsFalse(b.Lay(FarTown.Deep, Brought.Timber, 1.0, "ann"));
        foreach (FarTown t in System.Enum.GetValues(typeof(FarTown)))
        {
            Assert.AreEqual(1, CityWants.Of(t).Count(w => w.shownFrom == 1), $"{t}: one empty place on the first visit, no list");
            Assert.AreEqual(1, CityWants.Of(t).Count(w => w.shownFrom == 1 && w.gives != TownGift.None), $"{t}: and it is answered");
        }
    }

    [Test]
    public void TheHollowsTimberIsALampThenAStageThenABoat()
    {
        var b = new CityBook();
        CityMarks After(int logs)
        {
            while (b.Count(FarTown.Hollow, Brought.Timber) < logs) Assert.IsTrue(b.Lay(FarTown.Hollow, Brought.Timber, 5.0, "ann"));
            return CityMarks.Of(b, FarTown.Hollow, 5.0);
        }
        Assert.IsFalse(After(0).gateLamp);
        Assert.IsTrue(After(1).gateLamp);
        Assert.AreEqual(0, After(1).stagePlanks);
        Assert.AreEqual(CityMarks.PlanksALog, After(2).stagePlanks);
        Assert.IsFalse(After(5).boat);
        Assert.IsTrue(After(6).boat);
        Assert.IsFalse(b.Lay(FarTown.Hollow, Brought.Timber, 5.0, "ann"));
    }

    [Test]
    public void TheNutSproutsAndGrowsOnWhileNobodyIsThere()
    {
        var b = new CityBook();
        b.Lay(FarTown.Hollow, Brought.Nut, 20.0, "ann");
        float High(double day) => CityMarks.Of(b, FarTown.Hollow, day).palmHigh;
        Assert.AreEqual(0f, High(21.0));
        Assert.That(High(27.0), Is.InRange(0.3f, 0.6f), "knee high after a week");
        Assert.That(High(80.0), Is.InRange(2f, 3f), "over one's head after two months");
        for (double d = 20.0; d < 300.0; d += 1.0) Assert.LessOrEqual(High(d), High(d + 1.0));
        Assert.Less(High(1000.0), 3.7f);
        Assert.AreEqual(1, CityMarks.Of(b, FarTown.Hollow, 27.0).palms);
    }

    [Test]
    public void OnlyWhatIsGoodIsTaken()
    {
        double keeps = Goods.FreshFishMinutes * 60.0;
        Assert.IsTrue(CityWants.GoodEnough(Brought.Fish, 0.0, keeps - 1.0, false, false));
        Assert.IsFalse(CityWants.GoodEnough(Brought.Fish, 0.0, keeps + 1.0, false, false));
        Assert.IsFalse(CityWants.GoodEnough(Brought.Flame, 0.0, 0.0, false, false), "a lamp that went out on the way down is a lamp, not a flame");
        Assert.IsTrue(CityWants.GoodEnough(Brought.Flame, 0.0, 0.0, true, false));
        Assert.IsFalse(CityWants.GoodEnough(Brought.Salt, 0.0, 0.0, false, true));
    }

    static readonly List<LostThere> Lost = new()
    {
        new LostThere { key = 1, x = 9000f, z = 0f },
        new LostThere { key = 2, x = 4000f, z = 0f },
        new LostThere { key = 3, x = 90000f, z = 0f, own = true, day = 30.0 },
        new LostThere { key = 4, x = 31000f, z = 0f },
    };

    static CityBook Lit()
    {
        var b = new CityBook();
        b.There(FarTown.Deep, 40.0);
        b.Lay(FarTown.Deep, Brought.Flame, 40.0, "ann");
        return b;
    }

    [Test]
    public void AHandOnTheRimPointsToOnesOwnShipThenToTheNearestWreckOneAtATime()
    {
        Assert.IsNull(SeaTook.Asked(new CityBook(), Lost, 0f, 0f, 40.0), "nobody down there knows this crew yet");
        var b = Lit();
        Assert.AreEqual(3, SeaTook.Asked(b, Lost, 0f, 0f, 40.0).key);
        Assert.AreEqual(3, SeaTook.Asked(b, Lost, 0f, 0f, 48.0).key, "the same until somebody has been there");
        Assert.IsFalse(SeaTook.Comes(b, 89000f, 0f));
        Assert.IsTrue(SeaTook.Comes(b, 90010f, 0f));
        Assert.AreEqual(2, SeaTook.Asked(b, Lost, 0f, 0f, 50.0).key);
        SeaTook.Comes(b, 4000f, 0f);
        Assert.AreEqual(1, SeaTook.Asked(b, Lost, 0f, 0f, 52.0).key);
        SeaTook.Comes(b, 9000f, 0f);
        Assert.IsNull(SeaTook.Asked(b, Lost, 0f, 0f, 53.0), "31 km off is farther than they go");
    }

    [Test]
    public void AShipFullOfWaterLosesHerStrongboxOnceAndASlopLosesNothing()
    {
        var full = new ShipFull();
        int lost = 0;
        void For(float seconds, float fill)
        {
            for (float t = 0f; t < seconds; t += 0.1f)
                if (full.Loses(fill >= 0.95f, fill, 0.1f)) lost++;
        }
        for (int k = 0; k < 5; k++)
        {
            For(ShipFull.GoneAfter - 2f, 1f);
            For(1f, 0.8f);
        }
        Assert.AreEqual(0, lost, "bailed in time, five times");
        For(300f, 1f);
        For(5f, 0.7f);
        For(300f, 1f);
        Assert.AreEqual(1, lost, "once, while she is not bailed out");
        For(5f, 0.3f);
        For(60f, 1f);
        Assert.AreEqual(2, lost);
    }

    [Test]
    public void TheStrongboxComesBackTheMorningAfterAWholeDay()
    {
        var b = Lit();
        SeaTook.WentDown(b, 7, 40.3);
        SeaTook.WentDown(b, 70, 55.0);
        Assert.AreEqual(41.0, SeaTook.DayOf(b, 7));
        Assert.AreEqual(55.0, SeaTook.DayOf(b, 70));
        var box = new LostThere { key = -7, own = true, day = SeaTook.DayOf(b, 7) };
        Assert.IsFalse(SeaTook.Brings(b, box, 41.25, 6f));
        Assert.IsTrue(SeaTook.Brings(b, box, 42.25, 6f));
        Assert.IsFalse(SeaTook.Brings(b, box, 42.5, 12f), "by morning only");
        Assert.IsFalse(SeaTook.Brings(new CityBook(), box, 42.25, 6f), "not for a crew they do not know");
    }

    [Test]
    public void EachGaleTearsTheClothOnceADayAndThreeAreCounted()
    {
        var b = new CityBook();
        Assert.IsFalse(CityMarks.Torn(b, 3.0), "no cloth hangs yet");
        while (!b.Enough(FarTown.Peak, Brought.Salt)) Assert.IsTrue(b.Lay(FarTown.Peak, Brought.Salt, 3.0, "ann"));
        for (int k = 0; k < 9; k++) CityMarks.Torn(b, 4.0 + k * 0.1);
        Assert.AreEqual(1, CityMarks.Of(b, FarTown.Peak, 5.0).tears);
        for (int day = 5; day < 12; day++) CityMarks.Torn(b, day);
        Assert.AreEqual(CityMarks.GalesCounted, CityMarks.Of(b, FarTown.Peak, 12.0).tears);
    }

    [Test]
    public void OneLampStandsOverItByNightAndGoesWhenSomebodyCame()
    {
        var b = Lit();
        SeaTook.Asked(b, Lost.Take(2).ToList(), 0f, 0f, 40.0);
        Assert.IsTrue(SeaTook.LampOver(b, 2000f, 0f, true, 1f));
        Assert.IsFalse(SeaTook.LampOver(b, 2000f, 0f, false, 1f));
        Assert.IsFalse(SeaTook.LampOver(b, 1000f, 0f, true, 1f));
        Assert.AreEqual(90f, SeaTook.Bearing(b.shown, 0f, 0f), 0.01f);
        SeaTook.Comes(b, 4000f, 0f);
        Assert.IsFalse(SeaTook.LampOver(b, 3900f, 0f, true, 1f));
    }

    [Test]
    public void TheStrongboxComesTheMorningAfterADay()
    {
        var chest = Lost[2];
        Assert.IsFalse(SeaTook.Brings(Lit(), chest, 30.5, 6f));
        Assert.IsFalse(SeaTook.Brings(Lit(), chest, 41.5, 12f));
        Assert.IsTrue(SeaTook.Brings(Lit(), chest, 41.25, 6f));
        Assert.IsFalse(SeaTook.Brings(new CityBook(), chest, 41.25, 6f));
    }

    [Test]
    public void TheBookReadsBackWhole()
    {
        var b = Lit();
        b.There(FarTown.Peak, 12.25);
        b.Lay(FarTown.Peak, Brought.Fish, 12.3, "Ann of the bay");
        b.Gave(FarTown.Peak, TownGift.Kite);
        b.Did(FarTown.Peak, "rope");
        b.Says(FarTown.Peak, "again");
        SeaTook.Asked(b, Lost, 0f, 0f, 40.0);
        var read = new CityBook();
        Assert.AreEqual(CityBookText.ReadAs.Read, CityBookText.Into(read, CityBookText.Of(b)));
        Assert.AreEqual(CityBookText.Of(b), CityBookText.Of(read));
        Assert.AreEqual("Ann_of_the_bay", read.LaidAt(FarTown.Peak, Brought.Fish).by);
        Assert.AreEqual(3, read.shown.key);
    }

    [Test]
    public void WhatWasDoneForATownNobodyHasCountedAVisitToIsInTheTextToo()
    {
        var b = new CityBook();
        SeaTook.WentDown(b, 3, 11.2);
        b.Heard(CityBook.Word("did", FarTown.Peak, "rope"));
        var read = new CityBook();
        CityBookText.Into(read, CityBookText.Of(b));
        Assert.AreEqual(12.0, SeaTook.DayOf(read, 3), "the day the strongbox went down");
        Assert.IsTrue(read.Of(FarTown.Peak).deeds.Contains("rope"), "a friend's deed told to a host who has not been there");
        Assert.AreEqual(0, read.Of(FarTown.Peak).visits);
        Assert.IsTrue(read.There(FarTown.Peak, 20.0), "and the first visit is still the first");
        Assert.AreEqual(1, read.Of(FarTown.Peak).visits);
        Assert.AreEqual(20.0, read.Of(FarTown.Peak).first);
    }

    [Test]
    public void ATornTextIsAnEmptyBookAndANewerOneSaysSo()
    {
        var b = new CityBook();
        Assert.AreEqual(CityBookText.ReadAs.Empty, CityBookText.Into(b, ""));
        Assert.AreEqual(CityBookText.ReadAs.Newer, CityBookText.Into(b, "towns 99\n"));
        foreach (string torn in new[] { "tow", "towns 1\ncame 0", "towns 1\nlaid 0 77 1 1 0 0 x", "towns 1\ncame 9 1 0 0", "towns 1\ncame 0 1 NaN 0", "towns 1\nshown 1 2" })
        {
            Assert.AreEqual(CityBookText.ReadAs.WillNotRead, CityBookText.Into(b, torn), torn);
            Assert.AreEqual("towns 1\n", CityBookText.Of(b));
        }
    }

    [Test]
    public void HowFarADaysDeedHadComeIsInTheSaveAndNotToldToFriends()
    {
        var b = new CityBook();
        Assert.AreEqual(CityBookText.Of(b), CityBookText.Of(b, true), "with none the text is as before");
        b.Keeps("rope", "4|host|player 77");
        b.Keeps("chair", "1 4 -1 0.5");
        Assert.AreEqual("towns 1\n", CityBookText.Of(b));
        var read = new CityBook();
        Assert.AreEqual(CityBookText.ReadAs.Read, CityBookText.Into(read, CityBookText.Of(b, true)));
        Assert.AreEqual("4|host|player 77", read.days["rope"]);
        Assert.AreEqual("1 4 -1 0.5", read.days["chair"]);
        b.Keeps("rope", "");
        Assert.AreEqual(1, b.days.Count);
        CityBookText.Into(b, "");
        Assert.IsEmpty(b.days);
    }
}
