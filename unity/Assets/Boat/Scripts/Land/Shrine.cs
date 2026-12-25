using System.Collections.Generic;
using UnityEngine;

// The shrine at the top of the home island (B81; GLOSSARY: shrine), where the hill path ends: a low platform of
// dry-laid stone with a standing stone on it, two carved posts before it under a beam, and offerings on the
// ground at its foot (shells, small carved figures, a few smooth stones). It faces east, the sunrise and the
// open sea. Made from numbers like the rest of the land, its stones' sizes and the offerings' places from the
// world's seed (D2); solid to walk into, no words and nothing to do: a place to stand. Drawn in the building kit's
// looks in an island's theme (B233: stone, fresh wood, log and shell; the forest island's old shrine passes Forest).
public static class Shrine
{
    static Mesh Make(ShrineShapes s, string name)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(s.verts);
        mesh.SetNormals(s.normals);
        mesh.SetUVs(0, s.uvs);
        mesh.SetTriangles(s.tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    public static GameObject Make(HillPath path, int seed, KitTheme theme = KitTheme.Home)
    {
        if (path == null) return null;
        var root = new GameObject("Shrine") { hideFlags = HideFlags.DontSave };
        root.transform.SetPositionAndRotation(path.top + Vector3.down * 0.06f, Quaternion.Euler(0f, 90f, 0f));
        var stones = new ShrineShapes();
        var timber = new ShrineShapes();
        var carved = new ShrineShapes();
        var shells = new ShrineShapes();
        var feet = new List<Vector3>();
        ShrineShape.Lay(seed, stones, timber, carved, shells, feet);
        foreach (var foot in feet)
        {
            var post = new GameObject("Carved post");
            post.transform.SetParent(root.transform, false);
            post.transform.localPosition = foot + Vector3.up * (ShrineShape.PostHeight * 0.5f);
            var solid = post.AddComponent<CapsuleCollider>();
            solid.radius = 0.17f;
            solid.height = ShrineShape.PostHeight + 0.4f;
        }

        var renderers = new List<Renderer>
        {
            Part(root.transform, "Stones", Make(stones, "Shrine stones"), BuildingKit.Of(KitLook.Stone, theme)),
            Part(root.transform, "Beams", Make(timber, "Shrine beams"), BuildingKit.Of(KitLook.FreshPlank, theme)),
            Part(root.transform, "Carvings", Make(carved, "Shrine carvings"), BuildingKit.Of(KitLook.Log, theme)),
        };
        var shellPart = Part(root.transform, "Shells", Make(shells, "Shrine shells"), BuildingKit.Of(KitLook.Shell, theme));
        shellPart.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderers.Add(shellPart);

        var platform = new GameObject("Platform");
        platform.transform.SetParent(root.transform, false);
        platform.transform.localPosition = new Vector3(0f, ShrineShape.High * 0.5f, 0f);
        platform.AddComponent<BoxCollider>().size = new Vector3(ShrineShape.Wide, ShrineShape.High + 0.1f, ShrineShape.Deep);
        var standing = new GameObject("Standing stone");
        standing.transform.SetParent(root.transform, false);
        standing.transform.localPosition = new Vector3(0f, ShrineShape.High + 0.9f, -ShrineShape.Deep * 0.2f);
        standing.AddComponent<BoxCollider>().size = new Vector3(0.7f, 1.8f, 0.42f);

        var lod = root.AddComponent<LODGroup>();
        lod.SetLODs(new[] { new LOD(0.006f, renderers.ToArray()) });
        lod.RecalculateBounds();
        return root;
    }

    static MeshRenderer Part(Transform parent, string name, Mesh mesh, Material material)
    {
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var draw = go.AddComponent<MeshRenderer>();
        draw.sharedMaterial = material;
        return draw;
    }
}
