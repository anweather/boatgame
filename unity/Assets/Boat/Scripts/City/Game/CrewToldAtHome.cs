// What home's people are told of the crew beyond what they see on their beach (CrewWatched), from the crew's book and its story of the old song: her keel paid for at the city, the people of the near isle met, a singer come home with them that day, the Evening Door stood on. Without it none of their lines of the ship begun, of a guest or of the Door could ever be said, and the one that says where the first canoes were bound is among those.
public static class CrewToldAtHome
{
    public static CrewSeen Also(CrewSeen seen, CrewBook book, ShipStory ship, SongStory song, int day)
    {
        if (!seen.anyHome) return seen;
        if (book != null)
        {
            seen.shipBegun |= book.PiecesPaid > 0;
            seen.landedNear |= book.Asks != null && book.Asks.raft.Landings(NearStall.Place) > 0;
        }
        if (ship != null) (seen.shipBegun, seen.shipAfloat) = (seen.shipBegun | ship.Launched, seen.shipAfloat | ship.Launched);
        if (song == null) return seen;
        seen.foundTheDoor |= song.SeenTheDoor;
        if (song.Heard.Aboard.Count > 0) seen.guest = true;
        foreach (int came in song.HomeOn.Values) seen.guest |= came == day;
        return seen;
    }
}
