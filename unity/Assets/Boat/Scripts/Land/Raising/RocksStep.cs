using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class RocksStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh mesh, far;
        public MeshCollider collider;
        public GameObject part;
        public MeshRenderer farPart;
        public readonly List<MeshRenderer> near = new();
    }

    public const int SquaresAFrame = 8;

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var rocks = g.rocks;
        if (rocks.rocks.Count == 0) yield break;
        var material = island.owner.material;
        g.cut ??= CutOf(rocks);
        g.mesh = RaisedIsland.MakeMesh("Rocks", rocks.verts, rocks.normals, rocks.colors, rocks.tris, rocks.looks, null, rocks.lichens);
        g.part = new GameObject("Rocks") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.part.transform.SetParent(island.root.transform, false);
        var shown = island.Of<LandShownStep.Made>();
        foreach (var piece in g.cut)
        {
            if (g.near.Count % SquaresAFrame == 0) yield return null;
            var meshes = new Mesh[piece.levels.Count];
            for (int l = 0; l < meshes.Length; l++)
            {
                var level = piece.levels[l];
                if (level.tris.Length == 0) continue;
                meshes[l] = RaisedIsland.MakeMesh("Rocks", level.verts, level.normals, level.colors, level.tris, level.looks, null, level.lichens);
                meshes[l].RecalculateBounds();
            }
            var near = RaisedIsland.Part(g.part.transform, "Rocks " + (g.near.Count + 1), meshes[0], material);
            g.near.Add(near);
            island.near.Add(near);
            shown.Add(piece.square, near, meshes);
        }
        if (rocks.farVerts.Length > 0)
        {
            yield return null;
            g.far = RaisedIsland.MakeMesh("Rocks, far", rocks.farVerts, rocks.farNormals, rocks.farColors, rocks.farTris, rocks.farLooks, null, rocks.farLichens);
            g.farPart = RaisedIsland.Part(island.root.transform, "Rocks, far", g.far, material);
            g.farPart.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            island.far.Add(g.farPart);
        }
        rocks.verts = rocks.normals = rocks.farVerts = rocks.farNormals = null;
        rocks.colors = rocks.farColors = null;
        rocks.looks = rocks.farLooks = null;
        rocks.lichens = rocks.farLichens = null;
        rocks.tris = rocks.farTris = null;
        g.cut = null;
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island) => new[] { island.Of<Made>().mesh };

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
