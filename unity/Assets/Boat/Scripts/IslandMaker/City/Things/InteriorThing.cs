using UnityEngine;

// One thing standing in a cottage's room: its kind, place, size, the place one uses it from, how it is turned, pushed back, tipped or open, and why it stands there.
public sealed class InteriorThing
{
    public ThingKind kind;
    public int room;
    public Vector2 at, size, use, world;
    public float facing, worldFacing, lift, high, pushed, tipped, open, sunk;
    public bool wall, on, blocks = true;
    public string why = "";

    public Vector2 Along => new(Mathf.Cos(facing * Mathf.Deg2Rad), -Mathf.Sin(facing * Mathf.Deg2Rad));

    public Vector2 Front => new(Mathf.Sin(facing * Mathf.Deg2Rad), Mathf.Cos(facing * Mathf.Deg2Rad));

    public Vector2[] Corners(float grow = 0f)
    {
        var a = Along * (size.x * 0.5f + grow);
        var f = Front * (size.y * 0.5f + grow);
        return new[] { at - a - f, at + a - f, at + a + f, at - a + f };
    }

    public float Past(Vector2 p)
    {
        var d = p - at;
        float x = Mathf.Max(Mathf.Abs(Vector2.Dot(d, Along)) - size.x * 0.5f, 0f);
        float y = Mathf.Max(Mathf.Abs(Vector2.Dot(d, Front)) - size.y * 0.5f, 0f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public bool Overlaps(InteriorThing o, float grow = 0f)
    {
        var a = Corners(grow);
        var b = o.Corners();
        foreach (var axis in new[] { Along, Front, o.Along, o.Front })
        {
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            foreach (var p in a) { float d = Vector2.Dot(p, axis); a0 = Mathf.Min(a0, d); a1 = Mathf.Max(a1, d); }
            foreach (var p in b) { float d = Vector2.Dot(p, axis); b0 = Mathf.Min(b0, d); b1 = Mathf.Max(b1, d); }
            if (a1 <= b0 + 1e-4f || b1 <= a0 + 1e-4f) return false;
        }
        return true;
    }

    public override string ToString() => $"{kind} at {at.x:0.00},{at.y:0.00} facing {facing:0}{(pushed > 0f ? $", pushed {pushed:0.00}" : "")}{(tipped > 0f ? $", tipped {tipped:0}" : "")}{(open > 0f ? $", open {open:0.0}" : "")}{(why.Length > 0 ? $" ({why})" : "")}";
}
