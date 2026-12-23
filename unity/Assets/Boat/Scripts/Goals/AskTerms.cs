using System;
using System.Collections.Generic;

// The terms a board is laid on (#1554): the kinds of ask allowed (all, if none are named), the most of a thing one ask may want, by its kind if that is less, and whether its giver can pay it (an ask not covered is made again for one fewer until it is, or not offered).
public sealed class AskTerms
{
    public string[] kinds;
    public int mostEach = int.MaxValue;
    public readonly Dictionary<string, int> mostOf = new(StringComparer.Ordinal);
    public Func<Ask, bool> covers;

    public int Most(Archetype kind) => mostOf.TryGetValue(kind.Id, out var n) ? Math.Min(n, mostEach) : mostEach;

    public Archetype[] Of(Archetype[] all) => kinds == null ? all : Array.FindAll(all, a => Array.IndexOf(kinds, a.Id) >= 0);
}
