// The chalk city laid on one island without its life and with it (#1807), written for lifepair.py to paint side by side, with what moved and why: e1792 life-pair <folder> <seed>.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LifePair
{
    static FreshCity Laid(int seed, bool life)
    {
        var chalk = CityRecipes.Kept("chalk");
        return new FreshCity(Program.Island(seed), Environment.GetEnvironmentVariable("LIFE_WIND") == "game" ? WorldSites.WeatherFrom(WorldSites.GameSeed) : GroundLayers.WeatherFrom(seed), seed, chalk, life);
    }

    static string Marks(FreshCity city, FreshCity now)
    {
        var living = now.read.living;
        bool Followed(FreshWay w, int k) => living.Trod(living.living.Land.CellOf(w.Flat(k))) && w.beaten;
        var kept = living.trees.Select(t => (t.at, on: city.level.ways.Min(w => w.Nearest(t.at, out _) - w.half) < LivingAsked.Roots - 1f || city.plots.all.Any(p => new SquareOblong(p.at, p.front, p.wide, p.deep).Off(t.at) < LivingAsked.Roots - 0.5f), square: city.level.courts.Exists(c => c.kind == Levelled.UnderATree && c.at == t.at)));
        var tracks = city.ways.all.SelectMany(w => Enumerable.Range(1, w.line.Count - 1).Where(k => Followed(w, k) && Followed(w, k - 1)).Select(k => $"[{Maps.P(w.Flat(k - 1))},{Maps.P(w.Flat(k))}]"));
        var fields = city.districts.FieldPatches(0).Select(f => $"[{Maps.N(f.at.x)},{Maps.N(f.at.y)},{Maps.N(f.radius)}]");
        return $"{{\"trees\":[{string.Join(",", kept.Select(t => $"[{Maps.N(t.at.x)},{Maps.N(t.at.y)},{(t.on ? 1 : 0)},{(t.square ? 1 : 0)}]"))}],\"tracks\":[{string.Join(",", tracks)}],\"fields\":[{string.Join(",", fields)}]}}";
    }

    public static void Write(string folder, int seed)
    {
        double began = Program.Spent();
        FreshCity was = Laid(seed, false), now = Laid(seed, true);
        double Took(Action what)
        {
            double from = Program.Spent();
            what();
            return Program.Spent() - from;
        }
        LivingChanged.Of(now);
        double life = Took(() => new LivingLand(now.read)), asked = Took(() => new LivingAsked(now.read.living.living)), changed = Took(() => LivingChanged.Of(now)), without = Took(() => Laid(seed, false)), with = Took(() => Laid(seed, true));
        Console.WriteLine($"  took: what grows and lives {life:0.00} s, asked by the planner {asked:0.00} s, what people changed {changed:0.00} s; the whole city {without:0.00} s without, {with:0.00} s with (what people changed not in it)");
        var lived = LivingChanged.Of(now);
        Written(folder, seed, was, now, lived);
        Console.WriteLine($"  kept: {lived.Bytes / 1024} KB; {string.Join(", ", lived.stood.GroupBy(s => s.kind).Select(g => g.Count() + " " + g.Key))}; {lived.tracks.Count} tracks");
        Console.WriteLine($"seed {seed}: homes {was.plots.Houses} to {now.plots.Houses}, streets {was.level.ways.Sum(w => w.Length):0} to {now.level.ways.Sum(w => w.Length):0} m; both laid in {Program.Spent() - began:0.0} s");
        Vector2 a = Vector2.zero;
        foreach (var (what, from, to) in new[] { ("landing", was.districts.quay, now.districts.quay), ("market", was.districts.market, now.districts.market), ("great house", was.districts.great, now.districts.great), ("works", was.districts.works, now.districts.works), ("fields", was.districts.fields, now.districts.fields), ("gardens", was.districts.Kind(Districts.Gardens).at, now.districts.Kind(Districts.Gardens).at), ("upper town", was.districts.Kind(Districts.Upper).at, now.districts.Kind(Districts.Upper).at) })
            Console.WriteLine($"  {what}: {((to - from).magnitude < 1f ? "where it was" : $"{(to - from).magnitude:0} m")} (on {was.read.living.living?.At(from).ToString() ?? now.read.living.living.At(from).ToString()}, now {now.read.living.living.At(to)})");
        foreach (var w in now.ways.all)
        {
            var o = was.ways.all.Find(x => x.name == w.name);
            float off = o == null ? -1f : w.line.Points.Max(p => o.Nearest(new Vector2(p.x, p.z), out a.x));
            Console.WriteLine($"  {w.name}: {w.Length:0} m, {(o == null ? "new" : $"was {o.Length:0} m, at the most {off:0} m from where it ran")}; {w.why}");
        }
        foreach (var c in now.level.courts.Where(c => c.kind == Levelled.UnderATree)) Console.WriteLine($"  a square under the great tree at {c.at.x:0},{c.at.y:0}: {now.read.living.trees.Find(t => t.at == c.at).why}; {(c.at - now.districts.market).magnitude:0} m from the market");
        foreach (var t in now.read.living.trees.Where(t => now.districts.At(t.at) != null || now.plots.all.Any(p => (p.at - t.at).magnitude < 30f))) Console.WriteLine($"  tree {t.at.x:0},{t.at.y:0} in {now.districts.At(t.at)?.kind ?? "the edge"}: nearest house {now.plots.all.Min(p => new SquareOblong(p.at, p.front, p.wide, p.deep).Off(t.at)):0.0} m, street {now.level.ways.Min(w => w.Nearest(t.at, out _) - w.half):0.0} m; before, house {was.plots.all.Min(p => new SquareOblong(p.at, p.front, p.wide, p.deep).Off(t.at)):0.0} m, street {was.level.ways.Min(w => w.Nearest(t.at, out _) - w.half):0.0} m");
        foreach (var (name, city) in new[] { ("was", was), ("now", now) })
        {
            var promises = new CityPromises(city);
            Console.WriteLine($"  {name}: {promises.all.Count(p => p.Kept)} of {promises.all.Count} promises kept; not {string.Join("; ", promises.all.Where(p => !p.Kept).Select(p => p.name + ": " + p.wrong[0]))}");
        }
    }

    public static void Written(string folder, int seed, FreshCity was, FreshCity now, GrownLand lived)
    {
        foreach (var (name, city) in new[] { ("was", was), ("now", now) })
        {
            string to = Directory.CreateDirectory(Path.Combine(folder, name)).FullName;
            Maps.Write(to, seed, city.ways);
            Maps.Level(to, "7", city.level, city.streets, city.plots);
            Living.Write(to, seed, now.read.living.living);
            File.WriteAllText(to + "/marks.json", Marks(city, now));
            if (city != now) continue;
            var land = now.read.land.worn;
            byte At(int c, Func<LivingHere, float> of) => land.v[c] <= 0f ? (byte)0 : (byte)of(lived.At(land.At(c)));
            File.WriteAllBytes(to + "/grows.u8", Enumerable.Range(0, land.v.Length).Select(c => At(c, h => (int)h.grows)).ToArray());
            File.WriteAllBytes(to + "/left.u8", Enumerable.Range(0, land.v.Length).Select(c => At(c, h => h.left * 255f)).ToArray());
            File.WriteAllText(to + "/lived.json", $"{{\"stood\":[{string.Join(",", lived.stood.Select(s => $"[\"{s.kind}\",{Maps.N(s.at.x)},{Maps.N(s.at.y)}]"))}],\"tracks\":[{string.Join(",", lived.tracks.Select(t => $"[{string.Join(",", t.line.Select(Maps.P))}]"))}]}}");
        }
    }
}
