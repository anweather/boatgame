// The great cities' tool lines (C30): `regions <seed>` prints the five cities and every settlement's city, distance share and traits; `city <seed> <n or theme>` prints one city's plan (its counts, zones, roads by rank, furniture, signs and cost) and draws it from above in characters; `themes <from> <to>` prints each seed's five cities and their themes.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class CityTool
{
    public const float PictureColumn = 6f, PictureRow = 12f, PictureMargin = 90f;

    sealed class World1
    {
        public List<PlacedIsland> placed;
        public WorldSites ws;
        public CityRegions regions;
        public Vector2 home;
    }

    static World1 Make(int seed)
    {
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        var ws = WorldSites.Make(seed, placed);
        return new World1 { placed = placed, ws = ws, regions = CityRegions.Make(ws, placed), home = IslandPlan.Home(seed).centre };
    }

    static float Ms(Action work)
    {
        var self = System.Diagnostics.Process.GetCurrentProcess();
        var before = self.TotalProcessorTime;
        work();
        self.Refresh();
        return (float)(self.TotalProcessorTime - before).TotalMilliseconds;
    }

    static string Km(float m) => (m / 1000f).ToString("0.0");

    public static void Themes(int from, int to)
    {
        for (int seed = from; seed <= to; seed++)
        {
            var w = Make(seed);
            Console.WriteLine($"seed {seed}: " + string.Join("; ", w.ws.cityKeys.Select(k =>
            {
                var p = w.placed.First(x => x.key == k);
                return $"{w.ws.NameOf(k)} ({p.recipe.biome.id} {p.recipe.form}, {Km(World.Distance(p.centre, w.home))} km) {w.ws.ThemeOf(k).id}";
            })));
        }
    }

    public static void Regions(int seed)
    {
        var w = Make(seed);
        Console.WriteLine($"# The regions of seed {seed}: {w.placed.Count} islands, five cities");
        for (int c = 0; c < w.ws.cityKeys.Count; c++)
        {
            int key = w.ws.cityKeys[c];
            var p = w.placed.First(x => x.key == key);
            var t = w.ws.ThemeOf(key);
            Console.WriteLine($"city {c + 1}: {w.ws.NameOf(key)}, {t.name} ({t.id}), on a {p.recipe.scale} {p.recipe.form} of {p.recipe.biome.name} at square ({p.i},{p.j}), {Km(World.Distance(p.centre, w.home))} km from home{(key == w.ws.giantKey ? ", the giant city" : "")}; {w.regions.all.Count(r => r.city == c)} islands look to it");
        }
        var homeRegion = w.regions.At(w.home, -1, w.ws);
        Console.WriteLine($"home looks to {w.ws.NameOf(w.ws.cityKeys[homeRegion.city])} at {Km(homeRegion.d)} km (share {homeRegion.share:0.00}); it keeps its own look");
        var plans = new IslandSites[w.placed.Count];
        Parallel.For(0, w.placed.Count, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, k =>
        {
            var p = w.placed[k];
            var shape = IslandMaker.Fitted(p.recipe, out _);
            plans[k] = SitePlanner.Plan(shape, w.ws.GrantOf(p));
        });
        var rows = new List<(int city, float d, string line)>();
        for (int k = 0; k < w.placed.Count; k++)
        {
            var p = w.placed[k];
            var home = plans[k].sites.Where(s => s.type.kind == SiteKind.Settlement).OrderByDescending(s => s.type.tier).FirstOrDefault();
            if (home == null) continue;
            var r = w.regions.byKey[p.key];
            string how = (r.byLane ? " by the lane" : "") + (r.byArchipelago ? " with its archipelago" : "") + (r.edge ? $" at the edge with {w.ws.NameOf(w.ws.cityKeys[r.other])}" : "");
            rows.Add((r.city, r.d, $"{w.ws.NameOf(p.key),-12} ({p.i,3},{p.j,3}) {p.recipe.biome.id,-10} {home.type.id,-12} {w.ws.NameOf(w.ws.cityKeys[r.city]),-10} d {Km(r.d),5} km  D {Km(r.D),5} km  share {r.share:0.00}{how}; takes {r.traits.Line()}; materials its own ({p.recipe.biome.id})"));
        }
        rows.Sort((a, b) => a.city != b.city ? a.city.CompareTo(b.city) : a.d.CompareTo(b.d));
        Console.WriteLine($"# {rows.Count} settlements: name (square) biome site city d D share; traits");
        foreach (var row in rows) Console.WriteLine(row.line);
    }

    public static (PlacedIsland island, IslandShape shape, IslandSites sites, WorldSites ws) Settled(int seed, string which)
    {
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        var ws = WorldSites.Make(seed, placed);
        int key = int.TryParse(which, out int n) ? ws.cityKeys[n - 1] : ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == which);
        var p = placed.First(x => x.key == key);
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var sites = IslandMaker.Settle(shape, SiteGrant.City, ws.OrderOf(p));
        return (p, shape, sites, ws);
    }

    public static void City(int seed, string which)
    {
        if (!int.TryParse(which, out _) && !Make(seed).ws.cityKeys.Any(k => Make(seed).ws.ThemeOf(k).id == which))
        {
            Console.WriteLine($"seed {seed} has no {which} city");
            return;
        }
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        var ws = WorldSites.Make(seed, placed);
        int key = int.TryParse(which, out int n) ? ws.cityKeys[n - 1] : ws.cityKeys.First(k => ws.ThemeOf(k).id == which);
        var p = placed.First(x => x.key == key);
        IslandShape shape = null;
        IslandSites sites = null;
        float settleMs = Ms(() =>
        {
            shape = IslandMaker.Fitted(p.recipe, out _);
            sites = IslandMaker.Settle(shape, SiteGrant.City, ws.OrderOf(p));
        });
        var plan = sites.city;
        var site = sites.sites.First(s => s.type.work == SiteWork.City);
        var times = new List<float>();
        for (int k = 0; k < 3; k++) times.Add(Ms(() => CityLayouts.Lay(shape, sites, site, sites.order)));
        Print(seed, p, shape, plan, ws, settleMs, times);
        Console.WriteLine(Picture(shape, plan));
    }

    static void Print(int seed, PlacedIsland p, IslandShape shape, CityPlan plan, WorldSites ws, float settleMs, List<float> times)
    {
        var t = plan.theme;
        Console.WriteLine($"# {plan.name}, {t.name} ({t.id}), seed {seed}, square ({p.i},{p.j}), {Km(World.Distance(p.centre, IslandPlan.Home(seed).centre))} km from home");
        Console.WriteLine($"island: {shape.recipe.Line()}");
        Console.WriteLine($"materials: {plan.materials.Line()}");
        Console.WriteLine($"people {plan.people}: {plan.housesWanted} houses wanted ({plan.poorWanted} poor); {plan.Count(BuildingRole.House) + plan.Count(BuildingRole.PoorHouse) + plan.plots.Count(x => x.type.role == BuildingRole.Shop)} dwellings and shops laid; {plan.plots.Count} buildings in all; {plan.plots.Count(x => x.Open)} open inside");
        Console.WriteLine($"size: {CityPlans.Across:0} m across ({CityPlans.WalkSeconds(CityPlans.Across) / 60f:0.0} min at the code's {CityPlans.WalkPace} m/s); land {plan.landShare:P0} of the disc{(plan.spread ? " (it cannot hold the city whole: it runs along the shore)" : "")}; the major roads {plan.streets.Where(s => s.rank == RoadRank.Major).Sum(s => s.Length):0} m; free land inside the city (gardens and fields) {plan.fieldCells * CityPlans.Cell * CityPlans.Cell / 1e4f:0.0} ha");
        Console.WriteLine($"quay: {(plan.floatingQuay ? "floating, a pontoon " + (plan.quayEnd - plan.quay).magnitude.ToString("0") + " m out to the ship's depth" : "on the dredged harbour")}; market {(plan.market - plan.quay).magnitude:0} m from the quay; great building: {(plan.great != null ? $"{plan.great.type.name} at {plan.great.floor:0} m up, seeing the sea on {CityLayouts.SeaView(shape, plan.great.at, plan.great.floor + CityLayouts.GreatHigh)} of {CityLayouts.SeaBearings} bearings" : "none")}; shipyard: {(plan.shipyard != null ? plan.shipyard.type.name : "none")}");
        Console.WriteLine($"zoning: {t.zoning}; major roads: {t.majors}");
        Console.WriteLine("buildings by type: " + string.Join(", ", plan.CountByType().Select(kv => $"{kv.Key} {kv.Value}")));
        int all = Math.Max(1, plan.plots.Count);
        Console.WriteLine("plots by zone: " + string.Join(", ", Enum.GetValues(typeof(CityZone)).Cast<CityZone>().Select(z => $"{z} {100f * plan.plots.Count(x => x.zone == z) / all:0}%")) + $"; dwellings by standing: high {plan.plots.Count(x => x.type.zone == CityZone.Dwelling && x.standing == Standing.High)}, middle {plan.plots.Count(x => x.type.zone == CityZone.Dwelling && x.standing == Standing.Middle)}, low {plan.plots.Count(x => x.type.zone == CityZone.Dwelling && x.standing == Standing.Low)}");
        Console.WriteLine("road by rank: " + string.Join(", ", Enum.GetValues(typeof(RoadRank)).Cast<RoadRank>().Select(r => $"{r} {plan.streets.Where(s => s.rank == r && s.kind != CityStreetKind.Bridge).Sum(s => s.Length):0} m ({plan.streets.Count(s => s.rank == r && s.kind != CityStreetKind.Bridge)} pieces, {2f * CityLayouts.HalfOf(r):0} m wide, steepest {CityLayouts.GradeOf(r):0.00})")) + $"; bridges {plan.streets.Where(s => s.kind == CityStreetKind.Bridge).Sum(s => s.Length):0} m");
        Console.WriteLine("quarters: " + string.Join(", ", plan.quarters.Select(q => $"{q.name} ({q.kind})")));
        Console.WriteLine("named streets: " + string.Join(", ", plan.streets.Where(s => s.name != null).Select(s => $"{s.name} ({s.rank}, {s.Length:0} m)")));
        Console.WriteLine("open shops: " + string.Join(", ", plan.plots.Where(x => x.type.role == BuildingRole.Shop).Select(x => $"{x.name} (sign: {x.sign} and its name)")));
        Console.WriteLine("furniture: " + string.Join(", ", plan.FurnitureByKind().Select(kv => $"{kv.Key} {kv.Value}")));
        Console.WriteLine("signs: " + string.Join("; ", plan.signs.GroupBy(s => s.on).Select(g => $"{g.Key} {g.Count()}: {g.First().picture ?? "no picture"}{(g.First().words != null ? ", the words \"" + g.First().words + "\"" : "")}")));
        Console.WriteLine($"cost: settling the whole island {settleMs:0} ms of processor time; the city's plan alone {string.Join(", ", times.Select(x => x.ToString("0")))} ms of processor time (one thread, not tiled)");
    }

    public static string Picture(IslandShape shape, CityPlan plan)
    {
        float reach = plan.radius + PictureMargin;
        int cols = Mathf.CeilToInt(2f * reach / PictureColumn), rows = Mathf.CeilToInt(2f * reach / PictureRow);
        var sb = new StringBuilder();
        sb.AppendLine($"from above, north up, a column {PictureColumn} m and a row {PictureRow} m: ~ sea, . beach, ^ cliff, , gardens and fields, _ pans, o caps, * market, Q quay, # major road, = minor street, - lane, : bridge, | the bank;");
        sb.AppendLine("plots by zone: W waterfront, M market, C craft, S store, G the great building, V civic or sacred, D dwelling of high standing, d dwelling, p poor dwelling");
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                var p = plan.centre + new Vector2(-reach + (c + 0.5f) * PictureColumn, reach - (r + 0.5f) * PictureRow);
                sb.Append(Cell(shape, plan, p));
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    static char Cell(IslandShape shape, CityPlan plan, Vector2 p)
    {
        foreach (var x in plan.plots)
        {
            var d = p - x.at;
            if (Mathf.Abs(Vector2.Dot(d, x.Side)) <= x.width * 0.5f + PictureColumn * 0.3f && Mathf.Abs(Vector2.Dot(d, x.front)) <= x.depth * 0.5f + PictureRow * 0.3f) return Letter(plan, x);
        }
        if ((p - plan.quay).magnitude < 8f || Segment(p, plan.quay, plan.quayEnd) < 4f) return 'Q';
        if ((p - plan.market).magnitude < plan.marketRadius) return '*';
        char road = ' ';
        int best = 9;
        foreach (var s in plan.streets)
        {
            if (!s.way.Near(p)) continue;
            int rank = s.kind == CityStreetKind.Bridge ? 3 : (int)s.rank;
            if (rank >= best) continue;
            if (s.way.Nearest(p, out _) <= s.way.halfWidth + PictureColumn * 0.4f)
            {
                best = rank;
                road = rank == 0 ? '#' : rank == 1 ? '=' : rank == 2 ? '-' : ':';
            }
        }
        if (road != ' ') return road;
        for (int k = 1; k < plan.bank.Count; k++)
            if (Segment(p, plan.bank[k - 1], plan.bank[k]) < 3f && shape.Height(p) > 0f) return '|';
        foreach (var a in plan.areas)
        {
            if (a.kind == "cap" && (p - a.at).magnitude < 6f) return 'o';
            if (a.kind == "pan" && Mathf.Abs(p.x - a.at.x) < a.width * 0.5f && Mathf.Abs(p.y - a.at.y) < a.depth * 0.5f) return '_';
        }
        float h = shape.Height(p, out _, out bool lake);
        if (lake) return 'L';
        if (h < 0f) return '~';
        var g = shape.GroundAt(p, 3f);
        if (g == IslandGround.Cliff) return '^';
        if (g == IslandGround.Beach) return '.';
        return (p - plan.centre).magnitude <= plan.radius ? ',' : ' ';
    }

    static char Letter(CityPlan plan, CityPlot x)
    {
        if (x == plan.great) return 'G';
        switch (x.zone)
        {
            case CityZone.Waterfront: return 'W';
            case CityZone.Market: return 'M';
            case CityZone.Craft: return 'C';
            case CityZone.Store: return 'S';
            case CityZone.Civic: return 'V';
            case CityZone.Garden: return ',';
            default: return x.standing == Standing.High ? 'D' : x.standing == Standing.Low ? 'p' : 'd';
        }
    }

    static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f));
        return (a + ab * t - p).magnitude;
    }
}
