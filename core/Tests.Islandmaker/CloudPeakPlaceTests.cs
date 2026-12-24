// Where the one mountain stands (brief 312): in every world tried there is a place for it, the same each time it is asked, over the curve of the world from the home island's beaches, clear of every island, city and the Evening Door.
using NUnit.Framework;
using UnityEngine;

public class CloudPeakPlaceTests
{
    [Test]
    public void EveryWorldHasAPlaceForItOutOfHomesSight([Values(1, 3, 10)] int seed)
    {
        float hidden = WorldShapes.Now.Horizon(2.5f) + WorldShapes.Now.Horizon(CloudPeakGround.Summit);
        var placed = IslandLayout.All(seed);
        var sites = WorldSites.Make(seed, placed);
        var at = CloudPeakPlace.Choose(seed, hidden, placed, sites);
        Assert.IsTrue(at.HasValue, $"world {seed}");
        Assert.AreEqual(at, CloudPeakPlace.Choose(seed, hidden, placed, sites));
        Assert.Greater(World.Distance(at.Value, World.HomeCentre), hidden);
        Assert.Greater(EveningDoorPlace.Off(at.Value), EveningDoorPlace.Quiet);
        foreach (var p in placed) Assert.Greater(World.Distance(at.Value, p.centre), CloudPeakGround.Farthest + p.recipe.LandReach, $"{p.i},{p.j}");
    }
}
