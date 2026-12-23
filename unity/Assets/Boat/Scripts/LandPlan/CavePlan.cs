using System;
using System.Collections.Generic;
using UnityEngine;

// A cave as a plan (#211): its door in a hillside, the ways in and between its chambers, its chambers, fallen blocks and the things left in it, laid from a few numbers and a seed in the frame of the ground it is handed; laid deeper, or not at all, until 2 m of rock lies over every hollow but the door's.
public sealed class CaveNumbers
{
    public int rooms = 2;
    public float doorWide = 3f, doorHigh = 2.5f;
    public float wayLong = 8f, wayWide = 2.4f, wayHigh = 2.4f, wayRise = 0.3f, wayTurn = 40f;
    public float outerLong = 9f, outerWide = 7f, outerHigh = 4f;
    public float narrowLong = 4f, narrowWide = 1.5f, narrowHigh = 2.6f, narrowStep = 0.3f, narrowTurn = 75f;
    public float innerAcross = 6f, innerHigh = 3.2f;
    public float varied = 0.12f;

    public static CaveNumbers Home => new();
}

public readonly struct CaveDoor
{
    public readonly Vector3 at;
    public readonly Vector2 inward;

    public CaveDoor(Vector3 at, Vector2 inward)
    {
        this.at = at;
        this.inward = inward.normalized;
    }

    public Vector2 Aside => new(inward.y, -inward.x);

    public Vector2 World(Vector2 local) => new Vector2(at.x, at.z) + Aside * local.x + inward * local.y;

    public Vector2 Local(Vector2 xz)
    {
        var d = xz - new Vector2(at.x, at.z);
        return new Vector2(Vector2.Dot(d, Aside), Vector2.Dot(d, inward));
    }
}

public sealed class CaveChamber
{
    public Vector3 middle;
    public Vector2 along;
    public float length, width, height;

    public float Reach(Vector2 way)
    {
        float a = Vector2.Dot(way, along) / (length * 0.5f), b = (way.x * along.y - way.y * along.x) / (width * 0.5f);
        return 1f / Mathf.Sqrt(a * a + b * b);
    }
}

public sealed class CavePassage
{
    public readonly List<Vector3> line = new();
    public float widthFrom, widthTo, heightFrom, heightTo, stepUp, stepAt;
}

public readonly struct CaveBlock
{
    public readonly Vector3 middle, half;
    public readonly Vector2 along;

    public CaveBlock(Vector3 middle, Vector3 half, Vector2 along)
    {
        this.middle = middle;
        this.half = half;
        this.along = along;
    }
}

public enum CaveThingKind { LeftHand, RightHand, Hearth, Jar, Bowl, Flask, BrokenJar }

public readonly struct CaveThing
{
    public readonly CaveThingKind kind;
    public readonly Vector3 at, facing;
    public readonly float size, turn;

    public CaveThing(CaveThingKind kind, Vector3 at, Vector3 facing, float size, float turn)
    {
        this.kind = kind;
        this.at = at;
        this.facing = facing;
        this.size = size;
        this.turn = turn;
    }
}

public sealed class CavePlan
{
    public const float RockOver = 2f, DoorFree = 3f, DoorOut = 2.5f, StraightIn = 3.5f, Overlap = 0.7f, Deeper = 1.5f, Column = 0.5f, PassEvery = 0.25f;
    public const int DeeperTries = 4, Hands = 7, HandTries = 5, Pots = 4, OuterBlocks = 3;
    public const float ShelfHigh = 0.9f, ShelfWide = 2.2f, ShelfDeep = 0.7f, ShelfTall = 0.8f, HearthRound = 0.45f, HandHigh = 1.45f;

    public readonly int seed;
    public readonly CaveDoor door;
    public readonly CaveNumbers numbers;
    public readonly List<CaveChamber> chambers = new();
    public readonly List<CavePassage> passages = new();
    public readonly List<CaveBlock> blocks = new();
    public readonly List<CaveThing> things = new();
    public CaveBlock shelf;
    public CaveField field;
    public float deeper, leastOver;
    public int tries;
    int draws;

    public static CavePlan Lay(CaveNumbers numbers, int seed, CaveDoor door, Func<Vector2, float> ground)
    {
        var heights = new Dictionary<(int, int), float>();
        float Known(int i, int j)
        {
            if (!heights.TryGetValue((i, j), out float h)) heights[(i, j)] = h = ground(new Vector2(i, j) * Column);
            return h;
        }
        int tried = 0;
        int first = Seeded.Unit(seed, 21100) < 0.5f ? 1 : -1;
        for (int k = 0; k <= DeeperTries; k++)
            foreach (int side in new[] { first, -first })
            {
                tried++;
                var plan = new CavePlan(numbers, seed, door, side, k * Deeper) { tries = tried };
                plan.leastOver = plan.RockLeft(Known);
                if (plan.leastOver < RockOver || !plan.Passable()) continue;
                plan.Furnish();
                return plan;
            }
        return null;
    }

    CavePlan(CaveNumbers numbers, int seed, CaveDoor door, int side, float deeper)
    {
        this.numbers = numbers;
        this.seed = seed;
        this.door = door;
        this.deeper = deeper;
        var at = new Vector2(door.at.x, door.at.z);
        float floor = door.at.y;
        float turn = side * numbers.wayTurn * Vary(1f);
        var way = Turned(door.inward, turn);
        var entry = new CavePassage { widthFrom = numbers.doorWide, widthTo = numbers.wayWide, heightFrom = numbers.doorHigh, heightTo = numbers.wayHigh };
        float straight = StraightIn + deeper, rest = numbers.wayLong * Vary(0.5f) - StraightIn;
        var bend = at + door.inward * straight;
        var end = bend + way * rest;
        float all = straight + rest;
        entry.line.Add(Up(at - door.inward * DoorOut, floor));
        entry.line.Add(Up(at, floor));
        entry.line.Add(Up(bend, floor + numbers.wayRise * straight / all));
        entry.line.Add(Up(end, floor + numbers.wayRise));
        floor += numbers.wayRise;
        passages.Add(entry);
        var outer = new CaveChamber { along = way, length = numbers.outerLong * Vary(1f), width = numbers.outerWide * Vary(1f), height = numbers.outerHigh * Vary(1f) };
        outer.middle = Up(end + way * (outer.length * 0.5f - Overlap), floor);
        chambers.Add(outer);
        var from = outer;
        for (int room = 1; room < numbers.rooms; room++)
        {
            side = -side;
            var leave = Turned(from.along, side * numbers.narrowTurn * Vary(1f));
            var narrow = new CavePassage { widthFrom = numbers.narrowWide, widthTo = numbers.narrowWide, heightFrom = numbers.narrowHigh, heightTo = numbers.narrowHigh, stepUp = numbers.narrowStep, stepAt = 0.5f };
            var a = Flat(from.middle) + leave * (from.Reach(leave) - Overlap);
            float narrowLong = numbers.narrowLong * Vary(1f) + 2f * Overlap;
            var b = a + leave * narrowLong;
            var bow = new Vector2(leave.y, -leave.x) * (side * 0.35f);
            narrow.line.Add(Up(a, floor));
            narrow.line.Add(Up(a + leave * (narrowLong * 0.33f) + bow, floor));
            narrow.line.Add(Up(a + leave * (narrowLong * 0.67f) + bow, floor));
            narrow.line.Add(Up(b, floor));
            passages.Add(narrow);
            floor += numbers.narrowStep;
            float across = numbers.innerAcross * Vary(0.5f);
            var inner = new CaveChamber { along = leave, length = across, width = across * Vary(0.5f), height = numbers.innerHigh * Vary(1f) };
            inner.middle = Up(b + leave * (inner.length * 0.5f - Overlap), floor);
            chambers.Add(inner);
            from = inner;
        }
        LayBlocks();
        LayShelf();
        field = new CaveField(this);
    }

    float Draw() => Seeded.Unit(seed, 21101, draws++);

    float Vary(float share) => 1f + (Draw() * 2f - 1f) * numbers.varied * share;

    static Vector2 Turned(Vector2 way, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector2(way.x * c + way.y * s, way.y * c - way.x * s);
    }

    static Vector3 Up(Vector2 xz, float y) => new(xz.x, y, xz.y);

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    public CaveChamber Innermost => chambers[^1];

    void LayBlocks()
    {
        var outer = chambers[0];
        var leaves = passages.Count > 1 ? (Flat(passages[1].line[0]) - Flat(outer.middle)).normalized : -outer.along;
        for (int k = 0; k < OuterBlocks; k++)
        {
            var way = Turned(leaves, k == 0 ? 180f + 20f * (Draw() - 0.5f) : (k == 1 ? 70f : 110f) * (Vector2.Dot(Turned(leaves, 90f), outer.along) > 0f ? 1f : -1f) + 16f * (Draw() - 0.5f));
            float big = Mathf.Lerp(0.45f, 0.75f, Draw());
            var at = Flat(outer.middle) + way * (outer.Reach(way) - big * 0.7f);
            blocks.Add(new CaveBlock(Up(at, outer.middle.y + big * 0.35f), new Vector3(big, big * Mathf.Lerp(0.6f, 0.85f, Draw()), big * Mathf.Lerp(0.6f, 0.9f, Draw())), Turned(way, 90f * Draw())));
        }
    }

    void LayShelf()
    {
        var room = Innermost;
        var way = new Vector2(room.along.y, -room.along.x) * (Draw() < 0.5f ? 1f : -1f);
        var at = Flat(room.middle) + way * (room.Reach(way) + ShelfDeep * 0.5f - 0.35f);
        shelf = new CaveBlock(Up(at, room.middle.y + ShelfHigh + ShelfTall * 0.5f), new Vector3(ShelfWide * 0.5f, ShelfTall * 0.5f, ShelfDeep * 0.5f + 0.35f), way);
    }

    void Furnish()
    {
        var room = Innermost;
        var middle = Flat(room.middle);
        var eye = room.middle + Vector3.up * HandHigh;
        for (int k = 0; k < Hands; k++)
        {
            float turn = (k - (Hands - 1) * 0.5f) * 9f + (Draw() - 0.5f) * 5f, up = (Draw() - 0.5f) * 0.7f;
            var way = Turned(room.along, turn);
            var (wall, facing) = Flattest(eye + Vector3.up * up, Up(way, 0f), room.length);
            things.Add(new CaveThing(Draw() < 0.7f ? CaveThingKind.LeftHand : CaveThingKind.RightHand, wall, facing, Mathf.Lerp(0.16f, 0.22f, Draw()), (Draw() - 0.5f) * 50f));
        }
        var hearth = middle - room.along * 0.3f - shelf.along * 0.7f;
        things.Add(new CaveThing(CaveThingKind.Hearth, field.Floor(hearth, room.middle.y + 1.2f), Vector3.up, HearthRound, 0f));
        var kinds = new[] { CaveThingKind.Jar, CaveThingKind.Bowl, CaveThingKind.Flask, CaveThingKind.BrokenJar };
        for (int k = 0; k < Pots; k++)
        {
            var side = new Vector2(shelf.along.y, -shelf.along.x) * ((k - (Pots - 1) * 0.5f) * 0.42f);
            var at = Flat(shelf.middle) + side + shelf.along * (0.1f + (Draw() - 0.5f) * 0.12f);
            things.Add(new CaveThing(kinds[k], field.Floor(at, shelf.middle.y), Vector3.up, Mathf.Lerp(0.14f, 0.2f, Draw()), Draw() * 360f));
        }
    }

    (Vector3 wall, Vector3 facing) Flattest(Vector3 eye, Vector3 way, float far)
    {
        Vector3 wall = eye, facing = -way;
        float least = float.MaxValue;
        for (int k = -HandTries; k <= HandTries; k++)
        {
            var at = field.Wall(eye + Vector3.up * (k * 0.08f), way, far);
            var out3 = field.Outward(at);
            float lean = Mathf.Abs(out3.y) + 0.02f * Mathf.Abs(k);
            if (lean >= least) continue;
            least = lean;
            wall = at;
            facing = out3;
        }
        return (wall, facing);
    }

    public float FromDoor(Vector2 xz)
    {
        var d = door.Local(xz);
        float x = Mathf.Max(0f, Mathf.Abs(d.x) - numbers.doorWide * 0.5f);
        return Mathf.Sqrt(x * x + d.y * d.y);
    }

    bool Passable()
    {
        foreach (var way in passages)
            for (int k = 1; k < way.line.Count; k++)
            {
                Vector3 a = way.line[k - 1], b = way.line[k];
                int steps = Mathf.CeilToInt((b - a).magnitude / PassEvery);
                for (int s = 0; s <= steps; s++)
                {
                    var at = Flat(Vector3.Lerp(a, b, (float)s / steps));
                    if (!CaveWalk.Fits(field.Distance, field.Floor(at, field.FloorPlanned(at) + 1f))) return false;
                }
            }
        return true;
    }

    float RockLeft(Func<int, int, float> groundAt)
    {
        float least = float.MaxValue;
        int i0 = Mathf.FloorToInt(field.low.x / Column), i1 = Mathf.CeilToInt(field.high.x / Column);
        int j0 = Mathf.FloorToInt(field.low.z / Column), j1 = Mathf.CeilToInt(field.high.z / Column);
        for (int i = i0; i <= i1; i++)
            for (int j = j0; j <= j1; j++)
            {
                var xz = new Vector2(i, j) * Column;
                if (FromDoor(xz) <= DoorFree || door.Local(xz).y < 0f) continue;
                if (!field.Roof(xz, out float roof)) continue;
                least = Mathf.Min(least, groundAt(i, j) - roof);
                if (least < RockOver) return least;
            }
        return least;
    }
}
