// One made island as the game makes it, with what its broken cliffs must spare (#1660): its grid, its ways, sites, landings, water, fields and trees.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Isle
{
    public readonly int seed, key, n;
    public readonly float step, half;
    public readonly IslandPlan plan;
    public readonly MadeGround ground;
    public readonly IslandShape shape;
    public readonly IslandSites sites;
    public readonly float[] heights;
    public readonly List<KeptRound> kept = new();
    public readonly List<ForestTrees.Tree> trees = new();
    public readonly List<GrownPalm> palms = new();

    public string Name => $"s{seed}-{shape.recipe.biome.id}-{key}";

    static readonly object making = new();

    public Isle(int seed, int key)
    {
        this.seed = seed;
        this.key = key;
        lock (making)
        {
            var source = MadeIslands.Use(new IslandWorld());
            source.Only = key;
            var found = new List<IslandPlan>();
            foreach (var p in IslandLayout.All(seed, source.InWorld.HandMade(seed)))
                if (p.key == key) source.In(seed, p.i, p.j, found);
            plan = found[0];
            sites = source.SitesOf(seed, key);
        }
        ground = (MadeGround)plan.made;
        shape = ground.shape;
        half = plan.half;
        n = plan.GridPoints(out step);
        heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - half, j * step - half), out _, out _, out _);
        });
        var grown = IslandGrowth.For(shape, sites, seed, WorldSites.WeatherFrom(seed), ground);
        foreach (var t in grown.Every())
        {
            trees.AddRange(t.trees);
            palms.AddRange(t.palms);
        }
        Spared();
    }

    void Spared()
    {
        void Round(Vector2 at, float whole, float fades) => kept.Add(new KeptRound(new Vector3(at.x, Read(at), at.y), whole, fades));
        foreach (var w in shape.ways)
            for (int k = 1; k < w.points.Count; k++)
            {
                Vector2 a = new(w.points[k - 1].x, w.points[k - 1].z), b = new(w.points[k].x, w.points[k].z);
                int parts = Mathf.CeilToInt((b - a).magnitude / 2f);
                for (int t = 0; t <= parts; t++) Round(Vector2.Lerp(a, b, t / (float)Mathf.Max(1, parts)), w.halfWidth + 1.5f, 4f);
            }
        foreach (var site in sites.sites) Round(site.at, site.type.radius + 2f, 6f);
        foreach (var l in IslandCheck.Landings(shape)) Round(l.shore, 25f, 12f);
        foreach (var t in trees) Round(t.Local, 1.3f, 0.6f);
        foreach (var t in palms) Round(new Vector2(t.foot.x, t.foot.z), 1.3f, 0.6f);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var at = new Vector2(i * step - half, j * step - half);
                var g = MadeGround.GroundOf(ground.GroundAt(at));
                if (g is IslandGround.Road or IslandGround.River or IslandGround.Lake or IslandGround.Field) Round(at, step * 0.75f, 4f);
            }
    }

    float Read(Vector2 p) => ground.Shape(p, out _, out _, out _);

    public static string RockFor(string biome) => biome switch
    {
        "downs" => "chalk",
        "thorn" => "sandstone",
        _ => "basalt",
    };
}
