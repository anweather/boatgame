using System;
using System.Collections.Generic;
using UnityEngine;

// What lies loose on a place's trodden ground and grows at its walls, by what is done there (TroddenSite): chips at the chopping block, black ends at the fire, floats and rope's ends where nets are mended, rollers at the landing, a plank over the well's mud, a stone before each door, weeds, nettles and moss at the walls' feet, tufts and stones where the earth gives over to grass or sand. A few shapes, each placed by a fixed hash of its mark, set in the ground's own frame; Mesh lays them in tiles for one draw a tile.
public enum TroddenShape { Chip, Strand, Stone, Lump, Log, Plank, Tuft, Nettle, Petal, Float, Slab, Moss }

public readonly struct TroddenBit
{
    public readonly TroddenShape shape;
    public readonly Vector2 at;
    public readonly float turn, tilt, lift;
    public readonly Vector3 size;
    public readonly Color colour;
    public readonly int seed;

    public TroddenBit(TroddenShape shape, Vector2 at, float turn, float tilt, float lift, Vector3 size, Color colour, int seed)
    {
        this.shape = shape;
        this.at = at;
        this.turn = turn;
        this.tilt = tilt;
        this.lift = lift;
        this.size = size;
        this.colour = colour;
        this.seed = seed;
    }
}

public sealed class TroddenColours
{
    public static Color Stone(Color rock, Color earth)
    {
        float grey = Mathf.Clamp((rock.r + rock.g + rock.b) / 3f, 0.34f, 0.62f);
        return Color.Lerp(Color.Lerp(rock, new Color(grey * 1.04f, grey, grey * 0.93f), 0.8f), earth, 0.3f);
    }

    public Color stone = new(0.52f, 0.48f, 0.42f), earth = new(0.42f, 0.34f, 0.25f), leaf = new(0.27f, 0.36f, 0.13f), dry = new(0.55f, 0.5f, 0.28f);
    public Color wood, bark, oldWood, straw, shell, rope;
}

public sealed class TroddenBits
{
    public const int Most = 9000;
    public readonly List<TroddenBit> all = new();
    readonly TroddenMap map;
    readonly TroddenColours colours;
    readonly Func<Vector2, bool> closed;
    int seed, count, most;

    static readonly Color Char = new(0.07f, 0.065f, 0.06f), Ash = new(0.6f, 0.58f, 0.55f), Cork = new(0.62f, 0.42f, 0.24f), Weed = new(0.16f, 0.15f, 0.08f), Red = new(0.66f, 0.13f, 0.06f), Peat = new(0.15f, 0.1f, 0.07f), Feather = new(0.7f, 0.68f, 0.63f), Moss = new(0.24f, 0.34f, 0.1f);

    TroddenBits(TroddenMap map, TroddenColours colours, Func<Vector2, bool> closed, int seed)
    {
        this.map = map;
        this.colours = colours;
        this.closed = closed;
        this.seed = seed * 7 + 401;
    }

    public static TroddenBits Of(TroddenSite site, TroddenMap map, TroddenColours colours, Func<Vector2, bool> closed = null)
    {
        var made = new TroddenBits(map, colours, closed ?? (_ => false), site.seed) { most = site.bitsMost };
        foreach (var m in site.marks) made.At(m);
        foreach (var w in site.walls) made.Along(w);
        made.Seams();
        return made;
    }

    float U(int k) => Seeded.Unit(seed, count, k);

    static Color Toned(Color c, float by) => new(c.r * by, c.g * by, c.b * by);

    void Add(TroddenShape shape, Vector2 at, Vector3 size, Color colour, float lift = 0f, float turn = float.NaN, float tilt = 9f)
    {
        count++;
        if (all.Count >= most || closed(at)) return;
        all.Add(new TroddenBit(shape, at, float.IsNaN(turn) ? 360f * U(1) : turn, tilt * (U(2) * 2f - 1f), lift, size * (0.7f + 0.6f * U(3)), Toned(colour, 0.78f + 0.44f * U(4)), seed + count));
    }

    void Strew(TroddenMark m, int n, float from, float to, Action<Vector2> each)
    {
        for (int k = 0; k < n; k++)
        {
            count++;
            float a = 6.2832f * U(5), r = from + (to - from) * U(6) * U(7);
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float stretch = Mathf.Max(Mathf.Abs(way.x) / (m.half.x + 0.01f), Mathf.Abs(way.y) / (m.half.y + 0.01f));
            each(m.World(way * (1f / stretch + r)));
        }
    }

    static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    void Chips(TroddenMark m, int n, float to) => Strew(m, n, 0.05f, to, p => Add(TroddenShape.Chip, p, new Vector3(0.035f, 0.012f, 0.085f), colours.wood));

    void Strands(TroddenMark m, int n, float to, Color c, float lng) => Strew(m, n, 0f, to, p => Add(TroddenShape.Strand, p, new Vector3(0.009f, 0.004f, lng), c));

    void Pebbles(TroddenMark m, int n, float from, float to, float size) => Strew(m, n, from, to, p => Add(TroddenShape.Stone, p, new Vector3(size, size * 0.42f, size * 0.8f), colours.stone));

    void At(TroddenMark m)
    {
        float along = Heading(m.along);
        switch (m.work)
        {
            case TroddenWork.Door:
                Pebbles(m, 9, 0.5f, 1.5f, 0.06f);
                break;
            case TroddenWork.Step:
                Add(TroddenShape.Slab, m.at, new Vector3(0.95f, 0.1f, 0.5f), Toned(colours.stone, 1.05f), 0f, along, 2f);
                break;
            case TroddenWork.Spill:
                for (int k = 0; k < 3; k++) Add(TroddenShape.Strand, m.World(new Vector2(0.3f * (U(8) - 0.5f), 1.1f + 0.5f * k)), new Vector3(0.012f, 0.004f, 0.09f), Weed);
                break;
            case TroddenWork.Well:
                Add(TroddenShape.Plank, m.World(new Vector2(0.1f, m.half.y + 1.15f)), new Vector3(0.27f, 0.045f, 2.3f), colours.oldWood, 0.02f, along + 8f, 2f);
                Add(TroddenShape.Plank, m.World(new Vector2(-0.24f, m.half.y + 1.05f)), new Vector3(0.24f, 0.045f, 2f), Toned(colours.oldWood, 0.85f), 0.01f, along - 5f, 2f);
                Pebbles(m, 26, 0.15f, 1.7f, 0.1f);
                for (int k = 0; k < 7; k++) Add(TroddenShape.Tuft, m.World(new Vector2((U(9) - 0.5f) * 0.9f + 0.45f * (k % 2 * 2 - 1), m.half.y + 2f + 0.35f * k)), new Vector3(0.16f, 0.2f, 0.16f), colours.leaf);
                break;
            case TroddenWork.Fire:
                Strew(m, 34, 0f, 1.3f, p => Add(TroddenShape.Lump, p, new Vector3(0.05f, 0.03f, 0.04f), Char));
                Strew(m, 7, 0.15f, 1.6f, p => Add(TroddenShape.Log, p, new Vector3(0.05f, 0.05f, 0.34f), Toned(Char, 1.6f)));
                Strew(m, 14, 0.3f, 1.8f, p => Add(TroddenShape.Lump, p, new Vector3(0.05f, 0.015f, 0.05f), Ash));
                Strew(m, 16, 0.6f, 2.4f, p => Add(TroddenShape.Chip, p, new Vector3(0.03f, 0.01f, 0.06f), colours.shell));
                Strands(m, 18, 2.4f, colours.bark, 0.2f);
                break;
            case TroddenWork.Tar:
                Strew(m, 10, 0.1f, 1.2f, p => Add(TroddenShape.Strand, p, new Vector3(0.05f, 0.01f, 0.13f), colours.bark));
                Strew(m, 8, 0.1f, 1.2f, p => Add(TroddenShape.Lump, p, new Vector3(0.05f, 0.02f, 0.05f), Char));
                break;
            case TroddenWork.Chop:
                Chips(m, 90, 2f);
                Strew(m, 22, 0.05f, 1.5f, p => Add(TroddenShape.Chip, p, new Vector3(0.09f, 0.02f, 0.17f), colours.bark));
                Strew(m, 5, 0.2f, 1.3f, p => Add(TroddenShape.Log, p, new Vector3(0.09f, 0.08f, 0.38f), Toned(colours.wood, 0.8f)));
                break;
            case TroddenWork.Straw:
                Strands(m, 90, 2.4f, colours.straw, 0.24f);
                break;
            case TroddenWork.Strewn:
                for (float y = -m.half.y; y < m.half.y; y += 0.16f)
                {
                    count++;
                    Add(TroddenShape.Strand, m.World(new Vector2(1.1f * (U(22) - 0.5f), y)), new Vector3(0.009f, 0.004f, 0.24f), colours.straw);
                }
                break;
            case TroddenWork.Peat:
                Strew(m, 26, 0f, 1.3f, p => Add(TroddenShape.Lump, p, new Vector3(0.06f, 0.035f, 0.05f), Peat));
                break;
            case TroddenWork.Fish:
                Strew(m, 60, 0f, 1.5f, p => Add(TroddenShape.Petal, p, new Vector3(0.028f, 0.004f, 0.028f), colours.shell));
                Strew(m, 10, 0.1f, 1.6f, p => Add(TroddenShape.Strand, p, new Vector3(0.022f, 0.006f, 0.15f), Feather));
                break;
            case TroddenWork.Shells:
                Strew(m, 90, 0f, 1.6f, p => Add(TroddenShape.Lump, p, new Vector3(0.05f, 0.025f, 0.06f), colours.shell));
                break;
            case TroddenWork.Kelp:
                Strands(m, 55, 1.5f, Weed, 0.32f);
                Strew(m, 16, 0f, 1.2f, p => Add(TroddenShape.Petal, p, new Vector3(0.08f, 0.01f, 0.15f), Toned(Weed, 1.4f)));
                break;
            case TroddenWork.Net:
                Strew(m, 9, 0.1f, 1.5f, p => Add(TroddenShape.Float, p, new Vector3(0.1f, 0.06f, 0.1f), Cork));
                Strew(m, 9, 0.1f, 1.5f, p => Add(TroddenShape.Stone, p, new Vector3(0.07f, 0.06f, 0.06f), Toned(colours.stone, 0.7f)));
                Strands(m, 30, 1.6f, colours.rope, 0.28f);
                break;
            case TroddenWork.Loom:
                Strands(m, 16, 1.2f, Red, 0.12f);
                Strands(m, 16, 1.2f, Feather, 0.14f);
                Strands(m, 10, 1.2f, colours.straw, 0.14f);
                break;
            case TroddenWork.Wash:
                Pebbles(m, 8, 0.1f, 0.8f, 0.05f);
                break;
            case TroddenWork.Landing:
                for (int k = 0; k < 4; k++) Add(TroddenShape.Log, m.World(new Vector2(0.4f * (U(10) - 0.5f), m.half.y * (0.55f - 0.42f * k))), new Vector3(0.13f, 0.12f, 1.9f), colours.oldWood, 0f, along + 90f + 14f * (U(11) - 0.5f), 1f);
                Strands(m, 50, 2.6f, Weed, 0.26f);
                Strew(m, 26, 0f, 2.6f, p => Add(TroddenShape.Lump, p, new Vector3(0.05f, 0.025f, 0.05f), colours.shell));
                break;
            case TroddenWork.Boat:
                Strands(m, 18, 1.2f, Weed, 0.22f);
                Strew(m, 10, 0f, 1.2f, p => Add(TroddenShape.Lump, p, new Vector3(0.045f, 0.02f, 0.05f), colours.shell));
                Chips(m, 10, 1.3f);
                break;
            case TroddenWork.Pen:
                Strands(m, 60, 0.8f, colours.straw, 0.2f);
                for (int k = 0; k < 40; k++) Add(TroddenShape.Lump, m.World(new Vector2((U(12) * 2f - 1f) * m.half.x, (U(13) * 2f - 1f) * m.half.y)), new Vector3(0.05f, 0.03f, 0.05f), colours.bark);
                break;
            case TroddenWork.Fowl:
                Strew(m, 9, 0f, 1.4f, p => Add(TroddenShape.Petal, p, new Vector3(0.035f, 0.008f, 0.1f), Feather));
                Strew(m, 12, 0f, 1.4f, p => Add(TroddenShape.Lump, p, new Vector3(0.025f, 0.015f, 0.03f), Ash));
                Strands(m, 12, 1.5f, colours.straw, 0.12f);
                break;
            case TroddenWork.Stall:
                Strands(m, 26, 1.6f, colours.straw, 0.16f);
                Strew(m, 12, 0.1f, 1.5f, p => Add(TroddenShape.Petal, p, new Vector3(0.06f, 0.008f, 0.1f), colours.leaf));
                Strew(m, 6, 0.1f, 1.2f, p => Add(TroddenShape.Lump, p, new Vector3(0.05f, 0.025f, 0.05f), colours.shell));
                break;
            case TroddenWork.Bench:
                Chips(m, 12, 1f);
                break;
            case TroddenWork.Petals:
                for (int k = 0; k < 420; k++)
                {
                    count++;
                    float a = 6.2832f * U(14), r = m.half.x * Mathf.Sqrt(U(15));
                    Add(TroddenShape.Petal, m.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, new Vector3(0.05f, 0.012f, 0.075f), Red, 0.004f, float.NaN, 24f);
                }
                break;
        }
    }

    void Along(TroddenWall w)
    {
        float lng = (w.to - w.from).magnitude;
        if (lng < 0.2f) return;
        var ahead = (w.to - w.from) / lng;
        float every = w.house ? 0.17f : 0.42f;
        for (float s = 0.05f; s < lng; s += every)
        {
            count++;
            float patch = Mathf.Sin(s * 1.9f + w.from.x) + Mathf.Sin(s * 0.73f + w.from.y * 1.7f), u = U(16);
            var at = w.from + ahead * (s + 0.1f * U(17)) + w.outward * (0.04f + 0.2f * U(18) * U(19));
            float trod = map.At(w.from + ahead * s + w.outward * 0.75f).r;
            if (trod > 0.62f)
            {
                if (u < 0.3f) Add(TroddenShape.Stone, at, new Vector3(0.1f, 0.045f, 0.08f), colours.stone);
                continue;
            }
            if (u > 0.55f + 0.22f * patch) continue;
            if (u < 0.1f) Add(TroddenShape.Nettle, at, new Vector3(0.3f, 0.42f, 0.3f), Toned(colours.leaf, 0.85f));
            else if (u < 0.2f) Add(TroddenShape.Moss, at, new Vector3(0.26f, 0.05f, 0.17f), Moss);
            else if (u < 0.27f) Add(TroddenShape.Stone, at, new Vector3(0.12f, 0.08f, 0.1f), colours.stone);
            else Add(TroddenShape.Tuft, at, new Vector3(0.26f, 0.26f, 0.26f), Toned(Color.Lerp(colours.leaf, colours.dry, U(20)), 1.15f));
        }
    }

    void Seams()
    {
        const float every = 0.5f;
        int n = Mathf.FloorToInt(map.wide * map.texel / every), m = Mathf.FloorToInt(map.deep * map.texel / every);
        for (int j = 0; j < m; j++)
            for (int i = 0; i < n; i++)
            {
                float u = Seeded.Unit(seed + 5, i, j, 1);
                var at = map.corner + new Vector2(i + Seeded.Unit(seed + 5, i, j, 2), j + Seeded.Unit(seed + 5, i, j, 3)) * every;
                float r = map.At(at).r;
                float gathered = Mathf.Sin(at.x * 0.9f + 1.7f * Mathf.Sin(at.y * 0.43f)) + Mathf.Sin(at.y * 1.13f + 1.3f * Mathf.Sin(at.x * 0.37f));
                if (r < 0.1f || r > 0.68f || u > 0.42f || u > 0.13f && u > 0.13f + 0.32f * (gathered - 0.5f)) continue;
                if (u < 0.13f) Add(TroddenShape.Stone, at, new Vector3(0.12f, 0.04f, 0.1f) * (0.4f + 1.2f * Seeded.Unit(seed + 5, i, j, 4)), colours.stone);
                else if (r < 0.5f) Add(TroddenShape.Tuft, at, new Vector3(0.22f, 0.13f, 0.22f) * (0.5f + U(23)), Toned(Color.Lerp(colours.leaf, colours.dry, 0.3f + 0.7f * U(21)), 1.2f));
            }
    }
}
