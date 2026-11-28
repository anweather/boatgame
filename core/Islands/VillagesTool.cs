// The island tool's `villages [seed] [count]` (K35): the home village (HutPlan.Huts huts, the economy's Village) and the first villages and farmsteads of the island maker's sites on a seed's squares (their houses the site's rooms), each one's people by the economy before K35 (a village 36 to 48, a small village 14 to 24, a farmstead 4 to 8) and after (Settlement.PeopleOf: 9 to 12, 7 to 12, 4 to 8), people a hut before and after, and what the economy counts them for (Settlement.Counted); a markdown table on the standard output.
using System;
using System.Collections.Generic;

public static class VillagesTool
{
    static readonly (SettlementKind kind, int from, int to)[] Before = { (SettlementKind.Farmstead, 4, 8), (SettlementKind.SmallVillage, 14, 24), (SettlementKind.Village, 36, 48) };

    static int PeopleBefore(int seed, int place, SettlementKind kind)
    {
        var r = Array.Find(Before, b => b.kind == kind);
        return r.from + Math.Min(r.to - r.from, (int)(Seeded.Unit(seed, place, 41) * (r.to - r.from + 1)));
    }

    static void Row(int seed, string name, int place, SettlementKind kind, int huts)
    {
        int before = PeopleBefore(seed, place, kind), after = Settlement.PeopleOf(seed, place, kind);
        var s = new Settlement(place, kind, after, new string[0], new string[0]);
        Console.WriteLine($"| {name} | {kind} | {huts} | {before} | {before / (float)Math.Max(1, huts):0.0} | {after} | {after / (float)Math.Max(1, huts):0.0} | {s.CountsFor} | {s.Counted} |");
    }

    public static int Run(string[] args)
    {
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1, count = args.Length > 2 ? int.Parse(args[2]) : 10;
        var ws = WorldSites.Make(seed, (i, j) => IslandPlan.For(seed, i, j) != null);
        Console.WriteLine("| village | the economy's kind | huts | people before | a hut before | people after | a hut after | each counted for | the economy counts |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
        Row(seed, "home (0, 0)", IslandRecipe.Key(0, 0), SettlementKind.Village, HutPlan.Huts);
        int found = 0;
        for (int ring = 1; ring < 20 && found < count; ring++)
            for (int j = -ring; j <= ring && found < count; j++)
                for (int i = -ring; i <= ring && found < count; i++)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != ring || IslandPlan.For(seed, i, j) == null) continue;
                    var shape = IslandMaker.Fitted(IslandRecipe.Roll(seed, i, j), out _);
                    var plan = IslandMaker.Settle(shape, ws.GrantOf(i, j));
                    foreach (var site in plan.sites)
                    {
                        if (found >= count) break;
                        var kind = site.type.id == "village" ? SettlementKind.SmallVillage : site.type.id == "farmstead" ? SettlementKind.Farmstead : (SettlementKind?)null;
                        if (kind == null) continue;
                        Row(seed, $"{site.type.name} on ({i}, {j})", IslandRecipe.Key(i, j), kind.Value, Math.Max(1, site.rooms));
                        found++;
                    }
                }
        return 0;
    }
}
