using System.Collections.Generic;

// What the village sells for the raft (#1656): a cargo rack, so she carries nearly three times as much, and a shelter with a water cask, so her crew can be out long enough to cross farther between landings. Each is bought once, for coins and for the shelter flax the crew cuts, once the village has had its first jobs done; what the raft has (RaftFit) says what she holds and how far she reaches. Her reach is the crew's: what a board asks, and what it pays by, stays at a bare raft's (AskPace), so buying the shelter never makes a job pay less.
public sealed class RaftThing
{
    public string name;
    public int coins, flax, afterStanding = RaftThings.AfterStanding;
    public float holdKg, reachKm;
}

public static class RaftThings
{
    public const int AfterStanding = 2, RackPrice = 60, ShelterPrice = 90, ShelterFlax = 6;
    public const string RackName = "cargo rack", ShelterName = "raft shelter";

    public static readonly RaftThing Rack = new() { name = RackName, coins = RackPrice, holdKg = 420f };
    public static readonly RaftThing Shelter = new() { name = ShelterName, coins = ShelterPrice, flax = ShelterFlax, reachKm = 14f };

    public static readonly RaftThing[] All = { Rack, Shelter };

    public static RaftThing Find(string name) => System.Array.Find(All, t => t.name == name);
}

public sealed class RaftFit
{
    readonly SortedSet<string> names = new(System.StringComparer.Ordinal);

    public IEnumerable<string> Names => names;

    public bool Has(RaftThing thing) => names.Contains(thing.name);

    public bool Add(RaftThing thing) => thing != null && names.Add(thing.name);

    public float HoldKg(CrewPace crew = null)
    {
        float kg = (crew ?? CrewPace.Default).raftKg;
        foreach (var t in RaftThings.All)
            if (Has(t)) kg = System.Math.Max(kg, t.holdKg);
        return kg;
    }

    public float ReachKm(AskPace pace = null)
    {
        float km = (pace ?? AskPace.Default).raftReachKm;
        foreach (var t in RaftThings.All)
            if (Has(t)) km = System.Math.Max(km, t.reachKm);
        return km;
    }

    public bool Offered(RaftThing thing, int standing) => !Has(thing) && standing >= thing.afterStanding;
}
