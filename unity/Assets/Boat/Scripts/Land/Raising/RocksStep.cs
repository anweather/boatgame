using UnityEngine;

public sealed class RocksStep : RaisingStep
{
    public sealed class Made
    {
        public IslandRocks.Made rocks;
        public System.Collections.Generic.List<DrawnRocks.Piece> cut;
        public Mesh mesh, far;
        public MeshCollider collider;
        public GameObject part;
        public MeshRenderer farPart;
        public readonly System.Collections.Generic.List<MeshRenderer> near = new();
        public readonly System.Collections.Generic.List<Mesh> pieces = new();
    }

    public override int MakeOrder => 40;
    public override int RaiseOrder => 10;

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.rocks = IslandRocks.Build(IslandWorld.Current.Options, island.plan, island.heights, island.n, island.step, island.standing, GroundLayers.WeatherFrom(island.worldSeed));
        if (g.rocks.verts != null && g.rocks.tris != null) g.cut = DrawnRocks.Cut(g.rocks.verts, g.rocks.tris);
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var rocks = g.rocks;
        if (rocks.rocks.Count == 0) return;
        var material = island.owner.material;
        g.mesh = RaisedIsland.MakeMesh("Rocks", rocks.verts, rocks.normals, rocks.colors, rocks.tris, rocks.looks, null, rocks.lichens);
        g.part = new GameObject("Rocks") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.part.transform.SetParent(island.root.transform, false);
        foreach (var piece in g.cut ?? DrawnRocks.Cut(rocks.verts, rocks.tris))
        {
            var mesh = Piece(piece, rocks);
            g.pieces.Add(mesh);
            var near = RaisedIsland.Part(g.part.transform, "Rocks " + g.pieces.Count, mesh, material);
            g.near.Add(near);
            island.near.Add(near);
        }
        if (rocks.farVerts.Length > 0)
        {
            g.far = RaisedIsland.MakeMesh("Rocks, far", rocks.farVerts, rocks.farNormals, rocks.farColors, rocks.farTris, rocks.farLooks, null, rocks.farLichens);
            g.farPart = RaisedIsland.Part(island.root.transform, "Rocks, far", g.far, material);
            island.far.Add(g.farPart);
        }
        rocks.verts = rocks.normals = rocks.farVerts = rocks.farNormals = null;
        rocks.colors = rocks.farColors = null;
        rocks.looks = rocks.farLooks = null;
        rocks.lichens = rocks.farLichens = null;
        rocks.tris = rocks.farTris = null;
        g.cut = null;
    }

    static Mesh Piece(DrawnRocks.Piece piece, IslandRocks.Made rocks)
    {
        int count = piece.corners.Count;
        var verts = new Vector3[count];
        var normals = new Vector3[count];
        var colors = new Color[count];
        var looks = rocks.looks != null ? new Vector4[count] : null;
        var lichens = new Vector4[count];
        for (int k = 0; k < count; k++)
        {
            int from = piece.corners[k];
            verts[k] = rocks.verts[from];
            normals[k] = rocks.normals[from];
            colors[k] = rocks.colors[from];
            if (looks != null) looks[k] = rocks.looks[from];
            lichens[k] = rocks.lichens[from];
        }
        return RaisedIsland.MakeMesh("Rocks", verts, normals, colors, piece.tris.ToArray(), looks, null, lichens);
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
        foreach (var piece in g.pieces) RaisedIsland.Destroy(piece);
        g.pieces.Clear();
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
