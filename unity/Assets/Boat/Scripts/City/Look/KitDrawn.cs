using System.Collections.Generic;
using UnityEngine;

// Building kit recipes drawn (C45, for C44 too): a KitMesh (one or many recipes added, each placed and turned) made into a child under the parent a skin, one mesh a look in the kit's paint for it (KitPaints, the scene's copy of the kit's looks, by KitMesh.PaintOf) coloured so it averages the look's own colour (KitMesh.ColourOf) over the paint's texture (its colour divided by the texture's mean, in linear light: the kit's bark under the bone city's kelp drew it near black), one material a look kept for every caller; solid gives each skin a mesh collider (static), else none; Post a round post from a foot to a top in a paint (T114: the city's piers, bollards and sign posts, in place of the game's kit's).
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

    static readonly Dictionary<Texture, Color> means = new();

    public static Color Under(Color wanted, Color mean)
    {
        var w = wanted.linear;
        var under = new Color(Mathf.Clamp01(w.r / Mathf.Max(mean.r, 0.02f)), Mathf.Clamp01(w.g / Mathf.Max(mean.g, 0.02f)), Mathf.Clamp01(w.b / Mathf.Max(mean.b, 0.02f)), 1f);
        return under.gamma;
    }

    public static Color MeanOf(Texture tex)
    {
        if (tex == null) return Color.white;
        if (means.TryGetValue(tex, out var known)) return known;
        const int Side = 32;
        var rt = RenderTexture.GetTemporary(Side, Side, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        var before = RenderTexture.active;
        Graphics.Blit(tex, rt);
        RenderTexture.active = rt;
        var read = new Texture2D(Side, Side, TextureFormat.RGBAFloat, false, true);
        read.ReadPixels(new Rect(0, 0, Side, Side), 0, 0);
        read.Apply();
        RenderTexture.active = before;
        RenderTexture.ReleaseTemporary(rt);
        var sum = Color.clear;
        foreach (var c in read.GetPixels()) sum += c;
        Object.Destroy(read);
        var mean = sum / (Side * Side);
        means[tex] = mean;
        return mean;
    }

    public static Transform Post(Transform parent, Vector3 foot, Vector3 top, float thick, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "Post";
        var t = go.transform;
        t.SetParent(parent, true);
        var d = top - foot;
        t.SetPositionAndRotation((foot + top) * 0.5f, d.sqrMagnitude > 1e-8f ? Quaternion.FromToRotation(Vector3.up, d.normalized) : Quaternion.identity);
        t.localScale = new Vector3(thick, d.magnitude * 0.5f, thick);
        if (material != null) go.GetComponent<MeshRenderer>().sharedMaterial = material;
        return t;
    }

    public static Material Material(string look)
    {
        if (materials.TryGetValue(look, out var known) && known != null) return known;
        var from = KitPaints.Of(KitMesh.PaintOf(look)) ?? KitPaints.Of("Stone");
        if (from == null) return null;
        var mat = new Material(from) { name = from.name + " (" + look + ")" };
        mat.SetColor("_BaseColor", Under(KitMesh.ColourOf(look), MeanOf(from.GetTexture("_BaseMap"))));
        materials[look] = mat;
        return mat;
    }
}
