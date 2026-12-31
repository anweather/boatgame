// The city on the giant's back shown for what it lies on (#1794, City/Look/SleeperShown): only with the life before the city; its folds are the ground's own, metres deep, with nothing laid on them, whole to see from one place; its landing has its work and its workers their places at it; its shore's sand ends at one height; what is hung, tied and mended between its houses stands in no wall and on no street; the great girths go from water to water; and the old thickets are plants with a drawn edge of their own.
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
    public void ItsFoldsAreGroundMetresDeepAndWideAndNothingIsLaidOnThem()
    {
        var (city, blocks, _) = Of(true);
        var body = city.land.shape.recipe;
        float wide = (SleepingBody.OnTheIsland(body, Vector2.right) - SleepingBody.OnTheIsland(body, Vector2.zero)).magnitude, high = body.peak / SleepingBody.HighestUnit;
        foreach (var f in SleepingFolds.Lines.Where(f => f.line[0].x < 156f))
        {
            Assert.That(Mathf.Abs(f.up) * high, Is.GreaterThan(1.5f));
            Assert.That(f.half * 2f * wide, Is.GreaterThan(7.5f), "narrower than two squares of the ground's grid");
        }
        foreach (var k in blocks.kits)
        {
            var b = SleepingBody.OnTheBody(body, new Vector2(k.corner.x, k.corner.z));
            Assert.That(b.x < 156f && b.y < 250f, Is.False, $"{k.recipe.type} lies on the headland's face");
        }
    }

    [Test]
    public void ABodyWithNoFoldsIsTheGroundItWas()
    {
        var land = CityRecipes.Kept("giant").land;
        var plain = FreshIsland.Shape(land, 9);
        var folded = FreshIsland.Shape(land, 9);
        folded.recipe.Fold(true);
        Assert.That(plain.recipe.Folded, Is.False);
        var lid = SleepingBody.OnTheIsland(plain.recipe, new Vector2(131f, 240f));
        var back = SleepingBody.OnTheIsland(plain.recipe, new Vector2(350f, 310f));
        Assert.That(Mathf.Abs(folded.Height(lid) - plain.Height(lid)), Is.GreaterThan(2f));
        Assert.That(folded.Height(back), Is.EqualTo(plain.Height(back)).Within(0.05f));
        Assert.That(Of(false).city.land.shape.recipe.Folded, Is.False);
    }

    [Test]
    public void TheLidIsInFullSightFromThePalmAndTheGroundIsWhatWasShaped()
    {
        var (city, _, _) = Of(true);
        var body = city.land.shape.recipe;
        Vector3 Stood(Vector2 b, float up) => SleepingBody.OnTheIsland(body, b) is var p ? new Vector3(p.x, city.land.worn[p] + up, p.y) : default;
        var eye = Stood(SleepingFolds.Palm, 1.7f);
        int seen = 0;
        foreach (var b in SleepingFolds.Lines[0].line)
        {
            var lid = Stood(b + new Vector2(0f, 4f), 1f);
            bool clear = true;
            for (float t = 0.02f; t < 0.97f; t += 0.005f)
            {
                var p = Vector3.Lerp(eye, lid, t);
                clear &= city.land.worn[new Vector2(p.x, p.z)] < p.y;
            }
            if (clear) seen++;
            var on = SleepingBody.OnTheIsland(body, b);
            Assert.That(city.land.worn[on], Is.EqualTo(city.land.shape.Height(on)).Within(1.2f));
        }
        Assert.That(seen, Is.GreaterThan(SleepingFolds.Lines[0].line.Length * 0.7f));
    }

    [Test]
    public void TheShoresSandEndsAtOneHeightHoweverSteepTheShore()
    {
        var shape = Of(true).city.land.shape;
        foreach (float h in new[] { 1.4f, 2.6f, 5f, 8f })
        {
            shape.Under(Vector2.zero, h, 3f, 0f, IslandGround.Cliff, out float sand);
            Assert.That(sand, Is.EqualTo(IslandShape.SandEnds - h).Within(1e-4f));
        }
        Of(false).city.land.shape.Under(Vector2.zero, 5f, 3f, 0f, IslandGround.Cliff, out float was);
        Assert.That(was, Is.EqualTo(IslandShape.SandEnds - 5f).Within(1e-4f), "a living hide ends its sand at the beach with no life laid either");
    }

    [Test]
    public void TheLandingHasItsWorkAndEveryWorkerAPlaceOfTheirOwnAtIt()
    {
        var (city, blocks, _) = Of(true);
        var plan = city.Plan;
        var use = LandingUse.Of(plan, city.land.shape);
        foreach (LandingUse.Kind kind in System.Enum.GetValues(typeof(LandingUse.Kind))) Assert.That(use.stands.Exists(s => s.kind == kind), Is.True, $"no {kind}");
        foreach (var s in use.stands)
        {
            foreach (var w in plan.streets) Assert.That(!w.way.Near(s.at) || w.way.Nearest(s.at, out _) > w.way.halfWidth, $"{s.kind} on {w.name}");
            foreach (var p in plan.plots) Assert.That(new SquareOblong(p.at, p.front, p.width, p.depth).Off(s.at), Is.GreaterThan(0f), $"{s.kind} in {p.type.name}");
        }
        Assert.That(use.posts.Count, Is.InRange(30, 60));
        for (int a = 0; a < use.posts.Count; a++)
            for (int b = 0; b < a; b++) Assert.That((use.posts[a].at - use.posts[b].at).magnitude, Is.GreaterThan(0.5f), $"{a} stands in {b}");
        var town = TalkTowns.From(1, 9, plan, Vector2.zero);
        TalkTowns.Land(town, city.land.shape);
        var folk = new Folk(town);
        LandingWorkTold.To(folk, plan, city.land.shape);
        var there = new CityCrowd(folk).Everyone(3, 11f).Count(f => f.Shown && use.posts.Exists(p => (p.at - f.at).magnitude < 0.05f));
        Assert.That(there, Is.GreaterThan(20));
        Assert.That(LandingUse.Of(Of(false).city.Plan, Of(false).city.land.shape).stands, Is.Empty);
    }

    [Test]
    public void WhatStandsAtTheLandingIsSolidAndNobodyIsInItOrWorksWithNothingBeforeThem()
    {
        var (city, blocks, _) = Of(true);
        var plan = city.Plan;
        var use = LandingUse.Of(plan, city.land.shape);
        foreach (var s in use.stands)
        {
            int at = blocks.kits.FindIndex(k => (new Vector2(k.corner.x, k.corner.z) - s.at).magnitude < 0.01f);
            bool flat = s.kind is LandingUse.Kind.Mat or LandingUse.Kind.Coils;
            Assert.That(blocks.held.ContainsKey(at), Is.Not.EqualTo(flat), $"{s.kind} is solid");
        }
        var town = TalkTowns.From(1, 9, plan, Vector2.zero);
        TalkTowns.Land(town, city.land.shape);
        var folk = new Folk(town);
        LandingWorkTold.To(folk, plan, city.land.shape);
        var things = town.ground.things.FindAll(t => use.stands.Exists(s => s.kind.ToString() == t.what));
        Assert.That(things.Count, Is.GreaterThan(20));
        foreach (var p in use.posts) Assert.That(things.Exists(t => t.Holds(p.at, 0.1f)), Is.False, $"a place at {p.at - use.square.at} is in what stands there");
        var crowd = new CityCrowd(folk);
        int through = 0, seen = 0;
        for (float hour = 6f; hour < 20f; hour += 0.1f)
            foreach (var f in crowd.Everyone(3, hour))
            {
                if (!f.Shown || (f.at - use.square.at).magnitude > use.square.radius) continue;
                seen++;
                if (things.Exists(t => t.Holds(f.at))) through++;
                if (f.pose == CrowdPose.AtWork) Assert.That(use.stands.Exists(s => (s.at - f.at).magnitude < 3.2f), Is.True, $"{f.who.name} works on bare earth at {hour:0.0} h, {f.at - use.square.at}");
            }
        Assert.That(seen, Is.GreaterThan(3000));
        Assert.That(through, Is.Zero, "walked through what stands there");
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
    public void TheFarStacksAreLitFromAboveOnTheirTops()
    {
        var stack = Of(true).blocks.kits.Find(k => k.recipe.type == "a rock stack at the far point").recipe;
        var tops = new Dictionary<Vector2Int, (float high, float up)>();
        foreach (var g in stack.grown)
            for (int k = 0; k < g.vertices.Count; k++)
            {
                var v = g.vertices[k];
                if (v.y < 19f) continue;
                var at = new Vector2Int(Mathf.RoundToInt(v.x * 0.7f), Mathf.RoundToInt(v.z * 0.7f));
                if (!tops.TryGetValue(at, out var was) || v.y > was.high) tops[at] = (v.y, g.normals[k].y);
            }
        Assert.That(tops.Count, Is.GreaterThan(5));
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
