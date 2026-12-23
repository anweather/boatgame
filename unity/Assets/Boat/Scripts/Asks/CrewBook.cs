using System;

// The crew's one book of what they have paid for (#1655, #1656), as play holds it: the crew's asks themselves (CrewAsks), whose yard counts the ship's pieces (Shipyard.paidAt) and whose raft has what the stall sold (RaftFit). Everything that draws the ship on her slip, the raft's rack or her shelter asks it here; the stall, the yard and the Debug page write it; the save and the crew's friends get it as the asks' own text (AsksSaved). Open hands it a world; until then, and for a text this world cannot read, the text is held as it came and given back unchanged.
public sealed class CrewBook
{
    public static readonly CrewBook Here = new();

    IAskWorld sea;
    ShipCity city;
    string held = "";

    public CrewAsks Asks { get; private set; }
    public int WorldSeed { get; private set; }

    public bool IsOpen => Asks != null;

    public Shipyard Yard => Asks?.yard;

    public int PiecesPaid => Yard != null ? Yard.paidAt.Count : 0;

    public bool Has(RaftThing thing) => Asks != null && Asks.raft.Has(thing);

    public string Text => Asks == null || held.Length > 0 && NothingPaid ? held : AsksSaved.Write(Asks);

    public bool Reads => IsOpen && held.Length == 0;

    bool NothingPaid => PiecesPaid == 0 && (Yard == null || Yard.launched == 0) && !Array.Exists(RaftThings.All, Has);

    public AsksSaved.Read Open(int worldSeed, Func<IslandPlan, bool> flaxGrows, ShipCity city) => Open(worldSeed, new HomeSea(AskPlaces.Of(worldSeed, flaxGrows)), city);

    public AsksSaved.Read Open(int worldSeed, IAskWorld sea, ShipCity city)
    {
        WorldSeed = worldSeed;
        this.sea = sea;
        this.city = city;
        return Read(held);
    }

    public void Close()
    {
        Asks = null;
        sea = null;
        city = null;
        held = "";
    }

    public AsksSaved.Read Take(string text, int worldSeed)
    {
        if (sea != null && worldSeed != WorldSeed) Close();
        if (sea != null) return Read(text);
        held = text ?? "";
        return AsksSaved.Read.Empty;
    }

    AsksSaved.Read Read(string text)
    {
        var read = AsksSaved.Parse(text, WorldSeed, sea, out var asks, null, city);
        Asks = asks;
        held = read is AsksSaved.Read.Read or AsksSaved.Read.Empty ? "" : text;
        return read;
    }

    public bool PayAPieceByHand(double now) => Yard != null && Yard.PaidByHand(now);

    public bool GiveByHand(RaftThing thing) => Asks != null && Asks.raft.Add(thing);
}
