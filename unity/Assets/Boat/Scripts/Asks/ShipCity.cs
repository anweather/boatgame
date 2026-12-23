// The great city nearest home as the crew's asks need it (#1655): its place's number, the goods and the fish its people live by, and what its yard does. The game reads them off the seed's own islands and hands the same in for a new game and for a saved one; with it the city is a settlement of the crew's economy and its yard builds the ship, whose pieces are saved with the asks.
public sealed class ShipCity
{
    public readonly int place;
    public readonly string[] goods, fish;
    public readonly YardOffer offer;
    public readonly ShipPrice price;

    public ShipCity(int place, string[] goods, string[] fish, YardOffer offer = null, ShipPrice price = null)
    {
        this.place = place;
        this.goods = goods ?? System.Array.Empty<string>();
        this.fish = fish ?? System.Array.Empty<string>();
        this.offer = offer ?? YardOffers.Builder;
        this.price = price ?? ShipPrice.InPlay;
    }
}
