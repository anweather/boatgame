using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where a town's triangles are, and what laying it light costs: `towns-light <settlement key>` prints its triangles whole and plain by kind of thing, by skin and by room; `towns-light <key> sight` lays it light (TownLight) and prints each level, what is made once and placed many times, what is in sight from the sea and the worst of a grid of places on foot looking twelve ways; `towns-light <key> levels` what each kind of thing costs at each level, by its skins at the middle one; `towns-light <key> feet` what feet meet of it (TownFooting).
[PlaceTool("towns-light")]
public static class TownsLightTool
{
    public static List<(string kind, KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> Recipes(string key)
    {
        var place = PlaceList.Find(key);
        var (plan, ground) = (place.Plan, place.Ground);
        var all = plan.buildings.Where(b => b.kit != null).Select(b =>
        {
            var (corner, turn) = place.stands(b, 0f);
            return (b.kit, SettlementKinds.Make(b, CottageDress.Below(b, ground.Height)), corner, turn, b.mirrored);
        }).ToList();
        all.AddRange(plan.pieces.Select(p => (p.recipe.type, p.recipe, p.corner, Quaternion.Euler(0f, p.turn, 0f), false)));
        return all;
    }

    static KitMesh Laid(KitRecipe r, bool plain) => KitMesh.LaidAs(new KitLevel(0f, 0f, null, null, plain), () => { var m = KitMesh.Made(); m.Add(r, Vector3.zero, Quaternion.identity); return m; });

    public static int Run(string[] args)
    {
        HomeIslandGround.Fill();
        NearIsleGround.Fill();
        var all = Recipes(args[1]);
        if (args.Length > 2 && args[2] == "sight") return Sights(args[1]);
        if (args.Length > 2 && args[2] == "feet") return Feet(args[1]);
        if (args.Length > 2 && args[2] == "levels") return Levels(all);
        var kinds = new Dictionary<string, int[]>();
        var looks = new Dictionary<string, int[]>();
        void Add(Dictionary<string, int[]> to, string what, int column, int n)
        {
            if (!to.TryGetValue(what, out var row)) to[what] = row = new int[5];
            row[column] += n;
        }
        foreach (var (kind, r, _, _, _) in all)
        {
            Add(kinds, kind, 0, 1);
            var whole = Laid(r, false);
            var plain = Laid(r, true);
            int within = r.grown.Where(g => g.within && g.Drawn(false)).Sum(g => g.triangles.Count / 3) + r.within.Sum(s => KitMesh.Faces(s.shape).Sum(f => f.Length - 2));
            Add(kinds, kind, 1, whole.Triangles + whole.thatch.triangles.Count / 3);
            Add(kinds, kind, 2, within);
            Add(kinds, kind, 3, plain.Triangles);
            foreach (var k in whole.skins) { Add(looks, KitMesh.Outdoors(k.look), 0, 1); Add(looks, KitMesh.Outdoors(k.look), 1, k.Triangles); if (k.look.EndsWith(KitMesh.Indoors)) Add(looks, KitMesh.Outdoors(k.look), 2, k.Triangles); }
            foreach (var k in plain.skins) Add(looks, KitMesh.Outdoors(k.look), 3, k.Triangles);
        }
        foreach (var (name, table) in new[] { ("thing", kinds), ("skin", looks) })
        {
            Console.WriteLine($"| {name} | how many | whole | of it inside | plain |\n|---|---|---|---|---|");
            foreach (var (what, n) in table.OrderByDescending(t => t.Value[1]).Take(28)) Console.WriteLine($"| {what} | {n[0]} | {n[1]:n0} | {n[2]:n0} | {n[3]:n0} |");
            Console.WriteLine($"| all | {table.Values.Sum(n => n[0])} | {table.Values.Sum(n => n[1]):n0} | {table.Values.Sum(n => n[2]):n0} | {table.Values.Sum(n => n[3]):n0} |\n");
        }
        return 0;
    }

    static int Feet(string key)
    {
        var plan = TestGroundVillages.Plan(key);
        var feet = new TownFooting(plan, TestGrounds.Of(key).Height);
        int most = 0;
        var worst = Vector3.zero;
        foreach (var b in plan.buildings)
        {
            var at = new Vector3(b.at.x, 0f, b.at.y);
            if (feet.Within(at, 60f) is var n && n > most) (most, worst) = (n, at);
        }
        Console.WriteLine($"for feet {feet.cells.Values.Sum(k => k.Triangles):n0} triangles in {feet.cells.Count} cells; most within 60 m {most:n0} at {worst}, within 40 m {plan.buildings.Max(b => feet.Within(new Vector3(b.at.x, 0f, b.at.y), 40f)):n0}");
        foreach (var g in KitMesh.Gathered(() => QuarterPieces.Village(plan, TestGrounds.Of(key).Height)).gathered.AsParallel().Select(t =>
        {
            var made = new KitThin(t.recipe, false, null, KitLeaf.Drawn.Open, TownFooting.As).At(TownFooting.For(t.recipe), new KitShapes());
            return (t.recipe.type, out_: made.Outside, in_: made.rooms.Triangles);
        }).GroupBy(t => t.type).OrderByDescending(g => g.Sum(t => t.out_ + t.in_)).Take(16)) Console.WriteLine($"  {g.Key} {g.Count()}: outside {g.Sum(t => t.out_):n0}, rooms {g.Sum(t => t.in_):n0}");
        return 0;
    }

    static int Levels(List<(string kind, KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> all)
    {
        var counts = new int[all.Count, 4];
        var looks = new System.Collections.Concurrent.ConcurrentDictionary<(string kind, string look), int>();
        System.Threading.Tasks.Parallel.For(0, all.Count, i =>
        {
            var thin = new KitThin(all[i].recipe, false);
            for (int l = 0; l < 3; l++)
            {
                var made = thin.At(TownLight.Drawn[l], new KitShapes());
                counts[i, l] = made.Outside;
                if (l == 2)
                    foreach (var (_, _, _, skins) in made.outside)
                        foreach (var k in skins.all) looks.AddOrUpdate((all[i].kind, k.look), k.Triangles, (_, was) => was + k.Triangles);
            }
            counts[i, 3] = new KitThin(all[i].recipe, true).At(TownLight.Skyline, new KitShapes()).Outside;
        });
        Console.WriteLine("| thing | how many | near | plain | middle | skyline |\n|---|---|---|---|---|---|");
        foreach (var g in Enumerable.Range(0, all.Count).GroupBy(i => all[i].kind).OrderByDescending(g => g.Sum(i => counts[i, 1])).Take(40)) Console.WriteLine($"| {g.Key} | {g.Count()} | " + string.Join(" | ", Enumerable.Range(0, 4).Select(l => g.Sum(i => counts[i, l]).ToString("n0"))) + " |");
        Console.WriteLine("\n| thing, skin | middle |\n|---|---|");
        foreach (var ((kind, look), n) in looks.OrderByDescending(l => l.Value).Take(45)) Console.WriteLine($"| {kind}, {look} | {n:n0} |");
        return 0;
    }

    static int Sights(string key)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var plan = TestGroundVillages.Plan(key);
        var ground = TestGrounds.Of(key);
        var town = new TownLight(plan, ground.Height, PlaceList.Find(key).sightMost);
        Console.WriteLine($"laid in {clock.Elapsed.TotalSeconds:0.0} s");
        for (int i = 0; i < TownLight.Drawn.Length; i++) Console.WriteLine($"level {i}: {town.groups.Concat(town.wider).Sum(g => g.Triangles(i)):n0}, tolerance {TownLight.Drawn[i].tolerance:0.000}, {town.shapes[i].Sum(s => s.all.Count)} shapes placed {town.shapes[i].Sum(s => s.all.Sum(x => x.placed))}");
        Console.WriteLine("their own plain shapes not alike: " + string.Join(", ", Recipes(key).GroupBy(r => r.kind).Select(g => (g.Key, n: g.Count(r => !KitThin.PlainIsAlike(r.recipe)), all: g.Count())).Where(g => g.n > 0).Select(g => $"{g.Key} {g.n} of {g.all}")));
        Console.WriteLine($"far block: {town.BlockTriangles:n0}, tolerance {TownLight.Far.tolerance:0.00}, least {TownLight.Far.least:0.0}");
        Console.WriteLine($"rooms {town.homes.Sum(h => h.Triangles(true)):n0} in {town.homes.Count}, shut {town.homes.Sum(h => h.Triangles(false)):n0}; {town.groups.Count} groups in {town.wider.Count}");
        for (int i = 0; i < TownLight.Drawn.Length; i++)
        {
            float px = KitThinning.Pixel(TownLight.Drawn[i].from);
            var by = town.shapes[i].SelectMany(s => s.all).GroupBy(s => { float r = (s.points.Aggregate(Vector3.Max) - s.points.Aggregate(Vector3.Min)).magnitude / px; return r < 6 ? 6 : r < 12 ? 12 : r < 25 ? 25 : r < 60 ? 60 : r < 150 ? 150 : 9999; }).OrderBy(g => g.Key);
            Console.WriteLine($"level {i} by size in dots: " + string.Join("; ", by.Select(g => $"<{g.Key}: {g.Sum(s => s.placed)} at {g.Sum(s => s.placed * (float)s.Triangles) / g.Sum(s => s.placed):0} = {g.Sum(s => s.placed * s.Triangles):n0}")));
        }
        foreach (float off in new[] { 20f, 60f, 120f, 200f, 300f, 480f, 520f, 1000f })
        {
            var ways = Enumerable.Range(0, 24).Select(w => Quaternion.Euler(0f, 15f * w, 0f) * Vector3.forward).Select(w => { var c = (town.lo + town.hi) * 0.5f; var h = (town.hi - town.lo) * 0.5f; float to = Mathf.Min(h.x / Mathf.Max(1e-3f, Mathf.Abs(w.x)), h.z / Mathf.Max(1e-3f, Mathf.Abs(w.z))) + off; return town.InSight(new Vector3(c.x, 2.5f, c.z) + w * to, -w); }).ToList();
            Console.WriteLine($"from the sea, {off} m off its edge: most {ways.Max(w => w.triangles):n0}, {ways.Max(w => w.draws)} draws");
        }
        Console.WriteLine("| made once, placed many times (plain) | triangles | placed |\n|---|---|---|");
        foreach (var g in town.shapes[1].SelectMany(x => x.all).GroupBy(x => x.what).OrderByDescending(g => g.Sum(x => x.placed)).Take(12)) Console.WriteLine($"| {g.Key}: {g.Count()} shapes | {g.Sum(x => x.Triangles):n0} | {g.Sum(x => x.placed):n0} |");
        var lo = new Vector2(plan.buildings.Min(b => b.at.x), plan.buildings.Min(b => b.at.y));
        var hi = new Vector2(plan.buildings.Max(b => b.at.x), plan.buildings.Max(b => b.at.y));
        var all = new List<(TownLight.Sight sight, Vector3 eye, int turn)>();
        for (float x = lo.x - 10f; x <= hi.x + 10f; x += 8f)
            for (float z = lo.y - 10f; z <= hi.y + 10f; z += 8f)
                for (int t = 0; t < 360; t += 30)
                {
                    var eye = new Vector3(x, Mathf.Max(0f, ground.Height(x, z)) + 1.7f, z);
                    all.Add((town.InSight(eye, Quaternion.Euler(0f, t, 0f) * Vector3.forward), eye, t));
                }
        var drawn = all.Select(a => a.eye).Distinct().Select(town.DrawnIn).ToList();
        Console.WriteLine("lines drawn in: " + string.Join(", ", drawn.GroupBy(d => Mathf.RoundToInt(d * 10f)).OrderByDescending(g => g.Key).Select(g => $"{g.Key / 10f}: {100f * g.Count() / drawn.Count:0}%")));
        var order = all.OrderByDescending(a => a.sight.triangles).ToList();
        Console.WriteLine($"{all.Count} looks: worst {order[0].sight.triangles:n0} ({order[0].sight.draws} draws, {order[0].sight.around:n0} all round) at {order[0].eye} {order[0].turn}; one in twenty over {order[order.Count / 20].sight.triangles:n0}; middle {order[order.Count / 2].sight.triangles:n0}; over the bar {100f * order.Count(o => o.sight.triangles > TownLight.SightMost) / order.Count:0.0}%");
        foreach (var o in order.Where((_, i) => i % 97 == 0).Take(4)) Console.WriteLine($"  {o.sight.triangles:n0} {o.eye} {o.turn}: " + string.Join(", ", Enumerable.Range(0, TownLight.To.Length).Select(l => $"{l}: {town.groups.Concat(town.wider).Where(g => (town.wider.Contains(g) ? g.Far(o.eye, town.DrawnIn(o.eye)) : g.LevelFrom(o.eye, town.DrawnIn(o.eye))) == l).Sum(g => g.Triangles(l)):n0}")) + $", rooms {town.homes.Where(h => h.Drawn(o.eye)).Sum(h => h.Triangles(true)):n0}");
        return 0;
    }
}
