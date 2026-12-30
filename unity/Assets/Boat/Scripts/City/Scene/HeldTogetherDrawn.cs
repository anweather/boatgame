using UnityEngine;
using UnityEngine.Rendering;

// What a crowd holds, works at and eats from on the card (#607, HeldTogether): one mesh, only what has moved handed over again, drawn once for the picture and once for the shade of what throws one.
public sealed class HeldTogetherDrawn
{
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers;

    static readonly VertexAttributeDescriptor[] Corner =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
    };

    readonly HeldTogether held;
    readonly string name, kind;
    Mesh mesh;
    int room;

    public int draws, triangles;

    public HeldTogetherDrawn(HeldTogether held, string name, string kind) => (this.held, this.name, this.kind) = (held, name, kind);

    public void Draw(Material look, bool shades, int layer)
    {
        draws = triangles = 0;
        if (held.Count == 0) return;
        if (mesh == null)
        {
            mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            mesh.MarkDynamic();
        }
        bool wider = room < held.corners.Length;
        if (wider)
        {
            room = held.corners.Length;
            mesh.SetVertexBufferParams(room, Corner);
            var one = new int[room];
            for (int i = 0; i < room; i++) one[i] = i;
            mesh.SetIndexBufferParams(room, IndexFormat.UInt32);
            mesh.SetIndexBufferData(one, 0, 0, room, Quick);
            mesh.subMeshCount = 2;
        }
        int from = wider ? 0 : held.DirtyFrom, to = wider ? held.Count : held.DirtyTo;
        if (to > from) mesh.SetVertexBufferData(held.corners, from, from, to - from, 0, Quick);
        var all = Box(held.Lo, held.Hi);
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, held.Count) { bounds = Here(all), vertexCount = held.Count }, Quick);
        mesh.bounds = Here(all);
        Draw(0, held.Count, look, all, ShadowCastingMode.Off, layer);
        if (!shades || held.Casting == 0) return;
        var casts = Box(held.CastBounds.lo, held.CastBounds.hi);
        mesh.SetSubMesh(1, new SubMeshDescriptor(0, held.Casting) { bounds = Here(casts), vertexCount = held.Casting }, Quick);
        Draw(1, held.Casting, look, casts, ShadowCastingMode.ShadowsOnly, layer);
    }

    static Bounds Box(Vector3 lo, Vector3 hi) => new((lo + hi) * 0.5f, hi - lo);

    Bounds Here(Bounds world) => new(world.center - held.Middle, world.size);

    void Draw(int part, int count, Material look, Bounds box, ShadowCastingMode shadows, int layer)
    {
        var how = new RenderParams(look) { layer = layer, receiveShadows = true, shadowCastingMode = shadows, worldBounds = box };
        DrawsTold.Tell(kind, how, mesh, part, 1, box);
        Graphics.RenderMesh(how, mesh, part, Matrix4x4.Translate(held.Middle));
        draws++;
        if (part == 0) triangles += count / 3;
    }

    public void Dispose()
    {
        if (mesh != null) Object.Destroy(mesh);
        (mesh, room) = (null, 0);
    }
}
