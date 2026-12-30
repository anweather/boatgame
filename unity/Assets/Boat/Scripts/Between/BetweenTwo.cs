// The things between two players kept for a whole crew (-between-two): one machine keeps them and answers, the others show what they were last told with their own hands' unanswered asks done on top of it, so a hand closes at once and there is still only ever one answer. What is asked is said again until it is answered, what is told is always everything, and both are numbered, so a message lost, doubled or late changes nothing. A thing is one row in one list on every machine: it is never two, and it is never none.
using System.Collections.Generic;
using UnityEngine;

public struct HandsOfOne
{
    public int who;
    public Vector3 chest, left, right;

    public readonly Vector3 Palm(int hand) => hand == ThingGrip.Left ? left : hand == ThingGrip.Right ? right : (left + right) * 0.5f;
}

public interface IGroundBetween
{
    float Ground(Vector3 at);
    float Sea(Vector3 at);
    Vector3? Stops(Vector3 from, Vector3 to);
}

public sealed class BetweenTwo
{
    public const float Slack = 0.7f, LateMost = 1f, SeenOff = 3f, SinksFor = 1.5f, March = 0.02f, DrawnOwn = 1f;

    public readonly List<SharedThing> things = new();
    readonly List<SharedThing> told = new();
    readonly List<HandAsk> asked = new();
    readonly Dictionary<int, int> heard = new();
    readonly List<HandsOfOne> crew = new();
    int number, tells, lastTold = -1;

    public int Me { get; private set; }

    public bool Keeps { get; private set; } = true;

    public int Load { get; private set; }

    public int Changes { get; private set; }

    public int Unanswered => asked.Count;

    public bool Heard => Keeps || lastTold >= 0;

    public SharedThing Adds(SharedKind kind, Vector3 a, Vector3 b, bool stays = false)
    {
        var x = new SharedThing { id = things.Count, kind = kind, a = a, b = b, homeA = a, homeB = b, mark = kind.fresh, stays = stays, homeStays = stays };
        things.Add(x);
        var kept = new SharedThing { id = x.id, kind = kind, homeA = a, homeB = b, homeStays = stays };
        kept.As(x);
        told.Add(kept);
        return x;
    }

    public SharedThing In(int who, int hand) => HandsOnThings.In(things, who, hand);

    public bool Take(SharedThing x, int end, int hand, Vector3 from, double now) =>
        Asks(new HandAsk { deed = HandDeed.Take, thing = x.id, end = end, hand = hand, seen = x.grips[end].turn, moment = now, from = from });

    public bool LetGo(SharedThing x, Vector3 from, Vector3 going, double now)
    {
        int end = x.EndOf(Me);
        return end >= 0 && Asks(new HandAsk { deed = HandDeed.LetGo, thing = x.id, end = end, hand = x.grips[end].hand, moment = now, from = from, going = going });
    }

    bool Asks(HandAsk ask)
    {
        if (!Heard || !HandsOnThings.Does(things, Me, ask, 0f)) return false;
        Changes++;
        if (Keeps) return true;
        ask.number = ++number;
        asked.Add(ask);
        return true;
    }

    public float[] Asked() => asked.Count == 0 ? null : BetweenSaid.Asks(Load, asked);

    public void Hears(int who, float[] said, double now)
    {
        if (!Keeps || who == Me || Of(who) is not { } body || !BetweenSaid.Reads(said, out int load, out var asks)) return;
        heard.TryGetValue(who, out int done);
        foreach (var one in asks)
        {
            var ask = one;
            if (ask.number <= done) continue;
            done = ask.number;
            Changes++;
            if (load != Load) continue;
            ask.moment = System.Math.Min(now, System.Math.Max(now - LateMost, ask.moment));
            if ((ask.from - body.chest).magnitude > SeenOff) ask.from = body.chest;
            HandsOnThings.Does(things, who, ask, Slack);
        }
        heard[who] = done;
    }

    public float[] Told() => BetweenSaid.Tells(++tells, Load, heard, things);

    public bool Hears(float[] said)
    {
        if (Keeps || !BetweenSaid.Reads(said, Me, told, lastTold, out var head)) return false;
        lastTold = head.tells;
        if (head.load != Load) asked.Clear();
        Load = head.load;
        number = Mathf.Max(number, head.heard);
        asked.RemoveAll(ask => ask.number <= head.heard);
        for (int i = 0; i < things.Count; i++)
        {
            var (x, t) = (things[i], told[i]);
            var (wasA, wasB, was) = (x.a, x.b, (x.grips[0].who, x.grips[1].who));
            x.As(t);
            if (x.Held && was == (x.grips[0].who, x.grips[1].who) && (wasA - x.a).magnitude < DrawnOwn && (wasB - x.b).magnitude < DrawnOwn) (x.a, x.b) = (wasA, wasB);
        }
        foreach (var ask in asked) HandsOnThings.Does(things, Me, ask, Slack);
        Changes++;
        return true;
    }

    HandsOfOne? Of(int who)
    {
        foreach (var c in crew)
            if (c.who == who) return c;
        return null;
    }

    public void Step(double now, IReadOnlyList<HandsOfOne> bodies, IGroundBetween ground)
    {
        crew.Clear();
        crew.AddRange(bodies);
        if (!Heard) return;
        if (Keeps) Forgets();
        foreach (var x in things)
        {
            if (x.stays) continue;
            if (Keeps) LeftBehind(x, now);
            if (x.Held) Carried(x, now, ground);
            else if (x.flies) Marches(x, now, ground);
            else if (x.afloat) Bobs(x, ground);
            else if (Keeps && x.Sunk && now >= x.sank + SinksFor) Home(x);
        }
    }

    readonly List<int> gone = new();

    void Forgets()
    {
        gone.Clear();
        foreach (int who in heard.Keys)
            if (Of(who) == null) gone.Add(who);
        foreach (int who in gone) heard.Remove(who);
    }

    void LeftBehind(SharedThing x, double now)
    {
        for (int e = 0; e < 2; e++)
            if (x.grips[e].Held && Of(x.grips[e].who) == null) Drops(x, e, now);
    }

    void Drops(SharedThing x, int end, double now)
    {
        HandsOnThings.Frees(x, end, x.a, Vector3.zero, now);
        Changes++;
    }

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
            if (ground.Stops(from, to) is { } hit)
            {
                var half = (x.fromB - x.fromA) * 0.5f;
                x.Flies(hit - half, hit + half, Vector3.zero, next);
                continue;
            }
            (x.a, x.b) = (x.EndAt(0, next), x.EndAt(1, next));
            if (to.y > Floor(to, ground) + x.kind.lies) continue;
            Lands(x, to, next, ground);
        }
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

    public void Home(SharedThing x)
    {
        if (!Keeps) return;
        x.GoesHome();
        Changes++;
    }

    public void Lays(SharedThing x, Vector3 a, Vector3 b)
    {
        if (!Keeps) return;
        x.GoesHome();
        (x.a, x.b, x.stays) = (a, b, true);
        Changes++;
    }

    public void Loosens(SharedThing x, Vector3 going, double now)
    {
        if (!Keeps || !x.stays) return;
        x.stays = false;
        x.grips[0].turn++;
        x.Flies(x.a, x.b, going, now);
        Changes++;
    }

    public void Becomes(int me, bool keeps, double now)
    {
        int was = Me;
        (Me, Keeps) = (me, keeps);
        asked.Clear();
        heard.Clear();
        (number, tells, lastTold) = (0, 0, -1);
        if (!keeps) return;
        foreach (var x in things)
            for (int e = 0; e < 2; e++)
                if (x.grips[e].who == was) x.grips[e].who = me;
                else if (x.grips[e].Held) Drops(x, e, now);
    }

    public string Saved => BetweenSaid.Saves(things);

    public void Loads(string saved, double now)
    {
        if (!Keeps) return;
        Load++;
        foreach (var x in things) x.GoesHome();
        BetweenSaid.Loads(saved, things, now);
        Changes++;
    }
}
