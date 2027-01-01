using UnityEngine;
using UnityEngine.Rendering;

// What a crowd holds, works at and eats from on the card (#607, HeldTogether): one mesh, only what has moved handed over again, drawn once for the picture and once for the shade of what throws one, each from corners' numbers of its own, for Unity warns each frame of two parts that share them.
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

    public void Draw(Material look, int layer)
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
            var twice = new int[room * 2];
            for (int i = 0; i < twice.Length; i++) twice[i] = i % room;
            mesh.SetIndexBufferParams(twice.Length, IndexFormat.UInt32);
            mesh.SetIndexBufferData(twice, 0, 0, twice.Length, Quick);
            mesh.subMeshCount = 0;
            mesh.subMeshCount = 2;
        }
        int first = wider ? 0 : held.DirtyFrom, to = wider ? held.Count : held.DirtyTo;
        if (to > first) mesh.SetVertexBufferData(held.corners, first, first, to - first, 0, Quick);
        var all = Box(held.Bounds);
        var casts = Box(held.CastBounds);
        if (held.Count > held.Unseen) Draw(0, held.Unseen, held.Count - held.Unseen, look, all, ShadowCastingMode.Off, layer);
        if (held.Casting > 0) Draw(1, 0, held.Casting, look, casts, ShadowCastingMode.ShadowsOnly, layer);
    }

    static Bounds Box((Vector3 lo, Vector3 hi) of) => new((of.lo + of.hi) * 0.5f, of.hi - of.lo);

    Bounds Here(Bounds world) => new(world.center - held.Middle, world.size);

    void Draw(int part, int from, int count, Material look, Bounds box, ShadowCastingMode shadows, int layer)
    {
        mesh.SetSubMesh(part, new SubMeshDescriptor(part * room + from, count) { bounds = Here(box), firstVertex = from, vertexCount = count }, Quick);
        if (draws == 0) mesh.bounds = Here(box);
        else
        {
            var both = mesh.bounds;
            both.Encapsulate(Here(box));
            mesh.bounds = both;
        }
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
