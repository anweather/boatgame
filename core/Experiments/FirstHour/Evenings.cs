// The first evening played by every kind of crew (EveningCrew) in one world: `first-hour <world> hens-at <kind> <moment> <seconds after> <file>` writes one moment for the kit bench, whose own village is world 0; `first-hour <world> hens` says how each went, and tells the good pair's, the clumsy pair's and the lonely one's from moment to moment.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Evenings
{
    public const float From = 19.2f;
    public const int TheBenchs = 0;
    const double Clock0 = 50000.0;

    public static string Repository()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return d.FullName;
    }

    public static HomeVillageAlive Village(int seed, int day = 0, DaySky sky = null)
    {
        string people = Path.Combine(Repository(), "unity", "Assets", "Boat", "People");
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(people, "people.txt")), File.ReadAllText(Path.Combine(people, "parts.txt")));
        if (seed == TheBenchs) HomeIslandGround.Fill();
        var plan = seed == TheBenchs ? HomeVillageMade.Plan : HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        return HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, PersonFrame.Read(File.ReadAllText(Path.Combine(people, "bodies.txt"))), day, sky ?? DaySky.Fair());
    }

    public static EveningCrew Played(int seed, EveningKind kind, float hour = From, float slow = 1f, bool waits = false)
    {
        var alive = Village(seed);
        var beasts = new VillageBeasts(alive, true);
        if (beasts.HensOut == null) return null;
        var crew = new EveningCrew(beasts, kind, beasts.big.Nearest(alive.plan.site.middle + new Vector2(3f, -3f))) { slow = slow };
        double world = crew.Plays(Clock0, alive.SecondsAt(hour), 24f * alive.secondsAnHour - 0.5f, waits);
        if (!double.IsNaN(crew.Ended)) return crew;
        var next = Village(seed, 1);
        crew.Midnight(new VillageBeasts(next, true));
        crew.Plays(world + 0.5, 0f, next.SecondsAt(6.5f), waits);
        return crew;
    }

    public static IEnumerable<string> At(int seed, EveningKind kind, string moment, float after, string file)
    {
        var alive = Village(seed);
        var beasts = new VillageBeasts(alive, true);
        var crew = new EveningCrew(beasts, kind, beasts.big.Nearest(alive.plan.site.middle + new Vector2(3f, -3f)));
        double world = Clock0;
        float t = alive.SecondsAt(From);
        double until = double.PositiveInfinity;
        for (; world < until && t < 24f * alive.secondsAnHour - 1f; world += HensOut.Tick, t += HensOut.Tick)
        {
            crew.Steps(world, t);
            if (double.IsPositiveInfinity(until) && crew.book.Any(l => l.Contains(moment))) until = world + after;
        }
        var people = crew.Where(world).ToList();
        File.WriteAllLines(file, new[] { FormattableString.Invariant($"{world:0.00}"), beasts.HensOut.said.Text }.Concat(people.Select(p => FormattableString.Invariant($"{p.who} {p.at.x:0.00} {p.at.y:0.00} {p.turn:0}"))));
        yield return FormattableString.Invariant($"hour {alive.HourAt(t):0.000}, the pole's foot {beasts.HensOut.foot}, the pole {beasts.PoleAt}, the fire {alive.plan.site.middle}");
        foreach (var p in people) yield return FormattableString.Invariant($"player {p.who} {p.at} turned {p.turn:0}{(p.lamp ? ", the lamp" : "")}");
        foreach (var h in beasts.HensOut.said.hens) yield return $"hen {h.does} {h.At(world)} facing {h.Facing(world) * Mathf.Rad2Deg:0}";
    }

    public static IEnumerable<string> Of(int seed)
    {
        var kinds = (EveningKind[])Enum.GetValues(typeof(EveningKind));
        var played = kinds.AsParallel().AsOrdered().Select(k => (k, crew: Played(seed, k))).ToList();
        foreach (var (k, c) in played)
        {
            if (c == null) { yield return "no pole here"; yield break; }
            var gaps = c.moments.Zip(c.moments.Skip(1), (a, b) => b - a).DefaultIfEmpty(0.0).Max();
            yield return FormattableString.Invariant($"{k,-8} {(double.IsNaN(c.Ended) ? "not in" : $"in after {c.Took / 60.0:0.0} min")}, {c.Brought} by hand, {c.Frights} frights, {c.Spilt} out of the arms, {c.book.Count} moments, longest quiet {gaps:0} s, {c.Words} letters told");
        }
        foreach (var (k, c) in played.Where(p => p.k is EveningKind.Good or EveningKind.Clumsy or EveningKind.Alone or EveningKind.Wanders or EveningKind.Late))
        {
            yield return $"## {k}";
            foreach (string line in c.book) yield return line;
        }
    }
}
