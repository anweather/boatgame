// What a fresh city's stonework does wrong, counted over several seeds with no picture (#1794, brief 508): `ashorelaid.dll city-stone <recipe.json> [--seed n] [--seeds 10]` says for each the lone slabs (a flight of steps of one short piece by itself, its street even before and after it: the slab in the way), the metres of wall higher than 3 m and the highest, and what share of its corner squares' rims stands in the air (the ground a stride out more than Falls lower, no wall and no street there).
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class CityStone
{
    const float Falls = 0.5f, High = 3.3f;

    public static float Tall(EarthworksLaid works) => works.pieces.Where(p => p.high > High).Sum(p => p.length);

    public static int Loose(CityBlocks blocks)
    {
        var flights = blocks.kits.Where(k => k.recipe.type == StreetSteps.Name && k.recipe.depth > 0.7f).Select(k => (foot: k.corner + k.turn * new Vector3(k.recipe.frontage * 0.5f, 0f, 0f), head: k.corner + k.turn * new Vector3(k.recipe.frontage * 0.5f, 0f, k.recipe.depth), k.recipe.depth)).ToList();
        bool Near(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude < 0.4f;
        return flights.Count(f => f.depth < 4f && !flights.Any(o => o != f && (Near(o.head, f.foot) || Near(o.foot, f.head) || Near(o.head, f.head) || Near(o.foot, f.foot))));
    }

    static (int air, int all) Rims(FreshCity city, Func<Vector2, float> ground)
    {
        int air = 0, all = 0;
        foreach (var c in city.level.corners)
            for (int k = 0; k < 48; k++)
            {
                float a = k * Mathf.PI / 24f;
                Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a)), rim = c.at + way * (c.radius + 0.4f), past = c.at + way * (c.radius + 1.6f);
                if (city.level.ways.Exists(w => w.Nearest(rim, out _) < w.half + 0.5f) || city.level.InAWall(past, 1.4f)) continue;
                all++;
                if (c.y - ground(past) > Falls) air++;
            }
        return (air, all);
    }

    static void Why(FreshCity city)
    {
        var l = city.level;
        var why = new System.Collections.Generic.SortedDictionary<string, int>();
        foreach (var r in l.runs)
            for (int k = 0; k < r.line.Count; k++)
            {
                Vector2 p = new(r.line[k].x, r.line[k].z), way = r.outward[k];
                float high = r.line[k].y - l.ground[p + way];
                if (high < High) continue;
                string Meets(float hand, float to)
                {
                    for (float t = 0.5f; t <= to; t += 0.35f)
                    {
                        var q = p + way * (hand * t);
                        if (l.OnAWay(q)) return "a street at " + t.ToString("0.0", CultureInfo.InvariantCulture);
                        if (city.plots.all.Exists(o => new SquareOblong(o.at, o.front, o.wide, o.deep).Off(q) < 0.3f)) return "a house";
                        if (l.owner[l.ground.CellOf(q)] is >= 1000 and < 2000) return "a square";
                        if (l.before[q] <= 0.4f) return "the sea";
                    }
                    return "nothing";
                }
                string said = $"behind it {Meets(-1f, 2.2f)}, before it {Meets(1f, 3.1f)}, {(l.held.Contains(r) ? "cut" : "fill")}{(r.line.Count < 7 ? ", short" : "")}";
                why[said] = why.TryGetValue(said, out int n) ? n + 1 : 1;
            }
        foreach (var kv in why.OrderByDescending(kv => kv.Value).Take(14)) Console.WriteLine($"  {kv.Value} m: {kv.Key}");
    }

    public static int Said(string file, int seed, int seeds)
    {
        var recipe = FreshScene.RecipeOf(file);
        MadeIslands.Use();
        var said = new string[seeds];
        var sums = new float[seeds, 5];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            try
            {
                var (shape, sites, fresh) = FreshScene.Laid(seed + k, "fresh", recipe);
                var blocks = new CityBlocks();
                Func<Vector2, float> ground = fresh.life.Ground;
                var works = EarthworksLaid.Lay(sites.city, blocks, shape.beds.runs, ground);
                StreetSteps.Lay(sites.city, blocks);
                var (air, all) = Rims(fresh, ground);
                (sums[k, 0], sums[k, 1], sums[k, 2], sums[k, 3], sums[k, 4]) = (Loose(blocks), Tall(works), works.Metres(false, true) + works.Metres(false, false), air, all);
                if (seeds == 1) Why(fresh);
                said[k] = string.Format(CultureInfo.InvariantCulture, "seed {0}: {1} lone slabs, {2:0} m of wall past 3 m of {3:0} m, the highest {4:0.0} m, {5} of {6} rims in the air", seed + k, Loose(blocks), Tall(works), sums[k, 2], works.Highest(false), air, all);
            }
            catch (Exception e)
            {
                said[k] = $"seed {seed + k}: no city: {e.Message}";
            }
        });
        foreach (string s in said) Console.WriteLine(s);
        float Sum(int c) => Enumerable.Range(0, seeds).Sum(k => sums[k, c]);
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "all of them: {0} lone slabs, {1:0} m of wall past 3 m of {2:0} m, {3:0} in 100 of the rims in the air", Sum(0), Sum(1), Sum(2), 100f * Sum(3) / Math.Max(1f, Sum(4))));
        return 0;
    }
}
