using System.Collections.Generic;
using UnityEngine;

// A building's rooms where it stands in a town laid light: the skins of what is within, and the dark that stands in its doorways and open windows in their place; the rooms are drawn only to an eye inside the walls or before a door and near it, so from the street a home costs its outside and a few dark faces.
public sealed class KitHome
{
    public const float DoorSeen = 10f, Beside = 1f;
    public readonly List<KitMesh.Skin> rooms = new(), shut = new();
    public readonly List<(Vector3 at, Vector3 front)> doors = new();
    readonly Vector3 corner, size;
    readonly Quaternion turn;

    public KitHome(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        this.corner = corner;
        this.turn = turn;
        size = new Vector3(r.frontage, 0f, r.depth);
        foreach (var t in r.thresholds)
        {
            float x = (t.lo.x + t.hi.x) * 0.5f;
            doors.Add((corner + turn * new Vector3(mirrored ? r.frontage - x : x, t.lo.y, t.Face), turn * (t.Face <= (t.lo.z + t.hi.z) * 0.5f ? Vector3.back : Vector3.forward)));
        }
    }

    public Vector3 Middle => corner + turn * (size * 0.5f);

    public float Round => size.magnitude * 0.5f;

    public bool Within(Vector3 eye, float about = 0f)
    {
        var p = Quaternion.Inverse(turn) * (eye - corner);
        float beside = Beside + about;
        return p.x > -beside && p.z > -beside && p.x < size.x + beside && p.z < size.z + beside;
    }

    public bool Drawn(Vector3 eye, float drawnIn = 1f, float about = 0f)
    {
        if (Within(eye, about)) return true;
        foreach (var (at, front) in doors)
        {
            var to = new Vector3(eye.x - at.x, 0f, eye.z - at.z);
            if (to.magnitude < DoorSeen * drawnIn + about && Vector3.Dot(to, front) > -about) return true;
        }
        return false;
    }

    public int Triangles(bool drawn)
    {
        int n = 0;
        foreach (var k in drawn ? rooms : shut) n += k.Triangles;
        return n;
    }
}
