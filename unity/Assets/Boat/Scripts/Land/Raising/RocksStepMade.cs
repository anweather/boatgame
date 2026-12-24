using System.Collections.Generic;
using UnityEngine;

// An island's rocks made off the main thread, the half the core holds: the island's rocks built from its plan and ground, and cut into pieces small enough for a mesh each, their vertices, normals, colours, looks and lichens copied out; raising and drawing them is RocksStep.cs.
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
        public Vector3[] verts, normals;
        public Color[] colors;
        public Vector4[] looks, lichens;
        public int[] tris;
    }

    public override int MakeOrder => 40;
    public override int RaiseOrder => 10;

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.rocks = IslandRocks.Build(IslandWorld.Current.Options, island.plan, island.heights, island.n, island.step, island.standing, GroundLayers.WeatherFrom(island.worldSeed), BrokenCliffsStep.Changed(island));
        if (g.rocks.rocks.Count > 0) g.sheltered = GrassPlan.Sheltered(g.rocks.rocks, island.n, island.step, island.plan.half);
        if (g.rocks.verts != null && g.rocks.tris != null) g.cut = CutOf(g.rocks);
    }

    static List<Cut> CutOf(IslandRocks.Made rocks)
    {
        var cut = new List<Cut>();
        foreach (var piece in DrawnRocks.Cut(rocks.verts, rocks.tris)) cut.Add(Piece(piece, rocks));
        return cut;
    }

    static Cut Piece(DrawnRocks.Piece piece, IslandRocks.Made rocks)
    {
        int count = piece.corners.Count;
        var cut = new Cut
        {
            verts = new Vector3[count],
            normals = new Vector3[count],
            colors = new Color[count],
            looks = rocks.looks != null ? new Vector4[count] : null,
            lichens = new Vector4[count],
            tris = piece.tris.ToArray(),
        };
        for (int k = 0; k < count; k++)
        {
            int from = piece.corners[k];
            cut.verts[k] = rocks.verts[from];
            cut.normals[k] = rocks.normals[from];
            cut.colors[k] = rocks.colors[from];
            if (cut.looks != null) cut.looks[k] = rocks.looks[from];
            cut.lichens[k] = rocks.lichens[from];
        }
        return cut;
    }
}
