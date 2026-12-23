// The island tool's `water <folder> [trial|springs]` (#1593): the ten islands of experiment #1119 and the ten of #1316, each settled as the game settles it, said a line each (its lakes, their streams, its spring, what the flood and the lakes cost) and drawn from above into water.png: lakes blue, their lips red, rivers and streams light blue, the spring cyan, sites grey rings, ways brown.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class WaterTool
{
    public static readonly (string biome, int seed)[] Lakes =
    {
        ("pines", 34757), ("jungle", 82271), ("pines", 98109), ("jungle", 145623), ("glowmoss", 193137),
        ("palms", 201056), ("jungle", 208975), ("pines", 224813), ("jungle", 272327), ("pines", 288165),
    };

    public static readonly (string biome, int seed)[] Springs =
    {
        ("jungle", 32838), ("moor", 64514), ("cone", 80352), ("thorn", 214975), ("pines", 230813),
        ("moor", 238732), ("dryreef", 317922), ("ashgarden", 341679), ("jungle", 381274), ("pines", 405031),
    };

    const int Wide = 300, Across = 5;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : ".", which = args.Length > 2 ? args[2] : "";
        Directory.CreateDirectory(folder);
        var chosen = new List<(string biome, int seed)>();
        if (which != "springs") chosen.AddRange(Lakes);
        if (which != "trial") chosen.AddRange(Springs);
        var pictures = chosen.Select(x => One(x.biome, x.seed)).ToList();
        int rows = (pictures.Count + Across - 1) / Across;
        var sheet = new Picture(Across * (Wide + 6), rows * (Wide + 6));
        for (int k = 0; k < pictures.Count; k++)
            for (int y = 0; y < Wide; y++)
                for (int x = 0; x < Wide; x++)
                {
                    int at = (y * Wide + x) * 3;
                    sheet.Set(k % Across * (Wide + 6) + x, k / Across * (Wide + 6) + y, pictures[k].rgb[at] / 255f, pictures[k].rgb[at + 1] / 255f, pictures[k].rgb[at + 2] / 255f);
                }
        sheet.Save(Path.Combine(folder, "water.png"));
        Console.WriteLine("drawn into " + Path.Combine(folder, "water.png"));
        return 0;
    }

    static Picture One(string biome, int seed)
    {
        var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(biome), seed), out _);
        var bare = new Flood(shape.recipe.Reach, shape.Natural);
        double floods = Least(() => new Flood(shape.recipe.Reach, shape.Natural)), found = Least(() => HillWater.LakesOf(bare, HillWater.Hollows(bare)));
        double laid = Least(() => HillWater.Lay(shape, true));
        var sites = IslandMaker.Settle(shape, SiteGrant.Own);
        var spring = sites.sites.Find(x => x.type.id == SiteTypes.Spring);
        string lakes = shape.Water.lakes.Count == 0 ? "no lake" : string.Join("; ", shape.Water.lakes.Select(l => $"a lake of {l.area:0} m2, {l.deepest:0.0} m deep, {l.surface:0.0} m up"));
        string rise = spring == null ? $"no spring placed (it would rise {shape.Natural(shape.Water.Springs(shape)[0]):0.0} m up)" : $"its spring {spring.height:0.0} m up, {-HillWater.OverIts(shape, spring.at):+0.00;-0.00} m from it to the ground round it, {shape.Water.DrainedTo(bare, spring.at) / bare.Land * 100f:0.0}% of the land draining to it";
        Console.WriteLine($"{biome} {shape.recipe.form} {shape.recipe.radius:0} m, peak {shape.recipe.peak:0} m (seed {seed}): {lakes}; {shape.rivers.Count} watercourses; {rise}; the flood {floods:0.0} ms, finding the lakes {found:0.00} ms, all of it laid {laid:0.0} ms");
        return Drawn(shape, sites, spring);
    }

    static double Least(Action work)
    {
        double least = double.MaxValue;
        for (int k = 0; k < 5; k++)
        {
            var clock = Stopwatch.StartNew();
            work();
            least = Math.Min(least, clock.Elapsed.TotalMilliseconds);
        }
        return least;
    }

    static Picture Drawn(IslandShape shape, IslandSites sites, IslandSite spring)
    {
        var pic = new Picture(Wide, Wide);
        float reach = shape.recipe.OwnLandReach + 20f, step = 2f * reach / Wide;
        for (int y = 0; y < Wide; y++)
            for (int x = 0; x < Wide; x++)
            {
                var p = new Vector2(-reach + (x + 0.5f) * step, reach - (y + 0.5f) * step);
                float h = shape.Height(p);
                var ground = shape.GroundAt(p);
                if (h <= 0f) { pic.Set(x, y, 0.13f, 0.27f, 0.42f); continue; }
                if (ground == IslandGround.Lake) { pic.Set(x, y, 0.15f, 0.4f, 0.95f); continue; }
                if (ground == IslandGround.River) { pic.Set(x, y, 0.45f, 0.75f, 1f); continue; }
                if (ground == IslandGround.Road) { pic.Set(x, y, 0.5f, 0.3f, 0.12f); continue; }
                float gx = shape.Height(p + new Vector2(step, 0f)) - h, gy = shape.Height(p + new Vector2(0f, step)) - h;
                float light = Mathf.Clamp01(0.3f + 0.7f * Vector3.Dot(new Vector3(-gx / step, 1f, -gy / step).normalized, new Vector3(-0.5f, 0.7f, 0.5f)));
                float up = Mathf.Clamp01(h / shape.recipe.peak);
                pic.Set(x, y, Mathf.Lerp(0.55f, 0.85f, up) * light, Mathf.Lerp(0.68f, 0.8f, up) * light, Mathf.Lerp(0.42f, 0.7f, up) * light);
            }
        (int x, int y) At(Vector2 p) => ((int)((p.x + reach) / step), (int)((reach - p.y) / step));
        foreach (var s in sites.sites)
            for (int a = 0; a < 40; a++)
            {
                var (x, y) = At(s.at + new Vector2(Mathf.Cos(a * 0.157f), Mathf.Sin(a * 0.157f)) * s.type.radius);
                if (x >= 0 && y >= 0 && x < Wide && y < Wide) pic.Set(x, y, 0.2f, 0.2f, 0.2f);
            }
        foreach (var l in shape.Water.lakes)
        {
            var (x, y) = At(l.lip);
            pic.Dot(x, y, 2, 0.95f, 0.1f, 0.1f);
        }
        if (spring != null)
        {
            var (x, y) = At(spring.at);
            pic.Dot(x, y, 3, 0.1f, 0.95f, 0.95f);
        }
        return pic;
    }
}
