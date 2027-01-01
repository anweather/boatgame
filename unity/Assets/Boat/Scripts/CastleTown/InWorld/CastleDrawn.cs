using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The castle town's looks as the material library's materials (#1824), and its pieces as meshes (CastlePacked, all looks of a piece in one, their shade and depth one draw, 691): each painted look is the kit's own material with that painting, in the town's tones as copies of it with another colour; everything else is the library's stone in the town's one palette. All of it is let go with the town.
public sealed class CastleDrawn
{
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"), GlowId = Shader.PropertyToID("_KitGlow");
    public const float LampGlow = 2.4f;

    readonly CastleLooks looks;
    readonly Dictionary<(string, int), Material> materials = new();
    readonly Dictionary<Material, Material> colours = new();
    readonly HashSet<Object> made = new();
    readonly MaterialPropertyBlock glow = new();
    readonly List<(MeshRenderer drawn, int part)> lamps = new();
    static readonly VertexAttributeDescriptor[] Lies = { new(VertexAttribute.Position), new(VertexAttribute.Normal), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2) };
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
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

    Material Of(string look, int tone)
    {
        if (look == null) return Plain();
        var key = (look, tone);
        if (materials.TryGetValue(key, out var known)) return known;
        var shared = KitGrain.StuffOf(look) != null ? KitDrawn.Stuffed(look) : KitDrawn.Material(look);
        if (shared == null) return null;
        if (CastleLooks.AtEveryDistance(look)) return materials[key] = shared;
        Color had = shared.GetColor(BaseColorId).linear, mean = KitGrain.Of(look).Mean.linear, want = ((Color)looks.Tone(look, tone)).linear;
        var own = Owned(new Material(shared) { name = $"{shared.name}, the castle town's {tone}" });
        own.SetColor(BaseColorId, new Color(had.r * want.r / Mathf.Max(0.01f, mean.r), had.g * want.g / Mathf.Max(0.01f, mean.g), had.b * want.b / Mathf.Max(0.01f, mean.b), 1f).gamma);
        if (!CastlePacked.Shades(look)) own.SetShaderPassEnabled(ShadeTogether.Shade, false);
        return materials[key] = own;
    }

    Material ColourOf(Material look)
    {
        if (colours.TryGetValue(look, out var known)) return known;
        return colours[look] = Owned(ShadeTogether.Painted(look));
    }

    public MeshRenderer Hung(Transform on, CastlePacked piece, bool shades, bool first)
    {
        if (!piece.Any) return null;
        var looks = new List<Material>();
        var parts = new List<(int, int, int)>();
        foreach (var p in piece.parts)
        {
            if (Of(p.look, p.tone) is not { } look) return null;
            looks.Add(look);
            parts.Add((p.from, p.count, CastlePacked.Shades(p.look) ? ShadeTogether.Sides(look) : ShadeRuns.Own));
        }
        var ranges = System.Array.ConvertAll(piece.parts, static p => (p.from, p.count));
        var over = new List<(int from, int count)>(ranges);
        foreach (var run in ShadeRuns.Of(parts))
        {
            over.Add((run.from, run.count));
            looks.Add(ShadeTogether.AllButColour(looks[run.first], run.sides));
            for (int k = run.first; k < run.first + run.parts; k++) looks[k] = ColourOf(looks[k]);
            if (!first || run.sides != (int)CullMode.Back || DepthFirst.WithNoShade is not { } depth) continue;
            over.Add((run.from, run.count));
            looks.Add(depth);
        }
        var go = new GameObject("Castle town, " + (looks.Count == 1 ? piece.parts[0].look ?? "plain" : piece.parts.Length + " looks"), typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(on, false);
        go.GetComponent<MeshFilter>().sharedMesh = Shape(go.name, piece, over);
        var drawn = go.GetComponent<MeshRenderer>();
        drawn.sharedMaterials = looks.ToArray();
        drawn.shadowCastingMode = shades ? ShadowCastingMode.On : ShadowCastingMode.Off;
        for (int k = 0; k < piece.parts.Length; k++)
        {
            if (piece.parts[k].look != CastleLooks.Lamp) continue;
            lamps.Add((drawn, k));
            drawn.SetPropertyBlock(glow, k);
        }
        return drawn;
    }

    Mesh Shape(string name, CastlePacked piece, List<(int from, int count)> parts)
    {
        var mesh = Owned(new Mesh { name = name });
        mesh.SetVertexBufferParams(piece.corners.Length, Lies);
        mesh.SetVertexBufferData(piece.corners, 0, 0, piece.corners.Length, 0, Quick);
        mesh.SetIndexBufferParams(piece.Indices, piece.many != null ? IndexFormat.UInt32 : IndexFormat.UInt16);
        if (piece.many != null) mesh.SetIndexBufferData(piece.many, 0, 0, piece.Indices, Quick);
        else mesh.SetIndexBufferData(piece.few, 0, 0, piece.Indices, Quick);
        var bounds = new Bounds((piece.low + piece.high) * 0.5f, piece.high - piece.low);
        var all = new SubMeshDescriptor[parts.Count];
        for (int k = 0; k < parts.Count; k++) all[k] = new SubMeshDescriptor(parts[k].from, parts[k].count) { firstVertex = 0, vertexCount = piece.corners.Length, bounds = bounds };
        mesh.SetSubMeshes(all, Quick);
        mesh.bounds = bounds;
        mesh.UploadMeshData(true);
        return mesh;
    }

    public void LampsBurn(float share)
    {
        var now = KitGlows.Of(LampGlow * share);
        if (glow.GetVector(GlowId) == now) return;
        glow.SetVector(GlowId, now);
        lamps.RemoveAll(static l => l.drawn == null);
        foreach (var (drawn, part) in lamps) drawn.SetPropertyBlock(glow, part);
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
        colours.Clear();
        plain = null;
    }
}
