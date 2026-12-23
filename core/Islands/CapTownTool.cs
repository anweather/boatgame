using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The cap landing as a town, in numbers and as facts for its maps: `cap-town <folder>` prints each home's walks, how the ways are used at dawn, noon and dusk, how much of the main street is lit and from where the queen cap is seen, and writes town.json and ground.png for tools/kit-bench/town-maps.mjs to draw.
[PlaceTool("cap-town")]
public static class CapTownTool
{
    const float X0 = 128f, Z0 = 72f, Wide = 310f, Deep = 330f, Step = 0.5f;

    public static int Keep(string[] args)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var town = new CapTownMade(() => clock.Elapsed.TotalSeconds);
        Console.WriteLine("made: " + town.took);
        CapTownKept.Write(town, args[1]);
        Console.WriteLine(FormattableString.Invariant($"{args[1]}: {new FileInfo(args[1]).Length / 1e6:0} MB, {clock.Elapsed.TotalSeconds:0.0} s"));
        clock.Restart();
        var opened = new CapTownKept.CapTownOpened(args[1]);
        var again = new CapTownMade(opened, () => clock.Elapsed.TotalSeconds);
        long Corners(CapTownMade t) => t.cells.Sum(c => c.near.Concat(c.rooms).Select(l => l.shape).Concat(c.glows).Concat(c.farGlows).Sum(s => (long)s.vertices.Count));
        Console.WriteLine(FormattableString.Invariant($"read again in {clock.Elapsed.TotalSeconds:0.00} s: {again.took}"));
        float solids = town.cells.Sum(c => c.solidTriangles.Length), kept = again.cells.Sum(c => c.solidTriangles.Length);
        bool same = Corners(town) == Corners(again) && Math.Abs(kept / solids - 1f) < 0.001f && town.light.lamps.Count == again.light.lamps.Count;
        if (!same) Console.WriteLine(FormattableString.Invariant($"NOT the same read again: corners {Corners(town)} and {Corners(again)}, solid corners {solids} and {kept}"));
        return same ? 0 : 1;
    }

    public static int Run(string[] args)
    {
        var p = CapLandingDrawn.Plan;
        var town = new CapTown(p, TestGroundVillages.Plan(CapLanding.Key));
        bool Main(CapStreet w) => w.kind == CapWay.Street;
        bool Lane(CapStreet w) => w.kind is CapWay.Lane or CapWay.Stem or CapWay.Crawl or CapWay.Ring;
        foreach (CapWalk walk in Enum.GetValues(typeof(CapWalk)))
        {
            var (median, worst, whose, over, count) = town.Told(walk);
            Console.WriteLine($"{walk}: {count} homes, median {median:0} m, worst {worst:0} m ({whose}), {over} over 100 m");
        }
        int grown = town.homes.Sum(h => h.works.Length), at = town.homes.Sum(h => h.works.Count(w => w == CapTown.Home));
        Console.WriteLine($"{town.homes.Count} homes, {grown} grown, {town.homes.Sum(h => h.children)} children, {at} work at home; at work: {string.Join(", ", town.homes.SelectMany(h => h.works).GroupBy(w => w).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}"))}");
        var (lit, dark) = town.Lit(Main, 7.5f);
        var (lanes, lanesDark) = town.Lit(Lane, 12.5f);
        Console.WriteLine($"lit: main street {lit * 100f:0}% (longest dark run {dark:0} m), lanes {lanes * 100f:0}% ({lanesDark:0} m)");
        var seen = town.QueenSeen();
        float loops = town.net.ShareInLoops(), gap = town.WidestLampGap(p.ways.Find(w => w.name == CapLanding.StreetName).line, 5f);
        Console.WriteLine($"lamp posts: {town.posts.Count}, the widest gap along Stem Street {gap:0} m");
        Console.WriteLine($"the queen cap is seen from {100f * seen.Count(s => s.seen) / seen.Count:0}% of {seen.Count} places on the ways; {loops * 100f:0}% of the ways' length lies on a loop");
        foreach (PlaceHour hour in Enum.GetValues(typeof(PlaceHour)))
            Console.WriteLine($"{hour}: main street {town.Carried(hour, Main) / town.Carried(hour, _ => true) * 100f:0}% of all the walking; busiest {string.Join(", ", p.ways.Where(w => w.kind != CapWay.Door).OrderByDescending(w => town.Busiest(hour, w)).Take(6).Select(w => $"{w.name} {town.Busiest(hour, w):0}"))}");
        var settlement = TestGroundVillages.Plan(CapLanding.Key);
        foreach (PlaceHour hour in Enum.GetValues(typeof(PlaceHour)))
        {
            var folk = town.Folk(hour, settlement);
            Console.WriteLine($"{hour}: {folk.Count} people about: {string.Join(", ", folk.GroupBy(f => (f.Young ? "child " : "") + f.pose).Select(g => $"{g.Key} {g.Count()}"))}; at each green {string.Join(", ", p.All(CapUse.Green).Select(g => folk.Count(f => Vector2.Distance(new Vector2(f.at.x, f.at.z), g.at) < g.reach + 1f)))}");
        }
        if (args.Length < 2) return 0;
        Directory.CreateDirectory(args[1]);
        Ground(Path.Combine(args[1], "ground.png"));
        float[] P(Vector2 v) => new[] { v.x, v.y };
        var facts = new
        {
            x0 = X0, z0 = Z0, wide = Wide, deep = Deep,
            ways = p.ways.Select(w => new { w.name, kind = w.kind.ToString(), w.half, line = w.line.Select(P).ToArray() }),
            caps = p.caps.Select(c => new { c.name, at = P(c.at), c.reach, c.round }), wild = p.wild.Select(c => new { at = P(c.at), c.reach, c.round }),
            queen = new { at = P(p.QueenAt), reach = CapLandingKit.QueenReach },
            spans = p.spans.Select(s => new[] { s.a.x, s.a.z, s.b.x, s.b.z }),
            buildings = p.buildings.Select(b => new { b.household.name, b.kit, b.household.lived, at = P(b.at), across = P(b.Across), front = P(b.front), b.wide, b.deep, quarter = p.QuarterOf(b.at) }),
            stalls = p.stalls.Select(s => P(s.at)), places = p.places.Select(o => new { use = o.use.ToString(), o.name, at = P(o.at), o.reach }),
            quarters = p.quarters.Select(q => q.name), market = P(CapLanding.MarketAt), marketReach = CapLanding.MarketReach, square = P(CapLanding.Square),
            brook = CapLandingGround.Brook.Select(P), pool = P(CapLandingGround.Pool), stones = CapLandingTown.EdgeStones(p).Select(P), pipe = CapLandingTown.PipeLine().Select(P),
            lights = town.lights.Select(P), seen = seen.Select(s => new { at = P(s.at), s.seen }),
            feet = town.feet.ToDictionary(f => f.Key.ToString(), f => f.Value.Select(e => new[] { town.net.at[e.Key.a].x, town.net.at[e.Key.a].y, town.net.at[e.Key.b].x, town.net.at[e.Key.b].y, e.Value }).ToArray()),
            walks = Enum.GetValues(typeof(CapWalk)).Cast<CapWalk>().Select(w => { var (median, worst, whose, over, count) = town.Told(w); return new { walk = w.ToString(), median = count == 0 ? -1f : median, worst = count == 0 ? -1f : worst, whose, over, count }; }),
            loops, gap, posts = town.posts.Select(P), lit, dark, lanesLit = lanes, queenSeen = seen.Count(s => s.seen) / (float)seen.Count, homes = town.homes.Count, grown, children = town.homes.Sum(h => h.children), atHome = at,
            work = town.homes.SelectMany(h => h.works).GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count()),
        };
        File.WriteAllText(Path.Combine(args[1], "town.json"), JsonSerializer.Serialize(facts));
        return 0;
    }

    static void Ground(string file)
    {
        int w = (int)(Wide / Step), h = (int)(Deep / Step);
        var pic = new Picture(w, h);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = X0 + i * Step, z = Z0 + j * Step, y = CapLandingGround.HeightAt(x, z);
                bool line = Mathf.Floor(y / 2f) != Mathf.Floor(CapLandingGround.HeightAt(x + Step, z) / 2f) || Mathf.Floor(y / 2f) != Mathf.Floor(CapLandingGround.HeightAt(x, z + Step) / 2f);
                var c = y < 0f ? new Color(0.66f, 0.79f, 0.85f) : y < 1.6f ? new Color(0.91f, 0.87f, 0.92f) : new Color(0.945f, 0.925f, 0.885f);
                float dim = y > 0f && line ? 0.93f : 1f;
                pic.Set(i, h - 1 - j, c.r * dim, c.g * dim, c.b * dim);
            }
        pic.Save(file);
    }
}
