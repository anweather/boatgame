// The three cities nobody has seen put into the whole voyage as places to go (docs/design/studies/three-cities-in-the-voyage.md), two ways: each on a way that was dull (the hollow on the raft's way home from the wright, the peak on a way home with a singer aboard, the deep on a way for timber), or all three sailed to one after the other as soon as the ship floats. What a visit costs in minutes and brings in coins and timber is this file's guess, from the briefs' own numbers; the sailing, the hours and the weather are the game's.
using System;
using System.Linq;
using UnityEngine;

public enum CitiesAside
{
    None,
    OnTheWay,
    AndBack,
    OnPurpose,
    OneAfterTheOther,
}

public sealed partial class TheVoyage
{
    public const string TheHollow = "the hollow", ThePeak = "the peak", TheDeep = "the deep";
    public const int GreenCoconuts = 12, WreckTimber = 8;
    static readonly int[] HollowPays = { 65, 35, 45 };

    public readonly CitiesAside aside;
    public readonly ThreeSites places;
    int hollowCalls, peakCalls, deepCalls;
    bool laden;
    int nights;

    void NightsAtSea(double from, double to) => nights += NightCount.Between(from, to, pace);

    void Sees(double seconds, string doing, string met)
    {
        Hands(seconds, doing);
        book.Met(played, met);
    }

    void Visits((double seconds, string doing, string met)[] rows)
    {
        foreach (var v in rows) Sees(v.seconds, v.doing, v.met);
    }

    void LadesForTheHollow()
    {
        if (!ByTheWay || boat == AskBoat.Ship) return;
        Hands(GreenCoconuts * ACoconut, "gathering green coconuts for the hollow");
        laden = true;
    }

    bool PeakLiesOnTheWay => ByTheWay && boat == AskBoat.Ship && (peakCalls == 0 || GoesBack) && ThreeSites.Turn(NearestTo(at)?.centre ?? at, places.peak.at, homeIsle.centre) < Mathf.Max(ThreeNumbers.PeakByTheWay, places.peak.way + 0.05f);

    void TheHollowByTheWay()
    {
        if (ByTheWay && boat != AskBoat.Ship && NearestTo(at) == cityIsle) Hollow();
    }

    void Hollow()
    {
        Sails(places.hollow.at, places.hollow.reach, TheHollow);
        Pass(Lands, "landing");
        if (hollowCalls++ == 0)
        {
            book.Met(played, "smoke out of a hill and no house under it");
            Visits(ThreeVisits.Hollow);
            Comes(FarTown.Hollow, TheHollow, (Brought.Timber, 1, CarriesALog, "carrying a log in from the raft"));
            if (laden) Paid();
            return;
        }
        book.Met(played, "in by the water gate, known now");
        Hands(ThreeVisits.HollowAgain, "a stop in the hollow");
        Comes(FarTown.Hollow, TheHollow, (Brought.Nut, 1, 0.0, "setting a nut in the box"), (Brought.Cloth, hollowCalls > 3 ? 1 : 0, 0.0, "hanging a red cloth"));
        if (laden) Paid();
    }

    void Paid()
    {
        laden = false;
        int coins = HollowPays[Math.Min(hollowCalls, HollowPays.Length) - 1];
        asks.Purse(Purse).coins += coins;
        book.Met(played, $"the hollow pays {coins} for {GreenCoconuts} green coconuts");
    }

    void Peak()
    {
        if (GoesBack) Hands(FishesTwo, "fishing for the peak's hooks");
        Sails(places.peak.at, places.peak.reach, ThePeak);
        Pass(Lands, "landing");
        if (peakCalls++ > 0)
        {
            PeakOnceMore();
            Comes(FarTown.Peak, ThePeak, (Brought.Fish, 2, 0.0, "hanging fish on the hooks"), (Brought.Salt, 1, 0.0, "laying a cake of salt in the dish"));
            return;
        }
        book.Met(played, "a harbour in rain, and a rope that goes up into the cloud");
        Visits(ThreeVisits.PeakUp);
        Comes(FarTown.Peak, ThePeak, (Brought.Fish, 2, 0.0, "hanging fish on the hooks"));
        if (Hour is < 17f or > 20f) UntilHour(17f, "waiting for the evening on the Lip");
        Visits(ThreeVisits.PeakDown);
    }

    void Deep()
    {
        Sails(places.deep.at, 200f, "the light in the water");
        if (deepCalls++ > 0)
        {
            book.Met(played, "two pulls on the cord, and somebody pulls back");
            Hands(DeepAgain, "heaving up what they have tied on");
            Comes(FarTown.Deep, TheDeep);
            if (GoesBack) book.Met(played, $"{CityVisits.Lamps(brought)} lamps swim round the bell");
            return;
        }
        book.Met(played, "two dark round holes in the water, and a light under them");
        Visits(ThreeVisits.Deep);
        Comes(FarTown.Deep, TheDeep, (Brought.Flame, 1, 60.0, "setting a burning lamp on the shell"));
    }

    void ACityEach()
    {
        if (places == null || aside != CitiesAside.OneAfterTheOther) return;
        foreach (var visit in new Action[] { Hollow, Peak, Deep })
        {
            Leaves();
            visit();
            Lies(homeIsle, "home");
            if (Hour is > 21f or < 5f) UntilHour(6f, "sleeping at home");
        }
    }

    void ThePeakIfUnseen()
    {
        if (places == null || peakCalls > 0) return;
        Peak();
        Lies(homeIsle, "home");
    }

    bool TimberFromTheDeep(int trip)
    {
        if (places == null || trip > 1 && !GoesBack) return false;
        Deep();
        Sails(EveningDoorPlace.Centre, EveningDoorPlace.Half, "the new home");
        Pass(Lands, "landing");
        return true;
    }

    public string Tally()
    {
        double At(string start) => book.met.Where(m => m.what.StartsWith(start, StringComparison.Ordinal)).Select(m => m.played / 3600.0).DefaultIfEmpty(double.NaN).First();
        double floats = At("she goes down the slip"), storm = book.chapters.Find(c => c.name == Storm)?.began / 3600.0 ?? double.NaN, last = book.chapters[^1].ended / 3600.0;
        var dull = book.quiet.Where(q => q.minutes >= 20.0).ToList();
        string worst = string.Join(", ", book.Dullest(3).Select(q => $"{q.minutes:0} {q.doing}"));
        return $"| {seed} | {aside} | {floats:0.0} | {At("smoke out of a hill"):0.0} | {At("a harbour in rain"):0.0} | {At("two dark round holes"):0.0} | {storm:0.0} | {last:0.0} | {nights} | {dull.Count} | {dull.Sum(q => q.minutes):0} | {worst} | {book.wrong.Count} |";
    }
}
