using System.Collections.Generic;
using UnityEngine;

// A cottage as the interior plan takes it, its footprint, walls, door, windows and chimney end, and what the plan hands back: its household, rooms, partition, things, the ways trodden to them and what found no place.
public sealed class InteriorCottage
{
    public string name, place;
    public Vector2 corner;
    public float turn, floor, wide, deep, thick, doorAt;
    public bool hearthLeft, chimney;
    public CottageTrade trade;
    public Standing standing;
    public int seed;
    public readonly List<(int side, KitOpening o)> openings = new();

    public Vector2 World(Vector2 local)
    {
        float r = turn * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
        return corner + new Vector2(local.x * c + local.y * s, -local.x * s + local.y * c);
    }

    public float InsideWide => wide - 2f * thick;

    public float InsideDeep => deep - 2f * thick;
}

public sealed class InteriorLayout
{
    public InteriorCottage cottage;
    public CottageHousehold household;
    public bool twoRooms;
    public int doorRoom;
    public float partitionFrom, partitionTo;
    public Vector2 gap;
    public readonly List<(Vector2 lo, Vector2 hi)> rooms = new();
    public readonly List<InteriorThing> things = new();
    public readonly List<Vector2[]> trodden = new();
    public readonly List<(Vector2 at, float reach)> worn = new();
    public readonly List<string> missing = new();
    public readonly List<(int wall, float from, float to, float sill, float top)> windows = new();
    public (float from, float to) door;

    public int Count(ThingKind k) => things.FindAll(t => t.kind == k).Count;

    public int Seats => Count(ThingKind.Stool) + Count(ThingKind.Chair) + 2 * Count(ThingKind.Bench);
}
