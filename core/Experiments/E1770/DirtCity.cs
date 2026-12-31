// The chalk city planned on its island worn as today and on the same island where the dirt stays (#1819), counted alike: landings, anchorages, ships' water, homes, streets and ways, and where its places stand. city <folder> [seed ...]
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class DirtCity
{
    const int Key = 536674352;

    sealed class Counted
    {
        public List<(string what, string said)> rows = new();
        public List<Landing> landings;
        public Dictionary<string, Vector2> places = new();
        public CityPlan plan;
        public Dirt.Isle isle;
    }

    public static void Run(string folder, string[] args)
    {
        foreach (int seed in args.Length == 0 ? new[] { CityRecipes.Kept("chalk").seed } : args.Select(int.Parse))
        {
            Counted was = Of(seed, false), now = Of(seed, true);
            Console.WriteLine($"\n| chalk, seed {seed} | today | dirt stays |\n|---|---|---|");
            foreach (var (a, b) in was.rows.Zip(now.rows)) Console.WriteLine($"| {a.what} | {a.said} | {b.said} |");
            if (was.plan != null && now.plan != null) Relief.Row(new List<Picture> { Drawn(was), Drawn(now) }).Save(System.IO.Path.Combine(folder, $"city-{seed}.png"));
            foreach (var l in was.landings)
            {
                var near = now.landings.Count == 0 ? 9999f : now.landings.Min(n => (n.shore - l.shore).magnitude);
                if (near > 40f) Console.WriteLine($"the landing at {l.shore.x:0}:{l.shore.y:0} has its nearest {near:0} m off");
            }
            foreach (var (name, at) in was.places)
                if (now.places.TryGetValue(name, out var to)) Console.WriteLine($"{name}: {(to - at).magnitude:0} m from where it was ({at.x:0}:{at.y:0} to {to.x:0}:{to.y:0})");
        }
    }

    static Counted Of(int seed, bool stays)
    {
        var c = new Counted();
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = stays;
        var from = WorldSites.WeatherFrom(WorldSites.GameSeed);
        var bare = FreshIsland.Shape(recipe.land, seed);
        var land = new FreshLand(bare, from, recipe);
        bare.given = p => land.worn[p];
        c.landings = IslandCheck.Landings(bare);
        c.rows.Add(("landings on the bare island", c.landings.Count.ToString()));
        c.rows.Add(("places a ship can lie", ShipAccess.All(bare, c.landings).Count.ToString()));
        c.isle = new Dirt.Isle { asked = land.ages.asked, dirt = land.dirt, today = land.worn.v.Select(v => (int)(v * 65536.0)).ToArray() };
        var read = new LandRead(land);
        double cell = land.worn.cell * land.worn.cell;
        c.rows.Add(("sea as deep as a ship asks within 100 m of the shore", $"{Enumerable.Range(0, land.worn.v.Length).Count(k => land.worn.v[k] <= -read.ShipDeep && read.toDeep.v[k] <= 0f && Near(land.worn, k)) * cell / 1e4:0.0} ha"));
        c.rows.Add(("the best harbour", $"ships' water {read.harbour.deepOff:0} m off, {read.harbour.sheltered * 100:0} in 100 shut in, worth {read.harbour.score:0.00}"));
        LandFirst.By = new LandFirstCities(new[] { ("chalk.json", CityRecipes.TextOfCity("chalk")) }, dirtStays: stays);
        var order = new CityOrder { theme = CityRecipes.ThemeOf(recipe), name = "Tonos", key = Key, weatherFrom = from };
        var laid = LandFirst.By.Lay(new IslandShape(FreshIsland.Shape(recipe.land, seed).recipe), order);
        if (laid == null) c.rows.Add(("the city", "REFUSED: " + Why(recipe, seed, from)));
        else
        {
            var city = new FreshCity(FreshIsland.Shape(recipe.land, seed), from, Key, recipe);
            var said = new CityPromises(city);
            c.rows.Add(("promises broken", string.Join("; ", said.all.Where(p => !p.Kept).Select(p => p.name)) is { Length: > 0 } s ? s : "none"));
            var plan = c.plan = laid.plan;
            c.rows.Add(("homes", plan.Houses.ToString()));
            c.rows.Add(("buildings", plan.plots.Count.ToString()));
            c.rows.Add(("streets", $"{plan.streets.Count}, {plan.streets.Sum(x => x.Length):0} m"));
            c.rows.Add(("main ways", city.ways.all.Count.ToString()));
            c.rows.Add(("dug and raised", $"{city.level.cut:0} and {city.level.filled:0} m3"));
            c.rows.Add(("the pier's dry part", $"{LandFirstCities.DryPier(p => land.bed[p], plan):0} m of {(plan.quayEnd - plan.quay).magnitude:0}"));
            var shape = new IslandShape(FreshIsland.Shape(recipe.land, seed).recipe);
            var sites = IslandMaker.Settle(shape, SiteGrant.City, order);
            var slip = sites.city?.slip;
            c.rows.Add(("the slip", slip == null ? "none" : slip.Holds ? $"{slip.depth:0.0} m deep, a ship gets out" : $"NO WAY OUT, {slip.depth:0.0} m deep"));
            c.rows.Add(("boulders on built ground", (land.left?.stones.Count(b => plan.plots.Any(p => (p.at - new Vector2(b.x, b.y)).magnitude < Mathf.Max(p.width, p.depth) * 0.6f)) ?? 0).ToString()));
            c.places["the landing"] = plan.quay;
            c.places["the market"] = plan.market;
            if (plan.great != null) c.places["the great house"] = plan.great.at;
            if (sites.city?.shipyard != null) c.places["the shipyard"] = sites.city.shipyard.at;
        }
        LandFirst.By = null;
        return c;
    }

    static string Why(CityRecipe recipe, int seed, Vector2 from)
    {
        try
        {
            var city = new FreshCity(FreshIsland.Shape(recipe.land, seed), from, Key, recipe);
            var broken = new CityPromises(city).all.Where(p => !p.Kept && LandFirstCities.CannotDoWithout.Contains(p.name)).Select(p => $"{p.name} ({string.Join(", ", p.wrong.Take(2))})").ToList();
            float dry = LandFirstCities.DryPier(p => city.land.bed[p], city.Plan);
            if (dry > LandFirstCities.DryMost) broken.Add($"a pier {dry:0} m on dry land");
            return string.Join("; ", broken);
        }
        catch (Exception e) { return e.Message; }
    }

    static Picture Drawn(Counted c)
    {
        var p = Dirt.Map(c.isle, c.isle.today, c.isle.dirt?.lying, 1300, true);
        int w = c.isle.asked.wide;
        var land = Enumerable.Range(0, c.isle.today.Length).Where(k => c.isle.asked.ground[k] > 0).ToList();
        int x0 = Math.Max(0, land.Min(k => k % w) - 40), x1 = Math.Min(w - 1, land.Max(k => k % w) + 40), y1 = Math.Min(w - 1, land.Max(k => k / w) + 40);
        float per = 1300 / (float)(x1 - x0), cell = c.isle.asked.cell / 256f;
        void Dot(Vector2 at, float half, Color of)
        {
            float px = (at.x / cell + w / 2 - x0) * per, py = (y1 - (at.y / cell + w / 2)) * per, r = Mathf.Max(0.8f, half / cell * per);
            for (int j = (int)(py - r); j <= py + r; j++)
                for (int i = (int)(px - r); i <= px + r; i++)
                    if (i >= 0 && j >= 0 && i < p.width && j < p.height && (i - px) * (i - px) + (j - py) * (j - py) <= r * r + 0.5f) p.Set(i, j, of.r, of.g, of.b);
        }
        foreach (var s in c.plan.streets)
            for (int k = 1; k < s.way.points.Count; k++)
                for (float t = 0f; t <= 1f; t += 0.12f)
                {
                    var on = Vector3.Lerp(s.way.points[k - 1], s.way.points[k], t);
                    Dot(new Vector2(on.x, on.z), s.way.halfWidth, new Color(0.95f, 0.92f, 0.84f));
                }
        foreach (var b in c.plan.plots) Dot(b.at, Mathf.Min(b.width, b.depth) * 0.5f, new Color(0.55f, 0.16f, 0.12f));
        for (float t = 0f; t <= 1f; t += 0.02f) Dot(Vector2.Lerp(c.plan.quay, c.plan.quayEnd, t), 2.5f, new Color(0.25f, 0.18f, 0.12f));
        foreach (var l in c.landings) Dot(l.shore, 7f, new Color(0.1f, 0.1f, 0.6f));
        return p;
    }

    static bool Near(LandField h, int k)
    {
        int r = Mathf.RoundToInt(100f / h.cell), x = k % h.wide, y = k / h.wide;
        for (int a = 0; a < 16; a++)
            for (int d = 1; d <= r; d += 3)
            {
                int i = x + Mathf.RoundToInt(Mathf.Cos(a * Mathf.PI / 8f) * d), j = y + Mathf.RoundToInt(Mathf.Sin(a * Mathf.PI / 8f) * d);
                if (i >= 0 && j >= 0 && i < h.wide && j < h.wide && h.v[j * h.wide + i] > 0f) return true;
            }
        return false;
    }
}
