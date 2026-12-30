// What hands may do with a thing between two players (-between-two): take it from where it lies or flies, or out of a friend's hand at arm's length, or over into one's own other hand; and let it go, with or without a throw, or lay it where it belongs. The machine that keeps the things and the one that only guesses ahead run this very code on what each knows, so a guess comes out as the answer does unless somebody else was first.
using System.Collections.Generic;
using UnityEngine;

public enum HandDeed { Take = 1, LetGo = 2, Lay = 3 }

public struct HandAsk
{
    public int number, thing, end, hand, seen;
    public HandDeed deed;
    public double moment;
    public Vector3 from, going, local;
    public Quaternion turn;
    public int where, slot, on;
    public ThingPlace place;
}

public static class HandsOnThings
{
    public const float PalmMost = 3f, LaysWithin = 7f;

    public static SharedThing Find(IReadOnlyList<SharedThing> things, int id)
    {
        for (int i = 0; i < things.Count; i++)
            if (things[i].id == id) return things[i];
        return null;
    }

    public static SharedThing In(IReadOnlyList<SharedThing> things, int who, int hand)
    {
        for (int i = 0; i < things.Count; i++)
            for (int e = 0; e < 2; e++)
                if (things[i].grips[e].who == who && things[i].grips[e].Uses(hand)) return things[i];
        return null;
    }

    public static bool WithinReach(SharedThing x, int end, Vector3 from, double moment, float slack)
    {
        float far = Mathf.Min((x.EndAt(end, moment) - from).magnitude, (x.End(end) - from).magnitude);
        return far <= x.kind.Reach(!x.Held && !x.flies) + slack;
    }

    public static bool MayTake(IReadOnlyList<SharedThing> things, int who, SharedThing x, int end, int hand)
    {
        if (x == null || x.stays || x.Sunk || x.place == ThingPlace.Used || end < 0 || end >= x.kind.Ends || who == ThingGrip.Nobody) return false;
        if (hand is not (ThingGrip.Left or ThingGrip.Right or ThingGrip.Both) || x.kind.twoHands != (hand == ThingGrip.Both)) return false;
        return In(things, who, hand) == null;
    }

    public static bool Does(IReadOnlyList<SharedThing> things, int who, in HandAsk ask, float slack)
    {
        var x = Find(things, ask.thing);
        return ask.deed switch
        {
            HandDeed.Take => Takes(things, who, x, ask, slack),
            HandDeed.LetGo => LetsGo(who, x, ask),
            HandDeed.Lay => Lays(who, x, ask),
            _ => false,
        };
    }

    static bool Takes(IReadOnlyList<SharedThing> things, int who, SharedThing x, in HandAsk ask, float slack)
    {
        if (!MayTake(things, who, x, ask.end, ask.hand) || x.grips[ask.end].turn != ask.seen || !WithinReach(x, ask.end, ask.from, ask.moment, slack)) return false;
        if (!x.Held)
        {
            x.mark = x.kind.slips == 0f ? x.mark : x.flies ? Mathf.Max(0f, x.mark - 1f) : 0f;
            (x.a, x.b, x.turn) = (x.EndAt(0, ask.moment), x.EndAt(1, ask.moment), x.TurnAt(ask.moment));
            x.Rests();
        }
        ref var g = ref x.grips[ask.end];
        (g.who, g.hand, g.since, g.turn) = (who, ask.hand, ask.moment, g.turn + 1);
        return true;
    }

    static bool LetsGo(int who, SharedThing x, in HandAsk ask)
    {
        if (!Has(who, x, ask)) return false;
        var going = Goes(x.kind, ask.going);
        if (x.kind.slips > 0f && x.mark <= 0f && going != Vector3.zero) x.mark = x.kind.slips;
        if (x.kind.rolls && x.kind.Ends == 1 && Turned(ask.turn)) x.turn = ask.turn;
        Frees(x, ask.end, ask.from, going, ask.moment);
        return true;
    }

    static bool Turned(Quaternion q) => q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w > 0.5f;

    static bool Has(int who, SharedThing x, in HandAsk ask) => x != null && ask.end is 0 or 1 && x.grips[ask.end].who == who && x.grips[ask.end].hand == ask.hand;

    static Vector3 Goes(SharedKind kind, Vector3 going) =>
        kind.thrown ? Vector3.ClampMagnitude(going, kind.fastest) : Vector3.ClampMagnitude(new Vector3(going.x, 0f, going.z), kind.slides);

    static bool Lays(int who, SharedThing x, in HandAsk ask)
    {
        if (!Has(who, x, ask) || !x.kind.rolls || (ask.from - x.a).magnitude > LaysWithin) return false;
        x.by = who;
        (x.grips[ask.end].who, x.grips[ask.end].turn) = (ThingGrip.Nobody, x.grips[ask.end].turn + 1);
        if (x.Held) return true;
        var half = (x.b - x.a) * 0.5f;
        x.Rests();
        (x.a, x.b) = (ask.from - half, ask.from + half);
        (x.turn, x.place, x.slot, x.on, x.local) = (ask.turn, ask.place, ask.slot, ask.on, ask.local);
        return true;
    }

    public static void Frees(SharedThing x, int end, Vector3 from, Vector3 going, double moment)
    {
        x.by = x.grips[end].who;
        (x.grips[end].who, x.grips[end].turn) = (ThingGrip.Nobody, x.grips[end].turn + 1);
        if (x.Held) return;
        var by = x.kind.Ends == 1 && (from - x.a).magnitude < PalmMost ? from - x.a : Vector3.zero;
        x.Flies(x.a + by, x.b + by, going, moment);
    }
}
