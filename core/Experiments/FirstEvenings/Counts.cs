// The counts over all the evenings, one column a kind of crew and size: how a middling evening goes, and how often each thing that should not happen did.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class Counts
{
    static double Middle(IEnumerable<double> v)
    {
        var s = v.OrderBy(x => x).ToList();
        return s.Count == 0 ? double.NaN : s[s.Count / 2];
    }

    static string Share(IEnumerable<Evening> all, Func<Evening, bool> of) => $"{100.0 * all.Count(of) / Math.Max(1, all.Count()):0}%";

    static string Minutes(IEnumerable<double> seconds, int of)
    {
        var s = seconds.Where(x => x <= Evening.Length).ToList();
        return $"{100.0 * s.Count / of:0}% ({(s.Count == 0 ? "-" : $"{Middle(s) / 60.0:0}")})";
    }

    static readonly (string name, Func<List<Evening>, string> of)[] Rows =
    {
        ("paid jobs, the middle evening", g => $"{Middle(g.Select(e => (double)e.paid.Count(p => p.kind != "cargo"))):0}"),
        ("earned, bronze and goods at their worth", g => $"{Middle(g.Select(e => (double)e.Earned)):0}"),
        ("coins held at the end", g => $"{Middle(g.Select(e => (double)e.coins)):0}"),
        ("km sailed", g => $"{Middle(g.Select(e => e.km)):0}"),
        ("the world's hours gone by", g => $"{Middle(g.Select(e => e.worldSeconds / 3600.0)):0.0}"),
        ("islands landed on", g => $"{Middle(g.Select(e => (double)e.seen.Count(s => s.kind == "landed"))):0}"),
        ("the canoe: evenings (middle minute)", g => Minutes(g.Select(e => e.canoeAt), g.Count)),
        ("the first big buy, the middle evening's minute (an evening without one last)", g => Middle(g.Select(e => double.IsNaN(e.canoeAt) ? double.PositiveInfinity : e.canoeAt)) is var m && m <= Evening.Length ? $"{m / 60.0:0}" : "never"),
        ("the city reached", g => Minutes(g.Select(e => e.cityAt), g.Count)),
        ("the ship ordered", g => Minutes(g.Select(e => e.orderedAt), g.Count)),
        ("the ship in the first hour", g => Share(g, e => e.shipAt < Evening.Hour)),
        ("standing at the city at the end", g => $"{Middle(g.Select(e => (double)e.standing)):0}"),
        ("bronze the village's asks pay in coin, first / second / third hour", g => string.Join(" / ", Enumerable.Range(0, 3).Select(h => $"{Middle(g.SelectMany(e => e.offered).Where(o => o.giver == EveningWorld.HomeKey && (int)(o.played / Evening.Hour) == h).Select(o => (double)o.coins)):0}"))),
        ("of all earned, spent on anything but food", g => $"{100.0 * g.Sum(e => e.spent.Where(s => s.Key is not ("food" or "goods for asks" or "cargo")).Sum(s => s.Value)) / Math.Max(1, g.Sum(e => e.Earned)):0}%"),
        ("minutes a passage, the middle", g => $"{Middle(g.SelectMany(e => e.passages)):0}"),
        ("boards with nothing taken and nothing in hand", g => $"{100.0 * g.Sum(e => e.boardsBare) / Math.Max(1, g.Sum(e => e.boardsLooked)):0}% of {g.Sum(e => e.boardsLooked)}"),
        ("evenings with 10 minutes or more of nothing to do", g => Share(g, e => e.IdleMinutes >= 10.0)),
        ("minutes of nothing to do, middle / worst tenth", g => $"{Middle(g.Select(e => e.IdleMinutes)):0} / {g.Select(e => e.IdleMinutes).OrderBy(x => x).ElementAt(g.Count * 9 / 10):0}"),
        ("asks offered that could not be done", g => $"{100.0 * g.Sum(e => e.CannotCount) / Math.Max(1, g.Sum(e => e.offered.Count)):0}% of {g.Sum(e => e.offered.Count)}"),
        ("asks taken and failed", g => $"{g.Sum(e => e.offered.Count(o => o.failed))} of {g.Sum(e => e.offered.Count(o => o.taken))}"),
        ("evenings one ask came three times", g => Share(g, e => e.SameMost >= 3)),
        ("the most one ask came, middle", g => $"{Middle(g.Select(e => (double)e.SameMost)):0}"),
        ("evenings with an hour of coins and nothing they buy", g => Share(g, e => e.BlockedMinutes >= 60.0)),
        ("evenings an hour passed with nothing new", g => Share(g, e => e.LongestWithoutNew(_ => true) >= Evening.Hour)),
        ("evenings an hour passed with no new place", g => Share(g, e => e.LongestWithoutNew(k => k is "landed" or "sighted") >= Evening.Hour)),
        ("storms on the boat (light / worse)", g => $"{g.Sum(e => e.dangers.Count(d => d.storm && d.size < 1f / 3f))} / {g.Sum(e => e.dangers.Count(d => d.storm && d.size >= 1f / 3f))}"),
        ("storms with under a minute between their first sign and the rain", g => $"{g.Sum(e => e.dangers.Count(d => d.storm && d.SignBefore < 60.0))}"),
        ("storms the hurried passage ran into without stopping", g => $"{g.Sum(e => e.dangers.Count(d => d.storm && !d.stopped))}"),
        ("minutes from a storm's first sign to its rain, the middle", g => $"{Middle(g.SelectMany(e => e.dangers).Where(d => d.storm).Select(d => d.SignBefore / 60.0)):0.0}"),
        ("gales (under a minute's sign)", g => $"{g.Sum(e => e.dangers.Count(d => !d.storm))} ({g.Sum(e => e.dangers.Count(d => !d.storm && d.warnedPlayed < 60.0))})"),
        ("calls made while the people sleep", g => $"{100.0 * g.Sum(e => e.callsAsleep) / Math.Max(1, g.Sum(e => e.calls)):0}%"),
    };

    static readonly string[] Told =
    {
        "earned, bronze", "coins held", "the canoe: evenings", "the first big buy", "the city reached", "islands landed", "minutes a passage", "asks offered that", "evenings one ask", "evenings with an hour of coins", "of all earned", "bronze the village's", "evenings an hour passed with nothing", "evenings an hour passed with no new", "evenings with 10 minutes", "storms the hurried", "storms on the boat", "minutes from a storm's",
    };

    public static string Mends(IReadOnlyList<(string name, List<Evening> evenings)> sets)
    {
        var rows = Told.Select(t => Array.Find(Rows, r => r.name.StartsWith(t, StringComparison.Ordinal))).ToList();
        var sb = new StringBuilder($"{sets[0].evenings.Count} evenings a rule\n\n| | {string.Join(" | ", sets.Select(s => s.name))} |\n|---|{string.Concat(sets.Select(_ => "---|"))}\n");
        foreach (var (name, of) in rows) sb.Append($"| {name} | {string.Join(" | ", sets.Select(s => of(s.evenings)))} |\n");
        return sb.ToString();
    }

    public static string Table(List<Evening> all)
    {
        var groups = all.GroupBy(e => (e.crew, e.players)).ToList();
        var sb = new StringBuilder($"{all.Count} evenings\n\n| | {string.Join(" | ", groups.Select(g => $"{g.Key.crew}, {(g.Key.players == 1 ? "alone" : "two")}"))} | all |\n|---|{string.Concat(groups.Select(_ => "---|"))}---|\n");
        foreach (var (name, of) in Rows) sb.Append($"| {name} | {string.Join(" | ", groups.Select(g => of(g.ToList())))} | {of(all)} |\n");
        sb.Append("\nAsks offered, by kind: how many, why they could not be done, how many were taken\n\n| kind | offered | " + string.Join(" | ", Enum.GetNames<Why>()) + " | taken | from the asker's own market |\n|---|---|" + string.Concat(Enum.GetNames<Why>().Select(_ => "---|")) + "---|---|\n");
        foreach (var k in all.SelectMany(e => e.offered).GroupBy(o => o.kind).OrderByDescending(k => k.Count()))
            sb.Append($"| {k.Key} | {k.Count()} | {string.Join(" | ", Enum.GetValues<Why>().Select(w => $"{100.0 * k.Count(o => o.why == w) / k.Count():0}%"))} | {k.Count(o => o.taken)} | {k.Count(o => o.ownMarket)} |\n");
        sb.Append("\nWhere the minutes went, a middling share: " + string.Join(", ", all.SelectMany(e => e.time).GroupBy(t => t.Key).Select(t => $"{t.Key} {100.0 * t.Sum(x => x.Value) / all.Sum(e => e.time.Values.Sum()):0}%")) + "\n");
        sb.Append("Spent on: " + string.Join(", ", all.SelectMany(e => e.spent).GroupBy(t => t.Key).Select(t => $"{t.Key} {t.Sum(x => x.Value) / (double)all.Count:0.0} an evening")) + "\n");
        return sb.ToString();
    }
}
