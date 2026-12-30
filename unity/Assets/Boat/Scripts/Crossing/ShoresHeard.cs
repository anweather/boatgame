using System;
using System.Collections.Generic;
using UnityEngine;

// What the people of one shore come to know next (SomebodyKnows), worked out on a low worker (Next) and written into the crew's book on the machine that keeps the world (Into): the nearest shore not walked, with what lies half way there; and at home with -three-hours a second one, another way over the sea and another kind of land where there is one (Also), and for both the question somebody would like answered (WonderOf). A shore told of stays told until it has been walked, but for the second one, when its kind of land has been stood on meanwhile and a kind nobody of the crew has seen lies as near.
public interface IShoresOfAWorld
{
    List<TalePlace> PlacesFrom(long from, HashSet<long> walked, float reachKm);
    ShoreTold Nearest(long from, HashSet<long> walked, AskBoat boat, float reachKm, float hour, bool anotherLand, float within);
    ShoreTold ToldFrom(long from, long by, TalePlace place, AskBoat boat, float reachKm, float hour);
    HashSet<string> LandsOf(HashSet<long> walked);
    IReadOnlyList<ShoreSign> SignsOf(long shore);
    (string thing, Vector2 at, float turn) Way(ShoreTold t, HashSet<string> given, bool whales);
    bool VillageWaits(long home, HashSet<long> walked, float reachKm);
    int PlacedKey(long shore);
}

public sealed class ShoresHeard
{
    public readonly struct Heard
    {
        public readonly ShoreTold told;
        public readonly string thing, wonder;
        public readonly Vector2 at;
        public readonly float turn;

        public Heard(ShoreTold told, (string thing, Vector2 at, float turn) way, string wonder) => (this.told, thing, at, turn, this.wonder) = (told, way.thing, way.at, way.turn, wonder);
    }

    public const float AnotherWay = 40f;
    const int WonderSalt = 1569;

    public IShoresOfAWorld isles;
    public long isle;
    public int seed;
    public HashSet<long> walked;
    public ShoreTold known, second;
    public HashSet<string> given;
    public List<ShoreAsked> asked;
    public AskBoat boat;
    public float reachKm, hour;
    public bool whales, anotherLand, two;

    bool Open(ShoreTold t) => t != null && !walked.Contains(t.to);

    public bool Tells => !Open(known);

    public bool TellsTwo => two && (!Open(second) || second.to == known?.to || StoodOnLandOf(second));

    bool Better(ShoreTold other) => !Open(second) || second.to == known?.to || other.to != second.to && !StoodOnLandOf(other);

    public bool StoodOnLandOf(ShoreTold t) => isles.LandsOf(walked).Contains(t.biome);

    ShoreTold Also(ShoreTold told)
    {
        if (isles.VillageWaits(isle, walked, reachKm)) return null;
        var places = isles.PlacesFrom(isle, walked, reachKm);
        var lands = isles.LandsOf(walked);
        var way = World.Offset(told.at, told.toward);
        float most = ThreeHours.AnotherLandWithin;
        foreach (var p in places)
            if (p.place == told.to) most += p.kmByBoat;
        TalePlace best = null;
        int kind = 0;
        foreach (var p in places)
        {
            if (p.place == told.to || p.walked || p.stormy || p.kmByBoat > most || Vector2.Angle(way, p.metresAway) < AnotherWay) continue;
            int its = p.biome == told.biome ? 1 : lands.Contains(p.biome) ? 2 : 3;
            if (its < kind || its == kind && p.kmByBoat >= best.kmByBoat) continue;
            (best, kind) = (p, its);
        }
        return best == null ? null : isles.ToldFrom(isle, KnownShores.OtherOf(isle), best, boat, reachKm, hour);
    }

    string WonderOf(ShoreTold t)
    {
        int key = isles.PlacedKey(t.to);
        if (key == 0) return null;
        var before = new List<string>();
        foreach (var a in asked) before.Add(a.wonder);
        var may = WhyThere.For(isles.SignsOf(t.to), StoodOnLandOf(t), before);
        return may.Count == 0 ? null : may[Mathf.Min(may.Count - 1, (int)(Seeded.Unit(seed, key, WonderSalt) * may.Count))].id;
    }

    ShoreTold One()
    {
        if (!Tells) return known;
        ShoreTold Next(HashSet<long> been) => isles.Nearest(isle, been, boat, reachKm, hour, anotherLand, two ? ThreeHours.AnotherLandWithin : ShoreSigns.AnotherLandWithin);
        return two && Open(second) ? Next(new HashSet<long>(walked) { second.to }) ?? Next(walked) : Next(walked);
    }

    Heard With(ShoreTold t)
    {
        var way = isles.Way(t, given, whales);
        if (way.thing != null) given.Add(way.thing);
        return new Heard(t, way, two ? WonderOf(t) : null);
    }

    public List<Heard> Next()
    {
        var heard = new List<Heard>();
        var one = One();
        if (one == null) return heard;
        if (Tells) heard.Add(With(one));
        if (TellsTwo && Also(one) is { } other && Better(other)) heard.Add(With(other));
        return heard;
    }

    public static List<ShoreTold> Into(KnownShores book, List<Heard> heard)
    {
        var fresh = new List<ShoreTold>();
        foreach (var h in heard)
        {
            if (book.From(h.told.from)?.to == h.told.to) continue;
            var told = book.Hears(h.told);
            if (h.thing != null) book.Lays(told, Array.IndexOf(HalfWay.Things, h.thing), h.at, h.turn);
            book.Asks(told, h.wonder);
            fresh.Add(told);
        }
        return fresh;
    }
}
