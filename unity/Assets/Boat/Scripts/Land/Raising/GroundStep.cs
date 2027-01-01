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
        public Mesh mesh, far;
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
        public UnderfootCells cells;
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
        if (g.drawn != null) g.tris = null;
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
                if (l == 0) Celled(tile, g.bare, island.Of<UnderfootStep.Made>().gravel);
            }
            square.levels.Clear();
        });
        return drawn;
    }

    static void Celled(DrawnTile tile, UnderfootBare bare = null, GravelFine gravel = null)
    {
        var streamed = GravelFine.CellsOf(gravel);
        if (!UnderfootLook.On || tile.tris.Length == 0) return;
        if (bare != null && tile.packed is { } corners)
        {
            var at = System.Array.ConvertAll(corners, p => p.position);
            tile.cells = UnderfootCells.Sort(at, tile.tris, bare.Among(at, System.Array.ConvertAll(corners, p => p.normal), System.Array.ConvertAll(corners, p => p.color)), streamed);
            return;
        }
        tile.cells = UnderfootCells.Sort(tile.packedLooks != null ? System.Array.ConvertAll(tile.packedLooks, p => p.position) : System.Array.ConvertAll(tile.packed, p => p.position), tile.tris, null, streamed);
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

    static IEnumerable PackedInParts(Mesh mesh, DrawnTile whole, FrameTurn turn)
    {
        foreach (var _ in whole.packedLooks != null ? InParts.Cornered(mesh, LayoutWithLooks, whole.packedLooks, turn) : InParts.Cornered(mesh, Layout, whole.packed, turn)) yield return null;
        foreach (var _ in InParts.Indexed(mesh, whole.tris, whole.bounds, turn)) yield return null;
    }

    static DrawnTile SkinPacked(FineGround skin, FineSquare square, Vector4[] looks, Vector4[] overs)
    {
        var tile = new DrawnTile { tris = square.tris, bounds = new Bounds((square.lo + square.hi) * 0.5f, square.hi - square.lo), cells = square.cells };
        if (looks == null) tile.packed = System.Array.ConvertAll(square.corners, c => new Packed { position = skin.Drawn[c], normal = skin.normals[c], color = skin.colors[c] });
        else tile.packedLooks = System.Array.ConvertAll(square.corners, c => new PackedLooks { position = skin.Drawn[c], normal = skin.normals[c], color = skin.colors[c], look = looks[c], over = overs[c] });
        return tile;
    }

    static Mesh Wide(string name) => new() { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };

    static Mesh PackedMesh(string name, Packed[] packed, PackedLooks[] packedLooks, int[] tris, Bounds bounds)
    {
        var mesh = Wide(name);
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;
        int corners = Corners(mesh, packed, packedLooks);
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(tris, 0, 0, tris.Length, quick);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles) { bounds = bounds, vertexCount = corners }, quick);
        mesh.bounds = bounds;
        return mesh;
    }

    static (LandLevels of, DrawnTile[] tile) DrawnOf(GroundPoints points, GravelFine gravel, int k)
    {
        var square = points.SquareOf(k);
        if (square == null) return default;
        var bounds = new Bounds((square.of.lo + square.of.hi) * 0.5f, square.of.hi - square.of.lo);
        var tile = square.of.levels.ConvertAll(piece => new DrawnTile
        {
            tris = piece.tris,
            bounds = bounds,
            packedLooks = points.Looked ? System.Array.ConvertAll(piece.corners, c => LookedAt(square.points[c])) : null,
            packed = points.Looked ? null : System.Array.ConvertAll(piece.corners, c => new Packed { position = square.points[c].position, normal = square.points[c].normal, color = square.points[c].color }),
        }).ToArray();
        Celled(tile[0], null, gravel);
        square.of.levels.Clear();
        return (square.of, tile);
    }

    static PackedLooks LookedAt(GroundPoints.Point p) => new() { position = p.position, normal = p.normal, color = p.color, look = p.look, over = p.over };

    interface IFarShapes
    {
        int Add(LandLevels of, DrawnTile tile);
        IJoinedDrawn Drawn { get; }
        IEnumerable Raise(RaisedIsland island, Made g);
    }

    sealed class FarShapesOf<T> : IFarShapes where T : struct
    {
        readonly JoinedDrawn<T> joined;
        readonly System.Func<DrawnTile, T[]> cornersOf;

        public FarShapesOf(System.Func<DrawnTile, T[]> cornersOf, VertexAttributeDescriptor[] layout) => (joined, this.cornersOf) = (new JoinedDrawn<T>(JoinedSquare, layout), cornersOf);

        public IJoinedDrawn Drawn => joined;

        public int Add(LandLevels of, DrawnTile tile) => tile.tris.Length == 0 ? -1 : joined.Add(of.lo, of.hi, cornersOf(tile), tile.tris);

        public IEnumerable Raise(RaisedIsland island, Made g)
        {
            g.letJoinedGo = joined.Drop;
            return JoinedInParts(island, g, joined);
        }
    }

    static IEnumerable JoinedInParts<T>(RaisedIsland island, Made g, JoinedDrawn<T> joined) where T : struct
    {
        foreach (var part in joined.Raise(island.root.transform, "Ground, joined", FaceShown.Land(island)))
        {
            if (part != null)
            {
                island.near.Add(part);
                g.squareParts.Add(part);
            }
            yield return null;
        }
    }

    public const int SquaresAhead = 6, TilesAhead = 2;

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var material = FaceShown.Land(island);
        var turn = InParts.Turn();
        if (g.points != null) g.bounds = new Bounds(new Vector3(0f, (g.points.low + g.points.high) * 0.5f, 0f), new Vector3(2f * island.plan.half, g.points.high - g.points.low, 2f * island.plan.half));
        else if (g.drawn == null)
        {
            g.mesh = Wide("Island");
            foreach (var _ in PackedInParts(g.mesh, new DrawnTile { packed = g.packed, packedLooks = g.packedLooks, tris = g.tris, bounds = g.bounds }, turn)) yield return null;
        }
        int fine = g.skinSquares?.Length ?? 0;
        var skin = fine > 0 ? new MadeAhead<DrawnTile>(fine, TilesAhead, k => SkinPacked(g.skin, g.skinSquares[k], g.skinLooks, g.skinOvers)) : null;
        int cut = g.points?.Tiles ?? g.tiles?.Length ?? 0;
        var tiles = g.points != null ? new MadeAhead<GroundTiles.Tile>(cut, TilesAhead, g.points.TileOf) : null;
        g.solids = new Mesh[(cut > 0 ? cut : 1) + fine];
        if (cut == 0) g.solids[0] = g.mesh;
        for (int k = 0; k < cut; k++)
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            while (tiles is { Ready: false }) yield return null;
            var cutHere = tiles != null ? tiles.Take() : g.tiles[k];
            var solid = g.solids[k] = new Mesh { name = $"Island, tile {k + 1} of {cut}", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
            solid.SetVertices(cutHere.verts);
            foreach (var _ in InParts.Indexed(solid, cutHere.tris, g.bounds, turn)) yield return null;
        }
        g.tiles = null;
        for (int k = 0; k < fine; k++)
        {
            while (!skin.Ready) yield return null;
            var square = skin.Take();
            var mesh = g.solids[g.solids.Length - fine + k] = Wide($"Island, fine {k + 1} of {fine}");
            foreach (var _ in PackedInParts(mesh, square, turn)) yield return null;
            var part = RaisedIsland.Part(island.root.transform, $"Ground, fine {k + 1}", mesh, material);
            island.near.Add(part);
            g.squareParts.Add(part);
            UnderfootStep.Ground(island, part, mesh, square.cells);
            island.Of<LandShownStep.Made>().Add(new LandLevels(System.Array.Empty<float>()) { lo = square.bounds.min, hi = square.bounds.max }, part, new[] { mesh }, null, null, true);
        }
        g.SkinHandedOver();
        g.packed = null;
        g.packedLooks = null;
        if (g.points != null || g.drawn != null)
        {
            var shown = island.Of<LandShownStep.Made>();
            int count = g.points?.Squares ?? g.drawn.Length;
            var gravel = island.Of<UnderfootStep.Made>().gravel;
            var ahead = g.points != null ? new MadeAhead<(LandLevels of, DrawnTile[] tile)>(count, SquaresAhead, k => DrawnOf(g.points, gravel, k)) : null;
            bool looked = g.points?.Looked ?? g.drawn[0][0].packedLooks != null;
            IFarShapes far = looked ? new FarShapesOf<PackedLooks>(t => t.packedLooks, LayoutWithLooks) : new FarShapesOf<Packed>(t => t.packed, Layout);
            g.joined = far.Drawn;
            for (int k = 0; k < count; k++)
            {
                if (turn.Spent)
                {
                    yield return null;
                    turn.Again();
                }
                while (ahead is { Ready: false }) yield return null;
                var (of, tile) = ahead != null ? ahead.Take() : (g.squares[k], g.drawn[k]);
                if (g.drawn != null) g.drawn[k] = null;
                if (tile == null) continue;
                var meshes = new Mesh[Mathf.Min(tile.Length, OwnShapes)];
                for (int l = 0; l < meshes.Length; l++) meshes[l] = PackedMesh($"Island, square {k + 1} of {count}, {l}", tile[l].packed, tile[l].packedLooks, tile[l].tris, tile[l].bounds);
                var pieces = new int[tile.Length];
                for (int l = 0; l < pieces.Length; l++) pieces[l] = l < OwnShapes ? -1 : far.Add(of, tile[l]);
                var part = RaisedIsland.Part(island.root.transform, $"Ground {k + 1}", meshes[0], material);
                if (!DrawnGround.Casts(tile[0].bounds.size.y)) part.shadowCastingMode = ShadowCastingMode.Off;
                if (island.ground == null) island.ground = part;
                island.near.Add(part);
                g.squareParts.Add(part);
                UnderfootStep.Ground(island, part, meshes[0], tile[0].cells);
                shown.Add(of, part, meshes, g.joined, pieces, true);
            }
            foreach (var wait in far.Raise(island, g)) yield return wait;
            g.points = null;
            g.drawn = null;
        }
        else
        {
            var ground = RaisedIsland.Part(island.root.transform, "Ground", g.mesh, material);
            island.ground = ground;
            island.near.Add(ground);
            UnderfootStep.Ground(island, ground, g.mesh, g.cells);
        }
        island.verts = island.normals = null;
        island.colors = null;
        island.looks = island.overs = null;
        g.bare = null;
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
        var farGround = RaisedIsland.Part(island.root.transform, "Ground, far", g.far, FaceShown.Land(island));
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
                if (solid != g.mesh) RaisedIsland.Destroy(solid);
        RaisedIsland.Destroy(g.mesh);
        RaisedIsland.Destroy(g.far);
        g.letJoinedGo?.Invoke();
    }
}
