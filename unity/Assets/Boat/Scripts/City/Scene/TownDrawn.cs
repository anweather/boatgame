using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A kept town's shapes made into what Unity draws and stands on, for whoever lays one (TownLaid, HollowLaid): looks of one sheen in one draw, coloured from the town's one palette (TownLot), a painted look in its own painting, what glows told how brightly; and what a body meets, cooked off the main thread. Where light was laid on the corners when the town was made (LaidCorner, a dark place's), it goes to the graphics card beside them in a second stream of the same mesh, TEXCOORD4 to 7 as Dark/Shaders/DarkPlaces.hlsl reads it. It owns what it made.
public sealed class TownDrawn
{
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;
    static readonly int GlowId = Shader.PropertyToID("_KitGlow"), BaseColorId = Shader.PropertyToID("_BaseColor");

    public static readonly VertexAttributeDescriptor[] LaidLayout =
    {
        new(VertexAttribute.TexCoord4, VertexAttributeFormat.UNorm8, 4, 1), new(VertexAttribute.TexCoord5, VertexAttributeFormat.UNorm8, 4, 1),
        new(VertexAttribute.TexCoord6, VertexAttributeFormat.UNorm8, 4, 1), new(VertexAttribute.TexCoord7, VertexAttributeFormat.UNorm8, 4, 1),
    };

    static readonly VertexAttributeDescriptor[] Corner =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
    };

    readonly List<Object> made = new();
    readonly Dictionary<string, Material> painted = new();
    readonly Dictionary<Material, Material> recoloured = new();
    public IReadOnlyDictionary<string, Color> colours;
    Texture2D palette;

    public T Owned<T>(T thing) where T : Object
    {
        made.Add(thing);
        return thing;
    }

    public void Drop()
    {
        foreach (var o in made) if (o != null) Object.Destroy(o);
        made.Clear();
    }

    public Color ColourOf(string look) => colours != null && colours.TryGetValue(KitGrain.Named(look), out var own) ? own : KitGrain.ColourOf(look);

    Material Stuff(KitMesh.Skin skin)
    {
        var shared = KitDrawn.LookOf(skin);
        string look = KitGrain.Named(skin.look);
        if (shared == null || colours == null || !colours.TryGetValue(look, out var own)) return shared;
        if (recoloured.TryGetValue(shared, out var known)) return known;
        Color now = shared.GetColor(BaseColorId).linear, had = (KitGrain.Of(look)?.Mean ?? KitGrain.ColourOf(look)).linear, want = own.linear;
        var m = recoloured[shared] = Owned(new Material(shared) { name = shared.name + ", the town's own" });
        m.SetColor(BaseColorId, new Color(now.r * want.r / Mathf.Max(0.01f, had.r), now.g * want.g / Mathf.Max(0.01f, had.g), now.b * want.b / Mathf.Max(0.01f, had.b), 1f).gamma);
        return KitGlows.Own(look, m);
    }

    public void Palette(IReadOnlyList<string> looks, System.Func<string, Color> colourOf)
    {
        palette = Owned(new Texture2D(TownLot.MostLooks, 1, TextureFormat.RGBA32, false) { name = "The town's colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
        for (int i = 0; i < palette.width; i++) palette.SetPixel(i, 0, i < looks.Count ? KitEmbers.In(looks[i], colourOf(looks[i])) : Color.black);
        palette.Apply(false);
        KitDrawn.Material(CityLooks.Stone);
    }

    Material Painted(string look)
    {
        string paint = TownLot.PaintOf(look);
        if (painted.TryGetValue(paint, out var known)) return known;
        return painted[paint] = KitGlows.Embers(Owned(StandInLooks.Paletted(KitDrawn.Paint(paint), palette, "The town, " + paint)));
    }

    public Renderer Kept(MeshRenderer r, bool shades)
    {
        r.shadowCastingMode = shades ? ShadowCastingMode.On : ShadowCastingMode.Off;
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        mesh.UploadMeshData(true);
        Owned(mesh);
        return r;
    }

    public Renderer Glowing(Transform at, KitMesh.Skin s, Vector2 glow)
    {
        var r = KitDrawn.Skin(at, "Town", s, false, homely: false);
        if (r == null) return null;
        var block = new MaterialPropertyBlock();
        block.SetVector(GlowId, glow);
        r.SetPropertyBlock(block);
        return Kept(r, false);
    }

    public Renderer Lot(Transform at, TownLot lot, bool shades, LaidCorner[] light = null)
    {
        if (lot == null || lot.shape.vertices.Count == 0) return null;
        bool own = lot.colours.Count == 0;
        if (own && light == null)
        {
            if (KitDrawn.Skin(at, "Town", lot.shape, false, homely: false) is not { } skin) return null;
            if (colours != null) skin.sharedMaterial = Stuff(lot.shape);
            return Kept(skin, shades);
        }
        var uvs = own ? KitDrawn.UvsOf(lot.shape) : new List<Vector2>(lot.colours.Count);
        foreach (byte c in lot.colours) uvs.Add(new Vector2((c + 0.5f) / TownLot.MostLooks, 0.5f));
        string name = own ? "Town, " + lot.shape.look : "Town, " + TownLot.PaintOf(lot.shape.look);
        var mesh = light != null ? Lit(name, lot.shape, uvs, light) : Plain(name, lot.shape, uvs);
        return Kept(On(at, name, mesh, own ? Stuff(lot.shape) : Painted(lot.shape.look), lot.shape.look), shades);
    }

    static MeshRenderer On(Transform at, string name, Mesh mesh, Material look, string layered)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(at, false);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = look;
        KitDrawn.Layered(r, layered);
        return r;
    }

    static Mesh Plain(string name, KitMesh.Skin s, List<Vector2> uvs)
    {
        var m = new Mesh { name = name, indexFormat = s.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertices(s.vertices);
        m.SetNormals(s.normals);
        m.SetUVs(0, uvs);
        m.SetTriangles(s.triangles, 0);
        m.RecalculateBounds();
        return m;
    }

    static Mesh Lit(string name, KitMesh.Skin s, List<Vector2> uvs, LaidCorner[] light)
    {
        var corners = new TownCorner[s.vertices.Count];
        for (int i = 0; i < corners.Length; i++) corners[i] = new TownCorner { at = s.vertices[i], way = s.normals[i], uv = i < uvs.Count ? uvs[i] : Vector2.zero };
        return Lit(name, Corner, corners, s.triangles.ToArray(), light);
    }

    public static Mesh Lit<T>(string name, VertexAttributeDescriptor[] layout, T[] corners, int[] triangles, LaidCorner[] light) where T : struct
    {
        if (light.Length != corners.Length) throw new System.ArgumentException($"{name} has {corners.Length} corners and light for {light.Length}");
        var all = new VertexAttributeDescriptor[layout.Length + LaidLayout.Length];
        layout.CopyTo(all, 0);
        LaidLayout.CopyTo(all, layout.Length);
        var m = new Mesh { name = name, indexFormat = corners.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertexBufferParams(corners.Length, all);
        m.SetVertexBufferData(corners, 0, 0, corners.Length, 0, Quick);
        m.SetVertexBufferData(light, 0, 0, light.Length, 1, Quick);
        m.SetTriangles(triangles, 0);
        m.RecalculateBounds();
        return m;
    }
}
