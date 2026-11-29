// The island tool's `crews [seed:which ...]` (K37): for each city (by default the 36 of C46 and C47, FurnishingTool.Chosen) each big works by the water, its crew against its full crew, how many of its crew work at their own door on a fair first day (their day walks too far) and how many arrive more than a quarter hour after the day's work begins (their walk longer than from waking to work), and how many of working age live within 150, 250 and 350 m of it by the streets; a markdown table on the standard output, then the sums; then (K39) a city a row: of all who work away from home and of the crews, how many arrive more than a quarter hour after the day's work begins; each big works' crew as a share of its full crew, the lowest, the middle and how many are full; the crews' walks from home by the streets, the longest and the middle; and the yard's crew of its full crew and how many of it live in the homes by the yard.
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
        var rows = new List<string>();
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
            rows.Add(Row(seed, plan, town, folk, ways, big, begins, ps));
            crews += cityCrew;
            full += cityFull;
            door += cityDoor;
            late += cityLate;
            filled += cityFilled;
            works += big.Count;
            Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {string.Join("; ", cells)} | {cityCrew} | {cityFull} | {cityDoor} | {cityLate} | {cityFilled} of {big.Count} |");
        }
        Console.WriteLine($"| all {chosen.Length} | | {crews} | {full} | {door} | {late} | {filled} of {works} |");
        Console.WriteLine();
        Console.WriteLine("| city | late, of all at work away from home (of them with the market in their day) | late, of the crews | share of its full crew: lowest | middle | big works full | crews' walk from home, longest m (game hours) | middle m (game hours) | the yard: crew of full | of it living by the yard | homes by the yard |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var row in rows) Console.WriteLine(row);
        return 0;
    }

    static bool Late(Folk folk, Person p, float begins) => folk.Day(p, 0).parts.FirstOrDefault(x => x.doing == Doing.Work && !x.Walking) is DayPart w && w.from > begins + 0.25f;

    static float Middle(List<float> v) => v.Count == 0 ? 0f : v.OrderBy(x => x).ElementAt((v.Count - 1) / 2);

    static string Row(int seed, CityPlan plan, TalkTown town, Folk folk, TownWays ways, List<TalkSpot> big, float begins, PeopleSettings ps)
    {
        var away = folk.people.Where(p => p.work != null && !p.atDoor && p.age != AgeBand.Child && p.home != null && folk.Day(p, 0).thrift < DayPlanner.DoorWork && folk.Day(p, 0).parts.Exists(x => x.doing == Doing.Work && x.Walking == false && x.spot == p.work)).ToList();
        var crew = away.Where(p => big.Contains(p.work)).ToList();
        var shares = big.Select(s => folk.people.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child) / (float)Townsfolk.CrewOf(town, s, ps)).ToList();
        int fullCount = big.Count(s => folk.people.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child) >= Townsfolk.CrewOf(town, s, ps));
        var walks = crew.Select(p => ways.Metres(p.work, p.home.at)).Where(x => !float.IsInfinity(x)).ToList();
        var hours = crew.Select(p => DayPlanner.WalkHours(folk, p.home.at, p.work.at)).ToList();
        string Walk(float m) => $"{m:0} ({m / ps.MetresAnHour:0.00})";
        var yard = big.FirstOrDefault(s => s.kind == TalkSpotKind.Yard);
        string yardCrew = "-", byYard = "-";
        if (yard != null)
        {
            var at = folk.people.Where(p => p.work == yard && !p.atDoor && p.age != AgeBand.Child).ToList();
            yardCrew = $"{at.Count} of {Townsfolk.CrewOf(town, yard, ps)}";
            byYard = $"{at.Count(p => p.home != null && p.home.byYard)}";
        }
        int yardHomes = town.homes.Count(h => h.byYard);
        int lateMarket = away.Count(p => Late(folk, p, begins) && DayPlanner.MarketInTheDay(folk, p, 0));
        return $"| {seed} {plan.theme.id} {plan.name} | {away.Count(p => Late(folk, p, begins))} of {away.Count} ({lateMarket} with the market in their day) | {crew.Count(p => Late(folk, p, begins))} of {crew.Count} | {100f * (shares.Count > 0 ? shares.Min() : 0f):0}% | {100f * Middle(shares):0}% | {fullCount} of {big.Count} | {(walks.Count > 0 ? Walk(walks.Max()) : "-")} | {Walk(Middle(walks))} | {yardCrew} | {byYard} | {yardHomes} |";
    }
}
