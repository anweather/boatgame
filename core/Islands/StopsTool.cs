// The island tool's `stops [home] [castle] [chart] [isles [thousandths of a second the workers have before one goes]] [weather]`: what the game's plain rules ask of the thread that draws, a step of a tenth to a quarter of a second at a time over a game day, each step timed by itself (brief 627). A mean says nothing of a stop: here is each rule's longest step, when it was, its first step and how many took over five thousandths of a second. .NET's times; the game's own Mono takes two to nine times as long.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class StopsTool
{
    const string Timing = "a step";
    static double spent;

    static double Ms(Action ask)
    {
        using (Cost.Of(Timing)) ask();
        double all = Cost.SpentSince(Array.Empty<long>(), name => name == Timing), ms = all - spent;
        spent = all;
        return ms;
    }

    static void Row(string what, float from, float step, int steps, Action<float> ask)
    {
        double most = 0.0, first = 0.0, sum = 0.0;
        float at = from;
        int over = 0, sweeps = GC.CollectionCount(2);
        for (int k = 0; k < steps; k++)
        {
            float t = from + k * step;
            double ms = Ms(() => ask(t));
            sum += ms;
            if (k == 0) { first = ms; continue; }
            if (ms > 5.0) over++;
            if (ms > most) (most, at) = (ms, t);
        }
        Console.WriteLine(FormattableString.Invariant($"{what,-52} first {first,7:0.0} ms, most after {most,7:0.00} ms at {at,7:0.0}, mean {sum / steps,7:0.000}, over 5 ms {over}, whole sweeps {GC.CollectionCount(2) - sweeps}"));
    }

    static void Home()
    {
        const int Seed = 1;
        var rows = new PeopleRows(File.ReadAllText(LitterTool.Boat("Boat", "People", "people.txt")), File.ReadAllText(LitterTool.Boat("Boat", "People", "parts.txt")));
        var frames = PersonFrame.Read(File.ReadAllText(LitterTool.Boat("Boat", "People", "bodies.txt")));
        HomeVillageLaid.Made = true;
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(Seed));
        var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, 3, TalkTowns.SkyOf(Seed, World.Of(plan.site.middle), 3, TalkSettings.Default, PaceSettings.Default));
        var fire = plan.site.middle;
        var eye = new Vector3(fire.x, HomeVillageAlive.Ground(plan, fire) + 1.6f, fire.y);
        float from = alive.SecondsAt(6f);
        Row($"home: where each of its {alive.life.people.Count} is", from, 0.25f, 3200, t => { foreach (var one in alive.life.people) alive.life.Now(one, t); });
        var beasts = new VillageBeasts(alive);
        var with = new List<BeastCrew> { new() { who = 0, feet = eye - Vector3.up * 1.6f, hand = eye, known = true } };
        var others = alive.life.people.ConvertAll(o => alive.life.Now(o, from).at);
        for (int hour = 8; hour <= 22; hour += 7)
        {
            var again = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, 4, TalkTowns.SkyOf(Seed, World.Of(plan.site.middle), 4, TalkSettings.Default, PaceSettings.Default));
            again.NightLaid();
            float late = again.SecondsAt(hour);
            Row($"home: the next day come upon at {hour}, its people", late, 0.25f, 40, t => { foreach (var one in again.life.people) again.life.Now(one, t); });
            var herd = new VillageBeasts(again);
            Row($"home: the next day come upon at {hour}, its animals", late, 0.25f, 40, t => herd.Step(7200.0 + t, t, with, others));
        }
        Row("home: its animals", from, 0.25f, 3200, t =>
        {
            foreach (var o in alive.life.people)
            {
                var n = default(LiveNow);
                beasts.Seen(o.index, ref n, t);
            }
            beasts.Step(3600.0 + t, t, with, others);
        });
    }

    static void Castle()
    {
        const float Hour = 50f, AsksWithin = 175f, AsksEvery = 0.6f;
        string folder = LitterTool.Boat("Resources", CastleKept.Folder);
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        _ = new CastleTown(plan);
        var kept = CastleKept.Read(File.ReadAllBytes(Path.Combine(folder, CastleKept.File + ".bytes")));
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(folder, "people.txt")), "");
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt")));
        CastleAlive Lives(int day) => new(1, kept.folk, Vector2.zero, rows, frames, Hour, day, null, CastleGates.Spans(plan), Array.Empty<CastleAlive.Shut>());
        var alive = Lives(3);
        var one = kept.folk[kept.folk.Count / 2];
        var eye = new Vector3(one.at.x, one.high + 1.6f, one.at.y);
        var people = alive.life.people;
        var asked = people.Select(_ => -1e9f).ToArray();
        var near = new bool[people.Count];
        Row($"castle: where each of its {people.Count} is", 6f * Hour, 0.1f, 4000, t =>
        {
            for (int k = 0; k < people.Count; k++)
            {
                if (Mathf.Abs(t - asked[k]) >= AsksEvery)
                {
                    asked[k] = t - AsksEvery * 0.5f * Seeded.Unit(k, 18280);
                    near[k] = alive.life.PlaceAt(people[k], t) is { } at && (at - eye).sqrMagnitude < AsksWithin * AsksWithin;
                }
                if (near[k]) alive.life.Now(people[k], t);
            }
        });
        CastleHerd Herd() => new(kept.beasts, plan.ground.High, Vector2.zero, 1, 3, Hour);
        var herd = Herd();
        var with = new List<BeastCrew> { new() { who = 0, feet = eye, hand = eye, known = true } };
        Row($"castle: its {herd.all.Count} animals", 6f * Hour, 0.1f, 4000, t => herd.Step(3600.0 + t, t, with, Array.Empty<Vector3>()));
        herd = Herd();
        Row("castle: its animals, come upon late in the day", 16f * Hour, 0.1f, 1000, t => herd.Step(3600.0 + t, t, with, Array.Empty<Vector3>()));
        Row("castle: a day laid anew", 4f, 1f, 3, t => Lives((int)t));
    }

    static void Chart()
    {
        foreach (var (name, middle, sails) in new[] { ("valley", IslandPlan.ValleyCentre, false), ("castle town", new Vector2(-12000f, 12000f), false), ("sailing", new Vector2(6000f, 9000f), true) })
        {
            var chart = new Chart(1);
            Row($"chart: what is in sight, {name}", 0f, 1f, 600, t => chart.Look(middle + (sails ? new Vector2(10f * t, 3f * t) : new Vector2(300f * Mathf.Sin(t * 0.004f), 300f * Mathf.Cos(t * 0.004f))), sails ? 5f : 60f, 40000f));
        }
        var far = new Chart(1);
        Row("chart: one jumps thirty kilometres, twenty times", 0f, 1f, 20, t => far.Look(new Vector2(30000f * (t % 5f), 30000f * (Mathf.Floor(t / 5f) - 2f)), 60f, 40000f));
        var plans = new List<IslandPlan>();
        Row("the islands round one after such a jump, the plans alone", 0f, 1f, 20, t => IslandPlan.Near(1, new Vector2(-30000f * (1f + t % 5f), 30000f * (Mathf.Floor(t / 5f) - 2f)), 40000f, plans));
    }

    static void Isles()
    {
        MadeIslands.Use(true);
        Row("islands: the world laid out", 0f, 1f, 1, _ => (IslandPlan.Source as MadeIslands).PlacedIn(1));
        System.Threading.Thread.Sleep(waits);
        var plans = new List<IslandPlan>();
        Row("islands: those round one, sailing at ten metres a second", 0f, 1f, 1800, t => IslandPlan.Near(1, new Vector2(6000f + 10f * t, 9000f + 3f * t), 25000f, plans));
        Row("islands: one jumps thirty kilometres, twenty times", 0f, 1f, 20, t => IslandPlan.Near(1, new Vector2(-30000f * (1f + t % 5f), 30000f * (Mathf.Floor(t / 5f) - 2f)), 40000f, plans));
    }

    static void Weather()
    {
        var pace = PaceSettings.Default;
        var fire = IslandPlan.ValleyCentre;
        Row("weather: what stops a passage, looked for each ten seconds", 0f, 10f, 180, t => HurryWatch.Signs(1, fire, t, pace, 0f));
        Row("weather: what stops the passing of time, each ten seconds", 0f, 10f, 180, t => PassingTime.StormSigns(1, fire, t, pace, 0f));
        var cloth = new TableCloth(1, fire, pace);
        Row("weather: the cloth on a table hill, each quarter hour", 0f, 1f, 96, t => cloth.Quarter((long)t));
    }

    static int waits;

    public static int Run(string[] args)
    {
        Cost.CountThisThread();
        bool All(string name) => args.Length < 2 || args.Contains(name);
        if (All("home")) Home();
        if (All("castle")) Castle();
        if (All("chart")) Chart();
        if (int.TryParse(args[^1], out int ms)) waits = ms;
        if (All("isles")) Isles();
        if (All("weather")) Weather();
        return 0;
    }
}
