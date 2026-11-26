using System.Collections.Generic;

// The economy's book of coins moved (K28): every coin a hoard the book knows pays to another is written down by who paid, who was paid and what for, so the flows between the crew, each settlement and the trade ships can be read over any stretch of days. It only counts; it moves nothing.
public sealed class Ledger
{
    public const string Unnamed = "lying where it fell";

    public string why = "";
    readonly Dictionary<Hoard, string> names = new();
    readonly Dictionary<(Hoard from, Hoard to, string why), long> sums = new();

    public void Name(Hoard hoard, string name)
    {
        if (hoard == null) return;
        names[hoard] = name;
        hoard.ledger = this;
    }

    public string NameOf(Hoard hoard) => hoard != null && names.TryGetValue(hoard, out var n) ? n : Unnamed;

    public void Note(Hoard from, Hoard to, int coins, string because = null)
    {
        if (coins <= 0) return;
        var key = (from, to, because ?? why);
        sums[key] = (sums.TryGetValue(key, out var n) ? n : 0) + coins;
    }

    public void Clear() => sums.Clear();

    public List<(string from, string to, string why, long coins)> Flows()
    {
        var merged = new SortedDictionary<(string, string, string), long>();
        foreach (var kv in sums)
        {
            var key = (NameOf(kv.Key.from), NameOf(kv.Key.to), kv.Key.why);
            merged[key] = (merged.TryGetValue(key, out var n) ? n : 0) + kv.Value;
        }
        var list = new List<(string, string, string, long)>();
        foreach (var kv in merged) list.Add((kv.Key.Item1, kv.Key.Item2, kv.Key.Item3, kv.Value));
        return list;
    }

    public long Between(string from, string to, string because = null)
    {
        long sum = 0;
        foreach (var f in Flows())
            if (f.from == from && f.to == to && (because == null || f.why == because)) sum += f.coins;
        return sum;
    }
}
