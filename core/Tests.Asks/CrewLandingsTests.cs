// When a crew has landed where others live (CrewLandings): once a visit, not again by opening a save there, and again after an earlier save.
using NUnit.Framework;

public class CrewLandingsTests
{
    const int Village = 2;

    [Test]
    public void OnceAVisitAndAMinuteAwayIsNotAway()
    {
        var l = new CrewLandings();
        Assert.IsFalse(l.Lands(0, 0, 100.0));
        Assert.IsTrue(l.Lands(0, Village, 200.0));
        Assert.IsFalse(l.Lands(0, Village, 201.0));
        Assert.IsFalse(l.Lands(0, 0, 230.0));
        Assert.IsFalse(l.Lands(0, Village, 240.0));
        Assert.IsFalse(l.Lands(0, 0, 310.0));
        Assert.IsTrue(l.Lands(0, Village, 400.0));
    }

    [Test]
    public void OpeningASaveThereIsNoLandingAndSailingThereAfterAnEarlierSaveIs()
    {
        var l = new CrewLandings();
        Assert.IsFalse(l.Lands(0, Village, 5000.0), "the save was made there");
        l.Opened();
        Assert.IsFalse(l.Lands(0, 0, 1000.0), "an earlier save, at sea");
        Assert.IsTrue(l.Lands(0, Village, 4900.0));
    }
}
