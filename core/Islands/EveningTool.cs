// The island tool's `evening [seed:which ...] [--out <folder>]` (K36): for each city (by default seed 13's bone city, Mawas, and seed 1's bone city, Rik, and seed 15's chalk city, Fapa, chalk's worked example since C67) on CrowdTool's fair game day: the people out of doors every ten minutes from 16:00 to 22:00 and the largest fall in any ten minutes; the most of those out of doors who go in within one game minute; out of doors at the inn and inside it at 19:00 and 21:00, and at its tables, standing with a cup and by its lamp; the children at play on each play green and on the open plots at noon and 15:30; and, for each workplace of two or more, how far apart its people leave in the evening and arrive in the morning; into <folder>/evening-<theme>-seed<seed>.md and a strip of eight evening moments, <theme>-seed<seed>-evening.png.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class EveningTool
{
    public static readonly float[] Moments = { 16f, 17f, 18f, 18.5f, 19f, 20f, 21f, 22f };
    public const float InnMetres = 20f;

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = "docs/design/studies/K36";
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--out") { folder = args[++k]; continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(CrowdTool.Evenings);
        Directory.CreateDirectory(folder);
        foreach (var (seed, which) in chosen) One(seed, which, folder);
        return 0;
    }

    public static int OutAt(CityCrowd crowd, float hour) => crowd.Everyone(CrowdTool.Day, hour).Count(f => f.Shown);

    public static (float share, int went, int of, float at) MostGoingIn(CityCrowd crowd, float from, float to, int least)
    {
        var best = (share: 0f, went: 0, of: 0, at: from);
        var before = crowd.Everyone(CrowdTool.Day, from);
        for (float h = from + 1f / 60f; h <= to + 1e-4f; h += 1f / 60f)
        {
            var now = crowd.Everyone(CrowdTool.Day, h);
            int of = before.Count(f => f.Shown), went = 0;
            for (int k = 0; k < now.Count; k++)
                if (before[k].Shown && !now[k].Shown) went++;
            float share = went / (float)Math.Max(least, of);
            if (share > best.share) best = (share, went, of, h);
            before = now;
        }
        return best;
    }

    static string Clock(float h) => $"{(int)h}:{(int)Math.Round((h - (int)h) * 60f) % 60:00}";

    static void One(int seed, string which, string folder)
    {
        var m = CrowdTool.Make(seed, which);
        var town = m.town;
        var crowd = m.crowd;
        var folk = m.folk;
        var g = town.ground;
        int day = CrowdTool.Day;
        float secondsAnHour = (float)(folk.settings.daySeconds / 24.0);
        string tag = $"{m.plan.theme.id}-seed{seed}";
        var o = new StringBuilder();
        o.AppendLine($"# The evening of {town.name} ({m.plan.theme.id}, seed {seed}) (K36)");
        o.AppendLine();
        o.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- evening {seed}:{which}`. Game day {day} under a fair sky, as `crowd`. {folk.people.Count} people. A game hour is {secondsAnHour:0} s of play, a game minute {secondsAnHour / 60f:0.00} s. Dusk: {folk.customs.duskFrom:0.##} to {folk.customs.duskTo:0.##} at the {folk.customs.duskWhere}; bed at {folk.customs.sleep:0.##}.");
        o.AppendLine();
        o.AppendLine("## Out of doors every ten minutes, 16:00 to 22:00");
        o.AppendLine();
        var tens = new List<(float h, int n)>();
        for (int k = 0; k <= 36; k++)
        {
            float h = 16f + k / 6f;
            tens.Add((h, OutAt(crowd, h)));
        }
        o.AppendLine("| " + string.Join(" | ", tens.Select(x => Clock(x.h))) + " |");
        o.AppendLine("|" + string.Join("", tens.Select(_ => "---|")));
        o.AppendLine("| " + string.Join(" | ", tens.Select(x => x.n)) + " |");
        o.AppendLine();
        var minutes = new List<int>();
        for (int k = 0; k <= 360; k++) minutes.Add(OutAt(crowd, 16f + k / 60f));
        int drop = 0;
        float dropAt = 16f;
        for (int k = 0; k + 10 < minutes.Count; k++)
            if (minutes[k] - minutes[k + 10] > drop)
            {
                drop = minutes[k] - minutes[k + 10];
                dropAt = 16f + k / 60f;
            }
        o.AppendLine($"- **The largest fall in any ten minutes** (by the minute): {drop}, from {minutes[(int)Math.Round((dropAt - 16f) * 60f)]} at {Clock(dropAt)} to {minutes[(int)Math.Round((dropAt - 16f) * 60f) + 10]} at {Clock(dropAt + 10f / 60f)}.");
        var most = MostGoingIn(crowd, 16f, 24f, PeopleSettings.Default.goInLeast);
        var mostDay = MostGoingIn(crowd, 0f, 24f, PeopleSettings.Default.goInLeast);
        o.AppendLine($"- **Going in within one game minute** (shown, then indoors or asleep), 16:00 to midnight, counted against at least {PeopleSettings.Default.goInLeast} out of doors: the most {most.went} of {most.of} out of doors ({100f * most.share:0.0}%) at {Clock(most.at)}; over the whole day, counted against at least {PeopleSettings.Default.goInLeast} out of doors: {mostDay.went} of {mostDay.of} ({100f * mostDay.share:0.0}%) at {Clock(mostDay.at)}.");
        o.AppendLine();

        var great = town.Spot(TalkSpotKind.Great);
        if (great != null)
        {
            string At(float h)
            {
                var all = crowd.Everyone(day, h);
                var there = all.Where(f => folk.Day(f.who, day).PartAt(h) is DayPart part && !part.Walking && part.doing == Doing.Great).ToList();
                return $"{there.Count} ({there.Count(f => f.Shown)} out of doors, {string.Join(", ", there.Where(f => f.Shown).GroupBy(f => f.pose).OrderBy(gr => gr.Key).Select(gr => $"{gr.Count()} {gr.Key.ToString().ToLowerInvariant()}"))})";
            }
            o.AppendLine($"- **At the great building** in the evening: at 19:00 {At(19f)}; at 21:00 {At(21f)}.");
            o.AppendLine();
        }
        var inn = town.Spot(TalkSpotKind.Inn);
        o.AppendLine("## At the inn");
        o.AppendLine();
        if (inn == null) o.AppendLine("No inn.");
        else
        {
            o.AppendLine($"{inn.name} at ({inn.at.x:0}, {inn.at.y:0}); its tables {g.tables.Count} with {g.tableBenches.Count} benches, its light {(g.innLights.Count > 0 ? g.innLights[0].what : "none")}.");
            o.AppendLine();
            o.AppendLine("| hour | the inn's evening company | indoors at the inn | out of doors at the inn | sitting at a table | standing with a cup | anyone out of doors within 20 m of its door |");
            o.AppendLine("|---|---|---|---|---|---|---|");
            foreach (float h in new[] { 19f, 20f, 21f })
            {
                var all = crowd.Everyone(day, h);
                int company = 0, inside = 0, outside = 0, sitting = 0, cups = 0, near = 0;
                foreach (var f in all)
                {
                    var part = folk.Day(f.who, day).PartAt(h);
                    bool at = part != null && !part.Walking && part.spot == inn && part.doing == Doing.Gather;
                    if (at) company++;
                    if (at && !f.Shown) inside++;
                    if (at && f.Shown) outside++;
                    if (at && f.Shown && f.pose == CrowdPose.Sitting) sitting++;
                    if (at && f.Shown && f.pose == CrowdPose.Standing && f.thing == "cup") cups++;
                    if (f.Shown && (f.at - inn.door).magnitude <= InnMetres) near++;
                }
                o.AppendLine($"| {Clock(h)} | {company} | {inside} | {outside} | {sitting} | {cups} | {near} |");
            }
            var walk = folk.settings;
            var grown = folk.people.Where(p => p.age != AgeBand.Child && p.home != null && (inn.at - p.home.at).magnitude <= walk.innWalkMostHours * walk.MetresAnHour && DayPlanner.WalkHours(folk, p.home.at, inn.at) <= walk.innWalkMostHours).ToList();
            var goers = grown.Where(p => DayPlanner.InnOfAnEvening(folk, p) == inn).ToList();
            bool Went(Person p) => folk.Day(p, day).parts.Any(x => x.doing == Doing.Gather && x.spot == inn);
            bool Kept(Person p) => folk.Day(p, day).needs.Exists(n => n.kind == NeedKind.Hungry || n.kind == NeedKind.Worried);
            o.AppendLine();
            if (folk.customs.duskWhere != "inn") o.AppendLine($"- **Who could come:** nobody: the city's evening is at its {folk.customs.duskWhere} (its own custom), not the inn.");
            else o.AppendLine($"- **Who could come** (its evening walk {walk.innWalkMostHours:0.##} game hours by the streets, {walk.innWalkMostHours * walk.MetresAnHour:0} m; the city's dusk {folk.customs.duskFrom:0.##} to {folk.customs.duskTo:0.##}, bed at {folk.customs.sleep:0.##}): {grown.Count} grown live within it; {goers.Count} of them go out of an evening by the city's share ({folk.customs.duskShare:0.##}); of those {goers.Count(Kept)} are kept home by hunger or worry, {goers.Count(p => !Kept(p) && folk.Day(p, day).thrift >= DayPlanner.NoOutings)} have a day too long for it, {goers.Count(p => !Kept(p) && folk.Day(p, day).thrift < DayPlanner.NoOutings && !Went(p))} cannot be home by bed and {walk.innLateHours:0.##} hours; {goers.Count(Went)} come; {folk.people.Count(p => !grown.Contains(p) && Went(p))} more come straight from work.");
        }
        o.AppendLine();

        o.AppendLine("## Children at play on the play greens and the open plots");
        o.AppendLine();
        o.AppendLine("| hour | " + string.Join(" | ", g.greens.Select((b, k) => $"green {k + 1} ({b.width:0} x {b.depth:0} m)")) + " | on open plots | at play elsewhere (the street by the house) |");
        o.AppendLine("|---|" + string.Join("", g.greens.Select(_ => "---|")) + "---|---|");
        foreach (float h in new[] { 12f, 15.5f })
        {
            var kids = crowd.Everyone(day, h).Where(f => f.who.age == AgeBand.Child && f.pose == CrowdPose.Playing).ToList();
            var on = g.greens.Select(b => kids.Count(f => b.Holds(f.at, 0.01f))).ToList();
            int open = kids.Count(f => g.open.Any(b => b.Holds(f.at, 0.01f)));
            o.AppendLine($"| {Clock(h)} | " + string.Join(" | ", on) + $" | {open} | {kids.Count - on.Sum() - open} |");
        }
        o.AppendLine();
        var ps = folk.settings;
        for (int k = 0; k < g.greens.Count; k++)
        {
            var b = g.greens[k];
            var near = folk.people.Where(p => p.age == AgeBand.Child && p.home != null && (b.at - p.home.at).magnitude <= ps.greenMetres && DayPlanner.WalkHours(folk, p.home.at, b.at) <= ps.greenWalkMostHours).ToList();
            o.AppendLine($"- Green {k + 1} holds {folk.Holds(b)}; children within its walk ({ps.greenWalkMostHours:0.##} game hours by the streets, {ps.greenWalkMostHours * ps.MetresAnHour:0} m): {near.Count}, of them who play {near.Count(p => DayPlanner.Plays(folk, p))}, given it {near.Count(p => folk.PlayPlace(p) == b)}, given another green {near.Count(p => folk.PlayPlace(p) != b && g.greens.Contains(folk.PlayPlace(p)))}, their day too long for the walk (made thriftily, so they play by the house) {near.Count(p => folk.PlayPlace(p) == b && folk.Day(p, day).thrift >= DayPlanner.NoOutings)}.");
        }
        o.AppendLine();

        o.AppendLine("## Workmates leaving and arriving");
        o.AppendLine();
        var leave = new Dictionary<TalkSpot, List<float>>();
        var come = new Dictionary<TalkSpot, List<float>>();
        foreach (var p in folk.people)
        {
            if (p.work == null || p.atDoor || p.age == AgeBand.Child) continue;
            var d = folk.Day(p, day);
            int first = d.parts.FindIndex(x => x.doing == Doing.Work && x.spot == p.work);
            int last = d.parts.FindLastIndex(x => x.doing == Doing.Work && x.spot == p.work);
            if (first > 0 && d.parts[first - 1].Walking)
            {
                if (!come.TryGetValue(p.work, out var l)) come[p.work] = l = new List<float>();
                l.Add(d.parts[first - 1].to);
            }
            if (last >= 0 && last + 1 < d.parts.Count && d.parts[last + 1].Walking && d.parts[last + 1].from >= 15f)
            {
                if (!leave.TryGetValue(p.work, out var l)) leave[p.work] = l = new List<float>();
                l.Add(d.parts[last + 1].from);
            }
        }
        void Say(string what, Dictionary<TalkSpot, List<float>> times)
        {
            var groups = times.Where(x => x.Value.Count >= 2).ToList();
            int together = groups.Count(x => x.Value.Max() - x.Value.Min() < 1f / 60f);
            int mostInAMinute = 0;
            foreach (var gr in groups)
                foreach (float t in gr.Value)
                    mostInAMinute = Math.Max(mostInAMinute, gr.Value.Count(u => u >= t && u < t + 1f / 60f));
            var gaps = new List<float>();
            foreach (var gr in groups)
            {
                var s = gr.Value.OrderBy(x => x).ToList();
                for (int k = 1; k < s.Count; k++) gaps.Add((s[k] - s[k - 1]) * 60f);
            }
            gaps.Sort();
            var spreads = groups.Select(x => (x.Value.Max() - x.Value.Min()) * 60f).OrderBy(x => x).ToList();
            o.AppendLine($"- **{what}:** {groups.Count} workplaces of two or more; all within one game minute at {together}; the most of one workplace within one game minute {mostInAMinute}; between one and the next of a workplace the median {Q(gaps, 0.5f):0.0} game minutes ({Q(gaps, 0.5f) * secondsAnHour / 60f:0.0} s of play), {gaps.Count(x => x < 1e-3f)} of {gaps.Count} at the same moment; a workplace's first to last the median {Q(spreads, 0.5f):0} game minutes.");
        }
        Say("Leaving in the evening", leave);
        Say("Arriving in the morning", come);
        File.WriteAllText(Path.Combine(folder, $"evening-{tag}.md"), o.ToString().Replace("\r\n", "\n"));

        var base2 = CrowdTool.Base(m, 2f);
        int w0 = base2.pic.width, h0 = base2.pic.height;
        var strip = new Picture(w0 * 4, h0 * 2);
        for (int k = 0; k < Moments.Length; k++)
        {
            var one = CrowdTool.Copy(base2);
            CrowdTool.Draw(one, m, Moments[k], 2f, 1, secondsAnHour);
            one.pic.Number(6, 6, (int)Math.Round(Moments[k] * 100f), 4);
            int ox = (k % 4) * w0, oy = (k / 4) * h0;
            for (int y = 0; y < h0; y++) Array.Copy(one.pic.rgb, y * w0 * 3, strip.rgb, ((oy + y) * strip.width + ox) * 3, w0 * 3);
        }
        strip.Save(Path.Combine(folder, $"{tag}-evening.png"));
        Console.WriteLine($"{tag}: drop {drop} at {Clock(dropAt)}; going in most {100f * most.share:0.0}%");
    }

    static float Q(List<float> sorted, float q) => sorted.Count == 0 ? 0f : sorted[Mathf.Clamp((int)(q * (sorted.Count - 1)), 0, sorted.Count - 1)];
}
