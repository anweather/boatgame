// One player's own two hands on the things between two (-between-two): what a hand that closes or opens means. An empty hand that closes takes what is in reach before one, or goes on reaching for a third of a second, so it catches what comes flying; a hand closed long before is a fist and catches nothing. A small thing stays in the hand as a charm does: a tap of that hand drops it, a longer hold throws it along the look, farther the longer, and the other hand closing takes it over. A long one takes both hands and is held as long as one of them is closed, as timber is.
using UnityEngine;

public struct HandsSeen
{
    public bool left, right, freeLeft, freeRight, able;
    public Vector3 eyes, look;
    public HandsOfOne body;

    public readonly bool Down(int hand) => hand == ThingGrip.Left ? left : right;

    public readonly bool Free(int hand) => hand == ThingGrip.Left ? freeLeft : freeRight;
}

public sealed class HandsBetween : IRemembersTime
{
    public const float Tap = 0.25f, WindsUpFor = 1f, Least = 4f, Most = 14f, Lift = 0.25f, CatchesFor = 0.35f, Before = 60f, Own = 40f, ComingCounts = 0.5f;

    readonly bool[] was = new bool[2];
    readonly double[] winds = { double.NaN, double.NaN }, reaches = { double.NegativeInfinity, double.NegativeInfinity };

    public HandsBetween() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now) => LetsGoOfMoments();

    public System.Func<SharedThing, int, bool> May;

    public (SharedThing thing, int end)? Aims { get; private set; }

    public float Wound(int hand, double now) => double.IsNaN(winds[hand]) ? 0f : Mathf.Clamp01(((float)(now - winds[hand]) - Tap) / WindsUpFor);

    public static Vector3 Throw(Vector3 look, float heldFor) =>
        heldFor < Tap ? Vector3.zero : (look.normalized + Vector3.up * Lift).normalized * Mathf.Lerp(Least, Most, Mathf.Clamp01((heldFor - Tap) / WindsUpFor));

    public void Step(BetweenTwo things, in HandsSeen s, double now)
    {
        int me = things.Me;
        if (!s.able)
        {
            for (int h = 0; h < 2; h++)
                if (things.In(me, h) is { } had) things.LetGo(had, s.body.Palm(had.grips[had.EndOf(me)].hand), Vector3.zero, now);
            Settles(s);
            Aims = null;
            return;
        }
        if (things.In(me, ThingGrip.Left) is { kind: { twoHands: true } } heavy)
        {
            if (!s.left && !s.right) things.LetGo(heavy, s.body.Palm(ThingGrip.Both), Vector3.zero, now);
            Settles(s);
            Aims = null;
            return;
        }
        for (int h = 0; h < 2; h++) One(things, s, h, now);
        Aims = Nearest(things, s, ThingGrip.Left, now) ?? Nearest(things, s, ThingGrip.Right, now);
        (was[0], was[1]) = (s.left, s.right);
    }

    void Settles(in HandsSeen s)
    {
        (was[0], was[1]) = (s.left, s.right);
        LetsGoOfMoments();
    }

    void LetsGoOfMoments()
    {
        winds[0] = winds[1] = double.NaN;
        reaches[0] = reaches[1] = double.NegativeInfinity;
    }

    void One(BetweenTwo things, in HandsSeen s, int h, double now)
    {
        bool closes = s.Down(h) && !was[h], opens = !s.Down(h) && was[h];
        if (things.In(things.Me, h) is { } has)
        {
            if (closes) winds[h] = now;
            if (!opens || double.IsNaN(winds[h])) return;
            things.LetGo(has, s.body.Palm(h), Throw(s.look, (float)(now - winds[h])), now);
            winds[h] = double.NaN;
            return;
        }
        winds[h] = double.NaN;
        if (!s.Free(h)) return;
        if (closes) reaches[h] = now;
        if (now - reaches[h] > CatchesFor || Nearest(things, s, h, now) is not { } to) return;
        if (things.Take(to.thing, to.end, to.thing.kind.twoHands ? ThingGrip.Both : h, s.body.chest, now)) reaches[h] = double.NegativeInfinity;
    }

    (SharedThing thing, int end)? Nearest(BetweenTwo things, in HandsSeen s, int h, double now)
    {
        if (!s.Free(h)) return null;
        (SharedThing thing, int end)? best = null;
        float least = Before;
        foreach (var x in things.things)
            for (int e = 0; e < x.kind.Ends; e++)
            {
                bool two = x.kind.twoHands, mine = x.grips[e].who == things.Me;
                if (two && (mine || x.grips[e].Held || !s.freeLeft || !s.freeRight)) continue;
                if (!HandsOnThings.MayTake(things.things, things.Me, x, e, two ? ThingGrip.Both : h) || !HandsOnThings.WithinReach(x, e, s.body.chest, now, 0f)) continue;
                if (May != null && !May(x, h)) continue;
                float off = mine ? Own : Vector3.Angle(s.look, x.EndAt(e, now) - s.eyes) * (x.flies ? ComingCounts : 1f);
                if (off >= least) continue;
                (best, least) = ((x, e), off);
            }
        return best;
    }
}
