// A great city asked in numbers and not drawn (#1783): `ashorelaid.dll city <seed> <key> [<x>:<z>><x>:<z> ...]` lays it as the game does and says its walls and cuts, its steps, the fine ground's triangles and what stands round an eye at the market and at the square by the shore; each pair of places after that is a line over the ground, a metre at a time: the hill as it was, as worked, and as drawn.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class CityAsked
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Said(int seed, int key, IEnumerable<string> lines)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var plan = into[0];
        var ground = (MadeGround)plan.made;
        var sites = source.SitesOf(seed, key);
        Console.WriteLine(string.Format(Inv, "settled in {0:0.0} s", clock.Elapsed.TotalSeconds));
        var city = sites.city;
        Func<Vector2, float> drawn = p => Mathf.Max(ground.Shape(p, out _, out _, out _), ground.shape.banks.Masonry(p));
        var blocks = new CityBlocks();
        foreach (var p in city.plots) blocks.Add(p, drawn, 0f, city.slip);
        int houses = blocks.kits.Count;
        var works = EarthworksLaid.Lay(city, blocks, ground.shape.beds.runs, drawn);
        int walls = blocks.kits.Count;
        var steps = StreetSteps.Lay(city, blocks);
        Console.WriteLine(works.Said());
        Console.WriteLine(string.Format(Inv, "steps: {0} in {1} flights, {2:0} m, the steepest {3:0.00}", steps.steps, steps.flights, steps.metres, steps.steepest));
        Console.WriteLine($"the ground's fine skin: {ground.Fine(plan.centre).Count * 128} triangles; laid in {clock.Elapsed.TotalSeconds:0.0} s");
        var shore = city.areas.Where(a => a.shelf != null).OrderBy(a => (a.at - city.quay).magnitude).First();
        foreach (var (name, at) in new[] { ("the market", city.market), (shore.name + " by the shore", shore.at) })
        {
            var eye = new Vector3(at.x, drawn(at) + 1.65f, at.y);
            foreach (var g in blocks.kits.Skip(houses).GroupBy(k => (k.recipe.type, (k.corner - eye).magnitude < EarthworksLaid.WholeTo ? "near" : (k.corner - eye).magnitude < EarthworksLaid.PaintedTo ? "painted" : "far"))) Console.WriteLine($"  {g.Key}: {g.Count()} pieces, {Triangles(g, eye, true)}");
            Console.WriteLine($"round {name}: houses {Triangles(blocks.kits.Take(houses), eye, false)}, walls and cuts {Triangles(blocks.kits.Skip(houses).Take(walls - houses), eye, true)}, steps {Triangles(blocks.kits.Skip(walls), eye, true)}");
        }
        steps.Ramps(city, drawn);
        foreach (var o in city.open)
        {
            Vector2 f = o.front.normalized, side = new(f.y, -f.x);
            var hs = new[] { o.at, o.at + f * o.depth * 0.5f, o.at - f * o.depth * 0.5f, o.at + side * o.width * 0.5f, o.at - side * o.width * 0.5f }.Select(drawn).ToList();
            if (hs.Max() - hs.Min() > 1.5f) Console.WriteLine(string.Format(Inv, "open plots on a slope: {0} at {1:0},{2:0}, {3:0} by {4:0}, falls {5:0.0}", o.type?.name, o.at.x, o.at.y, o.width, o.depth, hs.Max() - hs.Min()));
        }
        Console.WriteLine($"{city.open.Count} open plots");
        foreach (var s in city.streets.Where(s => s.level))
            for (int k = 1; k < s.way.points.Count; k++)
                if (Mathf.Abs(s.way.points[k].y - s.way.points[k - 1].y) is var rise && rise > 0.4f && rise > 1.5f * new Vector2(s.way.points[k].x - s.way.points[k - 1].x, s.way.points[k].z - s.way.points[k - 1].z).magnitude)
                    Console.WriteLine(string.Format(Inv, "a drop of {0:0.0} m in {1:0.00} m on {2} at {3}", rise, new Vector2(s.way.points[k].x - s.way.points[k - 1].x, s.way.points[k].z - s.way.points[k - 1].z).magnitude, s.name, s.way.points[k]));
        Console.WriteLine($"ramps under the feet: {steps.ramps.Count}, {steps.ramps.Sum(r => r.size.z):0} m");
        Steepest(city);
        foreach (var o in city.streets.Where(s => s.level).SelectMany(s => Across(s, drawn)).Where(o => o.over > 0.05f).GroupBy(o => (o.name, Mathf.RoundToInt(o.at.x / 12f), Mathf.RoundToInt(o.at.y / 12f))).Select(g => (g.OrderByDescending(o => o.over).First(), n: g.Count())).OrderByDescending(o => o.Item1.over).Take(12))
            Console.WriteLine(string.Format(Inv, "  ground over {0} by {1:0.00} m at {2:0},{3:0} ({4} places), worked {5:0.00}", o.Item1.name, o.Item1.over, o.Item1.at.x, o.Item1.at.y, o.n, ground.shape.Height(o.Item1.at)));
        foreach (string line in lines)
        {
            if (line.Contains('@'))
            {
                var g = line.TrimEnd('>').Split('@', ':').Select(y => float.Parse(y, Inv)).ToArray();
                Grid(ground, city, drawn, new Vector2(g[0], g[1]), g[2], g[3]);
                continue;
            }
            var v = line.Split('>').Select(x => x.Split(':').Select(y => float.Parse(y, Inv)).ToArray()).ToArray();
            Vector2 a = new(v[0][0], v[0][1]), b = new(v[1][0], v[1][1]);
            for (float t = 0f; t <= (b - a).magnitude; t += 1f)
            {
                var p = a + (b - a).normalized * t;
                Console.WriteLine(string.Format(Inv, "{0,4:0} {1:0.0},{2:0.0} hill {3:0.00} worked {4:0.00} drawn {5:0.00} {6}", t, p.x, p.y, ground.shape.Hill(p), ground.shape.Height(p), drawn(p), string.Join(" ", city.streets.Where(s => s.way.Near(p) && s.way.Nearest(p, out _) < s.way.halfWidth).Select(s => { s.way.Nearest(p, out float y); return string.Format(Inv, "[{0} {1} {2:0.00}]", s.name, s.rank, y); }))));
            }
        }
    }

    static IEnumerable<(string name, Vector2 at, float over)> Across(CityStreet s, Func<Vector2, float> drawn)
    {
        for (int k = 1; k < s.way.points.Count; k++)
        {
            Vector3 a = s.way.points[k - 1], b = s.way.points[k];
            var on = new Vector2(b.x - a.x, b.z - a.z).normalized;
            foreach (float t in new[] { 0.25f, 0.75f })
                foreach (float side in new[] { -0.9f, 0f, 0.9f })
                {
                    var p = Vector2.Lerp(new Vector2(a.x, a.z), new Vector2(b.x, b.z), t) + new Vector2(on.y, -on.x) * (side * s.way.halfWidth);
                    yield return (s.name, p, drawn(p) - Mathf.Lerp(a.y, b.y, t));
                }
        }
    }

    static void Steepest(CityPlan city)
    {
        int ends = 0, apart = 0;
        float over = 0f, all = 0f;
        foreach (var s in city.streets.Where(s => s.level && s.way.points.Count > 1))
        {
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                float run = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude, rise = Mathf.Abs(pts[k].y - pts[k - 1].y);
                all += run;
                if (run < 0.05f || rise / run <= 1f) continue;
                over += run;
                Console.WriteLine(string.Format(Inv, "  steeper than 1 in 1: {0} {1} {2:0.00} over {3:0.0} m at {4:0},{5:0}, {6:0.0} to {7:0.0}", s.name, s.rank, rise / run, run, pts[k].x, pts[k].z, pts[k - 1].y, pts[k].y));
            }
            foreach (var e in new[] { pts[0], pts[^1] })
            {
                var at = new Vector2(e.x, e.z);
                var o = city.streets.Where(o => o != s && o.level && o.way.Near(at)).Select(o => (o, off: o.way.Nearest(at, out float y) - o.way.halfWidth, y)).Where(o => o.off < 0.5f).OrderBy(o => o.off).FirstOrDefault();
                if (o.o == null || city.stairs.Any(t => t.street == s && (new Vector2(t.top.x - e.x, t.top.z - e.z).magnitude < 3f || new Vector2(t.foot.x - e.x, t.foot.z - e.z).magnitude < 3f))) continue;
                ends++;
                if (Mathf.Abs(o.y - e.y) <= 0.15f) continue;
                apart++;
                Console.WriteLine(string.Format(Inv, "  {0} {1} ends {2:0.0} m over {3} {4} at {5:0},{6:0}, held {7}", s.name, s.rank, e.y - o.y, o.o.name, o.o.rank, e.x, e.z, StreetBedLaying.Held(city, s)));
            }
        }
        Console.WriteLine(string.Format(Inv, "{0:0} m of {1:0} steeper than 1 in 1; {2} of {3} ends apart from the street they meet", over, all, apart, ends));
    }

    static void Grid(MadeGround ground, CityPlan city, Func<Vector2, float> drawn, Vector2 at, float half, float step)
    {
        Console.WriteLine("     " + string.Concat(Enumerable.Range(0, (int)(2f * half / step) + 1).Select(i => string.Format(Inv, "{0,6:0}", at.x - half + i * step))));
        for (float z = half; z >= -half; z -= step)
            Console.WriteLine(string.Format(Inv, "{0,5:0}", at.y + z) + string.Concat(Enumerable.Range(0, (int)(2f * half / step) + 1).Select(i =>
            {
                var p = new Vector2(at.x - half + i * step, at.y + z);
                bool street = city.streets.Any(s => s.way.Near(p) && s.way.Nearest(p, out _) < s.way.halfWidth), run = ground.shape.beds.runs.Any(r => r.line.Any(q => (new Vector2(q.x, q.z) - p).magnitude < step * 0.6f));
                return string.Format(Inv, "{0,5:0.0}{1}", ground.shape.Height(p), run ? "|" : street ? "=" : " ");
            })));
        foreach (var s in city.streets.Where(s => s.way.Near(at) && s.way.Nearest(at, out _) < half)) Console.WriteLine($"{s.name} {s.rank} {s.kind} half {s.way.halfWidth}: " + string.Join(" ", s.way.points.Where(p => (new Vector2(p.x, p.z) - at).magnitude < half * 1.5f).Select(p => string.Format(Inv, "{0:0},{1:0.0},{2:0}", p.x, p.y, p.z))));
        foreach (var r in ground.shape.beds.runs.Where(r => r.line.Any(q => (new Vector2(q.x, q.z) - at).magnitude < half))) Console.WriteLine(string.Format(Inv, "run {0} {1}{2} terrace {3}, {4:0.0} m from {5:0},{6:0.0},{7:0} to {8:0},{9:0.0},{10:0}", r.name, r.face ? "cut" : "wall", r.street ? " by a street" : "", r.terrace, r.Length, r.line[0].x, r.line[0].y, r.line[0].z, r.line[^1].x, r.line[^1].y, r.line[^1].z));
        foreach (var a in city.areas.Where(a => (a.at - at).magnitude < half + a.radius)) Console.WriteLine($"{a.kind} {a.name} at {a.at} round {a.radius} top {a.top} shelf {a.shelf != null}");
    }

    static int Triangles(IEnumerable<CityBlocks.Laid> kits, Vector3 eye, bool works)
    {
        KitMesh whole = KitMesh.Made(), plain = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, block = new();
        foreach (var k in kits)
        {
            float away = (k.corner - eye).magnitude;
            if (away < (works ? CityLaid.WorksNear : CityLaid.Near)) whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
            else if (away < (works ? CityLaid.WorksMiddle : CityLaid.Middle)) plain.Add(k.recipe, k.corner, k.turn, k.mirrored);
            else block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
        }
        return whole.Triangles + plain.Triangles + block.Triangles;
    }
}
