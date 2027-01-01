using System.Collections.Generic;
using UnityEngine;

// The worn paths' stones made off the main thread (C172), the half the core holds: the stones laid on the path's earth or the fine ground, cut into squares, the smaller stones left out from a way off and all of them where the widest is a dot or two (LandLevels); raising and shading them is PathStonesStep.cs. What throws their shade is laid apart (614, ShadeOf): in blocks of ShadeSquare metres, so that each of the sun's four squares is handed only the stones in it and not a whole square of path, and without a stone's under side, which lies in the ground.
public sealed partial class PathStonesStep : RaisingStep
{
    public const float Square = 48f;
    public static readonly float[] From = { 75f, 160f }, Least = { 0.13f, float.MaxValue };

    public sealed class Piece
    {
        public LandLevels square;
        public List<Level> levels = new(), shade = new();
    }

    public sealed class Level
    {
        public Vector3[] verts, normals;
        public Color[] colors;
        public int[] tris;
    }

    public sealed partial class Made
    {
        public List<Piece> pieces;
        public NearSquares<Piece> near { get; set; }
    }

    public const float ShadeSquare = 24f, UnderSide = -0.35f;

    public const float NearWide = 48f, NearWithin = 185f, NearTill = 235f;

    public override int MakeOrder => 60;
    public override int RaiseOrder => 20;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        var fine = island.fine;
        var groundAt = GroundOf(island);
        var paths = plan.WornPaths();
        bool near = GroundStep.Big(plan);
        if (near && paths is { Count: > 0 }) island.Of<Made>().near = new NearSquares<Piece>(NearWide, NearWithin, NearTill, plan.half, (x, z) => In(paths, groundAt, plan.centre, x, z));
        var stones = near ? null : PathStones.Of(paths, groundAt, plan.centre);
        if (fine != null)
        {
            stones ??= new PathStones();
            if (island.plan.made is not (RiverGround or BrookGround)) fine.Bank(stones, Gone(island));
        }
        var g = island.Of<Made>();
        g.pieces = stones == null || stones.verts.Count == 0 ? null : Cut(stones);
    }

    static System.Func<Vector2, bool> Gone(RaisedIsland island) => island.Of<BrokenCliffsStep.Made>().rock is IslandCliffs { cliffs: { Faced: true } } rock ? p => rock.InHole(p.x, p.y) : null;

    static System.Func<Vector2, float> GroundOf(RaisedIsland island)
    {
        var (fine, heights, n, step, half) = (island.fine, island.heights, island.n, island.step, island.plan.half);
        var gone = Gone(island);
        var under = PathStepsStep.UnderOf(island);
        float Stands(Vector2 local) => gone != null && gone(local) ? float.NaN : fine != null && fine.HeightAt(local, out float h) ? h : IslandRocks.GroundAt(heights, n, step, half, local);
        return under == null ? Stands : local => Stands(local) - under(local);
    }

    public static void Whole(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.near == null) return;
        var stones = PathStones.Of(island.plan.WornPaths(), GroundOf(island), island.plan.centre);
        if (stones == null || stones.verts.Count == 0) return;
        (g.pieces ??= new List<Piece>()).AddRange(Cut(stones));
        g.near = null;
    }

    public static Piece In(IReadOnlyList<WornPath> paths, System.Func<Vector2, float> groundAt, Vector2 centre, int x, int z)
    {
        var stones = PathStones.In(paths, groundAt, centre, new Vector2(x, z) * NearWide, NearWide);
        return stones.verts.Count == 0 ? null : Of(stones, LandLevels.Whole(stones.verts, stones.tris, From, Least));
    }

    public static List<Piece> Cut(PathStones stones)
    {
        var pieces = new List<Piece>();
        foreach (var square in LandLevels.BySize(stones.verts, stones.tris, Square, From, Least)) pieces.Add(Of(stones, square));
        return pieces;
    }

    static Piece Of(PathStones stones, LandLevels square)
    {
        var piece = new Piece { square = square };
        foreach (var level in square.levels) piece.levels.Add(new Level { verts = CornerPiece.Taken(stones.verts, level.corners), normals = CornerPiece.Taken(stones.normals, level.corners), colors = CornerPiece.Taken(stones.colors, level.corners), tris = level.tris });
        piece.shade = ShadeOf(piece.levels[0]);
        return piece;
    }

    static List<Level> ShadeOf(Level whole)
    {
        var cells = new Dictionary<(int, int), List<int>>();
        var order = new List<List<int>>();
        for (int t = 0; t < whole.tris.Length; t += 3)
        {
            int a = whole.tris[t], b = whole.tris[t + 1], c = whole.tris[t + 2];
            if (whole.normals[a].y < UnderSide) continue;
            var middle = (whole.verts[a] + whole.verts[b] + whole.verts[c]) / 3f;
            var key = (Mathf.FloorToInt(middle.x / ShadeSquare), Mathf.FloorToInt(middle.z / ShadeSquare));
            if (!cells.TryGetValue(key, out var into)) order.Add(cells[key] = into = new List<int>());
            into.Add(a);
            into.Add(b);
            into.Add(c);
        }
        return order.ConvertAll(tris =>
        {
            var own = LandLevels.Own(tris.ToArray(), whole.verts.Length);
            return new Level { verts = CornerPiece.Taken(whole.verts, own.corners), normals = CornerPiece.Taken(whole.normals, own.corners), colors = CornerPiece.Taken(whole.colors, own.corners), tris = own.tris };
        });
    }
}
