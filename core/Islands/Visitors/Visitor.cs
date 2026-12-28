// One clumsy visitor of a city (brief 436): the sailor's feet in a town (TownStride, LadderWalk, the paces of OwnWalk) with a will of its own drawn from its seed (along walls, to the farthest thing seen, somewhere and back, hopping, backwards, at every ladder and door, at edges, into corners); it writes down where it went, stuck, sank into something, went through something, fell and what became of it, each with its second.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum VisitorWill { AlongWalls, Farthest, SomewhereAndBack, Hopping, Backwards, AtWhatDraws, AtEdges, IntoCorners }

public readonly struct VisitorFound
{
    public readonly string kind, note;
    public readonly int seed;
    public readonly float second;
    public readonly Vector3 at, from;

    public VisitorFound(string kind, int seed, float second, Vector3 at, Vector3 from, string note) => (this.kind, this.seed, this.second, this.at, this.from, this.note) = (kind, seed, second, at, from, note);

    public override string ToString() => FormattableString.Invariant($"{kind} | {at.x:0.0} {at.y:0.0} {at.z:0.0} | from {from.x:0.0} {from.y:0.0} {from.z:0.0} | seed {seed} second {second:0.0} | {note}");
}

public sealed class Visitor
{
    public const float Dt = 1f / 30f, FarFall = 4f, Stays = 45f, NoWayBack = 150f, Moved = 0.5f, Window = 4f;
    const float ChestAt = 1f, SetBack = OverTheEdge.SetBackAt;

    readonly VisitorsCity city;
    readonly VisitorMover mover;
    readonly TownStride stride;
    readonly LadderWalk ladder = new();
    readonly BodyNumbers n = new();
    readonly int seed;
    readonly System.Random dice;
    readonly List<ClimbLine> near = new();

    public readonly VisitorWill will;
    public readonly List<VisitorFound> found = new();
    public readonly HashSet<int> been = new();
    public readonly Dictionary<(int, int, int), int> off = new();
    public Vector3 at;
    public float second;

    readonly SetFree setFree = new();
    readonly Func<Vector3, bool> stands;
    public float setBackFrom, setBackTill = float.PositiveInfinity;
    public readonly List<float> freedAfter = new();
    float heldSince, triedFor;
    Vector3 heldAt;
    Vector3 triedAt;

    HollowFooting footing;
    Vector3 fly, left, placed, leftFrom, windowFrom, goal, was;
    float rise, high, yaw, went, lostFor = -1f, windowEnds, wanders, thinks, blocked, offFor, offWas, placedAt, jumpsIn;
    bool inAir, runs, backAgain;

    public bool Free { get; private set; }

    public Visitor(VisitorsCity city, int seed, Vector3 from) : this(city, seed) => Placed(from);

    public Visitor(VisitorsCity city, int seed)
    {
        this.city = city;
        this.seed = seed;
        dice = new System.Random(seed * 7919 + 17);
        will = (VisitorWill)(seed % 8);
        mover = new VisitorMover(city.skin);
        stride = new TownStride(mover.Moves);
        stands = p => mover.Stands(p) && mover.near.Floor(p + Vector3.up * 0.3f, 1f) < 1f;
        Placed(seed < 8 ? city.start : Somewhere());
    }

    float Any(float from, float to) => from + (float)dice.NextDouble() * (to - from);

    Vector3 Somewhere()
    {
        var to = city.start;
        for (int i = 0; i < 40; i++)
            if (mover.Stands(to = city.spots[dice.Next(city.spots.Count)])) break;
        return to + Vector3.up * 0.03f;
    }

    void Placed(Vector3 to)
    {
        SetTo(to);
        left = placed = goal = to;
        setFree.Elsewhere(to);
        footing = new HollowFooting(to);
        offFor = 0f;
        placedAt = second;
        went = 0f;
        yaw = Any(0f, 360f);
        thinks = 0f;
    }

    void SetTo(Vector3 to)
    {
        at = windowFrom = was = leftFrom = to;
        rise = 0f;
        high = to.y;
        fly = Vector3.zero;
        inAir = false;
        lostFor = -1f;
        windowEnds = second + Window;
        (heldAt, heldSince) = (to, second);
        stride.Settled();
    }

    public static Vector3 Way(float yaw) => new(Mathf.Sin(yaw * Mathf.Deg2Rad), 0f, Mathf.Cos(yaw * Mathf.Deg2Rad));

    void Found(string kind, Vector3 where, Vector3 from, string note) => found.Add(new VisitorFound(kind, seed, second, where, from, note));

    public void Goes(float seconds)
    {
        for (float until = second + seconds; second < until;)
        {
            bool jumps = Wills();
            Steps(Way(yaw), runs, jumps);
            Looks();
        }
    }

    void Turned(float by) => yaw = Mathf.Repeat(yaw + by, 360f);

    void Toward(Vector3 p) => yaw = Mathf.Atan2(p.x - at.x, p.z - at.z) * Mathf.Rad2Deg;

    float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    bool Wills()
    {
        went = Mathf.Max(went, Flat(at, placed));
        bool held = Flat(at, was) < Dt * n.walkPace * 0.35f;
        blocked = held ? blocked + Dt : 0f;
        was = at;
        thinks -= Dt;
        wanders -= Dt;
        jumpsIn -= Dt;
        runs = will is VisitorWill.AtEdges or VisitorWill.Hopping || will == VisitorWill.SomewhereAndBack && seed % 16 < 8;
        switch (will)
        {
            case VisitorWill.AlongWalls:
                Turned(held ? 24f : -2.5f);
                return dice.Next(300) == 0;
            case VisitorWill.Farthest:
                if (blocked > 1f || thinks <= 0f) Sees(false);
                return blocked > 0.5f && dice.Next(20) == 0;
            case VisitorWill.Hopping:
                if (blocked > 0.6f || thinks <= 0f) (yaw, thinks, blocked) = (Any(0f, 360f), Any(2f, 9f), 0f);
                if (jumpsIn > 0f) return false;
                jumpsIn = Any(0.7f, 2f);
                return true;
            case VisitorWill.Backwards:
                if (blocked > 0.5f || thinks <= 0f) (yaw, thinks, blocked) = (yaw + Any(100f, 260f), Any(3f, 14f), 0f);
                return dice.Next(500) == 0;
            case VisitorWill.AtEdges:
                if (blocked > 1f || thinks <= 0f) Sees(true);
                return dice.Next(60) == 0;
            case VisitorWill.IntoCorners:
                if (thinks <= 0f) (yaw, thinks) = (Any(0f, 360f), Any(5f, 11f));
                else if (blocked > 0.8f && blocked < 0.8f + Dt * 1.5f) Turned(dice.Next(2) == 0 ? 45f : -45f);
                return blocked > 0.8f && dice.Next(25) == 0;
            default:
                if (goal == at || Flat(goal, at) < 0.5f || thinks <= 0f) Chooses();
                if (wanders <= 0f) Toward(goal);
                if (blocked > 0.7f) (wanders, yaw, blocked) = (Any(0.6f, 2.5f), yaw + (dice.Next(2) == 0 ? 1f : -1f) * Any(50f, 130f), 0f);
                return blocked > 0.4f && dice.Next(20) == 0;
        }
    }

    void Chooses()
    {
        thinks = Any(15f, 40f);
        if (will == VisitorWill.SomewhereAndBack && (backAgain = !backAgain))
        {
            goal = left;
            left = at;
            return;
        }
        var all = will == VisitorWill.AtWhatDraws ? city.lures : city.spots;
        goal = all[dice.Next(all.Count)];
        for (int i = 0; i < 30; i++)
        {
            var other = all[dice.Next(all.Count)];
            if (Flat(other, at) > 1.5f && (other - at).sqrMagnitude < (goal - at).sqrMagnitude) goal = other;
        }
    }

    void Sees(bool edges)
    {
        blocked = 0f;
        thinks = Any(4f, 12f);
        float best = -1f, turned = Any(0f, 360f);
        for (int k = 0; k < 12; k++)
        {
            float way = turned + k * 30f, far = 0f;
            var eye = at + Vector3.up * 1.5f;
            while (far < 24f && !mover.near.Crosses(eye + Way(way) * far, eye + Way(way) * (far + 1.5f))) far += 1.5f;
            if (edges)
            {
                float d = 1f;
                while (d < far && mover.near.Floor(at + Way(way) * d + Vector3.up, 3.5f) < 3.5f) d += 1f;
                far = d < far ? 40f - d : 0f;
            }
            if (far > best) (best, yaw) = (far, way);
        }
    }

    void Steps(Vector3 heading, bool fast, bool jumps)
    {
        Walks(heading, fast, jumps);
        bool fell = setFree.Falls;
        var from = at;
        var tries = new HeldTries { at = at, wished = fly * Dt, jumps = jumps && second >= setBackFrom && second < setBackTill, rests = !inAir, apart = lostFor >= 0f || ladder.Climbing };
        if (tries.apart || !fell && HeldFast.Away(tries, heldAt)) (heldAt, heldSince) = (at, second);
        bool back = setFree.Step(tries, stands, Dt, out var to);
        if (!fell && setFree.Falls) (triedAt, triedFor) = (at, second - heldSince);
        if (!back) return;
        freedAfter.Add(second - heldSince);
        Found(SetFreeKind, triedAt, leftFrom, FormattableString.Invariant($"held {triedFor:0.0} s, free after {freedAfter[^1]:0.0} s, on {to.x:0.0} {to.y:0.0} {to.z:0.0}, {(to - from).magnitude:0.0} m off"));
        SetTo(to + Vector3.up * 0.03f);
    }

    public const string SetFreeKind = "held fast, set free";

    void Walks(Vector3 heading, bool fast, bool jumps)
    {
        second += Dt;
        if (lostFor >= 0f)
        {
            lostFor += Dt;
            if (lostFor >= SetBack)
            {
                city.Lost(at, out var back);
                Placed(dice.Next(4) == 0 ? back + Vector3.up * 0.1f : Somewhere());
                return;
            }
        }
        if (!inAir) fly = heading * (n.walkPace * (fast ? n.runTimesAsFast : 1f));
        var step = fly * Dt;
        if (city.ladders.Count > 0 && Climbs(step, jumps)) return;
        bool leaps = jumps && !inAir;
        var from = at;
        if (!inAir) high = at.y;
        stride.Steps(at, step, rise, inAir, leaps, n.jumpSpeed, Dt);
        bool fell = inAir;
        (at, rise, inAir) = (stride.At, stride.Rise, stride.InAir);
        high = Mathf.Max(high, at.y);
        if (inAir && !fell) leftFrom = from;
        if (mover.near.Crosses(from + Vector3.up * ChestAt, at + Vector3.up * ChestAt)) Found("went through", at, from, "");
        if (lostFor < 0f && city.Lost(at, out _))
        {
            Free = true;
            if (city.key == VisitorsCity.Cave) Found(high - at.y > FarFall ? "fell, set back from the water" : "waded too deep, set back", at, leftFrom, "");
            else Found("fell, the grey, set back", at, leftFrom, "");
            if (city.key == VisitorsCity.Cave) SetTo(footing.Last + Vector3.up * 0.1f);
            else lostFor = 0f;
        }
        else if (fell && !inAir && high - at.y > FarFall) Found(city.SpotNear(at, 0.6f, 0.6f) >= 0 ? "fell onto a way" : "fell beside the ways", at, leftFrom, FormattableString.Invariant($"{high - at.y:0.0} m"));
    }

    bool Climbs(Vector3 step, bool jumps)
    {
        if (!ladder.Climbing)
        {
            near.Clear();
            foreach (var l in city.ladders) if ((l.On(l.LevelWith(at)) - at).sqrMagnitude < 9f) near.Add(l);
            if (inAir || near.Count == 0 || !ladder.Takes(near, at, step, 0, Dt)) return false;
        }
        var how = ladder.Climbs(1f, dice.Next(900) == 0 ? 50f : 0f, 0, jumps && dice.Next(12) == 0, Dt);
        at = ladder.Onto(how);
        rise = 0f;
        inAir = how == LadderWalk.Left.LetGo;
        fly = Vector3.zero;
        high = at.y;
        (windowFrom, windowEnds) = (at, second + Window);
        return true;
    }

    void Looks()
    {
        if (lostFor >= 0f || ladder.Climbing) return;
        int tick = Mathf.RoundToInt(second / Dt);
        if (city.key == VisitorsCity.Cave && tick % 6 == 0) footing.SetsBack(at, mover.near.Floor(at + Vector3.up * 0.3f, 1.2f) < 1.2f);
        if (tick % 6 == 0 && !inAir)
        {
            int spot = city.SpotNear(at, 0.6f, 0.5f);
            if (spot >= 0)
            {
                city.Beside(at, 0.45f, 0.5f, been);
                offFor = 0f;
                Free = true;
            }
            else
            {
                var k = (Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.y), Mathf.FloorToInt(at.z));
                off[k] = off.TryGetValue(k, out int m) ? m + 1 : 1;
                offFor += 6 * Dt;
                if (offFor > NoWayBack)
                {
                    Found(Came ? "no way back" : "no way on from where set down", at, leftFrom, "off every way for so long");
                    Placed(Somewhere());
                    return;
                }
            }
        }
        if (tick % 15 == 0 && mover.Inside(at)) Found("inside something", at, leftFrom, "");
        if ((at - windowFrom).sqrMagnitude > Moved * Moved) (windowFrom, windowEnds) = (at, second + Window);
        if (second > windowEnds)
        {
            if (Stuck()) return;
            (windowFrom, windowEnds) = (at, second + Window * 3f);
        }
        if (second - placedAt > Stays && dice.Next(1800) == 0 && offFor <= 0f) Placed(Somewhere());
    }

    public bool Came => went > 1f;

    bool Stuck()
    {
        var from = at;
        float then = second;
        bool air = inAir;
        for (int k = 0; k < (second >= setBackFrom ? 12 : 8); k++)
            for (int i = 0; i < 38; i++)
            {
                Steps(Way(k * 45f), i % 2 == 0, i is 6 or 26);
                if (lostFor >= 0f || (at - from).sqrMagnitude > Moved * Moved) return false;
            }
        mover.Meets(from, 0.05f);
        found.Add(new VisitorFound(Came ? "stuck" : "stuck where set down", seed, then, from, leftFrom, (air ? "hangs, " : "") + (mover.Inside(from) ? "inside something" : "eight ways and jumps")));
        Placed(Somewhere());
        return true;
    }
}
