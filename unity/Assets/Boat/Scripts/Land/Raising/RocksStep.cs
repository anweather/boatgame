using UnityEngine;

public sealed class RocksStep : RaisingStep
{
    public sealed class Made
    {
        public IslandRocks.Made rocks;
        public Mesh mesh, far;
        public MeshCollider collider;
        public GameObject part;
        public MeshRenderer near, farPart;
    }

    public override int MakeOrder => 40;
    public override int RaiseOrder => 10;

    public override void Make(RaisedIsland island)
    {
        island.Of<Made>().rocks = IslandRocks.Build(island.plan, island.heights, island.n, island.step, island.standing);
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var rocks = g.rocks;
        if (rocks.rocks.Count == 0) return;
        var material = island.owner.material;
        g.mesh = RaisedIsland.MakeMesh("Rocks", rocks.verts, rocks.normals, rocks.colors, rocks.tris, rocks.looks);
        var near = RaisedIsland.Part(island.root.transform, "Rocks", g.mesh, material);
        g.part = near.gameObject;
        g.near = near;
        island.near.Add(near);
        if (rocks.farVerts.Length > 0)
        {
            g.far = RaisedIsland.MakeMesh("Rocks, far", rocks.farVerts, rocks.farNormals, rocks.farColors, rocks.farTris, rocks.farLooks);
            g.farPart = RaisedIsland.Part(island.root.transform, "Rocks, far", g.far, material);
            island.far.Add(g.farPart);
        }
        rocks.verts = rocks.normals = rocks.farVerts = rocks.farNormals = null;
        rocks.colors = rocks.farColors = null;
        rocks.looks = rocks.farLooks = null;
        rocks.tris = rocks.farTris = null;
    }

    public override System.Collections.Generic.IEnumerable<Mesh> Solids(RaisedIsland island) => new[] { island.Of<Made>().mesh };

    public override void Collide(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.mesh == null) return;
        g.collider = g.part.AddComponent<MeshCollider>();
        g.collider.sharedMesh = g.mesh;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.mesh);
        RaisedIsland.Destroy(g.far);
    }
}

public partial class Islands
{
    public static IslandRocks.Made RocksOf(IslandPlan plan, int worldSeed, out float[] heights, out int n, out float step)
    {
        var island = Make(plan, worldSeed);
        heights = island.heights;
        n = island.n;
        step = island.step;
        return island.Of<RocksStep.Made>().rocks;
    }

    public bool IsRock(Collider c)
    {
        if (c == null) return false;
        foreach (var b in built.Values)
            if (b.owner != null && b.Of<RocksStep.Made>().collider == c) return true;
        return false;
    }
}
