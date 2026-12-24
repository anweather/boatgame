using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who of the crew knows where they are (#1670): the players near each other are one company, and a company is sure of its place while one of them sees land the chart knows, or stands ashore. Out of sight of it the last sure place stays, with the hour and the heading, and what is seen and sailed from there is held back until known land is in sight again, when it all goes on the chart at once. Friends parted chart each what they see themselves (own), and put it together when they meet. Everybody together and sure is the chart as it always was. Fed about once a second by the host; ChartCrewSaved writes it.
public struct CrewEye
{
    public string who, boat;
    public AskBoat kind;
    public Vector2 at, eye;
    public float eyeHeight, clear, height, heading, hour, moon;
    public bool ashore, landed;
    public ChartPlace[] visits;
}

public sealed class Company
{
    public readonly SortedSet<string> who = new(System.StringComparer.Ordinal);
    public bool sure = true;
    public Vector2 at;
    public float heading, hour;
    public string line = ChartTrack.Unnamed;
    public bool afoot;
    public AskBoat kind;
    public Chart own, held;
    public long found;
    public float unseen, foundAgo;

    public bool Plain => sure && found == 0L && own == null;

    public Company Parted()
    {
        var c = new Company { sure = sure, at = at, heading = heading, hour = hour, line = line, afoot = afoot, kind = kind, unseen = unseen };
        c.own = Copy(own);
        c.held = Copy(held);
        return c;
    }

    static Chart Copy(Chart chart)
    {
        if (chart == null) return null;
        var copy = chart.Beside();
        copy.Join(chart);
        return copy;
    }
}

public sealed class ChartCrew
{
    public const float TogetherWithin = 500f, SureFor = 20f, FoundShownFor = 90f;

    public readonly KnownInSight sight;
    public readonly List<Company> companies = new();
    public int Finds { get; private set; }

    public ChartCrew(KnownInSight sight = null) => this.sight = sight ?? new KnownInSight();

    public Company Of(string who)
    {
        foreach (var c in companies)
            if (c.who.Contains(who)) return c;
        return null;
    }

    public void Step(Chart chart, IReadOnlyList<CrewEye> eyes, float seconds)
    {
        if (chart.whole || eyes.Count == 0) return;
        var groups = Groups(eyes);
        var now = new List<Company>();
        foreach (var group in groups) now.Add(Meet(chart, group));
        var gone = companies.Where(c => !c.who.Overlaps(eyes.Select(e => e.who))).ToList();
        foreach (var c in gone) PutAway(chart, c);
        companies.Clear();
        companies.AddRange(now);
        for (int k = 0; k < groups.Count; k++) Step(chart, companies[k], groups[k], groups.Count == 1, seconds);
    }

    static void PutAway(Chart chart, Company c)
    {
        chart.Join(c.own);
        chart.Join(c.held);
    }

    static List<List<CrewEye>> Groups(IReadOnlyList<CrewEye> eyes)
    {
        var groups = new List<List<CrewEye>>();
        foreach (var eye in eyes)
        {
            var near = groups.Where(g => g.Exists(o => Together(o, eye))).ToList();
            var joined = new List<CrewEye> { eye };
            foreach (var g in near)
            {
                joined.AddRange(g);
                groups.Remove(g);
            }
            groups.Add(joined);
        }
        return groups;
    }

    static bool Together(CrewEye a, CrewEye b) => a.boat != null && a.boat == b.boat || World.Distance(a.at, b.at) <= Mathf.Min(TogetherWithin, Mathf.Min(a.clear, b.clear));

    Company Meet(Chart chart, List<CrewEye> group)
    {
        var were = companies.Where(c => group.Exists(e => c.who.Contains(e.who))).ToList();
        Company met;
        if (were.Count == 1 && were[0].who.Count == group.Count && group.TrueForAll(e => were[0].who.Contains(e.who))) return were[0];
        if (were.Count == 0) met = new Company { at = group[0].at };
        else
        {
            var best = were.Find(c => c.sure) ?? were[0];
            met = best.Parted();
            foreach (var other in were)
            {
                if (other == best) continue;
                Onto(chart, ref met.own, other.own);
                if (other.held == null) continue;
                if (met.sure) Onto(chart, ref met.own, other.held);
                else Onto(chart, ref met.held, other.held);
            }
        }
        foreach (var e in group) met.who.Add(e.who);
        return met;
    }

    static void Onto(Chart chart, ref Chart onto, Chart from)
    {
        if (from == null) return;
        onto ??= chart.Beside();
        onto.Join(from);
    }

    void Step(Chart chart, Company c, List<CrewEye> eyes, bool everybody, float seconds)
    {
        ChartedIsland seen = null;
        bool ashore = false;
        foreach (var e in eyes)
        {
            ashore |= e.ashore;
            seen ??= sight.Of(chart, e.eye, e.eyeHeight, e.clear, e.hour, e.moon) ?? sight.Of(c.own, e.eye, e.eyeHeight, e.clear, e.hour, e.moon);
        }
        bool knows = seen != null || ashore;
        if ((c.foundAgo += seconds) > FoundShownFor) c.found = 0L;
        if (knows)
        {
            c.unseen = 0f;
            var first = eyes[0];
            (c.at, c.heading, c.hour, c.kind, c.afoot, c.line) = (first.at, first.heading, first.hour, first.kind, first.boat == null, first.boat ?? first.who);
        }
        else if (c.sure && (c.unseen += seconds) >= SureFor) c.sure = false;
        bool back = knows && !c.sure;
        if (back) c.sure = true;
        if (everybody && c.own != null)
        {
            chart.Join(c.own);
            c.own = null;
        }
        if (c.sure && !everybody) c.own ??= chart.Beside();
        var onto = !c.sure ? c.held ??= chart.Beside() : everybody ? chart : c.own;
        if (c.sure && c.held != null)
        {
            onto.Join(c.held);
            c.held = null;
        }
        foreach (var e in eyes) Tell(onto, e);
        if (!back) return;
        Finds++;
        c.found = seen?.key ?? Under(onto, eyes);
        c.foundAgo = 0f;
    }

    static long Under(Chart chart, List<CrewEye> eyes)
    {
        foreach (var e in eyes)
            if (e.ashore && chart.LandedOn(e.at, out long key)) return key;
        return 0L;
    }

    void Tell(Chart chart, CrewEye e)
    {
        chart.Look(e.eye, e.eyeHeight, sight.ByLight(e.clear, e.hour, e.moon));
        if (e.boat != null) chart.Sailed(e.at, e.boat, e.kind);
        else chart.Afoot(e.at, e.who);
        if (!e.ashore) return;
        if (e.landed) chart.Landed(e.at);
        chart.Walked(e.at, e.height);
        if (e.visits == null) return;
        foreach (var place in e.visits) chart.Visited(place);
    }
}
