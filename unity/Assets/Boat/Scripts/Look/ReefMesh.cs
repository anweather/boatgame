using UnityEngine;

// A patch of reef's shape (ReefShape) made into a mesh, a step at a time so no frame holds it all.
public static class ReefMesh
{
    public static Mesh Build(this ReefShape shape, string name)
    {
        Mesh mesh = null;
        var steps = shape.Building(name, m => mesh = m);
        while (steps.MoveNext()) { }
        return mesh;
    }

    public static System.Collections.IEnumerator Building(this ReefShape shape, string name, System.Action<Mesh> made)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        made(mesh);
        mesh.SetVertices(shape.verts);
        mesh.SetColors(shape.colors);
        mesh.SetUVs(0, shape.sway);
        yield return null;
        mesh.SetTriangles(shape.tris, 0);
        yield return null;
        mesh.RecalculateNormals();
        yield return null;
        mesh.RecalculateBounds();
        var b = mesh.bounds;
        b.Expand(ReefShape.SwaysOut);
        mesh.bounds = b;
    }
}
