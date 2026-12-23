// The crew's one book of what they have, owe and have paid for, as play holds it: whoever keeps the crew's asks (CrewAsks; TradeInPlay with -trade, CrewBookInPlay when only the ship is made) puts them here, and whatever draws or sells a thing paid for asks here and keeps no count of its own: the ship's pieces are the yard's paidAt and nothing else (#1655). City is the nearest great city whose yard builds ships, found once for a world and handed to the asks as they are begun or read; until it is found (Knows) nobody opens them, for a text with a yard in it is read only against its own city.
public sealed class CrewBook
{
    public static readonly CrewBook Here = new();

    int? foundFor;

    public CrewAsks Asks { get; set; }
    public ShipCity City { get; private set; }
    public string YardTheme { get; private set; } = "";

    public bool Knows(int worldSeed) => foundFor == worldSeed;

    public void Found(int worldSeed, ShipCity city, string theme)
    {
        foundFor = worldSeed;
        City = city;
        YardTheme = city != null ? theme : "";
    }

    public void Forget()
    {
        foundFor = null;
        Asks = null;
        City = null;
        YardTheme = "";
    }

    public Shipyard Yard => Asks?.yard;

    public int PiecesPaid => Yard != null ? Yard.paidAt.Count : 0;

    public CrewAsks Begun(int worldSeed, IAskWorld sea) => Asks = new CrewAsks(worldSeed, sea, null, City);

    public AsksSaved.Read Read(string text, int worldSeed, IAskWorld sea, out CrewAsks asks) => AsksSaved.Parse(text, worldSeed, sea, out asks, null, City);

    public bool PayAPieceByHand(double now) => Yard != null && Yard.PaidByHand(now);
}
