// The island tool's `villages [seed] [count]` (K35): the home village (its plan's nine homes and 24 people, C149, the economy's Village counted as before) and the first villages and farmsteads of the island maker's sites on a seed's squares (their houses the site's rooms), each one's people before K35 (the economy's count, Settlement.CountOf, which it keeps: a village 36 to 48, a small village 14 to 24, a farmstead 4 to 8) and after (Settlement.PeopleOf: a quarter, a half and all of it, 9 to 12, 7 to 12, 4 to 8), and people a hut before and after; a markdown table on the standard output.
using System;
using System.Collections.Generic;

public static class VillagesTool
{
    static void Row(int seed, string name, int place, SettlementKind kind, int huts, int people = 0)
    {
        int before = Settlement.CountOf(seed, place, kind), after = people > 0 ? people : Settlement.PeopleOf(seed, place, kind);
        Console.WriteLine($"| {name} | {kind} | {huts} | {before} | {before / (float)Math.Max(1, huts):0.0} | {after} | {after / (float)Math.Max(1, huts):0.0} | {Settlement.CountsTimes[(int)kind]} | {before} |");
    }

    public static int Run(string[] args)
    {
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1, count = args.Length > 2 ? int.Parse(args[2]) : 10;
        var ws = WorldSites.Make(seed, (i, j) => IslandPlan.For(seed, i, j) != null);
        Console.WriteLine("| village | the economy's kind | huts | people before | a hut before | people after | a hut after | the economy counts a person for | the economy counts |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
        Row(seed, "home (0, 0)", IslandRecipe.Key(0, 0), SettlementKind.Village, HomeVillageData.Huts.Length - 1, Settlement.HomeVillagePeople);
        int found = 0;
        for (int ring = 1; ring < 20 && found < count; ring++)
            for (int j = -ring; j <= ring && found < count; j++)
                for (int i = -ring; i <= ring && found < count; i++)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != ring || IslandPlan.For(seed, i, j) == null) continue;
                    var (shape, plan) = IslandsKeptInTheCore.For(seed, i, j, ws.GrantOf(i, j));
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
