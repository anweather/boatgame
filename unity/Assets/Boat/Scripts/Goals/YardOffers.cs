// What each great city's yard offers (C37, the user's answers of 2026-11-26): a new ship is ordered only in the seven shipbuilding cities (D34's one price), the white grid's mending slip mends and refits only, and the hulks' breaking yard mends, buys the crew's old boat to break and sells the parts salvaged from it and from the wrecks warped into the pack ("Hulks break ships for parts"). Every yard mends at the Shipyard's prices; a refit renews a boat's sails and running lines whole and clears her wear; the hulks pay a quarter of a boat's building coins for her, less a tenth of it for each harm she carries unmended, never under an eighth, and sell a salvaged part at half its worth. Which of the three offers a city's yard makes is its kind's (CityKinds.Yard, C103: from its plan's buildsShips and breaksShips); a place with no kind (a village) is no city yard.
public enum YardWork
{
    Order,
    Mend,
    Refit,
    Buy,
    Salvage,
}

public sealed class YardOffer
{
    public readonly string city;
    public readonly YardWork[] works;

    public YardOffer(string city, params YardWork[] works)
    {
        this.city = city;
        this.works = works;
    }

    public bool Offers(YardWork work) => System.Array.IndexOf(works, work) >= 0;
}

public static class YardOffers
{
    public const int BuyShareMilli = 250, HarmCutMilli = 100, LeastShareMilli = 125, SalvageMilli = 500, Milli = 1000;
    public const int RefitClothASize = 2, RefitFlaxASize = 3, RefitHoursASize = 4;
    public const string Flax = "flax", OldAnchor = "old anchor";

    public static readonly YardOffer Builder = new("a shipbuilding city", YardWork.Order, YardWork.Mend, YardWork.Refit);

    public static readonly (string good, int count)[] HulksStock = { (ShipPrice.Timber, 8), (ShipPrice.Sailcloth, 6), (Flax, 12), (OldAnchor, 2) };

    static readonly (Build boat, (string good, int count)[] parts)[] Parts =
    {
        (Build.Canoe, new[] { (ShipPrice.Timber, 1), (Flax, 2) }),
        (Build.Ship, new[] { (ShipPrice.Timber, 6), (ShipPrice.Sailcloth, 4), (Flax, 6), (OldAnchor, 1) }),
        (Build.SecondShip, new[] { (ShipPrice.Timber, 6), (ShipPrice.Sailcloth, 4), (Flax, 6), (OldAnchor, 1) }),
    };

    public static YardOffer Builds(string city) => new(city, YardWork.Order, YardWork.Mend, YardWork.Refit);

    public static YardOffer Mends(string city) => new(city, YardWork.Mend, YardWork.Refit);

    public static YardOffer Breaks(string city) => new(city, YardWork.Mend, YardWork.Buy, YardWork.Salvage);

    public static (string good, int count)[] RefitGoods(int size)
    {
        int n = System.Math.Max(1, size);
        return new[] { (ShipPrice.Sailcloth, RefitClothASize * n), (Flax, RefitFlaxASize * n) };
    }

    public static int RefitHours(int size) => RefitHoursASize * System.Math.Max(1, size);

    public static int BuildCoins(Build boat) => Shipyard.CoinsFor(boat);

    public static int BuyPrice(Build boat, int harms)
    {
        int share = System.Math.Max(LeastShareMilli, BuyShareMilli - HarmCutMilli * System.Math.Max(0, harms) * BuyShareMilli / Milli);
        return (int)((long)BuildCoins(boat) * share / Milli);
    }

    public static (string good, int count)[] PartsOf(Build boat)
    {
        foreach (var p in Parts)
            if (p.boat == boat) return p.parts;
        return new (string, int)[0];
    }

    public static int SalvagePrice(string good) => System.Math.Max(1, Goods.Value(good) * SalvageMilli / Milli);
}
