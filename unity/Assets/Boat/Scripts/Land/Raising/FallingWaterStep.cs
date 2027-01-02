using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// Falling water in strands (#1707) in Unity: an island's strands, mist and pool put on the graphics card once, and drawn by Boat/Falling Water on the world's clock and in the wind at sea, only while the island is shown and they are in the eye's view; past MistWithin its mist is left out, and an island with no fall handed in costs nothing.
public sealed partial class FallingWaterStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh pool, falling, mist;
        public Vector4 facing;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Corner
    {
        public Vector3 at, run;
        public Vector4 along, own;
    }

    public const string Look = "Falling water";
    const float Leans = 14f, WetWithin = 160f;
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds;

    static readonly int WindId = Shader.PropertyToID("_FallsWind"), FacingId = Shader.PropertyToID("_FallsFacing");

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4),
    };

    readonly Plane[] seen = new Plane[6];
    MaterialPropertyBlock block;
    Material pool, falling, mist;

    public static Material Kind(Material from, string keyword, int after)
    {
        var m = new Material(from) { hideFlags = HideFlags.DontSave, renderQueue = (int)RenderQueue.Transparent + after };
        if (keyword != null) m.EnableKeyword(keyword);
        return m;
    }

    public static Mesh MeshOf(string name, FallPiece from)
    {
        var corners = new Corner[from.corners.Count];
        for (int k = 0; k < corners.Length; k++) corners[k] = new Corner { at = from.corners[k].at, run = from.corners[k].run, along = from.corners[k].along, own = from.corners[k].own };
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertexBufferParams(corners.Length, Layout);
        mesh.SetVertexBufferData(corners, 0, 0, corners.Length, 0, Quick);
        mesh.SetTriangles(from.tris, 0, false);
        var bounds = new Bounds();
        bounds.SetMinMax(from.lo - Vector3.one * Leans, from.hi + Vector3.one * Leans);
        mesh.bounds = bounds;
        mesh.UploadMeshData(true);
        return mesh;
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.water == null) return;
        if (falling == null && Resources.Load<Material>(Look) is { } look)
        {
            pool = Kind(look, "_POOL", 0);
            falling = Kind(look, null, 1);
            mist = Kind(look, "_MIST", 2);
        }
        g.pool = MeshOf("Fall's pool", g.water.pool);
        g.falling = MeshOf("Fall's strands", g.water.falling);
        g.mist = MeshOf("Fall's mist", g.water.mist);
        g.facing = new Vector4(g.place.way.x, g.place.way.y, 0f, 0f);
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (Hidden || !island.shown || g.falling == null || falling == null || island.root == null) return;
        var m = island.root.transform.localToWorldMatrix;
        float away = (eye.transform.position - m.MultiplyPoint3x4(g.water.lands)).magnitude;
        if (away > DrawnWithin) return;
        GeometryUtility.CalculateFrustumPlanes(eye, seen);
        var bounds = g.falling.bounds;
        bounds.Encapsulate(g.mist.bounds);
        bounds.Encapsulate(g.pool.bounds);
        bounds.center = m.MultiplyPoint3x4(bounds.center);
        bounds.Expand(Leans);
        if (!GeometryUtility.TestPlanesAABB(seen, bounds)) return;
        block ??= new MaterialPropertyBlock();
        var wind = SeaInScene.Handed.WindAt(m.MultiplyPoint3x4(g.water.lands));
        block.SetVector(WindId, new Vector4(wind.x, wind.z, 0f, (float)(GameClock.Now % 3600.0)));
        var sun = RenderSettings.sun;
        block.SetVector(FacingId, new Vector4(g.facing.x, g.facing.y, m.m13 + FallingWater.ShadedTo(g.water.shade, sun != null ? -sun.transform.forward : Vector3.up), 0f));
        Graphics.DrawMesh(g.pool, m, pool, 0, eye, 0, block, false, false);
        Graphics.DrawMesh(g.falling, m, falling, 0, eye, 0, block, false, false);
        if (away < MistWithin) Graphics.DrawMesh(g.mist, m, mist, 0, eye, 0, block, false, false);
    }

    public static float WetAt(Vector3 at)
    {
        if (Hidden || Islands.Instance == null) return 0f;
        float most = 0f;
        foreach (var island in Islands.Instance.Raised)
        {
            if (island.Of<Made>().water is not { } water || island.root == null) continue;
            var p = at - island.root.transform.position;
            if ((p - water.lands).sqrMagnitude > WetWithin * WetWithin) continue;
            var wind = SeaInScene.Handed.WindAt(at);
            most = Mathf.Max(most, water.WetAt(p, new Vector2(wind.x, wind.z)));
        }
        return most;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var mesh in new[] { g.pool, g.falling, g.mist }) RaisedIsland.Destroy(mesh);
        g.pool = g.falling = g.mist = null;
    }
}
