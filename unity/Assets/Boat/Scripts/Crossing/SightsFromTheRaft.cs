using System;
using System.Collections.Generic;
using UnityEngine;

// What somebody on the raft could point at from where she is (-somebody-comes; SeaSights, PassengerVoyage), out of what is truly laid: the rocks, the seals, the gulls and the masts on the way (SeaLaid), what lies half way until it is done with, an island nobody of the crew needs to be told of, a trade ship under way, and the two shores where somebody waits. Each keeps one name for as long as it is there. Of a gate or a row only its first stone, for it is one thing to look at. HeardOf gives the shores home has told the crew of, with whether they have been walked; an island isle gives nothing for is left out.
public struct SightIsle
{
    public long key;
    public Vector2 at;
    public float half;
}

public sealed class SightsFromTheRaft
{
    public const float RockHigh = 2.2f, MastHigh = 7f, GullsHigh = 9f, SealsHigh = 2.6f, ShipHigh = 16f, ShoreHigh = 12f, IsleHigh = 30f, LaidWithin = 1200f;
    const long HalfWayFrom = 100L, LaidFrom = 1000L, ShipsFrom = 1L << 40;

    public Vector2 home, near;
    public readonly List<SightIsle> others = new();
    public Func<IEnumerable<ThingMet>> laid, halfWay;
    public Func<Vector2, double, IEnumerable<(long key, Vector2 at)>> ships;

    public void Near(Vector2 at, double world, List<SeaSight> into)
    {
        if (laid?.Invoke() is { } things)
            foreach (var m in things)
                if (m.birds && World.Distance(m.at, at) < LaidWithin) into.Add(Of(m, LaidFrom + m.laid));
        if (halfWay?.Invoke() is { } met)
            foreach (var m in met)
                if (m.stage < ThingMet.Done && m.boat.Length == 0) into.Add(Of(m, HalfWayFrom + m.thing));
        foreach (var i in others)
            if (World.Distance(i.at, at) - i.half < SeaSight.Isles) into.Add(new SeaSight { kind = SeaSightKind.Isle, key = PassengerShores.SightOf(i.key), at = i.at, high = IsleHigh, seenFrom = SeaSight.Isles + i.half });
        if (ships != null)
            foreach (var (key, ship) in ships(at, world)) into.Add(SeaSight.Of(SeaSightKind.Sail, ShipsFrom + key, ship, ShipHigh));
        into.Add(SeaSight.Of(SeaSightKind.Shore, PassengerShores.Home, home, ShoreHigh));
        into.Add(SeaSight.Of(SeaSightKind.Shore, PassengerShores.Near, near, ShoreHigh));
    }

    public static void HeardOf(IEnumerable<ShoreTold> told, Func<long, ShoreHeardOf?> isle, HashSet<long> walked, List<ShoreHeardOf> into)
    {
        foreach (var t in told)
        {
            if (t == null || !(isle(t.to) is { } at)) continue;
            at.walked = walked.Contains(t.to);
            into.Add(at);
        }
    }

    static SeaSight Of(ThingMet m, long key)
    {
        string what = HalfWay.Things[m.thing];
        return what switch
        {
            HalfWay.Seals when m.bare => SeaSight.Of(SeaSightKind.Rock, key, m.at, RockHigh * m.large),
            HalfWay.Seals => SeaSight.Of(SeaSightKind.Seals, key, m.at, SealsHigh),
            HalfWay.Gulls => SeaSight.Of(SeaSightKind.Gulls, key, m.at, GullsHigh),
            HalfWay.Whale => SeaSight.Of(SeaSightKind.Whale, key, m.at, 2f),
            HalfWay.Mast => SeaSight.Of(SeaSightKind.Mast, key, m.at, MastHigh),
            _ => new SeaSight { kind = SeaSightKind.Rock, key = key, at = m.at, high = 1f, seenFrom = 0f },
        };
    }
}
