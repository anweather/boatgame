// One island as the game makes it, with what its broken cliffs must spare (#1660): a made island by its key, the birds' cliff city, or the home island.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class BrokenCliffsIsle
{
    public readonly int seed, n;
    public readonly float step, half;
    public readonly IslandPlan plan;
    public readonly MadeGround ground;
    public readonly IslandShape shape;
    public readonly Biome biome;
    public readonly float[] heights;
    public readonly List<KeptRound> kept;
    public readonly List<ForestTrees.Tree> trees = new();
    public readonly List<GrownPalm> palms = new();
    public readonly string name;
    public readonly IslandSites sites;

    static readonly object making = new();

    public LayerPage Page => shape == null ? null : CliffsKept.PageOf(biome.id);

    public BrokenCliffs Broken(string walls, bool inLayers) => new(heights, n, step, half, RockSeed, WallSets.Of(walls, Rock), kept, default, inLayers ? Page : null, inLayers && shape != null && biome.wetness > CliffsKept.WetFrom);

    public int RockSeed => shape != null ? shape.recipe.seed : 1660;

    public string Rock => name.Contains("home") ? "chalk" : CliffsKept.RockOf(biome.id);

    public BrokenCliffsIsle(string which)
    {
        seed = int.Parse(which.Split(':')[0]);
        string key = which.Split(':')[1];
        lock (making)
        {
            if (key == "home")
            {
                plan = IslandPlan.MakeHome(seed);
                biome = Array.Find(Biomes.All, b => b.id == "palms");
            }
            else
            {
                var source = MadeIslands.Use(new IslandWorld());
                PlacedIsland placed = key == "birds" ? source.CityOf(seed, "cliff") : null;
                if (placed == null)
                    foreach (var p in IslandLayout.All(seed, source.InWorld.HandMade(seed)))
                        if (p.key.ToString() == key) placed = p;
                source.Only = placed.key;
                var found = new List<IslandPlan>();
                source.In(seed, placed.i, placed.j, found);
                plan = found[0];
                sites = source.SitesOf(seed, placed.key);
                ground = (MadeGround)plan.made;
                shape = ground.shape;
                biome = shape.recipe.biome;
            }
        }
        name = $"s{seed}-{(key == "home" ? "" : biome.id + "-")}{key}";
        half = plan.half;
        n = plan.GridPoints(out step);
        heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Shape(plan.centre + new Vector2(i * step - half, j * step - half), out _, out _, out _);
        });
        if (shape == null)
        {
            trees.AddRange(GrownForest.Place(plan, heights, n, step));
            kept = CliffsKept.OfHome(plan, trees, heights, n, step);
            return;
        }
        var growth = IslandGrowth.For(shape, sites, seed, WorldSites.WeatherFrom(seed), ground);
        foreach (var t in growth.Every())
        {
            trees.AddRange(t.trees);
            palms.AddRange(t.palms);
        }
        var bare = plan.bare;
        kept = CliffsKept.Of(ground, sites, trees, palms, bare == null ? null : p => bare(p), n, step, CliffsKept.TrailOver(growth, sites));
    }

    public IslandGround GroundAt(Vector2 local, float up, float level, out float sand)
    {
        if (ground != null) return MadeGround.GroundOf(ground.UnderAt(local, out sand));
        sand = up < 2.2f ? 1f : -1f;
        return level < 0.7f ? IslandGround.Cliff : up < 60f ? IslandGround.Low : IslandGround.Mid;
    }
}
