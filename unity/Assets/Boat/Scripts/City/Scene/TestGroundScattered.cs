using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What lies and stands on the test ground drawn (C143's overnight rounds): the scatter of the ground in use (TestGrounds.Current) as meshes made when enabled, in the Editor too, never saved: each stone a rough faceted lump (an icosahedron pushed in and out by a fixed hash, flattened, turned and half sunk), a stone laid by hand (TestStone.laid) paler and weathered (a step's tread, TestStone.worn, its top walked pale and bare) (a dark one, TestStone.dark, damp and earthy: a log cabin's plinth), lichen or moss on most faces that look up and a few that do not, its edges softened in the light, leaning by its tilt, each tuft a clump of thin blades leaning out from its foot (a tussock's arching, a rush's upright) or a fern's fronds arching out and down, coloured from small palette pictures by their tone, a blade darker at its foot and paler at its tip; the trees, snags, logs and shrubs by TestGroundTrees, the bark in its own material (no light through it) and the leaves in the tufts', made leafy (_Leafy: leaf shades and a ragged edge, a hedge's less, as its face is dense; a conifer's whorls apart and solid past the square, as cutting them there cost more than it showed (near the square they are among the leaves)), pale bark marked (_Bark); a cottage's thatch or turf (the built ground's GabledThatch) in the tufts' material, coloured from a straw palette (fresh and old straw and turf, lit and its lips' shadow), not lit through as grass is; all cast shadows. The village's kit drawn in cells (lod-r1), each a LODGroup: whole, its thatch fringed, to FringeTo; its thatch bare and its yard things left out to NearTo; the kit's plain shapes in one paletted draw to MiddleTo; its skyline (only the biggest shapes) to SkylineTo; past that nothing; the furniture inside in its own small cells, drawn only within InsideTo; LevelsOff draws it as before, one mesh a look over the whole village and its thatch fringed at every distance (a before for the pictures).
[ExecuteAlways]
public class TestGroundScattered : MonoBehaviour
{
    public Material stones, tufts, bark;

    const int Tones = 8, TuftColumns = 12, FernColumn = 8, NettleColumn = 10, DockColumn = 11;
    const float Leafy = 1f;
    const float HedgeLeafy = 0.6f;
    static readonly Color[] StoneTones =
    {
        new(0.42f, 0.4f, 0.36f), new(0.5f, 0.47f, 0.41f), new(0.35f, 0.33f, 0.3f), new(0.56f, 0.53f, 0.42f),
        new(0.46f, 0.42f, 0.35f), new(0.38f, 0.37f, 0.35f), new(0.52f, 0.5f, 0.46f), new(0.44f, 0.41f, 0.32f),
    };
    static readonly Color[] LaidTones =
    {
        new(0.36f, 0.352f, 0.328f), new(0.392f, 0.376f, 0.344f), new(0.32f, 0.312f, 0.296f), new(0.4f, 0.384f, 0.336f),
        new(0.368f, 0.352f, 0.312f), new(0.344f, 0.344f, 0.328f), new(0.416f, 0.4f, 0.368f), new(0.352f, 0.328f, 0.288f),
    };
    static readonly Color[] LichenTones =
    {
        new(0.399f, 0.408f, 0.365f), new(0.425f, 0.425f, 0.391f), new(0.365f, 0.383f, 0.323f), new(0.408f, 0.391f, 0.315f),
        new(0.289f, 0.323f, 0.221f), new(0.323f, 0.348f, 0.255f), new(0.442f, 0.442f, 0.416f), new(0.383f, 0.374f, 0.332f),
    };
    static readonly Color[] DarkTones =
    {
        new(0.22f, 0.212f, 0.19f), new(0.245f, 0.232f, 0.205f), new(0.195f, 0.19f, 0.175f), new(0.25f, 0.235f, 0.2f),
        new(0.226f, 0.215f, 0.185f), new(0.21f, 0.212f, 0.198f), new(0.26f, 0.248f, 0.222f), new(0.214f, 0.198f, 0.17f),
    };
    const int StoneRows = 4;
    const float LaidLichen = 0.45f, LaidSideLichen = 0.05f, LaidRounding = 0.3f;
    static readonly Color[] TuftFoot = { new(0.2f, 0.27f, 0.1f), new(0.24f, 0.3f, 0.11f), new(0.3f, 0.3f, 0.14f), new(0.18f, 0.25f, 0.09f) };
    static readonly Color[] TuftTip = { new(0.5f, 0.56f, 0.26f), new(0.66f, 0.62f, 0.36f), new(0.42f, 0.52f, 0.2f), new(0.72f, 0.66f, 0.42f) };
    static readonly Color RushFoot = new(0.16f, 0.24f, 0.09f), RushTip = new(0.42f, 0.5f, 0.22f);
    static readonly Color[] FernFoot = { new(0.06f, 0.11f, 0.03f), new(0.1f, 0.12f, 0.04f) };
    static readonly Color[] FernTip = { new(0.2f, 0.34f, 0.07f), new(0.3f, 0.33f, 0.1f) };
    static readonly Color NettleFoot = new(0.07f, 0.1f, 0.035f), NettleTip = new(0.17f, 0.26f, 0.07f), DockFoot = new(0.16f, 0.12f, 0.05f), DockTip = new(0.26f, 0.32f, 0.1f);

    readonly List<Object> made = new();

    void OnEnable() => Draw();

    void OnDisable()
    {
        KitGroundStain.Hide();
        foreach (var o in made) if (o != null) DestroyImmediate(o);
        made.Clear();
    }

    public void Draw()
    {
        OnDisable();
        var scatter = TestGrounds.Current.Scatter();
        var stonePalette = Palette("Test ground stone tones", Tones, StoneRows, (i, j) => { var c = j == 0 ? StoneTones[i] : j == 1 ? LaidTones[i] : j == 2 ? LichenTones[i] : DarkTones[i]; c.a = 0f; return c; });
        var tuftPalette = Palette("Test ground tuft tones", TuftColumns, 8, TuftColour);
        Child("Stones", StoneMesh(scatter.stones), stones, stonePalette);
        Child("Tufts", TuftMesh(scatter.tufts), tufts, tuftPalette);
        var built = LevelsOff ? TestGrounds.Current.Built() : TestGrounds.Current.Built(QuarterPieces.Near);
        if (built != null)
        {
            var straw = Palette("Test ground straw", GabledThatch.StrawColumns, GabledThatch.StrawRows, StrawColour);
            if (LevelsOff) Whole(built, straw);
            else Levels(built, TestGrounds.Current.Built(QuarterPieces.Middle), TestGrounds.Current.Built(QuarterPieces.Skyline), straw);
            Hearths(built);
            HandTheGround(built);
        }
        if (scatter.trees.Count == 0) return;
        var ground = TestGrounds.Current;
        var (trunks, leaves, needles, hedges) = TestGroundTrees.Make(scatter.trees, ground.Height, ground.Size);
        var treePalette = Palette("Test ground tree tones", TestGroundTrees.Columns, TestGroundTrees.Rows, TestGroundTrees.Colour);
        Child("Bark", trunks, bark != null ? bark : stones, treePalette, 0f, 1f);
        Child("Leaves", leaves, tufts, treePalette, Leafy);
        Child("Needles", needles, tufts, treePalette);
        Child("Hedges", hedges, tufts, treePalette, HedgeLeafy);
    }

    public static bool LevelsOff;

    void Whole(KitMesh built, Texture2D straw)
    {
        var drawn = KitDrawn.Draw(transform, "Built", built, false);
        foreach (var f in drawn.GetComponentsInChildren<MeshFilter>()) made.Add(f.sharedMesh);
        foreach (var t in drawn.GetComponentsInChildren<Transform>()) t.gameObject.hideFlags = HideFlags.DontSave;
        foreach (var mr in drawn.GetComponentsInChildren<MeshRenderer>()) mr.shadowCastingMode = ShadowCastingMode.On;
        made.Add(drawn.gameObject);
        if (built.thatch.Count > 0) Child("Thatch", Made("Test ground thatch", built.thatch.vertices, built.thatch.normals, built.thatch.uvs, built.thatch.triangles), tufts, straw, 0f, 0f, 0f);
    }

    void Levels(KitMesh near, KitMesh middle, KitMesh skyline, Texture2D straw)
    {
        var root = KitDrawn.Root(transform, "Built");
        root.gameObject.hideFlags = HideFlags.DontSave;
        made.Add(root.gameObject);
        var cells = new HashSet<Vector2Int>();
        foreach (var k in near.skins) if (k.part != near.finePart) cells.Add(k.cell);
        foreach (var c in near.thatchByCell.Keys) cells.Add(c);
        foreach (var cell in cells)
        {
            var at = Cell(root, "Cell " + cell.x + "," + cell.y, cell, near.cells);
            var whole = new List<Renderer>();
            var kept = new List<Renderer>();
            foreach (var k in near.skins)
            {
                if (k.cell != cell || k.part == near.finePart) continue;
                var r = Skinned(at, k);
                if (r == null) continue;
                whole.Add(r);
                if (k.part != QuarterPieces.Yards) kept.Add(r);
            }
            if (near.thatchByCell.TryGetValue(cell, out var thatch))
            {
                whole.Add(Thatch(at, "Thatch", thatch.fringed, straw));
                kept.Add(Thatch(at, "Thatch, bare", thatch.bare, straw));
            }
            var levels = new List<Renderer[]> { whole.ToArray(), kept.ToArray() };
            var to = new List<float> { QuarterPieces.FringeTo, QuarterPieces.NearTo };
            if (Plain(at, "Plain", middle, cell) is { } plain)
            {
                levels.Add(new Renderer[] { plain });
                to.Add(QuarterPieces.MiddleTo);
            }
            if (Plain(at, "Skyline", skyline, cell) is { } far)
            {
                levels.Add(new Renderer[] { far });
                to.Add(QuarterPieces.SkylineTo);
            }
            Grouped(at, levels, to);
        }
        var fine = new HashSet<Vector2Int>();
        foreach (var k in near.skins) if (k.part == near.finePart) fine.Add(k.cell);
        foreach (var cell in fine)
        {
            var at = Cell(root, "Inside " + cell.x + "," + cell.y, cell, near.fineCells);
            var inside = new List<Renderer>();
            foreach (var k in near.skins)
                if (k.cell == cell && k.part == near.finePart && Skinned(at, k) is { } r) inside.Add(r);
            Grouped(at, new List<Renderer[]> { inside.ToArray() }, new List<float> { QuarterPieces.InsideTo });
        }
    }

    Transform Cell(Transform root, string name, Vector2Int cell, float size)
    {
        var at = new GameObject(name) { hideFlags = HideFlags.DontSave }.transform;
        at.SetParent(root, false);
        float x = (cell.x + 0.5f) * size, z = (cell.y + 0.5f) * size;
        at.position = new Vector3(x, TestGrounds.Current.Height(x, z), z);
        return at;
    }

    void Grouped(Transform at, List<Renderer[]> levels, List<float> to)
    {
        var group = at.gameObject.AddComponent<LODGroup>();
        KitLevels.Set(group, levels.ToArray(), to.ToArray());
        if (!Application.isPlaying) group.fadeMode = LODFadeMode.None;
    }

    MeshRenderer Skinned(Transform at, KitMesh.Skin k)
    {
        var placed = new KitMesh.Skin(k.look);
        foreach (var v in k.vertices) placed.vertices.Add(v - at.position);
        placed.normals.AddRange(k.normals);
        placed.triangles.AddRange(k.triangles);
        var r = KitDrawn.Skin(at, "Built", placed, false);
        if (r == null) return null;
        r.gameObject.name = (k.part ?? QuarterPieces.Houses) + ", " + k.look;
        r.gameObject.hideFlags = HideFlags.DontSave;
        r.shadowCastingMode = ShadowCastingMode.On;
        made.Add(r.GetComponent<MeshFilter>().sharedMesh);
        return r;
    }

    Renderer Thatch(Transform at, string name, GabledThatch t, Texture2D straw)
    {
        var v = new List<Vector3>(t.vertices.Count);
        foreach (var p in t.vertices) v.Add(p - at.position);
        var mesh = Made("Test ground thatch", v, t.normals, t.uvs, t.triangles);
        return Child(name, mesh, tufts, straw, 0f, 0f, 0f, at);
    }

    MeshRenderer Plain(Transform at, string name, KitMesh level, Vector2Int cell)
    {
        if (level == null) return null;
        var kept = new KitMesh();
        foreach (var k in level.skins)
        {
            if (k.cell != cell || k.part == level.finePart || k.part == QuarterPieces.Yards) continue;
            var into = kept.Of(k.look);
            int first = into.vertices.Count;
            foreach (var p in k.vertices) into.vertices.Add(p - at.position);
            into.normals.AddRange(k.normals);
            foreach (int i in k.triangles) into.triangles.Add(first + i);
        }
        var r = KitDrawn.Paletted(at, name, kept);
        if (r == null) return null;
        r.gameObject.hideFlags = HideFlags.DontSave;
        r.shadowCastingMode = ShadowCastingMode.On;
        made.Add(r.GetComponent<MeshFilter>().sharedMesh);
        return r;
    }

    public const float HearthRange = 4.5f, HearthBright = 2.2f;
    static readonly Color HearthColour = new(1f, 0.56f, 0.26f);

    void Hearths(KitMesh built)
    {
        foreach (var at in built.hearths)
        {
            var o = new GameObject("Hearth light") { hideFlags = HideFlags.DontSave };
            o.transform.SetParent(transform, false);
            o.transform.position = at;
            var l = o.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = HearthColour;
            l.range = HearthRange;
            l.intensity = HearthBright;
            l.shadows = LightShadows.Soft;
            made.Add(o);
        }
    }

    const float GroundCell = 0.5f, GroundPad = 4f;
    const int GroundMost = 2048;

    void HandTheGround(KitMesh built)
    {
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var k in built.skins)
            foreach (var p in k.vertices)
            {
                lo = Vector2.Min(lo, new Vector2(p.x, p.z));
                hi = Vector2.Max(hi, new Vector2(p.x, p.z));
            }
        if (lo.x > hi.x) return;
        lo -= Vector2.one * GroundPad;
        hi += Vector2.one * GroundPad;
        float cell = Mathf.Max(GroundCell, Mathf.Max(hi.x - lo.x, hi.y - lo.y) / GroundMost);
        int w = Mathf.CeilToInt((hi.x - lo.x) / cell) + 1, h = Mathf.CeilToInt((hi.y - lo.y) / cell) + 1;
        var ground = TestGrounds.Current;
        var heights = new float[w * h];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) heights[j * w + i] = ground.Height(lo.x + i * cell, lo.y + j * cell);
        var t = new Texture2D(w, h, TextureFormat.RFloat, false, true) { name = "Test ground heights for the kit", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        t.SetPixelData(heights, 0);
        t.Apply(false);
        made.Add(t);
        float spanX = (w - 1) * cell, spanZ = (h - 1) * cell;
        KitGroundStain.Show(t, new Vector2(lo.x - cell * 0.5f, lo.y - cell * 0.5f), new Vector2(spanX + cell, spanZ + cell));
    }

    static Color TuftColour(int i, int j)
    {
        float up = j / 7f;
        Color c = i == NettleColumn ? Color.Lerp(NettleFoot, NettleTip, Mathf.Sqrt(up)) : i == DockColumn ? Color.Lerp(DockFoot, DockTip, Mathf.Sqrt(up)) : i >= FernColumn ? Color.Lerp(FernFoot[i - FernColumn], FernTip[i - FernColumn], Mathf.Sqrt(up)) : i == Tones - 1 ? Color.Lerp(RushFoot, RushTip, up) : Color.Lerp(TuftFoot[i % 4], TuftTip[(i + i / 4) % 4], up * up);
        c.a = 1f;
        return c;
    }

    Texture2D Palette(string name, int w, int h, System.Func<int, int, Color> colour)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) t.SetPixel(i, j, colour(i, j));
        t.Apply(false);
        made.Add(t);
        return t;
    }

    const float StrawShaded = 0.45f, StrawSunned = 0.77f, StrawGreyed = 0.7f, StrawDulled = 0.52f, StrawShadow = 0.68f, StrawAged = 0.6f;

    static readonly Color TurfSoil = new(0.2f, 0.16f, 0.11f), TurfDead = new(0.36f, 0.31f, 0.19f), TurfDark = new(0.2f, 0.24f, 0.12f), TurfLight = new(0.43f, 0.45f, 0.26f);

    static Color TurfColour(int i, int j)
    {
        var c = i == 0 ? TurfSoil : i == 1 ? TurfDead : Color.Lerp(TurfDark, TurfLight, (i - 2f) / (GabledThatch.StrawColumns - 3f));
        if (j % 2 == 1) c *= StrawShadow;
        c.a = 0f;
        return c;
    }

    public static Texture2D Straw()
    {
        var t = new Texture2D(GabledThatch.StrawColumns, GabledThatch.StrawRows, TextureFormat.RGBA32, false) { name = "Straw", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        for (int j = 0; j < t.height; j++)
            for (int i = 0; i < t.width; i++) t.SetPixel(i, j, StrawColour(i, j));
        t.Apply(false);
        return t;
    }

    static Color StrawColour(int i, int j)
    {
        if (j >= GabledThatch.TurfRow) return TurfColour(i, j);
        var swatch = Swatches.Base(Substance.Straw).colour;
        var grey = new Color(swatch.grayscale, swatch.grayscale, swatch.grayscale);
        var aged = Color.Lerp(swatch, grey, StrawGreyed) * StrawDulled;
        var c = Color.Lerp(swatch * StrawShaded, swatch * StrawSunned, i / (GabledThatch.StrawColumns - 1f));
        if (j >= 2) c = Color.Lerp(c, aged * (0.8f + 0.4f * i / (GabledThatch.StrawColumns - 1f)), StrawAged);
        if (j % 2 == 1) c *= StrawShadow;
        c.a = 0f;
        return c;
    }

    Renderer Child(string name, Mesh mesh, Material material, Texture2D palette, float leafy = 0f, float barky = 0f, float glow = -1f, Transform parent = null)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(parent != null ? parent : transform, false);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.On;
        var block = new MaterialPropertyBlock();
        block.SetTexture("_BaseMap", palette);
        block.SetFloat("_Leafy", leafy);
        block.SetFloat("_Bark", barky);
        if (glow >= 0f) block.SetFloat("_Glow", glow);
        r.SetPropertyBlock(block);
        made.Add(go);
        made.Add(mesh);
        return r;
    }

    static Mesh StoneMesh(List<TestStone> list)
    {
        var shapes = new Vector3[TestGroundScatter.Shapes + TestGroundScatter.Slabs][];
        for (int s = 0; s < shapes.Length; s++) shapes[s] = s < TestGroundScatter.Shapes ? Lump(s) : Slab(s);
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var uv = new List<Vector2>();
        var tri = new List<int>();
        int salt = 0;
        foreach (var st in list)
        {
            salt++;
            var shape = shapes[st.shape];
            var turn = Quaternion.Euler(0f, st.turn, 0f) * Quaternion.Euler(0f, 0f, st.tilt);
            var scale = new Vector3(st.size, st.size * st.flat, st.deep > 0f ? st.deep : st.size * (0.7f + 0.3f * st.tone));
            var foot = st.at + Vector3.down * st.size * st.flat * 0.35f;
            float column = (Mathf.Floor(Mathf.Clamp01(st.tone) * Tones * 0.999f) + 0.5f) / Tones;
            bool slab = st.shape >= TestGroundScatter.Shapes;
            for (int k = 0; k < shape.Length; k += 3)
            {
                var la = turn * Vector3.Scale(shape[k], scale);
                var lb = turn * Vector3.Scale(shape[k + 1], scale);
                var lc = turn * Vector3.Scale(shape[k + 2], scale);
                var face = Vector3.Cross(lb - la, lc - la).normalized;
                int i0 = v.Count;
                v.Add(foot + la); v.Add(foot + lb); v.Add(foot + lc);
                if (st.laid && slab)
                {
                    n.Add(Rounded(face, turn * shape[k])); n.Add(Rounded(face, turn * shape[k + 1])); n.Add(Rounded(face, turn * shape[k + 2]));
                }
                else
                {
                    n.Add(face); n.Add(face); n.Add(face);
                }
                var tone = new Vector2(column, 0.5f / StoneRows);
                if (st.laid)
                {
                    float h = 0.5f + 0.5f * TestGround.Hash(salt, k, 571);
                    bool lichen = face.y > 0.55f ? !st.worn && h < LaidLichen * (st.dark ? 0.5f : 1f) : h < LaidSideLichen;
                    tone = st.worn && face.y > 0.55f ? new Vector2((Mathf.Floor(Mathf.Lerp(0.6f, 1f, st.tone) * Tones * 0.999f) + 0.5f) / Tones, 0.5f / StoneRows) : lichen ? new Vector2((Mathf.Floor((0.5f + 0.5f * TestGround.Hash(salt, k, 573)) * Tones * 0.999f) + 0.5f) / Tones, 2.5f / StoneRows) : new Vector2(column, (st.dark ? 3.5f : 1.5f) / StoneRows);
                }
                uv.Add(tone); uv.Add(tone); uv.Add(tone);
                tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2);
            }
        }
        return Made("Test ground stones", v, n, uv, tri);
    }

    static Vector3 Rounded(Vector3 face, Vector3 corner) => (face + corner.normalized * LaidRounding).normalized;

    static Vector3[] Lump(int shape)
    {
        float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var p = new[]
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
        };
        int[] f =
        {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
        };
        for (int i = 0; i < p.Length; i++) p[i] = p[i].normalized * (0.5f + 0.17f * TestGround.Hash(i, shape, 501));
        var tris = new Vector3[f.Length];
        for (int i = 0; i < f.Length; i++) tris[i] = p[f[i]];
        return tris;
    }

    static Vector3[] Slab(int shape)
    {
        var p = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            var c = new Vector3((i & 1) == 0 ? -0.5f : 0.5f, (i & 2) == 0 ? -0.5f : 0.5f, (i & 4) == 0 ? -0.5f : 0.5f);
            p[i] = new Vector3(c.x * (0.86f + 0.14f * TestGround.Hash(i, shape, 531)), c.y * (0.8f + 0.2f * TestGround.Hash(i, shape, 533)), c.z * (0.85f + 0.15f * TestGround.Hash(i, shape, 535)));
        }
        int[] f = { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 };
        var tris = new Vector3[f.Length];
        for (int i = 0; i < f.Length; i++) tris[i] = p[f[i]];
        return tris;
    }

    static void Fern(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> tri, TestTuft t, ref int salt)
    {
        int fronds = 6 + (int)(t.tone * 6f);
        float column = (FernColumn + (t.tone > 0.7f ? 1 : 0) + 0.5f) / TuftColumns;
        for (int f = 0; f < fronds; f++)
        {
            salt++;
            float a = (f / (float)fronds + 0.35f * TestGround.Hash(salt, 1, 521)) * Mathf.PI * 2f + t.turn * Mathf.Deg2Rad;
            var outward = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = new Vector3(-outward.z, 0f, outward.x);
            float reach = t.wide * 0.5f * (0.6f + 0.4f * (TestGround.Hash(salt, 2, 521) * 0.5f + 0.5f));
            float rise = t.high * (0.6f + 0.4f * (TestGround.Hash(salt, 3, 521) * 0.5f + 0.5f));
            float wide = reach * 0.2f;
            var foot = t.at + Vector3.down * 0.03f;
            var p1 = foot + outward * reach * 0.3f + Vector3.up * rise * 0.75f;
            var p2 = foot + outward * reach * 0.68f + Vector3.up * rise;
            var tip = foot + outward * reach + Vector3.up * rise * (0.45f + 0.3f * TestGround.Hash(salt, 4, 521));
            var normal = (Vector3.up + outward * 0.3f).normalized;
            int i0 = v.Count;
            v.Add(foot - side * wide * 0.1f); v.Add(foot + side * wide * 0.1f);
            v.Add(p1 - side * wide * 0.9f); v.Add(p1 + side * wide * 0.9f);
            v.Add(p2 - side * wide * 0.75f); v.Add(p2 + side * wide * 0.75f);
            v.Add(tip);
            for (int k = 0; k < 7; k++) n.Add(normal);
            uv.Add(new Vector2(column, 0.06f)); uv.Add(new Vector2(column, 0.06f));
            uv.Add(new Vector2(column, 0.5f)); uv.Add(new Vector2(column, 0.5f));
            uv.Add(new Vector2(column, 0.8f)); uv.Add(new Vector2(column, 0.8f));
            uv.Add(new Vector2(column, 0.94f));
            tri.Add(i0); tri.Add(i0 + 2); tri.Add(i0 + 1);
            tri.Add(i0 + 1); tri.Add(i0 + 2); tri.Add(i0 + 3);
            tri.Add(i0 + 2); tri.Add(i0 + 4); tri.Add(i0 + 3);
            tri.Add(i0 + 3); tri.Add(i0 + 4); tri.Add(i0 + 5);
            tri.Add(i0 + 4); tri.Add(i0 + 6); tri.Add(i0 + 5);
        }
    }

    static void Leaf(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> tri, Vector3 foot, Vector3 outward, float reach, float rise, float wide, float droop, float column)
    {
        var side = new Vector3(-outward.z, 0f, outward.x);
        var p1 = foot + outward * reach * 0.35f + Vector3.up * rise;
        var p2 = foot + outward * reach * 0.72f + Vector3.up * rise * 0.9f;
        var tip = foot + outward * reach + Vector3.up * rise * droop;
        var normal = (Vector3.up + outward * 0.25f).normalized;
        int i0 = v.Count;
        v.Add(foot); v.Add(p1 - side * wide); v.Add(p1 + side * wide); v.Add(p2 - side * wide * 0.8f); v.Add(p2 + side * wide * 0.8f); v.Add(tip);
        for (int k = 0; k < 6; k++) n.Add(normal);
        uv.Add(new Vector2(column, 0.15f)); uv.Add(new Vector2(column, 0.55f)); uv.Add(new Vector2(column, 0.55f)); uv.Add(new Vector2(column, 0.8f)); uv.Add(new Vector2(column, 0.8f)); uv.Add(new Vector2(column, 0.9f));
        tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2);
        tri.Add(i0 + 1); tri.Add(i0 + 3); tri.Add(i0 + 2);
        tri.Add(i0 + 2); tri.Add(i0 + 3); tri.Add(i0 + 4);
        tri.Add(i0 + 3); tri.Add(i0 + 5); tri.Add(i0 + 4);
    }

    static void Nettle(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> tri, TestTuft t, ref int salt)
    {
        float column = (NettleColumn + 0.5f) / TuftColumns;
        int stems = 3 + (int)(t.tone * 5f);
        for (int s = 0; s < stems; s++)
        {
            salt++;
            float a = TestGround.Hash(salt, 1, 551) * Mathf.PI + t.turn * Mathf.Deg2Rad;
            var at = t.at + new Vector3(Mathf.Cos(a * 2f), 0f, Mathf.Sin(a * 2f)) * t.wide * 0.4f * (0.5f + 0.5f * TestGround.Hash(salt, 2, 551));
            float high = t.high * (0.6f + 0.4f * (0.5f + 0.5f * TestGround.Hash(salt, 3, 551)));
            var lean = new Vector3(TestGround.Hash(salt, 4, 551), 0f, TestGround.Hash(salt, 5, 551)) * 0.12f * high;
            var stemSide = new Vector3(0.012f, 0f, 0f);
            int i0 = v.Count;
            v.Add(at - stemSide); v.Add(at + stemSide); v.Add(at + lean + Vector3.up * high);
            for (int k = 0; k < 3; k++) n.Add(Vector3.up);
            uv.Add(new Vector2(column, 0.1f)); uv.Add(new Vector2(column, 0.1f)); uv.Add(new Vector2(column, 0.7f));
            tri.Add(i0); tri.Add(i0 + 2); tri.Add(i0 + 1);
            tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2);
            int pairs = 4;
            for (int k = 1; k <= pairs; k++)
            {
                float f = k / (pairs + 0.6f);
                var node = at + lean * f + Vector3.up * high * f;
                float turn = a + k * Mathf.PI * 0.5f;
                float size = high * 0.22f * (1.1f - 0.5f * f);
                for (int side = -1; side <= 1; side += 2)
                {
                    var outward = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * side;
                    Leaf(v, n, uv, tri, node, outward, size, size * 0.15f, size * 0.32f, -0.35f, column);
                }
            }
        }
    }

    static void Dock(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> tri, TestTuft t, ref int salt)
    {
        float column = (DockColumn + 0.5f) / TuftColumns;
        int leaves = 5 + (int)(t.tone * 4f);
        for (int f = 0; f < leaves; f++)
        {
            salt++;
            float a = (f / (float)leaves + 0.3f * TestGround.Hash(salt, 1, 561)) * Mathf.PI * 2f + t.turn * Mathf.Deg2Rad;
            var outward = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            float reach = t.wide * 0.5f * (0.7f + 0.3f * (0.5f + 0.5f * TestGround.Hash(salt, 2, 561)));
            Leaf(v, n, uv, tri, t.at + Vector3.down * 0.02f, outward, reach, t.high * 0.45f, reach * 0.26f, 0.15f, column);
        }
        if (t.tone > 0.55f)
        {
            var stalk = t.at + Vector3.up * t.high * 1.6f;
            int i0 = v.Count;
            v.Add(t.at + new Vector3(-0.02f, 0f, 0f)); v.Add(t.at + new Vector3(0.02f, 0f, 0f)); v.Add(stalk + new Vector3(-0.04f, -t.high * 0.6f, 0f)); v.Add(stalk + new Vector3(0.04f, -t.high * 0.6f, 0f)); v.Add(stalk);
            for (int k = 0; k < 5; k++) n.Add(Vector3.up);
            for (int k = 0; k < 5; k++) uv.Add(new Vector2(column, 0.05f));
            tri.Add(i0); tri.Add(i0 + 2); tri.Add(i0 + 1); tri.Add(i0 + 1); tri.Add(i0 + 2); tri.Add(i0 + 3); tri.Add(i0 + 2); tri.Add(i0 + 4); tri.Add(i0 + 3);
            tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2); tri.Add(i0 + 1); tri.Add(i0 + 3); tri.Add(i0 + 2); tri.Add(i0 + 2); tri.Add(i0 + 3); tri.Add(i0 + 4);
        }
    }

    static Mesh TuftMesh(List<TestTuft> list)
    {
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var uv = new List<Vector2>();
        var tri = new List<int>();
        int salt = 0;
        foreach (var t in list)
        {
            if (t.kind == TestTuftKind.Fern)
            {
                Fern(v, n, uv, tri, t, ref salt);
                continue;
            }
            if (t.kind == TestTuftKind.Nettle)
            {
                Nettle(v, n, uv, tri, t, ref salt);
                continue;
            }
            if (t.kind == TestTuftKind.Dock)
            {
                Dock(v, n, uv, tri, t, ref salt);
                continue;
            }
            bool rush = t.kind == TestTuftKind.Rush;
            int blades = rush ? 22 : 18 + (int)(t.tone * 14f);
            float column = rush ? (Tones - 0.5f) / TuftColumns : (Mathf.Floor(t.tone * (Tones - 1)) + 0.5f) / TuftColumns;
            for (int b = 0; b < blades; b++)
            {
                salt++;
                float a = (b / (float)blades + 0.3f * TestGround.Hash(salt, 1, 511)) * Mathf.PI * 2f + t.turn * Mathf.Deg2Rad;
                var outward = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float spread = t.wide * 0.5f * Mathf.Sqrt(TestGround.Hash(salt, 2, 511) * 0.5f + 0.5f) * (rush ? 0.4f : 0.6f);
                float high = t.high * (0.55f + 0.45f * (TestGround.Hash(salt, 3, 511) * 0.5f + 0.5f));
                float lean = rush ? 0.12f + 0.12f * TestGround.Hash(salt, 4, 511) : 0.35f + 0.3f * (TestGround.Hash(salt, 4, 511) * 0.5f + 0.5f);
                float wide = rush ? 0.008f : 0.012f + 0.008f * TestGround.Hash(salt, 5, 511);
                var foot = t.at + outward * spread + Vector3.down * 0.03f;
                var side = new Vector3(-outward.z, 0f, outward.x) * wide;
                var mid = foot + outward * high * lean * 0.45f + Vector3.up * high * 0.6f;
                var tip = foot + outward * high * lean * 1.3f + Vector3.up * high * (rush ? 1f : 0.82f);
                var normal = (Vector3.up + outward * 0.4f).normalized;
                int i0 = v.Count;
                v.Add(foot - side); v.Add(foot + side); v.Add(mid - side * 0.7f); v.Add(mid + side * 0.7f); v.Add(tip);
                for (int k = 0; k < 5; k++) n.Add(normal);
                uv.Add(new Vector2(column, 0.06f)); uv.Add(new Vector2(column, 0.06f)); uv.Add(new Vector2(column, 0.55f)); uv.Add(new Vector2(column, 0.55f)); uv.Add(new Vector2(column, 0.94f));
                tri.Add(i0); tri.Add(i0 + 2); tri.Add(i0 + 1);
                tri.Add(i0 + 1); tri.Add(i0 + 2); tri.Add(i0 + 3);
                tri.Add(i0 + 2); tri.Add(i0 + 4); tri.Add(i0 + 3);
            }
        }
        return Made("Test ground tufts", v, n, uv, tri);
    }

    static Mesh Made(string name, List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> tri)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(v);
        mesh.SetNormals(n);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(tri, 0);
        mesh.RecalculateBounds();
        return mesh;
    }
}
