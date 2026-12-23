// One roost and one hawk outside Unity: the game's own plan (Colony) for where each bird should be, and bodies that fly after it, today's flight copied from Birds.Fly (unity/Assets/Boat/Scripts/Life/Birds.cs) with the hawk's chase and its catch. The roost flies one of four ways: as today, each bird on its own ring; the same rings all turned one way; steered by its nearest seven (FlockTrial); or on the one lap of the game's -alarm-flock (AlarmFlock).
using System;
using UnityEngine;

public enum Steered
{
    Today,
    OneWayRound,
    NearestSeven,
    OneLap,
}

public sealed class Roost
{
    public const float Sea = 0f, HawkHour = 15f, AllHome = 18.35f, Taken = 90f, Eats = 30f;

    public readonly Colony terns, hawks;
    public readonly Steered steered;
    public readonly FlockRules rules;
    public readonly Vector3[] at, going;
    public readonly bool[] sits, up;
    public readonly float[] taken;
    public readonly BirdAt[] plan;
    public Vector3 hawkAt, hawkGoing;
    public float hawkEats, alarm, heldAt = float.NaN;
    public bool hawkScares = true, catches = true, everyOther, allHome = true;
    public int caught;
    readonly FlockTrial flock;
    ColonyNow shared;
    bool begun;

    public int Count => terns.count;

    public Roost(Colony terns, Steered steered, FlockRules rules = null)
    {
        this.terns = terns;
        hawks = terns.hunter;
        this.steered = steered;
        this.rules = rules;
        int n = terns.count;
        at = new Vector3[n];
        going = new Vector3[n];
        sits = new bool[n];
        up = new bool[n];
        taken = new float[n];
        plan = new BirdAt[n];
        if (steered == Steered.NearestSeven) flock = new FlockTrial(rules, n);
    }

    public static Colony Of(Colony home, int count) => new() { kind = home.kind, island = home.island, seed = home.seed, count = count, roost = home.roost, hunter = home.hunter, quarry = home.quarry };

    public void CopyFrom(Roost o)
    {
        Array.Copy(o.at, at, at.Length);
        Array.Copy(o.going, going, going.Length);
        Array.Copy(o.sits, sits, sits.Length);
        Array.Copy(o.up, up, up.Length);
        Array.Copy(o.taken, taken, taken.Length);
        hawkAt = o.hawkAt;
        hawkGoing = o.hawkGoing;
        hawkEats = o.hawkEats;
        begun = o.begun;
    }

    float Hour(double clock) => !float.IsNaN(heldAt) ? heldAt : allHome ? AllHome : Pace.Settings.HourAt(clock, 0f);

    float HawksHour(double clock) => !float.IsNaN(heldAt) ? heldAt : allHome ? HawkHour : Pace.Settings.HourAt(clock, 0f);

    public BirdAt HawkPlan(double clock) => hawks.At(0, HawksHour(clock), clock, 0f);

    public void Share(double clock)
    {
        shared = new ColonyNow { ground = terns.Ground(clock), alarm = hawks.Alarm(HawksHour(clock), clock, 0f) };
        if (steered == Steered.OneLap && shared.alarm > 0f) shared.lap = AlarmFlock.Lap(terns, HawksHour(clock), clock);
        alarm = shared.alarm;
    }

    public void Plan(double clock)
    {
        float hour = Hour(clock);
        for (int i = 0; i < Count; i++) plan[i] = PlanOf(i, hour, clock);
    }

    BirdAt PlanOf(int bird, float hour, double clock)
    {
        var p = terns.At(bird, hour, clock, 0f, shared);
        if (steered != Steered.OneWayRound || p.doing != BirdDoing.Alarmed || Seeded.Unit(terns.seed, bird + 1, 19) < 0.5f) return p;
        var calm = shared;
        calm.alarm = 0f;
        var was = terns.At(bird, hour, clock, 0f, calm);
        float wide = Mathf.Lerp(10f, 38f, Seeded.Unit(terns.seed, bird + 1, 16));
        float turn = (float)(clock * (terns.kind.speed * 1.2f / wide) % (Mathf.PI * 2.0)) + Seeded.Unit(terns.seed, bird + 1, 17) * Mathf.PI * 2f;
        var ring = new Vector3(terns.roost.x + Mathf.Cos(turn) * wide, terns.roost.y + Mathf.Lerp(8f, 30f, Seeded.Unit(terns.seed, bird + 1, 18)), terns.roost.z + Mathf.Sin(turn) * wide);
        p.at = Vector3.Lerp(was.at, ring, shared.alarm * FlockTrial.Near(was.at, terns.roost));
        return p;
    }

    public void Step(double clock, float dt)
    {
        Share(clock);
        Plan(clock);
        var hawk = HawkPlan(clock);
        if (!begun)
        {
            begun = true;
            for (int i = 0; i < Count; i++)
            {
                at[i] = plan[i].at;
                sits[i] = plan[i].perched;
            }
            hawkAt = hawk.at;
        }
        Steer(dt);
        Hawk(hawk, dt);
    }

    public void Steer(float dt)
    {
        if (steered == Steered.NearestSeven) flock.Gather(at, going, sits, taken);
        var chaser = hawkAt;
        for (int i = 0; i < Count; i++) Fly(i, chaser, dt);
    }

    void Fly(int i, Vector3 chaser, float dt)
    {
        if (taken[i] > 0f)
        {
            taken[i] -= dt;
            up[i] = false;
            if (taken[i] > 0f) return;
            at[i] = plan[i].at;
            going[i] = Vector3.zero;
            sits[i] = plan[i].perched;
            return;
        }
        var kind = terns.kind;
        var to = plan[i].at - at[i];
        if (plan[i].perched && to.sqrMagnitude < 2.5f)
        {
            sits[i] = true;
            up[i] = false;
            at[i] = plan[i].at;
            going[i] = Vector3.zero;
            return;
        }
        sits[i] = false;
        up[i] = true;
        bool alarmed = plan[i].doing == BirdDoing.Alarmed;
        float fastest = kind.speed * (alarmed ? 2.2f : 1.5f);
        var want = Vector3.ClampMagnitude(to * 0.9f, fastest);
        var push = (want - going[i]) * 2.4f;
        float apart = kind.apart;
        int near = everyOther ? Count : Colony.NeighbourCount(Count);
        for (int k = 0; k < near; k++)
        {
            int j = everyOther ? k : Colony.Neighbour(i, k, Count);
            if (j == i || taken[j] > 0f || sits[j]) continue;
            var d = at[i] - at[j];
            float sq = d.sqrMagnitude;
            if (sq < apart * apart && sq > 1e-4f) push += d * ((apart - Mathf.Sqrt(sq)) / Mathf.Sqrt(sq) * 5f);
        }
        if (hawkScares)
        {
            var d = at[i] - chaser;
            float sq = d.sqrMagnitude;
            if (sq < 40f * 40f && sq > 0.01f) push += d.normalized * (22f * (1f - Mathf.Sqrt(sq) / 40f)) + Vector3.down * 3f;
        }
        if (steered == Steered.NearestSeven && alarmed) push = flock.Push(i, push, plan[i].at, terns.roost, shared.alarm, chaser, hawkScares, kind);
        going[i] += push * dt;
        at[i] += going[i] * dt;
        if (at[i].y >= Sea + 0.8f) return;
        at[i].y = Sea + 0.8f;
        going[i].y = Mathf.Max(going[i].y, 0f);
    }

    void Hawk(BirdAt goalNow, float dt)
    {
        var kind = hawks.kind;
        var goal = goalNow.at;
        float fastest = kind.speed * 1.5f;
        if (hawkEats > 0f)
        {
            hawkEats -= dt;
            goal = hawks.At(0, 0f, 0.0, 0f).at;
            if ((goal - hawkAt).sqrMagnitude < 2.5f)
            {
                hawkAt = goal;
                hawkGoing = Vector3.zero;
                return;
            }
        }
        else if (goalNow.doing == BirdDoing.Stooping && hawkScares)
        {
            fastest = kind.speed * 2.6f;
            float best = 45f * 45f;
            int which = -1;
            for (int j = 0; j < Count; j++)
            {
                if (taken[j] > 0f || sits[j]) continue;
                float sq = (at[j] - hawkAt).sqrMagnitude;
                if (sq >= best) continue;
                best = sq;
                which = j;
            }
            if (which >= 0)
            {
                goal = at[which];
                if (best < 9f && catches)
                {
                    taken[which] = Taken;
                    hawkEats = Eats;
                    caught++;
                }
            }
        }
        var want = Vector3.ClampMagnitude((goal - hawkAt) * 0.9f, fastest);
        hawkGoing += (want - hawkGoing) * (2.4f * dt);
        hawkAt += hawkGoing * dt;
    }
}
