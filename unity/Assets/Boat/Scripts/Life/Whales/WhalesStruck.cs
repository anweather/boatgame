using System.Collections.Generic;

// The groups of whales somebody's harpoon has met, each with the world's moment she was struck and sounded for good (Whales): forgotten when the clock goes back before it, told again by the host every few seconds so that whoever comes late does not see her swim on, and forgotten by a friend who joins, for the ones struck in one's own world swim in the host's.
public sealed class WhalesStruck
{
    public const double ToldAgainEvery = 5.0;

    readonly Dictionary<long, double> at = new();
    readonly List<long> after = new();
    double toldAt = double.NegativeInfinity;
    bool decided = true;

    public IReadOnlyDictionary<long, double> All => at;

    public bool Has(long group) => at.ContainsKey(group);

    public double At(long group) => at.TryGetValue(group, out double struck) ? struck : double.PositiveInfinity;

    public void Strikes(long group, double world) => at[group] = world;

    public void Forget() => at.Clear();

    public void WentBack(double now)
    {
        after.Clear();
        foreach (var one in at)
            if (one.Value > now) after.Add(one.Key);
        foreach (long group in after) at.Remove(group);
    }

    public bool Joins(bool decides)
    {
        bool joins = decided && !decides;
        decided = decides;
        if (joins) at.Clear();
        return joins;
    }

    public bool ToTellAgain(double seconds)
    {
        if (at.Count == 0 || seconds - toldAt < ToldAgainEvery && seconds >= toldAt) return false;
        toldAt = seconds;
        return true;
    }
}
