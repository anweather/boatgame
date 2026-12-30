using System.Collections.Generic;
using UnityEngine;

// A room of the castle town one walks into (#1824): where it lies, from where one may look into it (past that nothing in it is drawn), and what lights it: its windows and its flames, those that burn all day and those that are lit at dusk.
public struct CastlePane
{
    public Vector3 at, across, along;
}

public struct CastleFlame
{
    public Vector3 at;
    public float strong;
    public bool allDay;
}

public sealed class CastleRoom
{
    public string name;
    public byte number;
    public Vector3 low, high, seenLow, seenHigh;
    public CastleMason.Frame frame;
    public Vector3 size;
    public bool laid = true;
    public CastleRoom beside;
    public readonly List<CastlePane> panes = new();
    public readonly List<(Vector3 within, Vector3 beyond)> doors = new();
    public readonly List<CastleFlame> flames = new();

    public static bool Between(Vector3 p, Vector3 low, Vector3 high, float more = 0f) => p.x >= low.x - more && p.y >= low.y - more && p.z >= low.z - more && p.x <= high.x + more && p.y <= high.y + more && p.z <= high.z + more;

    public bool Seen(Vector3 eye) => Between(eye, seenLow, seenHigh);

    public Vector3 Own(Vector3 p)
    {
        float x = p.x - frame.origin.x, z = p.z - frame.origin.z;
        return new Vector3(x * frame.across.x + z * frame.across.y, p.y - frame.origin.y, x * frame.ahead.x + z * frame.ahead.y);
    }

    public bool Holds(Vector3 p, float more = 0f) => Between(Own(p), Vector3.zero, size, more);

    public void Seen(float beyond, float under, float over)
    {
        seenLow = new Vector3(low.x - beyond, low.y - under, low.z - beyond);
        seenHigh = new Vector3(high.x + beyond, high.y + over, high.z + beyond);
    }

    public bool Lights(in CastleFace f)
    {
        if (f.stuff is CastleStuff.Lamp or CastleStuff.Glass || (f.seen & (CastleSeen.Near | CastleSeen.Room)) == 0) return false;
        if (f.room != 0 && f.room != number && (beside == null || f.room != beside.number)) return false;
        Vector3 mid = (f.a + f.c) * 0.5f;
        if (!Between(mid, low, high, 1.6f) && (beside == null || !Between(mid, beside.low, beside.high, 1.6f))) return false;
        return Vector3.Cross(f.c - f.a, f.d - f.b).sqrMagnitude > (f.room == 0 ? 0f : 0.012f);
    }

    public static CastleRoom At(CastleMason m, string name, Vector3 size)
    {
        var room = new CastleRoom { name = name, frame = m.Held, size = size };
        Vector3 a = m.At(Vector3.zero), b = m.At(size.x, 0f, size.z), c = m.At(size.x, 0f, 0f), d = m.At(0f, 0f, size.z);
        room.low = Vector3.Min(Vector3.Min(a, b), Vector3.Min(c, d));
        room.high = Vector3.Max(Vector3.Max(a, b), Vector3.Max(c, d)) + Vector3.up * size.y;
        return room;
    }
}
