using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Building-kit parts drawn under a transform (C175; R41 moved it down from the boats): PartsMesh gathers them a look at a time (or the caller hands in its pieces, as the boats do from ShipMesh.Build) and each look is drawn in that look's material from the material library's face, as the ship's are (ShipLook); with no material for it a fallback stands in. The meshes go with what they were made for (OwnMeshes).
public static class PartsDrawn
{
    public static Transform Draw(Transform parent, string name, IEnumerable<BuiltParts.Part> parts, Material fallback) => Draw(parent, name, PartsMesh.Build(parts), fallback);

    public static Transform Draw(Transform parent, string name, SortedDictionary<(KitLook look, bool wet), PartsMesh.Piece> pieces, Material fallback)
    {
        var root = new GameObject(name).transform;
        root.SetParent(parent, false);
        var own = new OwnMeshes.Set();
        foreach (var (key, piece) in pieces)
        {
            var go = new GameObject($"{name} {key.look}");
            go.transform.SetParent(root, false);
            var mesh = new Mesh { name = $"{name} {key.look}", indexFormat = piece.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(piece.vertices);
            mesh.SetNormals(piece.normals);
            mesh.SetUVs(0, piece.uvs);
            mesh.SetTriangles(piece.triangles, 0);
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            own.Add(mesh);
            var material = MaterialFaces.Materials.For(key.look, KitTheme.Home, key.wet);
            go.AddComponent<MeshRenderer>().sharedMaterial = material != null ? material : fallback;
        }
        OwnMeshes.Wear(root, own);
        return root;
    }
}
