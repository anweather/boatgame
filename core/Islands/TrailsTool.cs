// The island tool's trails [first seed] [last seed] [nearest]: over the nearest ordinary islands of each world, what trail there is from a beach, where it leads, what is seen at its end by the game's own sums, and whether any of it was not known from the water (D36).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("trails")]
public static class TrailsTool
{
    public const float AtTheLanding = 40f, Climbs = 6f;

    sealed class Row
    {
        public int seed, key;
        public string line = "";
        public bool path, fromBeach, planted, up, sea, sight, tells, smudge;
        public string what = "", could = "";
        public TrailGoal? given, asks;
        public Find find, shore;
        public string of = "";
        public bool homes;
        public Vector2 centre;
    }

    public static bool Open(IslandShape shape, Func<Vector2, float> trees, Vector3 eye, float bearing, float tall)
    {
        var way = IslandShape.Compass(bearing);
        float slope = Mathf.Tan(tall * Mathf.Deg2Rad);
        for (float t = 4f; t < shape.recipe.Reach * 2f; t += 4f)
        {
            var p = new Vector2(eye.x, eye.z) + way * t;
            if (Mathf.Abs(p.x) > shape.recipe.Reach || Mathf.Abs(p.y) > shape.recipe.Reach) break;
            float h = shape.Height(p);
            if (h > 0f && h + (t > Views.Clearing ? trees(p) : 0f) > eye.y + slope * t) return false;
        }
        return true;
    }

    public static int Run(string[] args)
    {
        int first = args.Length > 1 ? int.Parse(args[1]) : 1, last = args.Length > 2 ? int.Parse(args[2]) : 5, nearest = args.Length > 3 ? int.Parse(args[3]) : 40;
        var rows = new List<Row>();
        for (int seed = first; seed <= last; seed++)
        {
            int s = seed;
            var placed = IslandLayout.All(s, IslandWorld.Current.HandMade(s));
            var sites = WorldSites.Make(s, placed);
            var far = placed.Where(p => World.Distance(p.centre, World.HomeCentre) < 90000f).AsParallel().Select(p => FarIsle.Of(p, sites)).ToList();
            var near = placed.Where(p => sites.GrantOf(p) != SiteGrant.City).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(nearest).ToList();
            Parallel.ForEach(near, new ParallelOptions { MaxDegreeOfParallelism = 4 }, p =>
            {
                var r = Look(s, p, sites, far, placed);
                lock (rows) rows.Add(r);
            });
        }
        foreach (var r in rows.OrderBy(r => r.seed).ThenBy(r => r.key)) Console.WriteLine(r.line);
        Console.WriteLine("| world | islands | a path begins at a landing | the planting's footpath | it climbs to a height | open sea from there | one of the island's own sights from there | a smudge on the horizon the water did not show | something new one would notice |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var g in rows.GroupBy(r => r.seed).OrderBy(g => g.Key).Select(g => (g.Key.ToString(), g.ToList())).Append(("all", rows)))
            Console.WriteLine($"| {g.Item1} | {g.Item2.Count} | {g.Item2.Count(r => r.fromBeach)} | {g.Item2.Count(r => r.planted)} | {g.Item2.Count(r => r.up)} | {g.Item2.Count(r => r.sea)} | {g.Item2.Count(r => r.sight)} | {g.Item2.Count(r => r.smudge)} | {g.Item2.Count(r => r.tells)} |");
        Console.WriteLine("| world | islands | with a seat | a raft on a reef | an island behind | homes on another shore | a canoe on a shore | the nearest other seat gives away the same |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|");
        foreach (var g in rows.GroupBy(r => r.seed).OrderBy(g => g.Key).Select(g => (g.Key.ToString(), g.ToList())).Append(("all", rows)))
        {
            var with = g.Item2.Where(r => r.given != null).ToList();
            int same = with.Count(r => with.Where(o => o != r && o.seed == r.seed).OrderBy(o => World.Distance(o.centre, r.centre)).FirstOrDefault()?.given == r.given);
            Console.WriteLine($"| {g.Item1} | {g.Item2.Count} | {with.Count} | {with.Count(r => r.given == TrailGoal.Raft)} | {with.Count(r => r.given == TrailGoal.Isle)} | {with.Count(r => r.given == TrailGoal.Homes)} | {with.Count(r => r.given == TrailGoal.Canoe)} | {same} |");
        }
        Lie(rows);
        foreach (var g in rows.SelectMany(r => r.what.Split(',', StringSplitOptions.RemoveEmptyEntries)).GroupBy(x => x).OrderByDescending(g => g.Count())) Console.WriteLine($"{g.Count()} by {g.Key}");
        return 0;
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<(int, int), Lazy<LitHomes>> lit = new();

    static LitHomes Homes(int seed, PlacedIsland o, WorldSites ws)
    {
        if (ws.GrantOf(o) == SiteGrant.City) return null;
        return lit.GetOrAdd((seed, o.key), _ => new Lazy<LitHomes>(() =>
        {
            var (shape, sites) = IslandsKeptInTheCore.Settled(seed, o, ws);
            return LitHomes.Of(seed, o, ws, shape, sites);
        })).Value;
    }

    static void Lie(List<Row> rows)
    {
        Console.WriteLine("| what lies there | sort | where | times |");
        Console.WriteLine("|---|---|---|---|");
        foreach (var f in Finds.All) Console.WriteLine($"| {f.what} | {f.sort}{(f.to != null ? " to " + f.to : "")} | {f.place} | {rows.Count(r => r.find == f.find || r.shore == f.find)} |");
        int seats = 0, same = 0, sameOfThree = 0, shores = 0, sameShore = 0;
        foreach (var r in rows)
        {
            var near = rows.Where(o => o != r && o.seed == r.seed).OrderBy(o => World.Distance(o.centre, r.centre)).ToList();
            if (r.find != Find.None)
            {
                var two = near.Where(o => o.find != Find.None).Take(2).ToList();
                seats++;
                if (two.Count > 0 && two[0].find == r.find) same++;
                if (two.Exists(o => o.find == r.find)) sameOfThree++;
            }
            if (r.shore == Find.None) continue;
            shores++;
            if (near.Where(o => o.shore != Find.None).Take(1).Any(o => o.shore == r.shore)) sameShore++;
        }
        Console.WriteLine($"{seats} rafts and canoes hold something: the nearest other holds the same {same} times, one of the nearest two {sameOfThree}; {shores} shores hold something, the nearest other the same {sameShore} times");
        var homes = rows.Where(r => r.given == TrailGoal.Homes).ToList();
        Console.WriteLine($"homes: {homes.Count} seats look at {homes.Select(r => (r.seed, r.of)).Distinct().Count()} different places");
    }

    static Row Look(int seed, PlacedIsland p, WorldSites ws, List<FarIsle> far, List<PlacedIsland> placed)
    {
        var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, ws);
        var growth = IslandGrowth.For(shape, sites, seed, WorldSites.WeatherFrom(seed));
        var r = new Row { seed = seed, key = p.key };
        var landings = growth.Landings();
        foreach (var w in shape.ways)
        {
            if (w.kind != WayKind.Path && w.kind != WayKind.Track || w.points.Count < 2) continue;
            r.path = true;
            foreach (var l in landings)
                foreach (var e in new[] { w.points[0], w.points[^1] })
                    if ((new Vector2(e.x, e.z) - l).magnitude < AtTheLanding) r.fromBeach = true;
        }
        var t = growth.trail;
        r.planted = t.points.Count > 1 && PlantRules.Of(shape.recipe.biome.id) != null;
        float from = t.points.Count > 0 ? t.points[0].y : 0f;
        r.up = t.points.Count > 1 && t.eye.y - Views.Eye - from > Climbs;
        r.sea = t.seaBearings >= IslandGrowth.LeastSeaBearings;
        float canopy = shape.recipe.biome.canopy;
        float Trees(Vector2 q) => shape.GroundAt(q) is IslandGround.Low or IslandGround.Mid ? canopy : 0f;
        if (sites.views != null)
            r.sight = sites.views.sights.Exists(s => s.type.place != SightPlace.Sky && new Vector2(s.top.x - t.eye.x, s.top.z - t.eye.z).magnitude < Views.SeenMetres(s.type) && sites.views.Sees(shape, t.eye, s.top));
        var given = ViewTrails.Of(seed, p, ws, placed, shape, growth, o => Homes(seed, o, ws), null);
        if (Environment.GetEnvironmentVariable("TRAILS_COULD") != null)
        foreach (TrailGoal only in Enum.GetValues(typeof(TrailGoal)))
        {
            var why = new HashSet<string>();
            var one = ViewTrails.With(only, seed, p, ws, placed, shape, growth, o => Homes(seed, o, ws), null, x => why.Add(x));
            r.could += $" {only}:{(one != null ? "yes" : why.Count == 0 ? "nothing there" : string.Join("+", why.OrderBy(x => x)))};";
        }
        r.given = given?.goal;
        r.find = given?.find ?? Find.None;
        r.of = given?.of ?? "";
        r.homes = Homes(seed, p, ws) != null;
        if (TrailFinds.Deal(seed, placed, ws).TryGetValue(p.key, out var had)) r.shore = r.homes ? had.homes : TrailFinds.Holds(p, ws) ? had.isle : Find.None;
        r.asks = ViewTrails.Asks(seed, placed, ws).TryGetValue(p.key, out var a) ? a : null;
        r.centre = p.centre;
        var goals = Outlook.New(far.Where(f => f.key != p.key), p.centre, shape.recipe.LandReach, t.eye, (eye, bearing, tall) => Open(shape, Trees, eye, bearing, tall));
        r.tells = t.points.Count > 1 && goals.Exists(g => g.tall >= ViewTrails.IsleTall && g.wide >= ViewTrails.IsleWide);
        r.smudge = t.points.Count > 1 && goals.Count > 0;
        r.what = string.Join(",", goals.Select(g => g.by.id));
        r.line = $"{seed}:{p.key} {shape.recipe.biome.id} {shape.recipe.form} peak {shape.recipe.peak:0} km {World.Distance(p.centre, World.HomeCentre) / 1000f:0.0} trail {t.length:0} m up {t.eye.y:0.0}; path {r.path} beach {r.fromBeach} sight {r.sight}; {goals.Count} smudges; COULD{r.could} asks {r.asks}: {given?.Line() ?? "none"}; holds {r.find}, by its landing {r.shore}{(r.homes ? ", lived on" : "")}";
        return r;
    }
}
