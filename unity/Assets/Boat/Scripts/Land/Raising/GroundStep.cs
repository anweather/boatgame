using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// An island's ground (T79): its heights, colours and looks worked out off the main thread with its vertices packed there as the mesh holds them, so raising it on the main thread is one copy into the mesh.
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
        g.drawn = Drawn(g);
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
        if (island.looks != null)
        {
            g.packedLooks = new PackedLooks[count];
            for (int k = 0; k < count; k++)
                g.packedLooks[k] = new PackedLooks { position = island.verts[k], normal = island.normals[k], color = island.colors[k], look = island.looks[k], over = island.overs[k] };
        }
        else
        {
            g.packed = new Packed[count];
            for (int k = 0; k < count; k++)
                g.packed[k] = new Packed { position = island.verts[k], normal = island.normals[k], color = island.colors[k] };
        }
    }

    static DrawnTile[][] Drawn(Made g)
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
                drawn[k][l] = new DrawnTile { tris = piece.tris, bounds = bounds, packedLooks = g.packedLooks != null ? CornerPiece.Taken(g.packedLooks, piece.corners) : null, packed = g.packedLooks == null ? CornerPiece.Taken(g.packed, piece.corners) : null };
            }
        });
        g.packed = null;
        g.packedLooks = null;
        return drawn;
    }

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

    public const int SquaresAFrame = 24, OwnShapes = 2;
    public const float JoinedSquare = 768f;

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
        if (g.drawn == null) g.mesh = PackedMesh("Island", g);
        g.solids = Tiles(g);
        if (g.skin != null)
        {
            g.fine = RaisedIsland.MakeMesh("Island, fine", g.skin.verts, g.skin.normals, g.skin.colors, g.skin.tris);
            if (g.skinLooks != null)
            {
                g.fine.SetUVs(1, g.skinLooks);
                g.fine.SetUVs(2, g.skinOvers);
            }
            g.fine.RecalculateBounds();
            island.near.Add(RaisedIsland.Part(island.root.transform, "Ground, fine", g.fine, material));
            var solids = new Mesh[g.solids.Length + 1];
            System.Array.Copy(g.solids, solids, g.solids.Length);
            solids[^1] = g.fine;
            g.solids = solids;
        }
        g.packed = null;
        g.packedLooks = null;
        if (g.drawn != null)
        {
            var shown = island.Of<LandShownStep.Made>();
            var pieces = new List<int[]>();
            var raising = g.squares[0].levels.Count <= OwnShapes ? null
                : g.drawn[0][0].packedLooks != null ? JoinedInParts(island, g, Joined(g, t => t.packedLooks, LayoutWithLooks, pieces))
                : JoinedInParts(island, g, Joined(g, t => t.packed, Layout, pieces));
            for (int k = 0; k < g.drawn.Length; k++)
            {
                var tile = g.drawn[k];
                var meshes = new Mesh[Mathf.Min(tile.Length, OwnShapes)];
                for (int l = 0; l < meshes.Length; l++) meshes[l] = PackedMesh($"Island, square {k + 1} of {g.drawn.Length}, {l}", tile[l].packed, tile[l].packedLooks, tile[l].tris, tile[l].bounds);
                var part = RaisedIsland.Part(island.root.transform, $"Ground {k + 1}", meshes[0], material);
                if (DrawnGround.Flat(tile[0].bounds.size.y)) part.shadowCastingMode = ShadowCastingMode.Off;
                if (island.ground == null) island.ground = part;
                island.near.Add(part);
                g.squareParts.Add(part);
                shown.Add(g.squares[k], part, meshes, g.joined, raising != null ? pieces[k] : null, true);
                if (k % SquaresAFrame == SquaresAFrame - 1) yield return null;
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

    public static void RaiseFar(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.far = RaisedIsland.MakeMesh("Island, far", g.farVerts, g.farNormals, g.farColors, g.farTris, g.farLooks, g.farOvers);
        var farGround = RaisedIsland.Part(island.root.transform, "Ground, far", g.far, island.owner.material);
        island.far.Add(farGround);
        g.farPart = farGround;
        g.farTris = null;
        g.farVerts = g.farNormals = null;
        g.farColors = null;
        g.farLooks = g.farOvers = null;
    }

    static Mesh[] Tiles(Made g)
    {
        if (g.tiles == null) return new[] { g.mesh };
        var solids = new Mesh[g.tiles.Length];
        for (int k = 0; k < solids.Length; k++)
        {
            var t = g.tiles[k];
            solids[k] = new Mesh { name = $"Island, tile {k + 1} of {solids.Length}", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
            solids[k].SetVertices(t.verts);
            solids[k].SetIndices(t.tris, MeshTopology.Triangles, 0, false);
            solids[k].bounds = g.bounds;
        }
        g.tiles = null;
        return solids;
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island) => island.Of<Made>().solids;

    public override void Collide(RaisedIsland island)
    {
        island.colliders.Clear();
        var solids = island.Of<Made>().solids;
        var on = island.ground.gameObject;
        if (solids.Length > 1)
        {
            on = new GameObject("Ground, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            on.transform.SetParent(island.ground.transform, false);
        }
        foreach (var solid in solids)
        {
            var c = on.AddComponent<MeshCollider>();
            c.sharedMesh = solid;
            island.colliders.Add(c);
        }
        island.collider = island.colliders[0];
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
