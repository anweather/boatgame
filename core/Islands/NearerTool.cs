// The island tool's `nearer [seed] [--from <km>] [--to <km>] [--png <folder>] [--speeds <file>] [--sail] [--grown] [--list]` (C70, the owner's "about 6 to 8 km from the start", kept in reserve since the testing teleport): every island whose middle lies within the band from the starting island's, its biome, size and land, then for each of Small size or more a bone city laid on it as the island maker lays one (its own order: the bone theme, its world name, the weather's side) with the world itself unchanged: the quay's end and its straight distance and bearing from the starting island, the homes, people, wall, gates and towers, the plots wanted and laid, and the reasons the world's own rules would refuse it (a city within WorldSites.CitiesApartKm of another, nearer home than HomeCityBeyondKm); the best is the one in the band with a quay, its wall standing and the most homes laid of those wanted; with --png its plan from above, with --grown the least change, the best island grown to Medium and Large with its biome, seed and middle kept, and Rik's island's recipe in its place, each laid the same; with --sail the passage to it (and to it grown) beside Rik's, raft, canoe and ship, plain and hurried by C70's rules and C67's.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class NearerTool
{
    public const float FromKm = 6f, ToKm = 8f, ListFromKm = 4f, ListToKm = 10f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public sealed class Tried
    {
        public PlacedIsland island;
        public string name, biome, size;
        public float centreKm, quayKm, bearing, land;
        public CityPlan plan;
        public IslandShape shape;
        public List<string> refused = new();
        public bool InBand => quayKm >= FromKm && quayKm <= ToKm;
        public bool HasQuay => plan != null && plan.quayEnd != Vector2.zero;
        public bool Walled => plan?.wall != null && plan.wall.Stands;
        public float Filled => plan == null || plan.housesWanted == 0 ? 0f : plan.Houses / (float)plan.housesWanted;
    }

    public static CityOrder BoneOrder(WorldSites ws, PlacedIsland p) =>
        new CityOrder { theme = CityThemes.All.First(t => t.id == CityThemes.Bone), name = ws.NameOf(p.key), key = p.key, weatherFrom = WorldSites.WeatherFrom(ws.worldSeed) };

    public static List<Tried> Candidates(int seed, List<PlacedIsland> placed, WorldSites ws, float fromKm, float toKm, bool lay)
    {
        var wreck = IslandPlan.Wreck(seed).centre;
        var home = World.HomeCentre;
        var list = new List<Tried>();
        foreach (var p in placed)
        {
            float km = World.Distance(p.centre, wreck) / 1000f;
            if (km < fromKm || km > toKm) continue;
            list.Add(new Tried { island = p, name = ws.NameOf(p.key), biome = p.recipe.biome.id, size = SiteRules.SizeOf(p.recipe.EstimatedLand).ToString(), centreKm = km, land = p.recipe.EstimatedLand });
        }
        list.Sort((a, b) => a.centreKm.CompareTo(b.centreKm));
        if (!lay) return list;
        System.Threading.Tasks.Parallel.ForEach(list.Where(t => SiteRules.SizeOf(t.island.recipe.EstimatedLand) >= SiteSize.Small).ToList(), t =>
        {
            var shape = IslandMaker.Fitted(t.island.recipe, out _);
            var sites = IslandMaker.Settle(shape, SiteGrant.City, BoneOrder(ws, t.island));
            t.shape = shape;
            t.plan = sites.city;
            if (t.plan == null) return;
            var quay = t.island.centre + t.plan.quayEnd;
            t.quayKm = (quay - wreck).magnitude / 1000f;
            t.bearing = Passage.BearingOf(quay - wreck);
        });
        foreach (var t in list)
        {
            if (SiteRules.SizeOf(t.island.recipe.EstimatedLand) < SiteSize.Medium) t.refused.Add("smaller than a city's Medium island");
            if (World.Distance(t.island.centre, home) < WorldSites.HomeCityBeyondKm * 1000f) t.refused.Add($"{World.Distance(t.island.centre, home) / 1000f:0.0} km from home, under {WorldSites.HomeCityBeyondKm:0}");
            foreach (var c in ws.cityKeys)
            {
                float apart = World.Distance(ws.CentreOf(c), t.island.centre) / 1000f;
                if (c != t.island.key && apart < WorldSites.CitiesApartKm) t.refused.Add($"{apart:0.0} km from {ws.NameOf(c)}, under {WorldSites.CitiesApartKm:0}");
            }
            if (ws.cityKeys.Contains(t.island.key)) t.refused.Add($"already the city {ws.NameOf(t.island.key)}");
        }
        return list;
    }

    public static Tried Best(IEnumerable<Tried> tried) =>
        tried.Where(t => t.plan != null && t.InBand && t.HasQuay)
            .OrderByDescending(t => t.Walled)
            .ThenByDescending(t => Mathf.Min(1f, t.Filled))
            .ThenByDescending(t => t.plan.Houses)
            .FirstOrDefault();

    public static int Run(string[] args)
    {
        var rest = new List<string>();
        string folder = null, speedsFile = null;
        float fromKm = ListFromKm, toKm = ListToKm;
        bool sail = args.Contains("--sail"), list = args.Contains("--list");
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; continue; }
            if (args[k] == "--speeds") { speedsFile = args[++k]; continue; }
            if (args[k] == "--from") { fromKm = float.Parse(args[++k], Inv); continue; }
            if (args[k] == "--to") { toKm = float.Parse(args[++k], Inv); continue; }
            if (!args[k].StartsWith("--")) rest.Add(args[k]);
        }
        int seed = rest.Count > 0 ? int.Parse(rest[0], Inv) : WorldSites.GameSeed;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var (placed, ws) = Passage.WorldOf(seed);
        var wreck = IslandPlan.Wreck(seed).centre;
        var tried = Candidates(seed, placed, ws, fromKm, toKm, !list);
        Console.WriteLine($"# Islands {fromKm:0.#} to {toKm:0.#} km from the starting island's middle ({wreck.x:0}, {wreck.y:0}), seed {seed}, each laid as a bone city (the world unchanged)");
        Console.WriteLine();
        Console.WriteLine("| island | biome | size | land, m2 (estimated) | middle, km | quay's end, km | bearing | homes laid of wanted | people | wall m, gates, towers, turrets | piers | plots laid, open | open greens | works absent | the world's rules refuse it because |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var t in tried)
        {
            var c = t.plan;
            var w = c?.wall;
            string walls = w == null ? "-" : w.Stands ? $"{w.Length:0}, {w.gates.Count}, {w.towers.Count}, {w.turrets.Count}" : $"none: {w.none}";
            Console.WriteLine(c == null
                ? string.Format(Inv, "| {0} | {1} | {2} | {3:0} | {4:0.00} | - | - | - | - | - | - | - | - | - | {5} |", t.name, t.biome, t.size, t.land, t.centreKm, string.Join("; ", t.refused))
                : string.Format(Inv, "| {0} | {1} | {2} | {3:0} | {4:0.00} | {5:0.00} | {6:0} | {7} of {8} | {9} | {10} | {11} | {12}, {13} | {14} | {15} | {16} |", t.name, t.biome, t.size, t.land, t.centreKm, t.quayKm, t.bearing, c.Houses, c.housesWanted, c.people, walls, w?.piers.Count ?? 0, c.plots.Count, c.open.Count, c.areas.Count(a => a.kind == CityOpen.Green), c.absent.Count == 0 ? "none" : string.Join("; ", c.absent), t.refused.Count == 0 ? "-" : string.Join("; ", t.refused)));
        }
        Console.WriteLine();
        if (list) return 0;
        var best = Best(tried);
        if (best == null)
        {
            Console.WriteLine($"No island with its quay's end {FromKm:0} to {ToKm:0} km from the starting island takes a bone city with a quay.");
            return 1;
        }
        var bp = best.plan;
        Console.WriteLine($"## The best: {best.name} ({best.biome}, {best.size}), its quay's end {best.quayKm:0.00} km from the starting island's middle at bearing {best.bearing:0}");
        Console.WriteLine();
        Console.WriteLine($"- {bp.Houses} homes of {bp.housesWanted} wanted, {bp.people} people, {bp.plots.Count(p => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse)} house plots built, {bp.open.Count} open plots, {bp.areas.Count(a => a.kind == CityOpen.Green)} play greens");
        if (bp.wall != null && bp.wall.Stands)
            Console.WriteLine($"- the wall: {bp.wall.style.name}, {bp.wall.Length:0} m in {bp.wall.runs.Count} runs, {bp.wall.gates.Count} gates ({bp.wall.gates.Count(g => CityWalls.OnTheLandSide(bp.wall, g.at))} on the land side), {bp.wall.towers.Count} towers ({string.Join("; ", bp.wall.towers.Select(t => t.cliffTop ? $"on a cliff top {t.overSea:0} m over the sea" : $"carried {t.carried:0} m to the water"))}), {bp.wall.turrets.Count} turrets, {bp.wall.outside.Count(PlotsTool.Housing)} homes outside");
        else Console.WriteLine($"- no wall: {bp.wall?.none}");
        Console.WriteLine($"- works laid: {string.Join(", ", bp.plots.Where(p => p.type.role == BuildingRole.Works).Select(p => p.type.name).Distinct())}; absent: {(bp.absent.Count == 0 ? "none" : string.Join("; ", bp.absent))}");
        Console.WriteLine($"- the buildings by type: {string.Join(", ", bp.CountByType().Select(kv => $"{kv.Value} {kv.Key}"))}");
        Console.WriteLine($"- the world's rules: {(best.refused.Count == 0 ? "none refuse it" : string.Join("; ", best.refused))}");
        Console.WriteLine();
        if (folder != null)
        {
            Directory.CreateDirectory(folder);
            WallTool.Draw(best.shape, bp, Path.Combine(folder, $"bone-seed{seed}-{best.name}-plan.png"));
            foreach (var t in tried.Where(t => t != best && t.plan != null && t.InBand))
                WallTool.Draw(t.shape, t.plan, Path.Combine(folder, $"bone-seed{seed}-{t.name}-plan.png"));
        }
        var grown = new List<(string what, List<PlacedIsland> placed, PlacedIsland island)>();
        if (args.Contains("--grown"))
        {
            Console.WriteLine($"## The least change: {best.name} grown, its biome, seed and middle kept (IslandRecipe.Of at a larger scale; not in the world)");
            Console.WriteLine();
            Console.WriteLine("| scale | radius m | land, m2 (estimated) | reach m | nearest other island's reach, m apart | quay's end, km, bearing | homes laid of wanted | people | wall m, gates, towers, turrets | homes outside | play greens | works absent |");
            Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
            int rik = ws.cityKeys.First(k => ws.ThemeOf(k).id == WorldSites.GameSeedsNearestCity);
            var rikRecipe = placed.First(o => o.key == rik).recipe;
            foreach (var scale in new[] { IslandScale.Medium, IslandScale.Large, IslandScale.Unset })
            {
                var r = scale == IslandScale.Unset ? rikRecipe : IslandRecipe.Of(best.island.recipe.biome, best.island.recipe.seed, scale);
                var g = new PlacedIsland { key = best.island.key, i = best.island.i, j = best.island.j, k = best.island.k, centre = best.island.centre, sea = best.island.sea, recipe = r };
                var others = placed.Where(o => o.key != g.key).ToList();
                var nearest = others.OrderBy(o => World.Distance(o.centre, g.centre) - o.recipe.Reach).First();
                float gap = World.Distance(nearest.centre, g.centre) - nearest.recipe.LandReach - r.LandReach;
                var shape = IslandMaker.Fitted(r, out _);
                var c = IslandMaker.Settle(shape, SiteGrant.City, BoneOrder(ws, g)).city;
                var w = c.wall;
                var quay = g.centre + c.quayEnd;
                string named = scale == IslandScale.Unset ? $"Rik's island ({rikRecipe.biome.id}, {rikRecipe.scale}) in its place" : scale.ToString();
                Console.WriteLine(string.Format(Inv, "| {0} | {1:0} | {2:0} | {3:0} | {4} {5:0} | {6:0.00}, {7:0} | {8} of {9} | {10} | {11} | {12} | {13} | {14} |", named, r.radius, r.EstimatedLand, r.Reach, ws.NameOf(nearest.key), gap,
                    (quay - wreck).magnitude / 1000f, Passage.BearingOf(quay - wreck), c.Houses, c.housesWanted, c.people,
                    w != null && w.Stands ? $"{w.Length:0}, {w.gates.Count}, {w.towers.Count}, {w.turrets.Count}" : $"none: {w?.none}", w?.outside.Count(PlotsTool.Housing) ?? 0, c.areas.Count(a => a.kind == CityOpen.Green), c.absent.Count == 0 ? "none" : string.Join("; ", c.absent)));
                if (folder != null) WallTool.Draw(shape, c, Path.Combine(folder, $"bone-seed{seed}-{best.name}-{(scale == IslandScale.Unset ? "riks-island" : scale.ToString().ToLowerInvariant())}-plan.png"));
                grown.Add((scale == IslandScale.Unset ? $"Rik's island in {best.name}'s place" : $"{best.name} grown {scale}", others.Append(g).ToList(), g));
            }
            Console.WriteLine();
        }
        if (sail)
        {
            var knots = PassageTool.Speeds(speedsFile);
            var ways = new List<(string what, Passage p)> { ("the nearer island as it is", Passage.To(seed, placed, ws, best.island, BoneOrder(ws, best.island))) };
            foreach (var g in grown) ways.Add((g.what, Passage.To(seed, g.placed, ws, g.island, BoneOrder(ws, g.island))));
            ways.Add(("Rik, the world's own", Passage.To(seed, WorldSites.GameSeedsNearestCity)));
            foreach (var (what, p) in ways)
            {
                Console.WriteLine($"## The passage to {p.city} ({what})");
                Console.WriteLine();
                Console.WriteLine(string.Format(Inv, "- off its quay's end at ({0:0}, {1:0}); from the starting island {2:0.00} km straight at bearing {3:0}, by sea {4:0.00} km in {5} legs from ({6:0}, {7:0}); from the dock head {8:0.00} km by sea; islands passed within {9:0} m: {10}",
                    p.goal.x, p.goal.y, p.straightFromIsland / 1000f, Passage.BearingOf(p.goal - p.startingIsland), p.Length / 1000f, p.way.Count - 1, p.from.x, p.from.y, p.LengthFromDock / 1000f, Passage.PassedWithin, p.passed.Count == 0 ? "none" : string.Join(", ", p.passed)));
                Console.WriteLine();
                PassageTool.PrintSailed(p, PassageTool.SailAll(p, seed, knots, 0.0), 0.0);
                Console.WriteLine();
            }
        }
        Console.WriteLine($"({watch.Elapsed.TotalSeconds:0} s)");
        return 0;
    }
}
