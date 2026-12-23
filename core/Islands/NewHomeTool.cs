// The island the old song leads to (S05), world by world: `new-home <from seed> <to seed> [folder]` prints a row a seed: the island chosen, its distance, biome, land, water, landing, anchorage and row, the room for the village, the rules that gave way, and what the finding cost; with a folder it draws one sheet there, new-homes.png: home and the first three seeds' new homes from above at one scale (the village's ground ringed white, as much again dashed, the landing red, the anchorage and its row yellow) and each from the sea 2 km off its landing.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class NewHomeTool
{
    public static int Run(string[] args)
    {
        int from = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 1, to = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : from;
        IslandWorld.Current.GrowHome(true);
        Table(from, to);
        if (args.Length > 3) Sheet(from, args[3]);
        return 0;
    }

    static NewHome Of(int seed) => NewHome.Of(seed, IslandWorld.Current.HandMade(seed));

    static void Table(int from, int to)
    {
        var c = CultureInfo.InvariantCulture;
        var rows = new string[to - from + 1];
        var homes = new NewHome[rows.Length];
        Parallel.For(0, rows.Length, k =>
        {
            var clock = Stopwatch.StartNew();
            var h = homes[k] = Of(from + k);
            double s = clock.Elapsed.TotalSeconds;
            rows[k] = h == null ? $"| {from + k} | none |" : string.Format(c, "| {0} | {1:0.0} | {2} | {3:0.00} | {4:0.0} | {5:0} | {6} {7:0} m | {8:0} | {9} | {10:0.00}, {11:0.0} m up | {12} | {13} | {14:0.0} s, {15} shaped, {16} settled, {17} neighbours |",
                h.worldSeed, h.km, h.shape.recipe.biome.name, h.shape.recipe.warmth, h.sites.land / 10000f, h.highest, h.water, h.waterFrom, h.landing.bearing, h.anchorage == null ? "none" : string.Format(c, "{0:0} m", h.anchorage.row), h.ground.share, h.ground.height, h.ground.roomToGrow ? h.ground.growShare.ToString("0.00", c) : "none", h.gaveWay.Count == 0 ? "none" : string.Join("; ", h.gaveWay.Select(NewHomeRules.Words)), s, h.shaped, h.settled, h.neighbours);
        });
        Console.WriteLine("| seed | km | biome | warmth | land (ha) | highest (m) | water from the fire | landing | row in | the village's ground | as much again | gave way | cost |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var r in rows) Console.WriteLine(r);
        Console.WriteLine($"{homes.Count(h => h != null && h.gaveWay.Count == 0)} of {rows.Length} by every rule");
    }

    sealed class Seen
    {
        public string name;
        public Func<Vector2, float> height;
        public Func<Vector2, Color> colour;
        public Vector2 middle, sea;
        public float canopy, reach;
        public NewHome home;
    }

    const int Across = 760, Gap = 12, Head = 58, SeaHigh = 190, Homes = 3;
    const float MetresAPixel = 2.6f, SeaFrom = 2000f, SeaField = 40f, SeaEye = 3f;

    static Seen Home(int seed)
    {
        var p = IslandPlan.Home(seed);
        return new Seen
        {
            name = "home (seed " + seed + ")", height = p.Height, middle = p.centre, sea = p.villageWay.normalized, canopy = 8f, reach = p.half,
            colour = q =>
            {
                float h = p.Height(q);
                return h < 2.2f ? new Color(0.86f, 0.8f, 0.62f) : Color.Lerp(new Color(0.28f, 0.5f, 0.2f), new Color(0.36f, 0.42f, 0.28f), Mathf.Clamp01(h / 200f));
            },
        };
    }

    static Seen Made(NewHome h) => new Seen
    {
        name = string.Format(CultureInfo.InvariantCulture, "seed {0}: {1}, {2:0} km off, {3:0} ha", h.worldSeed, h.shape.recipe.biome.name.ToLowerInvariant(), h.km, h.sites.land / 10000f),
        height = h.shape.Height, middle = Vector2.zero, sea = IslandShape.Compass(h.landing.bearing), canopy = h.shape.recipe.biome.canopy, reach = h.shape.recipe.Reach, home = h,
        colour = q => h.shape.recipe.biome.Look(h.shape.GroundAt(q)).colour,
    };

    static void Sheet(int from, string folder)
    {
        Directory.CreateDirectory(folder);
        var homes = new NewHome[Homes];
        Parallel.For(0, Homes, k => homes[k] = Of(from + k));
        var all = new List<Seen> { Home(from) };
        all.AddRange(homes.Where(h => h != null).Select(Made));
        var pic = new Picture(all.Count * (Across + Gap) + Gap, Head + Across + Gap + Head + SeaHigh + Gap);
        for (int k = 0; k < all.Count; k++)
        {
            int left = Gap + k * (Across + Gap);
            Above(pic, all[k], left, Head);
            FromTheSea(pic, all[k], left, Head + Across + Gap + Head);
            ThingsInteriorTool.Text(pic, left, 14, all[k].name, 3, Color.white);
            ThingsInteriorTool.Text(pic, left, Head + Across + Gap + 20, "from the sea, 2 km off", 3, Color.white);
        }
        ThingsInteriorTool.Text(pic, Gap, 40, string.Format(CultureInfo.InvariantCulture, "north up, {0:0} m across; white: the ground for the village, dashed: for as much again, red: the landing, yellow: the ship", Across * MetresAPixel), 2, Color.white);
        string path = Path.Combine(folder, "new-homes.png");
        pic.Save(path);
        Console.WriteLine("wrote " + path);
    }

    static Color Lit(Seen s, Vector2 p)
    {
        const float e = 3f;
        float gx = (s.height(p + new Vector2(e, 0f)) - s.height(p - new Vector2(e, 0f))) / (2f * e), gz = (s.height(p + new Vector2(0f, e)) - s.height(p - new Vector2(0f, e))) / (2f * e);
        float light = 0.35f + 0.75f * Mathf.Max(0f, Vector3.Dot(new Vector3(-gx, 1f, -gz).normalized, new Vector3(-0.5f, 0.7f, 0.5f).normalized));
        return s.colour(p) * light;
    }

    static Color Sea(float depth) => Color.Lerp(new Color(0.34f, 0.66f, 0.72f), new Color(0.07f, 0.22f, 0.38f), Mathf.Clamp01(depth / 14f));

    static void Above(Picture pic, Seen s, int left, int top)
    {
        Vector2 At(int x, int y) => s.middle + new Vector2(x - Across * 0.5f, Across * 0.5f - y) * MetresAPixel;
        Parallel.For(0, Across, y =>
        {
            for (int x = 0; x < Across; x++)
            {
                var p = At(x, y);
                float h = s.height(p);
                var c = h > 0f ? Lit(s, p) : Sea(-h);
                pic.Set(left + x, top + y, c.r, c.g, c.b);
            }
        });
        if (s.home == null) return;
        (int x, int y) Px(Vector2 p) => (left + Mathf.RoundToInt(Across * 0.5f + p.x / MetresAPixel), top + Mathf.RoundToInt(Across * 0.5f - p.y / MetresAPixel));
        void Ring(Vector2 at, float r, int dash)
        {
            for (int a = 0; a < 720; a++)
            {
                if (dash > 0 && a / dash % 2 == 1) continue;
                var (x, y) = Px(at + IslandShape.Compass(a * 0.5f) * r);
                pic.Dot(x, y, 1, 1f, 1f, 1f);
            }
        }
        var g = s.home.ground;
        Ring(g.fire, NewHomeRules.VillageRound, 0);
        if (g.roomToGrow) Ring(g.grow, NewHomeRules.VillageRound, 24);
        var shore = Px(s.home.landing.shore);
        if (s.home.anchorage != null)
        {
            for (int k = 0; k <= 60; k++)
            {
                var (x, y) = Px(Vector2.Lerp(s.home.landing.shore, s.home.anchorage.at, k / 60f));
                pic.Set(x, y, 1f, 0.85f, 0.2f);
            }
            var at = Px(s.home.anchorage.at);
            pic.Dot(at.x, at.y, 5, 1f, 0.85f, 0.2f);
        }
        pic.Dot(shore.x, shore.y, 4, 0.9f, 0.15f, 0.1f);
    }

    static void FromTheSea(Picture pic, Seen s, int left, int top)
    {
        float shore = 0f;
        for (float t = 0f; t < s.reach; t += 2f)
            if (s.height(s.middle + s.sea * t) > 0f) shore = t;
        float off = shore + SeaFrom;
        var eye = s.middle + s.sea * off;
        var forward = -s.sea;
        var right = new Vector2(forward.y, -forward.x);
        float focal = Across * 0.5f / Mathf.Tan(SeaField * 0.5f * Mathf.Deg2Rad), horizon = SeaHigh * 0.8f;
        Parallel.For(0, Across, x =>
        {
            var way = (forward + right * ((x + 0.5f - Across * 0.5f) / focal)).normalized;
            float cosine = Vector2.Dot(way, forward);
            int next = SeaHigh;
            for (int y = 0; y < SeaHigh; y++)
            {
                float up = Mathf.Clamp01((horizon - y) / horizon);
                pic.Set(left + x, top + y, Mathf.Lerp(0.82f, 0.45f, up), Mathf.Lerp(0.88f, 0.63f, up), Mathf.Lerp(0.94f, 0.87f, up));
            }
            for (int y = Mathf.CeilToInt(horizon); y < SeaHigh; y++) pic.Set(left + x, top + y, 0.14f, 0.36f, 0.5f);
            for (float t = SeaFrom * 0.8f; t < off + s.reach * 1.5f; t += 3f)
            {
                var p = eye + way * t;
                float h = s.height(p);
                if (h <= 0f) continue;
                float trees = h > 3f ? s.canopy * (0.55f + 0.45f * Seeded.Grain(7, Mathf.FloorToInt(p.x / 7f), Mathf.FloorToInt(p.y / 7f))) : 0f;
                int y = Mathf.CeilToInt(horizon - focal * (h + trees - SeaEye) / (t * cosine));
                if (y >= next) continue;
                var c = Color.Lerp(Lit(s, p) * (trees > 0f ? 0.8f : 1f), new Color(0.74f, 0.82f, 0.89f), 0.18f);
                for (int row = Mathf.Max(0, y); row < Mathf.Min(next, Mathf.CeilToInt(horizon) + 1); row++) pic.Set(left + x, top + row, c.r, c.g, c.b);
                next = y;
            }
        });
    }
}
