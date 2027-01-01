using System.Collections;
using System.Collections.Generic;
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
        public IJoinedDrawn joined;
        public System.Action dropJoined;
    }

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
        new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.Float16, 4),
    };

    static readonly VertexAttributeDescriptor[] LayoutWithLooks =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
        new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float16, 4),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.Float16, 4),
    };

    public const int SquaresAhead = 8;

    static T[][] FarCorners<T>(Cut piece, System.Func<Level, T[]> cornersOf)
    {
        var far = new T[piece.levels.Count][];
        for (int l = OwnShapes; l < far.Length; l++) far[l] = cornersOf(piece.levels[l]);
        return far;
    }

    public static Mesh LaidWithLooks(string name, Level of) => Laid(name, LookedCorners(of), of.tris, LayoutWithLooks);

    static Mesh Laid<T>(string name, T[] corners, int[] tris, VertexAttributeDescriptor[] layout) where T : struct
    {
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertexBufferParams(corners.Length, layout);
        mesh.SetVertexBufferData(corners, 0, 0, corners.Length, 0, quick | MeshUpdateFlags.DontRecalculateBounds);
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(tris, 0, 0, tris.Length, quick | MeshUpdateFlags.DontRecalculateBounds);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles), quick);
        mesh.RecalculateBounds();
        return mesh;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island) => island.Of<Made>().rocks.looks != null ? InPartsOf(island, LookedCorners, LayoutWithLooks) : InPartsOf(island, Corners, Layout);

    static IEnumerable InPartsOf<T>(RaisedIsland island, System.Func<Level, T[]> cornersOf, VertexAttributeDescriptor[] layout) where T : struct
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
        var joined = new JoinedDrawn<T>(JoinedSquare, layout);
        (g.joined, g.dropJoined) = (joined, joined.Drop);
        var cuts = g.cut;
        var ahead = new MadeAhead<(Cut piece, NearRockCorner[] near, T[][] far)>(cuts.Count, SquaresAhead, k =>
        {
            var piece = WithLevels(cuts[k], rocks);
            return (piece, NearRockCorner.Of(piece.levels[0]), FarCorners(piece, cornersOf));
        });
        while (!ahead.Done)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            while (!ahead.Ready) yield return null;
            var (cut, own, farther) = ahead.Take();
            var meshes = new Mesh[Mathf.Min(OwnShapes, cut.levels.Count)];
            var pieces = new int[cut.levels.Count];
            for (int l = 0; l < pieces.Length; l++)
            {
                var level = cut.levels[l];
                pieces[l] = -1;
                if (level.tris.Length == 0) continue;
                if (l >= meshes.Length)
                {
                    pieces[l] = joined.Add(cut.square.lo, cut.square.hi, farther[l], level.tris);
                    continue;
                }
                meshes[l] = Laid("Rocks", l == 0 ? own : NearRockCorner.Of(level), level.tris, NearLayout);
            }
            var near = RaisedIsland.Part(g.part.transform, "Rocks " + (g.near.Count + 1), meshes[0], material);
            g.near.Add(near);
            g.worn.Add((near, false));
            island.near.Add(near);
            shown.Add(cut.square, near, meshes, g.joined, pieces);
            cut.square.levels.Clear();
            cut.levels.Clear();
        }
        foreach (var part in joined.Raise(g.part.transform, "Rocks, joined", material))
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
            g.far = Laid("Rocks, far", cornersOf(new Level { verts = rocks.farVerts, normals = rocks.farNormals, colors = rocks.farColors, looks = rocks.farLooks, lichens = rocks.farLichens }), rocks.farTris, layout);
            g.farPart = RaisedIsland.Part(island.root.transform, "Rocks, far", g.far, material);
            g.farPart.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            island.far.Add(g.farPart);
        }
        rocks.verts = rocks.normals = rocks.farVerts = rocks.farNormals = null;
        rocks.colors = rocks.farColors = null;
        rocks.looks = rocks.farLooks = rocks.lichens = rocks.farLichens = rocks.edges = null;
        (rocks.inner, rocks.turns) = (null, null);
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
        g.dropJoined?.Invoke();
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
