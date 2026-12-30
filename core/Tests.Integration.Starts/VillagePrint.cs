// A world's home village written down as text, to tell whether another machine or a changed rule makes the same: where its houses, shore and beds are, and where its people, animals and coconuts are through a day.
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class VillagePrint
{
    public static string Of(StartedWorld w, HomeVillageAlive alive, VillageBeasts beasts)
    {
        var p = w.plan;
        string houses = string.Join(";", p.huts.Select(h => FormattableString.Invariant($"{h.at.x:R} {h.at.y:R} {h.doorTo:R} {h.floor:R}")).Concat(p.shore.Select(s => FormattableString.Invariant($"{s.at.x:R} {s.at.y:R} {s.turn:R}"))).Concat(p.ways.SelectMany(o => o.line).Select(at => FormattableString.Invariant($"{at.x:R} {at.y:R}"))));
        string beds = string.Join(";", HomeNights.Beds(p).Select(b => FormattableString.Invariant($"{b.who} {b.hut} {b.at.x:R} {b.at.y:R} {b.at.z:R}")));
        return $"{Sum(houses)} {Sum(beds)} {Sum(People(w, alive, beasts))}";
    }

    static string Sum(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..12];

    public static string People(StartedWorld w, int day)
    {
        var alive = w.Alive(day, DaySky.Fair());
        return People(w, alive, new VillageBeasts(alive));
    }

    static string People(StartedWorld w, HomeVillageAlive alive, VillageBeasts beasts)
    {
        var all = new System.Text.StringBuilder();
        void Stay(float from, float to, Vector3 at) => all.Append(FormattableString.Invariant($"{from:R} {to:R} {at.x:R} {at.y:R} {at.z:R};"));
        foreach (var p in alive.life.people)
            foreach (var s in p.stays) Stay(s.from, s.to, s.Walks ? s.path[^1] : s.post.at);
        foreach (var b in beasts.all)
            foreach (var s in b.day.stays) Stay(s.from, s.to, s.Last);
        foreach (var n in Coconuts.Lying(w.home, w.seed)) Stay(0f, 0f, n);
        return all.ToString();
    }
}
