using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The giant landing as a town, in numbers and as facts for its maps: `giant-town [folder]` prints each home's walks, how the ways are used at dawn, noon and dusk, how the main street is lit and from where the brow is seen, and writes town.json and ground.png for tools/kit-bench/giant-maps.mjs to draw; `giant-town heights x0 z0 x1 z1 step` prints the ground's heights.
[PlaceTool("giant-town")]
public static class GiantTownTool
{
    const float X0 = 92f, Z0 = 74f, Wide = 306f, Deep = 262f, Step = 0.5f;

    public static int Run(string[] args)
    {
        var p = GiantLandingGround.Plan;
        if (args.Length > 6 && args[1] == "heights")
        {
            var v = args.Skip(2).Select(float.Parse).ToArray();
            var xs = Enumerable.Range(0, (int)((v[2] - v[0]) / v[4]) + 1).Select(i => v[0] + i * v[4]).ToArray();
            Console.WriteLine("z\\x  " + string.Join(" ", xs.Select(x => $"{x,5:0}")));
            for (float z = v[3]; z >= v[1]; z -= v[4]) Console.WriteLine($"{z,4:0} " + string.Join(" ", xs.Select(x => $"{p.H(new Vector2(x, z)),4:0.0}{(p.Off(new Vector2(x, z)) < 0f ? "=" : p.OffWalls(new Vector2(x, z)) < 0.5f ? "#" : p.OffRopes(new Vector2(x, z)) < 1f ? "~" : " ")}")));
            return 0;
        }
        var settlement = TestGroundVillages.Plan(GiantLanding.Key);
        var town = new GiantTown(p, settlement);
        foreach (GiantWalk walk in Enum.GetValues(typeof(GiantWalk)))
        {
            var (median, worst, whose, over, count) = town.Told(walk);
            Console.WriteLine($"{walk}: {count} homes, median {median:0} m, worst {worst:0} m ({whose}), {over} over 100 m: {string.Join(", ", town.homes.Where(h => h.walks.TryGetValue(walk, out float f) && f > 100f).OrderByDescending(h => h.walks[walk]).Take(6).Select(h => $"{h.building.household.name} {h.walks[walk]:0}"))}");
        }
        int grown = town.homes.Sum(h => h.who.grown), atHome = town.homes.Sum(h => h.works.Count(w => w == GiantHousehold.Home)), children = town.homes.Sum(h => h.who.children);
        Console.WriteLine($"{town.homes.Count} homes, {grown} grown, {children} children, {atHome} work at home; {string.Join(", ", town.homes.SelectMany(h => h.works).GroupBy(w => w).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}"))}");
        var (lit, dark) = town.Lit(GiantTown.Main, 7.5f);
        var (lanes, lanesDark) = town.Lit(GiantTown.Lane, 12.5f);
        var main = p.ways.Where(GiantTown.Main).Select(w => town.WidestLampGap(w.line, 5f)).ToList();
        var seen = town.BrowSeen();
        float loops = town.net.ShareInLoops(), brow = seen.Count(s => s.seen) / (float)seen.Count;
        Console.WriteLine($"lit: main street {lit * 100f:0}% (longest dark run {dark:0} m, widest gap between posts {main.Max():0} m), lanes {lanes * 100f:0}% ({lanesDark:0} m); {town.posts.Count} posts; the brow seen from {100f * brow:0}% of the ways; {loops * 100f:0}% of the ways on a loop");
        foreach (PlaceHour hour in Enum.GetValues(typeof(PlaceHour)))
            Console.WriteLine($"{hour}: main street {town.Carried(hour, GiantTown.Main) / town.Carried(hour, _ => true) * 100f:0}% of the walking; busiest {string.Join(", ", p.ways.Where(w => w.kind != GiantWay.Door).OrderByDescending(w => town.Busiest(hour, w)).Take(7).Select(w => $"{w.name} {town.Busiest(hour, w):0}"))}; the Fold {town.Busiest(hour, p.Way(GiantLanding.FoldName)):0}, Nape Way {town.Busiest(hour, p.Way(GiantLanding.NapeName)):0}; {town.Folk(hour).Count} people about");
        foreach (var f in GiantLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        string[] astride = { "the skin line", "the hem of a green", "a stile of the Fold", "the Last Knot", "the rope walk" };
        foreach (var (recipe, corner, _) in settlement.pieces.Where(q => q.recipe.seed is >= 900 and < 4000 && !astride.Contains(q.recipe.type) && !q.recipe.type.StartsWith("a garland") && !q.recipe.type.StartsWith("a line over")))
        {
            var at = new Vector2(corner.x, corner.z);
            if (p.Off(at) < 0.9f || p.OffWalls(at) < 1f || p.OffRopes(at) < 0.8f) Console.WriteLine($"NEAR {recipe.type} at {at}: {p.Off(at):0.0} m off the ways, {p.OffWalls(at):0.0} off the walls, {p.OffRopes(at):0.0} off the ropes");
        }
        if (args.Length < 2) return 0;
        Directory.CreateDirectory(args[1]);
        Ground(Path.Combine(args[1], "ground.png"));
        float[] P(Vector2 v) => new[] { v.x, v.y };
        File.WriteAllText(Path.Combine(args[1], "town.json"), JsonSerializer.Serialize(new
        {
            x0 = X0, z0 = Z0, wide = Wide, deep = Deep,
            ways = p.ways.Select(w => new { w.name, kind = w.kind.ToString(), w.half, line = w.line.Select(P), main = GiantTown.Main(w) }),
            ropes = p.ropes.Select(r => new { r.round, line = r.line.Select(P) }),
            buildings = p.buildings.Select(b => new { b.household.name, b.kit, b.household.lived, at = P(b.at), across = P(b.Across), b.wide, b.deep, quarter = GiantLanding.QuarterOf(b.at) }),
            stalls = p.stalls.Select(s => P(s.at)), boats = p.boats.Select(s => P(s.at)), places = p.places.Select(o => new { use = o.use.ToString(), o.name, at = P(o.at), o.reach }),
            market = P(p.Market), marketReach = GiantLanding.MarketReach, pipe = p.pipe.Select(P),
            feet = town.feet.ToDictionary(f => f.Key.ToString(), f => f.Value.Select(e => new[] { town.net.at[e.Key.a].x, town.net.at[e.Key.a].y, town.net.at[e.Key.b].x, town.net.at[e.Key.b].y, e.Value })),
            walks = Enum.GetValues(typeof(GiantWalk)).Cast<GiantWalk>().Select(w => { var (median, worst, whose, over, count) = town.Told(w); return new { walk = w.ToString(), median, worst, whose, over, count }; }),
            loops, gap = main.Max(), posts = town.posts.Select(P), lit, dark, lanesLit = lanes, browSeen = brow, homes = town.homes.Count, grown, children, atHome,
        }));
        return 0;
    }

    static void Ground(string file)
    {
        int w = (int)(Wide / Step), h = (int)(Deep / Step);
        var pic = new Picture(w, h);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = X0 + i * Step, z = Z0 + j * Step, y = GiantLandingGround.HeightAt(x, z);
                float dx = GiantLandingGround.HeightAt(x + 1f, z) - GiantLandingGround.HeightAt(x - 1f, z), dz = GiantLandingGround.HeightAt(x, z + 1f) - GiantLandingGround.HeightAt(x, z - 1f);
                float light = y < 0f ? 1f : Mathf.Clamp(0.97f + 0.12f * (dz * 0.6f - dx * 0.5f), 0.78f, 1.04f);
                bool line = Mathf.Floor(y / 2f) != Mathf.Floor(GiantLandingGround.HeightAt(x + Step, z) / 2f) || Mathf.Floor(y / 2f) != Mathf.Floor(GiantLandingGround.HeightAt(x, z + Step) / 2f);
                var c = y < 0f ? new Color(0.68f, 0.79f, 0.84f) : new Color(0.9f, 0.89f, 0.87f);
                float dim = light * (y > 0f && line ? 0.95f : 1f);
                pic.Set(i, h - 1 - j, c.r * dim, c.g * dim, c.b * dim);
            }
        pic.Save(file);
    }
}
