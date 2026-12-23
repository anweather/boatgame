using System;
using System.Collections.Generic;

// The terms a board is laid on (#1554): the boat the crew has (#1641: the first asks lie within its reach and a kind that needs a better one is left out; told no boat, a board offers what a raft's crew can do, however far), the kinds of ask allowed (all, if none are named), the most of a thing one ask may want, by its kind if that is less, what the place's own stall has in stock of a good (#1642: it asks nobody to fetch what it sells itself), and whether its giver can pay it (an ask not covered is made again for one fewer until it is, or not offered), and which shores the crew has walked with how far off one it has not may be (leadsKm: what the crew's own boat dares), so that the first ask leads there.
public sealed class AskTerms
{
    public static readonly AskTerms Any = new();

    public string[] kinds;
    public AskBoat? boat;
    public int mostEach = int.MaxValue;
    public readonly Dictionary<string, int> mostOf = new(StringComparer.Ordinal);
    public Func<string, int> stock;
    public Func<Ask, bool> covers;
    public Func<int, bool> walked;
    public float leadsKm = AskPace.Default.raftReachKm;

    public int Most(Archetype kind) => mostOf.TryGetValue(kind.Id, out var n) ? Math.Min(n, mostEach) : mostEach;

    public float ReachKm(AskPace pace) => boat == null ? float.PositiveInfinity : pace.ReachKm(boat.Value);

    public Archetype[] Of(Archetype[] all) => Array.FindAll(all, a => (kinds == null || Array.IndexOf(kinds, a.Id) >= 0) && a.DoneBy(boat ?? AskBoat.Raft));
}
