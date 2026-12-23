using UnityEngine;

// Ice at a market (W24, D57): what a place gives for it rises with its warmth, the day's mean where it lies: nothing where the mean is 15 degrees or less, its worth at home, twice that on the sand coast, so every place's price stays the same and is learnt by sailing there. It is weighed in units of 20 kg whatever the blocks' shape, sold unit by unit out of a stack into the settlement's chest as any good (Economy.Sell: each sold makes the next worth less, and a chest pays only what it can spare), and what is left stays aboard.
public static class IceTrade
{
    public const string Good = "ice", Straw = "straw", Sawdust = "sawdust";
    public const float Worthless = 15f, CoastTimes = 2f;
    public const int UsedMilli = 50;
    public const float IceHouseMinutes = 300f;

    public static float HomeMean => Warmth.DailyMean(World.HomeCentre.y);

    public static float CoastMean => Warmth.DailyMean(Warmth.WallLine - Warmth.CoastFromWall * 1000f);

    public static float Heat(Vector2 place)
    {
        float mean = Warmth.DailyMean(place.y), home = HomeMean;
        if (mean <= home) return Mathf.Clamp01((mean - Worthless) / (home - Worthless));
        return Mathf.Lerp(1f, CoastTimes, (mean - home) / (CoastMean - home));
    }

    public static int HeatMilli(Vector2 place) => Mathf.RoundToInt(Heat(place) * Market.Milli);

    public static int Units(float kg) => Mathf.FloorToInt(kg / Goods.Of(Good).kg + 1e-4f);

    public static (int units, int paid) Sell(Economy economy, int place, IceStack from, Hoard into)
    {
        int offered = Units(from.IceMass);
        if (offered <= 0) return (0, 0);
        int had = into.Has(Good);
        into.Add(Good, offered);
        economy.ledger.why = Good;
        int paid = economy.Sell(into, place, Good, offered), unsold = into.Has(Good) - had, sold = offered - unsold;
        into.Take(Good, unsold);
        if (sold > 0) from.Take(sold * Goods.Of(Good).kg);
        return (sold, paid);
    }
}
