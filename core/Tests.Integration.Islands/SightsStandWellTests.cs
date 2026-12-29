// Shapes and signs of the cities made land first as a player would want them (#1794): no hole in a walk or a square of boards one could step into, no street sign standing in a square or a few steps from another. What is measured, and how, is SightsRead's.
using NUnit.Framework;

[TestFixture, NonParallelizable]
public sealed class SightsStandWellTests
{
    const float SeamsMost = 0.004f;

    static System.Reflection.FieldInfo Given => typeof(CommandLine).GetField("given", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

    object given;

    [SetUp]
    public void HandedIn()
    {
        given = Given.GetValue(null);
        Given.SetValue(null, new[] { CityFloors.Flag });
        LandFirstStands.HandIn();
    }

    [TearDown]
    public void TakenBack()
    {
        Given.SetValue(null, given);
        LandFirst.By = null;
    }

    [TestCase("chalk", 1), TestCase("cone", 1), TestCase("cliff", 1), TestCase("bone", 26), TestCase("grid", 8), TestCase("giant", 1), TestCase("stilt", 26), TestCase("hulks", 1), TestCase("caps", 12)]
    public void NothingOpensUnderfootAndNoSignStandsInTheEye(string kind, int world)
    {
        var s = new LandFirstStands(kind, world);
        var read = new SightsRead(s.plan, s.shape);
        TestContext.Out.WriteLine(read.Said());
        Assert.Zero(read.holes, read.Said());
        Assert.LessOrEqual(read.seams, read.seamsAsked * SeamsMost, read.Said());
        if (kind == "stilt") Assert.Greater(read.boardsAsked, 100000);
        Assert.Greater(read.posts, 10);
        Assert.Zero(read.inSquares, read.Said());
        Assert.Zero(read.together, read.Said());
        Assert.LessOrEqual(read.leftOut, 5, read.Said());
    }
}
