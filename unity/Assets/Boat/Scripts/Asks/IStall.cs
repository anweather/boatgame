using System.Collections.Generic;

// One way for every stall (#1564, D25): what lies for sale with its price before it, the trading mat (StallMat) where a thing laid is answered with coins beside it, and the two trades a hand makes, each told what the hand saw so that two hands closing at once make one trade. Home's (HomeStall) and the near village's (NearCounter) are both this, and whoever draws or works a stall in play knows no other; a new place's stall is a class with these few lines.
public interface IStall
{
    int Place { get; }

    StallMat Mat { get; }

    List<StallOffer> ForSale();

    bool Buy(StallOffer seen, string player);

    List<StallOffer> Answers(double now);

    List<int> Sell(StallOffer seen, string player, double now);
}

public sealed class StallMat
{
    readonly SortedDictionary<int, (string good, double gotAt)> things = new();

    public IEnumerable<KeyValuePair<int, (string good, double gotAt)>> Things => things;

    public int Count => things.Count;

    public bool Has(int thing) => things.ContainsKey(thing);

    public string GoodOf(int thing) => things.TryGetValue(thing, out var t) ? t.good : null;

    public void Lay(int thing, string good, double gotAt) => things[thing] = (good, gotAt);

    public bool TakeBack(int thing) => things.Remove(thing);

    public void Clear() => things.Clear();

    public List<int> Lying(string good, double now)
    {
        var lying = new List<int>();
        foreach (var laid in things)
            if (laid.Value.good == good && !Goods.Spoiled(good, laid.Value.gotAt, now)) lying.Add(laid.Key);
        return lying;
    }

    public List<int> Take(string good, int count, double now)
    {
        var taken = Lying(good, now);
        if (taken.Count < count) return new List<int>();
        taken.RemoveRange(count, taken.Count - count);
        foreach (int thing in taken) things.Remove(thing);
        return taken;
    }
}
