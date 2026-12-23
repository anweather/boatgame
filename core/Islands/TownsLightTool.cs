using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where a town's triangles are: `towns-light <settlement key>` prints its triangles whole and plain by kind of thing, by skin and by room, outdoors and in.
public static class TownsLightTool
{
    public static List<(string kind, KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> Recipes(string key)
    {
        var plan = TestGroundVillages.Plan(key);
        var ground = TestGrounds.Of(key);
        var all = plan.buildings.Where(b => b.kit != null).Select(b => (b.kit, QuarterPieces.Kinds(b, CottageDress.Below(b, ground.Height)), new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored)).ToList();
        all.AddRange(plan.pieces.Select(p => (p.recipe.type, p.recipe, p.corner, Quaternion.Euler(0f, p.turn, 0f), false)));
        return all;
    }

    static KitMesh Laid(KitRecipe r, bool plain) => KitMesh.LaidAs(new KitLevel(0f, 0f, null, null, plain), () => { var m = KitMesh.Made(); m.Add(r, Vector3.zero, Quaternion.identity); return m; });

    public static int Run(string[] args)
    {
        var all = Recipes(args[1]);
        if (args.Length > 2 && args[2] == "tall")
        {
            foreach (var kind in Recipes(args[1]).GroupBy(a => a.kind).Select(g => g.First()))
            {
                var tops = new List<string>();
                foreach (bool plain in new[] { false, true })
                {
                    var from = kind.recipe.grown.Where(g => !g.within && g.Drawn(plain)).SelectMany(g => Enumerable.Range(0, g.triangles.Count / 3).Select(f => (g.look, y: g.vertices[g.triangles[3 * f]].y, a: Vector3.Cross(g.vertices[g.triangles[3 * f + 1]] - g.vertices[g.triangles[3 * f]], g.vertices[g.triangles[3 * f + 2]] - g.vertices[g.triangles[3 * f]]).magnitude * 0.5f)));
                    var by = TownLight.Drawn[plain ? 3 : 2];
                    var to = new KitThin(kind.recipe, plain).At(by, new KitShapes()).outside.SelectMany(o => o.skins.all).SelectMany(g => Enumerable.Range(0, g.triangles.Count / 3).Select(f => (g.look, y: g.vertices[g.triangles[3 * f]].y, a: Vector3.Cross(g.vertices[g.triangles[3 * f + 1]] - g.vertices[g.triangles[3 * f]], g.vertices[g.triangles[3 * f + 2]] - g.vertices[g.triangles[3 * f]]).magnitude * 0.5f)));
                    var was = from.GroupBy(f => f.look).ToDictionary(g => g.Key, g => g.Sum(f => f.a));
                    var now = to.GroupBy(f => f.look).ToDictionary(g => g.Key, g => g.Sum(f => f.a));
                    float sum = was.Values.Sum();
                    foreach (var (look, a) in was)
                        if (a > 0.04f * sum && (now.TryGetValue(look, out float n) ? n : 0f) < 0.7f * a) tops.Add($"{(plain ? "plain" : "middle")} {look} {a:0.0} to {(now.TryGetValue(look, out n) ? n : 0f):0.0} m2");
                }
                if (tops.Count > 0) Console.WriteLine($"{kind.kind}: {string.Join("; ", tops)}");
            }
            return 0;
        }
        if (args.Length > 2 && args[2] == "rows")
        {
            foreach (var g in Recipes(args[1]).GroupBy(a => a.kind).Where(g => g.Sum(a => a.recipe.near.Count) > 60))
            {
                var r = g.First().recipe;
                Console.WriteLine($"{g.Key} x {g.Count()}: {r.near.Count} solids; boxes " + string.Join(", ", new[] { 0f, 0.013f, 0.04f, 0.1f, 0.15f }.Select(t => $"{t}: {KitRows.Merged(r.near.Where(s => s.shape == SolidShape.Box).ToList(), t).Count}")) + "; " + string.Join(", ", r.near.GroupBy(s => r.parts[s.part]).Select(p => $"{p.Key} {p.Count()}")));
            }
            return 0;
        }
        if (args.Length > 2 && args[2] == "sight") return Sights(args[1], args.Skip(3).Select(a => float.Parse(a, System.Globalization.CultureInfo.InvariantCulture)).ToArray());
        if (args.Length > 2 && args[2] == "try") return Try(all, args);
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

    static int Try(List<(string kind, KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> all, string[] args)
    {
        float F(int i) => float.Parse(args[i], System.Globalization.CultureInfo.InvariantCulture);
        int at = args[3] == "level" ? int.Parse(args[4]) : -1;
        var by = at >= 0 ? TownLight.Drawn[at] : new KitThinning(F(3), F(4), args[5] == "plain", args[5] != "plain");
        var shapes = new KitShapes();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        string only = args.Length > 6 ? args[6] : args.Length > 5 && at >= 0 ? args[5] : null;
        if (only != null) all = all.Where(a => a.kind == only).Take(60).ToList();
        var kinds = new Dictionary<string, int[]>();
        int dropped = 0, unseen = 0;
        foreach (var (kind, r, _, _, _) in all)
        {
            if (!kinds.TryGetValue(kind, out var row)) kinds[kind] = row = new int[4];
            var t = new KitThin(r, by.plain).At(by, shapes);
            row[0]++;
            row[1] += t.Outside;
            row[2] += t.rooms.Triangles;
            row[3] += t.shut.Triangles;
            dropped += t.dropped;
            unseen += t.unseen;
        }
        Console.WriteLine($"tolerance {by.tolerance:0.000} m, least {by.least:0.000}, thinnest {by.thinnest:0.000}");
        foreach (var g in shapes.all.GroupBy(s => s.what).OrderByDescending(g => g.Sum(s => s.placed * s.Triangles)).Take(4)) Console.WriteLine($"  {g.Key}: {string.Join(", ", g.OrderByDescending(s => s.placed * s.Triangles).Take(14).Select(s => $"{s.placed} x {s.Triangles} of {s.points.Length} points"))}; {g.Average(s => s.Triangles):0} each");
        foreach (var (what, n) in kinds.OrderByDescending(t => t.Value[1]).Take(14)) Console.WriteLine($"| {what} | {n[0]} | {n[1]:n0} | {n[2]:n0} | {n[3]:n0} |");
        Console.WriteLine($"| all | {all.Count} | {kinds.Values.Sum(n => n[1]):n0} | {kinds.Values.Sum(n => n[2]):n0} | {kinds.Values.Sum(n => n[3]):n0} |");
        Console.WriteLine($"{dropped} dropped, {unseen} faces unseen, {shapes.all.Count} shapes placed {shapes.all.Sum(s => s.placed)} times, {clock.Elapsed.TotalSeconds:0.0} s");
        return 0;
    }

    static int Sights(string key, float[] tried)
    {
        if (tried.Length == 11)
        {
            TownLight.To = tried.Take(4).ToArray();
            TownLight.Drawn = new KitThinning[] { new(TownLight.To[0] * 0.7f, tried[4], false, true, 2f, 0.4f), new(TownLight.To[0], tried[5], false, false, tried[8], 0.6f), new(TownLight.To[1], tried[6], false, false, tried[9], 0.8f), new(TownLight.To[2], tried[7], true, false, tried[10], 0.8f) };
        }
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var plan = TestGroundVillages.Plan(key);
        var ground = TestGrounds.Of(key);
        var town = new TownLight(plan, ground.Height);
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
        var worst = order[0].eye;
        foreach (int l in new[] { 0, 1, 2 })
        {
            var by = new Dictionary<string, (int n, int triangles)>();
            var known = new KitShapes();
            foreach (var (kind, r, corner, turn, _) in Recipes(key))
            {
                float off = new Vector2(corner.x - worst.x, corner.z - worst.z).magnitude;
                if (off > TownLight.To[l] + 2f || off < (l == 0 ? 0f : TownLight.To[l - 1])) continue;
                var t = new KitThin(r, TownLight.Drawn[l].plain).At(TownLight.Drawn[l], known);
                by.TryGetValue(kind, out var was);
                by[kind] = (was.n + 1, was.triangles + t.Outside);
            }
            Console.WriteLine($"level {l} round the worst: " + string.Join(", ", by.OrderByDescending(b => b.Value.triangles).Take(9).Select(b => $"{b.Value.n} {b.Key} {b.Value.triangles:n0}")));
            Console.WriteLine("    " + string.Join("; ", known.all.GroupBy(s => s.what + ": " + s.triangles.Count / 3 + " of " + s.points.Length).OrderByDescending(g => g.Sum(s => s.placed * s.Triangles)).Take(14).Select(g => $"{g.Sum(s => s.placed)} x {g.Key}")));
        }
        foreach (var o in order.Where((_, i) => i % 97 == 0).Take(4)) Console.WriteLine($"  {o.sight.triangles:n0} {o.eye} {o.turn}: " + string.Join(", ", Enumerable.Range(0, TownLight.To.Length).Select(l => $"{l}: {town.groups.Concat(town.wider).Where(g => (g.over == null ? g.Far(o.eye, town.DrawnIn(o.eye)) : g.LevelFrom(o.eye, town.DrawnIn(o.eye))) == l).Sum(g => g.Triangles(l)):n0}")) + $", rooms {town.homes.Where(h => h.Drawn(o.eye)).Sum(h => h.Triangles(true)):n0}");
        return 0;
    }
}
