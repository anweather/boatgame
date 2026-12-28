using System;
using UnityEngine;

// The last few places one walked freely on, Apart from each other: a place counts once one has walked on from it that far, so that where one cannot get away is never among them. Where somebody held fast is set back (SetFree): the last one, and when that led into the same trap, the one before it; whoever has walked no farther yet, where they began to walk.
public sealed class FirmPlaces
{
    public const float Apart = 3f, SameTrap = 1f, Farthest = 40f, Walks = 0.6f, Carried = 2f;
    public const int Many = 6;

    readonly Vector3[] places = new Vector3[Many];
    Vector3 last, leaves;
    bool left, seen;

    public int Count { get; private set; }

    public Vector3 this[int i] => places[i];

    public void Forget()
    {
        Count = 0;
        Begins();
    }

    public void Begins() => left = seen = false;

    static float Flat(Vector3 by) => new Vector2(by.x, by.z).magnitude;

    public void Step(in HeldTries t)
    {
        var gone = t.at - last;
        bool from = seen && !t.apart && gone.magnitude < Carried;
        (last, seen) = (t.at, !t.apart);
        if (!from)
        {
            left = false;
            return;
        }
        if (!t.rests || HeldFast.Share(gone, t.wished) < Walks) return;
        if (left && Flat(t.at - leaves) < Apart) return;
        if (left) Keep(leaves);
        (leaves, left) = (t.at, true);
    }

    void Keep(Vector3 place)
    {
        for (int i = 0; i < Count; i++)
            if ((places[i] - place).magnitude < Apart * 0.5f)
            {
                Array.Copy(places, i + 1, places, i, --Count - i);
                break;
            }
        if (Count == Many) Array.Copy(places, 1, places, 0, --Count);
        places[Count++] = place;
    }

    public bool Takes(Vector3 held, Func<Vector3, bool> stands, out Vector3 to)
    {
        to = held;
        for (int i = Count - 1; i >= 0; i--)
        {
            var off = places[i] - held;
            if (Flat(off) > Farthest || off.magnitude < SameTrap || !stands(places[i])) continue;
            to = places[i];
            Count = Mathf.Max(1, i);
            return true;
        }
        if (!left || Flat(leaves - held) > Farthest || (leaves - held).magnitude < SameTrap || !stands(leaves)) return false;
        to = leaves;
        return true;
    }
}
