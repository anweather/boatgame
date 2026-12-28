// What a city made from its recipe promises (#1794), for every recipe kept in the game: its homes, its streets, its doors and its corners as CityPromises asks them, and that the asking finds a fault put there.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityPromisesTests
{
    static readonly Dictionary<string, CityPromises> made = new();

    static CityPromises Of(string kind)
    {
        lock (made) return made.TryGetValue(kind, out var known) ? known : made[kind] = new CityPromises(City(kind));
    }

    static FreshCity City(string kind)
    {
        var recipe = CityRecipes.Kept(kind);
        return new FreshCity(FreshIsland.Shape(recipe.land, recipe.seed), GroundLayers.WeatherFrom(recipe.seed), recipe.seed, recipe);
    }

    public static IEnumerable<string> Kept
    {
        get
        {
            for (var up = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); up != null; up = up.Parent)
            {
                string folder = Path.Combine(up.FullName, "unity/Assets/Resources", CityRecipes.Folder);
                if (Directory.Exists(folder)) return Directory.GetFiles(folder, "*.json").Select(Path.GetFileNameWithoutExtension);
            }
            return Enumerable.Empty<string>();
        }
    }

    static CityPromise Asked(CityPromises of, string name) => of.all.First(p => p.name == name);

    [TestCaseSource(nameof(Kept))]
    public void ACityOfEveryRecipeKeepsWhatItsPeopleNeed(string kind)
    {
        var said = Of(kind);
        foreach (string name in new[] { "homes", "houses at their street", "streets no steeper than who goes there can take", "one whole net of streets", "something at each street's end", "doors walked to from the landing", "nothing standing inside a house or a wall" })
            Assert.That(Asked(said, name).wrong, Is.Empty, $"{kind}: {name}");
    }

    [Test]
    public void AFaultPutThereIsFoundAndSaysWhere()
    {
        var city = City("chalk");
        var house = city.plots.all.First(p => p.Home);
        city.Plan.furniture.Add(new CityThing { kind = "bench", at = house.at, facing = Vector2.up });
        var tall = city.plots.all.Last(p => p.Home);
        tall.y += 3f;
        var said = new CityPromises(city);
        Assert.That(Asked(said, "nothing standing inside a house or a wall").wrong, Has.Some.Contains("a bench by "));
        Assert.That(Asked(said, "houses at their street").wrong, Has.Some.Contains("over its street by "));
        Assert.That(Asked(said, "doors walked to from the landing").wrong, Has.Some.Contains($"a {tall.type} by "));
    }
}
