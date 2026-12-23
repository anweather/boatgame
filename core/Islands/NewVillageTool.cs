// The new village on the new home (S09): `new-village table <from> <to>` prints a row a seed: what was laid, how many tries, what is left out and what is at fault; `new-village trial <count>` the same on made islands of several kinds, in seconds and with no world searched; `new-village rising` the day each thing is whole for four crews; `new-village marks <seed>` where things stand in the kit bench's scene (NewVillageScene); `new-village life` the day each thing of the new home's life comes, for four crews, and where on the Door.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class NewVillageTool
{
    static readonly CultureInfo c = CultureInfo.InvariantCulture;

    public static NewHome HomeOf(int seed) => NewHome.Of(seed, IslandWorld.Current.HandMade(seed));

    static readonly string[] Kinds = { "palms", "downs", "thorn", "birdmount", "mangrove", "cone", "jungle", "moor" };

    public static NewHome Made(int k)
    {
        var found = Biomes.All.Where(b => Kinds.Contains(b.id)).ToArray();
        var recipe = IslandRecipe.Of(found[k % found.Length], 4100 + k, IslandScale.Large);
        var shape = IslandMaker.Fitted(recipe, out _);
        var home = NewHome.On(shape, null, k + 1);
        if (home == null) return null;
        shape.kept = home.ground.Kept();
        var sites = IslandMaker.Settle(shape, SiteGrant.None);
        return NewHome.On(shape, sites, k + 1);
    }

    public static int Run(string[] args)
    {
        IslandWorld.Current.GrowHome(true);
        string what = args.Length > 1 ? args[1] : "table";
        int N(int k, int or) => args.Length > k ? int.Parse(args[k], c) : or;
        if (what == "trial") return Table(Enumerable.Range(0, N(2, 24)).ToArray(), Made);
        if (what == "table") return Table(Enumerable.Range(N(2, 1), N(3, 5) - N(2, 1) + 1).ToArray(), HomeOf);
        if (what == "rising") return Rising();
        if (what == "marks") return Marks(N(2, 3));
        if (what == "life") return Life();
        return 1;
    }

    static int Marks(int seed)
    {
        var scene = seed == 0 ? NewVillageScene.Of(NewVillageScene.Prefix + NewVillageScene.Door + ":0") : new NewVillageScene(seed, 0.0, "brings timber");
        var v = scene.plan.village;
        void Say(string what, Vector2 p) => Console.WriteLine(string.Format(c, "{0}: {1:0.0},{2:0.0} at {3:0.0} m", what, (p + scene.shift).x, (p + scene.shift).y, v.Ground(p)));
        Say("fire", v.site.middle);
        Say("landing", scene.home.landing.shore);
        Say("anchorage", scene.home.anchorage.at);
        Say("camp", scene.plan.camp.fire);
        Say("camp's front", scene.plan.camp.fire + HomeVillageSite.Compass(scene.plan.camp.facing) * 10f);
        foreach (var h in v.huts) Say(h.name, h.at);
        foreach (var p in v.pieces) if (p.keep > 0f) Say(p.name, p.at);
        return 0;
    }

    public const int LoadsBrought = 6, TimberALoad = 4;

    public static RisingDeeds Crew(string kind)
    {
        const double day = 1200.0;
        var d = new RisingDeeds();
        if (kind == "two crossings") d.Land(0.0, 0b010000111).Land(3.0 * day, 0b110111000);
        else if (kind.StartsWith("only the elders")) d.Land(0.0, 1 << HomeVillageData.Elders | 1 << HomeVillageData.FisherFamily);
        else d.Land(0.0);
        if (kind != "brings no timber")
            for (int k = 0; k < LoadsBrought; k++) d.Bring((k + 1) * day, TimberALoad);
        if (kind.EndsWith("works")) d.works = 0b1011;
        return d;
    }

    static int Rising()
    {
        const double day = 1200.0, far = 1e7;
        var crews = new[] { "brings timber", "brings no timber", "two crossings", "timber and three works" };
        var all = crews.Select(k => VillageRising.At(far, Crew(k))).ToArray();
        Console.WriteLine("The day each thing is whole, by days since the first landing (a day is 20 minutes of play).");
        Console.WriteLine($"| what rises | {string.Join(" | ", crews)} |");
        Console.WriteLine("|---|" + string.Concat(crews.Select(_ => "---|")));
        string At(VillageRising r, RisingThing like) => r.Thing(like.kind, like.which) is { } t && !double.IsInfinity(t.done) ? (t.done / day).ToString("0.0", c) : "";
        foreach (var t in all[3].things) Console.WriteLine($"| {t.name} | {string.Join(" | ", all.Select(r => At(r, t)))} |");
        Console.WriteLine($"| everyone under a roof | {string.Join(" | ", all.Select(r => (r.things.Where(t => t.kind == RisingKind.Home).Max(t => t.done) / day).ToString("0.0", c)))} |");
        return 0;
    }

    static int Life()
    {
        const double day = 1200.0;
        var plan = NewVillageScene.LaidOnTheDoor.Plan;
        var life = NewHomeLife.On(plan);
        var crews = new[] { "brings timber", "brings no timber", "two crossings", "only the elders and the fishers" };
        var all = crews.Select(k => life.Of(VillageRising.At(120.0 * day, Crew(k), null, plan.places))).ToArray();
        Console.WriteLine($"| what comes | by | why | {string.Join(" | ", crews)} | where |");
        Console.WriteLine("|---|---|---|" + string.Concat(crews.Select(_ => "---|")) + "---|");
        foreach (var p in life.places) Console.WriteLine($"| {p.thing.name} | {p.thing.person} | {p.thing.why} | {string.Join(" | ", all.Select(a => a.Find(n => n.place == p) is { } n ? (n.done / day).ToString("0.0", c) : "never"))} | {p.at.x + 640f:0.0},{p.at.y + 640f:0.0} at {plan.village.Ground(p.at):0.0} m, turned {p.turn:0} |");
        Console.WriteLine($"left out: {string.Join("; ", life.leftOut)}");
        Console.WriteLine("lamps: " + string.Join(" ", life.lamps.Select((l, i) => l is { } at ? $"{i}@{at.x + 640f:0.0},{at.y + 640f:0.0}" : $"{i} none")));
        Console.WriteLine("trails: " + string.Join(" ", life.trails.Select(t => $"{t.kind} {t.line.Length}")) + $"; stumps {life.stumps.Count}; plants {life.plants.Sum(x => x.Count)}");
        return 0;
    }

    static int Table(int[] seeds, Func<int, NewHome> of)
    {
        var rows = new string[seeds.Length];
        Parallel.For(0, seeds.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var home = of(seeds[k]);
            double found = clock.Elapsed.TotalSeconds;
            if (home == null) { rows[k] = $"| {seeds[k]} | no room |"; return; }
            clock.Restart();
            var ground = NewVillage.Ground(home);
            var plan = NewVillage.Lay(ground, 63);
            var v = plan.village;
            float grade = v.ways.Where(w => w.kind != HomeWayKind.Shore).Max(w => WornNet.Steepest(w.line, v.Ground));
            rows[k] = string.Format(c, "| {0} | {1} | {2:0} m | {3} | {4} | {5:0.00} | {6} | {7} | {8} | {9} | {10:0.0} s after {11:0.0} |", seeds[k], home.shape.recipe.biome.id, (v.site.middle - home.landing.shore).magnitude,
                string.Join(" ", v.huts.Select(h => h.raise.ToString()[0])), v.pads.Count == 0 ? "none" : v.pads.Max(p => p.wall).ToString("0.00", c), grade, v.pieces.Count(p => NewVillage.WorkOf(p.kind) >= 0), plan.tries,
                plan.leftOut.Count == 0 ? "none" : string.Join("; ", plan.leftOut), plan.faults.Count == 0 ? "none" : string.Join("; ", plan.faults), clock.Elapsed.TotalSeconds, found);
        });
        Console.WriteLine("| seed | biome | fire from the landing | raised on | highest pad wall | steepest way | works placed | tries | left out | at fault | cost |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var r in rows) Console.WriteLine(r);
        return 0;
    }
}
