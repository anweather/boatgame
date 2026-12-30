using System.Collections.Generic;
using UnityEngine;

// A baited hand line let down from a still boat (G03, no chance, D2): its lead stops at the depth asked or on the bed, felt (Touched); where it hangs inside a feeding shoal at the depth that shoal swims, the fish take it after a wait fixed by the seed, the shoal and the 5 s of the world's clock the bait came among them; the take is a knock on the line, and a haul within StrikeWithin sets the hook (a fight), else the bait is stolen. Out of the feed, or at the wrong depth, nothing takes it. The trailed line of B293 is the other way to fish, a chance moment. Plain C#, built in the core.
public sealed class HandLine : IRemembersTime
{
    public const float StrikeWithin = 1.5f, DepthBand = 2.5f, OffTheBed = 0.3f;
    public const double Tick = 5.0;

    public Vector2 At { get; private set; }
    public float Depth { get; private set; }
    public bool Down { get; private set; }
    public bool Baited { get; private set; } = true;
    public bool Touched { get; private set; }
    public bool Knocking { get; private set; }
    public double KnockAt { get; private set; }

    LineShoal among;
    double takeAt = double.NaN;
    readonly List<LineShoal> near = new();

    public HandLine() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now) => Calm();

    public void Drop(FishingGrounds grounds, Vector2 at, float depth)
    {
        float bed = grounds.Depth(at);
        At = at;
        Touched = depth >= bed - OffTheBed;
        Depth = Mathf.Max(0.3f, Mathf.Min(depth, bed - OffTheBed));
        Down = true;
        Calm();
    }

    public void Up()
    {
        Down = false;
        Calm();
    }

    public void Bait()
    {
        Baited = true;
        Calm();
    }

    void Calm()
    {
        among = null;
        takeAt = double.NaN;
        Knocking = false;
    }

    public static double WaitFor(LineShoal s, long tick) => s.kind.ways.wait * (0.5 + Seeded.Unit(s.seed, s.id ^ 0x5BD1E995, unchecked((int)tick)));

    public LineShoal Taking(FishingGrounds grounds, float hour, int day)
    {
        grounds.Near(At, 0f, near);
        LineShoal best = null;
        float bestD = float.MaxValue;
        foreach (var s in near)
        {
            if (!s.Holds(At) || !s.Feeding(hour, day) || Mathf.Abs(s.SwimsAt(hour, day) - Depth) > DepthBand) continue;
            float d = (s.at - At).magnitude;
            if (d < bestD) { bestD = d; best = s; }
        }
        return best;
    }

    public FishFight Step(FishingGrounds grounds, double now, float hour, int day, LineHand hand)
    {
        if (!Down || !Baited) return null;
        if (Knocking)
        {
            if (now - KnockAt > StrikeWithin)
            {
                Baited = false;
                Calm();
                return null;
            }
            if (hand != LineHand.Haul) return null;
            var fish = HookedFish.From(among, (long)System.Math.Floor(KnockAt / Tick));
            var fight = new FishFight(fish, Depth + 2f);
            Baited = false;
            Down = false;
            Calm();
            return fight;
        }
        var s = Taking(grounds, hour, day);
        if (s == null)
        {
            Calm();
            return null;
        }
        if (s != among)
        {
            among = s;
            long tick = (long)System.Math.Floor(now / Tick);
            takeAt = tick * Tick + WaitFor(s, tick);
            if (takeAt < now) takeAt = now;
        }
        if (now >= takeAt)
        {
            Knocking = true;
            KnockAt = takeAt;
            return Step(grounds, now, hour, day, hand);
        }
        return null;
    }
}
