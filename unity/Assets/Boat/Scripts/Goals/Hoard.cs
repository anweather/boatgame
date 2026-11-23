using System.Collections.Generic;

// Where cowries and goods are kept (D23): a purse on a player, the ship's strongbox, the village's chest. A purse goes where you go and half of it is lost when you wash up (as the things in your hands are, B57); the strongbox goes down with the ship and lies in its wreck to be raised; the chest is safe. Moving between them is whole or not at all.
public enum HoardKind
{
    Purse,
    Strongbox,
    Chest,
}

public sealed class Hoard
{
    public readonly HoardKind kind;
    public int cowries;
    public readonly SortedDictionary<string, int> goods = new(System.StringComparer.Ordinal);

    public Hoard(HoardKind kind) => this.kind = kind;

    public int Has(string good) => goods.TryGetValue(good, out var n) ? n : 0;

    public void Add(string good, int count)
    {
        if (count <= 0) return;
        goods[good] = Has(good) + count;
    }

    public bool Take(string good, int count)
    {
        int has = Has(good);
        if (count <= 0 || has < count) return false;
        if (has == count) goods.Remove(good);
        else goods[good] = has - count;
        return true;
    }

    public bool Spend(int amount)
    {
        if (amount < 0 || cowries < amount) return false;
        cowries -= amount;
        return true;
    }

    public bool MoveCowries(Hoard to, int amount)
    {
        if (!Spend(amount)) return false;
        to.cowries += amount;
        return true;
    }

    public bool MoveGood(Hoard to, string good, int count)
    {
        if (!Take(good, count)) return false;
        to.Add(good, count);
        return true;
    }

    public void Receive(Reward reward)
    {
        cowries += reward.cowries;
        foreach (var g in reward.goods) Add(g.Key, g.Value);
    }

    public Hoard WashedUp()
    {
        var lost = new Hoard(kind);
        if (kind != HoardKind.Purse) return lost;
        lost.cowries = cowries - cowries / 2;
        cowries /= 2;
        foreach (var key in new List<string>(goods.Keys))
        {
            int n = goods[key], kept = n / 2;
            lost.Add(key, n - kept);
            if (kept == 0) goods.Remove(key);
            else goods[key] = kept;
        }
        return lost;
    }

    public Hoard Sunk()
    {
        var wreck = new Hoard(HoardKind.Strongbox) { cowries = cowries };
        foreach (var g in goods) wreck.Add(g.Key, g.Value);
        cowries = 0;
        goods.Clear();
        return wreck;
    }
}
