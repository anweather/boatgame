using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// How deep the sea is on the mud flats round a stilt city made land first (#1794), asked of everything that answers it in play: the ground as settled, the island as it is raised (which the surf's map, the chart, the hulls and the swimmers read) and its coarse form from farther off. One answer, so that no ship is let over mud and none runs aground on open water.
[TestFixture, NonParallelizable]
public sealed class LandFirstSeaTests
{
    const int World = 26;

    IslandShape shape;
    IslandPlan whole, coarse;
    CityPlan city;

    [OneTimeSetUp]
    public void Laid()
    {
        string folder = RecipesAt();
        LandFirst.By = new LandFirstCities(new[] { ("stilt.json", File.ReadAllText(Path.Combine(folder, "stilt.json"))) }, File.ReadAllText(Path.Combine(folder, LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept());
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        var placed = IslandLayout.All(World, IslandWorld.Current.HandMade(World));
        var sites = WorldSites.Make(World, placed);
        int key = sites.cityKeys.First(k => sites.ThemeOf(k).id == "stilt");
        var p = placed.First(x => x.key == key);
        source.Only = key;
        var into = new List<IslandPlan>();
        source.In(World, p.i, p.j, into);
        whole = into.Single();
        var settled = IslandsKept.Settled(World, key, p.recipe, sites.GrantOf(p), sites.OrderOf(p));
        (shape, city) = (settled.shape, settled.sites.city);
        coarse = MadeIslands.CoarseOf(p, shape);
    }

    static string RecipesAt()
    {
        for (var up = new DirectoryInfo(System.AppContext.BaseDirectory); up != null; up = up.Parent)
            if (Directory.Exists(Path.Combine(up.FullName, "unity/Assets/Resources", CityRecipes.Folder))) return Path.Combine(up.FullName, "unity/Assets/Resources", CityRecipes.Folder);
        throw new DirectoryNotFoundException(CityRecipes.Folder);
    }

    [OneTimeTearDown]
    public void TakenBack()
    {
        LandFirst.By = null;
        IslandWorld.Use(new IslandWorld());
    }

    IEnumerable<Vector2> Round(float reach, float step)
    {
        for (float x = -reach; x <= reach; x += step)
            for (float y = -reach; y <= reach; y += step) yield return city.quay + new Vector2(x, y);
    }

    [Test]
    public void TheIslandAsRaisedIsAsDeepAsTheGroundTheCityWasPlannedOn()
    {
        Assert.That(shape.worn, Is.Not.Null, "the stilt city is made land first");
        whole.GridPoints(out float step);
        int asked = 0, off = 0;
        foreach (var p in Round(400f, 9f))
        {
            float h = shape.Height(p);
            if (h > 0f || h < -8f || !Even(p, h, step)) continue;
            asked++;
            if (Mathf.Abs(whole.Height(whole.centre + p) - h) > 0.6f) off++;
        }
        TestContext.Out?.WriteLine($"{off} of {asked} places by the shore are drawn over 0.6 m off, by a grid of {step:0.0} m");
        Assert.That(asked, Is.GreaterThan(500));
        Assert.That(off, Is.LessThan(asked / 25));
    }

    bool Even(Vector2 p, float h, float step) => new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right }.All(d => Mathf.Abs(shape.Height(p + d * step) - h) < 0.6f);

    [Test]
    public void NoFormOfTheIslandLetsAShipOverTheMud()
    {
        int mud = 0;
        foreach (var p in Round(400f, 11f))
        {
            if (!Mud(p) || !Mud(p + Vector2.up * 24f) || !Mud(p - Vector2.up * 24f) || !Mud(p + Vector2.right * 24f) || !Mud(p - Vector2.right * 24f)) continue;
            mud++;
            Assert.That(whole.Height(whole.centre + p), Is.GreaterThan(-ShipAccess.Draft), $"raised, at {p}");
            Assert.That(coarse.Height(coarse.centre + p), Is.GreaterThan(-ShipAccess.Draft), $"from farther off, at {p}");
        }
        Assert.That(mud, Is.GreaterThan(100));
    }

    bool Mud(Vector2 p) => shape.Height(p) is > -1.3f and < 0f;

    [Test]
    public void AShipFloatsFromTheSlipOutToSeaOnTheIslandAsRaised()
    {
        Assert.That(city.slip.Holds);
        foreach (var p in city.slip.wayOut) Assert.That(whole.Height(whole.centre + p), Is.LessThan(-ShipAccess.Draft + 0.5f), $"at {p}");
    }
}
