// The people of every city made land first through a day (#1794), as a player finds them: next to nobody in the water where no boards are, no crowd shoulder to shoulder at a pier's end or a slip, and a market with people in it at noon. No switch is given here, so the stilt city has fewer walks laid than in the game, where 24 in a thousand stand close.
using NUnit.Framework;

[TestFixture, NonParallelizable]
public sealed class FolkStandWellTests
{
    [SetUp]
    public void HandedIn() => LandFirstStands.HandIn();

    [TearDown]
    public void TakenBack() => LandFirst.By = null;

    [TestCase("chalk", 1, 0.01f), TestCase("cone", 1, 0.01f), TestCase("cliff", 1, 0.01f), TestCase("giant", 1, 0.045f), TestCase("hulks", 1, 0.08f), TestCase("stilt", 26, 0.045f), TestCase("bone", 26, 0.01f), TestCase("grid", 8, 0.01f), TestCase("caps", 12, 0.03f)]
    public void NobodyStandsInTheWaterOrInACrowdAndTheMarketIsLivedIn(string kind, int world, float crowded)
    {
        var s = new LandFirstStands(kind, world);
        var read = new FolkRead(s.plan, s.shape, world);
        TestContext.Out.WriteLine(read.Said());
        Assert.Greater(read.seen, 500);
        Assert.LessOrEqual(read.wet, 4, read.Said());
        Assert.LessOrEqual(read.crowded, read.seen * crowded, read.Said());
        Assert.GreaterOrEqual(read.noonAtTheMarket, 15, read.Said());
    }
}
