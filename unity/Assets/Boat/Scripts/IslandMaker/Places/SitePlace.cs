using System;
using System.Collections.Generic;
using UnityEngine;

// One place on an island worth going to, built (#1557, D28): its recipe in the building kit whole and plain with its block (D53), in a square frame Side metres a side whose middle stands on the site (x across, z back from its front, y up from its level ground); the solid boxes a body meets, floors and stairs' ramps among them; its rooms by name and its stairs; the parts of it that turn; the ground it wants under it (PlacePad); and where an eye stands to look about inside. Plain data: the island maker knows nothing of the game that draws it.
public readonly struct PlaceSolid
{
    public readonly Vector3 at, size;
    public readonly Quaternion turn;

    public PlaceSolid(Vector3 at, Vector3 size, Quaternion turn)
    {
        this.at = at;
        this.size = size;
        this.turn = turn;
    }

    public bool Upright(float x, float z, out float lo, out float hi)
    {
        var back = Quaternion.Inverse(turn);
        var from = back * new Vector3(x - at.x, -at.y, z - at.z);
        var way = back * Vector3.up;
        lo = float.MinValue;
        hi = float.MaxValue;
        for (int k = 0; k < 3; k++)
        {
            float half = size[k] * 0.5f + 1e-4f;
            if (Mathf.Abs(way[k]) < 1e-6f)
            {
                if (Mathf.Abs(from[k]) > half) return false;
                continue;
            }
            float a = (-half - from[k]) / way[k], b = (half - from[k]) / way[k];
            lo = Mathf.Max(lo, Mathf.Min(a, b));
            hi = Mathf.Min(hi, Mathf.Max(a, b));
        }
        return lo <= hi;
    }

    public float Reach => size.magnitude * 0.5f;
}

public readonly struct PlaceRoom
{
    public readonly string name;
    public readonly KitRoom room;

    public PlaceRoom(string name, KitRoom room)
    {
        this.name = name;
        this.room = room;
    }
}

public readonly struct PlaceStair
{
    public readonly Vector3 foot, head;
    public readonly float wide;

    public PlaceStair(Vector3 foot, Vector3 head, float wide)
    {
        this.foot = foot;
        this.head = head;
        this.wide = wide;
    }
}

public readonly struct PlacePad
{
    public readonly Vector2 middle, half;
    public readonly float blend;
    public readonly bool cutOnly;

    public PlacePad(Vector2 middle, Vector2 half, float blend, bool cutOnly = false)
    {
        this.middle = middle;
        this.half = half;
        this.blend = blend;
        this.cutOnly = cutOnly;
    }

    public float Holds(Vector2 p)
    {
        float dx = Mathf.Max(0f, Mathf.Abs(p.x - middle.x) - half.x), dz = Mathf.Max(0f, Mathf.Abs(p.y - middle.y) - half.y);
        float u = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dz * dz) / blend);
        return u * u * (3f - 2f * u);
    }
}

public sealed class PlaceMoving
{
    public readonly string name;
    public readonly KitRecipe whole, plain;
    public readonly Vector3 pivot, axis;
    public readonly PlaceMoving on;

    public PlaceMoving(string name, KitRecipe whole, KitRecipe plain, Vector3 pivot, Vector3 axis, PlaceMoving on)
    {
        this.name = name;
        this.whole = whole;
        this.plain = plain;
        this.pivot = pivot;
        this.axis = axis;
        this.on = on;
    }

    public void Placed(float turned, Func<PlaceMoving, float> turnOf, out Vector3 at, out Quaternion turn)
    {
        var own = Quaternion.AngleAxis(turned, axis);
        if (on == null)
        {
            at = pivot;
            turn = own;
            return;
        }
        on.Placed(turnOf(on), turnOf, out var under, out var by);
        at = under + by * pivot;
        turn = by * own;
    }
}

public sealed class SitePlace
{
    public readonly SiteType type;
    public readonly float side;
    public KitRecipe whole, plain;
    public readonly List<PlaceSolid> solids = new();
    public readonly List<PlaceRoom> rooms = new();
    public readonly List<PlaceStair> stairs = new();
    public readonly List<PlaceMoving> moving = new();
    public readonly List<PlacePad> pads = new();
    public readonly List<Vector2> trodden = new();
    public Vector3 door, insideEye, insideAt, beyondEye, beyondAt, sightFrom;
    public float poleUp;

    public SitePlace(SiteType type)
    {
        this.type = type;
        side = type.radius * 2f;
    }

    public Vector3 Middle => new Vector3(side * 0.5f, 0f, side * 0.5f);

    public float Ground(Vector2 fromMiddle, float natural)
    {
        foreach (var pad in pads)
            if (!pad.cutOnly || natural > 0f) natural = Mathf.Lerp(natural, 0f, pad.Holds(fromMiddle));
        return natural;
    }

    public float Shaped(Vector2 fromMiddle)
    {
        float most = 0f;
        foreach (var pad in pads) most = Mathf.Max(most, pad.Holds(fromMiddle));
        return most;
    }

    public int WholeTriangles => Drawn(false).Triangles;

    public int PlainTriangles => Drawn(true).Triangles;

    public int BlockTriangles
    {
        get
        {
            var m = new KitMesh { plainBones = true };
            m.AddBlock(whole, Vector3.zero, Quaternion.identity);
            return m.Triangles;
        }
    }

    public KitMesh Drawn(bool plainly, Func<PlaceMoving, float> turnOf = null)
    {
        turnOf ??= _ => 0f;
        var m = new KitMesh { leavesWithin = plainly };
        m.Add(plainly ? plain : whole, Vector3.zero, Quaternion.identity);
        foreach (var part in moving)
        {
            part.Placed(turnOf(part), turnOf, out var at, out var turn);
            m.Add(plainly ? part.plain : part.whole, at, turn);
        }
        return m;
    }

    public float FarthestFromMiddle()
    {
        float most = 0f;
        void Take(KitRecipe r, Vector3 at, float extra)
        {
            foreach (var s in r.All)
                foreach (var p in s.Points())
                    most = Mathf.Max(most, extra < 0f ? new Vector2(at.x + p.x - Middle.x, at.z + p.z - Middle.z).magnitude : extra);
        }
        Take(whole, Vector3.zero, -1f);
        Take(plain, Vector3.zero, -1f);
        foreach (var part in moving)
            for (int k = 0; k < 24; k++)
            {
                part.Placed(k * 15f, _ => 0f, out var at, out var turn);
                foreach (var s in part.whole.All)
                    foreach (var p in s.Points())
                    {
                        var q = at + turn * p - Middle;
                        most = Mathf.Max(most, new Vector2(q.x, q.z).magnitude);
                    }
            }
        return most;
    }
}
