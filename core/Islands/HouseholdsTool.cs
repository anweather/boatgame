// The island tool's `households [seed:which ...]` (K34): for each city (by default the 36 of C46 and C47, FurnishingTool.Chosen) its people, its homes and people a home, its homes by how many live there, and from its townsfolk the homes with a child and no grown one, the workplaces nobody works at, the shops kept by their keeper, and the most who work at one workshop row, at one other workplace and at any one place of work but the market, and how many work at their own door; a markdown table on the standard output.
using System;
using System.Collections.Generic;
using System.Linq;

public static class HouseholdsTool
{
    public static int Run(string[] args)
    {
        var chosen = args.Length > 1 ? args.Skip(1).Select(x => (int.Parse(x.Split(':')[0]), x.Split(':')[1])).ToArray() : FurnishingTool.Chosen;
        Console.WriteLine("| city | people | homes | people a home | homes of 1, 2, 3, more | a child and no grown one | workplaces | nobody works at | shops kept by their keeper | the most at one workshop row | the most at one other workplace (not the quay or a landing) | the most at one place of work (the fields and quay too, not the market) | working at their own door |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        int people = 0, homes = 0;
        foreach (var (seed, which) in chosen)
        {
            var (_, _, sites, ws) = CityTool.Settled(seed, which);
            var plan = sites.city;
            int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == plan.theme.id);
            var town = TalkTowns.From(seed, key, plan);
            var folk = Townsfolk.Of(town);
            var byHome = folk.Where(p => p.household >= 0).GroupBy(p => p.household).ToList();
            int Sized(int n) => byHome.Count(gr => n < 4 ? gr.Count() == n : gr.Count() >= n);
            int lone = byHome.Count(gr => gr.Any(p => p.age == AgeBand.Child) && !gr.Any(p => p.age == AgeBand.Grown));
            var places = town.spots.Where(s => Townsfolk.Workplaces.Contains(s.kind)).ToList();
            var at = town.spots.ToDictionary(s => s, s => folk.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child));
            var shops = places.Where(s => s.kind == TalkSpotKind.Shop || s.kind == TalkSpotKind.Inn).ToList();
            var rows = places.Where(s => s.name == "the workshops").ToList();
            var other = places.Where(s => s.kind != TalkSpotKind.Quay && s.name != "the workshops").OrderByDescending(s => at[s]).FirstOrDefault();
            var empty = places.Where(s => at[s] == 0).GroupBy(s => s.name).Select(gr => $"{gr.Count()} {gr.Key}").ToList();
            people += folk.Count;
            homes += town.homes.Count;
            Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {folk.Count} | {town.homes.Count} | {folk.Count / (float)Math.Max(1, town.homes.Count):0.00} | {Sized(1)}, {Sized(2)}, {Sized(3)}, {Sized(4)} | {lone} | {places.Count} | {(empty.Count == 0 ? "none" : string.Join(", ", empty))} | {shops.Count(s => folk.Any(p => p.keeper && p.work == s))} of {shops.Count} | {(rows.Count == 0 ? "-" : rows.Max(s => at[s]).ToString())} | {(other == null ? "-" : $"{at[other]}, {other.name}")} | {town.spots.Where(Townsfolk.Capped).Max(s => at[s])} | {folk.Count(p => p.atDoor)}{(folk.Any(p => p.atDoor) ? " (" + string.Join(", ", folk.Where(p => p.atDoor).GroupBy(p => p.job).OrderByDescending(gr => gr.Count()).Select(gr => $"{gr.Count()} {gr.Key.ToString().ToLowerInvariant()}")) + ")" : "")} |");
        }
        Console.WriteLine();
        Console.WriteLine($"In all: {people} people in {homes} homes, {people / (float)Math.Max(1, homes):0.00} a home (the plan's shares of homes of one, two and three: {string.Join(", ", CityPlans.HouseholdShares)} in a hundred, {CityPlans.HouseholdMean:0.00} a home).");
        return 0;
    }
}
