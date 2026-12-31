// The things between two players kept for a whole crew (-between-two): one machine keeps them and answers, the others show what they were last told with their own hands' unanswered asks done on top of it, so a hand closes at once and there is still only ever one answer. What is asked is said again until it is answered, what is told is a row for each thing that changed, said ten times over, with a page of all the others going round, and both are numbered, so a message lost, doubled or late changes nothing. A thing is one row in one list on every machine: it is never two, and it is never none. The things a use lays are there on every machine from the start (Adds); the loose things of the world come and go by number (Comes, Goes), and a follower has them from the telling.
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

public sealed partial class BetweenTwo
{
    public const float Slack = 0.7f, LateMost = 1f, SeenOff = 3f, SinksFor = 1.5f, March = 0.02f, DrawnOwn = 1f, HeadOver = 0.5f, HeadWide = 0.24f, OwnHeadAfter = 0.5f;

    public readonly List<SharedThing> things = new();
    readonly List<SharedThing> told = new();
    readonly List<HandAsk> asked = new();
    readonly Dictionary<int, int> heard = new();
    readonly List<HandsOfOne> crew = new();
    int number, tells, lastTold = -1, laidOut;

    readonly BetweenOwed owed = new();
    readonly List<int> known = new();

    public System.Func<int, SharedKind> Kinds;

    public readonly List<(SharedThing thing, HandAsk ask)> laid = new();

    public readonly List<SharedThing> ended = new();

    public bool Whole { get; private set; } = true;

    public int Me { get; private set; }

    public bool Keeps { get; private set; } = true;

    public int Load { get; private set; }

    public int Changes { get; private set; }

    public int Unanswered => asked.Count;

    public bool Heard => Keeps || lastTold >= 0;

    public SharedThing Adds(SharedKind kind, Vector3 a, Vector3 b, bool stays = false)
    {
        var x = new SharedThing { id = laidOut++, kind = kind, a = a, b = b, homeA = a, homeB = b, mark = kind.fresh, stays = stays, homeStays = stays };
        return Joins(x);
    }

    SharedThing Joins(SharedThing x)
    {
        int i = things.Count;
        while (i > 0 && things[i - 1].id > x.id) i--;
        things.Insert(i, x);
        var kept = new SharedThing { id = x.id, kind = x.kind, homeA = x.homeA, homeB = x.homeB, homeStays = x.homeStays };
        kept.As(x);
        told.Insert(i, kept);
        return x;
    }

    public SharedThing Find(int id) => HandsOnThings.Find(things, id);

    public SharedThing Comes(int id, SharedKind kind, Vector3 a, Vector3 b)
    {
        if (Find(id) is { } there) return there;
        owed.Back(id);
        Changes++;
        return Joins(new SharedThing { id = id, kind = kind, a = a, b = b, homeA = a, homeB = b, mark = kind.fresh });
    }

    public void Goes(SharedThing x)
    {
        int i = things.IndexOf(x);
        if (i < 0) return;
        things.RemoveAt(i);
        told.RemoveAt(i);
        owed.Gone(x.id, Keeps);
        Changes++;
    }

    public bool Gives(SharedThing x, int who, int hand, double now)
    {
        if (!Keeps || x.Held || In(who, hand) != null) return false;
        x.Rests();
        ref var g = ref x.grips[0];
        (g.who, g.hand, g.since, g.turn) = (who, hand, now, g.turn + 1);
        Changes++;
        return true;
    }

    public void OutOfHand(SharedThing x)
    {
        if (!Keeps) return;
        for (int e = 0; e < 2; e++)
            if (x.grips[e].Held) (x.grips[e].who, x.grips[e].turn) = (ThingGrip.Nobody, x.grips[e].turn + 1);
        x.Rests();
        Changes++;
    }

    public SharedThing In(int who, int hand) => HandsOnThings.In(things, who, hand);

    public bool Take(SharedThing x, int end, int hand, Vector3 from, double now) =>
        Asks(new HandAsk { deed = HandDeed.Take, thing = x.id, end = end, hand = hand, seen = x.grips[end].turn, moment = now, from = from });

    public bool LetGo(SharedThing x, Vector3 from, Vector3 going, double now)
    {
        int end = x.EndOf(Me);
        return end >= 0 && Asks(new HandAsk { deed = HandDeed.LetGo, thing = x.id, end = end, hand = x.grips[end].hand, moment = now, from = from, going = going, turn = x.turn });
    }

    public bool Lay(SharedThing x, HandAsk to, double now)
    {
        int end = x.EndOf(Me);
        if (end < 0) return false;
        (to.deed, to.thing, to.end, to.hand, to.moment) = (HandDeed.Lay, x.id, end, x.grips[end].hand, now);
        return Asks(to);
    }

    bool Done(int who, in HandAsk ask, float slack)
    {
        owed.Again(ask.thing, BetweenOwed.SaidOver);
        if (!HandsOnThings.Does(things, who, ask, slack)) return false;
        if (Keeps && ask.deed == HandDeed.Lay && Find(ask.thing) is { Held: false } x) laid.Add((x, ask));
        return true;
    }

    bool Asks(HandAsk ask)
    {
        if (!Heard || !Done(Me, ask, 0f)) return false;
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
            Done(who, ask, Slack);
        }
        heard[who] = done;
    }

    public bool Stirs() => owed.Stirs(things);

    public float[] Told() => owed.Tells(new BetweenSaid.TellingHead { tells = ++tells, load = Load, many = things.Count }, heard, things);

    public bool Hears(float[] said)
    {
        if (Keeps || !BetweenSaid.Reads(said, Me, lastTold, out var head)) return false;
        lastTold = head.tells;
        Listed(said, head);
        if (head.load != Load) asked.Clear();
        Load = head.load;
        number = Mathf.Max(number, head.heard);
        asked.RemoveAll(ask => ask.number <= head.heard);
        for (int i = 0; i < things.Count; i++)
        {
            var (x, t) = (things[i], told[i]);
            if (!x.Held && !t.Held && x.left == t.left && t.flies && x.grips[0].turn == t.grips[0].turn && x.grips[1].turn == t.grips[1].turn)
            {
                x.mark = t.mark;
                continue;
            }
            var (wasA, wasB, was) = (x.a, x.b, (x.grips[0].who, x.grips[1].who));
            x.As(t);
            if (x.Held && was == (x.grips[0].who, x.grips[1].who) && (wasA - x.a).magnitude < DrawnOwn && (wasB - x.b).magnitude < DrawnOwn) (x.a, x.b) = (wasA, wasB);
        }
        foreach (var ask in asked) HandsOnThings.Does(things, Me, ask, Slack);
        Changes++;
        return true;
    }

    SharedThing Shown(int id, int kind)
    {
        if (Find(id) is { } there)
        {
            if (there.kind.number == kind) return there;
            Goes(there);
        }
        return kind != 0 && Kinds?.Invoke(kind) is { } made ? Joins(new SharedThing { id = id, kind = made }) : null;
    }

    void Listed(float[] said, in BetweenSaid.TellingHead head)
    {
        known.Clear();
        for (int r = 0; r < head.rows; r++)
        {
            int at = head.rowsAt + r * BetweenSaid.ThingWide, id = (int)said[at];
            known.Add(id);
            if (Shown(id, (int)said[at + 1]) != null) BetweenSaid.Reads(said, at, HandsOnThings.Find(told, id));
        }
        for (int i = things.Count - 1; i >= 0; i--)
            if (things[i].kind.number != 0 && !known.Contains(things[i].id) && BetweenSaid.SaysGone(said, head, things[i].id)) Goes(things[i]);
        Whole |= things.Count == head.many;
    }

    HandsOfOne? Of(int who)
    {
        foreach (var c in crew)
            if (c.who == who) return c;
        return null;
    }

    public void Step(double now, IReadOnlyList<HandsOfOne> bodies, IGroundBetween ground)
    {
        bool newcomer = false;
        foreach (var body in bodies) newcomer |= Of(body.who) == null;
        if (Keeps && newcomer) owed.All(things);
        crew.Clear();
        crew.AddRange(bodies);
        ended.Clear();
        if (!Heard) return;
        if (Keeps) Forgets();
        foreach (var x in things)
        {
            if (x.stays || x.OfTheWorld) continue;
            if (Keeps) LeftBehind(x, now);
            if (x.Held) Carried(x, now, ground);
            else if (x.flies) Marches(x, now, ground);
            else if (x.afloat) Bobs(x, ground);
            else if (Keeps && x.Sunk && now >= x.sank + SinksFor) Home(x);
        }
    }

    readonly List<int> left = new();

    void Forgets()
    {
        left.Clear();
        foreach (int who in heard.Keys)
            if (Of(who) == null) left.Add(who);
        foreach (int who in left) heard.Remove(who);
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
        owed.Clear();
        laid.Clear();
        Whole = keeps;
        if (!keeps)
        {
            for (int i = things.Count - 1; i >= 0; i--)
                if (things[i].kind.number != 0) Goes(things[i]);
            return;
        }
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
        foreach (var x in things)
            if (x.kind.rolls) OutOfHand(x);
            else x.GoesHome();
        BetweenSaid.Loads(saved, things, now);
        Changes++;
    }
}
