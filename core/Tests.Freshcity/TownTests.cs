// The towns of the great cities (#1794): each recipe is a small one laid over its city's, no two towns of a city stand for the same reason, each stands on its city's own island where its reason lies, joined to the city by a road, with a door for everybody; and the city itself is the city it was without them.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TownTests
{
    static readonly string[] Cities = { "chalk", "cone", "stilt" };
    static readonly Dictionary<string, (FreshCity city, List<FreshTown> towns, int plots, int streets)> made = new();

    static IEnumerable<string> TownsOf(string city) => CityRecipes.TownsKept().Where(t => t.file.StartsWith(city + "-")).Select(t => t.file.Substring(city.Length + 1).Replace(".json", ""));

    static (FreshCity city, List<FreshTown> towns, int plots, int streets) Of(string kind)
    {
        lock (made)
        {
            if (made.TryGetValue(kind, out var known)) return known;
            var r = CityRecipes.Kept(kind);
            var city = new FreshCity(FreshIsland.Shape(r.land, r.seed), WorldSites.WeatherFrom(WorldSites.GameSeed), 1, r);
            int plots = city.Plan.plots.Count, streets = city.Plan.streets.Count;
            return made[kind] = (city, CityTowns.Lay(city, TownsOf(kind).Select(t => CityRecipes.KeptTown(kind, t)), 1), plots, streets);
        }
    }

    [TestCaseSource(nameof(Cities))]
    public void ATownIsSmallAndNoTwoOfACityStandForTheSameReason(string kind)
    {
        var recipes = TownsOf(kind).Select(t => CityRecipes.KeptTown(kind, t)).ToList();
        Assert.That(recipes.Count, Is.GreaterThanOrEqualTo(2));
        Assert.That(recipes.Select(r => r.town.by).Distinct().Count(), Is.EqualTo(recipes.Count));
        foreach (var r in recipes)
        {
            Assert.That(r.Homes, Is.InRange(40, 70), r.name);
            Assert.That(r.districts.Length, Is.InRange(2, 3), r.name);
            Assert.That(r.theme, Is.EqualTo(CityRecipes.Kept(kind).theme), r.name);
        }
    }

    [TestCaseSource(nameof(Cities))]
    public void EveryTownFindsItsPlaceAndKeepsWhatItsPeopleCannotDoWithout(string kind)
    {
        var (city, towns, _, _) = Of(kind);
        Assert.That(towns.Count, Is.EqualTo(TownsOf(kind).Count()), string.Join("; ", city.Plan.absent));
        foreach (var t in towns)
            foreach (var p in new CityPromises(t.laid).all.Where(p => LandFirstCities.CannotDoWithout.Contains(p.name))) Assert.That(p.wrong, Is.Empty, $"{t.recipe.name}, {p.name}");
    }

    [TestCaseSource(nameof(Cities))]
    public void ATownStandsApartFromItsCityByItsReasonAndARoadLeadsThere(string kind)
    {
        var (city, towns, plots, _) = Of(kind);
        foreach (var t in towns)
        {
            float near = t.laid.plots.all.Min(h => city.plots.all.Min(o => (o.at - h.at).magnitude));
            Assert.That(near, Is.GreaterThan(30f), t.recipe.name + " runs into its city");
            Assert.That((t.site.thing - t.laid.districts.market).magnitude, Is.LessThan(125f), t.recipe.name + " lies far from its reason");
            Assert.That(t.laid.level.ways.Min(w => Enumerable.Range(0, w.line.Count).Min(k => (w.Flat(k) - t.site.joins).magnitude)), Is.LessThan(6f), t.recipe.name + " has no road to its city");
        }
    }

    [TestCaseSource(nameof(Cities))]
    public void TheCityIsTheCityItWasAndItsTownsComeAfterItInThePlan(string kind)
    {
        var (city, towns, plots, streets) = Of(kind);
        Assert.That(plots, Is.EqualTo(city.plots.all.Count));
        Assert.That(city.Plan.plots.Count, Is.EqualTo(plots + towns.Sum(t => t.laid.Plan.plots.Count)));
        Assert.That(city.Plan.streets.Count, Is.EqualTo(streets + towns.Sum(t => t.laid.Plan.streets.Count)));
        Assert.That(city.Plan.streets.Skip(streets).Select(s => s.name).Intersect(city.Plan.streets.Take(streets).Select(s => s.name)), Is.Empty);
        foreach (var t in towns) Assert.That(city.Plan.plots.Count(p => p.quarter == t.recipe.name), Is.EqualTo(t.laid.Plan.plots.Count));
    }

    [TestCase("chalk")]
    [TestCase("cone")]
    public void TheGroundTheGameKeepsIsTheTownsOwnUnderItsHouses(string kind)
    {
        var (city, towns, _, _) = Of(kind);
        var kept = LandFirstCities.GroundOf(city);
        foreach (var t in towns)
            foreach (var h in t.laid.plots.all)
            {
                Assert.That(kept.Height(h.at), Is.EqualTo(t.laid.level.ground[h.at]).Within(0.01f), $"{t.recipe.name}, a {h.type}");
                Assert.That(city.life.Ground(h.at), Is.EqualTo(kept.Height(h.at)).Within(0.01f), $"{t.recipe.name}, a {h.type}");
            }
    }

    [TestCase("chalk")]
    [TestCase("cone")]
    public void AQuarryIsCutIntoTheHillItsTownStandsUnder(string kind)
    {
        var (city, towns, _, _) = Of(kind);
        var site = towns.Single(t => t.recipe.town.by == TownBy.Quarry).site;
        float deepest = Enumerable.Range(0, site.quarried.v.Length).Max(c => city.land.worn.v[c] - site.quarried.v[c]);
        Assert.That(deepest, Is.InRange(3f, 40f));
        Assert.That(Enumerable.Range(0, site.quarried.v.Length).All(c => site.quarried.v[c] <= city.land.worn.v[c]));
    }

    [Test]
    public void ATownRecipeWithAMistakeIsToldInPlainWords()
    {
        var said = Assert.Throws<RecipeMistake>(() => RecipeRead.Town(CityRecipes.TextOfCity("chalk"), "{\n \"town\": { \"by\": \"brige\" }\n}", "chalk-x.json"));
        Assert.That(said.Message, Does.Contain("line 2").And.Contain("ford"));
    }
}
