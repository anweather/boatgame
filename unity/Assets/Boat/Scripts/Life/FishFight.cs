using System.Collections.Generic;
using UnityEngine;

// A fish on a line (G03, D24's harm on the body, never a bar): it rests and runs by a plan fixed by the seed when it took the hook, turning first (the line saws) before each run; the hand on the line hauls, holds or eases; the line's tension is the fish's pull and what the hand does against it, and past Breaks the line parts: hauled in a run it snatches, held in a big fresh fish's run it may. Each run and each pull tires the fish; eased while it rests the line goes slack, and a fresh fish slack too long throws the hook. Hauled to the side it is landed. The fight is seconds of play, stepped by the caller; a bite on a trailed line (B293, a chance moment) is a fish from the shoal under its float, or of the water's kinds by that moment's own draw. Plain C#, built in the core.
public enum LineHand { Hold, Haul, Ease }

public enum FightEnd { On, Landed, Parted, ThrewHook }

public enum FishDoing { Resting, Turning, Running }

public sealed class HookedFish
{
    public readonly LineFishKind kind;
    public readonly float kg;
    public readonly int seed, id;

    public HookedFish(LineFishKind kind, float kg, int seed, int id)
    {
        this.kind = kind;
        this.kg = kg;
        this.seed = seed;
        this.id = id;
    }

    public float RunPull => kind.ways.pull * Mathf.Pow(kg, 0.8f);

    public float Rest(int n) => 2.5f + 3.5f * Seeded.Unit(seed, id, 100 + 2 * n);

    public float Run(int n) => kind.ways.runFor * (0.6f + 0.8f * Seeded.Unit(seed, id, 101 + 2 * n));

    public static float KgOf(LineFishKind kind, float u) => kind.kgFrom + (kind.kgTo - kind.kgFrom) * Mathf.Pow(u, 1.5f);

    public static int IdOf(int shoal, long tick) => unchecked(shoal * 31 + (int)tick * 0x2C1B3C6D);

    public static HookedFish From(LineShoal shoal, long tick)
    {
        int id = IdOf(shoal.id, tick);
        return new HookedFish(shoal.kind, KgOf(shoal.kind, Seeded.Unit(shoal.seed, id, 7)), shoal.seed, id);
    }

    public static HookedFish FromBite(ChanceSettled bite, FishingGrounds grounds, Vector2 floatAt, List<LineShoal> scratch)
    {
        grounds.Near(floatAt, FishingLine.Reach, scratch);
        LineShoal nearest = null;
        float best = float.MaxValue;
        foreach (var s in scratch)
        {
            float d = (s.at - floatAt).magnitude;
            if (d < best) { best = d; nearest = s; }
        }
        if (nearest != null) return From(nearest, bite.tick);
        var kinds = LineFishKind.OnALine(grounds.water.Fish(floatAt));
        if (kinds.Count == 0) return null;
        var kind = kinds[bite.Which(kinds.Count)];
        int id = IdOf(unchecked((int)bite.moment.place), bite.tick);
        return new HookedFish(kind, KgOf(kind, Seeded.Unit(grounds.seed, id, 7)), grounds.seed, id);
    }
}

public sealed class FishFight
{
    public const float Breaks = 180f, LineLength = 60f, Landed = 1.5f;
    public const float HaulSpeed = 0.9f, HaulEffort = 30f, Snatch = 2f, HoldGive = 0.2f, EaseFeel = 0.3f;
    public const float RestShare = 0.2f, RunCost = 0.25f, RestCost = 0.3f, Recover = 0.03f;
    public const float WarnFor = 0.8f, SlackFor = 4f, ThrowsWhileFresh = 0.25f, SingsAt = 0.75f;

    public readonly HookedFish fish;
    public float LineOut { get; private set; }
    public float Tension { get; private set; }
    public float Fresh { get; private set; } = 1f;
    public float Time { get; private set; }
    public FishDoing Doing { get; private set; }
    public FightEnd End { get; private set; }
    public float Slack { get; private set; }

    int runs;
    float runAt, runEnds;

    public FishFight(HookedFish fish, float lineOut)
    {
        this.fish = fish;
        LineOut = Mathf.Min(lineOut, LineLength);
        runAt = WarnFor;
        runEnds = runAt + fish.Run(0);
        runs = 1;
    }

    public bool Sings => Tension > SingsAt * Breaks;

    public float Pull(bool running) => running ? fish.RunPull * (0.3f + 0.7f * Fresh) : fish.RunPull * RestShare * (0.5f + 0.5f * Fresh);

    public FightEnd Step(float dt, LineHand hand)
    {
        if (End != FightEnd.On) return End;
        Time += dt;
        while (Time >= runEnds)
        {
            runAt = runEnds + fish.Rest(runs);
            runEnds = runAt + fish.Run(runs);
            runs++;
        }
        bool running = Time >= runAt;
        Doing = running ? FishDoing.Running : Time >= runAt - WarnFor ? FishDoing.Turning : FishDoing.Resting;
        float pull = Pull(running), speed = running ? fish.kind.ways.runSpeed * (0.4f + 0.6f * Fresh) : 0f;
        float tension;
        bool slack = false;
        switch (hand)
        {
            case LineHand.Haul:
                if (running) tension = pull * Snatch + HaulEffort;
                else
                {
                    tension = pull + HaulEffort;
                    LineOut -= HaulSpeed * dt;
                }
                break;
            case LineHand.Ease:
                if (running)
                {
                    tension = pull * EaseFeel;
                    LineOut += speed * dt;
                }
                else
                {
                    tension = pull * EaseFeel * 0.5f;
                    slack = true;
                }
                break;
            default:
                tension = pull;
                if (running) LineOut += speed * HoldGive * dt;
                break;
        }
        if (LineOut >= LineLength)
        {
            LineOut = LineLength;
            if (running) tension = Mathf.Max(tension, pull);
            slack = false;
        }
        Tension = tension;
        if (tension > Breaks) return End = FightEnd.Parted;
        float load = tension / fish.RunPull;
        float drain = running ? RunCost + load : load * RestCost;
        Fresh = Mathf.Clamp01(Fresh - dt * drain / fish.kind.ways.stamina + (slack ? dt * Recover : 0f));
        Slack = slack ? Slack + dt : 0f;
        if (Slack > SlackFor && Fresh > ThrowsWhileFresh) return End = FightEnd.ThrewHook;
        if (LineOut <= Landed) return End = FightEnd.Landed;
        return FightEnd.On;
    }
}
