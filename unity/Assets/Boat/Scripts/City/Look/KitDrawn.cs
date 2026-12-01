using System.Collections.Generic;
using UnityEngine;

// Building kit recipes drawn (C45, for C44 too): a KitMesh (one or many recipes added, each placed and turned) made into a child under the parent a skin, one mesh a look in the kit's paint for it (KitPaints, the scene's copy of the kit's looks, by KitMesh.PaintOf) coloured so it averages the look's own colour (KitMesh.ColourOf) over the paint's texture (its colour divided by the texture's mean, in linear light: the kit's bark under the bone city's kelp drew it near black), one material a look kept for every caller; a look drawn indoors (C66) in its own colour, its renderer carrying its shade in its rendering layers (IndoorLayer) for the kit's shader to light it as its room is (KitIndoors.hlsl), the indoor globals' reaches set with the first material; solid gives each skin a mesh collider (static), else none; Paletted (F47, a city's plain and block levels) a KitMesh as one mesh in one material, each look's corners pointing at its colour (KitMesh.ColourOf) in a palette texture a texel a look (the kit's stone with no maps, PaletteSize looks), so a tile at distance is one draw, its colours the averages the near looks are drawn to; Post a round post from a foot to a top in a paint (T114: the city's piers, bollards and sign posts, in place of the game's kit's).
public static class KitDrawn
{
    static readonly Dictionary<string, Material> materials = new();

    public static Transform Draw(Transform parent, string name, KitMesh mesh, bool solid)
    {
        var root = Root(parent, name);
        foreach (var k in mesh.skins) Skin(root, name, k, solid);
        return root;
    }

    public static Transform Root(Transform parent, string name)
    {
        var root = new GameObject(name).transform;
        root.SetParent(parent, false);
        return root;
    }

    public static MeshRenderer Skin(Transform root, string name, KitMesh.Skin k, bool solid)
    {
        if (k.vertices.Count == 0) return null;
        var go = new GameObject(k.look);
        go.transform.SetParent(root, false);
        var m = new Mesh { name = name + ", " + k.look, indexFormat = k.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(k.vertices);
        m.SetNormals(k.normals);
        m.SetTriangles(k.triangles, 0);
        m.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = Material(k.look);
        if (k.look.EndsWith(KitMesh.Indoors)) drawn.renderingLayerMask = IndoorLayer(k.look);
        if (solid) go.AddComponent<MeshCollider>().sharedMesh = m;
        return drawn;
    }

    static readonly Dictionary<Texture, Color> means = new();

    public const uint IndoorNear = 1u << 8, IndoorFar = 1u << 9, IndoorFarthest = 1u << 10, UnlitByLamps = 1u << 1;
    public const float DeepestSky = 0.025f, DoorReach = 1.4f, FireReach = 0.85f, LampReach = 0.75f, DoorLight = 1.8f, GlowReach = 4.5f, GlowShare = 0.6f, GlowMost = 1f;

    public static uint IndoorLayer(string look)
    {
        float shade = KitMesh.ShadeOf(look);
        return UnlitByLamps | (shade >= KitMesh.NearShade ? IndoorNear : shade >= KitMesh.FarShade ? IndoorFar : IndoorFarthest);
    }

    static void Indoors()
    {
        IndoorLight.Reaches(new Vector4(KitMesh.NearShade, KitMesh.FarShade, KitMesh.FarthestShade, DeepestSky), new Vector4(DoorReach, FireReach, LampReach, DoorLight), new Vector4(GlowReach, GlowShare, GlowMost, 0f));
    }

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

    public const int PaletteSize = 256;
    static Texture2D palette;
    static Material paletted;
    static readonly Dictionary<string, int> inPalette = new();

    public static Material Paletted()
    {
        if (paletted != null) return paletted;
        var from = KitPaints.Of("Stone");
        if (from == null) return null;
        palette = new Texture2D(PaletteSize, 1, TextureFormat.RGBA32, false) { name = "The kit's looks' colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        palette.SetPixels(new Color[PaletteSize]);
        inPalette.Clear();
        paletted = new Material(from) { name = from.name + " (the looks' colours)" };
        foreach (var map in new[] { "_BumpMap", "_ParallaxMap", "_OcclusionMap", "_DetailAlbedoMap", "_DetailNormalMap", "_MetallicGlossMap", "_SpecGlossMap" })
            if (paletted.HasProperty(map)) paletted.SetTexture(map, null);
        foreach (var word in new[] { "_NORMALMAP", "_PARALLAXMAP", "_OCCLUSIONMAP", "_DETAIL_MULX2", "_DETAIL_SCALED", "_METALLICSPECGLOSSMAP" })
            paletted.DisableKeyword(word);
        paletted.SetTexture("_BaseMap", palette);
        paletted.SetColor("_BaseColor", Color.white);
        return paletted;
    }

    public static float PaletteU(string look)
    {
        if (!inPalette.TryGetValue(look, out int i))
        {
            i = Mathf.Min(inPalette.Count, PaletteSize - 1);
            inPalette[look] = i;
            palette.SetPixel(i, 0, KitMesh.ColourOf(KitMesh.Outdoors(look)));
            palette.Apply(false);
        }
        return (i + 0.5f) / PaletteSize;
    }

    public static MeshRenderer Paletted(Transform parent, string name, KitMesh mesh)
    {
        int count = 0, indices = 0;
        foreach (var k in mesh.skins)
        {
            count += k.vertices.Count;
            indices += k.triangles.Count;
        }
        var material = Paletted();
        if (count == 0 || material == null) return null;
        var vertices = new List<Vector3>(count);
        var normals = new List<Vector3>(count);
        var uvs = new List<Vector2>(count);
        var triangles = new List<int>(indices);
        foreach (var k in mesh.skins)
        {
            int at = vertices.Count;
            var uv = new Vector2(PaletteU(k.look), 0.5f);
            vertices.AddRange(k.vertices);
            normals.AddRange(k.normals);
            for (int i = 0; i < k.vertices.Count; i++) uvs.Add(uv);
            foreach (int t in k.triangles) triangles.Add(at + t);
        }
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var m = new Mesh { name = name, indexFormat = count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(vertices);
        m.SetNormals(normals);
        m.SetUVs(0, uvs);
        m.SetTriangles(triangles, 0);
        m.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = material;
        return drawn;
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
        if (materials.Count == 0) Indoors();
        var mat = new Material(from) { name = from.name + " (" + look + ")" };
        mat.SetColor("_BaseColor", Under(KitMesh.ColourOf(KitMesh.Outdoors(look)), MeanOf(from.GetTexture("_BaseMap"))));
        materials[look] = mat;
        return mat;
    }
}
