// A thing two players may both have their hands on (-between-two), as plain numbers: what kind it is, who has it by which end and in which hand, or where it lies, floats or flies. A short thing has one end, a long one two, and each end counts the times it changed hands (turn): an ask names the count it saw, so whoever comes second asks for a thing that is no longer there. A flight is kept as where and when it began, so every machine draws the same one from its own clock.
using UnityEngine;

public sealed class SharedKind
{
    public const float LongFrom = 2f;

    public float length, reach = 1.75f, lies = 0.1f, alone = 1f, together = 1f, fresh;
    public bool twoHands, floats, thrown = true;

    public int Ends => length >= LongFrom ? 2 : 1;
}

public struct ThingGrip
{
    public const int Nobody = -1, Left = 0, Right = 1, Both = 2;

    public int who, hand, turn;
    public double since;

    public readonly bool Held => who != Nobody;

    public readonly bool Uses(int which) => hand == Both || which == Both || hand == which;
}

public sealed class SharedThing
{
    public const float Gravity = 9.81f;

    public int id;
    public SharedKind kind;
    public readonly ThingGrip[] grips = { new() { who = ThingGrip.Nobody }, new() { who = ThingGrip.Nobody } };
    public Vector3 a, b, homeA, homeB, fromA, fromB, going;
    public double left = double.NegativeInfinity, landed = double.NegativeInfinity, sank = double.PositiveInfinity, marched;
    public bool flies, afloat, stays, homeStays;
    public float mark;

    public bool Held => grips[0].Held || grips[1].Held;

    public bool ByTwo => grips[0].Held && grips[1].Held;

    public bool Sunk => !double.IsPositiveInfinity(sank);

    public Vector3 Middle => (a + b) * 0.5f;

    public int EndOf(int who) => grips[0].who == who ? 0 : grips[1].who == who ? 1 : -1;

    public Vector3 End(int end) => end == 0 ? a : b;

    Vector3 Flown(int end, double at)
    {
        float t = Mathf.Max(0f, (float)(at - left));
        return (end == 0 ? fromA : fromB) + going * t + Vector3.down * (0.5f * Gravity * t * t);
    }

    public Vector3 EndAt(int end, double at) => !Held && at >= left && at < landed ? Flown(end, at) : End(end);

    public Vector3 Going(double at) => flies ? going + Vector3.down * (Gravity * Mathf.Max(0f, (float)(at - left))) : Vector3.zero;

    public void Flies(Vector3 atA, Vector3 atB, Vector3 with, double now)
    {
        (a, b, fromA, fromB, going) = (atA, atB, atA, atB, with);
        (left, marched, landed, sank) = (now, now, double.PositiveInfinity, double.PositiveInfinity);
        (flies, afloat) = (true, false);
    }

    public void Rests()
    {
        (flies, afloat, sank) = (false, false, double.PositiveInfinity);
        (left, landed) = (double.NegativeInfinity, double.NegativeInfinity);
    }

    public void GoesHome()
    {
        Rests();
        (a, b, mark, stays) = (homeA, homeB, kind.fresh, homeStays);
        for (int i = 0; i < 2; i++) (grips[i].who, grips[i].turn) = (ThingGrip.Nobody, grips[i].turn + 1);
    }

    public void As(SharedThing o)
    {
        for (int i = 0; i < 2; i++) grips[i] = o.grips[i];
        (a, b, fromA, fromB, going) = (o.a, o.b, o.fromA, o.fromB, o.going);
        (left, landed, sank, marched) = (o.left, o.landed, o.sank, o.marched);
        (flies, afloat, stays, mark) = (o.flies, o.afloat, o.stays, o.mark);
    }
}
