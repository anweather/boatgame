// The hill path's stones (F63, PathStones): one faceted mesh of small stones on the path's earth, drawn by the island's own material as rock, near only, casting its shadow.
using UnityEngine;

public sealed class PathStonesStep : RaisingStep
{
    public sealed class Made
    {
        public PathStones stones;
        public Mesh mesh;
    }

    public override int MakeOrder => 60;
    public override int RaiseOrder => 20;

    public override void Make(RaisedIsland island) => island.Of<Made>().stones = PathStones.Of(island.plan, island.heights, island.n, island.step);

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.stones == null || g.stones.verts.Count == 0) return;
        g.mesh = RaisedIsland.MakeMesh("Path stones", g.stones.verts.ToArray(), g.stones.normals.ToArray(), g.stones.colors.ToArray(), g.stones.tris.ToArray());
        island.near.Add(RaisedIsland.Part(island.root.transform, "Path stones", g.mesh, island.owner.material));
        g.stones = null;
    }

    public override void Drop(RaisedIsland island) => RaisedIsland.Destroy(island.Of<Made>().mesh);
}
