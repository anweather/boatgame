using System.Collections.Generic;

// What a village notices of the crew, turned into the deeds its people speak of (#1567, SpokenBook): stepped with what can be seen of them now (CrewSeen), it marks when the last of them is out of the village's sight and, when one is seen again, what they came home from and how: after two days or more, without the sail they left with, with no boat at all, out of a storm, with somebody new. The things that happen once (a first fish sold, the raft's hut, her lamp, the ship begun, afloat, the first landfall, coconuts sold where none grow, the Door, a job of resin or of flax brought home, when they say that it is enough) are marked the first time they are seen. The new home (#1631) has days of its own: the first of them ashore, the first roof whole, the last, and the day nothing is left to make. The great storm over home (S10) marks two of its own: its signs come (Swell) and the village in the morning after it (Ruin). Whether they were gone, and how they came, is each village's own to have seen (At): the second village's is written under its own name in the one book, home's as it always was. To the second village a crew that comes in with no mast has lost one, wherever they set out from. A parcel between the two villages (OfOne: given into the crew's hands, come, come wet, lost) is one person's, whoever sent it or it is for, and is told by the board. What the game cannot say yet is left false and nobody speaks of it.
public struct CrewSeen
{
    public bool anyHome, inAStorm, hasABoat, hasASail, noMast, guest;
    public bool soldAFish, hut, lamp, lampFound, shipBegun, shipAfloat, landedNear, soldAtTheNear, foundTheDoor, sailsWithNoArrow, broughtResin, broughtFlax;
    public bool ashore, firstRoof, lastRoof, nothingLeft;
}

public static class CrewWatched
{
    public const int LongAway = 2;
    public const string Catch = "catch", Hut = "hut", Lamp = "lamp", Found = "found-lamp", Back = "back", NoSail = "nosail", Swam = "swam", Rode = "rode", Ship = "ship", Afloat = "afloat", Guest = "guest", Near = "near", Brought = "brought", Door = "door", Swell = "swell", Ruin = "ruin", Ashore = "ashore", Roof = "roof", Roofs = "roofs", Quiet = "quiet", NoArrow = "noarrow", ResinHome = "resin", FlaxHome = "flax";
    public const string Sent = "parcel-sent", Parcel = "parcel", ParcelWet = "parcel-wet", ParcelLost = "parcel-lost";
    public const string Lids = "lids", LastBoat = "lastboat";
    public static readonly string[] BehindASwitch = { Lids, LastBoat };
    public static readonly string[] OfOne = { Sent, Parcel, ParcelWet, ParcelLost };
    public static readonly string[] Deeds = { Catch, Hut, Lamp, Found, Back, NoSail, Swam, Rode, Ship, Afloat, Guest, Near, Brought, Door, Swell, Ruin, Ashore, Roof, Roofs, Quiet, NoArrow, ResinHome, FlaxHome, Sent, Parcel, ParcelWet, ParcelLost };
    const string Out = "out", OutSailing = "out-sailing", OutInABoat = "out-in-a-boat", OutInAStorm = "out-in-a-storm";

    static readonly HashSet<string> seenThere = new() { Back, NoSail, Swam, Rode, Guest, Swell, Ruin, SpokenBook.StormHere, Out, OutSailing, OutInABoat, OutInAStorm };

    public static string At(string cast, string deed) => cast is null or PeopleLines.Home || !seenThere.Contains(deed) ? deed : cast + "/" + deed;

    public static void Step(SpokenBook book, CrewSeen seen, int evening, string cast = null)
    {
        string Here(string deed) => At(cast, deed);
        void First(bool so, string deed)
        {
            if (so) book.DoneFirst(Here(deed), evening);
        }
        First(seen.soldAFish, Catch);
        First(seen.hut, Hut);
        First(seen.lampFound, Found);
        First(seen.lamp, Lamp);
        First(seen.shipBegun, Ship);
        First(seen.shipAfloat, Afloat);
        First(seen.landedNear, Near);
        First(seen.soldAtTheNear, Brought);
        First(seen.foundTheDoor, Door);
        First(seen.sailsWithNoArrow, NoArrow);
        First(seen.ashore, Ashore);
        First(seen.firstRoof, Roof);
        First(seen.lastRoof, Roofs);
        First(seen.nothingLeft, Quiet);
        First(seen.broughtResin, ResinHome);
        First(seen.broughtFlax, FlaxHome);
        if (!seen.anyHome)
        {
            First(true, Out);
            First(seen.hasASail, OutSailing);
            First(seen.hasABoat, OutInABoat);
            First(seen.inAStorm, OutInAStorm);
            return;
        }
        if (!book.Has(Here(Out))) return;
        if (book.Since(Here(Out), evening) >= LongAway) book.Done(Here(Back), evening);
        if (book.Has(Here(OutInABoat)) && !seen.hasABoat) book.Done(Here(Swam), evening);
        else if (seen.noMast || book.Has(Here(OutSailing)) && !seen.hasASail) book.Done(Here(NoSail), evening);
        if (book.Has(Here(OutInAStorm))) book.Done(Here(Rode), evening);
        if (seen.guest) book.Done(Here(Guest), evening);
        foreach (var d in new[] { Out, OutSailing, OutInABoat, OutInAStorm }) book.Undo(Here(d));
    }
}
