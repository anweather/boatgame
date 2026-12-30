// The print of every worn island near home in a few worlds and the milliseconds each part takes (#1770): `bits <from world> <to world> <islands a world>`, run by .NET and by Mono and set side by side, for the land is to be the same on every machine to the bit.
using System;
using System.Diagnostics;
using System.Linq;

public static class Bits
{
    public static void Said(int from, int to, int each, bool great)
    {
        double wear = 0.0, was = 0.0, now = 0.0, worst = 0.0;
        int many = 0;
        for (int seed = from; seed <= to; seed++)
        {
            IslandWorld.Current.OldLand = true;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var w = WorldSites.Make(seed, placed);
            foreach (var p in placed.Where(p => p.recipe.Years > 0 && p.recipe.form == Landform.Valleys == great).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(each))
            {
                double a = Ms(() => OldOf(p.recipe)), b = Ms(() => IslandMaker.Settle(IslandMaker.Fitted(p.recipe.Young(), out _), w.GrantOf(p))), c = Ms(() => IslandMaker.Settle(IslandMaker.Fitted(p.recipe.Copied(), out _), w.GrantOf(p)));
                Console.WriteLine($"{seed} {p.key} {p.recipe.biome.id} {p.recipe.form} {p.recipe.radius:0} {OldOf(p.recipe).Print:x8}");
                double young = Ms(() => SitePlanner.Plan(IslandMaker.Fitted(p.recipe.Young(), out _), w.GrantOf(p))), old = Ms(() => SitePlanner.Plan(IslandMaker.Fitted(p.recipe, out _), w.GrantOf(p)));
                if (c - b > 500.0) Console.Error.WriteLine($"{seed} {p.key} {p.recipe.biome.id} {p.recipe.radius:0}: wear {a:0}, today {b:0}, worn {c:0}, planned today {young:0}, planned worn {old:0}");
                (wear, was, now, worst, many) = (wear + a, was + b, now + c, Math.Max(worst, c - b), many + 1);
            }
        }
        Console.Error.WriteLine($"{many} islands: the wearing {wear / many:0} ms, settled {was / many:0} ms today and {now / many:0} ms worn, the most more {worst:0} ms");
    }

    public static void Cost(string[] which)
    {
        foreach (var said in which)
        {
            var w = said.Split(':');
            int seed = int.Parse(w[0]);
            IslandWorld.Current.OldLand = true;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var sites = WorldSites.Make(seed, placed);
            var p = placed.Find(x => x.key == int.Parse(w[1]));
            for (int turn = 0; turn < 2; turn++)
            {
                var r = p.recipe.Copied();
                double shore = Ms(() => r.OldShore()), know = Ms(() => YoungLand.Know(r));
                var asked = OldLandKind.Of(r.biome).Asked(r);
                LongAges ages = null;
                StreamBeds beds = null;
                double old = Ms(() => new OldLand(r, asked, r.First, out ages, out beds)), age = Ms(() => new LongAges(asked)), bed = Ms(() => new StreamBeds(ages, OldLand.StreamFrom)), whole = Ms(() => beds.Whole());
                var h = Array.ConvertAll(ages.ground, g => g / OldLand.Metre);
                double floors = Ms(() => new ValleyFloors(h, asked.wide, asked.cell / 256.0, beds, r.seed)), lakes = Ms(() => new OldLakes(h, asked.holds, asked.wide, asked.cell / 256.0, beds, r.seed)), outlets = Ms(() => new OldOutlets(h, asked.wide, asked.cell / 256.0, new()));
                var fitted = IslandMaker.Fitted(r, out _);
                double plan = Ms(() => SitePlanner.Plan(fitted, sites.GrantOf(p))), work = Ms(() => IslandMaker.Settle(fitted, sites.GrantOf(p))) - plan;
                var today = IslandMaker.Fitted(p.recipe.NeverWorn(), out _);
                double planned = Ms(() => SitePlanner.Plan(today, sites.GrantOf(p))), worked = Ms(() => IslandMaker.Settle(today, sites.GrantOf(p))) - planned;
                string Parts(IslandShape on)
                {
                    IslandSites laid = null;
                    double water = Ms(() => HillWater.Lay(on, true)), all = Ms(() => laid = SitePlanner.Plan(on, sites.GrantOf(p)));
                    double work = Ms(() => IslandMaker.Work(on, laid)), tread = Ms(() => IslandMaker.Trodden(on, laid)), fit = Ms(() => IslandCheck.Fit(on)), heights = Ms(() => { for (int k = 0; k < 100000; k++) on.Height(new UnityEngine.Vector2(k % 317 * 5f - 800f, k / 317 * 5f - 800f)); });
                    return $"hill water {water:0} ({on.Water.lakes.Count} lakes), plan {all:0}, work {work:0}, tread {tread:0}, one fit {fit:0}, 100,000 heights {heights:0}";
                }
                if (turn > 0) Console.WriteLine($"  new: {Parts(IslandMaker.Fitted(r, out _))}\n  today: {Parts(IslandMaker.Fitted(p.recipe.NeverWorn(), out _))}");
                if (turn > 0) Console.WriteLine($"{said} {r.biome.id} {r.radius:0} wide {asked.wide}: shore {shore:0}, know {know:0}, old land {old:0} (ages {age:0}, beds {bed:0}, bedded {whole:0}, floors {floors:0}, lakes {lakes:0}, outlets {outlets:0}); plan {plan:0} (today {planned:0}), laid {work:0} (today {worked:0}); rivers {fitted.rivers.Count}");
            }
        }
    }

    static OldLand OldOf(IslandRecipe of)
    {
        var r = of.Copied();
        YoungLand.Know(r);
        return r.Old();
    }

    static double Ms(Action what)
    {
        var self = Process.GetCurrentProcess();
        var before = self.TotalProcessorTime;
        what();
        self.Refresh();
        return (self.TotalProcessorTime - before).TotalMilliseconds;
    }
}
