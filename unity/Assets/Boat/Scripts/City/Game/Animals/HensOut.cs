using System.Collections.Generic;
using UnityEngine;

// The three hens out in the dark, as a plain rule with no chance in it (-first-evening; docs/work/reviews/first-evening-for-two): a hen sees nothing at night but a lamp. In the dark she goes from whoever comes near; in a lamp's light she stands and stares into it, but only while the lamp is held still and nobody comes at her from the front or runs, so one holds the light and another goes round behind her. In the arms she is quiet in the dark and minds a lamp close by, until she is out of them again. Let go of by her pole she goes up onto it. Each fright tires her and she goes less far. One player alone has two to bring, for a lamp may be stood on the ground; the last then comes home by herself, and at daybreak all do. The first of them runs into the light of the village's fire and stands there, so that everybody sees how a hen takes a light. Stepped by the machine that keeps the world; everybody else reads HensOutSaid.
public struct HenCrew
{
    public int who;
    public Vector2 at;
    public float pace;
    public bool able;
}

public struct HenLight
{
    public Vector2 at;
    public float reach, pace;
    public bool loose;
}

public sealed class HensOut
{
    public const float Tick = 0.25f, CreaksFor = 3.5f, HearsWithin = 45f, NearFor = 2f, From = 19f, Latest = 22.5f, Daybreak = 5.4f;
    public const float InTheDark = 3.2f, Creeping = 1.3f, CreptTo = 2.5f, TooNear = 1.9f, FrontHalf = 70f, Runs = 3.3f, RunHeard = 6f;
    public const float LampStill = 1.1f, Dazzled = 1.6f, ShineReach = 6.5f, Reached = 2.9f, MindsWithin = 1.8f, OutOfHand = 2.2f, Pole = 2.6f, Together = 60f;
    public const float FirstRunLasts = 20f, Flight = 6.5f, Tires = 1.1f, ShortFlight = 2.4f, OnTheSpot = 1f, FlightPace = 3.6f, HomePace = 0.9f;

    public HensOutSaid said = new();
    public readonly Vector2[] perches;
    public readonly Vector2 foot;
    readonly YardGround ground;
    readonly HenLight fire;
    readonly Vector2[] hides;
    readonly System.Func<Vector2, bool> open;
    readonly Queue<Vector2>[] ways = { new(), new(), new() };
    readonly float[] litFor = new float[HensOutSaid.Hens];
    float nearFor;

    public HensOut(YardGround ground, Vector2 foot, Vector2[] perches, HenLight fire, Vector2[] hides, System.Func<Vector2, bool> open) => (this.ground, this.foot, this.perches, this.fire, this.hides, this.open) = (ground, foot, perches, fire, hides, open);

    public static Vector2[] Hides(YardGround ground, Vector2 foot, Vector2 fire, System.Func<Vector2, bool> open)
    {
        var first = Spot(ground, foot, fire, 4f, 6f, open, (p, _) => 0.35f * (p - foot).magnitude);
        var second = Spot(ground, foot, foot, 18f, 24f, p => open(p) && (p - fire).magnitude > 11f, (_, off) => off);
        var third = Spot(ground, foot, foot, 25f, 34f, p => open(p) && (p - fire).magnitude > 14f, (p, off) => off + Mathf.Max(0f, 14f - (p - (second ?? p)).magnitude));
        return first == null || second == null || third == null ? null : new[] { first.Value, second.Value, third.Value };
    }

    static Vector2? Spot(YardGround ground, Vector2 foot, Vector2 about, float near, float far, System.Func<Vector2, bool> open, System.Func<Vector2, float, float> worth)
    {
        Vector2? best = null;
        float least = float.MaxValue;
        for (int k = 0; k < 48 * 20; k++)
        {
            float r = near + k / 48 * 0.5f;
            var p = about + Toward(k % 48 * 7.5f * Mathf.Deg2Rad) * r;
            if (r > far || !ground.Free(p) || !open(p)) continue;
            float now = worth(p, Mathf.Abs(r - (near + far) * 0.5f));
            if (now < least && ground.Way(foot, p) != null) (best, least) = (p, now);
        }
        return best;
    }

    public void Opens(HensOutSaid opened, double clock)
    {
        said = opened;
        foreach (var way in ways) way.Clear();
        nearFor = 0f;
        PutsDown(clock, _ => true);
        RunOn(clock);
    }

    public void RunOn(double clock)
    {
        if (said.evening != HensEvening.Out || clock - said.since > CreaksFor + FirstRunLasts) return;
        for (int k = 0; k < said.hens.Length; k++)
            if (said.hens[k] is { does: HenDoes.Flies, tired: 0 } && ways[k].Count == 0 && ground.Way(said.hens[k].At(clock), hides[k]) is { } way) Sends(k, clock, way, HenDoes.Flies, FlightPace);
    }

    public void PutsDown(double clock, System.Func<int, bool> whose)
    {
        for (int k = 0; k < said.hens.Length; k++)
        {
            ref var h = ref said.hens[k];
            if (h.does != HenDoes.Held || !whose(h.who)) continue;
            h.from = h.to = ground.Nearest(h.from);
            Rests(k, clock, HenDoes.Sits, h.faces);
            (h.who, h.minds) = (-1, 0f);
        }
    }

    public void NowIs(int was, int now)
    {
        for (int k = 0; k < said.hens.Length; k++)
            if (said.hens[k].does == HenDoes.Held && said.hens[k].who == was) said.hens[k].who = now;
    }

    public static Vector2 Toward(float turn) => new(Mathf.Sin(turn), Mathf.Cos(turn));

    static float TurnOf(Vector2 way) => Mathf.Atan2(way.x, way.y);

    public bool Going => said.evening is HensEvening.Creaks or HensEvening.Out;

    public bool Step(double clock, int day, float hour, bool fair, double daybreak, IReadOnlyList<HenCrew> crew, IReadOnlyList<HenLight> lights)
    {
        switch (said.evening)
        {
            case HensEvening.Not:
            case HensEvening.Over when said.brought == 0 && said.day != day:
                return Begins(clock, day, hour, fair, daybreak, crew);
            case HensEvening.Creaks:
                return clock - said.since >= CreaksFor && Breaks(clock);
            case HensEvening.Out:
                break;
            case HensEvening.In when clock >= said.until:
                said.evening = HensEvening.Over;
                return true;
            default:
                return false;
        }
        bool told = false;
        for (int k = 0; k < said.hens.Length; k++) told |= One(k, clock, crew, lights);
        told |= CallsTheRest(clock, crew);
        if (System.Array.Exists(said.hens, h => h.Out)) return told;
        said.evening = clock >= said.until ? HensEvening.Over : HensEvening.In;
        return true;
    }

    bool Begins(double clock, int day, float hour, bool fair, double daybreak, IReadOnlyList<HenCrew> crew)
    {
        bool near = false;
        foreach (var c in crew) near |= c.able && (c.at - foot).magnitude < HearsWithin;
        nearFor = near && fair && hour >= From && hour <= Latest ? nearFor + Tick : 0f;
        if (nearFor < NearFor) return false;
        nearFor = 0f;
        said = new HensOutSaid { evening = HensEvening.Creaks, day = day, since = clock, until = daybreak };
        for (int k = 0; k < said.hens.Length; k++) said.hens[k] = new HenSaid { does = HenDoes.Roosts, since = clock, from = perches[k], to = perches[k], who = -1 };
        return true;
    }

    bool Breaks(double clock)
    {
        said.evening = HensEvening.Out;
        for (int k = 0; k < said.hens.Length; k++) Sends(k, clock, ground.Way(foot, hides[k]), HenDoes.Flies, FlightPace);
        return true;
    }

    void Sends(int k, double clock, List<Vector2> way, HenDoes does, float pace)
    {
        ways[k].Clear();
        if (way != null)
            for (int i = 1; i < way.Count; i++) ways[k].Enqueue(way[i]);
        ref var h = ref said.hens[k];
        h.does = does;
        h.pace = pace;
        h.who = -1;
        h.minds = 0f;
        litFor[k] = 0f;
        Next(k, clock, h.At(clock));
    }

    void Next(int k, double clock, Vector2 from)
    {
        ref var h = ref said.hens[k];
        float went = h.Went(clock), facing = h.Facing(clock);
        var to = ways[k].Count > 0 ? ways[k].Dequeue() : from;
        (h.went, h.from, h.to, h.since, h.facedAt) = (went, from, to, clock, facing);
        if ((to - from).sqrMagnitude > 1e-4f) h.faces = TurnOf(to - from);
    }

    void Rests(int k, double clock, HenDoes does, float faces)
    {
        ref var h = ref said.hens[k];
        float facing = h.Facing(clock), went = h.Went(clock);
        h.from = h.to = h.At(clock);
        (h.does, h.since, h.facedAt, h.faces, h.pace, h.went) = (does, clock, facing, faces, 0f, went);
    }

    bool One(int k, double clock, IReadOnlyList<HenCrew> crew, IReadOnlyList<HenLight> lights)
    {
        ref var h = ref said.hens[k];
        switch (h.does)
        {
            case HenDoes.Roosts:
                return false;
            case HenDoes.Held:
                return InTheArms(k, clock, crew, lights);
            case HenDoes.Flies or HenDoes.Comes:
                if (!h.Arrived(clock)) return false;
                if (ways[k].Count > 0) Next(k, clock, h.to);
                else if (h.does == HenDoes.Flies) Rests(k, clock, HenDoes.Sits, h.faces);
                else if ((h.to - foot).magnitude > OnTheSpot && ground.Way(h.to, foot) is { } on) Sends(k, clock, on, HenDoes.Comes, HomePace);
                else Roosts(k, clock);
                return true;
        }
        var at = h.from;
        if (LightOn(at, lights) is { } light)
        {
            litFor[k] += Tick;
            if (h.does != HenDoes.Stares || Mathf.Abs(Mathf.DeltaAngle(h.faces * Mathf.Rad2Deg, TurnOf(light.at - at) * Mathf.Rad2Deg)) > 12f)
            {
                Rests(k, clock, HenDoes.Stares, TurnOf(light.at - at));
                return true;
            }
            if (litFor[k] > Dazzled && light.pace > LampStill) return Startles(k, clock, light.at);
            foreach (var c in crew)
            {
                var to = c.at - at;
                float off = to.magnitude;
                bool front = Vector2.Angle(Toward(h.Facing(clock)), to) < FrontHalf;
                if (off < TooNear && front || off < RunHeard && c.pace > Runs) return Startles(k, clock, c.at);
            }
            return false;
        }
        litFor[k] = 0f;
        foreach (var c in crew)
            if ((c.at - at).magnitude < (c.pace < Creeping ? CreptTo : c.pace > Runs ? RunHeard : InTheDark)) return Startles(k, clock, c.at);
        if (h.does != HenDoes.Stares) return false;
        Rests(k, clock, HenDoes.Sits, h.faces);
        return true;
    }

    HenLight? LightOn(Vector2 at, IReadOnlyList<HenLight> lights)
    {
        HenLight? best = (fire.at - at).magnitude < fire.reach ? fire : null;
        float least = best != null ? (fire.at - at).magnitude : float.MaxValue;
        foreach (var l in lights)
            if ((l.at - at).magnitude is var d && d < l.reach && d < least) (best, least) = (l, d);
        return best;
    }

    bool InTheArms(int k, double clock, IReadOnlyList<HenCrew> crew, IReadOnlyList<HenLight> lights)
    {
        ref var h = ref said.hens[k];
        int by = -1;
        for (int i = 0; i < crew.Count; i++)
            if (crew[i].who == h.who) by = i;
        if (by < 0) return Startles(k, clock, h.from + Vector2.up, false);
        h.from = h.to = crew[by].at;
        bool lit = false;
        foreach (var l in lights) lit |= l.loose && (l.at - h.from).magnitude < MindsWithin;
        float was = h.minds;
        h.minds = Mathf.Clamp(h.minds + (lit ? Tick : -Tick * 0.5f), 0f, OutOfHand);
        if (h.minds >= OutOfHand) return Startles(k, clock, h.from - Toward(h.faces));
        return (was > 0.3f) != (h.minds > 0.3f);
    }

    bool Startles(int k, double clock, Vector2 by, bool tires = true)
    {
        ref var h = ref said.hens[k];
        var at = h.At(clock);
        if (Away(at, TurnOf(at - by), Mathf.Max(ShortFlight, Flight - Tires * h.tired)) is { } to)
        {
            h.from = h.to = at;
            if (tires) h.tired++;
            Sends(k, clock, new List<Vector2> { at, to }, HenDoes.Flies, FlightPace);
            return true;
        }
        if (h.does != HenDoes.Held) return false;
        h.from = h.to = ground.Nearest(at);
        Rests(k, clock, HenDoes.Sits, h.faces);
        h.who = -1;
        return true;
    }

    Vector2? Away(Vector2 at, float away, float far)
    {
        for (float reach = far; reach > 1f; reach *= 0.7f)
            for (int k = 0; k < 14; k++)
            {
                var to = at + Toward(away + k / 2 * (k % 2 * 2 - 1) * 22f * Mathf.Deg2Rad) * reach;
                if (open(to) && ground.Clear(at, to)) return to;
            }
        return null;
    }

    void Roosts(int k, double clock)
    {
        ref var h = ref said.hens[k];
        h = new HenSaid { does = HenDoes.Roosts, since = clock, from = h.At(clock), to = perches[k], pace = 1.2f, who = -1, tired = h.tired };
    }

    bool CallsTheRest(double clock, IReadOnlyList<HenCrew> crew)
    {
        int home = 0, together = 0;
        foreach (var h in said.hens) home += h.Out ? 0 : 1;
        foreach (var c in crew) together += (c.at - foot).magnitude < Together ? 1 : 0;
        if (clock < said.until && home < (together > 1 ? said.hens.Length : said.hens.Length - 1)) return false;
        bool told = false;
        for (int k = 0; k < said.hens.Length; k++)
        {
            if (said.hens[k].does is HenDoes.Roosts or HenDoes.Comes or HenDoes.Held) continue;
            Sends(k, clock, ground.Way(said.hens[k].At(clock), foot), HenDoes.Comes, HomePace);
            told = true;
        }
        return told;
    }

    public bool Takes(int k, int who, Vector2 at, double clock)
    {
        if (said.evening != HensEvening.Out || k < 0 || k >= said.hens.Length) return false;
        ref var h = ref said.hens[k];
        if (h.does is HenDoes.Roosts or HenDoes.Held or HenDoes.Flies || (h.At(clock) - at).magnitude > Reached) return false;
        ways[k].Clear();
        (h.went, h.from, h.to, h.does, h.since, h.who, h.minds, h.pace) = (h.Went(clock), at, at, HenDoes.Held, clock, who, 0f, 0f);
        return true;
    }

    public bool LetsGo(int k, int who, Vector2 at, double clock)
    {
        if (k < 0 || k >= said.hens.Length || said.hens[k].does != HenDoes.Held || said.hens[k].who != who) return false;
        said.hens[k].from = said.hens[k].to = ground.Nearest(at);
        if ((at - foot).magnitude > Pole) return Startles(k, clock, at, false);
        said.brought++;
        Roosts(k, clock);
        return true;
    }
}
