using System.Collections.Generic;

// A trade ship on a sea lane between two settlements (K22, D29): each game day, each way, it buys at one end the good that sells for most more at the other, unit by unit while the gap lasts and the far chest can pay, and spends what it holds above its float in the port it sold in, so its coins go back into the world. Since K28 it sells only to a chest with coins to spare above its reserve (Economy.Reserve). It remembers what it bought at each end on each of its last BoughtKept trading days (#1558), so a ship drawn at sea can be told her cargo (TradeCargo).
public sealed class Trader
{
    public const int Float = 1000, Cargo = 30, LeastStock = 5, LeavesStock = 2, BoughtKept = 60;

    public readonly int a, b;
    public readonly Hoard strongbox = new(HoardKind.Strongbox);
    public int trips, units;
    readonly List<(int day, TradeCargo cargo)> boughtAtA = new(), boughtAtB = new();

    public Trader(int a, int b, int coins = Float)
    {
        this.a = a;
        this.b = b;
        strongbox.coins = coins;
    }

    public bool Touches(int place) => place == a || place == b;

    public bool Bought(int at, int byDay, out TradeCargo cargo)
    {
        var bought = at == a ? boughtAtA : boughtAtB;
        for (int i = bought.Count - 1; i >= 0; i--)
        {
            if (bought[i].day > byDay) continue;
            cargo = bought[i].cargo;
            return true;
        }
        cargo = default;
        return false;
    }

    public void Sail(Settlement from, Settlement to, int toKeeps = 0, int day = 0)
    {
        string best = null;
        int gain = 0;
        foreach (var g in from.chest.goods)
        {
            if (g.Value < LeastStock) continue;
            int d = Market.Pays(to, g.Key) - Market.AsksFor(from, g.Key);
            if (d > gain)
            {
                gain = d;
                best = g.Key;
            }
        }
        if (best == null) return;
        int moved = 0;
        while (moved < Cargo && from.Stock(best) > LeavesStock)
        {
            int buy = Market.AsksFor(from, best), sell = Market.Pays(to, best);
            if (sell <= buy || to.chest.coins - toKeeps < sell || strongbox.coins < buy) break;
            strongbox.MoveCoins(from.chest, buy, "a trade ship buys");
            from.chest.Take(best, 1);
            to.chest.Add(best, 1);
            to.chest.MoveCoins(strongbox, sell, "a trade ship sells");
            moved++;
        }
        if (moved == 0) return;
        trips++;
        units += moved;
        var bought = from.place == a ? boughtAtA : boughtAtB;
        if (bought.Count == BoughtKept) bought.RemoveAt(0);
        bought.Add((day, new TradeCargo(best, moved)));
        if (strongbox.coins > Float) strongbox.MoveCoins(to.chest, strongbox.coins - Float, "a trade ship spends its profit");
    }
}
