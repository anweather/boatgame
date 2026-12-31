// The roads, quays, bridges and doorways of the great cities made land first, walked at a player's feet on the floor the scene lays (WayRead, brief 606): no bridge ends in the air, no stream runs under a house, nothing on a street is steeper than a player climbs, and no more steps over 25 cm than are known.
using System.Linq;
using System.Reflection;
using NUnit.Framework;

[TestFixture, NonParallelizable, Property("Alone", "gives the game a command line of its own while it runs")]
public sealed class CityWaysWalkedTests
{
    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    object before;

    [OneTimeSetUp]
    public void AsPlayed()
    {
        before = Given.GetValue(null);
        Given.SetValue(null, new[] { "Boat", "-land-first", LifeFirst.Flag, CityFloors.Flag, PavedStreets.Flag, SquaresLaid.Flag, "-gravel-streams", "-island-plants" });
        LandFirstStands.HandIn();
    }

    [OneTimeTearDown]
    public void TakenBack()
    {
        LandFirst.By = null;
        Given.SetValue(null, before);
    }

    [TestCase("chalk", 1, 8, 0.6f), TestCase("cone", 1, 15, 0.9f), TestCase("cliff", 1, 6, 0.8f), TestCase("bone", 26, 3, 0.7f), TestCase("grid", 8, 1, 0.4f), TestCase("caps", 12, 4, 0.7f), TestCase("stilt", 26, 8, 0.65f)]
    public void ARoadHasNoMoreStepsThanAreKnownAndNoBridgeEndsInTheAir(string kind, int world, int steps, float highest)
    {
        var s = new LandFirstStands(kind, world);
        var read = new WayRead(s.plan, s.shape, world);
        TestContext.Out.WriteLine(read.Rows());
        var of = read.faults.ToLookup(f => f.kind);
        Assert.That(of["bridge ends in the air"], Is.Empty);
        Assert.That(of["stream under a house"], Is.Empty);
        Assert.That(of["too steep"], Is.Empty);
        Assert.That(of["step"].Count(), Is.LessThanOrEqualTo(steps));
        Assert.That(of["step"].Select(f => f.by).DefaultIfEmpty(0f).Max(), Is.LessThanOrEqualTo(highest));
    }

    [TestCase("cliff", 1), TestCase("cone", 1)]
    public void AHousesFloorIsNotDugAwayByAStreetOnTheLedgeBelow(string kind, int world)
    {
        var s = new LandFirstStands(kind, world);
        foreach (var p in s.plan.plots.Where(p => p.type.role != BuildingRole.Shipyard))
            Assert.That(UnityEngine.Mathf.Abs(s.shape.Height(p.at) - s.shape.worn.Height(p.at)), Is.LessThan(0.6f), $"{p.type.name} at {p.at}");
    }
}
