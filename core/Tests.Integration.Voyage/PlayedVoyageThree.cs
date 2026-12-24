// The played voyage (PlayedVoyage) with the three cities nobody has seen on its way (ThreeSites; three null: without them, as ever): the hollow on the raft's first way home from the shipbuilders, the peak on the first way home with a singer that passes it, or on purpose before the Evening Door when none does, the deep under the way home from the Door. What a visit costs is ThreeVisits, no coins are earned by it. And what a passage costs a crew: those of twenty minutes of play and more, and the nights that pass under way.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed partial class PlayedVoyage
{
    public const double LongPassage = 20.0;

    public ThreeSites three;
    public readonly List<(string to, double minutes)> passages = new();
    public readonly SortedDictionary<string, double> stoodAt = new(StringComparer.Ordinal);
    public int nights;

    void Passed(string to, double minutes, double left)
    {
        passages.Add((to, minutes));
        nights += NightCount.Between(left, world, weather);
    }

    static (List<Vector2> there, List<Vector2> on) By(List<Vector2> way, ThreeSite site)
    {
        int after = 0;
        float least = float.PositiveInfinity;
        for (int k = 0; k + 1 < way.Count; k++)
        {
            float more = World.Distance(way[k], site.at) + World.Distance(site.at, way[k + 1]) - World.Distance(way[k], way[k + 1]);
            if (more >= least) continue;
            (least, after) = (more, k);
        }
        var toward = World.Offset(site.at, way[after]);
        var lands = site.at + toward.normalized * Mathf.Min(site.reach, toward.magnitude);
        return (way.Take(after + 1).Append(World.Near(lands, way[after])).ToList(), way.Skip(after + 1).Prepend(World.Near(lands, way[after + 1])).ToList());
    }

    void Visits(string what, params (double seconds, string doing, string met)[][] rows)
    {
        stoodAt[what] = Hours;
        foreach (var v in rows.SelectMany(r => r)) Hands("the three cities", v.seconds);
    }

    bool Unseen(string what) => three != null && !stoodAt.ContainsKey(what);

    bool SailsBy(List<Vector2> way, AskBoat boat, string home, string what, ThreeSite site, Action visit)
    {
        var (there, on) = By(way, site);
        if (!Sails(there, boat, "to " + what)) return false;
        visit();
        return Sails(on, boat, home);
    }

    bool HomeByTheHollow(List<Vector2> way) => Unseen("the hollow") ? SailsBy(way, AskBoat.Raft, "home", "the hollow", three.hollow, () => Visits("the hollow", ThreeVisits.Hollow)) : Sails(way, AskBoat.Raft, "home");

    void ThePeak()
    {
        Visits("the peak", ThreeVisits.PeakUp);
        if (Hour is < 17f or > 20f) SitsUntil(Next(17f), "the evening on the peak");
        Visits("the peak", ThreeVisits.PeakDown);
    }

    bool HomeByThePeak(List<Vector2> way, int city)
    {
        bool passes = Unseen("the peak") && ThreeSites.Turn(sea.cities.Find(c => c.place == city).centre, three.peak.at, World.HomeCentre) < Mathf.Max(ThreeNumbers.PeakByTheWay, three.peak.way + 0.05f);
        return passes ? SailsBy(way, AskBoat.Ship, "home with a guest", "the peak", three.peak, ThePeak) : Sails(way, AskBoat.Ship, "home with a guest");
    }

    bool ToThePeakIfUnseen(Vector2 dock)
    {
        if (!Unseen("the peak")) return true;
        AtSea();
        if (!SailsBy(new List<Vector2> { dock, dock }, AskBoat.Ship, "home from the peak", "the peak", three.peak, ThePeak)) return false;
        AtHome();
        return true;
    }

    bool HomeOverTheDeep(List<Vector2> way) => Unseen("the deep") ? SailsBy(way, AskBoat.Ship, "home to tell of it", "the deep", three.deep, () => Visits("the deep", ThreeVisits.Deep)) : Sails(way, AskBoat.Ship, "home to tell of it");

    public string Counted()
    {
        double ship = chapters.Find(c => c.name == "the launch")?.began / 3600.0 ?? double.NaN;
        var dull = passages.Where(p => p.minutes >= LongPassage).ToList();
        string At(string what) => stoodAt.TryGetValue(what, out double hour) ? hour.ToString("0.0", CultureInfo.InvariantCulture) : "-";
        return string.Format(CultureInfo.InvariantCulture, "COUNTED|{0}|{1}|{2}|{3}|{4:0.0}|{5}|{6}|{7}|{8:0.0}|{9}|{10:0}|{11:0}|{12}|{13}", seed, players, pace.name, three == null ? "without" : three.far ? "far" : "near", ship, At("the hollow"), At("the peak"), At("the deep"), Hours, dull.Count, dull.Sum(p => p.minutes), dull.Select(p => p.minutes).DefaultIfEmpty(0.0).Max(), nights, faults.Count);
    }
}
