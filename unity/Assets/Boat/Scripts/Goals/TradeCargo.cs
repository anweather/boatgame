// What a trade ship carries on one passage (#1558, D29, K22): the good and the count the closed economy's trade ship last bought at the port she left, for the port she sails to, by the day she sailed; until the economy is in play, or while that ship has bought nothing yet, one of the port's own goods and a count, by the seed, the two ends and the day. The same all the way across, whoever asks.
public readonly struct TradeCargo
{
    public readonly string good;
    public readonly int count;

    public TradeCargo(string good, int count)
    {
        this.good = good;
        this.count = count;
    }

    public static TradeCargo Of(int worldSeed, Economy economy, int from, int to, int sailedOnDay, string[] goods)
    {
        if (economy != null)
            foreach (var trader in economy.traders)
                if (trader.Touches(from) && trader.Touches(to) && trader.Bought(from, sailedOnDay, out var bought)) return bought;
        if (goods == null || goods.Length == 0) return default;
        int passage = unchecked(from * 31 + to);
        int good = (int)(Seeded.Unit(worldSeed, passage, sailedOnDay, 1558) * goods.Length);
        int count = Trader.LeastStock + (int)(Seeded.Unit(worldSeed, passage, sailedOnDay, 1559) * (Trader.Cargo - Trader.LeastStock + 1));
        return new TradeCargo(goods[good], count);
    }
}
