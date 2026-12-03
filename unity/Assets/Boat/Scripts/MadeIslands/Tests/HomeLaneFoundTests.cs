using NUnit.Framework;

// The home lane in the Editor's own assemblies (R18): the islands' plan and the made islands are assemblies apart, so HomeLane finds no nearest city by looking in its own; HomeLaneFilled hands NearestCity over (the world's face INearestCity) as the game and the Editor load, and seed 1's lane runs from home to its nearest great city as the core's HomeLaneTests find it.
public class HomeLaneFoundTests
{
    [Test]
    public void SeedOneHasItsLaneThoughTheFinderIsInAnotherAssembly()
    {
        Assert.AreNotEqual(typeof(INearestCity).Assembly, typeof(NearestCity).Assembly, "the lane and its finder are in two assemblies");
        var ends = HomeLane.Of(1);
        Assert.IsTrue(ends.any, "a city is found");
        Assert.That(ends.Km > 5f && ends.Km < 60f, $"the city {ends.Km:0.0} km from home");
    }
}
