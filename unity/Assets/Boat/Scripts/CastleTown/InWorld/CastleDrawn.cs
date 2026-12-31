using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The castle town's looks as the material library's materials (#1824), and its pieces as meshes: each painted look is the kit's own material with that painting, in the town's tones as copies of it with another colour; everything else is the library's stone in the town's one palette. All of it is let go with the town.
public sealed class CastleDrawn
{
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"), GlowId = Shader.PropertyToID("_KitGlow");
    public const float LampGlow = 2.4f;

    readonly CastleLooks looks;
    readonly Dictionary<(string, int), Material> materials = new();
    readonly List<Object> made = new();
    readonly MaterialPropertyBlock glow = new();
    readonly List<MeshRenderer> lamps = new();
    Material plain;

    public CastleDrawn(CastleLooks looks)
    {
        this.looks = looks;
        glow.SetVector(GlowId, KitGlows.Of(LampGlow));
    }

    public int Materials => materials.Count + (plain != null ? 1 : 0);

    T Owned<T>(T thing) where T : Object
    {
        thing.hideFlags = HideFlags.DontSave;
        made.Add(thing);
        return thing;
    }

    Material Plain()
    {
        if (plain != null) return plain;
        if (KitDrawn.Paint(KitLook.Stone) is not { } stone || stone == null) return null;
        var palette = Owned(new Texture2D(CastleLooks.Palette, 1, TextureFormat.RGBA32, false) { name = "The castle town's colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
        for (int k = 0; k < CastleLooks.Palette; k++) palette.SetPixel(k, 0, k < looks.Colours.Count ? (Color)looks.Colours[k] : Color.black);
        palette.Apply(false, true);
        return plain = Owned(StandInLooks.Paletted(stone, palette, "The castle town, plain"));
    }

    Material Of(CastlePieces.Skin skin)
    {
        if (skin.OfPalette) return Plain();
        var key = (skin.look, skin.tone);
        if (materials.TryGetValue(key, out var known)) return known;
        var shared = KitGrain.StuffOf(skin.look) != null ? KitDrawn.Stuffed(skin.look) : KitDrawn.Material(skin.look);
        if (shared == null) return null;
        if (CastleLooks.AtEveryDistance(skin.look)) return materials[key] = shared;
        Color had = shared.GetColor(BaseColorId).linear, mean = KitGrain.Of(skin.look).Mean.linear, want = ((Color)looks.Tone(skin.look, skin.tone)).linear;
        var own = Owned(new Material(shared) { name = $"{shared.name}, the castle town's {skin.tone}" });
        own.SetColor(BaseColorId, new Color(had.r * want.r / Mathf.Max(0.01f, mean.r), had.g * want.g / Mathf.Max(0.01f, mean.g), had.b * want.b / Mathf.Max(0.01f, mean.b), 1f).gamma);
        return materials[key] = own;
    }

    public MeshRenderer Hung(Transform on, CastlePieces.Skin skin, bool shades)
    {
        if (Of(skin) is not { } look) return null;
        var mesh = Owned(new Mesh { name = "Castle town, " + (skin.look ?? "plain"), indexFormat = skin.at.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 });
        mesh.SetVertices(skin.at);
        mesh.SetNormals(skin.ways);
        mesh.SetUVs(0, skin.uvs);
        mesh.SetTriangles(skin.tris, 0);
        mesh.UploadMeshData(true);
        var go = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(on, false);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var drawn = go.GetComponent<MeshRenderer>();
        drawn.sharedMaterial = look;
        drawn.shadowCastingMode = shades && skin.look != CityLooks.LeadedPane ? ShadowCastingMode.On : ShadowCastingMode.Off;
        if (skin.look != CastleLooks.Lamp) return drawn;
        lamps.Add(drawn);
        drawn.SetPropertyBlock(glow);
        return drawn;
    }

    public void LampsBurn(float share)
    {
        var now = KitGlows.Of(LampGlow * share);
        if (glow.GetVector(GlowId) == now) return;
        glow.SetVector(GlowId, now);
        lamps.RemoveAll(static l => l == null);
        foreach (var lamp in lamps)
            lamp.SetPropertyBlock(glow);
    }

    public bool Hides(CastlePieces.Skin skin) => DepthFirst.Here && skin.look != CityLooks.LeadedPane && Of(skin) is { } look && DepthFirst.Hides(look) && !DepthFirst.BothSides(look);

    public MeshRenderer Together(Transform on, CastlePieces.Skin all, bool shades)
    {
        var drawn = shades ? DepthFirst.Thrown(on, all.at, all.ways, all.tris) : DepthFirst.Laid(on, all.at, all.tris);
        if (drawn != null) Owned(drawn.GetComponent<MeshFilter>().sharedMesh);
        return drawn;
    }

    public Mesh Solid((List<Vector3> at, List<int> tris) of)
    {
        var mesh = Owned(new Mesh { name = "Castle town, solid", indexFormat = of.at.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 });
        mesh.SetVertices(of.at);
        mesh.SetTriangles(of.tris, 0);
        return mesh;
    }

    public static Mesh Far(CastleFar far)
    {
        var mesh = new Mesh { name = "The castle town from far off", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(far.at);
        mesh.SetNormals(far.ways);
        mesh.SetColors(far.colours);
        mesh.SetTriangles(far.tris, 0);
        return mesh;
    }

    public void Drop(Object one)
    {
        if (one != null) Object.Destroy(one);
        made.Remove(one);
    }

    public void Drop()
    {
        foreach (var o in made)
            if (o != null) Object.Destroy(o);
        made.Clear();
        materials.Clear();
        plain = null;
    }
}
