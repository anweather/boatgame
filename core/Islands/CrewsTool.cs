// The island tool's `crews [seed:which ...]` (K37): for each city (by default the 36 of C46 and C47, FurnishingTool.Chosen) each big works by the water, its crew against its full crew, how many of its crew work at their own door on a fair first day (their day walks too far) and how many arrive more than a quarter hour after the day's work begins (their walk longer than from waking to work), and how many of working age live within 150, 250 and 350 m of it by the streets; a markdown table on the standard output, then the sums.
using System;
using System.Collections.Generic;
using System.Linq;

public static class CrewsTool
{
    static readonly float[] Rings = { 150f, 250f, 350f };

    public static int Run(string[] args)
    {
        var chosen = args.Skip(1).Select(x => (int.Parse(x.Split(':')[0]), x.Split(':')[1])).ToArray();
        if (chosen.Length == 0) chosen = FurnishingTool.Chosen;
        var ps = PeopleSettings.Default;
        Console.WriteLine($"Walk to the big works: {ps.crewWalkMetres:0} m by the streets; a day walks at most {ps.mostWalkHours:0.##} game hours, {ps.mostWalkHours * ps.farWalkShare:0.##} for a crew at the big works by the water.");
        Console.WriteLine();
        Console.WriteLine("| city | big works: crew of its full crew (at their door on day 0; of working age within 150, 250, 350 m) | crews | full | at their door | late | every big works full |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        int crews = 0, full = 0, door = 0, filled = 0, works = 0, late = 0;
        foreach (var (seed, which) in chosen)
        {
            var (_, _, sites, ws) = CityTool.Settled(seed, which);
            var plan = sites.city;
            int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == plan.theme.id);
            var town = TalkTowns.From(seed, key, plan);
            var folk = new Folk(town);
            var ways = new TownWays(new StreetGraph(town, TalkSettings.Default));
            var big = town.spots.Where(s => Townsfolk.Workplaces.Contains(s.kind) && Townsfolk.BigWorks(s)).ToList();
            var cells = new List<string>();
            int cityCrew = 0, cityFull = 0, cityDoor = 0, cityFilled = 0, cityLate = 0;
            float begins = folk.customs.work.Length > 0 ? folk.customs.work[0].from : 0f;
            foreach (var s in big)
            {
                var crew = folk.people.Where(p => p.work == s && !p.atDoor && p.age != AgeBand.Child).ToList();
                int most = Townsfolk.CrewOf(town, s, ps);
                int atDoor = crew.Count(p => folk.Day(p, 0).thrift >= DayPlanner.DoorWork);
                var within = Rings.Select(r => folk.people.Count(p => p.age != AgeBand.Child && p.home != null && ways.Metres(s, p.home.at) <= r));
                cells.Add($"{s.name} {crew.Count} of {most} ({atDoor}; {string.Join(", ", within)})");
                cityCrew += crew.Count;
                cityFull += most;
                cityDoor += atDoor;
                cityLate += crew.Count(p => folk.Day(p, 0).parts.FirstOrDefault(x => x.doing == Doing.Work && !x.Walking) is DayPart w && w.from > begins + 0.25f);
                if (crew.Count >= most) cityFilled++;
            }
            crews += cityCrew;
            full += cityFull;
            door += cityDoor;
            late += cityLate;
            filled += cityFilled;
            works += big.Count;
            Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {string.Join("; ", cells)} | {cityCrew} | {cityFull} | {cityDoor} | {cityLate} | {cityFilled} of {big.Count} |");
        }
        Console.WriteLine($"| all {chosen.Length} | | {crews} | {full} | {door} | {late} | {filled} of {works} |");
        return 0;
    }
}
