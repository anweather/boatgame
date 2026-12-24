// What a village notices of the crew, turned into the deeds its people speak of (#1567, SpokenBook): stepped with what can be seen of them now (CrewSeen), it marks when the last of them is out of the village's sight and, when one is seen again, what they came home from and how: after two days or more, without the sail they left with, with no boat at all, out of a storm, with somebody new. The things that happen once (a first fish sold, the raft's hut, her lamp, the ship begun, afloat, the first landfall, the Door) are marked the first time they are seen. The great storm over home (S10) marks two of its own: its signs come (Swell) and the village in the morning after it (Ruin). So are the days of the new home (#1631): the first of them ashore, the first roof whole, the last, and the day nothing is left to make. What the game cannot say yet is left false and nobody speaks of it.
public struct CrewSeen
{
    public bool anyHome, inAStorm, hasABoat, hasASail, guest;
    public bool soldAFish, hut, lamp, shipBegun, shipAfloat, landedNear, foundTheDoor, sailsWithNoArrow;
    public bool ashore, firstRoof, lastRoof, nothingLeft;
}

public static class CrewWatched
{
    public const int LongAway = 2;
    public const string Catch = "catch", Hut = "hut", Lamp = "lamp", Back = "back", NoSail = "nosail", Swam = "swam", Rode = "rode", Ship = "ship", Afloat = "afloat", Guest = "guest", Near = "near", Door = "door", Swell = "swell", Ruin = "ruin", Ashore = "ashore", Roof = "roof", Roofs = "roofs", Quiet = "quiet", NoArrow = "noarrow";
    public static readonly string[] Deeds = { Catch, Hut, Lamp, Back, NoSail, Swam, Rode, Ship, Afloat, Guest, Near, Door, Swell, Ruin, Ashore, Roof, Roofs, Quiet, NoArrow };
    const string Out = "out", OutSailing = "out-sailing", OutInABoat = "out-in-a-boat", OutInAStorm = "out-in-a-storm";

    public static void Step(SpokenBook book, CrewSeen seen, int evening)
    {
        void First(bool so, string deed)
        {
            if (so) book.DoneFirst(deed, evening);
        }
        First(seen.soldAFish, Catch);
        First(seen.hut, Hut);
        First(seen.lamp, Lamp);
        First(seen.shipBegun, Ship);
        First(seen.shipAfloat, Afloat);
        First(seen.landedNear, Near);
        First(seen.foundTheDoor, Door);
        First(seen.sailsWithNoArrow, NoArrow);
        First(seen.ashore, Ashore);
        First(seen.firstRoof, Roof);
        First(seen.lastRoof, Roofs);
        First(seen.nothingLeft, Quiet);
        if (!seen.anyHome)
        {
            First(true, Out);
            First(seen.hasASail, OutSailing);
            First(seen.hasABoat, OutInABoat);
            First(seen.inAStorm, OutInAStorm);
            return;
        }
        if (!book.Has(Out)) return;
        if (book.Since(Out, evening) >= LongAway) book.Done(Back, evening);
        if (book.Has(OutInABoat) && !seen.hasABoat) book.Done(Swam, evening);
        else if (book.Has(OutSailing) && !seen.hasASail) book.Done(NoSail, evening);
        if (book.Has(OutInAStorm)) book.Done(Rode, evening);
        if (seen.guest) book.Done(Guest, evening);
        foreach (var d in new[] { Out, OutSailing, OutInABoat, OutInAStorm }) book.Undo(d);
    }
}
