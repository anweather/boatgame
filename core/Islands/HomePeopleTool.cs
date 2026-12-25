// The starting village's people from above (#1556): `people home [seed] [folder]` makes the village's town, its 24 people and their fair day, writes home by home who lives there and what they do, where each one is hour by hour with how far they walk, a stormy day's fishers, what it costs, and every line their voice can say; and one sheet for the user, the village from above at eight hours with a dot a person (coloured by what they do) and the voice's lines beside it; into <folder>/day-seed<seed>.md and home-people-seed<seed>.png.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class HomePeopleTool
{
    public const int Day = 3, Cols = 4, Wide = 660, TextScale = 2, LineHigh = 14;
    public const float FromU = -44f, ToU = 36f, FromV = -48f, ToV = 58f, Scale = 6f;
    public static readonly float[] Hours = { 6f, 8f, 10f, 13f, 16f, 18.25f, 19f, 21f };
    public static readonly float[] TableHours = { 0f, 5.75f, 6f, 8f, 10f, 12f, 13f, 15f, 16f, 17.5f, 18.5f, 19f, 20f, 21f, 22f };

    static double Ms(Action work)
    {
        var clock = Stopwatch.StartNew();
        work();
        return clock.Elapsed.TotalMilliseconds;
    }

    static string Where(CityCrowd c, Person p, float hour, DaySky sky = null)
    {
        var part = c.folk.Day(p, Day, sky).PartAt(hour);
        if (part.Walking) return "walking";
        if (part.doing == Doing.Asleep) return "asleep";
        if (part.spot != null) return part.spot.name;
        return part.doing switch
        {
            Doing.Work => "own door",
            Doing.Play => "playing",
            Doing.Linger => "at the door",
            _ => "home",
        };
    }

    static List<string> Lines(CityVoice v)
    {
        var o = new List<string>();
        void Add(string what, IEnumerable<string> lines) => o.Add(what + ": " + string.Join(" / ", lines));
        Add("greeting", v.greetings);
        Add("second greeting", new[] { v.nod });
        Add("leaving", v.leaveTakings);
        Add("yes", v.yes);
        Add("no", v.no);
        Add("thanks", v.thanks);
        Add("where I live", v.whereILive);
        foreach (var w in v.weather) Add(w.Key, w.Value);
        Add("the way", new[] { v.leg, v.legEnd }.Concat(v.arrive).Append(v.askAgain).Concat(v.here));
        Add("over the sea", v.wayFar);
        Add("not known", v.unknown);
        Add("an ask, " + v.token + " held out", v.ask);
        Add("taken", v.taken);
        Add("refused", v.refused);
        Add("paid", v.done);
        foreach (var h in v.heard) Add("heard, " + h.Key, h.Value);
        foreach (var r in v.reasons) Add("why, " + r.Key, r.Value);
        foreach (var w in v.work) Add(w.Key, w.Value);
        return o;
    }

    public static int Run(int seed, string folder)
    {
        Directory.CreateDirectory(folder);
        var island = IslandPlan.Home(seed);
        var plan = HomeVillageLaid.PlanOf(island);
        TalkTown town = null;
        CityCrowd c = null;
        double townMs = Ms(() => town = TalkTowns.Home(island)), folkMs = Ms(() => c = new CityCrowd(new Folk(town)));
        double firstMs = Ms(() => c.Day(Day)), nextMs = Ms(() => c.Day(Day + 1));
        var o = new StringBuilder();
        o.AppendLine($"# The starting village's people: a fair day, seed {seed} (#1556)");
        o.AppendLine();
        o.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- people home {seed}`. {c.folk.people.Count} people in {c.folk.Households} homes; the ninth hut is the boatwright's canoe shed. The sheet: `home-people-seed{seed}.png`.");
        o.AppendLine();
        o.AppendLine("| Home | Who | Trade | Works at | Walks (game hours) | " + string.Join(" | ", TableHours.Select(Clock)) + " |");
        o.AppendLine("|---|---|---|---|---:|" + string.Concat(TableHours.Select(_ => "---|")));
        foreach (var p in c.folk.people)
        {
            var d = c.folk.Day(p, Day);
            string works = p.age == AgeBand.Child ? "" : p.atDoor ? "own door" : p.work.name;
            o.AppendLine($"| {p.home.quarter} | {p.name}, {p.age.ToString().ToLowerInvariant()} | {p.trade} | {works} | {d.WalkHours:0.00} | " + string.Join(" | ", TableHours.Select(h => Where(c, p, h))) + " |");
        }
        o.AppendLine();
        var sky = DaySky.Fair();
        for (int h = 9; h < 24; h++) sky.signs[h] = h < 12 ? TalkSign.WindRising : TalkSign.Storm;
        var fishers = c.folk.people.Where(p => p.job == Job.Fisher).ToList();
        o.AppendLine("## A storm's first sign at 09:00");
        o.AppendLine();
        foreach (float h in new[] { 8.75f, 9.1f, 9.25f, 9.5f, 12.75f })
            o.AppendLine($"- {Clock(h)} ({sky.At(h)}): fishers out of doors {fishers.Count(p => c.Of(p, Day, h, sky).Shown)} of {fishers.Count}; others out of doors {c.folk.people.Count(p => p.job != Job.Fisher && c.Of(p, Day, h, sky).Shown)}.");
        o.AppendLine();
        o.AppendLine("## Its places");
        o.AppendLine();
        foreach (var s in town.spots)
        {
            var l = plan.site.Local(s.at);
            o.AppendLine($"- {s.name} ({s.kind}): u {l.x:0.0}, v {l.y:0.0}, {(s.at - plan.site.middle).magnitude:0} m from the fire");
        }
        o.AppendLine($"- {town.ground.mats.Count} mats round the fire, {town.ground.greens.Count} places to play");
        o.AppendLine();
        o.AppendLine("## What it costs");
        o.AppendLine();
        o.AppendLine($"The town {townMs:0} ms and its people and walk grid {folkMs:0} ms, once; the first day {firstMs:0.0} ms, the next {nextMs:0.0} ms. Walks with no way round: {c.Day(Day).stuck}; the longest day's walk {c.folk.people.Max(p => c.folk.Day(p, Day).WalkHours):0.00} game hours.");
        o.AppendLine();
        o.AppendLine("## Everything they can say");
        o.AppendLine();
        foreach (var line in Lines(town.CityVoice)) o.AppendLine("- " + line);
        string path = Path.Combine(folder, $"day-seed{seed}.md");
        File.WriteAllText(path, o.ToString().Replace("\r\n", "\n"));
        Console.WriteLine(o.ToString());
        Picture(plan, c, Path.Combine(folder, $"home-people-seed{seed}.png"), seed);
        return 0;
    }

    static string Clock(float h) => $"{(int)h:00}:{(int)Math.Round((h - (int)h) * 60):00}";

    static void Picture(HomeVillagePlan plan, CityCrowd c, string path, int seed)
    {
        int cell = (int)((ToU - FromU) * Scale), high = (int)((ToV - FromV) * Scale), rows = (Hours.Length + Cols - 1) / Cols;
        const int head = 66, title = 24;
        var pic = new Picture(Cols * cell + Wide, head + rows * (high + title));
        for (int k = 0; k < pic.rgb.Length; k++) pic.rgb[k] = 24;
        ThingsInteriorTool.Text(pic, 10, 8, $"THE STARTING VILLAGE'S PEOPLE, A FAIR DAY, SEED {seed}: SEA UP, A DOT A PERSON (SMALL: A CHILD)", 3, Color.white);
        int x = 10;
        foreach (var (pose, word) in new[] { (CrowdPose.Walking, "WALKING"), (CrowdPose.Carrying, "TO OR FROM WORK"), (CrowdPose.AtWork, "AT WORK"), (CrowdPose.Crafting, "A CRAFT AT THE DOOR"), (CrowdPose.Sitting, "SITTING"), (CrowdPose.Standing, "STANDING"), (CrowdPose.Playing, "PLAYING") })
        {
            var (r, g, b) = CrowdTool.Colour(pose);
            pic.Dot(x + 6, 46, 6, r, g, b);
            ThingsInteriorTool.Text(pic, x + 18, 40, word, TextScale, Color.white);
            x += 30 + word.Length * 4 * TextScale + 14;
        }
        for (int k = 0; k < Hours.Length; k++)
        {
            int ox = k % Cols * cell, oy = head + k / Cols * (high + title);
            var s = new HomeVillageTool.Sheet(pic, plan.site, FromU, FromV, ToU, ToV, Scale, ox, oy + title);
            HomeVillageTool.Ground(s, plan, true);
            HomeVillageTool.Draw(s, plan, false);
            var shown = c.Everyone(Day, Hours[k]).Where(f => f.Shown).ToList();
            foreach (var f in shown)
            {
                var (r, g, b) = CrowdTool.Colour(f.pose);
                float size = f.who.age == AgeBand.Child ? 0.5f : 0.75f;
                s.Dot(f.at, size + 0.25f, Color.black);
                s.Dot(f.at, size, new Color(r, g, b));
            }
            ThingsInteriorTool.Text(pic, ox + 8, oy + 6, $"{Clock(Hours[k])}  {shown.Count} OUT OF DOORS, {c.folk.people.Count - shown.Count} IN", TextScale, Color.white);
        }
        int y = head + 4;
        ThingsInteriorTool.Text(pic, Cols * cell + 12, y, "WHAT THEY CAN SAY", 3, Color.white);
        y += 26;
        foreach (var line in Lines(c.town.CityVoice))
            foreach (var part in Wrapped(line, (Wide - 24) / (4 * TextScale)))
            {
                ThingsInteriorTool.Text(pic, Cols * cell + 12, y, part.Replace('{', '(').Replace('}', ')'), TextScale, Color.white);
                y += LineHigh;
            }
        pic.Save(path);
        Console.WriteLine("wrote " + path);
    }

    static IEnumerable<string> Wrapped(string line, int most)
    {
        var now = "";
        foreach (var word in line.Split(' '))
        {
            if (now.Length > 0 && now.Length + 1 + word.Length > most)
            {
                yield return now;
                now = "  ";
            }
            now += (now.Trim().Length > 0 ? " " : "") + word;
        }
        yield return now;
    }
}
