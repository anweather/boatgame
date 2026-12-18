// The way the world's weather drifts (D2, WeatherSteering): a way, fixed by the seed, the same on every call, not the same for every world, and the islands' weather side is the side it comes from.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WeatherSteeringTests
{
    [Test]
    public void AWayFixedByTheSeed()
    {
        var seen = new HashSet<(int, int)>();
        for (int seed = 1; seed <= 24; seed++)
        {
            var w = WeatherSteering.Of(seed);
            Assert.AreEqual(1f, w.magnitude, 1e-4f, $"seed {seed}: a way");
            Assert.AreEqual(w, WeatherSteering.Of(seed), $"seed {seed}: the same every time");
            seen.Add((Mathf.RoundToInt(w.x * 4f), Mathf.RoundToInt(w.y * 4f)));
        }
        Assert.Greater(seen.Count, 4, "the worlds' weather does not all drift one way");
    }

    [Test]
    public void TheIslandsWeatherSideIsWhereTheWeatherComesFrom()
    {
        for (int seed = 1; seed <= 8; seed++)
        {
            var from = GroundLayers.WeatherFrom(seed);
            var drift = WeatherSteering.Of(seed);
            Assert.AreEqual(-drift.x, from.x, 1e-6f, $"seed {seed}");
            Assert.AreEqual(-drift.y, from.y, 1e-6f, $"seed {seed}");
        }
    }
}
