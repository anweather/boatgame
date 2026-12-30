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

    public const int SquaresAhead = 8;

    static Corner[] Corners(Level of)
    {
        var made = new Corner[of.verts.Length];
        for (int k = 0; k < made.Length; k++) made[k] = new Corner { position = of.verts[k], normal = of.normals[k], color = of.colors[k], look = of.looks != null ? of.looks[k] : default, lichen = of.lichens[k] };
        return made;
    }

    static Corner[][] FarCorners(Cut piece)
    {
        var far = new Corner[piece.levels.Count][];
        for (int l = OwnShapes; l < far.Length; l++) far[l] = Corners(piece.levels[l]);
        return far;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var rocks = g.rocks;
        if (rocks.rocks.Count == 0) yield break;
        var material = island.owner.material;
        g.cut ??= CutOf(rocks);
        var turn = InParts.Turn();
        g.mesh = new Mesh { name = "Rocks, solid", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        g.mesh.SetVertices(rocks.verts);
        foreach (var _ in InParts.Indexed(g.mesh, rocks.tris, new Bounds(Vector3.zero, Vector3.one * (4f * island.plan.half)), turn)) yield return null;
        g.part = new GameObject("Rocks") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.part.transform.SetParent(island.root.transform, false);
        var shown = island.Of<LandShownStep.Made>();
        g.joined = new JoinedDrawn<Corner>(JoinedSquare, Layout);
        var cuts = g.cut;
        var ahead = new MadeAhead<(Cut piece, Corner[][] far)>(cuts.Count, SquaresAhead, k =>
        {
            var piece = WithLevels(cuts[k], rocks);
            return (piece, FarCorners(piece));
        });
        while (!ahead.Done)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            while (!ahead.Ready) yield return null;
            var (cut, farther) = ahead.Take();
            var meshes = new Mesh[Mathf.Min(OwnShapes, cut.levels.Count)];
            var pieces = new int[cut.levels.Count];
            for (int l = 0; l < pieces.Length; l++)
            {
                var level = cut.levels[l];
                pieces[l] = -1;
                if (level.tris.Length == 0) continue;
                if (l >= meshes.Length)
                {
                    pieces[l] = g.joined.Add(cut.square.lo, cut.square.hi, farther[l], level.tris);
                    continue;
                }
                meshes[l] = RaisedIsland.MakeMesh("Rocks", level.verts, level.normals, level.colors, level.tris, level.looks, null, level.lichens);
                meshes[l].RecalculateBounds();
            }
            var near = RaisedIsland.Part(g.part.transform, "Rocks " + (g.near.Count + 1), meshes[0], material);
            g.near.Add(near);
            island.near.Add(near);
            shown.Add(cut.square, near, meshes, g.joined, pieces);
            cut.square.levels.Clear();
            cut.levels.Clear();
        }
        foreach (var part in g.joined.Raise(g.part.transform, "Rocks, joined", material))
        {
            if (part != null)
            {
                g.near.Add(part);
                island.near.Add(part);
            }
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
