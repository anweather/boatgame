// Every great city of worlds 1 to 6 made land first with its life, its people looked at every half hour of a day as they are drawn (FolkOverADay, brief 589): nobody in the water, and no more than are known in a building, half over an edge or carried up and down a step as they walk.
using System;
using System.Collections.Generic;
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

    static readonly Dictionary<string, int> known = new() { ["in a building"] = 7, ["in the city's wall"] = 1, ["half over an edge"] = 10, ["lifted or dropped as they walk"] = 70 };

    [Test, Category("Long")]
    public void NobodyOfACityIsInTheWaterAndNoMoreThanAreKnownInAWallOrOverAnEdge([Range(1, 6)] int world)
    {
        var all = FolkOverADay.Of(world).ToList();
        foreach (var c in all) TestContext.Out.WriteLine(c.Said());
        Assert.Greater(all.Count, 0);
        foreach (var kind in all.SelectMany(c => c.bad).GroupBy(b => b.Key)) Assert.LessOrEqual(kind.Sum(b => b.Value.Count), known.GetValueOrDefault(kind.Key), kind.Key);
    }
}
