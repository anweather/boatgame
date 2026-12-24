// The whole voyage played by the game's own rules (PlayedVoyage), from the raft on the waking island on.
using NUnit.Framework;

public class PlayedVoyageTests
{
    [Test]
    [Category("Long")]
    public void ACrewHasItsShip([Values(1, 2)] int players)
    {
        var v = new PlayedVoyage(5, players, PlayedPace.Ordinary);
        v.Wakes();
        v.EarnsTheShip();
        v.SailsForTheSong();
        v.StandsAtTheDoor();
        v.TheGreatStorm();
        v.CarriesEverybody();
        foreach (string line in v.log) TestContext.Out.WriteLine(line);
        foreach (var c in v.chapters) TestContext.Out.WriteLine($"{c.name}: {c.began / 3600.0:0.00} to {c.ended / 3600.0:0.00}; {c.Doing}; waited {c.Waited}");
        Assert.IsEmpty(v.faults, string.Join("\n", v.faults));
    }
}
