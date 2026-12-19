using System.Collections.Generic;
using UnityEngine;

// The main-memory copy a mesh the game makes keeps beside the one on the graphics card (experiment #1278, X50): once a
// thing is drawn and its colliders are made, the meshes nothing reads back let that copy go (Mesh.UploadMeshData), and
// a mesh a collider uses, a script writes again (Rewritten) or a caller keeps is left readable.
public static class MeshCopies
{
    static readonly HashSet<Mesh> rewritten = new();

    public static void Rewritten(Mesh mesh)
    {
        if (mesh != null) rewritten.Add(mesh);
    }

    public static bool LetGo(Mesh mesh)
    {
        if (mesh == null || !mesh.isReadable || rewritten.Contains(mesh)) return false;
        mesh.UploadMeshData(true);
        return true;
    }

    public static int LetGo(Transform under, ICollection<Mesh> kept = null)
    {
        if (under == null) return 0;
        rewritten.RemoveWhere(m => m == null);
        var solid = new HashSet<Mesh>();
        foreach (var c in under.GetComponentsInChildren<MeshCollider>(true))
            if (c.sharedMesh != null) solid.Add(c.sharedMesh);
        int let = 0;
        foreach (var f in under.GetComponentsInChildren<MeshFilter>(true))
        {
            var m = f.sharedMesh;
            if (m == null || solid.Contains(m) || (kept != null && kept.Contains(m))) continue;
            if (LetGo(m)) let++;
        }
        return let;
    }
}
