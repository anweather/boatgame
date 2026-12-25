using System.Collections.Generic;
using UnityEngine;

// The worn paths' stones made off the main thread (C172), the half the core holds: the stones laid on the path's earth or the fine ground, cut into squares, the smaller stones left out from a way off and all of them where the widest is a dot or two (LandLevels); raising and shading them is PathStonesStep.cs.
public sealed partial class PathStonesStep : RaisingStep
{
    public const float Square = 48f;
    public static readonly float[] From = { 75f, 160f }, Least = { 0.13f, float.MaxValue };

    public sealed class Piece
    {
        public LandLevels square;
        public List<Level> levels = new();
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
    }

    public override int MakeOrder => 60;
    public override int RaiseOrder => 20;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        var fine = island.fine;
        System.Func<Vector2, float> groundAt = local => fine != null && fine.HeightAt(local, out float h) ? h : IslandRocks.GroundAt(island.heights, island.n, island.step, plan.half, local);
        var stones = PathStones.Of(plan.WornPaths(), groundAt, plan.centre);
        if (fine != null)
        {
            stones ??= new PathStones();
            fine.Bank(stones);
        }
        var g = island.Of<Made>();
        g.pieces = stones == null || stones.verts.Count == 0 ? null : Cut(stones);
    }

    public static List<Piece> Cut(PathStones stones)
    {
        var pieces = new List<Piece>();
        foreach (var square in LandLevels.BySize(stones.verts, stones.tris, Square, From, Least))
        {
            var piece = new Piece { square = square };
            foreach (var level in square.levels) piece.levels.Add(new Level { verts = CornerPiece.Taken(stones.verts, level.corners), normals = CornerPiece.Taken(stones.normals, level.corners), colors = CornerPiece.Taken(stones.colors, level.corners), tris = level.tris });
            pieces.Add(piece);
        }
        return pieces;
    }
}
