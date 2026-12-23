using System.Collections.Generic;

// What the village sells for the raft (#1656): a cargo rack, so she carries nearly three times as much, and a shelter with a water cask, so her crew can be out long enough to cross farther between landings. Each is bought once, for coins and for the shelter flax the crew cuts, once the village has had its first jobs done; what the raft has (the crew's own by RaftEarned, a played crew's by RaftFit) says what she holds and how far she reaches. Her reach is the crew's: what a board asks, and what it pays by, stays at a bare raft's (AskPace), so buying the shelter never makes a job pay less.
public sealed class RaftThing
{
    public string name;
    public int coins, flax, afterStanding = RaftThings.AfterStanding;
    public float holdKg, reachKm;
}

public static class RaftThings
{
    public const int AfterStanding = 2;

    public static readonly RaftThing Rack = new() { name = "cargo rack", coins = 60, holdKg = 420f };
    public static readonly RaftThing Shelter = new() { name = "raft shelter", coins = 90, flax = 6, reachKm = 14f };

    public static readonly RaftThing[] All = { Rack, Shelter };

    public static RaftThing Find(string name) => System.Array.Find(All, t => t.name == name);

    public static float HoldKg(System.Func<RaftThing, bool> has, CrewPace crew = null)
    {
        float kg = (crew ?? CrewPace.Default).raftKg;
        foreach (var t in All)
            if (has(t)) kg = System.Math.Max(kg, t.holdKg);
        return kg;
    }

    public static float ReachKm(System.Func<RaftThing, bool> has, AskPace pace = null)
    {
        float km = (pace ?? AskPace.Default).raftReachKm;
        foreach (var t in All)
            if (has(t)) km = System.Math.Max(km, t.reachKm);
        return km;
    }
}

public sealed class RaftFit
{
    readonly SortedSet<string> names = new(System.StringComparer.Ordinal);

    public IEnumerable<string> Names => names;

    public bool Has(RaftThing thing) => names.Contains(thing.name);

    public bool Add(RaftThing thing) => thing != null && names.Add(thing.name);

    public float HoldKg(CrewPace crew = null) => RaftThings.HoldKg(Has, crew);

    public float ReachKm(AskPace pace = null) => RaftThings.ReachKm(Has, pace);

    public bool Offered(RaftThing thing, int standing) => !Has(thing) && standing >= thing.afterStanding;
}
