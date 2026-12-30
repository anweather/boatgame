using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The glass sea's skip point (B73): for several seeds and moments, the place it takes the raft has no land within 4 km and a calm coming there within 6 hours, and the hours it cycles are day, dusk and night by the sun's height.
public class GlassSkipTests
{
    [Test]
    public void ThePlaceIsOpenSeaWithACalmComing()
    {
        var pace = PaceSettings.Default;
        var near = new List<IslandPlan>();
        foreach (int seed in new[] { 1, 2, 3 })
            foreach (double world in new[] { 0.0, 5000.0, 40000.0 })
            {
                Assert.IsTrue(CastawayPlaces.GlassPlace(seed, world, pace, out var at), $"seed {seed} at {world} s: no place found");
                IslandPlan.Near(seed, at, CastawayPlaces.GlassFromLand, near);
                Assert.AreEqual(0, near.Count, $"seed {seed} at {world} s: land within 4 km of {at}");
                double onset = WeatherKinds.Next(Calm.Weather, seed, at, world, -CastawayPlaces.GlassInto, pace, CastawayPlaces.GlassLooks);
                Assert.IsFalse(double.IsNaN(onset), $"seed {seed} at {world} s: no calm at {at}");
            }
    }

    [Test]
    public void TheHoursAreDayDuskAndNight()
    {
        float Sun(float hour) => Mathf.Asin(Sky.SunDirection(hour, Sky.DefaultLatitude).y) * Mathf.Rad2Deg;
        Assert.Greater(Sun(CastawayPlaces.GlassHours[0]), 30f);
        Assert.That(Sun(CastawayPlaces.GlassHours[1]), Is.InRange(0f, 6f));
        Assert.Less(Sun(CastawayPlaces.GlassHours[2]), -18f);
        CollectionAssert.AreEqual(new[] { "day", "dusk", "night" }, CastawayPlaces.GlassNames);
    }
}
