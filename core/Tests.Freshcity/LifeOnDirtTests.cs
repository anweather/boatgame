using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What grows before the chalk city where the water's dirt stays too (#1807 with #1819), on world 1's own island as the game lays it: reeds and meadow on mud, no great tree on fresh gravel, nothing planted where a stream keeps it bare, fewer flowers on gravel than beside it, thorns along a gravelly bed; the city loses no home and breaks no promise, and with the dirt off the life is what it was, asked of a land that holds none.
[TestFixture, NonParallelizable]
public sealed class LifeOnDirtTests
{
    const int Key = 536674352;

    static FreshCity City(bool dirt)
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = dirt;
        return new FreshCity(FreshIsland.Shape(recipe.land, recipe.seed), WorldSites.WeatherFrom(WorldSites.GameSeed), Key, recipe, true);
    }

    static readonly System.Lazy<FreshCity> both = new(() => City(true)), alone = new(() => City(false));

    static LivingLand Living => both.Value.read.living.living;

    static WaterLeft Left => both.Value.land.left;

    static float Share(System.Func<int, bool> of, params Grows[] kinds)
    {
        var there = Enumerable.Range(0, Living.grows.Length).Where(c => Living.grows[c] != Grows.Nothing && of(c)).ToList();
        Assert.That(there.Count, Is.GreaterThan(50));
        return there.Count(c => kinds.Contains(Living.grows[c])) / (float)there.Count;
    }

    [Test]
    public void MudBearsReedAndMeadowAndLittleWood()
    {
        bool Muddy(int c) => Left.At(Living.Land.At(c)) is { Muddy: > 0.8f } && Living.read.slope.v[c] < 0.1f;
        Assert.That(Share(Muddy, Grows.Reed, Grows.Meadow), Is.GreaterThan(0.6f));
        Assert.That(Share(Muddy, Grows.Reed), Is.GreaterThan(0.08f));
        Assert.That(Share(Muddy, Grows.Wood), Is.LessThan(0.1f));
    }

    [Test]
    public void AStreamsBedStaysBareAndIsKeptWithTheIsland()
    {
        for (int c = 0; c < Living.grows.Length; c++)
            if (Living.grows[c] == Grows.Bed) Assert.That(Left.Bare(Living.Land.At(c)), Is.GreaterThan(0.45f));
        var kept = LivingTold.Of(Living);
        Assert.That(kept.grown.Count(g => g % 8 == (int)Grows.Bed), Is.EqualTo(Living.grows.Count(g => g == Grows.Bed)).And.GreaterThan(200));
    }

    [Test]
    public void NoGreatTreeStandsOnFreshGravelAndOneHasASquare()
    {
        foreach (var t in Living.trees) Assert.That(Left.At(t.at).Stony, Is.LessThanOrEqualTo(LivingLand.TreeStony), $"{t.at}: {t.why}");
        Assert.That(both.Value.ways.under, Is.Not.Null);
        Assert.That(both.Value.level.courts.Exists(c => c.kind == Levelled.UnderATree));
    }

    [Test]
    public void TheAnimalsDrinkAndGrazeAsBefore()
    {
        foreach (var haunt in new[] { Haunt.Drink, Haunt.Graze, Haunt.Lie, Haunt.Salt }) Assert.That(Living.beasts.Of(haunt).Count(), Is.EqualTo(alone.Value.read.living.living.beasts.Of(haunt).Count()), $"{haunt}");
        Assert.That(Living.beasts.Of(Haunt.Drink).All(p => Living.read.toStream[p.at] < 10f));
    }

    [Test]
    public void TheCityLosesNoHomeAndBreaksNoPromise()
    {
        Assert.That(both.Value.Plan.Houses, Is.GreaterThanOrEqualTo(alone.Value.Plan.Houses));
        foreach (var p in new CityPromises(both.Value).all) Assert.That(p.Kept, $"{p.name}: {string.Join("; ", p.wrong)}");
        Assert.That(LandFirstCities.DryPier(p => both.Value.land.bed[p], both.Value.Plan), Is.LessThan(LandFirstCities.DryMost));
    }

    [Test]
    public void ThePlantingIsToldWhatLiesThere()
    {
        var kept = new GrownOnLeft(LivingTold.Of(Living), Left);
        int stony = 0, bare = 0, beside = 0;
        for (int c = 0; c < Living.grows.Length; c += 3)
        {
            var p = Living.Land.At(c);
            var here = kept.At(p);
            Assert.That(here.stony, Is.EqualTo(Left.At(p).Stony));
            if (here.grows != Grows.Reed) Assert.That(here.bare, Is.EqualTo(Left.Wet(p) > WaterLeft.ByIt ? 1f : Left.Bare(p)));
            if (here.bedside > 0f) Assert.That(here.bare, Is.LessThanOrEqualTo(GrownOnLeft.BedsideBare));
            stony += here.stony > 0.5f ? 1 : 0;
            bare += here.bare > 0.5f ? 1 : 0;
            beside += here.bedside > 0.5f ? 1 : 0;
        }
        Assert.That(new[] { stony, bare, beside }, Is.All.GreaterThan(40));
        Assert.That(PlantRules.Living("downs", true).Take(PlantRules.Living("downs").Length), Is.EqualTo(PlantRules.Living("downs")));
    }

    [Test]
    public void WithTheDirtOffTheLifeIsToldOfNone()
    {
        var life = alone.Value.read.living.living;
        Assert.That(life.Washed, Is.False);
        Assert.That(life.grows, Has.None.EqualTo(Grows.Bed));
        Assert.That(LivingTold.Of(life).Washed, Is.False);
    }
}
