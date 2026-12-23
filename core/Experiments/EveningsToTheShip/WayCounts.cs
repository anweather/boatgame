// The counts over all the crews' ways to the ship: how long it took and its spread, what still held the ship up last and for how long, the first voyage to the city, each evening beside the next, and the mends beside the rules as built.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class WayCounts
{
    static double At(IEnumerable<double> v, double share)
    {
        var s = v.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToList();
        return s.Count == 0 ? double.NaN : s[Math.Min(s.Count - 1, (int)(s.Count * share))];
    }

    static string N(double v, string form = "0") => double.IsNaN(v) ? "-" : v.ToString(form);

    static string Middle(IEnumerable<double> v, string form = "0") => N(At(v, 0.5), form);

    static string Spread(IEnumerable<double> v, string form = "0.0") => $"{N(At(v, 0.5), form)} ({N(At(v, 0.1), form)} to {N(At(v, 0.9), form)})";

    static string Share<T>(IEnumerable<T> all, Func<T, bool> of) => $"{100.0 * all.Count(of) / Math.Max(1, all.Count()):0}%";

    static double Hours(double seconds) => seconds / 3600.0;

    static double HoursToShip(WayTold w) => w.Ordered ? Hours(w.orderedAt) : 99.0;

    static string ToShip(List<WayTold> g)
    {
        string H(double share) => At(g.Select(HoursToShip), share) is var h && h > 98.0 ? "over 30" : $"{h:0.0}";
        return $"{H(0.5)} ({H(0.1)} to {H(0.9)})";
    }

    static IEnumerable<(WayTold w, int n)> Evenings(List<WayTold> g) => g.SelectMany(w => Enumerable.Range(0, w.cuts.Count).Where(w.Whole).Select(n => (w, n)));

    static double Added(WayTold w, int n, Func<Cut, double> of) => of(w.cuts[n]) - (n > 0 ? of(w.cuts[n - 1]) : 0.0);

    static double Spent(Cut c, string what) => c.spent.TryGetValue(what, out var n) ? n : 0.0;

    static double Time(Cut c, string what) => c.time.TryGetValue(what, out var n) ? n : 0.0;

    static readonly string[] Held = { "coins", "standing", ShipPrice.Timber, ShipPrice.Resin, ShipPrice.Sailcloth, "the city not reached" };

    static string LastShares(List<WayTold> g) => string.Join(", ", g.Where(w => w.Ordered).GroupBy(w => w.LastHeld).OrderByDescending(x => x.Count()).Select(x => $"{x.Key} {100.0 * x.Count() / Math.Max(1, g.Count(w => w.Ordered)):0}%"));

    static readonly (string name, Func<List<WayTold>, string> of)[] Rows =
    {
        ("the ship ordered within ten evenings", g => Share(g, w => w.Ordered)),
        ("hours to the ship, the middle (a tenth to nine tenths)", ToShip),
        ("ordered in 5 to 9 hours / before / after or never", g => $"{Share(g, w => HoursToShip(w) is >= 5 and <= 9)} / {Share(g, w => HoursToShip(w) < 5)} / {Share(g, w => HoursToShip(w) > 9)}"),
        ("the city reached, hours", g => $"{Spread(g.Select(w => Hours(w.cityAt)))}, {Share(g, w => !double.IsNaN(w.cityAt))}"),
        ("the city first seen, hours", g => $"{Spread(g.Select(w => Hours(w.citySeen)))}, {Share(g, w => !double.IsNaN(w.citySeen))}"),
        ("crews that knew a way there in 8 km hops before reaching it", g => Share(g, w => w.wayKnown < w.cityAt)),
        ("crews that dared a longer crossing (km, the middle)", g => $"{Share(g, w => w.dared > 0)} ({Middle(g.Where(w => w.dared > 0).Select(w => w.dared))})"),
        ("the voyage there from the village: played minutes", g => Spread(g.Select(w => double.IsNaN(w.cityAt) ? double.NaN : w.voyageMinutes), "0")),
        ("its km sailed", g => Spread(g.Select(w => double.IsNaN(w.cityAt) ? double.NaN : w.voyageKm), "0")),
        ("its nights at sea", g => Spread(g.Select(w => double.IsNaN(w.cityAt) ? double.NaN : w.voyageNights), "0")),
        ("its storms / voyages that met one", g => $"{g.Sum(w => w.voyageStorms)} / {Share(g.Where(w => !double.IsNaN(w.cityAt)), w => w.voyageStorms > 0)}"),
        ("its landings on the way, the middle", g => Middle(g.Where(w => !double.IsNaN(w.cityAt)).Select(w => (double)w.voyageLandings))),
        ("what was missing last", LastShares),
        ("hours after the coins were there, the middle", g => Spread(g.Select(w => w.coinsWaited / 60.0))),
        ("evenings worth playing", g => Share(Evenings(g), x => x.w.WorthPlaying(x.n))),
        ("evenings from the second on worth playing", g => Share(Evenings(g).Where(x => x.n > 0), x => x.w.WorthPlaying(x.n))),
        ("evenings with 90 minutes or more of nothing new", g => Share(Evenings(g), x => x.w.LongestWithoutNew(x.n) >= 90.0)),
        ("evenings not worth playing on the way, a crew", g => $"{g.Average(w => (double)Enumerable.Range(0, w.cuts.Count).Count(n => w.Whole(n) && !w.WorthPlaying(n))):0.0}"),
        ("dull evenings among the third to fifth, a crew", g => $"{g.Average(w => (double)Enumerable.Range(2, 3).Count(n => n < w.cuts.Count && w.Whole(n) && !w.WorthPlaying(n))):0.00}"),
        ("the third to fifth evenings worth playing", g => Share(Evenings(g).Where(x => x.n is >= 2 and <= 4), x => x.w.WorthPlaying(x.n))),
        ("towns seen before the ship, home left out", g => Spread(g.Select(w => (double)w.townsSeen), "0")),
        ("the same in its first three evenings", g => $"{g.Average(w => (double)w.TownsBy(3)):0.0}"),
        ("km sailed into water new to it", g => Spread(g.Select(w => w.newWaterKm), "0")),
        ("km into new water an hour", g => $"{g.Sum(w => w.newWaterKm) / g.Sum(w => Hours(w.End)):0.0}"),
        ("places landed on before the ship", g => Middle(g.Select(w => (double)w.cuts[^1].places))),
        ("towns' own parts on her when ordered", g => $"{g.Where(w => w.Ordered).Select(w => (double)w.parts.Count(p => p.part != TriedParts.Plain)).DefaultIfEmpty().Average():0.0}"),
        ("times a crew sailed on for a part to a place new to it", g => $"{g.Average(w => (double)w.sailedOn):0.0}"),
        ("the first piece or part of her paid for, hours", g => Spread(g.Select(w => w.FirstOfHer()))),
        ("the longest stretch with nothing new on the whole way, hours", g => Spread(g.Select(w => w.LongestOnTheWay()))),
        ("new things an evening from the second on, the middle", g => Middle(Evenings(g).Where(x => x.n > 0).Select(x => (double)x.w.NewIn(x.n).Count()))),
        ("the longest stretch with nothing new in an evening from the second on, minutes", g => Middle(Evenings(g).Where(x => x.n > 0).Select(x => x.w.LongestWithoutNew(x.n)))),
        ("storms that harmed the raft, a crew", g => $"{g.Average(w => (double)w.cuts[^1].harms):0.00}"),
        ("minutes a crew waited out storms or ran from them", g => Spread(g.Select(w => Time(w.cuts[^1], "waiting for weather") / 60.0), "0")),
        ("of the coins jobs paid, for what the asker's own market sells", g => $"{100.0 * g.Sum(w => (double)w.coinsForTheirOwn) / Math.Max(1.0, g.Sum(w => (double)w.coinsFromAsks)):0}%"),
        ("coins left over when she is ordered", g => Middle(g.Where(w => w.Ordered).Select(w => (double)w.cuts[^1].coins))),
        ("village works built, a crew", g => $"{g.Average(w => (double)w.cuts[^1].works):0.00}"),
        ("km sailed to the ship", g => Middle(g.Select(w => w.cuts[^1].km))),
        ("share of the time at sea", g => $"{100.0 * g.Sum(w => Time(w.cuts[^1], "sailing")) / g.Sum(w => w.cuts[^1].time.Values.Sum()):0}%"),
    };

    static readonly (string name, Func<List<(WayTold w, int n)>, string> of)[] EveningRows =
    {
        ("jobs paid", g => Middle(g.Select(x => Added(x.w, x.n, c => c.jobs)))),
        ("earned, coins and goods at their worth", g => Middle(g.Select(x => Added(x.w, x.n, c => c.earned)))),
        ("coins held at its end", g => Spread(g.Select(x => (double)x.w.cuts[x.n].coins), "0")),
        ("standing at the city at its end", g => Middle(g.Select(x => (double)x.w.cuts[x.n].standing))),
        ("timber at the yard at its end, of ten", g => Middle(g.Select(x => (double)x.w.cuts[x.n].timber))),
        ("km sailed", g => Middle(g.Select(x => Added(x.w, x.n, c => c.km)))),
        ("share of it at sea", g => $"{100.0 * g.Sum(x => Added(x.w, x.n, c => Time(c, "sailing"))) / g.Sum(x => Added(x.w, x.n, c => c.time.Values.Sum())):0}%"),
        ("crews that had reached the city by its end", g => Share(g, x => x.w.cityAt <= x.w.cuts[x.n].played)),
        ("new places landed on", g => Middle(g.Select(x => (double)x.w.NewIn(x.n).Count(s => s.kind == "landed")))),
        ("new things of every kind", g => Middle(g.Select(x => (double)x.w.NewIn(x.n).Count()))),
        ("a new kind of job", g => Share(g, x => x.w.NewIn(x.n).Any(s => s.kind == "ask"))),
        ("the longest stretch with nothing new, minutes", g => Spread(g.Select(x => x.w.LongestWithoutNew(x.n)), "0")),
        ("evenings with nothing new at all", g => Share(g, x => !x.w.NewIn(x.n).Any())),
        ("evenings worth playing", g => Share(g, x => x.w.WorthPlaying(x.n))),
        ("nights at sea", g => Middle(g.Select(x => Added(x.w, x.n, c => c.nights)))),
        ("storms on the raft", g => $"{g.Average(x => Added(x.w, x.n, c => c.storms)):0.0}"),
        ("evenings a storm harmed the raft", g => Share(g, x => Added(x.w, x.n, c => c.harms) > 0)),
        ("evenings a storm cost time (waited out or run from)", g => Share(g, x => Added(x.w, x.n, c => c.waits + c.turned) > 0)),
        ("coins spent on food", g => $"{g.Average(x => Added(x.w, x.n, c => Spent(c, "food"))):0}"),
        ("on goods for jobs and cargo", g => $"{g.Average(x => Added(x.w, x.n, c => Spent(c, "goods for asks") + Spent(c, "cargo"))):0}"),
        ("on the ship's timber, resin and cloth", g => $"{g.Average(x => Added(x.w, x.n, c => Spent(c, "the ship's goods"))):0}"),
        ("on the ship", g => $"{g.Average(x => Added(x.w, x.n, c => Spent(c, "the ship"))):0}"),
        ("on things for the raft", g => $"{g.Average(x => Added(x.w, x.n, c => Spent(c, "things for the raft"))):0}"),
        ("on mending", g => $"{g.Average(x => Added(x.w, x.n, c => Spent(c, "mending"))):0.0}"),
        ("on the village's works", g => $"{g.Average(x => Added(x.w, x.n, c => Spent(c, "the village's works"))):0}"),
        ("village works built", g => $"{g.Average(x => Added(x.w, x.n, c => c.works)):0.00}"),
        ("coins in the village's chest at its end", g => Middle(g.Select(x => (double)x.w.cuts[x.n].villageCoins))),
    };

    public static string Table(List<WayTold> all)
    {
        var groups = all.GroupBy(w => (w.crew, w.players)).ToList();
        var sb = new StringBuilder($"{all.Count} crews\n\n| | {string.Join(" | ", groups.Select(g => $"{g.Key.crew}, {(g.Key.players == 1 ? "alone" : "two")}"))} | all |\n|---|{string.Concat(groups.Select(_ => "---|"))}---|\n");
        foreach (var (name, of) in Rows) sb.Append($"| {name} | {string.Join(" | ", groups.Select(g => of(g.ToList())))} | {of(all)} |\n");
        sb.Append($"\nHours each thing was still missing, the middle crew (a tenth to nine tenths): {string.Join("; ", Held.Select(h => $"{h} {Spread(all.Select(w => w.missing.TryGetValue(h, out var m) ? m / 60.0 : 0.0))}"))}\n");
        sb.Append($"\nEvening by evening (crews that played it whole)\n\n| evening | {string.Join(" | ", Enumerable.Range(1, EveningCrew.MostEvenings))} |\n|---|{string.Concat(Enumerable.Repeat("---|", EveningCrew.MostEvenings))}\n");
        var by = Enumerable.Range(0, EveningCrew.MostEvenings).Select(n => Evenings(all).Where(x => x.n == n).ToList()).ToList();
        sb.Append($"| crews still on the way at its end | {string.Join(" | ", by.Select(g => $"{100.0 * g.Count / all.Count:0}%"))} |\n");
        foreach (var (name, of) in EveningRows) sb.Append($"| {name} | {string.Join(" | ", by.Select(g => g.Count == 0 ? "-" : of(g)))} |\n");
        return sb.ToString();
    }

    public static string Mends(IReadOnlyList<(string name, List<WayTold> ways)> sets)
    {
        var sb = new StringBuilder($"| | {string.Join(" | ", sets.Select(s => s.name))} |\n|---|{string.Concat(sets.Select(_ => "---|"))}\n");
        foreach (var (name, of) in Rows) sb.Append($"| {name} | {string.Join(" | ", sets.Select(s => of(s.ways)))} |\n");
        return sb.ToString();
    }

    static readonly string[] Short = { "the ship ordered within ten evenings", "hours to the ship, the middle (a tenth to nine tenths)", "ordered in 5 to 9 hours / before / after or never", "the city reached, hours", "what was missing last", "evenings worth playing", "evenings from the second on worth playing", "evenings not worth playing on the way, a crew", "dull evenings among the third to fifth, a crew", "the third to fifth evenings worth playing", "towns seen before the ship, home left out", "the same in its first three evenings", "places landed on before the ship", "km sailed into water new to it", "km into new water an hour", "km sailed to the ship", "towns' own parts on her when ordered", "times a crew sailed on for a part to a place new to it", "the first piece or part of her paid for, hours", "the longest stretch with nothing new on the whole way, hours" };

    public static string Beside(IReadOnlyList<(string name, List<WayTold> ways)> sets)
    {
        var sb = new StringBuilder();
        foreach (var (who, which) in new (string, Func<WayTold, bool>)[] { ("every crew", _ => true), ("the wandering crews", w => w.crew == "wandering"), ("the greedy crews", w => w.crew == "greedy"), ("the careful crews", w => w.crew == "careful") })
        {
            sb.Append($"\n| {who}, {sets[0].ways.Count(which)} | {string.Join(" | ", sets.Select(s => s.name))} |\n|---|{string.Concat(sets.Select(_ => "---|"))}\n");
            foreach (var (name, of) in Rows)
                if (Array.IndexOf(Short, name) >= 0) sb.Append($"| {name} | {string.Join(" | ", sets.Select(s => of(s.ways.Where(which).ToList())))} |\n");
        }
        return sb.ToString();
    }

    public static string OfOne(WayTold w)
    {
        var sb = new StringBuilder($"ordered at {Hours(w.orderedAt):0.0} h; the city {w.cityKm} km off, a {w.theme} one, reached at {Hours(w.cityAt):0.0} h; voyage {w.voyageMinutes:0} min, {w.voyageWorldHours:0.0} world hours, {w.voyageNights} nights, {w.voyageStorms} storms, dared {w.dared} km; last held by {w.LastHeld}\n");
        for (int n = 0; n < w.cuts.Count; n++)
        {
            var c = w.cuts[n];
            sb.Append($"evening {n + 1}: at {c.at}, {c.coins} coins, standing {c.standing}, jobs {Added(w, n, x => x.jobs)}, timber {c.timber} resin {c.resin} cloth {c.cloth}, {Added(w, n, x => x.km):0} km, longest without new {w.LongestWithoutNew(n):0} min, new: {string.Join("; ", w.NewIn(n).Select(s => $"{s.kind} {s.what}"))}\n");
        }
        return sb.ToString();
    }

    public static string Reach(List<EveningWorld> worlds)
    {
        float Needs(EveningWorld w)
        {
            var sea = new EveningSea(w);
            foreach (var i in w.isles) sea.sighted.Add(i.key);
            for (float r = 1f; r <= EveningCrew.DaresToKm; r += 0.5f)
                if (!float.IsInfinity(sea.WayKm(EveningWorld.HomeKey, w.city, r))) return r;
            return float.PositiveInfinity;
        }
        var with = worlds.Where(w => w.city >= 0).Select(w => (w, km: new EveningSea(w).LegKm(EveningWorld.HomeKey, w.city), hop: Needs(w), builds: CityThemes.All.FirstOrDefault(t => t.id == w.At(w.city).theme)?.buildsShips ?? true, pines: w.isles.Where(i => i.Goods.Contains(ShipPrice.Timber)).Min(i => new EveningSea(w).LegKm(i.key, w.city)))).ToList();
        return $"{worlds.Count} seeds, {with.Count} with a city in reach of the count\nthe city from the village, km shore to shore: {Spread(with.Select(x => (double)x.km))}\nthe longest hop on the best way there, km: {Spread(with.Select(x => (double)x.hop))}\nseeds with a way in hops of 8 km or less: {Share(with, x => x.hop <= 8f)}; 10 km {Share(with, x => x.hop <= 10f)}; 12 km {Share(with, x => x.hop <= 12f)}; 14 km {Share(with, x => x.hop <= 14f)}\nseeds whose city lies within one 8 km hop: {Share(with, x => x.km <= 8f)}\nseeds whose nearest city builds no ships: {Share(with, x => !x.builds)} ({string.Join(", ", with.Where(x => !x.builds).Select(x => x.w.seed))})\nthe nearest standing timber from the city, km: {Spread(with.Select(x => (double)x.pines))}\n";
    }
}
