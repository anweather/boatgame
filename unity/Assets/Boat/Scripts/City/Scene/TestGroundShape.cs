using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The corners of something on the test ground as they are laid, made one mesh when all are (Drawn): never saved.
public sealed class TestGroundShape
{
    public readonly List<Vector3> v = new(), n = new();
    public readonly List<Vector2> uv = new();
    public readonly List<int> tri = new();

    public Mesh Drawn(string name) => Drawn(name, v, n, uv, tri);

    public static Mesh Drawn(string name, List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> tri)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(v);
        mesh.SetNormals(n);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(tri, 0);
        mesh.RecalculateBounds();
        return mesh;
    }
}
