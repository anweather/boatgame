// Every great city of worlds 1 to 6 made land first with its life, its people looked at every half hour of a day as they are drawn (FolkOverADay, brief 589): nobody in the water, in a wall or half over an edge.
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

[TestFixture, NonParallelizable]
public sealed class CityFolkOverADayTests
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

    [Test, Category("Long")]
    public void NobodyOfACityIsInTheWaterInAWallOrOverAnEdge([Range(1, 6)] int world)
    {
        var all = FolkOverADay.Of(world).ToList();
        foreach (var c in all) TestContext.Out.WriteLine(c.Said());
        Assert.Greater(all.Count, 0);
        Assert.IsEmpty(all.SelectMany(c => c.bad.Select(b => $"{c.name}: {b.Value.Count} {b.Key}")));
    }
}
