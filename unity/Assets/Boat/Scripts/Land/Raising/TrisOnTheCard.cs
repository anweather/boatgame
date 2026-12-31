using UnityEngine;
using UnityEngine.Rendering;

// A mesh whose triangles are written again as one walks, without a second copy of it in main memory (582): its corners never change, yet it stayed readable for the sake of the list of triangles, and home's joined rocks and ground were kept twice. The list is written straight into the card's own buffer. Whether this Unity and this card take that is tried once, on four corners, by writing a list and reading it back; where they do not, such a mesh stays readable as before. The log says which.
public static class TrisOnTheCard
{
    public const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

    enum Known : byte { Untried, Taken, Refused }

    static readonly Known[] known = new Known[1];

    public static bool Works
    {
        get
        {
            if (known[0] != Known.Untried) return known[0] == Known.Taken;
            known[0] = Tried() ? Known.Taken : Known.Refused;
            Debug.Log("JOINED meshes " + (known[0] == Known.Taken ? "keep no copy in main memory" : "stay readable: this card's list of triangles could not be written alone"));
            return known[0] == Known.Taken;
        }
    }

    static bool Tried()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return false;
        var mesh = new Mesh { name = "Four corners tried", hideFlags = HideFlags.DontSave };
        try
        {
            mesh.SetVertices(new[] { Vector3.zero, Vector3.up, Vector3.right, Vector3.one });
            Roomed(mesh, 6);
            int[] asked = { 0, 1, 2, 2, 1, 3 }, back = new int[6];
            Write(mesh, asked, 6, 4, new Bounds(Vector3.zero, Vector3.one));
            using var list = mesh.GetIndexBuffer();
            list.GetData(back);
            return !mesh.isReadable && mesh.GetSubMesh(0).indexCount == 6 && System.Linq.Enumerable.SequenceEqual(asked, back);
        }
        catch (System.Exception)
        {
            return false;
        }
        finally
        {
            RaisedIsland.Destroy(mesh);
        }
    }

    public static void Roomed(Mesh mesh, int most)
    {
        mesh.SetIndexBufferParams(most, IndexFormat.UInt32);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, 0, MeshTopology.Triangles), Quick);
        mesh.UploadMeshData(true);
    }

    public static void Write(Mesh mesh, int[] tris, int count, int corners, Bounds bounds)
    {
        using (var list = mesh.GetIndexBuffer()) list.SetData(tris, 0, 0, count);
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, count, MeshTopology.Triangles) { bounds = bounds, vertexCount = corners }, Quick);
        mesh.bounds = bounds;
    }
}
