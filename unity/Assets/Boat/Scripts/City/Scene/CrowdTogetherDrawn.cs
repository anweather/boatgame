using UnityEngine;
using UnityEngine.Rendering;

// A crowd's one mesh on the card (#607, CrowdTogether): its corners handed over once a slot, its triangles when who is seen has changed, everybody's rows each frame as a small picture the shader reads (_CrowdRows), and one draw a set. What it draws has no form for many at once, so nothing of it can be left out of a build but by its look, which is a file (Resources/Crowd person and those beside it).
public sealed class CrowdTogetherDrawn
{
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers;
    static readonly int rowsId = Shader.PropertyToID("_CrowdRows");

    static readonly VertexAttributeDescriptor[] Body =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 4), new(VertexAttribute.TexCoord4, VertexAttributeFormat.Float32, 4),
    };

    static readonly VertexAttributeDescriptor[] Faced =
    {
        Body[0], Body[1], Body[2], Body[3], Body[4],
        new(VertexAttribute.TexCoord5, VertexAttributeFormat.Float32, 4, 1), new(VertexAttribute.TexCoord6, VertexAttributeFormat.Float32, 4, 1), new(VertexAttribute.TexCoord7, VertexAttributeFormat.Float32, 4, 1),
    };

    readonly CrowdTogether crowd;
    readonly string name, kind;
    readonly bool faces;
    CrowdCorner[] corners = new CrowdCorner[4096];
    CrowdFaceCorner[] face = new CrowdFaceCorner[0];
    Mesh mesh;
    Texture2D rows;
    readonly SubMeshDescriptor[] parts = new SubMeshDescriptor[CrowdTogether.Sets];
    int indices;

    public int draws, triangles;

    public CrowdTogetherDrawn(CrowdTogether crowd, string name, string kind, bool faces = false) => (this.crowd, this.name, this.kind, this.faces) = (crowd, name, kind, faces);

    public void Hand()
    {
        draws = triangles = 0;
        if (crowd.Slots == 0) return;
        Rows();
        if (!crowd.Changed) return;
        if (mesh == null)
        {
            mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            mesh.MarkDynamic();
        }
        if (crowd.Anew)
        {
            mesh.SetVertexBufferParams(crowd.Room, faces ? Faced : Body);
            for (int slot = 0; slot < crowd.Slots; slot++) Corner(slot);
        }
        else
            foreach (int slot in crowd.Fresh) Corner(slot);
        crowd.Handed();
        if (crowd.Indices > indices) mesh.SetIndexBufferParams(indices = Mathf.Max(crowd.Indices, indices * 2), IndexFormat.UInt32);
        mesh.SetIndexBufferData(crowd.triangles, 0, 0, crowd.Indices, Quick);
        for (int k = 0; k < parts.Length; k++)
        {
            var (from, count) = crowd.Drawn((CrowdSet)k);
            parts[k] = new SubMeshDescriptor(count == 0 ? 0 : from, count) { bounds = Box((CrowdSet)k), firstVertex = 0, vertexCount = crowd.Corners };
        }
        mesh.SetSubMeshes(parts, Quick);
    }

    Bounds Box(CrowdSet set)
    {
        var (lo, hi) = crowd.Bounds(set);
        return new Bounds((lo + hi) * 0.5f, hi - lo);
    }

    void Corner(int slot)
    {
        var (start, count) = crowd.Laid(slot);
        if (corners.Length < count) corners = new CrowdCorner[count * 2];
        crowd.Corner(slot, corners);
        mesh.SetVertexBufferData(corners, 0, start, count, 0, Quick);
        if (!faces) return;
        if (face.Length < count) face = new CrowdFaceCorner[count * 2];
        crowd.Face(slot, face);
        mesh.SetVertexBufferData(face, 0, start, count, 1, Quick);
    }

    void Rows()
    {
        if (rows == null || rows.height != crowd.Rows)
        {
            if (rows != null) Object.Destroy(rows);
            rows = new Texture2D(CrowdRow.Texels, crowd.Rows, TextureFormat.RGBAFloat, false, true) { name = name + ", a row each", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        }
        rows.SetPixelData(crowd.rows, 0);
        rows.Apply(false, false);
    }

    public void Draw(CrowdSet set, Material look, ShadowCastingMode shadows, int layer)
    {
        int count = crowd.Drawn(set).count;
        if (count == 0 || look == null) return;
        var box = Box(set);
        mesh.bounds = Whole();
        look.SetTexture(rowsId, rows);
        var how = new RenderParams(look) { layer = layer, receiveShadows = true, shadowCastingMode = shadows, worldBounds = box };
        DrawsTold.Tell(kind, how, mesh, (int)set, 1, box);
        Graphics.RenderMesh(how, mesh, (int)set, Matrix4x4.identity);
        draws++;
        if (shadows != ShadowCastingMode.ShadowsOnly) triangles += count / 3;
    }

    public void Shades(Material look, int layer)
    {
        for (int k = 0; k < CrowdTogether.Shades; k++) Draw((CrowdSet)(CrowdTogether.FirstShade + k), look, ShadowCastingMode.ShadowsOnly, layer);
    }

    Bounds Whole()
    {
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        for (int k = 0; k < CrowdTogether.Sets; k++)
        {
            if (crowd.Drawn((CrowdSet)k).count == 0) continue;
            var (a, b) = crowd.Bounds((CrowdSet)k);
            (lo, hi) = (Vector3.Min(lo, a), Vector3.Max(hi, b));
        }
        return new Bounds((lo + hi) * 0.5f, hi - lo);
    }

    public void Dispose()
    {
        if (mesh != null) Object.Destroy(mesh);
        if (rows != null) Object.Destroy(rows);
        (mesh, rows) = (null, null);
    }
}
