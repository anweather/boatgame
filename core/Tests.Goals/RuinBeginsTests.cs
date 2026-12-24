using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// When the great storm begins (RuinBegins, SongKeeping) and that it then comes as itself (RuiningStorm): never for a crew that has not heard the way or not stood at the Door, whatever sixty days bring; that same evening, after the song, for one that has both and is home, whichever it had first; never while nobody of the crew is ashore at home; also for one that has the whole song and has come home twice since and not gone; given once, kept in the save as the moment it was given, and its signs in their own order, the first within a minute.
public class RuinBeginsTests
{
    const int Yard = 11, Second = 12, Third = 13, Fourth = 14, Fifth = 15;

    static SongKeepingTests.Played Crew() => new(new[] { (Yard, 21000f), (Second, 52000f), (Third, 80000f), (Fourth, 95000f), (Fifth, 111000f) }, (a, b) => System.Math.Abs(a - b) * 10000f);

    static void Brings(SongKeepingTests.Played p, params int[] places)
    {
        foreach (int place in places)
        {
            p.Story.HeardThrough(place);
            p.Story.BundleAboard(place);
        }
    }

    static void AtTheDoor(SongKeepingTests.Played p)
    {
        p.AtSea();
        p.seen.atTheDoor = true;
        p.Step();
        p.AtSea();
    }

    static double Given(SongKeepingTests.Played p) => p.Story.StormGivenAt;

    [Test]
    public void ACrewThatNeverHearsTheWayNeverHasIt()
    {
        foreach (bool door in new[] { false, true })
        {
            var p = Crew();
            if (door) AtTheDoor(p);
            Brings(p, Yard, Second, Third);
            for (int day = 0; day < 60; day++)
            {
                if (day % 3 == 0) p.AtSea();
                p.Until(12f);
                p.AtHome();
                p.Until(21f);
                if (door || day < 3) Assert.AreEqual(0.0, Given(p), $"day {day}");
            }
        }
    }

    [Test]
    public void ItComesTheEveningTheyAreHomeToTellOfItWhicheverTheyHadFirst([Values] bool doorFirst)
    {
        var p = Crew();
        Brings(p, Yard, Third);
        if (doorFirst) AtTheDoor(p);
        Brings(p, Fourth);
        p.AtSea();
        p.Until(11f, true);
        p.AtHome();
        if (!doorFirst)
        {
            p.Until(21f);
            Assert.AreEqual(0.0, Given(p), "they know the way and have not gone");
            AtTheDoor(p);
            p.Until(11f, true);
            Assert.AreEqual(0.0, Given(p), "not while nobody is there to see it come");
            p.AtHome();
        }
        p.Until(18.5f, true);
        Assert.AreEqual(0.0, Given(p), "not before the evening");
        p.Until(19.2f);
        Assert.IsNotNull(p.keeping.told.fire);
        Assert.AreEqual(0.0, Given(p), "not into the song");
        p.Until(20.5f);
        Assert.Greater(Given(p), 0.0);
        double at = Given(p);
        p.Until(12f, true);
        p.AtSea();
        p.Until(12f);
        p.AtHome();
        p.Until(21f);
        Assert.AreEqual(at, Given(p), "given once, and the save has it");

        var pace = RuiningStorm.Begin(PaceSettings.Default, at);
        Assert.AreEqual(at, RuiningStorm.BegunAt(pace), 1.0);
        double was = double.NegativeInfinity;
        foreach (var sign in RuiningStorm.Signs)
        {
            double comes = RuiningStorm.ComesAt(sign, pace);
            Assert.GreaterOrEqual(comes, was);
            if (sign == RuinSign.Swell) Assert.LessOrEqual(comes - at, 60.0);
            was = comes;
        }
        var kept = PaceSettings.Of(pace.Record, pace.Kept());
        Assert.AreEqual(RuiningStorm.BegunAt(pace), RuiningStorm.BegunAt(kept), 1e-6, "read back between the signs it goes on");
    }

    [Test]
    public void ACrewWithTheWholeSongThatDoesNotGoHasItTheSecondTimeItComesHomeAgain()
    {
        var p = Crew();
        Brings(p, Yard, Second, Third, Fourth);
        var homes = new List<double>();
        for (int call = 0; call < 3; call++)
        {
            p.AtSea();
            p.Until(12f, true);
            p.AtHome();
            p.Until(21f);
            homes.Add(Given(p));
        }
        Assert.AreEqual(0.0, homes[0]);
        Assert.AreEqual(0.0, homes[1]);
        Assert.Greater(homes[2], 0.0);
    }

    [Test]
    public void RainAtTheFireDoesNotHoldItBackPastTheEvening()
    {
        var p = Crew();
        Brings(p, Yard, Third, Fifth);
        AtTheDoor(p);
        p.Until(12f);
        p.AtHome();
        p.seen.wet = true;
        p.Until(19.9f);
        Assert.AreEqual(0.0, Given(p));
        p.Until(20.2f);
        Assert.Greater(Given(p), 0.0);
    }
}
