using UnityEngine;

// A wing of sailcloth in two hands on foot (brief 412), plain: which wing one reaches (looked at, near enough), what both hands closing together ask for (take it, hang it back, lay it down), when whoever walks off with one has leapt (nothing under their feet for a few metres), where it is still folded, for want of room, and how it opens. The hands and the ground are asked of the sailor.
public sealed class WingCarry
{
    public const float TakesWithin = 2.4f, LooksWithin = 42f, RoomUnder = 3f, OpensIn = 1.1f, Folded = 0.07f;

    public float Open { get; private set; }

    public static bool BothClose(bool left, bool right, bool leftNow, bool rightNow) => left && right && (leftNow || rightNow);

    public static bool Reaches(Vector3 eyes, Vector3 look, Vector3 to)
    {
        var way = to - eyes;
        return way.magnitude < TakesWithin && Vector3.Angle(way, look) < LooksWithin;
    }

    public static WingHeld.Deed? Asks(bool both, bool carries, int reached, bool atTheRack) => !both ? null : carries ? atTheRack ? WingHeld.Deed.PutBack : WingHeld.Deed.LayDown : reached >= 0 ? WingHeld.Deed.Take : null;

    public static bool Leaps(bool carries, bool aboard, bool swims, float under) => carries && !aboard && !swims && under > RoomUnder;

    public void Goes(float dt, bool room) => Open = Mathf.MoveTowards(Open, room ? 1f : 0f, dt / OpensIn);

    public void Shuts() => Open = 0f;

    public float Wide => Mathf.Lerp(Folded, 1f, ClothWing.Smooth(0f, 1f, Open));
}
