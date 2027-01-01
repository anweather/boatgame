using System.Collections.Generic;
using UnityEngine;

// Building kit recipes drawn (C45, for C44 too): a KitMesh (one or many recipes added, each placed and turned) made into a child under the parent a skin, one mesh a look (the plain looks of one paint together, their colours in a small table, KitTogether, #1647) in the kit's paint for it (Paint: the kit look's material from the material library's face, M04, in place of the scene's copy KitPaints; by KitMesh.PaintOf) coloured so it averages the look's own colour (KitMesh.ColourOf) over the paint's texture (made by the library, MaterialFaces' Averaging: its colour divided by the texture's mean, in linear light, measured by StandInLooks: the kit's bark under the bone city's kelp drew it near black), one material a look kept for every caller; a look drawn indoors (C66) in its own colour, its renderer carrying its shade in its rendering layers (IndoorLayer) for the kit's shader to light it as its room is (KitIndoors.hlsl), the indoor globals' reaches set with the first material; solid gives each skin a mesh collider (static), else none; Paletted (F47, a city's plain and block levels) a KitMesh as one mesh in one material, each look's corners pointing at its colour (KitMesh.ColourOf) in a palette texture a texel a look (the kit's stone with no maps, StandInLooks.Paletted, PaletteSize looks), so a tile at distance is one draw, its colours the averages the near looks are drawn to; Sheeted a town's skins, painted and plain, in its one sheet (KitSheet), one mesh and one draw; a skin in the missing look (C109, CityLooks.Missing) drawn in the library's one missing material, its corners given the checker's UVs face by face (Checked: each face's least corner starts a magenta check, Swatches.MissingCheck a check); a limewashed or cob wall's renderer carrying Washed in its rendering layers, for the kit's shader to weather it, and a hollow cottage's inner lining and every look drawn sheltered (KitMesh.Sheltered, Sooted: the things indoors) Sheltered, for it to leave it clean of the ground's stain (KitGround.hlsl); a skin with no places on its paint's picture drawn without it where asked (Skin's even, a great city's walls: EvenDrawn); Post a round post from a foot to a top in a paint (T114: the city's piers, bollards and sign posts, in place of the game's kit's); the plaited look (CityLooks.Plait, C149) given UVs by the metre on each face's own plane (Metred) and drawn in Paint's plaited frond, so a woven wall's strips run on across its panels.
public static class KitDrawn
{
    static readonly Dictionary<string, Material> materials = new();
    static readonly int LeafLetsId = Shader.PropertyToID("_DetailNormalMapScale"), SmoothnessId = Shader.PropertyToID("_Smoothness");

    public static void Skins(Transform root, string name, IEnumerable<KitMesh.Skin> skins, bool solid)
    {
        foreach (var group in KitTogether.Of(System.Linq.Enumerable.Select(skins, HomeGrain.Laid), RainyTowns.On)) Raise(root, name, group, solid);
    }

    public static void Raise(Transform root, string name, KitTogether.Group group, bool solid)
    {
        if (group.skins.Count == 1 || Coloured(group.key) is not { } look) foreach (var k in group.skins) Skin(root, name, k, solid);
        else Together(root, name, group.skins, look, Material, solid);
    }

    static readonly Dictionary<KitTogether.Key, ColourTable> tables = new();

    public static ColourTable Coloured(KitTogether.Key key)
    {
        if (tables.TryGetValue(key, out var known) && known.look != null) return known;
        if (Paint(key.paint) is not { } from) return null;
        if (materials.Count == 0) Indoors();
        var table = new ColourTable(from, $"{from.name} (many colours{(key.indoors ? KitMesh.Indoors : "")})", KitTints.Of(key));
        KitGlows.Embers(table.look);
        if (key.lets > 0f) table.look.SetFloat(LeafLetsId, 1f + key.lets);
        if (RainyTowns.On) TownRain.Stuff(table.look, key.porous, key.shine);
        return tables[key] = table;
    }

    internal static MeshRenderer Together(Transform root, string name, List<KitMesh.Skin> skins, ColourTable table, System.Func<string, Material> tinted, bool solid)
    {
        int count = 0, indices = 0;
        foreach (var k in skins)
        {
            count += k.vertices.Count;
            indices += k.triangles.Count;
        }
        var vertices = new List<Vector3>(count);
        var normals = new List<Vector3>(count);
        var uvs = new List<Vector2>(count);
        var triangles = new List<int>(indices);
        foreach (var k in skins)
        {
            int first = vertices.Count;
            var at = table.At(KitMesh.Outdoors(k.look), tinted(k.look));
            vertices.AddRange(k.vertices);
            normals.AddRange(k.normals);
            for (int i = 0; i < k.vertices.Count; i++) uvs.Add(at);
            foreach (int t in k.triangles) triangles.Add(first + t);
        }
        var go = new GameObject($"{skins[0].look} and {skins.Count - 1} more");
        go.transform.SetParent(root, false);
        var m = new Mesh { name = name + ", " + go.name, indexFormat = count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(vertices);
        m.SetNormals(normals);
        m.SetUVs(0, uvs);
        m.SetTriangles(triangles, 0);
        m.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = table.look;
        Layered(drawn, skins[0].look);
        if (solid) go.AddComponent<MeshCollider>().sharedMesh = m;
        return drawn;
    }

    public static Transform Draw(Transform parent, string name, KitMesh mesh, bool solid)
    {
        var root = Root(parent, name);
        Skins(root, name, mesh.skins, solid);
        return root;
    }

    public static Transform Root(Transform parent, string name)
    {
        var root = new GameObject(name).transform;
        root.SetParent(parent, false);
        return root;
    }

    public static void Gone(Transform root)
    {
        if (root == null) return;
        foreach (var drawn in root.GetComponentsInChildren<MeshFilter>(true)) if (drawn.sharedMesh != null) Object.Destroy(drawn.sharedMesh);
        Object.Destroy(root.gameObject);
    }

    public static MeshRenderer Skin(Transform root, string name, KitMesh.Skin k, bool solid, bool homely = true, bool even = false)
    {
        if (k.vertices.Count == 0) return null;
        if (homely) k = HomeGrain.Laid(k);
        var go = new GameObject(k.look);
        go.transform.SetParent(root, false);
        var m = new Mesh { name = name + ", " + k.look, indexFormat = k.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(k.vertices);
        m.SetNormals(k.normals);
        m.SetTriangles(k.triangles, 0);
        if (UvsOf(k) is { Count: > 0 } uvs) m.SetUVs(0, uvs);
        m.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = even && !(k.Painted && k.grain != null) && KitEven.Is(k) ? EvenDrawn.Of(KitTogether.DrawnIn(k.look)) : LookOf(k);
        Layered(drawn, k.look);
        if (FlamePaint.Is(k.look)) Burning(drawn);
        if (solid && !CutLeavesDrawn.Is(k.look)) go.AddComponent<MeshCollider>().sharedMesh = m;
        return drawn;
    }

    static readonly int GlowId = Shader.PropertyToID("_KitGlow");
    static MaterialPropertyBlock burning;

    public static void Burning(MeshRenderer drawn)
    {
        burning ??= new MaterialPropertyBlock();
        burning.SetVector(GlowId, new Vector4(0f, FlamePaint.Burns, 0f, 0f));
        drawn.SetPropertyBlock(burning);
    }

    public static Material LookOf(KitMesh.Skin k) => k.Painted && k.grain is { } grain ? Grained(k.look, grain) : Material(KitTogether.DrawnIn(k.look));

    public static void Layered(MeshRenderer drawn, string look) => drawn.renderingLayerMask = KitPlaces.Layers(look, drawn.renderingLayerMask);

    static Texture2D plait;

    public static void WarmLooks()
    {
        foreach (KitLook l in System.Enum.GetValues(typeof(KitLook)))
            if (Paint(l) is { } m && m.HasProperty("_BaseMap"))
            {
                StandInLooks.Warm(m.GetTexture("_BaseMap"), MeanSide);
                StandInLooks.FirstDot(m.GetTexture("_BaseMap"), m.GetTextureOffset("_BaseMap"));
            }
        if (plait == null) plait = global::Paint.Plait();
        StandInLooks.Warm(plait, MeanSide);
    }

    static readonly Dictionary<string, Texture2D> paintings = new();

    static Texture2D Painting(string look) => KitPaintings.Of(look) is { } p ? Painting(p) : null;

    static Texture2D Painting(KitPainting p)
    {
        if (paintings.TryGetValue(p.name, out var known) && known != null) return known;
        return paintings[p.name] = PaintingKept.Of(p, MeanSide);
    }

    public const uint IndoorNear = KitPlaces.IndoorNear, IndoorFar = KitPlaces.IndoorFar, IndoorFarthest = KitPlaces.IndoorFarthest, UnlitByLamps = KitPlaces.UnlitByLamps, Washed = KitPlaces.Washed, Sheltered = KitPlaces.Sheltered;

    public static List<Vector2> UvsOf(KitMesh.Skin k) => KitPlaces.Of(k);

    public static bool Plaited(string look) => KitPlaces.Plaited(look);

    public static bool IsWashed(string look) => KitPlaces.IsWashed(look);

    public static uint IndoorLayer(string look) => KitPlaces.IndoorLayer(look);

    public const float DeepestSky = 0.025f, DoorReach = 1.4f, FireReach = 0.85f, LampReach = 0.75f, DoorLight = 1.8f, GlowReach = 4.5f, GlowShare = 0.6f, GlowMost = 1f;

    internal static void Indoors()
    {
        IndoorLight.Reaches(new Vector4(KitMesh.NearShade, KitMesh.FarShade, KitMesh.FarthestShade, DeepestSky), new Vector4(DoorReach, FireReach, LampReach, DoorLight), new Vector4(GlowReach, GlowShare, GlowMost, 0f));
    }

    public const int PaletteSize = KitTints.PaletteSize, MeanSide = 32;
    public const float PaletteV = KitTints.PaletteV;
    static Texture2D palette;
    static Material paletted;
    static readonly HashSet<string> inPalette = new();

    public static Material Paletted()
    {
        if (paletted != null) return paletted;
        var from = Paint(KitLook.Stone);
        if (from == null) return null;
        palette = new Texture2D(Tones.Wide, Tones.High, TextureFormat.RGBA32, false) { name = "The kit's looks' colours, and every tone", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        palette.SetPixels32(Tones.Pixels());
        palette.Apply(false);
        inPalette.Clear();
        paletted = KitGlows.Embers(StandInLooks.Paletted(from, palette, from.name + " (the looks' colours)"));
        return paletted;
    }

    static bool Painted(string look, bool asSeen)
    {
        if (Paletted() == null || !inPalette.Add(KitTints.InPalette(look, asSeen))) return false;
        palette.SetPixel(KitTints.PaletteAt(look, asSeen), 0, KitEmbers.In(look, asSeen ? KitPaintings.Seen(look) : KitMesh.ColourOf(KitMesh.Outdoors(look))));
        return true;
    }

    public static Material Paletted(IEnumerable<string> looks)
    {
        bool any = false;
        foreach (string look in looks) any |= Painted(look, false);
        if (any) palette.Apply(false);
        return paletted;
    }

    public static float PaletteU(string look, bool asSeen = false)
    {
        if (Painted(look, asSeen)) palette.Apply(false);
        return KitTints.PaletteU(look, asSeen);
    }

    static bool Apart(string look) => KitPaintings.Of(look) != null || CutLeavesDrawn.Is(look);

    public static MeshRenderer Paletted(Transform parent, string name, KitMesh mesh, bool asSeen = false, bool even = false)
    {
        int count = 0, indices = 0;
        bool Alone(KitMesh.Skin k) => k.Painted && k.grain != null || Apart(k.look) && !(even && KitEven.Is(k));
        var plain = mesh.skins.FindAll(k => !Alone(k));
        foreach (var k in mesh.skins)
            if (Alone(k)) Skin(parent, name, k, false);
        foreach (var k in plain)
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
        foreach (var k in plain)
        {
            int at = vertices.Count;
            var uv = k.look == KitAfar.Look ? default : new Vector2(PaletteU(k.look, asSeen && !k.Painted), PaletteV);
            vertices.AddRange(k.vertices);
            normals.AddRange(k.normals);
            if (k.look == KitAfar.Look) uvs.AddRange(k.uvs);
            else for (int i = 0; i < k.vertices.Count; i++) uvs.Add(uv);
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

    static readonly Dictionary<KitSheet, Material> sheets = new();

    static Material Sheet(KitSheet sheet)
    {
        if (sheets.TryGetValue(sheet, out var known) && known != null) return known;
        var from = Paint(KitLook.Stone);
        if (from == null) return null;
        var laid = new Texture2D(KitSheet.Width, sheet.height, TextureFormat.RGB24, true) { name = "a town's sheet", wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp, anisoLevel = 8 };
        laid.SetPixels(sheet.Pixels());
        laid.Apply(true);
        laid.Compress(true);
        return sheets[sheet] = StandInLooks.Paletted(from, laid, from.name + " (a town's sheet)");
    }

    public static MeshRenderer Sheeted(Transform parent, string name, IEnumerable<KitMesh.Skin> skins, KitSheet sheet)
    {
        var k = sheet.Laid(skins);
        var material = Sheet(sheet);
        if (k.vertices.Count == 0 || material == null) return null;
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var m = new Mesh { name = name, indexFormat = k.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(k.vertices);
        m.SetNormals(k.normals);
        m.SetUVs(0, k.uvs);
        m.SetTriangles(k.triangles, 0);
        m.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = material;
        return drawn;
    }

    public static Material Afar(AfarSheet sheet)
    {
        var from = Paint(KitLook.Stone);
        if (from == null) return null;
        var laid = new Texture2D(sheet.Wide, sheet.High, TextureFormat.RGBA32, true) { name = "houses from afar", filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        for (int level = 0; level < laid.mipmapCount; level++) laid.SetPixels32(sheet.Mips[level], level);
        laid.Apply(false, true);
        var material = StandInLooks.Paletted(from, laid, from.name + " (houses from afar)");
        material.SetFloat(SmoothnessId, 0f);
        if (RainyTowns.On) TownRain.Stuff(material, KitWetLooks.Of(CityLooks.HomeThatch));
        return material;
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

    static readonly Dictionary<string, Material> grained = new();

    public static Material Stuffed(string look) => Grained(look, KitGrain.Of(look));

    public static Material Grained(string look, KitPainting grain)
    {
        look = KitMesh.Outdoors(look);
        string key = grain.name + " " + look;
        if (grained.TryGetValue(key, out var known) && known != null) return known;
        if (materials.Count == 0) Indoors();
        var paint = System.Enum.TryParse<KitLook>(KitMesh.PaintOf(look), out var l) && Paint(l) != null ? l : KitLook.Stone;
        var from = Paint(paint);
        if (from == null) return null;
        bool towns = KitGrain.Of(look) == grain;
        var mat = MaterialFaces.Materials.Averaging(paint, Painting(towns ? KitGrain.TonesOf(KitGrain.StuffOf(look)) : grain), towns ? grain.Mean : KitPaintings.Seen(look), MeanSide, from.name + " (" + grain.name + ")");
        if (RainyTowns.On && mat != null) TownRain.Stuff(mat, KitWetLooks.Of(look));
        if (mat != null && KitLeaves.Lets(look) is > 0f and var lets) mat.SetFloat(LeafLetsId, 1f + lets);
        return grained[key] = KitGlows.Own(look, mat);
    }

    public static Material Paint(KitLook look) => MaterialFaces.Materials.For(look, KitTheme.Home, false);

    public static Material Paint(string look) => System.Enum.TryParse<KitLook>(look, out var l) ? Paint(l) : null;

    public static Material Material(string look)
    {
        if (look == CityLooks.Missing) return MaterialFaces.Materials.Missing;
        if (CutLeavesDrawn.Is(look)) return CutLeavesDrawn.Laid(look);
        if (materials.TryGetValue(look, out var known) && known != null) return known;
        var paint = System.Enum.TryParse<KitLook>(KitMesh.PaintOf(look), out var l) && Paint(l) != null ? l : KitLook.Stone;
        var from = Paint(paint);
        if (from == null) return null;
        if (materials.Count == 0) Indoors();
        if (Plaited(look) && plait == null) plait = global::Paint.Plait();
        var painting = Plaited(look) ? plait : Painting(look);
        var mat = painting != null
            ? MaterialFaces.Materials.Averaging(paint, painting, KitMesh.ColourOf(KitMesh.Outdoors(look)), MeanSide, from.name + " (" + look + ")")
            : MaterialFaces.Materials.Averaging(paint, KitMesh.ColourOf(KitMesh.Outdoors(look)), MeanSide, from.name + " (" + look + ")");
        if (mat != null && KitLeaves.Lets(look) is > 0f and var lets) mat.SetFloat(LeafLetsId, 1f + lets);
        if (RainyTowns.On && mat != null) TownRain.Stuff(mat, KitWetLooks.Of(look));
        return materials[look] = KitGlows.Own(look, mat);
    }
}
