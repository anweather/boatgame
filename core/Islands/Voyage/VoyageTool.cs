// Plays the whole voyage from the command line (TheVoyage): `voyage [world] [players] [slow]` prints its chapters with their hours, all that was met, the dullest stretches and whatever broke; `voyage page <file>` plays the four crews and writes docs/design/studies/the-whole-voyage.md's tables.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class VoyageTool
{
    public static PeopleFiles Files()
    {
        string root = IslandsKeptInTheCore.Root(), folder = Path.Combine(root, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName), people = Path.Combine(root, "unity", "Assets", "Boat", "People");
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        HomesLand.On = true;
        MadeIslands.Use();
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        return new PeopleFiles
        {
            laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle)), rows = new PeopleRows(File.ReadAllText(Path.Combine(people, "people.txt")), File.ReadAllText(Path.Combine(people, "parts.txt"))),
            frames = PersonFrame.Read(File.ReadAllText(Path.Combine(people, "bodies.txt"))),
        };
    }

    public static List<string> Hill(int seed, double begun, PeopleFiles files)
    {
        const float Hour = 50f, Dt = 0.5f, Most = 2.6f;
        var leaps = new List<string>();
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var pace = StormOverHome.Timed(RuiningStorm.Begin(PaceSettings.Default, begun), RuiningStorm.Village(seed));
        var storm = StormOverHome.Of(seed, pace, null, new[] { (2, HomeAge.Grown), (4, HomeAge.Old) });
        double shift = pace.startHour * Hour;
        int first = (int)((RuiningStorm.OverheadAt(pace) + storm.LeavesFrom + shift) / GameDay.Seconds);
        var last = new LiveNow[HomeCast.Count];
        for (int d = first; d <= first + 2; d++)
        {
            float midnight = RuiningStorm.Since(pace, d * GameDay.Seconds - shift);
            var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), files.rows, files.frames, d, TalkTowns.SkyOf(seed, plan.site.middle, d, TalkSettings.Default, pace));
            HomeStormLife.Lay(alive, storm.morning, HomeStormDay.Even(midnight, (float)GameDay.Seconds));
            for (int who = 0; who < HomeCast.Count; who++)
                for (float t = Mathf.Max(0f, storm.LeavesFrom - midnight - 200f); t < 1199f && midnight + t < storm.Down + 400f; t += Dt)
                {
                    var n = alive.life.Now(alive.life.people[who], t);
                    if (n.seen && last[who].seen && t > 0.4f && midnight + t > storm.LeavesFrom - 199f && new Vector2(n.at.x - last[who].at.x, n.at.z - last[who].at.z).magnitude is var leap && leap > Most) leaps.Add($"{HomeCast.All[who].is_} leaps {leap:0.0} m at {t / Hour:0.00}, {midnight + t - HomeStormLife.Of(storm.ruin, who).leaves:0.0} s after they leave, {last[who].act.name} to {n.act.name}");
                    last[who] = n;
                }
        }
        return leaps;
    }

    public static TheVoyage[] Four(int seed, PeopleFiles files)
    {
        var four = new[] { (2, false), (1, false), (2, true), (1, true) }.Select(c => new TheVoyage(seed, c.Item1, c.Item2, files)).ToArray();
        System.Threading.Tasks.Parallel.ForEach(four, v =>
        {
            try
            {
                v.Play();
            }
            catch (Exception e)
            {
                v.book.Wrong(0.0, e.ToString());
            }
        });
        return four;
    }

    public static int Run(string[] args)
    {
        var files = Files();
        if (args.Length > 1 && args[1] == "hill")
        {
            foreach (int world in args.Length > 3 ? new[] { int.Parse(args[3]) } : new[] { 1, 2, 3 })
                for (int day = args.Length > 2 ? int.Parse(args[2]) : 1, to = day + 14; day < to; day++)
                    foreach (string leap in Hill(world, day * GameDay.Seconds + 700.0, files)) Console.WriteLine($"world {world}, begun on day {day}: {leap}");
            return 0;
        }
        if (args.Contains("four"))
        {
            var four = Four(args.Length > 1 ? int.Parse(args[1]) : 1, files);
            foreach (var one in four) Print(one);
            return four.All(one => one.book.wrong.Count == 0) ? 0 : 1;
        }
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1, players = args.Length > 2 ? int.Parse(args[2]) : 2;
        var v = new TheVoyage(seed, players, args.Contains("slow"), files);
        using var says = new System.Threading.Timer(_ => Console.Error.WriteLine($"  hour {VoyageBook.Hour(v.Played)}, {v.book.Now?.name}"), null, 30000, 30000);
        try
        {
            v.Play();
        }
        finally
        {
            Print(v);
        }
        return v.book.wrong.Count == 0 ? 0 : 1;
    }

    public static void Print(TheVoyage v)
    {
        var b = v.book;
        Console.WriteLine($"world {v.seed}, {v.Crew}");
        foreach (var c in b.chapters) Console.WriteLine($"  {VoyageBook.Hour(c.began)} to {VoyageBook.Hour(c.ended)} {c.name}: {c.doing}; first {c.first}; {c.saves} saves, {c.friends} friends, worked out in {c.worked:0} s");
        foreach (var (at, what) in b.met) Console.WriteLine($"    {VoyageBook.Hour(at)} {what}");
        foreach (var l in b.lines.Take(60)) Console.WriteLine($"    {VoyageBook.Hour(l.played)} {l.who} ({l.where}): {l.said}");
        foreach (var q in b.Dullest(8)) Console.WriteLine($"  dull: {q.minutes:0.0} min from {VoyageBook.Hour(q.from)} in {q.chapter}: {q.doing}");
        foreach (var q in b.idle.OrderByDescending(x => x.minutes).Take(6)) Console.WriteLine($"  idle: {q.minutes:0.0} min from {VoyageBook.Hour(q.from)} in {q.chapter}: {q.doing}");
        foreach (string w in b.wrong) Console.WriteLine("  WRONG " + w);
    }
}
