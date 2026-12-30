using UnityEngine;

// The old dog brings back what was thrown (#1782, -between-two): when he lies about and something small comes to rest near him, he gets up, goes to it, takes it in his mouth, carries it to whoever threw it, and stands there with it until a hand has taken it or he is tired of waiting; then he lays it down and goes back to where he lay. Whoever keeps the things puts it in his mouth and takes it out; here is only his walk and where his mouth is. The machine of whoever threw it says so to all with its moment (Thrown), for each machine sees a thing roll out a little otherwise, and one whose player is far off does not see it at all: then one dog went and the other lay. While he is under way the host tells it again with the moment it began (FetchNow), so whoever joins in the middle of it sees him where he is; one he was on in one's own world is over in a friend's.
public sealed partial class VillageBeasts
{
    public const float FetchesWithin = 26f, PicksUp = 1.6f, WaitsWith = 14f, TrotsAt = 1.5f, MouthAhead = 0.52f, MouthHigh = 0.44f;
    const string ToIt = "something was thrown", Back = "bringing it back";

    public const float SameThrow = 1f;

    float picked, tired;
    Thrown thrown;
    BeastDay fetching;

    public readonly struct Thrown
    {
        const float Fine = 100f;

        public readonly int thing;
        public readonly Vector2 at, thrower;

        public Thrown(int thing, Vector2 at, Vector2 thrower) => (this.thing, this.at, this.thrower) = (thing, at, thrower);

        public Thrown(int thing, Vector2 at, int east, int north) : this(thing, at, new Vector2(east, north) / Fine) { }

        public int East => Mathf.RoundToInt(thrower.x * Fine);

        public int North => Mathf.RoundToInt(thrower.y * Fine);
    }

    public int Fetching { get; private set; }

    public bool Fetches(in Thrown one, float t)
    {
        if (fetching != null && dog.errand == fetching && thrown.thing == one.thing && Mathf.Abs(dog.errandFrom - t) < SameThrow || !Fetches(one.at, one.thrower, t)) return false;
        (Fetching, thrown, fetching) = (one.thing, one, dog.errand);
        return true;
    }

    public (Thrown one, float from)? FetchNow(float t) => fetching != null && dog.errand == fetching && dog.Away(t) ? (thrown, dog.errandFrom) : null;

    void FetchesNoMore()
    {
        if (fetching != null && dog.errand == fetching) dog.errand = null;
        fetching = null;
    }

    public bool Fetches(Vector2 at, Vector2 thrower, float t)
    {
        if (dog == null || dog.Away(t) || DogLiesThere(t) && dogOut > 0.2f) return false;
        var n = dog.day.At(t);
        if (n.stay.Goes || !BeastMoves.Down(n.stay.does) || n.left < BeastMoves.Rises(dog.kind) + 60f || (Flat(n.at) - at).magnitude > FetchesWithin) return false;
        var day = new BeastDay(big, n.at, n.stay.faces, t) { sleeps = dog.day.sleeps };
        day.For(BeastMoves.Rises(dog.kind) + 0.3f, BeastDoes.Sleep, lies: n.stay.lies);
        if (!day.Go(big.Nearest(at + (day.Flat - at).normalized * MouthAhead, 2f), TrotsAt, why: ToIt)) return false;
        day.For(PicksUp, BeastDoes.Eat, Toward(day.Flat, at), ToIt);
        float has = day.Clock - PicksUp * 0.5f;
        if (!day.Go(big.Nearest(thrower + (day.Flat - thrower).normalized * 0.9f, 2f), TrotsAt, why: Back)) return false;
        day.For(WaitsWith, BeastDoes.Stand, Toward(day.Flat, thrower), Back);
        float waited = day.Clock;
        day.Go(Flat(n.at), 0.9f);
        day.For(BeastMoves.LiesDown(dog.kind) + 2f, n.stay.does, n.stay.faces, lies: n.stay.lies);
        if (day.Clock > n.stay.to - BeastMoves.Rises(dog.kind)) return false;
        Send(dog, day, t);
        (picked, tired) = (has, waited);
        return true;
    }

    public Vector3? HasInHisMouth(float t)
    {
        if (dog == null || !dog.Away(t) || t < picked || t >= tired) return null;
        var p = dog.errand.At(t);
        float turn = p.facing;
        return p.at + new Vector3(Mathf.Sin(turn) * MouthAhead, MouthHigh, Mathf.Cos(turn) * MouthAhead) * dog.size;
    }
}
