// The island tool's `households [seed:which ...]` (K34, K35): for each city (by default the 36 of C46 and C47, FurnishingTool.Chosen) its households and people, its homes (buildings) and how many hold more than one household (the most in one, and its storeys), people a household, households of one, two and three, and from its townsfolk the workplaces nobody works at, the shops kept by their keeper, who works at the big works by the water (the quay and its landings, the yard, the works by the water) and the most at one, at the other workplaces and the most at one (the market not counted), and at home (their home craft) and their share of the working; a markdown table on the standard output.
using System;
using System.Collections.Generic;
using System.Linq;

public static class HouseholdsTool
{
    public static int Run(string[] args)
    {
        var chosen = args.Length > 1 ? args.Skip(1).Select(x => (int.Parse(x.Split(':')[0]), x.Split(':')[1])).ToArray() : FurnishingTool.Chosen;
        Console.WriteLine("| city | households | people | homes (buildings) | homes of more than one household (the most in one, its storeys) | people a household | households of 1, 2, 3 | workplaces nobody works at | shops kept by their keeper | working | at the big works by the water (the most at one) | at other workplaces (the most at one) | at home (share of the working) |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        int people = 0, households = 0, buildings = 0, shared = 0, least = int.MaxValue;
        foreach (var (seed, which) in chosen)
        {
            var (_, _, sites, ws) = CityTool.Settled(seed, which);
            var plan = sites.city;
            int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == plan.theme.id);
            var town = TalkTowns.From(seed, key, plan);
            var folk = Townsfolk.Of(town);
            var homes = plan.plots.Where(p => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse).ToList();
            var many = homes.Where(p => p.households != null && p.households.Length > 1).ToList();
            var most = many.OrderByDescending(p => p.households.Length).FirstOrDefault();
            var byHome = folk.Where(p => p.household >= 0).GroupBy(p => p.household).ToList();
            int Sized(int n) => byHome.Count(gr => gr.Count() == n);
            var places = town.spots.Where(s => Townsfolk.Workplaces.Contains(s.kind)).ToList();
            var at = town.spots.ToDictionary(s => s, s => folk.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child));
            var shops = places.Where(s => s.kind == TalkSpotKind.Shop || s.kind == TalkSpotKind.Inn).ToList();
            var empty = places.Where(s => at[s] == 0).GroupBy(s => s.name).Select(gr => $"{gr.Count()} {gr.Key}").ToList();
            var big = places.Where(Townsfolk.BigWorks).ToList();
            var other = town.spots.Where(s => Townsfolk.Capped(s) && !Townsfolk.BigWorks(s)).ToList();
            var bigMost = big.OrderByDescending(s => at[s]).FirstOrDefault();
            var otherMost = other.OrderByDescending(s => at[s]).FirstOrDefault();
            int working = folk.Count(p => p.work != null && p.age != AgeBand.Child), home = folk.Count(p => p.atDoor);
            people += folk.Count;
            households += town.homes.Count;
            buildings += homes.Count;
            shared += many.Count;
            least = Math.Min(least, folk.Count);
            Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {town.homes.Count} | {folk.Count} | {homes.Count} | {many.Count}{(most == null ? "" : $" ({most.households.Length}, {most.storeys} storeys)")} | {folk.Count / (float)Math.Max(1, town.homes.Count):0.00} | {Sized(1)}, {Sized(2)}, {Sized(3)} | {(empty.Count == 0 ? "none" : string.Join(", ", empty))} | {shops.Count(s => folk.Any(p => p.keeper && p.work == s))} of {shops.Count} | {working} | {big.Sum(s => at[s])} ({(bigMost == null ? "-" : $"{at[bigMost]}, {bigMost.name}")}) | {other.Sum(s => at[s])} ({(otherMost == null ? "-" : $"{at[otherMost]}, {otherMost.name}")}) | {home} ({100f * home / Math.Max(1, working):0}%{(home > 0 ? "; " + string.Join(", ", folk.Where(p => p.atDoor).GroupBy(p => Townsfolk.HomeCraftOf(p)?.thing ?? p.job.ToString().ToLowerInvariant()).OrderByDescending(gr => gr.Count()).Select(gr => $"{gr.Count()} {gr.Key}")) : "")}) |");
        }
        Console.WriteLine();
        Console.WriteLine($"In all: {people} people in {households} households in {buildings} homes ({shared} of them holding more than one household), {people / (float)Math.Max(1, households):0.00} a household; the fewest in a city {least} (the plan's shares of households of one, two and three: {string.Join(", ", CityPlans.HouseholdShares)} in a hundred, {CityPlans.HouseholdMean:0.00} a household; at least {CityPlans.LeastHouseholds} households a city).");
        return 0;
    }
}
