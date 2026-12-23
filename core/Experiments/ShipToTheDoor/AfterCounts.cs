// The counts of the second half over all its crews, as tables in plain words: rules side by side, the evenings one by one, the cities' distances, and one crew's own evenings.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class AfterCounts
{
    static string Spread(IEnumerable<double> values, string f = "0.0")
    {
        var v = values.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToList();
        if (v.Count == 0) return "never";
        double At(double q) => v[(int)Math.Min(v.Count - 1, Math.Floor(q * v.Count))];
        return $"{At(0.5).ToString(f)} ({At(0.1).ToString(f)} to {At(0.9).ToString(f)})";
    }

    static string Share<T>(IReadOnlyCollection<T> all, Func<T, bool> of) => all.Count == 0 ? "-" : $"{100.0 * all.Count(of) / all.Count:0}%";

    static double Mean(IEnumerable<double> v) => v.DefaultIfEmpty(0.0).Average();

    public static string Beside(List<(string name, List<AfterTold> crews)> sets)
    {
        var text = new StringBuilder("| |");
        foreach (var s in sets) text.Append($" {s.name} |");
        text.Append("\n|---|").Append(string.Concat(sets.Select(_ => "---|"))).Append('\n');
        void Row(string name, Func<List<AfterTold>, string> of)
        {
            text.Append($"| {name} |");
            foreach (var s in sets) text.Append($" {of(s.crews.Where(c => c.Launched).ToList())} |");
            text.Append('\n');
        }
        IEnumerable<AfterEvening> Whole(IEnumerable<AfterTold> c) => c.SelectMany(x => x.evenings).Where(x => x.Whole);
        Row("crews with the ship", c => c.Count.ToString());
        Row("evening of the ship", c => Spread(c.Select(x => 1 + x.launched / Evening.Length)));
        Row("ever end", c => Share(c, x => x.Ended));
        Row("hours from the ship to the end", c => Spread(c.Where(x => x.Ended).Select(x => (x.end - x.launched) / 3600.0)));
        Row("evenings from the ship to the end", c => Spread(c.Where(x => x.Ended).Select(x => (double)x.evenings.Count), "0"));
        Row("evenings played", c => Spread(c.Select(x => (double)x.evenings.Count), "0"));
        Row("worth playing, the studies' test", c => Share(Whole(c).ToList(), x => x.WorthPlaying));
        Row("something of a kind not met before, twice", c => Share(Whole(c).ToList(), x => x.Fresh));
        Row("the same, evenings 1 to 5", c => Share(c.SelectMany(x => x.evenings.Take(5)).Where(x => x.Whole).ToList(), x => x.Fresh));
        Row("the same, evenings 6 to 10", c => Share(c.SelectMany(x => x.evenings.Skip(5).Take(5)).Where(x => x.Whole).ToList(), x => x.Fresh));
        Row("the same, evenings 11 on", c => Share(c.SelectMany(x => x.evenings.Skip(10)).Where(x => x.Whole).ToList(), x => x.Fresh));
        Row("evenings a crew without that", c => Mean(c.Select(x => (double)x.evenings.Count(n => n.Whole && !n.Fresh))).ToString("0.0"));
        Row("evenings without that before the end or the tenth", c => Mean(c.Select(x => (double)x.evenings.Take(10).Count(n => n.Whole && !n.Fresh))).ToString("0.0"));
        Row("cities seen, of five", c => Mean(c.Select(x => 1.0 + x.cities.Count)).ToString("0.0"));
        Row("hours to the second city", c => Spread(c.Where(x => x.cities.Count > 0).Select(x => (x.cities[0].played - x.launched) / 3600.0)));
        Row("km into water new to them, an evening", c => Mean(c.Select(x => x.evenings.Sum(n => (double)n.newWaterKm) / Math.Max(1, x.evenings.Count))).ToString("0"));
        Row("at sea, of an evening's minutes", c => Mean(Whole(c).Select(n => n.sailing)).ToString("0"));
        Row("calls at home an evening", c => Mean(c.Select(x => (double)x.homeCalls / Math.Max(1, x.evenings.Count))).ToString("0.0"));
        Row("village works raised", c => Mean(c.Select(x => (double)x.evenings[^1].works)).ToString("0.0"));
        Row("coins in hand, tenth evening or the last", c => Spread(c.Select(x => (double)x.evenings[Math.Min(9, x.evenings.Count - 1)].coins), "0"));
        Row("parts she wears", c => Mean(c.Select(x => (double)x.parts.Count)).ToString("0.0"));
        foreach (var m in new[] { "enough to sail east", "the song whole", "the Door sighted", "the Door landed on", "the storm", "the last voyage" })
        {
            Row($"{m}: share", c => Share(c, x => x.at.ContainsKey(m)));
            Row($"{m}: evening", c => Spread(c.Where(x => x.at.ContainsKey(m)).Select(x => (double)x.EveningOf(x.at[m])), "0"));
        }
        Row("jobs done before the storm", c => Spread(c.Where(x => x.at.ContainsKey("the storm")).Select(x => (double)x.homeJobsBeforeTheStorm), "0"));
        Row("works raised before the storm", c => Mean(c.Where(x => x.at.ContainsKey("the storm")).Select(x => (double)x.worksBeforeTheStorm)).ToString("0.0"));
        Row("evenings from the storm to the end", c => Spread(c.Where(x => x.Ended).Select(x => (double)x.eveningsStormToEnd), "0"));
        Row("the last voyage at sea, minutes played", c => Spread(c.Where(x => x.Ended).Select(x => x.voyageMinutes), "0"));
        Row("the same by the sun's clock, hours", c => Spread(c.Where(x => x.Ended).Select(x => x.voyageWorldHours)));
        Row("its nights", c => Spread(c.Where(x => x.Ended).Select(x => (double)x.voyageNights), "0"));
        Row("lamp to lamp, minutes played", c => Spread(c.Where(x => x.Ended).Select(x => x.loadingMinutes + x.voyageMinutes + x.landingMinutes), "0"));
        return text.ToString();
    }

    public static string Line(List<AfterTold> all)
    {
        var crews = all.Where(c => c.Launched).ToList();
        var text = new StringBuilder("| evening since the ship | crews | things new to them | of a kind not met before | worth playing | with two of a new kind | at stake, 0 to 5 | farthest from home, km | cities seen | lines known | at sea, min |\n|---|---|---|---|---|---|---|---|---|---|---|\n");
        for (int k = 0; k < crews.Max(c => c.evenings.Count); k++)
        {
            var n = crews.Where(c => c.evenings.Count > k).Select(c => c.evenings[k]).ToList();
            if (n.Count < 10) break;
            text.Append($"| {k + 1} | {100.0 * n.Count / crews.Count:0}% | {Mean(n.Select(x => (double)x.seen.Count)):0.0} | {Mean(n.Select(x => (double)x.firsts.Count)):0.0} | {Share(n, x => x.WorthPlaying)} | {Share(n, x => x.Fresh)} | {Mean(n.Select(x => (double)x.stake)):0.0} | {Mean(n.Select(x => (double)x.farKm)):0} | {Mean(n.Select(x => (double)x.cities)):0.0} | {Mean(n.Select(x => (double)x.lines)):0.0} | {Mean(n.Select(x => x.sailing)):0} |\n");
        }
        return text.ToString();
    }

    public static string Cities(List<WholeWorld> worlds)
    {
        var text = new StringBuilder($"{worlds.Count} worlds\n");
        for (int k = 0; k < 5; k++)
        {
            var c = worlds.Select(w => w.Cities.ToList()).Where(l => l.Count > k).Select(l => l[k]).ToList();
            text.Append($"city {k + 1}: from home {Spread(c.Select(i => WholeWorld.Away(i) / 1000.0), "0")} km; from the Door {Spread(c.Select(i => EveningDoorPlace.Off(i.centre) / 1000.0), "0")} km\n");
        }
        foreach (var g in worlds.SelectMany(w => w.Cities).GroupBy(i => i.theme).OrderByDescending(g => g.Count())) text.Append($"{g.Key}: {100.0 * g.Count() / worlds.Count:0}% of worlds, the nearest in {100.0 * g.Count(i => worlds.Exists(w => w.Cities.First() == i)) / worlds.Count:0}%\n");
        text.Append($"great places a world: {Mean(worlds.Select(w => (double)w.isles.Count(i => i.draw == WholeWorld.Great))):0}; islands {Mean(worlds.Select(w => (double)w.isles.Count)):0}\n");
        return text.ToString();
    }

    public static string OfOne(AfterTold t)
    {
        var text = new StringBuilder($"seed {t.seed}, {t.crew}, {t.players}: the ship at {t.launched / 3600.0:0.0} h\n");
        for (int k = 0; k < t.evenings.Count; k++)
        {
            var n = t.evenings[k];
            text.Append($"\n## Evening {k + 1} since the ship ({n.Minutes:0} min; {n.seen.Count} new, {n.firsts.Count} of a new kind; {n.WithoutNew:0} min without; as far as {n.farKm:0} km; {n.coins} bronze; works {n.works})\n\n");
            text.Append($"First: {string.Join("; ", n.firsts.Select(f => $"{f.kind} {f.what}"))}\n\n");
            foreach (var l in t.log.Where(l => l.played >= n.from && l.played < n.to)) text.Append($"- {(l.played - n.from) / 60.0:0}: {l.text}\n");
        }
        text.Append($"\n{string.Join("; ", t.at.OrderBy(a => a.Value).Select(a => $"{a.Key} {t.Hours(a.Key):0.0} h"))}\n");
        return text.ToString();
    }
}
