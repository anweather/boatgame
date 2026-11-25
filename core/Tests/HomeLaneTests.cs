// The home lane's ends (K17): the nearest great city to home found from the world's plan, the same each time.
using NUnit.Framework;
using UnityEngine;

public class HomeLaneTests
{
    [Test]
    public void TheLaneRunsFromHomeToTheNearestGreatCity()
    {
        var ends = HomeLane.Of(1);
        TestContext.Out?.WriteLine($"seed 1: home {ends.home}, city {ends.city}, {ends.Km:0.0} km");
        Assert.AreEqual(ends.city, HomeLane.Of(1).city, "the same each time");
        Assert.IsTrue(ends.any, "a city is found");
        Assert.That(ends.Km > 5f && ends.Km < 60f, $"the city {ends.Km:0.0} km from home");
        Assert.AreEqual(0f, ends.Off(ends.Middle), 1f);
        Assert.AreEqual(3000f, ends.Off(ends.Middle + ends.Across * 3000f), 1f);
        Assert.AreEqual(2000f, ends.Off(ends.home - ends.Way * 2000f), 1f);
    }
}
