// The worn paths' stones (the path kit's PathStones, C172; first the hill path's, F63): one faceted mesh of small stones on the path's earth, drawn by the island's own material as rock with no path earth over it (_PathStonesHere, set by Shade once the ground's look is handed to every near part), near only, casting its shadow; stood on the ground's fine skin where it holds (FineGround.HeightAt), with the skin's cut banks set with stones and roots (FineGround.Bank).
using UnityEngine;

public sealed class PathStonesStep : RaisingStep
{
    public sealed class Made
    {
        public PathStones stones;
        public Vector3[] verts, normals;
        public Color[] colors;
        public int[] tris;
        public Mesh mesh;
        public MeshRenderer drawn;
    }

    public static void Shade(RaisedIsland island)
    {
        var drawn = island.Of<Made>().drawn;
        if (drawn == null) return;
        var block = new MaterialPropertyBlock();
        drawn.GetPropertyBlock(block);
        block.SetFloat(StonesHereId, 1f);
        drawn.SetPropertyBlock(block);
    }

    static readonly int StonesHereId = Shader.PropertyToID("_PathStonesHere");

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
        g.stones = stones;
        if (stones == null || stones.verts.Count == 0) return;
        g.verts = stones.verts.ToArray();
        g.normals = stones.normals.ToArray();
        g.colors = stones.colors.ToArray();
        g.tris = stones.tris.ToArray();
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.stones == null || g.stones.verts.Count == 0) return;
        if (g.verts == null) Make(island);
        g.mesh = RaisedIsland.MakeMesh("Path stones", g.verts, g.normals, g.colors, g.tris);
        g.drawn = RaisedIsland.Part(island.root.transform, "Path stones", g.mesh, island.owner.material);
        island.near.Add(g.drawn);
        g.stones = null;
        g.verts = g.normals = null;
        g.colors = null;
        g.tris = null;
    }

    public override void Drop(RaisedIsland island) => RaisedIsland.Destroy(island.Of<Made>().mesh);
}
