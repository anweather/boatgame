using System.Collections.Generic;
using UnityEngine;

// What is done on a place's ground (-trodden-ground): each well, fire, door, rack and landing as a mark, the ways feet took and the feet of the walls, handed to TroddenMap (the small map the ground's shader reads) and TroddenBits (what lies loose). Nothing here names a place, and nothing is rolled.
public enum TroddenWork { Door, Step, Well, Fire, Tar, Chop, Straw, Peat, Fish, Kelp, Net, Loom, Wash, Landing, Boat, Pen, Fowl, Stall, Bench, Swing, Petals, Spill, Shells, Drips, Strewn, Puddle }

public readonly struct TroddenMark
{
    public readonly TroddenWork work;
    public readonly Vector2 at, along, half;
    public readonly int seed;

    public TroddenMark(TroddenWork work, Vector2 at, Vector2 along, Vector2 half, int seed)
    {
        this.work = work;
        this.at = at;
        this.along = along.sqrMagnitude > 1e-6f ? along.normalized : new Vector2(0f, 1f);
        this.half = half;
        this.seed = seed;
    }

    public Vector2 Across => new(along.y, -along.x);

    public Vector2 Local(Vector2 p) => new(Vector2.Dot(p - at, Across), Vector2.Dot(p - at, along));

    public Vector2 World(Vector2 local) => at + Across * local.x + along * local.y;

    public float Outside(Vector2 local)
    {
        float x = Mathf.Abs(local.x) - half.x, y = Mathf.Abs(local.y) - half.y;
        return new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f)).magnitude + Mathf.Min(Mathf.Max(x, y), 0f);
    }
}

public readonly struct TroddenWay
{
    public readonly Vector2[] line;
    public readonly float half, wear;
    public readonly bool barrow, street;
    public readonly float least;

    public TroddenWay(Vector2[] line, float half, float wear = 1f, bool barrow = false, bool street = false, float least = 1f)
    {
        this.least = least;
        this.street = street;
        this.line = line;
        this.half = half;
        this.wear = wear;
        this.barrow = barrow;
    }
}

public readonly struct TroddenWall
{
    public readonly Vector2 from, to, outward;
    public readonly bool house;

    public TroddenWall(Vector2 from, Vector2 to, Vector2 outward, bool house)
    {
        this.from = from;
        this.to = to;
        this.outward = outward.normalized;
        this.house = house;
    }
}

public sealed class TroddenSite
{
    public readonly List<TroddenMark> marks = new();
    public readonly List<TroddenWay> ways = new();
    public readonly List<TroddenWall> walls = new();
    public Vector2 windFrom = new(0f, 1f);
    public int seed, most = TroddenMap.MostCells, bitsMost = TroddenBits.Most;
    public float litterMost = 1f;

    public void Mark(TroddenWork work, Vector2 at, Vector2 along, float across, float lng) => marks.Add(new TroddenMark(work, at, along, new Vector2(across, lng), seed + 31 * marks.Count));

    public void Trail(TroddenWork work, Vector2 from, Vector2 to) => Mark(work, (from + to) * 0.5f, to - from, 0.1f, Vector2.Distance(from, to) * 0.5f);

    public void House(Vector2 at, Vector2 front, float wide, float deep)
    {
        front = front.normalized;
        Vector2 a = new Vector2(-front.y, front.x) * (wide * 0.5f), f = front * (deep * 0.5f);
        walls.Add(new TroddenWall(at - a + f, at + a + f, f, true));
        walls.Add(new TroddenWall(at + a + f, at + a - f, a, true));
        walls.Add(new TroddenWall(at + a - f, at - a - f, -f, true));
        walls.Add(new TroddenWall(at - a - f, at - a + f, -a, true));
    }

    public TroddenSite Moved(Vector2 by)
    {
        var s = new TroddenSite { windFrom = windFrom, seed = seed, most = most, bitsMost = bitsMost, litterMost = litterMost };
        foreach (var m in marks) s.marks.Add(new TroddenMark(m.work, m.at + by, m.along, m.half, m.seed));
        foreach (var w in ways) s.ways.Add(new TroddenWay(System.Array.ConvertAll(w.line, p => p + by), w.half, w.wear, w.barrow, w.street, w.least));
        foreach (var w in walls) s.walls.Add(new TroddenWall(w.from + by, w.to + by, w.outward, w.house));
        return s;
    }
}
