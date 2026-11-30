// The island tool's `inns [seed:which ...]` (K39): for each city (by default the 36 of FurnishingTool.Chosen and seed 1's Rik) on CrowdTool's fair game day, where its evening is kept, its dusk and bedtime, and at its inn at 19:00, 21:00 and 22:30 the company there (from the people's days), with how many grown live within the inn's evening walk, how many of them go out of an evening and how many come; and (K40) at the great building at the same hours those at its evening, with the inn's regulars and the travellers lodging at it where the evening is kept at the great building; a markdown table on the standard output.
using System;
using System.Collections.Generic;
using System.Linq;

public static class InnsTool
{
    public static readonly float[] Hours = { 19f, 21f, 22.5f };

    public static int Run(string[] args)
    {
        var chosen = args.Skip(1).Select(x => (int.Parse(x.Split(':')[0]), x.Split(':')[1])).ToList();
        if (chosen.Count == 0)
        {
            chosen.AddRange(FurnishingTool.Chosen);
            chosen.Add((1, "bone"));
        }
        int day = CrowdTool.Day;
        Console.WriteLine($"Game day {day}, a fair sky. Company: those whose day has them at the inn's evening (not walking) at the hour.");
        Console.WriteLine();
        Console.WriteLine("| city | evening at | dusk | bed | the inn's company stays to | company 19:00 | 21:00 | 22:30 | grown within the inn's walk | of them out of an evening | come | regulars | lodgers | great building 19:00 | 21:00 | 22:30 |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        var sums = new int[Hours.Length];
        var greatSums = new int[Hours.Length];
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, ws) = CityTool.Settled(seed, which);
            var plan = sites.city;
            int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == plan.theme.id);
            var town = TalkTowns.From(seed, key, plan);
            TalkTowns.Land(town, shape);
            var folk = new Folk(town);
            var c = folk.customs;
            var inn = town.Spot(TalkSpotKind.Inn);
            var ps = folk.settings;
            var counts = Hours.Select(h => inn == null ? 0 : folk.people.Count(p => folk.Day(p, day).PartAt(h) is DayPart part && !part.Walking && part.spot == inn && part.doing == Doing.Gather)).ToArray();
            var great = town.Spot(TalkSpotKind.Great);
            var atGreat = Hours.Select(h => great == null ? 0 : folk.people.Count(p => folk.Day(p, day).PartAt(h) is DayPart part && !part.Walking && part.spot == great && part.doing == Doing.Great)).ToArray();
            for (int k = 0; k < counts.Length; k++)
            {
                sums[k] += counts[k];
                greatSums[k] += atGreat[k];
            }
            int regulars = folk.people.Count(p => !p.lodger && DayPlanner.Regular(folk, p));
            int lodgers = folk.people.Count(p => p.lodger);
            var grown = inn == null ? new List<Person>() : folk.people.Where(p => p.age != AgeBand.Child && p.home != null && (inn.at - p.home.at).magnitude <= ps.innWalkMostHours * ps.MetresAnHour && DayPlanner.WalkHours(folk, p.home.at, inn.at) <= ps.innWalkMostHours).ToList();
            var goers = grown.Where(p => DayPlanner.InnOfAnEvening(folk, p) == inn).ToList();
            int come = inn == null ? 0 : folk.people.Count(p => folk.Day(p, day).parts.Any(x => x.doing == Doing.Gather && x.spot == inn));
            string Clock(float h) => $"{(int)h % 24}:{(int)Math.Round((h - (int)h) * 60f) % 60:00}";
            Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {c.duskWhere} | {Clock(c.duskFrom)} to {Clock(c.duskTo)} | {Clock(c.sleep)} | {(inn != null ? Clock(DayPlanner.InnUntil(folk)) : "-")} | {string.Join(" | ", counts)} | {grown.Count} | {goers.Count} | {come} | {regulars} | {lodgers} | {string.Join(" | ", atGreat)} |");
        }
        Console.WriteLine($"| all {chosen.Count} | | | | | {string.Join(" | ", sums)} | | | | | | {string.Join(" | ", greatSums)} |");
        return 0;
    }
}
