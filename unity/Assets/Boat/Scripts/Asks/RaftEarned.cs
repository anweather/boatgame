using System;
using System.Collections.Generic;

// How a crew comes by the raft that is a home (#1656, #1564), its eight steps by the number the boats give them (RaftStep), when trade is in play: what is bought at home's stall, what is given and by whom, what a crew makes itself, and what nothing in play gives yet. A step bought or handed over is a thing first, carried to the raft and let go on her deck, and hers only then; the lamp, the line of fish and the post are hers the moment they are earned. Each is had once. What the stall's two cost and do is RaftThings'.
public enum RaftWay { Bought, Given, Own, NotYet }

public enum RaftHeld { No, InHand, Aboard }

public sealed class RaftEarned
{
    public const int Mat = 0, Rack = 1, Shelter = 2, Lamp = 3, FishLine = 4, Paint = 5, Post = 6, Small = 7, Count = 8;
    public const int FishForALine = 3, LandingsForAPost = 3;
    public const string MatGood = "raft mat", RackGood = "cargo rack", ShelterGood = "raft shelter";

    public static int RackPrice => RaftThings.Rack.coins;
    public static int ShelterPrice => RaftThings.Shelter.coins;
    public static int ShelterFlax => RaftThings.Shelter.flax;

    public static readonly (RaftWay way, string by)[] Ways =
    {
        (RaftWay.Given, "home, for the crew's first job"),
        (RaftWay.Bought, "home's stall"),
        (RaftWay.Bought, "home's stall, and six flax the crew cut"),
        (RaftWay.Given, "the first people the crew reaches after dark"),
        (RaftWay.Own, "the crew: three fish landed with the lamp aboard"),
        (RaftWay.NotYet, "two pots of dye from a city that makes it"),
        (RaftWay.Given, "a carver of the place the crew lands at a third time"),
        (RaftWay.NotYet, "the cities and friends, one thing each"),
    };

    public readonly RaftHeld[] steps = new RaftHeld[Count];
    public readonly SortedDictionary<int, int> landings = new();
    public int fish;

    public static int StepOf(string good) => good switch { MatGood => Mat, RackGood => Rack, ShelterGood => Shelter, _ => -1 };

    public bool Has(int step) => steps[step] == RaftHeld.Aboard;

    public bool Has(RaftThing thing) => Has(StepOf(thing.name));

    public bool Offered(RaftThing thing, int standing) => steps[StepOf(thing.name)] == RaftHeld.No && standing >= thing.afterStanding;

    public float HoldKg(CrewPace crew = null) => RaftThings.HoldKg(Has, crew);

    public float ReachKm(AskPace pace = null) => RaftThings.ReachKm(Has, pace);

    public bool HandOver(int step)
    {
        if (steps[step] != RaftHeld.No) return false;
        steps[step] = RaftHeld.InHand;
        return true;
    }

    public bool Fit(int step)
    {
        if (step < 0 || step >= Count || steps[step] == RaftHeld.Aboard) return false;
        steps[step] = RaftHeld.Aboard;
        return true;
    }

    public bool Landed(int place, bool dark)
    {
        landings[place] = Landings(place) + 1;
        bool more = dark && Fit(Lamp);
        return Landings(place) >= LandingsForAPost && Fit(Post) || more;
    }

    public int Landings(int place) => landings.TryGetValue(place, out int n) ? n : 0;

    public bool FishLanded()
    {
        if (!Has(Lamp) || Has(FishLine)) return false;
        return ++fish >= FishForALine && Fit(FishLine);
    }

    public int Mask()
    {
        int mask = 0;
        for (int k = 0; k < Count; k++)
            if (Has(k)) mask |= 1 << k;
        return mask;
    }
}
