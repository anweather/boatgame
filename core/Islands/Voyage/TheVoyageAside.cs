// The three cities nobody has seen put into the whole voyage as places to go (docs/design/studies/three-cities-in-the-voyage.md), two ways: each on a way that was dull (the hollow on the raft's way home from the wright, the peak on a way home with a singer aboard, the deep on a way for timber), or all three sailed to one after the other as soon as the ship floats. What a visit costs in minutes and brings in coins and timber is this file's guess, from the briefs' own numbers; the sailing, the hours and the weather are the game's.
using System;
using System.Linq;
using UnityEngine;

public enum CitiesAside
{
    None,
    OnTheWay,
    OneAfterTheOther,
}

public sealed partial class TheVoyage
{
    public const string TheHollow = "the hollow", ThePeak = "the peak", TheDeep = "the deep";
    public const float PeakByTheWay = 1.35f;
    public const int GreenCoconuts = 12, WreckTimber = 8;
    static readonly int[] HollowPays = { 65, 35, 45 };

    public readonly CitiesAside aside;
    public readonly ThreePlaces places;
    int hollowCalls, peakCalls, deepCalls;
    bool laden;

    void Sees(double seconds, string doing, string met)
    {
        Hands(seconds, doing);
        book.Met(played, met);
    }

    void LadesForTheHollow()
    {
        if (aside != CitiesAside.OnTheWay || boat == AskBoat.Ship) return;
        Hands(GreenCoconuts * ACoconut, "gathering green coconuts for the hollow");
        laden = true;
    }

    bool PeakLiesOnTheWay => aside == CitiesAside.OnTheWay && boat == AskBoat.Ship && peakCalls == 0 && ThreePlaces.Turn(at, places.peak.centre, homeIsle.centre) < PeakByTheWay;

    void TheHollowByTheWay()
    {
        if (aside == CitiesAside.OnTheWay && boat != AskBoat.Ship && NearestTo(at) == cityIsle) Hollow();
    }

    void Hollow()
    {
        Sails(places.hollow, ThreePlaces.HollowReach, TheHollow);
        Pass(Lands, "landing");
        if (hollowCalls++ == 0)
        {
            book.Met(played, "smoke out of a hill and no house under it");
            Sees(180.0, "looking for who makes the smoke", "a sea cave that breathes warm air");
            Sees(240.0, "diving through and going on by torch", "a torch's flame that leans one way");
            Sees(300.0, "going through the dark", "a hall so wide that the torch shows no wall");
            Sees(300.0, "going through the dark", "the ledge, and a town's lamps twice, once in black water");
            Sees(360.0, "going down into the hollow", "everybody moving with one spot of sun");
            Sees(420.0, "walking the hollow", "a lamp with a lid, to talk with over the water");
            Sees(180.0, "going out by the water gate", "a green cove nobody sees from the sea");
            if (laden) Paid();
            return;
        }
        book.Met(played, "in by the water gate, known now");
        Hands(300.0, "a stop in the hollow");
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
        peakCalls++;
        Sails(places.peak.centre, ThreePlaces.PeakReach, ThePeak);
        Pass(Lands, "landing");
        book.Met(played, "a harbour in rain, and a rope that goes up into the cloud");
        Sees(300.0, "climbing through the wood", "the wood drips: this is the cloud");
        Sees(360.0, "climbing in the grey", "somebody heard long before they are seen");
        Sees(360.0, "climbing in the grey", "out: gold, and a sea of cloud");
        Sees(300.0, "going up the bare ridge", "a town that hangs over nothing");
        Sees(420.0, "walking the peak", "water in split bamboo along every street");
        Sees(420.0, "walking the peak", "a small kite, given, that knows tomorrow's wind");
        if (Hour is < 17f or > 20f) UntilHour(17f, "waiting for the evening on the Lip");
        Sees(240.0, "standing on the Lip", "the weather from above, lit from inside");
        Sees(180.0, "going down in the basket", "the grey again, and the harbour");
    }

    void Deep()
    {
        Sails(places.deep, 200f, "the light in the water");
        if (deepCalls++ > 0)
        {
            book.Met(played, "two pulls on the cord, and somebody pulls back");
            Hands(480.0, "heaving up what they have tied on");
            return;
        }
        book.Met(played, "two dark round holes in the water, and a light under them");
        Sees(300.0, "letting the bell down", "a hand on the bell's rim that is not a friend's");
        Sees(360.0, "sitting in a bell of air", "a town that hangs on the wall under the sea");
        Sees(300.0, "being carried through the town", "a market in two shafts of sun");
        Sees(360.0, "walking on nothing with them", "their skin when they see a flame for the first time");
        Sees(300.0, "being shown where the ships lie", "a ship upside down, and people in her windows");
        Sees(300.0, "heaving the bell up", "the lamp stays below");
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
        if (places == null || trip > 1) return false;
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
        return $"| {seed} | {aside} | {floats:0.0} | {At("smoke out of a hill"):0.0} | {At("a harbour in rain"):0.0} | {At("two dark round holes"):0.0} | {storm:0.0} | {last:0.0} | {dull.Count} | {dull.Sum(q => q.minutes):0} | {worst} | {book.wrong.Count} |";
    }
}
