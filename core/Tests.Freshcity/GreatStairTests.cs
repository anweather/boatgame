// The great stair of the black cone's city (brief 644): a short street that comes to it finds a landing as long as its mouth, or it is not laid; the city is one piece all the same, and the stair climbs no steeper for it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GreatStairTests
{
    static readonly Dictionary<int, FreshCity> laid = new();

    static FreshCity City(int seed) => laid.TryGetValue(seed, out var c) ? c : laid[seed] = new FreshCity(FreshIsland.Shape(CityRecipes.Kept("cone").land, seed), new Vector2(0.6f, 0.8f), seed, CityRecipes.Kept("cone"), true);

    static IEnumerable<FreshWay> Great(FreshCity c) => c.level.ways.Where(w => w.half > StairLandings.Great && Enumerable.Range(1, w.line.Count - 1).Any(k => StairLandings.ClimbsBy(w, k)));

    [Test]
    public void AShortStreetComesToALandingOfTheGreatStair([Values(0, 3)] int seed)
    {
        var city = City(seed);
        var steps = city.level.ways.Where(w => w.why == SideStreets.GoesOn).SelectMany(w => Great(city).Where(o => o != w).Select(o => StreetsLeftOut.Step(w, o))).Where(by => by > 0f).ToList();
        TestContext.Out?.WriteLine($"{steps.Count} mouths, {steps.Count(s => s > StreetsLeftOut.StepMost)} over {StreetsLeftOut.StepMost} m, the worst {steps.DefaultIfEmpty().Max():0.00}; {city.streets.leftOut} streets left out");
        Assert.That(steps.Count, Is.GreaterThan(1));
        Assert.That(steps.Count(s => s > 1f), Is.LessThanOrEqualTo(1));
        Assert.That(steps.Count(s => s > StreetsLeftOut.StepMost), Is.LessThanOrEqualTo(Mathf.CeilToInt(steps.Count * 0.35f)));
    }

    [Test]
    public void TheCityIsOnePieceWithoutTheStreetsLeftOut([Values(0, 3)] int seed) => Assert.That(City(seed).streets.Pieces().Distinct().Count(), Is.EqualTo(1));

    [Test]
    public void TheGreatStairIsNoSteeperThanAStairMayBe([Values(0, 3)] int seed)
    {
        foreach (var w in Great(City(seed)))
            for (int k = 1; k < w.line.Count; k++)
                if ((w.Flat(k) - w.Flat(k - 1)).magnitude is var run && run > 0.3f) Assert.That(Mathf.Abs(w.line[k].y - w.line[k - 1].y) / run, Is.LessThan(0.95f), $"{w.name} at {w.Flat(k)}");
    }
}
