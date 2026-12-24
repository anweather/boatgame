using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class RocksStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh mesh, far;
        public MeshCollider collider;
        public GameObject part;
        public MeshRenderer farPart;
        public readonly List<MeshRenderer> near = new();
        public JoinedDrawn<Corner> joined;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Corner
    {
        public Vector3 position, normal;
        public Color color;
        public Vector4 look, lichen;
    }

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 4),
    };

    public const int SquaresAFrame = 8;

    static Corner[] Corners(Level of)
    {
        var made = new Corner[of.verts.Length];
        for (int k = 0; k < made.Length; k++) made[k] = new Corner { position = of.verts[k], normal = of.normals[k], color = of.colors[k], look = of.looks != null ? of.looks[k] : default, lichen = of.lichens[k] };
        return made;
    }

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
        g.joined = new JoinedDrawn<Corner>(JoinedSquare, Layout);
        var ahead = new MadeAhead<Cut>(g.cut.Count, SquaresAFrame, k => Levelled(g.cut[k], rocks));
        while (!ahead.Done)
        {
            if (g.near.Count % SquaresAFrame == 0) yield return null;
            while (!ahead.Ready) yield return null;
            var piece = ahead.Take();
            var meshes = new Mesh[Mathf.Min(OwnShapes, piece.levels.Count)];
            var pieces = new int[piece.levels.Count];
            for (int l = 0; l < pieces.Length; l++)
            {
                var level = piece.levels[l];
                pieces[l] = -1;
                if (level.tris.Length == 0) continue;
                if (l >= meshes.Length)
                {
                    pieces[l] = g.joined.Add(piece.square.lo, piece.square.hi, Corners(level), level.tris);
                    continue;
                }
                meshes[l] = RaisedIsland.MakeMesh("Rocks", level.verts, level.normals, level.colors, level.tris, level.looks, null, level.lichens);
                meshes[l].RecalculateBounds();
            }
            var near = RaisedIsland.Part(g.part.transform, "Rocks " + (g.near.Count + 1), meshes[0], material);
            g.near.Add(near);
            island.near.Add(near);
            shown.Add(piece.square, near, meshes, g.joined, pieces);
            piece.square.levels.Clear();
            piece.levels.Clear();
        }
        foreach (var part in g.joined.Raise(g.part.transform, "Rocks, joined", material))
        {
            g.near.Add(part);
            island.near.Add(part);
            yield return null;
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
        rocks.looks = rocks.farLooks = rocks.lichens = rocks.farLichens = null;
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
        g.joined?.Drop();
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
