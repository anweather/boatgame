using System.Collections.Generic;
using UnityEngine;

// Building kit recipes drawn (C45, for C44 too): a KitMesh (one or many recipes added, each placed and turned) made into a child under the parent a skin, one mesh a look in the kit's paint for it (BuildingKit's look, KitMesh.PaintOf) coloured the look's own colour (KitMesh.ColourOf), one material a look kept for every caller; solid gives each skin a mesh collider (static), else none.
public static class KitDrawn
{
    static readonly Dictionary<string, Material> materials = new();

    public static Transform Draw(Transform parent, string name, KitMesh mesh, bool solid)
    {
        var root = new GameObject(name).transform;
        root.SetParent(parent, false);
        foreach (var k in mesh.skins)
        {
            if (k.vertices.Count == 0) continue;
            var go = new GameObject(k.look);
            go.transform.SetParent(root, false);
            var m = new Mesh { name = name + ", " + k.look, indexFormat = k.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(k.vertices);
            m.SetNormals(k.normals);
            m.SetTriangles(k.triangles, 0);
            m.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = m;
            go.AddComponent<MeshRenderer>().sharedMaterial = Material(k.look);
            if (solid) go.AddComponent<MeshCollider>().sharedMesh = m;
        }
        return root;
    }

    public static Material Material(string look)
    {
        if (materials.TryGetValue(look, out var known) && known != null) return known;
        var kit = BuildingKit.Instance;
        var paint = System.Enum.TryParse<KitLook>(KitMesh.PaintOf(look), out var p) ? p : KitLook.Stone;
        var from = kit != null && kit.looks.Length > (int)paint ? kit.looks[(int)paint] : null;
        if (from == null) return null;
        var mat = new Material(from) { name = from.name + " (" + look + ")" };
        mat.SetColor("_BaseColor", KitMesh.ColourOf(look));
        materials[look] = mat;
        return mat;
    }
}
