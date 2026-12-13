using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Building-kit parts drawn under a boat's transform (C175): ShipMesh gathers them a look at a time and each look is drawn in that look's material from the scene's kit, as the ship's are (ShipLook); with no kit in the scene a fallback material stands in.
public static class PartsDrawn
{
    public static Transform Draw(Transform parent, string name, IEnumerable<ShipParts.Part> parts, Material fallback)
    {
        var root = new GameObject(name).transform;
        root.SetParent(parent, false);
        foreach (var (key, piece) in ShipMesh.Build(parts))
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
            var material = BuildingKit.Of(key.look, KitTheme.Home, key.wet);
            go.AddComponent<MeshRenderer>().sharedMaterial = material != null ? material : fallback;
        }
        return root;
    }
}
