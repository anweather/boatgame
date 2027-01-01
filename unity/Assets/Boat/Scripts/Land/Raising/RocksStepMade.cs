using System.Collections.Generic;
using UnityEngine;

// An island's rocks made off the main thread, the half the core holds: the island's rocks built from its plan and ground, and cut into squares, each with the rocks still wider than a dot from farther and farther off (LandLevels), their vertices, normals, colours, looks and lichens copied out a square at a time as each is raised (Levelled), or all at once for whoever wants the whole (Whole); raising and drawing them is RocksStep.cs.
public sealed partial class RocksStep : RaisingStep
{
    public sealed partial class Made
    {
        public IslandRocks.Made rocks;
        public List<Cut> cut;
        public byte[] sheltered;
    }

    public sealed class Cut
    {
        public LandLevels square;
        public List<Level> levels = new();
    }

    public sealed class Level
    {
        public Vector3[] verts, normals;
        public Color[] colors;
        public Vector4[] looks, lichens, edges;
        public float[] inner;
        public Vector2[] turns;
        public int[] tris;
    }

    public const float Square = 128f, JoinedSquare = 1024f;
    public const int OwnShapes = 1;
    public static readonly float[] From = { 260f, 520f, 950f }, Least = { 0.25f, 0.5f, 0.9f };

    public override int MakeOrder => 40;
    public override int RaiseOrder => 10;

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.rocks = IslandRocks.Build(IslandWorld.Current.Options, island.plan, island.heights, island.n, island.step, island.standing, GroundLayers.WeatherFrom(island.worldSeed), BrokenCliffsStep.Changed(island));
        GroundStep.StonesStand(island, g.rocks.feet);
        if (g.rocks.rocks.Count > 0) g.sheltered = GrassPlan.Sheltered(g.rocks.rocks, island.n, island.step, island.plan.half);
        if (g.rocks.verts != null && g.rocks.tris != null) g.cut = SquaresOf(g.rocks);
    }

    static List<Cut> SquaresOf(IslandRocks.Made rocks) => LandLevels.BySize(rocks.verts, rocks.tris, Square, From, Least).ConvertAll(square => new Cut { square = square });

    public static void Whole(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.cut != null) g.cut = CutOf(g.rocks);
    }

    static List<Cut> CutOf(IslandRocks.Made rocks) => SquaresOf(rocks).ConvertAll(one => WithLevels(one, rocks));

    static Cut WithLevels(Cut one, IslandRocks.Made rocks)
    {
        if (one.levels.Count > 0) return one;
        foreach (var level in one.square.levels)
            one.levels.Add(new Level
            {
                edges = one.levels.Count < OwnShapes ? CornerPiece.Taken(rocks.edges, level.corners) : null,
                inner = one.levels.Count < OwnShapes ? CornerPiece.Taken(rocks.inner, level.corners) : null,
                turns = one.levels.Count < OwnShapes ? CornerPiece.Taken(rocks.turns, level.corners) : null,
                verts = CornerPiece.Taken(one.levels.Count < OwnShapes ? rocks.worn : rocks.verts, level.corners),
                normals = CornerPiece.Taken(rocks.normals, level.corners),
                colors = CornerPiece.Taken(rocks.colors, level.corners),
                looks = rocks.looks != null ? CornerPiece.Taken(rocks.looks, level.corners) : null,
                lichens = CornerPiece.Taken(rocks.lichens, level.corners),
                tris = level.tris,
            });
        return one;
    }

    public static RockCorner[] Corners(Level of)
    {
        var made = new RockCorner[of.verts.Length];
        for (int k = 0; k < made.Length; k++) made[k] = RockCorner.Of(of.verts[k], of.normals[k], of.colors[k], of.lichens[k]);
        return made;
    }

    public static RockCornerLooked[] LookedCorners(Level of)
    {
        var made = new RockCornerLooked[of.verts.Length];
        for (int k = 0; k < made.Length; k++) made[k] = RockCornerLooked.Of(RockCorner.Of(of.verts[k], of.normals[k], of.colors[k], of.lichens[k]), of.looks[k]);
        return made;
    }
}
