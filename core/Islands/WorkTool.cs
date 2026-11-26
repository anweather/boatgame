// The workplaces' tool line (C37): `workplaces [seed:which ...]` lays each studied great city and prints, a city a row, its street-corner signs, its workplaces (the distinct places its people work at), the share of the working grown who work at their own door on a fair day, the game hours a person walks a day (the mean and the most) and the middle walk's ratio between two doors.
using System;
using System.Linq;

public static class WorkTool
{
    public const int Day = 3;

    static void Sources(CityPlan plan)
    {
        var net = new CityNetwork(plan);
        var doors = plan.plots.Where(p => p.type.zone == CityZone.Dwelling).ToList();
        int n = doors.Count, sources = (int)Math.Ceiling(Math.Sqrt(CityNetwork.Pairs));
        var all = net.DoorRatios();
        for (int i = 0; i < sources; i++)
        {
            var d = doors[(int)((long)i * n / sources)];
            Console.WriteLine($"  source {i}: {d.type.name} at {(d.at - plan.centre).magnitude:0} m from the centre, floor {d.floor:0} m, quarter {d.quarter}");
        }
        Console.WriteLine($"  ratios: " + string.Join(" ", Enumerable.Range(0, 10).Select(k => all[k * all.Count / 10].ToString("0.00"))));
    }

    public static void Run(int[] seeds, string[] which)
    {
        Console.WriteLine("| city | theme | corner signs | workplaces | quay landings | workshops | at their own door | hours walked a day, mean (most) | middle walk's ratio |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
        for (int k = 0; k < seeds.Length; k++)
        {
            var (p, _, sites, _) = CityTool.Settled(seeds[k], which[k]);
            var plan = sites.city;
            var town = TalkTowns.From(seeds[k], p.key, plan);
            var f = new Folk(town);
            int grown = 0, door = 0;
            float most = 0f, sum = 0f;
            foreach (var q in f.people)
            {
                var d = f.Day(q, Day);
                sum += d.WalkHours;
                most = Math.Max(most, d.WalkHours);
                if (q.work == null || q.age == AgeBand.Child) continue;
                grown++;
                if (d.thrift >= DayPlanner.DoorWork) door++;
            }
            if (Environment.GetEnvironmentVariable("CITY_MOST") == "1")
                foreach (var q in f.people.Where(q => f.Day(q, Day).WalkHours > 2.99f))
                {
                    var d = f.Day(q, Day);
                    Console.WriteLine($"  {q.name} {q.job} {q.trade} {q.age} walks {d.WalkHours:0.00} h, thrift {d.thrift}, work {q.work?.name} {(q.work != null && q.home != null ? DayPlanner.WalkHours(f, q.home.at, q.work.at) : 0):0.00} h away; " + string.Join(", ", d.parts.Select(x => $"{x.doing}{(x.spot != null ? "@" + x.spot.name : "")} {x.from:0.00}-{x.to:0.00}")));
                }
            int places = f.people.Where(q => q.work != null).Select(q => q.work).Distinct().Count();
            int corners = plan.signs.Count(s => s.on == "street corner");
            int landings = 1 + plan.quayLandings.Count;
            int shops = plan.plots.Count(x => x.type.workshop);
            if (Environment.GetEnvironmentVariable("CITY_ROWS") == "1")
                foreach (var x in plan.plots.Where(x => x.type.workshop))
                    Console.WriteLine($"  workshop {x.width:0.0} x {x.depth:0.0} at {x.at}: nearest workshop {plan.plots.Where(y => y.type.workshop && y != x).Select(y => (y.at - x.at).magnitude).DefaultIfEmpty(999f).Min():0.0} m, nearest plot {plan.plots.Where(y => y != x).Select(y => (y.at - x.at).magnitude).Min():0.0} m ({plan.plots.Where(y => y != x).OrderBy(y => (y.at - x.at).magnitude).First().type.name})");
            var ratios = new CityNetwork(plan).DoorRatios();
            if (Environment.GetEnvironmentVariable("CITY_DOORS") == "1") Sources(plan);
            Console.WriteLine($"| {plan.name} (seed {seeds[k]}) | {plan.theme.id} | {corners} | {places} | {landings} | {shops} | {door} of {grown} ({100f * door / Math.Max(1, grown):0}%) | {sum / Math.Max(1, f.people.Count):0.00} ({most:0.00}) | {CityNetwork.Middle(ratios):0.000} |");
        }
    }
}
