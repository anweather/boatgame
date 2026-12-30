// A thing two players may both have their hands on (-between-two), as plain numbers: what kind it is, who has it by which end and in which hand, or where it lies, floats or flies. A short thing has one end, a long one two, and each end counts the times it changed hands (turn): an ask names the count it saw, so whoever comes second asks for a thing that is no longer there. A flight is kept as where and when it began, so every machine draws the same one from its own clock. A thing of the world's (kind.rolls: every loose thing) has more: the world moves it whenever no hand has it and it does not fly, and says where it is, on what place and on which boat; its flight ends at the first thing it meets, and what it met is told once (ended).
using UnityEngine;

public sealed class SharedKind
{
    public const float LongFrom = 2f;

    public int number;
    public float length, reach = 1.75f, lying, lies = 0.1f, alone = 1f, together = 1f, fresh, fastest = 14f, slides, spins, slips, aim = 60f;
    public bool twoHands, floats, thrown = true, passes = true, rolls, bumps;
    public HandsAre keeps = HandsAre.Afoot;

    public float Reach(bool atRest) => atRest ? Mathf.Max(reach, lying) : reach;

    public int Ends => length >= LongFrom ? 2 : 1;
}

public enum HandsAre { Afoot, Swimming, Aboard, Helpless }

public enum ThingPlace { None = 0, Used = 1, Aboard = 3, Hung = 4, Stood = 5, Towed = 6 }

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
    public ThingPlace place;
    public int slot = -1, on, by = ThingGrip.Nobody, bumped = ThingGrip.Nobody;
    public Vector3 local, met;
    public Quaternion turn = Quaternion.identity;
    double ended = double.NegativeInfinity;

    public bool OfTheWorld => kind.rolls && !Held && !flies;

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

    public Quaternion TurnAt(double at)
    {
        if (!flies || kind.spins == 0f || going.x == 0f && going.z == 0f) return turn;
        var over = Vector3.Cross(Vector3.up, new Vector3(going.x, 0f, going.z)).normalized;
        return Quaternion.AngleAxis(kind.spins * Mathf.Max(0f, (float)(at - left)), over) * turn;
    }

    public bool Ends()
    {
        if (System.Math.Abs(ended - left) < 0.01) return false;
        ended = left;
        return true;
    }

    public Vector3 Going(double at) => flies ? going + Vector3.down * (Gravity * Mathf.Max(0f, (float)(at - left))) : Vector3.zero;

    public void Flies(Vector3 atA, Vector3 atB, Vector3 with, double now)
    {
        (a, b, fromA, fromB, going) = (atA, atB, atA, atB, with);
        (left, marched, landed, sank) = (now, now, double.PositiveInfinity, double.PositiveInfinity);
        (flies, afloat) = (true, false);
        OffItsPlace();
    }

    public void Rests()
    {
        (flies, afloat, sank) = (false, false, double.PositiveInfinity);
        (left, landed) = (double.NegativeInfinity, double.NegativeInfinity);
        OffItsPlace();
    }

    void OffItsPlace() => (place, slot, on, bumped) = (ThingPlace.None, -1, 0, ThingGrip.Nobody);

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
        (place, slot, on, by, local, turn) = (o.place, o.slot, o.on, o.by, o.local, o.turn);
    }
}
