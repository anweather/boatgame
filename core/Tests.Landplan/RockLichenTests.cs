// Lichen on the islands' rocks (F62): most on the upper and weather faces of rocks on the heights and the weather shore, less in the lee, none in the wash, from each rock's place and the world's weather.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RockLichenTests
{
    static readonly Vector2 FromEast = Vector2.right;

    [Test]
    public void AHilltopRockCarriesMoreThanOneLowInlandAndTheWeatherShoreMoreThanTheLeeShore()
    {
        float hilltop = RockWeathering.LichenOfPlace(28f, 30f, false, -3f);
        float inland = RockWeathering.LichenOfPlace(8f, 30f, false, 0f);
        float weatherShore = RockWeathering.LichenOfPlace(4f, 30f, true, -1f);
        float leeShore = RockWeathering.LichenOfPlace(4f, 30f, false, 6f);
        float wash = RockWeathering.LichenOfPlace(0.4f, 30f, true, -1f);
        Assert.That(hilltop, Is.GreaterThan(0.9f));
        Assert.That(weatherShore, Is.GreaterThan(0.9f));
        Assert.That(inland, Is.LessThan(hilltop * 0.4f));
        Assert.That(leeShore, Is.LessThan(inland));
        Assert.That(wash, Is.EqualTo(0f));
    }

    [Test]
    public void TheUpperAndWeatherFacesCarryItAndTheLeeAndUnderFacesLess()
    {
        float top = RockWeathering.LichenOnFace(1f, Vector3.up, FromEast);
        float weather = RockWeathering.LichenOnFace(1f, Vector3.right, FromEast);
        float lee = RockWeathering.LichenOnFace(1f, Vector3.left, FromEast);
        float under = RockWeathering.LichenOnFace(1f, Vector3.down, FromEast);
        Assert.That(top, Is.GreaterThan(0.85f));
        Assert.That(weather, Is.GreaterThan(0.6f));
        Assert.That(lee, Is.EqualTo(0f));
        Assert.That(under, Is.EqualTo(0f));
    }

    [Test]
    public void OnTheHomeIslandTheHighRocksAndTheWeatherShoresCarryMostAndEveryRockIsGiven()
    {
        const int worldSeed = 1;
        var plan = IslandPlan.Home(worldSeed);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var from = GroundLayers.WeatherFrom(worldSeed).normalized;
        var made = IslandRocks.Build(new IslandOptions(), plan, heights, n, step, null, from);
        float peak = 0f;
        foreach (float h in heights) peak = Mathf.Max(peak, h);
        var high = new List<float>();
        var low = new List<float>();
        for (int k = 0; k < made.rocks.Count; k++)
        {
            var r = made.rocks[k];
            if (r.at.y > RockWeathering.LichenHighFull * peak) high.Add(made.lichen[k]);
            else if (r.at.y > RockWeathering.ShoreAbove && r.at.y < RockWeathering.LichenHighFrom * peak && Vector2.Dot(new Vector2(r.at.x, r.at.z).normalized, from) < -0.3f) low.Add(made.lichen[k]);
        }
        TestContext.Out?.WriteLine($"peak {peak:0.0} m, {made.rocks.Count} rocks, {high.Count} high at {Mean(high):0.00}, {low.Count} low on the lee side at {Mean(low):0.00}");
        Assert.That(high.Count, Is.GreaterThan(5));
        Assert.That(low.Count, Is.GreaterThan(5));
        Assert.That(Mean(high), Is.GreaterThan(0.85f));
        Assert.That(Mean(low), Is.LessThan(0.4f));
        Assert.That(made.lichens.Length, Is.EqualTo(made.verts.Length));
        Assert.That(made.farLichens.Length, Is.EqualTo(made.farVerts.Length));
        float most = 0f;
        foreach (var l in made.lichens) most = Mathf.Max(most, l.x);
        Assert.That(most, Is.GreaterThan(0.8f));
    }

    static float Mean(List<float> values)
    {
        if (values.Count == 0) return 0f;
        float sum = 0f;
        foreach (float v in values) sum += v;
        return sum / values.Count;
    }
}
