// A trade ship on a sea lane between two settlements (K22, D29): each game day, each way, it buys at one end the good that sells for most more at the other, unit by unit while the gap lasts and the far chest can pay, and spends what it holds above its float in the port it sold in, so its coins go back into the world.
public sealed class Trader
{
    public const int Float = 1000, Cargo = 30, LeastStock = 5, LeavesStock = 2;

    public readonly int a, b;
    public readonly Hoard strongbox = new(HoardKind.Strongbox);
    public int trips, units;

    public Trader(int a, int b, int coins = Float)
    {
        this.a = a;
        this.b = b;
        strongbox.coins = coins;
    }

    public bool Touches(int place) => place == a || place == b;

    public void Sail(Settlement from, Settlement to)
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
            if (sell <= buy || to.chest.coins < sell || strongbox.coins < buy) break;
            strongbox.MoveCoins(from.chest, buy);
            from.chest.Take(best, 1);
            to.chest.Add(best, 1);
            to.chest.MoveCoins(strongbox, sell);
            moved++;
        }
        if (moved == 0) return;
        trips++;
        units += moved;
        if (strongbox.coins > Float) strongbox.MoveCoins(to.chest, strongbox.coins - Float);
    }
}
