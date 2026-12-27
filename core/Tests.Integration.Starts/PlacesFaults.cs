// What is wrong with the people, the animals and the goods of the made islands and the great cities of one world, in words: one island of each kind, the nearest home, made and raised as the game does it, with its homes' people, their beasts, what lives ashore and its flax; and each great city's people through a day.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PlacesFaults
{
    const int Day = 3;

    static readonly float hour = (float)(PeopleSettings.Default.daySeconds / 24.0);

    static void Try(List<string> bad, string what, Action makes)
    {
        try
        {
            makes();
        }
        catch (Exception e)
        {
            bad.Add($"{what} threw {e.GetType().Name}, {e.Message} {string.Join(" < ", (e.StackTrace ?? "").Split('\n').Take(2).Select(l => l.Trim()))}");
        }
    }

    static (IslandWorld world, List<PlacedIsland> placed, WorldSites sites) Laid(int seed)
    {
        var world = AsAPlayerStarts.Tell(new IslandWorld());
        var placed = IslandLayout.All(seed, world.HandMade(seed));
        return (world, placed, WorldSites.Make(seed, placed));
    }

    public static List<string> Islands(int seed)
    {
        var bad = new List<string>();
        var (world, placed, sites) = Laid(seed);
        var home = world.Home(seed).centre;
        var source = MadeIslands.Use(world);
        foreach (var kind in placed.Where(p => !sites.cityKeys.Contains(p.key)).GroupBy(p => p.recipe.biome.id).OrderBy(g => g.Key))
        {
            var p = kind.OrderBy(o => World.Distance(o.centre, home)).First();
            string what = $"{kind.Key} {seed}:{p.key}";
            Try(bad, what, () =>
            {
                source.Only = p.key;
                var found = new List<IslandPlan>();
                source.In(seed, p.i, p.j, found);
                if (found.Count != 1) bad.Add($"{what}: {found.Count} islands found");
                else Island(seed, what, found[0], bad);
            });
        }
        return bad;
    }

    static void Island(int seed, string what, IslandPlan plan, List<string> bad)
    {
        if (plan.laid is HomesLand land)
        {
            foreach (string left in land.leftOut) bad.Add($"{what}: left out {left}");
            foreach (var laid in land.places)
            {
                var at = plan.centre + land.corner;
                Try(bad, $"{what}, the people of {laid.home.Said}", () =>
                {
                    var alive = new HomesAlive(laid, at, StartedWorld.rows, StartedWorld.frames, hour, null, Day);
                    if (alive.life.people.Count != laid.People) bad.Add($"{what}: {alive.life.people.Count} of {laid.People} people of {laid.home.Said}");
                    foreach (var one in alive.life.people)
                        if (one.stays.Count == 0) bad.Add($"{what}: {one.name} of {laid.home.Said} is never seen");
                    LivingVillage.Of(alive);
                    alive.WaysGround();
                });
                Try(bad, $"{what}, the beasts of {laid.home.Said}", () => new FarmBeasts(laid, at, Day, hour));
                Try(bad, $"{what}, the houses of {laid.home.Said}", () => new SmallPlace(laid.home.name, laid.Plan(), land.HeightHere, IslandHomePlaces.SightMost(laid.home.kind)));
            }
        }
        Try(bad, $"{what}, its flax", () => Flax.Stands(plan));
        Try(bad, $"{what}, its animals", () =>
        {
            var island = new RaisedIsland(plan, seed);
            foreach (var step in RaisingStep.ByMake) step.Make(island);
            if (plan.planted == null) return;
            var g = island.Of<IslandPlantsStep.Made>();
            new AshoreLife(new AshoreGround(plan.planted, plan.made, island.heights, island.n, island.step, plan.half, plan.radius, g.tall, g.solid), hour, p => 4f * p.high, null, null);
        });
    }

    public static List<string> Cities(int seed)
    {
        var bad = new List<string>();
        var (_, placed, sites) = Laid(seed);
        foreach (int key in sites.cityKeys)
        {
            var p = placed.Find(o => o.key == key);
            string what = $"the {sites.ThemeOf(key).id} city {sites.NameOf(key)} {seed}:{key}";
            Try(bad, what, () =>
            {
                var (shape, laid) = IslandsKept.Settled(seed, p.key, p.recipe, sites.GrantOf(p), sites.OrderOf(p));
                if (laid.city == null)
                {
                    bad.Add($"{what} is not laid");
                    return;
                }
                var town = TalkTowns.From(seed, key, laid.city);
                TalkTowns.Land(town, shape);
                var folk = new Folk(town);
                if (folk.people.Count == 0) bad.Add($"{what} has nobody in it");
                var crowd = new CityCrowd(folk);
                crowd.Day(Day);
                foreach (float h in new[] { 8f, 12f, 19f })
                    if (crowd.Everyone(Day, h).Count == 0) bad.Add($"{what}: nobody is out at {h}");
                new LivingCity(crowd, at => Mathf.Max(0f, shape.Height(at, out _, out _)));
                if (!town.spots.Exists(s => s.kind == TalkSpotKind.Shop)) bad.Add($"{what} has no shop");
            });
        }
        return bad;
    }
}
