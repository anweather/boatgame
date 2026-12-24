using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// An island's ground (T79): its heights, colours and looks worked out off the main thread with its vertices packed there as the mesh holds them, so raising it on the main thread is one copy into each mesh, as many a frame as InParts.PartMs holds (#1647).
public sealed partial class GroundStep : RaisingStep
{
    public sealed partial class Made
    {
        public Bounds bounds;
        public DrawnTile[][] drawn;
        public Mesh[] solids;
        public Mesh mesh, far, fine;
        public Renderer farPart;
        public IJoinedDrawn joined;
        public System.Action letJoinedGo;
        public readonly List<Renderer> squareParts = new();
    }

    public sealed class DrawnTile
    {
        public Packed[] packed;
        public PackedLooks[] packedLooks;
        public int[] tris;
        public Bounds bounds;
    }

    internal static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
    };

    internal static readonly VertexAttributeDescriptor[] LayoutWithLooks =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4),
    };

    static partial void PackForTheMesh(RaisedIsland island, Made g, System.Func<int, int, bool> hole)
    {
        Pack(island, g);
        g.drawn = Drawn(island, g);
    }

    static void Pack(RaisedIsland island, Made g)
    {
        int count = island.verts.Length;
        var low = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        var high = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
        for (int k = 0; k < count; k++)
        {
            low = Vector3.Min(low, island.verts[k]);
            high = Vector3.Max(high, island.verts[k]);
        }
        g.bounds = new Bounds((low + high) * 0.5f, high - low);
        if (g.squares != null) return;
        if (island.looks != null)
        {
            g.packedLooks = new PackedLooks[count];
            for (int k = 0; k < count; k++) g.packedLooks[k] = LookedAt(island, k);
        }
        else
        {
            g.packed = new Packed[count];
            for (int k = 0; k < count; k++) g.packed[k] = PackedAt(island, k);
        }
    }

    static DrawnTile[][] Drawn(RaisedIsland island, Made g)
    {
        if (g.squares == null) return null;
        var drawn = new DrawnTile[g.squares.Count][];
        GridRows.Each(drawn.Length, k =>
        {
            var square = g.squares[k];
            var bounds = new Bounds((square.lo + square.hi) * 0.5f, square.hi - square.lo);
            drawn[k] = new DrawnTile[square.levels.Count];
            for (int l = 0; l < drawn[k].Length; l++)
            {
                var piece = square.levels[l];
                var tile = drawn[k][l] = new DrawnTile { tris = piece.tris, bounds = bounds };
                if (island.looks != null) tile.packedLooks = System.Array.ConvertAll(piece.corners, c => LookedAt(island, c));
                else tile.packed = System.Array.ConvertAll(piece.corners, c => PackedAt(island, c));
            }
            square.levels.Clear();
        });
        return drawn;
    }

    static Packed PackedAt(RaisedIsland island, int k) => new() { position = island.verts[k], normal = island.normals[k], color = island.colors[k] };

    static PackedLooks LookedAt(RaisedIsland island, int k) => new() { position = island.verts[k], normal = island.normals[k], color = island.colors[k], look = island.looks[k], over = island.overs[k] };

    internal static int Corners(Mesh mesh, Packed[] packed, PackedLooks[] packedLooks)
    {
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;
        if (packedLooks != null)
        {
            mesh.SetVertexBufferParams(packedLooks.Length, LayoutWithLooks);
            mesh.SetVertexBufferData(packedLooks, 0, 0, packedLooks.Length, 0, quick);
            return packedLooks.Length;
        }
        mesh.SetVertexBufferParams(packed.Length, Layout);
        mesh.SetVertexBufferData(packed, 0, 0, packed.Length, 0, quick);
        return packed.Length;
    }

    static Mesh PackedMesh(string name, Made g) => PackedMesh(name, g.packed, g.packedLooks, g.tris, g.bounds);

    static Mesh PackedMesh(string name, Packed[] packed, PackedLooks[] packedLooks, int[] tris, Bounds bounds)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;
        int corners = Corners(mesh, packed, packedLooks);
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(tris, 0, 0, tris.Length, quick);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles) { bounds = bounds, vertexCount = corners }, quick);
        mesh.bounds = bounds;
        return mesh;
    }

    static JoinedDrawn<T> Joined<T>(Made g, System.Func<DrawnTile, T[]> cornersOf, VertexAttributeDescriptor[] layout, List<int[]> pieces) where T : struct
    {
        var joined = new JoinedDrawn<T>(JoinedSquare, layout);
        for (int k = 0; k < g.drawn.Length; k++)
        {
            var of = g.squares[k];
            var own = new int[g.drawn[k].Length];
            for (int l = 0; l < own.Length; l++) own[l] = l < OwnShapes || g.drawn[k][l].tris.Length == 0 ? -1 : joined.Add(of.lo, of.hi, cornersOf(g.drawn[k][l]), g.drawn[k][l].tris);
            pieces.Add(own);
        }
        g.joined = joined;
        g.letJoinedGo = joined.Drop;
        return joined;
    }

    static IEnumerable JoinedInParts<T>(RaisedIsland island, Made g, JoinedDrawn<T> joined) where T : struct
    {
        foreach (var part in joined.Raise(island.root.transform, "Ground, joined", island.owner.material))
        {
            island.near.Add(part);
            g.squareParts.Add(part);
            yield return null;
        }
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var material = island.owner.material;
        var turn = InParts.Turn();
        if (g.drawn == null) g.mesh = PackedMesh("Island", g);
        int cut = g.tiles?.Length ?? 0;
        g.solids = new Mesh[(cut > 0 ? cut : 1) + (g.skin != null ? 1 : 0)];
        if (cut == 0) g.solids[0] = g.mesh;
        for (int k = 0; k < cut; k++)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            var solid = g.solids[k] = new Mesh { name = $"Island, tile {k + 1} of {cut}", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
            solid.SetVertices(g.tiles[k].verts);
            foreach (var _ in InParts.Indexed(solid, g.tiles[k].tris, g.bounds, turn)) yield return null;
        }
        g.tiles = null;
        if (g.skin != null)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            g.fine = RaisedIsland.MakeMesh("Island, fine", g.skin.verts, g.skin.normals, g.skin.colors, g.skin.tris);
            if (g.skinLooks != null)
            {
                g.fine.SetUVs(1, g.skinLooks);
                g.fine.SetUVs(2, g.skinOvers);
            }
            g.fine.RecalculateBounds();
            island.near.Add(RaisedIsland.Part(island.root.transform, "Ground, fine", g.fine, material));
            g.solids[^1] = g.fine;
        }
        g.packed = null;
        g.packedLooks = null;
        if (g.drawn != null)
        {
            var shown = island.Of<LandShownStep.Made>();
            var pieces = new List<int[]>();
            var raising = g.drawn[0].Length <= OwnShapes ? null
                : g.drawn[0][0].packedLooks != null ? JoinedInParts(island, g, Joined(g, t => t.packedLooks, LayoutWithLooks, pieces))
                : JoinedInParts(island, g, Joined(g, t => t.packed, Layout, pieces));
            for (int k = 0; k < g.drawn.Length; k++)
            {
                if (turn.Spent)
                {
                    yield return null;
                    turn.Again();
                }
                var tile = g.drawn[k];
                var meshes = new Mesh[Mathf.Min(tile.Length, OwnShapes)];
                for (int l = 0; l < meshes.Length; l++) meshes[l] = PackedMesh($"Island, square {k + 1} of {g.drawn.Length}, {l}", tile[l].packed, tile[l].packedLooks, tile[l].tris, tile[l].bounds);
                var part = RaisedIsland.Part(island.root.transform, $"Ground {k + 1}", meshes[0], material);
                if (DrawnGround.Flat(tile[0].bounds.size.y)) part.shadowCastingMode = ShadowCastingMode.Off;
                if (island.ground == null) island.ground = part;
                island.near.Add(part);
                g.squareParts.Add(part);
                shown.Add(g.squares[k], part, meshes, g.joined, raising != null ? pieces[k] : null, true);
            }
            if (raising != null)
                foreach (var wait in raising) yield return wait;
            g.drawn = null;
        }
        else
        {
            var ground = RaisedIsland.Part(island.root.transform, "Ground", g.mesh, material);
            island.ground = ground;
            island.near.Add(ground);
        }
        island.verts = island.normals = null;
        island.colors = null;
        island.looks = island.overs = null;
        g.tris = null;
    }

    public static IEnumerable FarInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var turn = InParts.Turn();
        g.far = new Mesh { name = "Island, far", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        g.far.SetVertices(g.farVerts);
        var hands = new System.Action[] { () => g.far.SetNormals(g.farNormals), () => g.far.SetColors(g.farColors), () => { if (g.farLooks != null) g.far.SetUVs(1, g.farLooks); }, () => { if (g.farOvers != null) g.far.SetUVs(2, g.farOvers); } };
        foreach (var hand in hands)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            hand();
        }
        foreach (var _ in InParts.Indexed(g.far, g.farTris, Round(g.farVerts), turn)) yield return null;
        var farGround = RaisedIsland.Part(island.root.transform, "Ground, far", g.far, island.owner.material);
        island.far.Add(farGround);
        g.farPart = farGround;
        g.farTris = null;
        g.farVerts = g.farNormals = null;
        g.farColors = null;
        g.farLooks = g.farOvers = null;
    }

    static Bounds Round(Vector3[] points)
    {
        Vector3 low = points[0], high = points[0];
        foreach (var p in points)
        {
            low = Vector3.Min(low, p);
            high = Vector3.Max(high, p);
        }
        return new Bounds((low + high) * 0.5f, high - low);
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island) => island.Of<Made>().solids;

    public override IEnumerable CollideInParts(RaisedIsland island)
    {
        island.colliders.Clear();
        MeshCollider first = null;
        var solids = island.Of<Made>().solids;
        var on = island.ground.gameObject;
        if (solids.Length > 1)
        {
            on = new GameObject("Ground, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            on.transform.SetParent(island.ground.transform, false);
        }
        var turn = InParts.Turn();
        foreach (var solid in solids)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            var c = on.AddComponent<MeshCollider>();
            c.sharedMesh = solid;
            island.colliders.Add(c);
            first ??= c;
        }
        island.collider = first;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.solids != null)
            foreach (var solid in g.solids)
                if (solid != g.mesh && solid != g.fine) RaisedIsland.Destroy(solid);
        RaisedIsland.Destroy(g.mesh);
        RaisedIsland.Destroy(g.fine);
        RaisedIsland.Destroy(g.far);
        g.letJoinedGo?.Invoke();
    }
}
