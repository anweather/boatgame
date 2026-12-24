// What a cave's net of passages is made of: the kinds water makes, a passage as a line of places with its width, height, water and air, a hall, a stone or a dripstone in it, a pool, a line a hand can hold, and what people left there.
using UnityEngine;

public enum PassageKind { Tube, Canyon, Keyhole, Crawl, Squeeze, Rift, Shaft }

public enum CaveStoneKind { Block, Standing, Hanging, Column }

public enum CaveMark { Soot, Cairn, Torches, Cord, Knot, LooseStones, Bones, Hands }

public struct PassagePoint
{
    public Vector3 at;
    public float wide, high, deep;

    public PassagePoint(float x, float y, float z, float wide, float high)
    {
        deep = 0f;
        at = new Vector3(x, y, z);
        this.wide = wide;
        this.high = high;
    }
}

public sealed class WornPassage
{
    public string name;
    public PassageKind kind;
    public PassagePoint[] points;
    public float rill, draught, along, flow;
    public bool right;

    public float Length
    {
        get
        {
            float sum = 0f;
            for (int i = 1; i < points.Length; i++) sum += Vector3.Distance(points[i - 1].at, points[i].at);
            return sum;
        }
    }
}

public sealed class CaveHall
{
    public string name;
    public Vector3 at;
    public float acrossX, acrossZ, high, fallX, fallZ, rough, skyFrom;
    public bool river;

    public float Floor(float x, float z) => at.y + (x - at.x) * fallX + (z - at.z) * fallZ;
}

public sealed class CaveStone
{
    public CaveStoneKind kind;
    public Vector3 at, half;
    public float turn, tilt;
}

public sealed class CavePool
{
    public string name;
    public float west, south, east, north, level, deepest;

    public bool Over(float x, float y, float z) => x >= west && x <= east && z >= south && z <= north && y >= deepest && y <= level + 0.4f;
}

public sealed class CaveHold
{
    public string name;
    public Vector3 from, to, outward, over, under;
    public bool rope, fromAbove;

    public float Length => Vector3.Distance(from, to);
}

public struct CaveMarked
{
    public CaveMark mark;
    public Vector3 at, outward;
    public float size;
}
