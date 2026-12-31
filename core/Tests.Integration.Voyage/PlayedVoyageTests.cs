// The whole voyage played by the game's own rules (PlayedVoyage), from the raft on the waking island to the first morning at the new home, in worlds of their own, by a crew of two and a crew alone, at an ordinary pace and slowly, and saved, loaded and joined in every chapter.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class PlayedVoyageTests
{
    IslandWorld before;

    [OneTimeSetUp]
    public void TheSeaAsItIsInPlay()
    {
        IslandsKeptInTheCore.Use();
        before = SeaInPlay.Begins();
    }

    [OneTimeTearDown]
    public void AsItWas() => SeaInPlay.Ends(before);

    static PlayedVoyage Played(int seed, int players, PlayedPace pace, bool saves = false, ThreeSites three = null)
    {
        var v = new PlayedVoyage(seed, players, pace) { saves = saves, three = three };
        v.Wakes();
        v.EarnsTheShip();
        v.SailsForTheSong();
        v.StandsAtTheDoor();
        v.TheGreatStorm();
        v.CarriesEverybody();
        return Told(v);
    }

    static PlayedVoyage Told(PlayedVoyage v)
    {
        foreach (string line in v.log) TestContext.Out.WriteLine(line);
        foreach (var c in v.chapters) TestContext.Out.WriteLine($"CHAPTER|{v.seed}|{v.players}|{v.pace.name}|{c.name}|{c.began / 3600.0:0.00}|{c.ended / 3600.0:0.00}|{c.Doing}|{c.Waited}");
        TestContext.Out.WriteLine($"VOYAGE|{v.seed}|{v.players}|{v.pace.name}|{v.Hours:0.0}|{v.faults.Count} faults");
        return v;
    }

    [Test]
    public void FromTheRaftToTheCoinsForTheKeel()
    {
        var v = new PlayedVoyage(5, 2, PlayedPace.Ordinary) { saves = true };
        v.Wakes();
        v.EarnsTheKeel();
        Told(v);
        Assert.IsEmpty(v.faults, string.Join("\n", v.faults));
        Assert.Less(v.Hours, 3.0);
    }

    [Test]
    public void FromTheWholeSongToTheLastPicture()
    {
        var v = new PlayedVoyage(5, 2, PlayedPace.Ordinary) { saves = true };
        v.Wakes();
        v.EarnsTheKeel();
        v.HasHerAndTheSong();
        v.StandsAtTheDoor();
        v.TheGreatStorm();
        v.CarriesEverybody();
        Told(v);
        Assert.IsEmpty(v.faults, string.Join("\n", v.faults));
        Assert.IsFalse(double.IsNaN(v.picture));
    }

    const double LaterAtMost = 0.5, LatestAnywhere = 16.0;
    const int WhereHomeIsPoorest = 13;

    [Test]
    [Category("Long")]
    public void HerLaunchIsNoLaterForTheFirstEveningsOffers([Values(1, 2)] int players)
    {
        PlayedVoyage Ship(int world, bool asBefore)
        {
            var v = new PlayedVoyage(world, players, PlayedPace.Ordinary) { asBefore = asBefore };
            v.Wakes();
            v.EarnsTheShip();
            return v;
        }
        var all = (from world in Enumerable.Range(1, 5) from before in new[] { true, false } select (world, before)).Select(x => (x.world, x.before, v: Ship(x.world, x.before))).ToList();
        foreach (var (world, before, v) in all.OrderBy(x => (x.world, !x.before)))
        {
            TestContext.Out.WriteLine($"SHIP|{world}|{players}|{(before ? "before" : "now")}|{v.Hours:0.0}|{v.chapters.Find(c => c.name.StartsWith("the ship"))?.began / 3600.0:0.0}|{v.book.Asks.jobs} jobs|{string.Join("; ", v.faults)}");
            foreach (var c in v.chapters) TestContext.Out.WriteLine($"  {c.name}: {c.Doing}; waited {c.Waited}");
            Assert.IsEmpty(v.faults);
        }
        var poor = Ship(WhereHomeIsPoorest, false);
        TestContext.Out.WriteLine($"SHIP|{WhereHomeIsPoorest}|{players}|now|{poor.Hours:0.0}|{string.Join("; ", poor.faults)}");
        Assert.IsEmpty(poor.faults);
        Assert.Less(all.Where(x => !x.before).Select(x => x.v.Hours).Append(poor.Hours).Max(), LatestAnywhere);
        double Mean(bool before) => all.Where(x => x.before == before).Average(x => x.v.Hours);
        Assert.LessOrEqual(Mean(false), Mean(true) + LaterAtMost);
    }

    [Test]
    [Category("Long")]
    public void NineCrewsInTenHaveTheirShipByHourFifteen()
    {
        var hours = new List<double>();
        for (int world = 1; world <= 5; world++)
            for (int players = 1; players <= 2; players++)
            {
                var v = new PlayedVoyage(world, players, PlayedPace.Ordinary);
                v.Wakes();
                v.EarnsTheShip();
                Assert.IsEmpty(v.faults, $"world {world}, {players}: " + string.Join("\n", v.faults));
                hours.Add(v.Hours);
                TestContext.Out.WriteLine($"world {world}, {players} aboard: her launch at {v.Hours:0.0} h");
            }
        Assert.LessOrEqual(hours.Count(h => h > 15.0), 1, "later than hour 15");
    }

    [Test]
    [Category("Long")]
    public void FromTheRaftToTheLastPicture([Values(5, 1, 2, 3, 4)] int world, [Values(1, 2)] int players, [Values("ordinary", "slow")] string pace)
    {
        var v = Played(world, players, pace == "slow" ? PlayedPace.Slow : PlayedPace.Ordinary);
        Assert.IsEmpty(v.faults, string.Join("\n", v.faults));
        Assert.IsFalse(double.IsNaN(v.picture), "the last picture");
    }

    [Test]
    [Category("Long")]
    public void WithTheThreeCitiesOnTheWayItStillComesToTheLastPicture([Values(1, 2, 3, 4)] int world, [Values(1, 2)] int players, [Values("without", "near", "far")] string peak)
    {
        var v = Played(world, players, PlayedPace.Ordinary, three: peak == "without" ? null : ThreeCitiesPlaced.Of(world, peak == ThreeSites.Far));
        TestContext.Out.WriteLine(v.Counted());
        Assert.IsEmpty(v.faults, string.Join("\n", v.faults));
        Assert.IsFalse(double.IsNaN(v.picture), "the last picture");
        Assert.AreEqual(peak == "without" ? 0 : 3, v.stoodAt.Count, "each of the three stood in once");
    }

    [Test]
    [Category("Long")]
    public void SavedLoadedAndJoinedInEveryChapterItIsTheSameVoyage()
    {
        PlayedVoyage plain = Played(5, 2, PlayedPace.Ordinary), kept = Played(5, 2, PlayedPace.Ordinary, true);
        Assert.IsEmpty(kept.faults, string.Join("\n", kept.faults));
        CollectionAssert.AreEquivalent(kept.chapters.Select(c => c.name), kept.savedIn, "saved in every chapter");
        Assert.GreaterOrEqual(kept.saved, 2 * kept.chapters.Count, "at its border and inside it");
        CollectionAssert.AreEqual(plain.chapters.Select(c => c.name), kept.chapters.Select(c => c.name));
        foreach (var (a, b) in plain.chapters.Zip(kept.chapters)) Assert.AreEqual(a.began, b.began, 600.0, $"{a.name} begins at the same hour of play, but for asking again which city is next");
    }
}
