using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What grows and lives before every other city made land first (#1807), each on the island the game gives it and under the game's wind: every ground has its own growth and none of it all, its great old things are few, apart and reasoned, its beasts tread between, and the city lies in at least three places where it does because of them, places the same planner lays elsewhere or not at all when there is no life. Its people lose no promise they cannot do without, nothing people planted stands in a street or a house, and the caps and the whales are the ones that stood there without it.
public class LifeEverywhereTests
{
    public static readonly string[] Kinds = { "cone", "stilt", "salt", "bone", "cliff", "giant", "caps" };
    static readonly Dictionary<string, (FreshCity was, FreshCity now, GrownLand lived)> made = new();

    static (FreshCity was, FreshCity now, GrownLand lived) Of(string kind)
    {
        lock (made)
        {
            if (made.TryGetValue(kind, out var known)) return known;
            var now = Laid(kind, true);
            return made[kind] = (Laid(kind, false), now, LivingChanged.Of(now));
        }
    }

    static FreshCity Laid(string kind, bool life)
    {
        var recipe = CityRecipes.Kept(kind);
        return new FreshCity(FreshIsland.Shape(recipe.land, recipe.seed), WorldSites.WeatherFrom(WorldSites.GameSeed), recipe.seed, recipe, life);
    }

    [TestCaseSource(nameof(Kinds))]
    public void AtLeastThreePlacesLieWhereTheyDoBecauseOfWhatWasThere(string kind)
    {
        var (was, now, _) = Of(kind);
        var answers = LivingAnswers.Of(now, was);
        foreach (var a in answers) TestContext.Out?.WriteLine($"{(a.Moved ? "" : "(there without it too) ")}{a.Said}");
        Assert.That(answers.Count(a => a.Moved), Is.GreaterThanOrEqualTo(3));
        Assert.That(answers.All(a => a.because.Length > 10));
    }

    [TestCaseSource(nameof(Kinds))]
    public void TheHomesStayAndNoPromiseIsLostThatPeopleCannotDoWithout(string kind)
    {
        var (was, now, _) = Of(kind);
        Assert.That(now.plots.Houses, Is.GreaterThanOrEqualTo(was.plots.Houses * 0.93f));
        CityPromises before = new(was), after = new(now);
        foreach (var p in after.all)
            if (System.Array.IndexOf(LandFirstCities.CannotDoWithout, p.name) >= 0) Assert.That(p.Kept, $"{p.name}: {string.Join("; ", p.wrong)}");
        Assert.That(after.Wrong, Is.LessThanOrEqualTo(before.Wrong + 2));
    }

    [TestCaseSource(nameof(Kinds))]
    public void EveryGroundHasItsOwnGrowthAndNoKindTakesItAll(string kind)
    {
        var living = Of(kind).now.read.living.living;
        int dry = living.grows.Count(g => g != Grows.Nothing);
        var shares = living.grows.Where(g => g is not (Grows.Nothing or Grows.Strand or Grows.Bed)).GroupBy(g => g).ToDictionary(g => g.Key, g => g.Count() / (float)dry);
        Assert.That(shares.Count(s => s.Value > 0.03f), Is.GreaterThanOrEqualTo(3));
        Assert.That(shares.Values.Max(), Is.LessThan(0.6f));
        Assert.That(living.life, Is.SameAs(LandLife.Of(CityRecipes.Kept(kind).land.biome)).And.Not.SameAs(LandLife.Of("downs")));
    }

    [TestCaseSource(nameof(Kinds))]
    public void ItsGreatOldThingsAreFewApartAndReasonedAndBeastsTreadBetween(string kind)
    {
        var living = Of(kind).now.read.living.living;
        Assert.That(living.trees.Count, Is.InRange(3, 20));
        foreach (var t in living.trees)
        {
            Assert.That(t.why, Is.Not.Empty);
            foreach (var o in living.trees) Assert.That(o == t || (o.at - t.at).magnitude >= living.life.OldApart);
        }
        Assert.That(living.beasts.tracks.Count, Is.GreaterThanOrEqualTo(6));
        foreach (var t in living.beasts.tracks) Assert.That(living.beasts.Steepest(t.line), Is.LessThan(living.life.SteepestTrack + 0.25f), $"{t.from} to {t.to}");
    }

    [TestCaseSource(nameof(Kinds))]
    public void NoHouseAndNoStreetStandsOnAGreatOldThing(string kind)
    {
        var now = Of(kind).now;
        foreach (var t in now.read.living.trees)
        {
            foreach (var p in now.plots.all) Assert.That(new SquareOblong(p.at, p.front, p.wide, p.deep).Off(t.at), Is.GreaterThan(3.8f), $"{p.type} by {t.at}");
            foreach (var w in now.level.ways) Assert.That(w.Nearest(t.at, out _), Is.GreaterThan(w.half + t.stem), $"{w.name} by {t.at}");
        }
    }

    [TestCaseSource(nameof(Kinds))]
    public void WhatPeoplePlantedStandsOnNoStreetAndInNoHouse(string kind)
    {
        var (_, now, lived) = Of(kind);
        foreach (var s in lived.stood)
        {
            foreach (var w in now.level.ways) Assert.That(!w.Within(s.at, w.half + s.stem), $"{s.kind} on {w.name}");
            foreach (var p in now.plots.all) Assert.That(new SquareOblong(p.at, p.front, p.wide, p.deep).Off(s.at), Is.GreaterThan(s.stem), $"{s.kind} in a {p.type}");
        }
        Assert.That(lived.Bytes, Is.LessThan(512 * 1024));
    }

    [Test]
    public void TheCapsAndTheWhalesAreTheOnesThatStoodThereWithoutIt()
    {
        var bone = CityRecipes.Kept("bone");
        var wind = WorldSites.WeatherFrom(WorldSites.GameSeed);
        FreshLand land = new(FreshIsland.Shape(bone.land, bone.seed), wind, bone);
        Assert.That(LandLife.Of(bone.land.biome).WhalesFirst(land.worn, land.shape, bone.land).ConvertAll(w => (w.Tail, w.length)), Is.EqualTo(GreatWhale.Stranded(land.worn, land.shape, bone.land.whales).ConvertAll(w => (w.Tail, w.length))));
        var caps = CityRecipes.Kept("caps");
        FreshLand wood = new(FreshIsland.Shape(caps.land, caps.seed), wind, caps);
        LandRead without = new(wood), with = new(wood, true);
        Assert.That(with.caps.ConvertAll(c => (c.At, c.worth)), Is.EqualTo(without.caps.ConvertAll(c => (c.At, c.worth))));
        Assert.That(with.harbour.shore, Is.EqualTo(without.harbour.shore));
        Assert.That(with.living.living.grows[with.land.worn.CellOf(with.caps[0].At)], Is.EqualTo(Grows.Wood));
    }

    [Test]
    public void EveryGroundWithATableOfLifeHasItsPlantsToo()
    {
        Assert.That(PlantRules.LivingBiomes, Is.EquivalentTo(LandLife.Biomes));
        foreach (string biome in PlantRules.LivingBiomes) Assert.That(PlantRules.Living(biome), Is.Not.SameAs(PlantRules.Of(biome)), biome);
    }

    [TestCaseSource(nameof(Kinds))]
    public void TheSameIslandGivesTheSameLifeToTheBit(string kind)
    {
        var recipe = CityRecipes.Kept(kind);
        LivingLand Grown() => new(new LandRead(new FreshLand(FreshIsland.Shape(recipe.land, recipe.seed), WorldSites.WeatherFrom(WorldSites.GameSeed), recipe)));
        LivingLand a = Grown(), b = Grown();
        Assert.That(b.grows, Is.EqualTo(a.grows));
        Assert.That(b.trees.ConvertAll(t => (t.at, t.size, t.why)), Is.EqualTo(a.trees.ConvertAll(t => (t.at, t.size, t.why))));
        Assert.That(b.beasts.tracks.SelectMany(t => t.line), Is.EqualTo(a.beasts.tracks.SelectMany(t => t.line)));
    }
}
