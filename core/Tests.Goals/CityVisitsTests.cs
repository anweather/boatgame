using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// What somebody says on the second and the fifth visit (CityVisits): every line once, two a visit, nothing said that is not so by the book, and a friend's machine and the keeper's come to the same book whoever was spoken to.
public class CityVisitsTests
{
    static List<string> Stay(CityBook b, FarTown town, double day)
    {
        b.There(town, day);
        var said = new List<string>();
        while (CityVisits.Says(b, town, day) is { } l) said.Add(l.id);
        return said;
    }

    [Test]
    public void EveryLineIsOnceInAWorldAndTwoAVisit()
    {
        foreach (var town in new[] { FarTown.Peak, FarTown.Hollow })
        {
            var b = new CityBook();
            var all = new List<string>();
            for (int v = 0; v < 20; v++)
            {
                double day = 3.0 + v * 12.0;
                b.There(town, day);
                if (v % 2 == 0) foreach (var w in CityWants.Of(town)) b.Lay(town, w.thing, day, "ann");
                if (v > 0) b.Gave(town, b.Due(town));
                var said = Stay(b, town, day);
                Assert.LessOrEqual(said.Count, CityVisits.AVisit);
                all.AddRange(said);
            }
            Assert.AreEqual(all.Count, all.Distinct().Count());
            Assert.Greater(all.Count, 6, $"{town}");
        }
        Assert.IsEmpty(Stay(new CityBook(), FarTown.Deep, 3.0), "nobody speaks under the sea");
    }

    [Test]
    public void TheFirstVisitNamesOneLackTheSecondKnowsOneAndTheFifthSaysSo()
    {
        var b = new CityBook();
        Assert.IsEmpty(Stay(b, FarTown.Peak, 2.0), "the first time nobody says a word, somebody opens both hands");
        b.Lay(FarTown.Peak, Brought.Fish, 2.0, "ann");
        b.Lay(FarTown.Peak, Brought.Fish, 2.0, "ben");
        b.Gave(FarTown.Peak, TownGift.Kite);
        Assert.AreEqual(new[] { "kite" }, Stay(b, FarTown.Peak, 2.1), "the same visit, and what was given is spoken of");
        Assert.AreEqual(new[] { "again", "fire" }, Stay(b, FarTown.Peak, 9.0));
        Assert.AreEqual(new[] { "early", "salt" }, Stay(b, FarTown.Peak, 18.0));
        Assert.AreEqual(new[] { "long", "timber" }, Stay(b, FarTown.Peak, 60.0));
        Assert.AreEqual("five", Stay(b, FarTown.Peak, 66.0)[0]);
    }

    [Test]
    public void NothingIsSaidThatIsNotSo()
    {
        var b = new CityBook();
        for (int v = 0; v < 12; v++) Stay(b, FarTown.Peak, 2.0 + 3.0 * v);
        CollectionAssert.IsNotSubsetOf(new[] { "again" }, b.Of(FarTown.Peak).said);
        foreach (string id in new[] { "fire", "cloth", "early", "bench", "rope", "long", "kite" }) Assert.IsFalse(b.Of(FarTown.Peak).said.Contains(id), id);
    }

    [Test]
    public void TheCityInTheCaveWondersAboutTheOneAboveTheCloudsUntilSomebodyHasBeenThere()
    {
        static List<string> Stays(CityBook b, FarTown town, double day)
        {
            b.There(town, day);
            var said = new List<string>();
            while (CityVisits.Says(b, town, day, true) is { } l) said.Add(l.id);
            return said;
        }
        var b = new CityBook();
        CollectionAssert.DoesNotContain(Stays(b, FarTown.Hollow, 2.0), "wash");
        CollectionAssert.Contains(Stays(b, FarTown.Hollow, 9.0), "wash");
        CollectionAssert.DoesNotContain(Stays(b, FarTown.Hollow, 15.0), "washed", "nobody has been up there");
        Stays(b, FarTown.Peak, 22.0);
        var text = CityBookText.Of(b);
        var friend = new CityBook();
        CityBookText.Into(friend, text);
        CollectionAssert.Contains(Stays(b, FarTown.Hollow, 30.0), "washed");
        CollectionAssert.Contains(Stays(friend, FarTown.Hollow, 30.0), "washed");
        CollectionAssert.DoesNotContain(Stays(b, FarTown.Hollow, 40.0), "washed", "once");

        var been = new CityBook();
        Stays(been, FarTown.Peak, 2.0);
        for (int v = 0; v < 6; v++) Assert.IsFalse(Stays(been, FarTown.Hollow, 9.0 + 6.0 * v).Exists(l => l.StartsWith("wash")), "who has been there is not asked");
        var off = new CityBook();
        for (int v = 0; v < 6; v++) Assert.IsFalse(Stay(off, FarTown.Hollow, 9.0 + 6.0 * v).Exists(l => l.StartsWith("wash")), "off, nothing is said that was not before");
    }

    [Test]
    public void EachLineIsShortAndNamesNoTask()
    {
        Assert.AreEqual(CityVisits.All.Length, CityVisits.All.Select(l => l.town + l.id).Distinct().Count());
        foreach (var l in CityVisits.All)
        {
            Assert.LessOrEqual(l.words.Length, 82, l.words);
            foreach (string never in new[] { "bring us", "please bring", "you must", "need you to", "It will hold", "dead" }) StringAssert.DoesNotContain(never, l.words);
        }
    }

    [Test]
    public void AFriendSpokenToAloneTellsTheKeeper()
    {
        CityBook keeper = new(), friend = new();
        keeper.There(FarTown.Hollow, 3.0);
        keeper.There(FarTown.Hollow, 5.0);
        CityBookText.Into(friend, CityBookText.Of(keeper));
        var line = CityVisits.Says(friend, FarTown.Hollow, 5.0);
        Assert.IsTrue(keeper.Heard(CityBook.Word("said", FarTown.Hollow, line.id)));
        Assert.IsTrue(keeper.Heard(CityBook.Word("did", FarTown.Hollow, "chair")));
        friend.Did(FarTown.Hollow, "chair");
        Assert.AreEqual(CityBookText.Of(keeper), CityBookText.Of(friend));
        foreach (string torn in new[] { null, "", "said", "said 9 x", "said 11 x", "told 1 x" }) Assert.IsFalse(keeper.Heard(torn), torn);
    }

    [Test]
    public void ALampForEachVisitOnceTheyHaveAFlame()
    {
        var b = new CityBook();
        b.There(FarTown.Deep, 1.0);
        Assert.AreEqual(0, CityVisits.Lamps(b));
        b.Lay(FarTown.Deep, Brought.Flame, 1.0, "ann");
        for (int v = 1; v < 9; v++)
        {
            Assert.AreEqual(System.Math.Min(v, 5), CityVisits.Lamps(b));
            b.There(FarTown.Deep, 1.0 + 4.0 * v);
        }
    }
}
