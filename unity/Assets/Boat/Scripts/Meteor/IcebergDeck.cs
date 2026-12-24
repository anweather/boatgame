using UnityEngine;

// The player thrown down by a deck stopped against an iceberg (X25, out of Icebergs): each peer watches the speed of the boat its own player stands on, a copy's by how far she moved, and knocks the player down where she loses enough of it near a berg.
public sealed class IcebergDeck
{
    readonly Icebergs of;

    public IcebergDeck(Icebergs of) { this.of = of; }

    readonly IcebergsPlan.DeckWatch deck = new();
    Component deckOf;
    float thrownAt = -100f;

    public int Thrown { get; private set; }

    public void Watch()
    {
        var me = LandCrew.Mine;
        var on = me != null ? me.Deck : null;
        var boat = on != null ? on.GetComponentInParent<Boat>() : null;
        if (boat == null || boat.Body == null || me.Swimming)
        {
            deck.Clear();
            deckOf = null;
            return;
        }
        float now = GameClock.Time;
        if (deckOf != boat) deck.Clear();
        deckOf = boat;
        float speed;
        if (!boat.remote)
        {
            var v = boat.Body.linearVelocity;
            speed = new Vector2(v.x, v.z).magnitude;
        }
        else if (!deck.CopiedSpeed(now, boat.transform.position, out speed)) return;
        float most = deck.Lost(now, speed);
        if (now - thrownAt < IcebergsPlan.ThrownFor || !Iceberg.ThrowsDown(most - speed, Meteors.Here.Play.Rules) || !NearABerg(boat.transform.position)) return;
        thrownAt = now;
        Thrown++;
        me.Shock.Knock(IcebergsPlan.ThrownFor);
        Debug.Log($"ICEBERG thrown down on {boat.name}: her deck lost {most - speed:0.00} m/s in {IcebergsPlan.ThrownWithin:0.0} s against the berg");
    }

    bool NearABerg(Vector3 at)
    {
        foreach (var b in of.Bergs)
            if (b != null && !b.PiecesFell && b.Plan.Covers(at.x, at.z, b.Place.x, b.Place.z, IcebergsPlan.ThrownNear)) return true;
        return false;
    }
}
