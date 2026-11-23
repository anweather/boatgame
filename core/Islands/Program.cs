// The island tool (D24): `census` counts the islands the world holds today and could hold, `sheet` draws generated islands seen from above into a PNG, `world` draws the island maker's whole world map.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "census";
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1;
        switch (what)
        {
            case "census":
                Census(seed);
                return 0;
            case "sheet":
                Sheet(seed, args.Length > 2 ? args[2] : "islands.png", args.Length > 3 ? int.Parse(args[3]) : 20, args.Length > 4 && args[4] == "world");
                return 0;
            case "asks":
                Asks(seed, args.Length > 2 ? int.Parse(args[2]) : 3);
                return 0;
            case "faults":
                Faults(seed);
                return 0;
            case "world":
                WorldMap(seed, args.Length > 2 ? args[2] : "world.png");
                return 0;
        }
        Console.WriteLine("islands census|sheet|world [seed] [out.png] [count] [world]");
        return 1;
    }

    static void Census(int seed)
    {
        Console.WriteLine($"# The world today (seed {seed}): {World.SquaresAround} x {World.SquaresNorthSouth} squares of {IslandPlan.Square / 1000f:0} km, {World.Around / 1000f:0} x {World.NorthSouth / 1000f:0} km");
        var kinds = new Dictionary<IslandKind, int>();
        var all = new List<IslandPlan>();
        double land = 0;
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                var p = IslandPlan.For(seed, i, j);
                if (p == null) continue;
                all.Add(p);
                kinds[p.kind] = kinds.TryGetValue(p.kind, out var n) ? n + 1 : 1;
                land += Math.PI * p.radius * p.radius * p.stretch;
            }
        all.Add(IslandPlan.Wreck(seed));
        all.Add(IslandPlan.Forest(seed));
        Console.WriteLine($"islands: {all.Count} ({string.Join(", ", kinds.Select(k => $"{k.Key} {k.Value}"))}, plus the wreck cay and the forest island)");
        Console.WriteLine($"land: about {land / 1e6:0.0} km2 of {World.Around * World.NorthSouth / 1e6:0} km2 of sea ({land / (World.Around * World.NorthSouth) * 100:0.000}%)");
        var gaps = all.Select(a => all.Where(b => b != a).Min(b => World.Distance(a.centre, b.centre))).OrderBy(d => d).ToList();
        Console.WriteLine($"nearest neighbour: least {gaps[0] / 1000f:0.0} km, median {gaps[gaps.Count / 2] / 1000f:0.0} km, most {gaps[^1] / 1000f:0.0} km");
        Console.WriteLine();
        Console.WriteLine("# How far an island's top is seen (over the curve; haze aside)");
        Console.WriteLine("| world radius | from the deck (2.5 m) to a 20 m palm top | to a 60 m hill | to a 150 m peak | from a 60 m hilltop to a 60 m hill |");
        Console.WriteLine("|---|---|---|---|---|");
        foreach (float km in new[] { 600f, 2000f, 6371f })
        {
            var s = new SphereWorld(km * 1000f);
            string F(float eye, float top) => $"{(s.Horizon(eye) + s.Horizon(top)) / 1000f:0.0} km";
            Console.WriteLine($"| {km:0} km | {F(2.5f, 20f)} | {F(2.5f, 60f)} | {F(2.5f, 150f)} | {F(60f, 60f)} |");
        }
        Console.WriteLine();
        Console.WriteLine("# How many islands other layouts would hold (the same 240 x 120 km)");
        Console.WriteLine("| layout | squares | islands | typical gap | raft (4 kn) | ship (8 kn) |");
        Console.WriteLine("|---|---|---|---|---|---|");
        foreach (var (name, sq, share) in new[] { ("today: 6 km, 62% hold one", 6f, 0.62f), ("5 km, 62%", 5f, 0.62f), ("4 km, 62%", 4f, 0.62f), ("3 km, 50%", 3f, 0.5f), ("8 km, 75%", 8f, 0.75f), ("12 km archipelagos of 5", 12f, 0.7f * 5f) })
        {
            int squares = (int)(240f / sq) * (int)(120f / sq);
            float gap = sq / Mathf.Sqrt(Mathf.Min(share, 1f)) * (share > 1f ? 0.45f : 1f);
            Console.WriteLine($"| {name} | {squares} | {squares * share:0} | {gap:0.0} km | {Hours(gap, 2.06f)} | {Hours(gap, 4.1f)} |");
        }
        Console.WriteLine($"| sailing round the world, east to west | | | {World.Around / 1000f:0} km | {Hours(World.Around / 1000f, 2.06f)} | {Hours(World.Around / 1000f, 4.1f)} |");
        Console.WriteLine();
        Console.WriteLine("# The island maker over today's squares");
        var biomes = new Dictionary<string, int>();
        var forms = new Dictionary<Landform, int>();
        int tried = 0, forced = 0, beaches = 0, landings = 0, islands = 0, points = 0, minors = 0, majors = 0, faulty = 0;
        var profiles = new Dictionary<IslandProfile, int>();
        var sizes = new Dictionary<SiteSize, int>();
        var greats = new Dictionary<string, int>();
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                if (IslandPlan.For(seed, i, j) == null || (i == 0 && j == 0)) continue;
                var shape = IslandMaker.Fitted(IslandRecipe.Roll(seed, i, j), out int tries);
                islands++;
                tried += tries;
                if (tries > IslandMaker.Tries) forced++;
                biomes[shape.recipe.biome.name] = biomes.TryGetValue(shape.recipe.biome.name, out var b) ? b + 1 : 1;
                forms[shape.recipe.form] = forms.TryGetValue(shape.recipe.form, out var f) ? f + 1 : 1;
                beaches += shape.recipe.beaches;
                landings += IslandCheck.Landings(shape).Count;
                var plan = SitePlanner.Plan(shape);
                profiles[plan.profile] = profiles.TryGetValue(plan.profile, out var pc) ? pc + 1 : 1;
                sizes[plan.size] = sizes.TryGetValue(plan.size, out var sc) ? sc + 1 : 1;
                points += plan.Points;
                minors += plan.Count(SiteTier.Minor);
                majors += plan.Count(SiteTier.Major);
                if (plan.Count(SiteTier.Great) > 0) greats[plan.draw.type.name] = greats.TryGetValue(plan.draw.type.name, out var gc) ? gc + 1 : 1;
                faulty += SiteRules.Faults(plan).Count > 0 ? 1 : 0;
            }
        Console.WriteLine($"{islands} islands shaped and checked; {tried / (float)islands:0.00} shapings each, {forced} given beaches by force; {beaches / (float)islands:0.0} beaches and {landings / (float)islands:0.0} landings an island");
        Console.WriteLine("biomes: " + string.Join(", ", biomes.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}")));
        Console.WriteLine("landforms: " + string.Join(", ", forms.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}")));
        Console.WriteLine();
        Console.WriteLine("# Sites (D26)");
        Console.WriteLine("sizes: " + string.Join(", ", sizes.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")) + $" (land under {SiteRules.TinyLand / 1e4f:0.#} ha tiny, {SiteRules.SmallLand / 1e4f:0.#} small, {SiteRules.MediumLand / 1e4f:0.#} medium)");
        Console.WriteLine("profiles: " + string.Join(", ", profiles.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")));
        Console.WriteLine($"an island: {points / (float)islands:0.0} points, {minors / (float)islands:0.0} minor and {majors / (float)islands:0.0} major sites; islands breaking a site rule: {faulty}");
        Console.WriteLine("great sites: " + string.Join(", ", greats.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}")));
    }

    static void Asks(int seed, int days)
    {
        var sea = new MadeSea(seed);
        int home = IslandRecipe.Key(0, 0);
        foreach (var p in sea.Near(home, 3)) sea.sighted.Add(p);
        sea.charted.Add(sea.Near(home, 1)[0]);
        for (int day = 0; day < days; day++)
        {
            Console.WriteLine($"Day {day} at home:");
            foreach (var a in AskBoard.For(seed, home, day, sea))
                Console.WriteLine($"  [{a.archetype}] \"{a.words}\" {string.Join(", then ", a.steps.Select(s => $"{s.kind} {(s.what == AskStep.AnyThing ? "" : s.what + " ")}x{s.need}{(s.where >= 0 ? " at " + sea.Name(s.where) : "")}"))}{(double.IsInfinity(a.until) ? "" : $", within {(a.until - a.offered) / 3600:0.0} h")} -> {a.reward}");
        }
    }

    static void Faults(int seed)
    {
        var counts = new Dictionary<string, int>();
        foreach (var b in Biomes.All)
            for (int k = 0; k < 30; k++)
            {
                var r = IslandRecipe.Of(b, seed * 7 + k * 31);
                var shape = new IslandShape(r);
                IslandCheck.Fit(shape, out var faults);
                string key = $"{r.reef}: " + (faults.Count == 0 ? "fit" : string.Join("; ", faults.Select(f => f.Split('(')[0])));
                counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;
            }
        foreach (var kv in counts.OrderBy(k => k.Key)) Console.WriteLine($"{kv.Value,4}  {kv.Key}");
    }

    static string Hours(float km, float metresASecond)
    {
        float h = km * 1000f / metresASecond / 3600f;
        return h < 1f ? $"{h * 60f:0} min" : $"{h:0.0} h";
    }

    static void Sheet(int seed, string path, int count, bool fromWorld)
    {
        var shapes = new List<IslandShape>();
        if (fromWorld)
        {
            var squares = new List<(int i, int j)>();
            for (int j = -10; j < 10; j++)
                for (int i = -20; i < 20; i++)
                    if (!(i == 0 && j == 0) && IslandPlan.For(seed, i, j) != null) squares.Add((i, j));
            foreach (var (i, j) in squares.OrderBy(s => s.i * s.i + s.j * s.j).Take(count)) shapes.Add(IslandMaker.For(seed, i, j));
        }
        else shapes = IslandMaker.Sheet(seed, count);
        const int Tile = 240, Cols = 5;
        int rows = (shapes.Count + Cols - 1) / Cols;
        var pic = new Picture(Tile * Cols, Tile * rows);
        for (int k = 0; k < shapes.Count; k++)
        {
            Draw(pic, shapes[k], (k % Cols) * Tile, (k / Cols) * Tile, Tile);
            pic.Number((k % Cols) * Tile + 6, (k / Cols) * Tile + 6, k + 1, 3);
            var landings = IslandCheck.Landings(shapes[k]);
            var plan = SitePlanner.Plan(shapes[k]);
            Console.WriteLine($"{k + 1,2}. {shapes[k].recipe.Line()}; {landings.Count} landing{(landings.Count == 1 ? "" : "s")}");
            Console.WriteLine($"    {plan.size} {plan.profile}, {plan.Points} points; draw: {plan.Why}");
            foreach (var site in plan.sites.OrderByDescending(x => x.type.tier)) Console.WriteLine($"      {site.Line()}");
            var faults = SiteRules.Faults(plan);
            if (faults.Count > 0) Console.WriteLine("    FAULTS: " + string.Join("; ", faults));
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path}");
    }

    static void Draw(Picture pic, IslandShape shape, int ox, int oy, int tile)
    {
        var d = new IslandDraft(shape, tile + 1);
        var biome = shape.recipe.biome;
        for (int y = 0; y < tile; y++)
            for (int x = 0; x < tile; x++)
            {
                int j = tile - 1 - y, k = j * d.cells + x;
                var g = d.grounds[k];
                float h = d.heights[k];
                var c = biome.Look(g).colour;
                if (g == IslandGround.Deep || g == IslandGround.Shallows)
                {
                    float t = Mathf.Clamp01(-h / 14f);
                    c = Color.Lerp(Biomes.ShallowWater.colour, Biomes.DeepWater.colour, Mathf.Sqrt(t));
                }
                else if (g >= IslandGround.Beach && g != IslandGround.Lake)
                {
                    float dx = d.heights[k + 1] - h, dz = d.heights[k + d.cells] - h;
                    float light = Mathf.Clamp(1f + (-dx + dz) / d.step * 0.6f, 0.55f, 1.35f);
                    c = new Color(c.r * light, c.g * light, c.b * light, 1f);
                }
                pic.Set(ox + x, oy + y, c.r, c.g, c.b);
            }
        foreach (var l in IslandCheck.Landings(shape))
        {
            int px = ox + (int)((l.shore.x + d.reach) / d.step), py = oy + tile - 1 - (int)((l.shore.y + d.reach) / d.step);
            pic.Dot(px, py, 3, 0.9f, 0.1f, 0.1f);
        }
        foreach (var site in SitePlanner.Plan(shape).sites)
        {
            int px = ox + (int)((site.at.x + d.reach) / d.step), py = oy + tile - 1 - (int)((site.at.y + d.reach) / d.step);
            if (site.type.tier == SiteTier.Great) Ring(pic, px, py, Mathf.Max(5, (int)(site.type.radius / d.step)), 1f, 0.82f, 0.1f);
            else if (site.type.tier == SiteTier.Major) Square(pic, px, py, 3, 1f, 0.5f, 0.05f);
            else pic.Dot(px, py, 2, 1f, 1f, 1f);
        }
        int bar = Mathf.RoundToInt(100f / d.step);
        for (int x = 0; x < bar; x++)
            for (int t = 0; t < 2; t++) pic.Set(ox + 8 + x, oy + tile - 10 + t, 1f, 1f, 1f);
        for (int x = 0; x < tile; x++)
        {
            pic.Set(ox + x, oy, 0f, 0f, 0f);
            pic.Set(ox, oy + x, 0f, 0f, 0f);
        }
    }

    static void Ring(Picture pic, int cx, int cy, int r, float cr, float cg, float cb)
    {
        for (int a = 0; a < 360; a += 2)
            for (int t = 0; t < 2; t++)
            {
                float rad = a * Mathf.Deg2Rad;
                pic.Set(cx + (int)Mathf.Round(Mathf.Cos(rad) * (r + t)), cy + (int)Mathf.Round(Mathf.Sin(rad) * (r + t)), cr, cg, cb);
            }
        pic.Dot(cx, cy, 2, cr, cg, cb);
    }

    static void Square(Picture pic, int cx, int cy, int r, float cr, float cg, float cb)
    {
        for (int y = -r; y <= r; y++)
            for (int x = -r; x <= r; x++)
                if (System.Math.Abs(x) == r || System.Math.Abs(y) == r) pic.Set(cx + x, cy + y, cr, cg, cb);
    }

    static void WorldMap(int seed, string path)
    {
        const int PerSquare = 12;
        int w = World.SquaresAround * PerSquare, h = World.SquaresNorthSouth * PerSquare;
        var pic = new Picture(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) pic.Set(x, y, 0.05f, 0.16f, 0.30f);
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                if (IslandPlan.For(seed, i, j) == null) continue;
                int cx = (i + 20) * PerSquare + PerSquare / 2, cy = (9 - j) * PerSquare + PerSquare / 2;
                Color c = i == 0 && j == 0 ? new Color(1f, 1f, 1f, 1f) : IslandRecipe.Roll(seed, i, j).biome.Look(IslandGround.Low).colour;
                pic.Dot(cx, cy, 3, c.r, c.g, c.b);
            }
        pic.Save(path);
        Console.WriteLine($"wrote {path} ({w} x {h}, a dot an island coloured by its biome's low ground; north up, home white)");
    }
}
