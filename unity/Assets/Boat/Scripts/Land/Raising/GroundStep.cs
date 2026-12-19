using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// An island's ground (T79): its heights, colours and looks worked out off the main thread with its vertices packed there as the mesh holds them, so raising it on the main thread is one copy into the mesh.
public sealed class GroundStep : RaisingStep
{
    public sealed class Made
    {
        public int[] tris, farTris;
        public Packed[] packed;
        public PackedLooks[] packedLooks;
        public Bounds bounds;
        public Vector3[] farVerts, farNormals;
        public Color[] farColors;
        public Vector4[] farLooks, farOvers;
        public GroundTiles.Tile[] tiles;
        public DrawnTile[] drawn;
        public Mesh[] drawnMeshes;
        public Mesh[] solids;
        public Mesh mesh, far, fine;
        public Renderer farPart;
        public FineGround skin;
    }

    public sealed class DrawnTile
    {
        public Packed[] packed;
        public PackedLooks[] packedLooks;
        public int[] tris;
        public Bounds bounds;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Packed
    {
        public Vector3 position, normal;
        public Color color;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PackedLooks
    {
        public Vector3 position, normal;
        public Color color;
        public Vector4 look, over;
    }

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
    };

    static readonly VertexAttributeDescriptor[] LayoutWithLooks =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4),
    };

    public override int MakeOrder => 0;
    public override int RaiseOrder => 0;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        int n = Islands.GridPoints(plan, out float step);
        island.n = n;
        island.step = step;
        island.heights = new float[n * n];
        island.verts = new Vector3[n * n];
        island.normals = new Vector3[n * n];
        island.colors = new Color[n * n];
        var made = plan.made;
        var areasOf = IslandPlan.FineAreasOf;
        var laying = areasOf == null ? null : System.Threading.Tasks.Task.Run(() => areasOf(plan));
        island.looks = made != null ? new Vector4[n * n] : null;
        island.overs = made != null ? new Vector4[n * n] : null;
        void Row(int j)
        {
            for (int i = 0; i < n; i++)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                float h = plan.Shape(plan.centre + local, out float coral, out float rock, out _);
                island.heights[j * n + i] = h;
                island.verts[j * n + i] = new Vector3(local.x, h, local.y);
                island.colors[j * n + i] = new Color(coral, rock, 0f, 1f);
                if (made == null) continue;
                island.looks[j * n + i] = MadeLooks.Drawn(made, local, out bool water, out island.overs[j * n + i]);
                if (water) island.colors[j * n + i].a = 0f;
            }
        }
        if (made == null) GridRows.Each(n, Row);
        else for (int j = 0; j < n; j++) Row(j);
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) island.normals[j * n + i] = GrassPlan.GroundNormal(island.heights, n, step, i, j);
        });
        var g = island.Of<Made>();
        var areas = laying?.Result;
        g.skin = areas != null && areas.Count > 0 ? FineGround.Of(areas, island.heights, island.colors, n, step, plan.half, plan.centre, plan.DrawnFine) : null;
        if (g.skin != null && !g.skin.Any) g.skin = null;
        island.fine = g.skin;
        System.Func<int, int, bool> fineHole = g.skin == null ? null : g.skin.Holds;
        var cliffHole = CliffsStep.Hole(island);
        System.Func<int, int, bool> hole = cliffHole == null ? fineHole : fineHole == null ? cliffHole : (i, j) => fineHole(i, j) || cliffHole(i, j);
        island.colorBytes = new Color32[n * n];
        for (int k = 0; k < n * n; k++) island.colorBytes[k] = island.colors[k];
        g.tris = GroundTiles.Grid(n, n, hole);
        g.tiles = GroundTiles.Across(n) > 1 ? GroundTiles.Cut(island.verts, n, hole) : null;
        Pack(island, g);
        g.drawn = Drawn(island, g, hole);
        island.layers = GroundLayers.Make(island.heights, n, step, plan.half, GroundLayers.WeatherFrom(island.worldSeed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan));
        int m = (n - 1) / 4 + 1;
        g.farVerts = new Vector3[m * m];
        g.farNormals = new Vector3[m * m];
        g.farColors = new Color[m * m];
        g.farLooks = made != null ? new Vector4[m * m] : null;
        g.farOvers = made != null ? new Vector4[m * m] : null;
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                int from = j * 4 * n + i * 4;
                g.farVerts[j * m + i] = island.verts[from];
                g.farNormals[j * m + i] = island.normals[from];
                g.farColors[j * m + i] = island.colors[from];
                if (made == null) continue;
                g.farLooks[j * m + i] = island.looks[from];
                g.farOvers[j * m + i] = new Vector4(0f, 0f, 0f, island.overs[from].w);
            }
        g.farTris = GroundTiles.Grid(m, m);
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

    static DrawnTile[] Drawn(RaisedIsland island, Made g, System.Func<int, int, bool> hole)
    {
        int n = island.n;
        if (GroundTiles.Across(n) <= 1) return null;
        int across = DrawnGround.Across(n);
        var drawn = new DrawnTile[across * across];
        GridRows.Each(across * across, k =>
        {
            var (i0, i1) = DrawnGround.Span(n, k % across);
            var (j0, j1) = DrawnGround.Span(n, k / across);
            int w = i1 - i0 + 1, h = j1 - j0 + 1;
            var t = new DrawnTile { tris = GroundTiles.Grid(w, h, hole == null ? null : (i, j) => hole(i0 + i, j0 + j)) };
            if (g.packedLooks != null) t.packedLooks = new PackedLooks[w * h];
            else t.packed = new Packed[w * h];
            var low = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
            var high = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    int from = (j0 + j) * n + i0 + i, to = j * w + i;
                    Vector3 at;
                    if (t.packedLooks != null)
                    {
                        t.packedLooks[to] = g.packedLooks[from];
                        at = g.packedLooks[from].position;
                    }
                    else
                    {
                        t.packed[to] = g.packed[from];
                        at = g.packed[from].position;
                    }
                    low = Vector3.Min(low, at);
                    high = Vector3.Max(high, at);
                }
            t.bounds = new Bounds((low + high) * 0.5f, high - low);
            drawn[k] = t;
        });
        g.packed = null;
        g.packedLooks = null;
        return drawn;
    }

    static Mesh PackedMesh(string name, Made g) => PackedMesh(name, g.packed, g.packedLooks, g.tris, g.bounds);

    static Mesh PackedMesh(string name, Packed[] packed, PackedLooks[] packedLooks, int[] tris, Bounds bounds)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;
        if (packedLooks != null)
        {
            mesh.SetVertexBufferParams(packedLooks.Length, LayoutWithLooks);
            mesh.SetVertexBufferData(packedLooks, 0, 0, packedLooks.Length, 0, quick);
        }
        else
        {
            mesh.SetVertexBufferParams(packed.Length, Layout);
            mesh.SetVertexBufferData(packed, 0, 0, packed.Length, 0, quick);
        }
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(tris, 0, 0, tris.Length, quick);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles) { bounds = bounds, vertexCount = packed != null ? packed.Length : packedLooks.Length }, quick);
        mesh.bounds = bounds;
        return mesh;
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var material = island.owner.material;
        if (g.drawn == null) g.mesh = PackedMesh("Island", g);
        g.solids = Tiles(g);
        if (g.skin != null)
        {
            g.fine = RaisedIsland.MakeMesh("Island, fine", g.skin.verts, g.skin.normals, g.skin.colors, g.skin.tris);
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
            g.drawnMeshes = new Mesh[g.drawn.Length];
            for (int k = 0; k < g.drawn.Length; k++)
            {
                var t = g.drawn[k];
                g.drawnMeshes[k] = PackedMesh($"Island, drawn {k + 1} of {g.drawn.Length}", t.packed, t.packedLooks, t.tris, t.bounds);
                var part = RaisedIsland.Part(island.root.transform, $"Ground {k + 1}", g.drawnMeshes[k], material);
                if (DrawnGround.Flat(t.bounds.size.y)) part.shadowCastingMode = ShadowCastingMode.Off;
                if (island.ground == null) island.ground = part;
                island.near.Add(part);
            }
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
        if (g.drawnMeshes != null)
            foreach (var m in g.drawnMeshes) RaisedIsland.Destroy(m);
        RaisedIsland.Destroy(g.fine);
        RaisedIsland.Destroy(g.far);
    }
}
