// The creatures of legend's grounds for the core's tests and tool (K43 to K45): the islands of a world that hold one, nearest home first, each settled, and the solid things a hoof or a foot goes round, its rocks and its trees' trunks, as the game raises them on a made island.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class LegendGrounds
{
    public static (List<PlacedIsland> placed, WorldSites sites) WorldOf(int seed)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        return (placed, WorldSites.Make(seed, placed));
    }

    public static float FromHome(PlacedIsland p) => World.Distance(p.centre, World.HomeCentre) / 1000f;

    public static List<PlacedIsland> Shadowed(List<PlacedIsland> placed, WorldSites w) =>
        placed.Where(p => RocIsland.Has(p, w.GrantOf(p), LegendSettings.Default)).OrderBy(FromHome).ToList();

    public static List<PlacedIsland> Mossed(List<PlacedIsland> placed, WorldSites w) =>
        placed.Where(p => UnicornIsland.Has(p, w.GrantOf(p), LegendSettings.Default)).OrderBy(FromHome).ToList();

    public static RocIsland Roc(int seed, PlacedIsland p, IslandShape shape) =>
        new(seed, p.key, p.centre, shape.recipe.LandReach, shape.Height, PaceSettings.Default, 0f, LegendSettings.Default);

    public static UnicornIsland Unicorn(int seed, PlacedIsland p, IslandShape shape, IslandSites sites, bool solid)
    {
        var ground = LegendGround.Of(shape, UnicornIsland.Cell, UnicornIsland.Steepest, solid ? Solids(seed, shape, sites, true, 0f) : null);
        return new UnicornIsland(seed, p.key, p.centre, ground, sites.draw, PaceSettings.Default, 0f, LegendSettings.Default);
    }

    public static List<Vector3> Solids(int seed, IslandShape shape, IslandSites sites, bool trunks, float leastRock)
    {
        var solids = new List<Vector3>();
        var r = shape.recipe;
        var plan = new IslandPlan { kind = r.form == Landform.Shelf ? IslandKind.Cay : IslandKind.High, seed = r.seed, half = Mathf.Ceil(r.Reach / 8f) * 8f, radius = r.radius, stretch = r.stretch, turn = r.turn, rough = r.rough, peak = r.peak };
        int n = plan.GridPoints(out float step);
        var made = new MadeGround(shape, plan.half, step);
        plan.made = made;
        var heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Shape(new Vector2(-plan.half + i * step, -plan.half + j * step), out _, out _, out _);
        });
        var weather = GroundLayers.WeatherFrom(seed);
        foreach (var rock in IslandRocks.Build(new IslandOptions(), plan, heights, n, step, new List<Vector2>(), weather).rocks)
            if (rock.size.x >= leastRock) solids.Add(new Vector3(rock.at.x, rock.at.z, Mathf.Max(rock.size.x, rock.size.z) * 0.5f));
        if (!trunks) return solids;
        foreach (var tile in IslandGrowth.For(shape, sites, seed, weather, made).Every())
        {
            foreach (var t in tile.trees)
                if (!ForestTrees.Low(t.kind)) solids.Add(new Vector3(t.foot.x, t.foot.z, t.Across * 0.5f));
            foreach (var t in tile.palms) solids.Add(new Vector3(t.Foot.x, t.Foot.y, 0.3f));
        }
        return solids;
    }

    public static DinosaurRange Range(int seed, PlacedIsland p, IslandShape shape, IslandSites sites)
    {
        var rocks = Solids(seed, shape, sites, false, 1.5f);
        var wide = LegendGround.Of(shape, DinosaurRange.LongNeckCell, LegendSettings.Default.longNeckSteepest, rocks, 1.5f);
        var narrow = LegendGround.Of(shape, DinosaurRange.PackCell, LegendSettings.Default.packSteepest, rocks, 0.6f);
        var landings = IslandCheck.Landings(shape).Select(l => l.shore).ToList();
        return new DinosaurRange(seed, p.key, p.centre, wide, narrow, landings, ShipAccess.Best(shape)?.at, PaceSettings.Default, 0f, LegendSettings.Default);
    }
}
