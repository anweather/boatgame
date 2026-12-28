// One floor at each place (#1794): the streets and squares of every city made land first, laid in its own world with every street paved (more than the game does: it leaves the side streets of all but the chalk city of earth), have the paving that owns a spot lying there at every spot, a second one over it almost nowhere, and next to nothing left open where two streets end on each other.
using NUnit.Framework;

[TestFixture, NonParallelizable]
public sealed class OneFloorTests
{
    const float TwiceMost = 0.01f, BareMost = 0.00002f, CornersMost = 0.003f;

    [SetUp]
    public void HandedIn() => LandFirstStands.HandIn();

    [TearDown]
    public void TakenBack() => LandFirst.By = null;

    [TestCase("chalk", 1), TestCase("cone", 1), TestCase("cliff", 1), TestCase("bone", 26), TestCase("grid", 8)]
    public void EverySpotOfACitysFloorIsPavedOnce(string kind, int world)
    {
        var s = new LandFirstStands(kind, world);
        var read = new FloorsRead(s.plan, s.shape);
        TestContext.Out.WriteLine(read.Said());
        Assert.Greater(read.asked, 10000);
        Assert.LessOrEqual(read.bare, read.asked * BareMost, read.Said());
        Assert.LessOrEqual(read.twice, read.asked * TwiceMost, read.Said());
        Assert.LessOrEqual(read.endsAt.Count, 2, read.Said());
        Assert.LessOrEqual(read.corners, read.asked * CornersMost, read.Said());
    }
}
