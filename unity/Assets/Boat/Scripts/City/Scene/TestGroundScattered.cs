using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What lies and stands on the test ground drawn (C143's overnight rounds): the scatter of the ground in use (TestGrounds.Current) as meshes made when enabled, in the Editor too, never saved: each stone a rough faceted lump (an icosahedron pushed in and out by a fixed hash, flattened, turned and half sunk), a stone laid by hand (TestStone.laid) paler and weathered (a step's tread, TestStone.worn, its top walked pale and bare) (a dark one, TestStone.dark, damp and earthy: a log cabin's plinth), lichen or moss on most faces that look up and a few that do not, its edges softened in the light, leaning by its tilt, each tuft a clump of thin blades leaning out from its foot (a tussock's arching, a rush's upright) or a fern's fronds arching out and down, coloured from small palette pictures by their tone, a blade darker at its foot and paler at its tip; the trees, snags, logs and shrubs by TestGroundTrees, the bark in its own material (no light through it) and the leaves in the tufts', made leafy (_Leafy: leaf shades and a ragged edge, a hedge's less, as its face is dense; a conifer's whorls apart and solid past the square, as cutting them there cost more than it showed (near the square they are among the leaves)), pale bark marked (_Bark); a cottage's thatch or turf (the built ground's GabledThatch) in the tufts' material, coloured from a straw palette (fresh and old straw and turf, lit and its lips' shadow), not lit through as grass is; all cast shadows. The village's kit drawn in cells (lod-r1), each a LODGroup: whole, its thatch fringed, to FringeTo; its thatch bare and its yard things left out to NearTo; the kit's plain shapes in one paletted draw to MiddleTo; its skyline (only the biggest shapes) to SkylineTo; past that nothing; the furniture inside in its own small cells, drawn only within InsideTo; LevelsOff draws it as before, one mesh a look over the whole village and its thatch fringed at every distance (a before for the pictures).
[ExecuteAlways]
public class TestGroundScattered : MonoBehaviour
{
    public Material stones, tufts, bark;

    const float Leafy = 1f;
    const float HedgeLeafy = 0.6f;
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
        var stonePalette = Palette("Test ground stone tones", TestGroundStones.Tones, TestGroundStones.Rows, TestGroundStones.Colour);
        var tuftPalette = Palette("Test ground tuft tones", TestGroundTufts.Columns, TestGroundTufts.Rows, TestGroundTufts.Colour);
        Child("Stones", TestGroundStones.Of(scatter.stones), stones, stonePalette);
        Child("Tufts", TestGroundTufts.Of(scatter.tufts), tufts, tuftPalette);
        var built = LevelsOff ? TestGrounds.Current.Built() : TestGrounds.Current.Built(QuarterPieces.Near);
        if (built != null)
        {
            var straw = Palette("Test ground straw", GabledThatch.StrawColumns, GabledThatch.StrawRows, StrawPicture.Colour);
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
        if (built.thatch.Count > 0) Child("Thatch", TestGroundShape.Drawn("Test ground thatch", built.thatch.vertices, built.thatch.normals, built.thatch.uvs, built.thatch.triangles), tufts, straw, 0f, 0f, 0f);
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
        var mesh = TestGroundShape.Drawn("Test ground thatch", v, t.normals, t.uvs, t.triangles);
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

    Texture2D Palette(string name, int w, int h, System.Func<int, int, Color> colour)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) t.SetPixel(i, j, colour(i, j));
        t.Apply(false);
        made.Add(t);
        return t;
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
}
