using UnityEngine;

// The old dog brings back what was thrown (#1782, -between-two): when he lies about and something small comes to rest near him, he gets up, goes to it, takes it in his mouth, carries it to whoever threw it, and stands there with it until a hand has taken it or he is tired of waiting; then he lays it down and goes back to where he lay, or to where his day has him by then. From the middle of the afternoon (OldFrom) he is an old dog: only for what lies near, a while late and at a walk, and only when he has lain a while since the last time; till then his tail says he has seen it. While he begs at the fire or walks somewhere he lets it lie. Whoever keeps the things puts it in his mouth and takes it out; here is only his walk and where his mouth is. The machine of whoever threw it says so to all with its moment (Thrown), for each machine sees a thing roll out a little otherwise, and one whose player is far off does not see it at all: then one dog went and the other lay. While he is under way the host tells it again with the moment it began (FetchNow), so whoever joins in the middle of it sees him where he is; one he was on in one's own world is over in a friend's.
public sealed partial class VillageBeasts
{
    public const float FetchesWithin = 26f, NearWhenOld = 14f, OldFrom = 13.5f, LainAWhile = 12f, RestsBetween = 45f, Thinks = 3.5f, WalksAt = 0.8f, PicksUp = 1.6f, WaitsWith = 14f, TrotsAt = 1.5f, MouthAhead = 0.52f, MouthHigh = 0.44f;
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

    float fetchedTill = float.NegativeInfinity;

    public bool Fetches(Vector2 at, Vector2 thrower, float t)
    {
        if (dog == null || dog.Away(t)) return false;
        bool old = alive.HourAt(t) >= OldFrom, onTheDock = DogLiesThere(t);
        float rises = BeastMoves.Rises(dog.kind);
        var n = dog.day.At(t);
        bool up = onTheDock && Mathf.Abs(dogOut - rises) < 0.15f;
        if (onTheDock && dogOut > 0.2f && !up || n.stay.Goes || !BeastMoves.Down(n.stay.does) || n.left < rises) return false;
        if ((Flat(n.at) - at).magnitude > (old ? NearWhenOld : FetchesWithin)) return false;
        if (old && (n.was != null && n.into < LainAWhile || t - fetchedTill < RestsBetween))
        {
            liftedAt = t;
            return false;
        }
        float pace = old ? WalksAt : TrotsAt, thinks = old ? Thinks : 0.3f;
        var day = new BeastDay(big, n.at, up ? Pose(all.IndexOf(dog), t).facing : n.stay.faces, t) { sleeps = dog.day.sleeps };
        if (up) day.For(thinks, BeastDoes.Stand);
        else day.For(rises + thinks, n.stay.does, lies: n.stay.lies);
        if (!day.Go(big.Nearest(at + (day.Flat - at).normalized * MouthAhead, 2f), pace, why: ToIt)) return false;
        day.For(PicksUp, BeastDoes.Eat, Toward(day.Flat, at), ToIt);
        float has = day.Clock - PicksUp * 0.5f;
        if (!day.Go(big.Nearest(thrower + (day.Flat - thrower).normalized * 0.9f, 2f), pace, why: Back)) return false;
        day.For(WaitsWith, BeastDoes.Stand, Toward(day.Flat, thrower), Back);
        float waited = day.Clock;
        if (!TakesUpHisDay(day)) return false;
        Send(dog, day, t);
        dogOut = dogWas = gladness = gladWas = 0f;
        (picked, tired, fetchedTill) = (has, waited, day.Clock);
        return true;
    }

    bool TakesUpHisDay(BeastDay day)
    {
        for (int k = 0; k < 6; k++)
        {
            var his = dog.day.At(day.Clock);
            if (his.stay.Goes)
            {
                if (!day.Go(Flat(his.stay.Last), DogPace)) return false;
                if (day.Clock < his.stay.to) day.Until(his.stay.to + 0.01f, BeastDoes.Stand);
            }
            else if ((Flat(his.at) - day.Flat).magnitude < 0.3f) break;
            else if (!day.Go(Flat(his.at), DogPace)) return false;
        }
        var n = dog.day.At(day.Clock);
        if (day.Clock > 24f * hour - 30f) return false;
        if (n.stay.Goes || !BeastMoves.Down(n.stay.does)) return true;
        float lies = BeastMoves.LiesDown(dog.kind) + 2f;
        if (n.left > lies + BeastMoves.Rises(dog.kind)) day.For(lies, n.stay.does, n.stay.faces, lies: n.stay.lies);
        else day.Until(n.stay.to + 0.01f, BeastDoes.Stand, n.stay.faces);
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
