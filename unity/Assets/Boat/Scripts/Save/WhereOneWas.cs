using UnityEngine;

// Where whoever goes on from a save was, read out of the save alone and before anything of the world is there: on foot, or on the deck of the ship, of an own raft, of the raft or of the canoe, asked in the order the load puts them back in (PauseMenuLoad); or why it cannot be told from here, and then the game starts as a new one does and loads once home stands.
public sealed class WhereOneWas
{
    public const float Farthest = 1000000f;
    public const string NothingSaved = "nothing is saved that reads", OlderIslands = "it is from before the islands stood where they do", AnotherWorld = "it is of another world", NoPlace = "it holds no place", NoSuchPlace = "its place is none";

    public readonly Vector3 at;
    public readonly float yaw;
    public readonly bool aboard, city;

    public WhereOneWas(Vector3 at, float yaw, bool aboard, bool city = false) => (this.at, this.yaw, this.aboard, this.city) = (at, yaw, aboard, city);

    public Vector2 Flat => new(at.x, at.z);

    public static WhereOneWas Of(SaveGame save, int worldSeed, string canoe, out string why)
    {
        why = save == null ? NothingSaved : !save.SeedKept ? OlderIslands : save.islandsSeed != worldSeed ? AnotherWorld : null;
        if (why != null) return null;
        var deck = Deck(save, canoe);
        var at = deck is { } d ? d.at + d.turn * save.feet : save.standing;
        if (deck == null && at == Vector3.zero) why = NoPlace;
        else if (!Told(at.x, Farthest) || !Told(at.y, Farthest) || !Told(at.z, Farthest) || !Told(save.yaw, Farthest)) why = NoSuchPlace;
        return why != null ? null : new WhereOneWas(at, save.yaw, deck != null, save.cityLaid);
    }

    static (Vector3 at, Quaternion turn)? Deck(SaveGame save, string canoe)
    {
        if (save.aboardShip && save.shipLaid) return (save.shipAt, save.shipTurn);
        if (save.aboardOwn >= 0 && save.ownRafts.Find(r => r.raft == save.aboardOwn) is { } own) return (own.at, own.turn);
        if (save.aboard && save.raftThere) return (save.raftAt, save.raftTurn);
        if (save.aboardBoat == canoe && save.canoeLaid) return (save.canoeAt, save.canoeTurn);
        return null;
    }

    static bool Told(float v, float most) => v > -most && v < most;
}
