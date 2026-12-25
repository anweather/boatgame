// The island tool's `mainstreet [seed:which ...] [--pieces] [--street <name>] [--near x,y]` (C123, C128): lays each city and prints its main street as a walker takes it from the quay through the harbour square to the market and the great building (CityMainStreet.Measure): its length, the share on the plan's main street, its narrowest, the widest other street, each order's floor, its sides fronted and by shops and works, and its pieces with --pieces, a named street's points with --street and the streets, plots, furniture and areas within 20 m of a point (from the market) with --near x,y; then its gates (CityWalls): each with the streets through it, the gates on no major road, the major roads' crossings of the wall with no gate and the roads out of one gate and back in by another (C138).
using System;
using System.Linq;
using UnityEngine;

public static class MainStreetTool
{
    public static int Run(string[] args)
    {
        bool pieces = args.Contains("--pieces");
        var chosen = args.Skip(1).Where((a, k) => !a.StartsWith("--") && args[k] != "--street" && args[k] != "--near").Select(a => (int.Parse(a.Split(':')[0]), a.Split(':')[1])).ToList();
        if (chosen.Count == 0) chosen.Add((6, "chalk"));
        foreach (var (seed, which) in chosen)
        {
            var (_, _, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (plan == null) { Console.WriteLine($"seed {seed} has no {which} city"); continue; }
            var read = CityMainStreet.Measure(plan);
            var rules = plan.Rules;
            Console.WriteLine($"## {plan.name} ({plan.theme.id}, seed {seed}): the main street, quay to market to {plan.great?.type.name ?? "the market"}");
            Console.WriteLine($"  {read.length:0} m walked, {read.MainShare * 100f:0}% on the main street ({plan.streets.Count(s => s.main)} pieces marked); narrowest {read.narrowest:0.#} m, the widest other street {read.widestOther:0.#} m");
            Console.WriteLine($"  floors: {(rules.Ordered ? string.Join("; ", new[] { rules.mainStreet, rules.street, rules.lane }.Select(o => $"{o.name} {o.floorWord}{(o.half > 0f ? $", {o.half * 2f:0.#} m" : ", by rank")}, fronted by {o.fronts.ToString().ToLowerInvariant()}")) : "by rank (no street order)")}");
            Console.WriteLine($"  fronted {read.FrontedShare * 100f:0}% of {read.measured:0} m of its sides at the building line; shops and works {read.ShopShare * 100f:0}% of that");
            if (pieces)
                foreach (var (s, m) in read.pieces) Console.WriteLine($"    {s.name ?? "(unnamed)"} ({s.rank}{(s.main ? ", main" : "")}{(s.island ? ", the island's" : "")}, {s.way.halfWidth * 2f:0.#} m wide): {m:0} m");
            foreach (var named in args.SkipWhile(a => a != "--street").Skip(1).Take(1))
                foreach (var s in plan.streets.Where(s => s.name == named))
                    Console.WriteLine($"    {s.name} ({s.rank}, {s.kind}{(s.island ? ", the island's" : "")}, {s.Length:0} m): {string.Join(" ", s.way.points.Select(p => $"{p.x - plan.market.x:0},{p.z - plan.market.y:0}"))}");
            foreach (var near in args.SkipWhile(a => a != "--near").Skip(1).Take(1))
            {
                var at = plan.market + new Vector2(float.Parse(near.Split(',')[0], System.Globalization.CultureInfo.InvariantCulture), float.Parse(near.Split(',')[1], System.Globalization.CultureInfo.InvariantCulture));
                foreach (var q in plan.plots.Concat(plan.open).Where(q => (q.at - at).magnitude <= 20f + q.width + q.depth)) Console.WriteLine($"    near: {q.type.name}{(q.row ? " (row)" : "")}{(plan.open.Contains(q) ? " (open plot)" : "")} at {q.at.x - plan.market.x:0.#},{q.at.y - plan.market.y:0.#} facing {q.front.x:0.##},{q.front.y:0.##}, {q.width:0.#} x {q.depth:0.#} on {q.street?.name}");
                foreach (var t in plan.furniture.Where(t => (t.at - at).magnitude <= 20f)) Console.WriteLine($"    near: {t.kind} at {t.at.x - plan.market.x:0.#},{t.at.y - plan.market.y:0.#}");
                foreach (var a in plan.areas.Where(a => (a.at - at).magnitude <= 20f + a.radius + a.width)) Console.WriteLine($"    near: area {a.kind} {a.use} {a.name} at {a.at.x - plan.market.x:0.#},{a.at.y - plan.market.y:0.#}, radius {a.radius:0.#}, {a.width:0.#} x {a.depth:0.#}");
                foreach (var s in plan.streets.Where(s => s.way.points.Count > 1 && s.way.Nearest(at, out _) <= 20f))
                    Console.WriteLine($"    near: {s.name ?? "(unnamed)"} ({s.rank}, {s.kind}{(s.island ? ", the island's" : "")}, {s.Length:0} m): {string.Join(" ", s.way.points.Select(p => $"{p.x - plan.market.x:0},{p.z - plan.market.y:0}"))}");
            }
            var w = plan.wall;
            if (w == null || !w.Stands) { Console.WriteLine($"  no wall: {w?.none}"); continue; }
            Console.WriteLine($"  gates {w.gates.Count}:");
            foreach (var g in w.gates) Console.WriteLine($"    at {g.at.x - plan.market.x:0},{g.at.y - plan.market.y:0}, {g.width:0.#} m: {string.Join(", ", g.streets.Select(s => $"{s.name ?? "(unnamed)"} ({s.rank}{(s.main ? ", main" : "")})"))}");
            var off = CityWallGates.GatesOffTheMainRoads(plan);
            var ungated = CityWallGates.MainRoadsUngated(plan);
            Console.WriteLine($"  gates on no major road: {off.Count}; major roads' crossings of the wall with no gate: {ungated.Count}{string.Concat(ungated.Select(u => $"; {u.street.name} at {u.at.x - plan.market.x:0},{u.at.y - plan.market.y:0}"))}; roads out of one gate and back in by another: {CityWallLoops.RoadsOutAndBackIn(plan)}; wall {plan.wall.Length:0} m, homes outside {plan.wall.outside.Count(p => CityPlans.Home(p))}");
        }
        return 0;
    }
}
