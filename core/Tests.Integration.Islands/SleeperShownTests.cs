// The city on the giant's back shown for what it lies on (#1794, City/Look/SleeperShown): only with the life before the city; its lid is in sight of a ship that comes to its quay; what is hung, tied and mended between its houses stands in no wall and on no street; the great girths go from water to water; and the old thickets are plants with a drawn edge of their own.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class SleeperShownTests
{
    static readonly Dictionary<bool, (FreshCity city, CityBlocks blocks, SleeperShown.Laid laid)> made = new();

    static (FreshCity city, CityBlocks blocks, SleeperShown.Laid laid) Of(bool life)
    {
        if (made.TryGetValue(life, out var known)) return known;
        var recipe = CityRecipes.Kept("giant");
        var city = new FreshCity(FreshIsland.Shape(recipe.land, recipe.seed), WorldSites.WeatherFrom(WorldSites.GameSeed), recipe.seed, recipe, life);
        var blocks = new CityBlocks();
        city.land.shape.lived = life ? LivingChanged.Of(city) : null;
        var laid = SleeperShown.Lay(city.Plan, blocks, city.land.shape, p => city.land.worn[p]);
        return made[life] = (city, blocks, laid);
    }

    [Test]
    public void WithoutTheLifeBeforeTheCityNothingOfItIsLaid()
    {
        var (city, blocks, _) = Of(false);
        Assert.That(SleeperShown.Is(city.land.shape), Is.False);
        Assert.That(blocks.kits, Is.Empty);
    }

    [Test]
    public void ItsLidIsInSightOfAShipThatComesToTheQuay()
    {
        var (city, blocks, _) = Of(true);
        var lid = blocks.kits.Find(k => k.recipe.type == "the shut lid").corner + Vector3.up * 1.5f;
        var plan = city.Plan;
        foreach (float off in new[] { 150f, 300f, 600f })
        {
            var ship = plan.quay + plan.seaward * off;
            var eye = new Vector3(ship.x, 2.4f, ship.y);
            for (float t = 0.02f; t < 0.97f; t += 0.01f)
            {
                var p = Vector3.Lerp(eye, lid, t);
                Assert.That(city.land.worn[new Vector2(p.x, p.z)], Is.LessThan(p.y), $"hidden from {off} m off");
            }
        }
    }

    [Test]
    public void WhatHangsBetweenTheHousesStandsInNoWallAndOnNoStreet()
    {
        var (city, blocks, laid) = Of(true);
        Assert.That(laid.things, Is.GreaterThan(300));
        var hung = new HashSet<string> { "a weed line", "a fish line", "a washing line", "a curing rack", "a hammock", "a yard thing", "a back goat" };
        int looked = 0;
        foreach (var k in blocks.kits.Where(k => hung.Contains(k.recipe.type)))
        {
            looked++;
            var at = new Vector2(k.corner.x, k.corner.z);
            foreach (var s in city.Plan.streets) Assert.That(!s.way.Near(at) || s.way.Nearest(at, out _) > s.way.halfWidth, $"{k.recipe.type} on {s.name}");
            foreach (var p in city.Plan.plots) Assert.That(new SquareOblong(p.at, p.front, p.width, p.depth).Off(at), Is.GreaterThan(0f), $"{k.recipe.type} in {p.type.name}");
        }
        Assert.That(looked, Is.GreaterThan(300));
    }

    [Test]
    public void TheGreatGirthsGoFromWaterToWater()
    {
        var (city, _, laid) = Of(true);
        var kit = new SleeperKit("giant", city.land.shape.recipe, p => city.land.worn[p]);
        var line = kit.Girth(178f, 6f);
        Assert.That(city.land.worn[line[0]], Is.LessThan(2.5f));
        Assert.That(city.land.worn[line[^1]], Is.LessThan(2.5f));
        Assert.That(laid.girths, Is.GreaterThan(1000f));
        Assert.That(laid.lamps, Is.GreaterThan(60));
        var boxes = Of(true).blocks.held.SelectMany(h => h.Value.Select(b => Of(true).blocks.kits[h.Key].corner + Of(true).blocks.kits[h.Key].turn * b.centre)).ToList();
        Assert.That(boxes.Count, Is.InRange(200, 900));
        foreach (var b in boxes.Where(b => (new Vector2(b.x, b.z) - city.Plan.quay).magnitude > 8f))
            foreach (var s in city.Plan.streets) Assert.That(!s.way.Near(new Vector2(b.x, b.z)) || s.way.Nearest(new Vector2(b.x, b.z), out _) > s.way.halfWidth, $"a rope one cannot pass lies across {s.name}");
    }

    [Test]
    public void TheFlukeIsLitFromAboveOnItsUpperSide()
    {
        var fluke = Of(true).blocks.kits.Find(k => k.recipe.type == "the fluke").recipe;
        var tops = new Dictionary<Vector2Int, (float high, float up)>();
        foreach (var g in fluke.grown)
            for (int k = 0; k < g.vertices.Count; k++)
            {
                var v = g.vertices[k];
                if (v.y < 14f) continue;
                var at = new Vector2Int(Mathf.RoundToInt(v.x * 0.7f), Mathf.RoundToInt(v.z * 0.7f));
                if (!tops.TryGetValue(at, out var was) || v.y > was.high) tops[at] = (v.y, g.normals[k].y);
            }
        Assert.That(tops.Count, Is.GreaterThan(20));
        Assert.That(tops.Values.Count(t => t.up > 0f), Is.GreaterThan(tops.Count * 0.8f));
    }

    [Test]
    public void TheOldThicketsArePlantsOfTheirOwnWithADrawnEdge()
    {
        var (city, _, _) = Of(true);
        Assert.That(city.read.living.trees.Select(t => t.kind).Distinct(), Is.EqualTo(new[] { IslandPlant.OldThicket }));
        Assert.That(IslandLeaves.Of(PlantFields.GiantBiome, true), Is.EqualTo(LeafSheet.Hide));
        Assert.That(IslandLeaves.Of(PlantFields.GiantBiome, false), Is.Null);
        foreach (var kind in new[] { IslandPlant.OldThicket, IslandPlant.BackThicket, IslandPlant.ManeWeed })
        {
            var near = IslandPlantShapes.Leafed(kind, 0, IslandPlantShapes.Level.Whole, LeafSheet.Hide);
            var far = IslandPlantShapes.Leafed(kind, 0, IslandPlantShapes.Level.Far, LeafSheet.Hide);
            Assert.That(near.tris.Count / 3, Is.InRange(20, 1750), kind.ToString());
            Assert.That(far.tris.Count / 3, Is.LessThan(150), kind.ToString());
        }
    }
}
