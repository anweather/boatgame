// One player's own two hands on the things between two (-between-two): what a hand that closes or opens means. An empty hand that closes takes what is in reach before one, or goes on reaching for a third of a second, so it catches what comes flying; a hand closed long before is a fist and catches nothing. A small thing stays in the hand as a charm does: a tap of that hand drops it, a longer hold throws it along the look, farther the longer, and the other hand closing takes it over. What the world can lay somewhere (a torch in its stand, a bundle on the rack) goes there by the tap (Goes). A long one takes both hands and is held as long as one of them is closed, as timber is.
using UnityEngine;

public struct HandsSeen
{
    public bool left, right, freeLeft, freeRight;
    public HandsAre at;
    public Vector3 eyes, look, going;
    public HandsOfOne body;

    public readonly bool Down(int hand) => hand == ThingGrip.Left ? left : right;

    public readonly bool Free(int hand) => hand == ThingGrip.Left ? freeLeft : freeRight;
}

public sealed class HandsBetween : IRemembersTime
{
    public const float Tap = 0.25f, WindsUpFor = 1f, Least = 4f, Lift = 0.25f, CatchesFor = 0.35f, Before = 60f, Own = 40f, ComingCounts = 0.5f, Looked = 20f, Farther = 0.1f;

    readonly bool[] was = new bool[2];
    readonly SharedThing[] had = new SharedThing[2];
    readonly double[] winds = { double.NaN, double.NaN }, reaches = { double.NegativeInfinity, double.NegativeInfinity };

    public HandsBetween() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now) => LetsGoOfMoments();

    public System.Func<SharedThing, int, bool> May;

    public (SharedThing thing, int end)? Aims { get; private set; }

    public float Wound(int hand, double now) => double.IsNaN(winds[hand]) ? 0f : Mathf.Clamp01(((float)(now - winds[hand]) - Tap) / WindsUpFor);

    public System.Func<SharedThing, int, HandAsk?> Goes;

    public static Vector3 Throw(Vector3 look, float heldFor, float fastest = 14f) =>
        heldFor < Tap ? Vector3.zero : (look.normalized + Vector3.up * Lift).normalized * Mathf.Lerp(Mathf.Min(Least, fastest * 0.6f), fastest, Mathf.Clamp01((heldFor - Tap) / WindsUpFor));

    public void Step(BetweenTwo things, in HandsSeen s, double now)
    {
        int me = things.Me;
        for (int h = 0; h < 2; h++)
            if (things.In(me, h) is { } had && s.at > had.kind.keeps) things.LetGo(had, s.body.Palm(had.grips[had.EndOf(me)].hand), Vector3.zero, now);
        if (s.at == HandsAre.Helpless)
        {
            Settles(s);
            Aims = null;
            return;
        }
        if (things.In(me, ThingGrip.Left) is { kind: { twoHands: true } } heavy)
        {
            if (!s.left && !s.right) LetsGo(things, heavy, ThingGrip.Both, s, s.going, now);
            Settles(s);
            Aims = null;
            return;
        }
        for (int h = 0; h < 2; h++) One(things, s, h, now);
        Aims = Nearest(things, s, ThingGrip.Left, now) ?? Nearest(things, s, ThingGrip.Right, now);
        (was[0], was[1]) = (s.left, s.right);
        (had[0], had[1]) = (things.In(me, ThingGrip.Left), things.In(me, ThingGrip.Right));
    }

    void LetsGo(BetweenTwo things, SharedThing x, int hand, in HandsSeen s, Vector3 going, double now)
    {
        bool lays = going == Vector3.zero || x.kind.twoHands;
        if (lays && Goes?.Invoke(x, hand) is { } to && things.Lay(x, to, now)) return;
        things.LetGo(x, s.body.Palm(hand), going, now);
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
            if (closes && had[h] == has) winds[h] = now;
            if (!opens || double.IsNaN(winds[h])) return;
            LetsGo(things, has, h, s, Throw(s.look, (float)(now - winds[h]), has.kind.fastest), now);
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
                if (s.at > x.kind.keeps || mine && !x.kind.passes) continue;
                if (two && (mine || x.grips[e].Held || !s.freeLeft || !s.freeRight)) continue;
                if (!HandsOnThings.MayTake(things.things, things.Me, x, e, two ? ThingGrip.Both : h) || !HandsOnThings.WithinReach(x, e, s.body.chest, now, 0f)) continue;
                if (May != null && !May(x, h)) continue;
                float off = mine ? Own : x.OfTheWorld ? Looked + (x.End(e) - s.body.chest).magnitude * Farther : Vector3.Angle(s.look, x.EndAt(e, now) - s.eyes) * (x.flies ? ComingCounts : 1f);
                if (off >= least || x.Held && !mine && off >= x.kind.aim) continue;
                (best, least) = ((x, e), off);
            }
        return best;
    }
}
