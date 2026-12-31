// Where a world could have its great fall (634): `ashorelaid.dll great-where <seed> ...` lists the peaty islands within a few hours' sail and the lines water takes down each, their height every 20 m.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class GreatFallSeen
{
    public static void Where(IEnumerable<int> seeds)
    {
        foreach (int seed in seeds)
        {
            var source = MadeIslands.Use();
            var home = IslandPlan.Home(seed).centre;
            var all = source.PlacedIn(seed).Where(p => TornFall.Peat(p.recipe.biome.id) >= 0.7f && p.recipe.radius > 120f && p.recipe.peak > 25f && source.GrantOf(seed, p) != SiteGrant.City).Select(p => (p, km: (p.centre - home).magnitude / 1000f)).Where(p => p.km is > 5f and < 52f).OrderBy(p => p.km).ToList();
            var said = new string[all.Count];
            Parallel.For(0, all.Count, k =>
            {
                var (p, km) = all[k];
                var (shape, sites) = source.SettledOf(seed, p);
                var ground = new MadeGround(shape, Mathf.Ceil(shape.recipe.Reach / 8f) * 8f, 6f);
                var why = new List<(GorgePlan line, IslandRivers.Left why)>();
                var made = IslandRivers.Of(shape, sites, ground, why);
                said[k] = FormattableString.Invariant($"{seed} {p.key} {p.recipe.biome.id} {p.recipe.form} r {p.recipe.radius:0} peak {p.recipe.peak:0}, {km:0} km\n") + string.Concat(shape.rivers.Select(r =>
                {
                    float gone = 0f, next = 0f;
                    var at = new List<string>();
                    for (int n = 0; n < r.plan.river.Count; n++)
                    {
                        if (n > 0) gone += (r.plan.river[n].at - r.plan.river[n - 1].at).magnitude;
                        if (gone < next) continue;
                        at.Add(FormattableString.Invariant($"{ground.Shape(r.plan.river[n].at, out _, out _, out _):0}"));
                        next += 20f;
                    }
                    return $"   {gone:0} m {(r.plan.HasGorge ? "gorge " : "")}{string.Join("/", why.Where(w => w.line == r.plan).Select(w => w.why))}: {string.Join(" ", at)}\n";
                }));
            });
            foreach (string s in said) Console.Write(s);
        }
    }

    public static void Said(IEnumerable<int> seeds)
    {
        (IslandWorld.Current.GreatFalls, IslandWorld.Current.TornFalls) = (true, true);
        foreach (int seed in seeds)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var source = MadeIslands.Use();
            int key = GreatFallSite.KeyOf(source, seed);
            var p = source.PlacedIn(seed).FirstOrDefault(q => q.key == key);
            if (key == 0)
            {
                Console.WriteLine($"{seed}: none, {clock.Elapsed.TotalSeconds:0.0} s");
                continue;
            }
            var (shape, sites) = source.SettledOf(seed, p);
            var land = IslandRivers.Of(shape, sites, GreatFallSite.GroundOf(shape), null, true).land;
            var great = land.great;
            Console.WriteLine($"{seed}: {key} {p.recipe.biome.id} {p.recipe.form} r {p.recipe.radius:0} peak {p.recipe.peak:0}, {(p.centre - IslandPlan.Home(seed).centre).magnitude / 1000f:0.0} km; lip at {great.fall.at} {great.fall.top:0.0} m, foot {great.fall.foot:0.0}, goes {great.fall.way}, {great.fall.lip * 0.5f:0} m below its head and {great.course.Length - great.fall.lip * 0.5f:0} above the sea; the way {great.way.Count} points; {clock.Elapsed.TotalSeconds:0.0} s");
            if (seeds.Count() > 1) continue;
            for (float along = -60f; along < 230f; along += 10f)
            {
                var s = great.course.At(great.fall.lip * 0.5f + along);
                Console.Write($"{along,5:0} lvl {s.level,5:0.0} half {s.half:0.0} |");
                for (float x = -36f; x <= 36f; x += 6f) Console.Write($"{land.At(s.at + new Vector2(-s.way.y, s.way.x) * x).ground,6:0.0}");
                Console.WriteLine();
                Console.Write("     carved            |");
                for (float x = -36f; x <= 36f; x += 6f) Console.Write($"{great.Carved(s.at + new Vector2(-s.way.y, s.way.x) * x),6:0.0}");
                Console.WriteLine();
            }
        }
    }

    public static void Map(int seed, int key, string file, Vector2 at, float half)
    {
        var source = MadeIslands.Use();
        var p = source.PlacedIn(seed).First(q => q.key == key);
        var (shape, sites) = source.SettledOf(seed, p);
        float reach = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f;
        var plan = new IslandPlan { half = reach, radius = shape.recipe.radius };
        int points = plan.GridPoints(out float step);
        Console.WriteLine($"half {reach}, {points} points {step:0.0} m apart; {sites?.sites.Count ?? 0} sites {string.Join(" ", sites?.sites.Select(s => $"{s.type.kind}@{s.at.x:0},{s.at.y:0}") ?? Array.Empty<string>())}");
        var ground = new MadeGround(shape, reach, step);
        for (int r = 0; r < shape.rivers.Count; r++) Console.WriteLine($"{r}: " + string.Join(" ", shape.rivers[r].plan.river.Where((_, k) => k % 6 == 0).Select(q => $"{q.at.x:0},{q.at.y:0},{ground.Shape(q.at, out _, out _, out _):0}")));
        const int Wide = 1000;
        var px = new byte[Wide * Wide * 3];
        Parallel.For(0, Wide, y =>
        {
            for (int x = 0; x < Wide; x++)
            {
                var q = at + new Vector2((x + 0.5f) / Wide * 2f - 1f, 1f - (y + 0.5f) / Wide * 2f) * half;
                float h = ground.Shape(q, out _, out _, out _), e = ground.Shape(q + new Vector2(2f, 0f), out _, out _, out _) - h, n = ground.Shape(q + new Vector2(0f, 2f), out _, out _, out _) - h;
                float light = Mathf.Clamp(0.8f + e * 0.3f - n * 0.25f, 0.15f, 1.4f);
                var c = h < 0f ? new Color(0.2f, 0.35f, 0.5f) : (Mathf.FloorToInt(h / 5f) % 2 == 0 ? new Color(0.5f, 0.6f, 0.35f) : new Color(0.6f, 0.62f, 0.45f)) * light;
                foreach (var river in shape.rivers) if (river.plan.river.Exists(k => (k.at - q).sqrMagnitude < 9f)) c = new Color(0.1f, 0.2f, 0.9f);
                int o = (y * Wide + x) * 3;
                (px[o], px[o + 1], px[o + 2]) = ((byte)(255f * Mathf.Clamp01(c.r)), (byte)(255f * Mathf.Clamp01(c.g)), (byte)(255f * Mathf.Clamp01(c.b)));
            }
        });
        using var to = System.IO.File.Create(file);
        to.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {Wide} {Wide} 255\n"));
        to.Write(px);
    }
}
