// One kind's city laid on one island without its life and with it (#1807), under the game's own wind: what grows, what it took, what moved and what lies where it lies because of a tree, a meadow or a track; written for lifepair.py too: e1792 life-kind <folder> <kind>[+dirt] [seed ...].
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LifeKind
{
    static string At(Vector2 p, float up) => FormattableString.Invariant($"{p.x:0.#}:{p.y:0.#}:{up:0.#}");

    static string Eye(FreshCity city, Vector2 at)
    {
        var stood = city.level.ways.SelectMany(w => Enumerable.Range(0, w.line.Count).Select(w.Flat)).Where(p => (p - at).magnitude is > 17f and < 45f && !city.plots.all.Any(h => Enumerable.Range(1, 8).Any(k => new SquareOblong(h.at, h.front, h.wide, h.deep).Off(Vector2.Lerp(p, at, k / 9f)) < 0.8f))).OrderBy(p => Mathf.Abs((p - at).magnitude - 24f) + Mathf.Abs(city.level.ground[p] - city.level.ground[at])).ToList();
        var from = stood.Count > 0 ? stood[0] : at + (city.districts.market - at).normalized * 30f;
        return $"{At(from, 1.7f)}>{At(at, 1.8f)}";
    }

    static string Above(FreshCity city, Vector2 at)
    {
        var way = (at - city.districts.market).magnitude > 20f ? (city.districts.market - at).normalized : -city.districts.seaward;
        return $"{At(at - way * 75f, 48f)}>{At(at + way * 12f, 0f)}";
    }

    static double Took(Action what)
    {
        double from = Program.Spent();
        what();
        return Program.Spent() - from;
    }

    public static void Said(string folder, string asked, IEnumerable<int> seeds)
    {
        var recipe = CityRecipes.Kept(asked.Split('+')[0]);
        recipe.land.DirtStays = asked.EndsWith("+dirt");
        foreach (int seed in seeds.DefaultIfEmpty(recipe.seed)) One(Path.Combine(folder, $"{asked}-{seed}"), recipe, seed);
    }

    static void One(string folder, CityRecipe recipe, int seed)
    {
        var wind = WorldSites.WeatherFrom(WorldSites.GameSeed);
        FreshCity Laid(bool life) => new(FreshIsland.Shape(recipe.land, seed), wind, seed, recipe, life);
        FreshCity was = null, now = null;
        double without = Took(() => was = Laid(false)), with = Took(() => now = Laid(true));
        var living = now.read.living.living;
        GrownLand lived = null;
        double alone = Took(() => new LivingLand(now.read)), changed = Took(() => lived = LivingChanged.Of(now));
        int dry = living.grows.Count(g => g != Grows.Nothing);
        Console.WriteLine($"\n{recipe.kind} {seed}: grown in {alone:0.00} s, changed in {changed:0.00} s; the city {without:0.0} s without, {with:0.0} s with; {string.Join(", ", living.grows.Where(g => g != Grows.Nothing).GroupBy(g => g).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {100f * g.Count() / dry:0}%"))}");
        Console.WriteLine($"  {living.trees.Count} old, {living.beasts.tracks.Count} tracks {living.beasts.tracks.Sum(t => Living.Length(t.line)):0} m, {string.Join(", ", living.beasts.places.GroupBy(p => p.haunt).Select(g => $"{g.Key} {g.Count()}"))}; kept {lived.Bytes / 1024} KB, {string.Join(", ", lived.stood.GroupBy(s => s.kind).Select(g => $"{g.Count()} {g.Key}"))}");
        Console.WriteLine($"  homes {was.plots.Houses} to {now.plots.Houses}, streets {was.level.ways.Sum(w => w.Length):0} to {now.level.ways.Sum(w => w.Length):0} m; " + string.Join(", ", new[] { ("landing", was.districts.quay, now.districts.quay), ("market", was.districts.market, now.districts.market), ("great", was.districts.great, now.districts.great), ("works", was.districts.works, now.districts.works), ("fields", was.districts.fields, now.districts.fields) }.Select(m => $"{m.Item1} {(m.Item3 - m.Item2).magnitude:0}")));
        var answers = LivingAnswers.Of(now, was);
        Console.WriteLine($"  answers {answers.Count(a => a.Moved)} of {answers.Count}");
        foreach (var a in answers) Console.WriteLine($"  * {a.Said} eye {Eye(now, a.at)} above {Above(now, a.at)} [{(a.moved == LivingAnswers.New ? "not there without" : a.Moved ? $"{a.moved:0} m from where it lay without" : "there without it too")}]");
        foreach (var (name, city) in new[] { ("was", was), ("now", now) })
        {
            var promises = new CityPromises(city);
            Console.WriteLine($"  {name}: {promises.all.Count(p => p.Kept)} of {promises.all.Count} kept, wrong {promises.Wrong}; {string.Join("; ", promises.all.Where(p => !p.Kept).Select(p => $"{p.name} {p.wrong.Count}: {p.wrong[0]}"))}");
        }
        LifePair.Written(folder, seed, was, now, lived);
        var kept = CityRecipes.TownsKept().Where(t => t.file.StartsWith(recipe.kind + "-", StringComparison.Ordinal)).Select(t => CityRecipes.KeptTown(recipe.kind, Path.GetFileNameWithoutExtension(t.file).Substring(recipe.kind.Length + 1))).ToList();
        if (kept.Count == 0) return;
        List<FreshTown> before = CityTowns.Lay(was, kept, seed), after = null;
        double towns = Took(() => after = CityTowns.Lay(now, kept, seed));
        Console.WriteLine($"  towns in {towns:0.0} s; without life {string.Join(", ", before.Select(t => $"{t.recipe.name} {t.laid.plots.Houses}"))}; {string.Join("; ", now.Plan.absent)}");
        foreach (var t in after)
        {
            var twin = before.Find(o => o.recipe.name == t.recipe.name);
            var its = LivingAnswers.Of(t.laid, twin?.laid ?? was);
            Console.WriteLine($"  {t.recipe.name}: {t.laid.plots.Houses} homes, {(twin == null ? "not there without" : $"{(twin.site.at - t.site.at).magnitude:0} m from where it lay without")}, answers {its.Count(a => a.Moved)} of {its.Count}, wrong {new CityPromises(t.laid).Wrong}");
            foreach (var a in its) Console.WriteLine($"    * {a.Said} eye {Eye(t.laid, a.at)}");
        }
    }
}
