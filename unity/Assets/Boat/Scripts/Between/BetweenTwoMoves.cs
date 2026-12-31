// Where the things between two players go between the hands (-between-two): with the hands that hold them, through the air until they meet the ground, a wall, a head or the sea, and up and down on the water (BetweenTwo).
using UnityEngine;

public sealed partial class BetweenTwo
{
    void Carried(SharedThing x, double now, IGroundBetween ground)
    {
        if (x.kind.Ends == 1)
        {
            if (Of(x.grips[0].who) is { } holds) x.a = x.b = holds.Palm(x.grips[0].hand);
            return;
        }
        var (first, second) = (Of(x.grips[0].who), Of(x.grips[1].who));
        if (first is { } p && second is { } q)
        {
            var (handsA, handsB) = (p.Palm(x.grips[0].hand), q.Palm(x.grips[1].hand));
            if (Keeps && LongCarry.TooFar(handsA, handsB, x.kind.length)) Drops(x, x.grips[0].since > x.grips[1].since ? 0 : 1, now);
            else (x.a, x.b) = LongCarry.Between(handsA, handsB, x.kind.length);
        }
        else if (first is { } a && !x.grips[1].Held) (x.a, x.b) = (a.Palm(x.grips[0].hand), Trails(x.b, a.Palm(x.grips[0].hand), x.kind, ground));
        else if (second is { } b && !x.grips[0].Held) (x.b, x.a) = (b.Palm(x.grips[1].hand), Trails(x.a, b.Palm(x.grips[1].hand), x.kind, ground));
    }

    static float Floor(Vector3 at, IGroundBetween ground) => Mathf.Max(ground.Ground(at), ground.Sea(at));

    static Vector3 Trails(Vector3 far, Vector3 hands, SharedKind kind, IGroundBetween ground) => LongCarry.Trails(hands, far, kind.length, Floor(far, ground) + kind.lies);

    void Marches(SharedThing x, double now, IGroundBetween ground)
    {
        while (x.flies && x.marched < now)
        {
            double next = System.Math.Min(now, x.marched + March);
            var (from, to) = ((x.EndAt(0, x.marched) + x.EndAt(1, x.marched)) * 0.5f, (x.EndAt(0, next) + x.EndAt(1, next)) * 0.5f);
            x.marched = next;
            if (x.kind.bumps && HeadIn(x, to, next) is { } who)
            {
                Meets(x, from, next, who);
                continue;
            }
            if (ground.Stops(from, to) is { } hit)
            {
                if (x.kind.rolls)
                {
                    Meets(x, hit, next, ThingGrip.Nobody);
                    continue;
                }
                var half = (x.fromB - x.fromA) * 0.5f;
                x.Flies(hit - half, hit + half, Vector3.zero, next);
                continue;
            }
            (x.a, x.b) = (x.EndAt(0, next), x.EndAt(1, next));
            if (to.y > Floor(to, ground) + x.kind.lies) continue;
            if (x.kind.rolls)
            {
                to.y = Mathf.Max(to.y, Floor(to, ground) + x.kind.lies);
                Meets(x, to, next, ThingGrip.Nobody);
                continue;
            }
            Lands(x, to, next, ground);
        }
    }

    int? HeadIn(SharedThing x, Vector3 at, double when)
    {
        foreach (var c in crew)
            if ((c.who != x.by || when - x.left > OwnHeadAfter) && (at - (c.chest + Vector3.up * HeadOver)).sqrMagnitude < HeadWide * HeadWide) return c.who;
        return null;
    }

    void Meets(SharedThing x, Vector3 at, double when, int head)
    {
        var half = (x.fromB - x.fromA) * 0.5f;
        x.met = x.Going(when);
        x.turn = x.TurnAt(when);
        (x.a, x.b) = (at - half, at + half);
        (x.flies, x.landed, x.bumped) = (false, when, head);
        if (x.Ends()) ended.Add(x);
        if (Keeps) Changes++;
    }

    void Lands(SharedThing x, Vector3 at, double when, IGroundBetween ground)
    {
        bool wet = ground.Sea(at) > ground.Ground(at);
        (x.flies, x.landed, x.afloat) = (false, when, wet && x.kind.floats);
        if (wet && !x.kind.floats) x.sank = when;
        x.a.y = Floor(x.a, ground) + x.kind.lies;
        x.b.y = Floor(x.b, ground) + x.kind.lies;
        if (Keeps) Changes++;
    }

    static void Bobs(SharedThing x, IGroundBetween ground)
    {
        x.a.y = Floor(x.a, ground) + x.kind.lies;
        x.b.y = Floor(x.b, ground) + x.kind.lies;
    }
}
