// The ground of the nine great cities made land first, where people walk (#1794), each laid in the world the game hands it out in with its main streets paved: a square is one floor.
using System.Reflection;
using NUnit.Framework;

[TestFixture, NonParallelizable, Property("Alone", "gives the game a command line of its own while it runs")]
public sealed class CityGroundTests
{
    const int AtTheRim = 4;

    static readonly object[] Nine = { new object[] { "chalk", 1 }, new object[] { "cone", 1 }, new object[] { "cliff", 1 }, new object[] { "giant", 1 }, new object[] { "hulks", 1 }, new object[] { "stilt", 26 }, new object[] { "bone", 26 }, new object[] { "grid", 8 }, new object[] { "caps", 12 } };

    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    string[] given;

    [SetUp]
    public void HandedIn()
    {
        given = (string[])Given.GetValue(null);
        Given.SetValue(null, new[] { CityFloors.Flag, LifeFirst.Flag });
        LandFirstStands.HandIn();
    }

    [TearDown]
    public void TakenBack()
    {
        LandFirst.By = null;
        Given.SetValue(null, given);
    }

    [TestCaseSource(nameof(Nine))]
    public void ASquareIsOneFloor(string kind, int world)
    {
        var s = new LandFirstStands(kind, world);
        var read = new SquaresRead(s.plan, s.shape);
        TestContext.Out.WriteLine(read.Said());
        Assert.That(read.squares > 0, Is.EqualTo(s.plan.wornEdges && !s.plan.uncut), "squares read");
        Assert.That(read.notFlagged.FindAll(q => q.spots > AtTheRim), Is.Empty, read.Said());
        Assert.That(read.sunkForNothing.FindAll(q => q.spots > AtTheRim), Is.Empty, read.Said());
    }
}
