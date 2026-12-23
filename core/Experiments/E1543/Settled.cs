// The grown ridges as the game would lay them (#1543), over many seeds' high islands: each island fitted and settled with -worn-islands off and on, its checks, landings, sites, ways and the steepness under them set side by side, the ring round the shore compared, and how near any of the tree's choices comes to a rounding.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Settled
{
    sealed class One
    {
        public string line, sites;
        public bool same, fit;
        public int landings, ways, metres, steep, siteCount, laid, joined, streams;
        public IslandShape shape;
    }

    public static void Run(int from, int to, int each, bool settle, bool readings)
    {
        var work = new List<(PlacedIsland p, SiteGrant grant)>();
        int cities = 0;
        WornIslands.On = true;
        for (int seed = from; seed <= to; seed++)
        {
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var ws = WorldSites.Make(seed, placed);
            int seen = seed;
            foreach (var p in placed)
            {
                if (!WornIslands.Wears(p.recipe)) continue;
                if (ws.GrantOf(p) == SiteGrant.City) cities++;
                else if (seen++ % each == 0) work.Add((p, ws.GrantOf(p)));
            }
        }
        var halves = new One[2][];
        foreach (int on in new[] { 0, 1 })
        {
            WornIslands.On = on == 1;
            var half = halves[on] = new One[work.Count];
            Parallel.For(0, work.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k => half[k] = Make(work[k].p.recipe, work[k].grant, settle));
        }
        var off = halves[0];
        var worn = halves[1];
        int n = work.Count;
        Console.WriteLine($"seeds {from} to {to}: {n} high islands that wear (one in {each}{(settle ? ", settled" : ", fitted alone")}), and {cities} more that hold a city");
        Console.WriteLine($"the same recipe fitted on {Enumerable.Range(0, n).Count(k => off[k].line == worn[k].line)}; settled and fit: off {off.Count(o => o.fit)}, worn {worn.Count(o => o.fit)}; landings off {off.Sum(o => o.landings)}, worn {worn.Sum(o => o.landings)}, fewer on {Enumerable.Range(0, n).Count(k => worn[k].landings < off[k].landings)}, none on {worn.Count(o => o.landings == 0)}");
        foreach (var (name, half) in new[] { ("off", off), ("worn", worn) })
        {
            Console.WriteLine($"{name}: {half.Sum(o => o.siteCount)} sites, {half.Sum(o => o.laid)} of them with a way to them; {half.Sum(o => o.ways)} ways {half.Sum(o => (long)o.metres) / 1000} km long, {half.Sum(o => (long)o.steep)} m of them steeper than a walk ({100.0 * half.Sum(o => (long)o.steep) / Math.Max(1, half.Sum(o => (long)o.metres)):0.0}%); islands with no way {half.Count(o => o.ways == 0)}");
        }
        if (settle && !readings) return;
        double ring = 0, near = double.MaxValue;
        int moved = 0;
        var gate = new object();
        Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            if (off[k].line != worn[k].line) return;
            var a = off[k].shape;
            var b = worn[k].shape;
            float reach = a.recipe.OwnLandReach + 20f;
            double most = 0, close = double.MaxValue;
            bool differs = false;
            for (float y = -reach; y < reach; y += 6f)
                for (float x = -reach; x < reach; x += 6f)
                {
                    var p = new Vector2(x, y);
                    float inland = a.Inland(p, out _), gap = Mathf.Abs(a.Natural(p) - b.Natural(p));
                    if (inland < WornIslands.RingFrom) most = Math.Max(most, gap);
                    else if (gap > 1f) differs = true;
                }
            for (int across = 24; across <= 384; across *= 2)
                for (int c = 0; c < across * across; c++)
                {
                    float cell = 2f * reach / across;
                    close = Math.Min(close, Math.Abs(a.Inland(new Vector2((c % across + 0.5f) * cell - reach, (c / across + 0.5f) * cell - reach), out _) - a.recipe.radius * 0.02f));
                }
            lock (gate)
            {
                ring = Math.Max(ring, most);
                near = Math.Min(near, close);
                if (differs) moved++;
            }
        });
        Console.WriteLine($"the ring within {WornIslands.RingFrom} m of the shore moved by {ring} m at most; the ground inside by over a metre on {moved} islands; the nearest any grid cell of the tree stands to being land or not: {near:0.0000000} m");
        for (int k = 0; k < n; k++)
        {
            if (off[k].fit && !worn[k].fit) Console.WriteLine("  unfit worn: " + worn[k].line);
            if (off[k].ways > 0 && worn[k].ways == 0) Console.WriteLine("  its ways lost: " + worn[k].line);
        }
        if (!readings) return;
        foreach (var (name, half) in new[] { ("off", off), ("worn", worn) })
        {
            var read = new Reading[n];
            Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
            {
                float reach = half[k].shape.recipe.OwnLandReach + 20f;
                read[k] = Reading.Of(Relief.Of(half[k].shape.Natural, reach, Mathf.Max(3f, reach / 200f)));
                var eight = Relief.Of(half[k].shape.Natural, reach, 8f);
                var s = new Streams(new Flood(eight.h, eight.width, eight.height, 8f), 20000f);
                half[k].streams = s.all.Count;
                half[k].joined = s.all.Count(x => x.joins);
            });
            float Mid(Func<Reading, float> f) => read.Select(f).OrderBy(x => x).ElementAt(n / 2);
            Console.WriteLine($"{name}: relief (median) {Mid(r => r.relief[0]) * 100:0.0} / {Mid(r => r.relief[1]) * 100:0.0} / {Mid(r => r.relief[2]) * 100:0.0}; spread {Mid(r => r.spread):0.00}; streams from 0.2% of the land joining {Mid(r => r.joinedShare) * 100:0}%; from 0.02 km2 {half.Sum(o => o.joined)} of {half.Sum(o => o.streams)} join; land over 0.7 steep {Mid(r => r.steep) * 100:0}%");
        }
    }

    public static void Ways(IslandRecipe r)
    {
        foreach (bool wears in new[] { false, true })
        {
            var shape = new IslandShape(r, wears);
            var plan = IslandMaker.Settle(shape, SiteGrant.None);
            Console.WriteLine($"{(wears ? "worn" : "off")}: {IslandCheck.Landings(shape).Count} landings, {shape.ways.Count} ways: {string.Join("; ", shape.ways.Select(w => $"{w.kind} of {w.points.Count}"))}");
            foreach (var l in IslandCheck.Landings(shape)) Console.WriteLine($"  landing {l.bearing:0} arc {l.arc:0} at {l.shore}");
            foreach (var s in plan.sites) Console.WriteLine($"  site {s.type.id} at {s.at}, {shape.Natural(s.at):0} m up; nearest landing {IslandCheck.Landings(shape).Min(l => (l.shore - s.at).magnitude):0} m off");
        }
    }

    static One Make(IslandRecipe r, SiteGrant grant, bool settle)
    {
        var shape = IslandMaker.Fitted(r, out _);
        var o = new One { line = shape.recipe.Line() + " seed " + shape.recipe.seed, shape = shape };
        var plan = settle ? IslandMaker.Settle(shape, grant) : new IslandSites();
        o.fit = IslandCheck.Fit(shape);
        o.landings = IslandCheck.Landings(shape).Count;
        o.siteCount = plan.sites.Count;
        o.laid = plan.sites.Count(s => shape.ways.Any(w => w.points.Any(q => (new Vector2(q.x, q.z) - s.at).magnitude < Mathf.Max(12f, s.type.radius))));
        foreach (var w in shape.ways)
        {
            if (w.kind == WayKind.Bridge) continue;
            o.ways++;
            for (int k = 1; k < w.points.Count; k++)
            {
                var a = new Vector2(w.points[k - 1].x, w.points[k - 1].z);
                var b = new Vector2(w.points[k].x, w.points[k].z);
                float run = (b - a).magnitude;
                if (run < 1e-3f) continue;
                for (float s = 0f; s < run; s += 1f)
                {
                    var at = a + (b - a) / run * s;
                    o.metres++;
                    if (Mathf.Abs(shape.Height(at + (b - a) / run * 0.5f) - shape.Height(at - (b - a) / run * 0.5f)) > HillPath.Walkable) o.steep++;
                }
            }
        }
        return o;
    }
}
