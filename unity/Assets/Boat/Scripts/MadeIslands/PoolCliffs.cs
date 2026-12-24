using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stone of an island of pools (brief 419) as an isle raises, streams and draws it, as SpireCliffs is for the needles: each basin and each tile of the slope between them belongs to the chunk its middle lies in, whole, in the cliffs' four finenesses, and the rock round the cleft is skinned from its solid; all of it solid near by, for people walk on every bit of it. Its corners' looks are PoolRock.hlsl's: wet, old, which part, how open.
public sealed class PoolCliffs : IBrokenRock, IPooledRock
{
    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];

    public readonly PoolIsle isle;
    readonly float[] heights;
    readonly int n;
    readonly float step, half;
    readonly Dictionary<CliffKey, (List<PoolBasin> basins, List<(int x, int z)> tiles)>[] held = new Dictionary<CliffKey, (List<PoolBasin>, List<(int, int)>)>[CliffKey.Levels];

    public PoolCliffs(PoolIsle isle, float[] heights, int n, float step, float half)
    {
        (this.isle, this.heights, this.n, this.step, this.half) = (isle, (float[])heights.Clone(), n, step, half);
        for (int level = 0; level < CliffKey.Levels; level++) held[level] = new();
        foreach (var b in isle.basins) Hold(Finest(new Vector3(b.at.x, b.level, b.at.y)), some => some.basins.Add(b));
        int m = Mathf.CeilToInt(half / PoolStone.Tile);
        for (int z = -m; z < m; z++)
            for (int x = -m; x < m; x++)
            {
                var middle = new Vector2(x + 0.5f, z + 0.5f) * PoolStone.Tile;
                if (isle.Fan(middle) < -20f || isle.Inland(middle) < -20f) continue;
                int i = x, j = z;
                Hold(Finest(new Vector3(middle.x, isle.Cloth(middle), middle.y)), some => some.tiles.Add((i, j)));
            }
        if (isle.drip != null) Hold(Finest(isle.drip.Peg(0)), _ => { });
        Chunks = new PoolChunks(this);
    }

    static CliffKey Finest(Vector3 at)
    {
        float size = new CliffKey(CliffKey.Finest, 0, 0, 0).Size;
        return new CliffKey(CliffKey.Finest, Mathf.FloorToInt(at.x / size), Mathf.FloorToInt(at.y / size), Mathf.FloorToInt(at.z / size));
    }

    static CliffKey At(CliffKey key, int level)
    {
        while (key.level > level) key = key.Coarser;
        return key;
    }

    void Hold(CliffKey key, Action<(List<PoolBasin> basins, List<(int x, int z)> tiles)> put)
    {
        for (; ; key = key.Coarser)
        {
            if (!held[key.level].TryGetValue(key, out var some)) held[key.level][key] = some = (new List<PoolBasin>(), new List<(int, int)>());
            put(some);
            if (key.level == 0) return;
        }
    }

    public IEnumerable<CliffKey> Held(int level) => held[level].Keys;

    public RockChunks Chunks { get; }
    public LooseStones Stones => null;
    public IReadOnlyList<FreshScar> Scars => Array.Empty<FreshScar>();
    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;
    public bool Hole(int i, int j) => false;
    public bool InHole(float x, float z) => false;

    public bool Changed(float x, float z)
    {
        var p = new Vector2(x, z);
        return isle.Fan(p) > -5f || isle.AnyCrag(p) && isle.Crag(new Vector3(x, isle.Land(p) + 2f, z)) > -1.5f * PoolIsle.Gentle;
    }

    public float TopAt(float x, float z, float from = float.MaxValue)
    {
        var p = new Vector2(x, z);
        return isle.OnStone(p) ? Mathf.Max(isle.Top(p), Drawn(x, z)) : Drawn(x, z);
    }

    public float StandsAt(float x, float z) => TopAt(x, z);
    public bool Seated(ref Vector3 at) => !Changed(at.x, at.z);

    public float Drawn(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    public const float WaterSquare = 96f;
    public const int RoarsMost = 5;

    public List<PoolWaterPiece> Waters()
    {
        var squares = isle.basins.Where(b => b.Wet).GroupBy(b => (Mathf.FloorToInt(b.at.x / WaterSquare), Mathf.FloorToInt(b.at.y / WaterSquare))).Select(g => g.ToArray()).ToArray();
        var pieces = new PoolWaterPiece[2 * squares.Length];
        LowWork.For(0, pieces.Length, k => pieces[k] = Laid(squares[k / 2], k % 2 == 1));
        return new List<PoolWaterPiece>(pieces);
    }

    PoolWaterPiece Laid(PoolBasin[] square, bool runs)
    {
        var stone = new PoolStone();
        foreach (var b in square)
            if (runs) stone.Veils(isle, b);
            else stone.Water(isle, b, CliffKey.Feet);
        var piece = new PoolWaterPiece { runs = runs, corners = new PoolWaterCorner[stone.corners.Count], tris = stone.tris.ToArray(), lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        for (int c = 0; c < piece.corners.Length; c++)
        {
            var corner = stone.corners[c];
            piece.corners[c] = new PoolWaterCorner { at = corner.at, deep = corner.wet, old = corner.old, across = corner.across, fallen = corner.fallen };
            (piece.lo, piece.hi) = (Vector3.Min(piece.lo, corner.at), Vector3.Max(piece.hi, corner.at));
        }
        return piece;
    }

    public Vector3[] Roars()
    {
        float Drop(PoolBasin b) => b.level - isle.Top(b.at + b.Way(0f) * (b.Edge(0f) + 1.5f), b);
        return isle.basins.Where(b => b.Wet && !b.hangs && b.round > 6f).OrderByDescending(Drop).Take(RoarsMost).Select(b => new Vector3(b.at.x, b.level - 0.5f * Drop(b), b.at.y)).ToArray();
    }

    public FallsShape.Piece Steam()
    {
        var piece = new FallsShape.Piece();
        foreach (var b in isle.basins)
        {
            float from = (b.at - isle.source).magnitude;
            if (!b.Wet || b.round < 3f) continue;
            int many = Mathf.RoundToInt(b.round * (from < 60f ? 1.1f : 0.28f));
            for (int k = 0; k < many; k++)
            {
                float U(int c) => Seeded.Unit(isle.seed, b.salt, k + 1, 41950 + c);
                var p = b.at + b.Way(6.28f * U(1)) * (b.round * 0.8f * Mathf.Sqrt(U(2)));
                if (isle.Top(p) > b.level) continue;
                int first = piece.at.Count;
                for (int c = 0; c < 4; c++)
                {
                    piece.at.Add(new Vector3(p.x, b.level + 0.2f, p.y));
                    piece.uv.Add(new Vector2(c is 0 or 3 ? -1f : 1f, c < 2 ? -1f : 1f));
                    piece.more.Add(new Vector4(U(3), 2.2f + 3.4f * U(4), 7f + 8f * U(5), 3.5f + 7f * U(6)));
                    piece.tint.Add(new Color(1f, 1f, 1f, (from < 60f ? 0.075f : 0.045f) * (0.6f + 0.8f * U(7))));
                }
                piece.tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
        }
        return piece;
    }

    public bool WaterAt(Vector3 at, out float level)
    {
        var p = new Vector2(at.x, at.z);
        if (isle.OnStone(p)) return isle.Water(p, out level) && at.y > level - 4f;
        level = 0f;
        return false;
    }

    public const float Closed = 900f;

    public float ByThePools(Vector2 p)
    {
        bool shut = isle.AnyCrag(p) && isle.Crag(new Vector3(p.x, isle.Top(p) + 1f, p.y)) > 0f || PoolWay.InTheWood(isle, p);
        return shut ? Closed : TopAt(p.x, p.y);
    }

    static byte Whole(float v) => (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(v));

    Vector3 Out(Vector3 p, float e)
    {
        float x = isle.Crag(p + Vector3.right * e) - isle.Crag(p - Vector3.right * e), y = isle.Crag(p + Vector3.up * e) - isle.Crag(p - Vector3.up * e), z = isle.Crag(p + Vector3.forward * e) - isle.Crag(p - Vector3.forward * e);
        var way = new Vector3(-x, -y, -z);
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    void Crag(CliffKey key, RockPart part)
    {
        if (!PoolChunks.MeetsCrag(isle, key)) return;
        var skin = GorgeSkin.Made(isle.Crag, key.Lo, key.Cell);
        var own = new RockPart();
        foreach (var p in skin.at)
        {
            var way = Out(p, Mathf.Min(0.5f, key.Cell * 0.4f));
            float shut = Mathf.Clamp01((isle.Crag(p + way * 5f) / PoolIsle.Gentle + 5f) / 9f) * 0.45f + Mathf.Clamp01((isle.Crag(p + way * 15f) / PoolIsle.Gentle + 14f) / 18f) * 0.4f;
            var q = new Vector2(p.x, p.z) - isle.source;
            float warm = Mathf.Clamp01(1f - q.magnitude / 30f) * Mathf.Clamp01(1f - (p.y - isle.head) / 16f);
            own.corners.Add(new CliffPiece.Corner { at = p, way = CliffPiece.Packed(way), look = new Color32(Whole(warm), Whole(0.5f + 0.5f * isle.Noise(p.x / 13f, p.y / 5f, p.z / 13f, 540)), 64 * PoolStone.Crag, Whole(1f - shut)) });
        }
        own.tris.AddRange(skin.tris);
        own.Hang(key.Cell);
        int first = part.corners.Count;
        part.corners.AddRange(own.corners);
        foreach (int t in own.tris) part.tris.Add(first + t);
    }

    public CliffPiece Piece(CliffKey key, out CliffSolid met)
    {
        var piece = new CliffPiece { key = key, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        var part = new RockPart();
        if (held[key.level].TryGetValue(key, out var some))
        {
            var stone = new PoolStone();
            foreach (var (x, z) in some.tiles) stone.Cloth(isle, x, z, key.level);
            foreach (var b in some.basins)
                if (key.level > 0 || !b.hangs) stone.Basin(isle, b, key.level);
            if (key.level > CliffKey.Feet && some.basins.Contains(isle.last)) stone.Cairn(isle);
            if (key.level > CliffKey.Feet && isle.drip != null && At(Finest(isle.drip.Peg(0)), key.level).Equals(key)) isle.drip.Lay(stone, 0f);
            foreach (var c in stone.corners) part.corners.Add(new CliffPiece.Corner { at = c.at, way = CliffPiece.Packed(c.way), look = new Color32(Whole(c.wet), Whole(c.old), (byte)(64 * c.part), Whole(c.open)) });
            part.tris.AddRange(stone.tris);
        }
        Crag(key, part);
        piece.raw = part.tris.Count / 3;
        part.curtain = part.tris.Count;
        foreach (var c in part.corners) (piece.lo, piece.hi) = (Vector3.Min(piece.lo, c.at), Vector3.Max(piece.hi, c.at));
        if (part.corners.Count == 0) piece.lo = piece.hi = key.Middle;
        met = key.level is CliffKey.Feet or CliffKey.Near ? new CliffSolid { key = key, at = part.corners.Select(c => c.at).ToArray(), tris = part.tris.ToArray(), lo = piece.lo, hi = piece.hi, stones = new List<CliffStone>() } : null;
        piece.rock = part.Done();
        piece.ground = new RockPart().Done();
        return piece;
    }
}

public sealed class PoolChunks : RockChunks
{
    public PoolChunks(PoolCliffs of)
    {
        var crag = new HashSet<CliffKey>(CragKeys(of.isle));
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            List(level, new HashSet<CliffKey>(of.Held(level).Concat(crag)));
            if (level < CliffKey.Finest) crag = new HashSet<CliffKey>(crag.SelectMany(key => Enumerable.Range(0, 8).Select(key.Finer)).Where(key => MeetsCrag(of.isle, key)));
        }
    }

    public static bool MeetsCrag(PoolIsle isle, CliffKey key)
    {
        var middle = new Vector2(key.Middle.x, key.Middle.z) - isle.source;
        if (middle.magnitude > PoolIsle.CragWide + 2f * PoolIsle.CragDeep + key.Size || key.Lo.y > isle.CragTop || key.Lo.y + key.Size < isle.head - 60f) return false;
        return GorgeSkin.Meets(isle.Crag, key.Lo, key.Size);
    }

    static IEnumerable<CliffKey> CragKeys(PoolIsle isle)
    {
        float size = new CliffKey(CliffKey.Coarsest, 0, 0, 0).Size, off = PoolIsle.CragWide + 2f * PoolIsle.CragDeep;
        int Square(float v) => Mathf.FloorToInt(v / size);
        IEnumerable<int> Between(float from, float to) => Enumerable.Range(Square(from), Square(to) - Square(from) + 1);
        return from x in Between(isle.source.x - off, isle.source.x + off)
               from z in Between(isle.source.y - off, isle.source.y + off)
               from y in Between(-size, isle.CragTop)
               let key = new CliffKey(CliffKey.Coarsest, x, y, z)
               where MeetsCrag(isle, key)
               select key;
    }

    public override int KeptTo => CliffKey.Feet;
    public override bool Solids => true;
    public override CliffKey Over(CliffKey key) => key.Coarser;
    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
    public override float Within(CliffKey key) => GorgeChunks.DrawnWithin[key.level];
    public override float Till(CliffKey key) => GorgeChunks.DrawnTill[key.level];
}
