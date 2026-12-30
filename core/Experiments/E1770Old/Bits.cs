// The print of every worn island near home in a few worlds and the milliseconds each part takes (#1770): `bits <from world> <to world> <islands a world>`, run by .NET and by Mono and set side by side, for the land is to be the same on every machine to the bit.
using System;
using System.Diagnostics;
using System.Linq;

public static class Bits
{
    public static void Said(int from, int to, int each)
    {
        double wear = 0.0, was = 0.0, now = 0.0, worst = 0.0;
        int many = 0;
        for (int seed = from; seed <= to; seed++)
        {
            IslandWorld.Current.OldLand = true;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var w = WorldSites.Make(seed, placed);
            foreach (var p in placed.Where(p => p.recipe.Years > 0).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(each))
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
