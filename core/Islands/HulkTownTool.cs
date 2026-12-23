using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// How the hulk landing works as a town, as numbers and as the facts its maps are drawn from (HulkTown): `hulk-town <folder>` prints each home's walks to water, green, market, work and landing, the light and the sight of the flagship's mark, and what the plan lacks, and writes town.json for tools/kit-bench/lashed-maps.mjs.
[PlaceTool("hulk-town")]
public static class HulkTownTool
{
    static float[] A(Vector2 v) => new[] { MathF.Round(v.x, 2), MathF.Round(v.y, 2) };

    public static int Run(string[] args)
    {
        var plan = HulkLanding.Plan;
        var settlement = TestGroundVillages.Plan(HulkLanding.Key);
        var town = new HulkTown(plan, settlement);
        foreach (HulkWalk walk in Enum.GetValues(typeof(HulkWalk)))
        {
            var (median, worst, whose, over, count) = town.Told(walk);
            Console.WriteLine(count == 0 ? $"{walk}: none there is" : $"{walk}: median {median:0} m, worst {worst:0} m ({whose}), {over} of {count} homes over 100 m");
        }
        bool Main(HulkWay w) => w.kind == HulkWayKind.Street;
        bool Other(HulkWay w) => w.Afloat && !Main(w) && w.name != "the island causeway";
        var main = town.Lit(Main, 7.5f);
        var other = town.Lit(Other, 12.5f);
        var seen = town.MarkSeen();
        Console.WriteLine($"the main street within 7.5 m of a lamp: {main.share:0%}, longest dark {main.dark:0} m; every other way within 12.5 m: {other.share:0%}, longest dark {other.dark:0} m; {town.posts.Count} lamp posts");
        Console.WriteLine($"the mark sail seen from {seen.Count(s => s.seen) / (float)seen.Count:0%} of the streets");
        Console.WriteLine($"{plan.buildings.Count} buildings, {town.homes.Count} homes, {town.homes.Sum(h => h.who.grown)} grown, {town.homes.Sum(h => h.who.children)} children, {plan.places.Count} named places");
        float total = town.Carried(w => w.kind != HulkWayKind.Door);
        foreach (var w in plan.ways.Where(w => w.kind is not (HulkWayKind.Door or HulkWayKind.Bridge or HulkWayKind.Deck)).OrderByDescending(w => town.Busiest(w))) Console.WriteLine($"  {w.name}: {w.half * 2f:0.0} m wide, busiest {town.Busiest(w):0} people in an hour, {town.Carried(o => o == w) / total:0.0%} of all walking");
        foreach (var d in town.DeadEnds()) Console.WriteLine("dead end: " + d);
        foreach (var w in town.workless) Console.WriteLine("no such work: " + w);
        if (args.Length < 2) return 0;
        Directory.CreateDirectory(args[1]);
        var facts = new
        {
            ways = plan.ways.Select(w => new { w.name, kind = w.kind.ToString(), half = w.half, line = w.line.Select(A).ToArray(), busiest = town.Busiest(w) }).ToArray(),
            hulls = plan.buildings.Select(b => new { name = b.household.name, b.kit, quarter = HulkTownQuarter.Of(b), home = HulkHousehold.Of(b.household.name) != null, use = b.household.use, outline = Outline(b), door = A(HulkLanding.DoorOf(b)) }).ToArray(),
            places = plan.places.Select(q => new { q.name, use = q.use.ToString(), at = A(q.at), q.reach }).ToArray(),
            boats = plan.boats.Select(b => A(b.at)).ToArray(),
            posts = town.posts.Select(A).ToArray(), lights = town.lights.Select(A).ToArray(),
            feet = town.feet.ToDictionary(h => h.Key.ToString(), h => h.Value.Where(f => town.net.way[f.Key.a].kind != HulkWayKind.Door).Select(f => new[] { A(town.net.at[f.Key.a]), A(town.net.at[f.Key.b]), new[] { f.Value } }).ToArray()),
            walks = town.homes.Select(h => new { h.who.home, walks = h.walks.ToDictionary(w => w.Key.ToString(), w => MathF.Round(w.Value, 1)) }).ToArray(),
            seen = seen.Select(s => new[] { s.at.x, s.at.y, s.seen ? 1f : 0f }).ToArray(),
            shore = Enumerable.Range(0, 61).Select(i => 230f + 3f * i).Select(x => A(new Vector2(x, Enumerable.Range(0, 400).Select(k => 380f + 0.5f * k).FirstOrDefault(z => HulkLandingGround.HeightAt(x, z) > 0f)))).ToArray(),
            people = new { homes = town.homes.Count, grown = town.homes.Sum(h => h.who.grown), children = town.homes.Sum(h => h.who.children) },
            lit = new { main = main.share, mainDark = main.dark, other = other.share, otherDark = other.dark, seen = seen.Count(s => s.seen) / (float)seen.Count },
        };
        File.WriteAllText(Path.Combine(args[1], "town.json"), JsonSerializer.Serialize(facts));
        Console.WriteLine(Path.Combine(args[1], "town.json"));
        return 0;
    }

    static float[][] Outline(SettlementBuilding b)
    {
        var h = HulkLandingKit.FormOf(b);
        float to = b.kit == HulkLandingKit.CutHull ? b.deep - 1f : h.length;
        Vector2 W(Vector3 local) => b.at + b.Across * ((b.mirrored ? b.wide - local.x : local.x) - b.wide * 0.5f) + b.front * (b.deep * 0.5f - local.z);
        var ring = new[] { -1f, 1f }.SelectMany(hand => Enumerable.Range(0, 13).Select(i => hand < 0f ? i : 12 - i).Select(i => A(W(h.On(to * i / 12f, 0f, hand * h.Wide(to * i / 12f, h.side * 0.8f))))));
        return ring.ToArray();
    }
}

static class HulkTownQuarter
{
    public static string Of(SettlementBuilding b)
    {
        if (b.kit == HulkLandingKit.Flagship) return "the flagship";
        if (b.kit == HulkLandingKit.CutHull) return "the smoky hulls";
        if (b.kit == HulkLandingKit.HalfSunk || b.household.name == "the net loft") return "Pump Lane";
        if (b.at.y < 212f) return "the landing";
        return b.at.x < 277f && b.at.y > 285f || b.at.x < 264f ? "the high sterns" : "the ranks";
    }
}
