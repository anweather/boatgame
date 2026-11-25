// The ship ordered at a great city's shipyard (D34; the user, 2026-11-25: ordered at the nearest great city, not built at home): only at that city's place, with standing there and the price paid whole or not at all (coins from one hoard, the timber, resin and woven sails from another), she is built for so many minutes of play and launched at the city's quay; one ship a yard.
public sealed class ShipPrice
{
    public int coins = Coins.Of(6, 0, 0), timber = 10, resin = 6, sails = 3, standing = 5;
    public float buildMinutes = 20f;

    public const string Timber = "timber", Resin = "resin", WovenSail = "woven sail";

    public static readonly ShipPrice Default = new();
}

public enum ShipOrderState
{
    None,
    Building,
    Launched,
}

public sealed class Shipyard
{
    public readonly int city;
    public readonly ShipPrice price;
    public ShipOrderState state = ShipOrderState.None;
    public double ordered = double.NaN;

    public Shipyard(int city, ShipPrice price = null)
    {
        this.city = city;
        this.price = price ?? ShipPrice.Default;
    }

    public string Lacks(int at, Journal journal, Hoard coins, Hoard goods)
    {
        if (state != ShipOrderState.None) return "already ordered";
        if (at != city) return "not at the city's shipyard";
        var lacks = new System.Collections.Generic.List<string>();
        if (journal.Standing(city) < price.standing) lacks.Add($"standing {price.standing} here");
        if (coins.coins < price.coins) lacks.Add(Coins.Say(price.coins));
        if (goods.Has(ShipPrice.Timber) < price.timber) lacks.Add($"{price.timber} {ShipPrice.Timber}");
        if (goods.Has(ShipPrice.Resin) < price.resin) lacks.Add($"{price.resin} {ShipPrice.Resin}");
        if (goods.Has(ShipPrice.WovenSail) < price.sails) lacks.Add($"{price.sails} {ShipPrice.WovenSail}s");
        return lacks.Count == 0 ? null : string.Join(", ", lacks);
    }

    public bool Order(int at, Journal journal, Hoard coins, Hoard goods, double now)
    {
        if (Lacks(at, journal, coins, goods) != null) return false;
        coins.Spend(price.coins);
        goods.Take(ShipPrice.Timber, price.timber);
        goods.Take(ShipPrice.Resin, price.resin);
        goods.Take(ShipPrice.WovenSail, price.sails);
        state = ShipOrderState.Building;
        ordered = now;
        return true;
    }

    public double ReadyAt => state == ShipOrderState.None ? double.PositiveInfinity : ordered + price.buildMinutes * 60.0;

    public bool Launch(int at, double now)
    {
        if (state != ShipOrderState.Building || at != city || now < ReadyAt) return false;
        state = ShipOrderState.Launched;
        return true;
    }
}
