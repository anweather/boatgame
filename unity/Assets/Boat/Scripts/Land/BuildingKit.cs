using System.Collections.Generic;
using UnityEngine;

// The building kit (B223; GLOSSARY: building kit; unity/docs/building-kit.md): the one set of materials and parts every built thing in the world is put together from. Its looks (KitLook) are the material library's, asked of its face (MaterialFaces, M02): the scene's painted materials, one each, and each tinted by a theme (KitPalette) for an island's people or darkened below the tide line, made once there (Made). The parts: a post (wet below the tide line), a beam or bearer, a lashing where two pieces cross, a plank, a decking of planks with gaps (DockDeck), a thatched pitch (layered grass with a frayed fringe, ThatchShape, drawn many at a time and stirring in the wind), a woven wall panel, a stone footing, a floor and a carved tub (TubShape). A structure is a recipe of parts, and the kit knows each part it made (IsPart), so a bare shape in a structure is found (tools/measure/land/kit.mjs). The thatch is drawn to RoofsDrawnTo, or, once the village's stand-ins band it (BandRoofs, F50), whole and plain (ThatchShape.Plain) as far as each one's dither band keeps it.
public class BuildingKit : MonoBehaviour
{
    public ComputeShader patchCells;
    public Shader chartSheet;

    public static BuildingKit Instance { get; private set; }

    readonly HashSet<Transform> parts = new();
    static Mesh roundRoof, squareRoof, longRoof, roundRoofPlain, squareRoofPlain, longRoofPlain;
    static readonly int TreesId = Shader.PropertyToID("_Trees");
    const int RoofKinds = 3;
    readonly List<Matrix4x4>[] roofs = { new(), new(), new() };
    readonly GraphicsBuffer[] roofBuffers = new GraphicsBuffer[RoofKinds * 2];
    readonly MaterialPropertyBlock[] roofBlocks = new MaterialPropertyBlock[RoofKinds * 2];
    readonly bool[] roofsChanged = new bool[RoofKinds * 2];
    Material straw;
    Bounds roofBounds;
    readonly Vector2[] roofBands = { new Vector2(0f, 1f), Vector2.zero };
    bool roofsBanded;
    public const float RoofsDrawnTo = 600f;

    public int Roofs => roofs[0].Count + roofs[1].Count + roofs[2].Count;

    public IEnumerable<Material> Made => MaterialFaces.Materials.Made;

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        for (int i = 0; i < roofBuffers.Length; i++)
        {
            roofBuffers[i]?.Release();
            roofBuffers[i] = null;
        }
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("BuildingKit.LateUpdate");
        var cam = Camera.main;
        if (cam == null || Roofs == 0) return;
        if (straw == null && Shader.Find(Islands.ForestTreeShader) is { } shader) straw = new Material(shader) { name = "Thatch, frayed", hideFlags = HideFlags.DontSave };
        if (straw == null) return;
        if (!roofsBanded && (roofBounds.ClosestPoint(cam.transform.position) - cam.transform.position).magnitude > RoofsDrawnTo) return;
        roundRoof ??= RoofMesh(ThatchShape.Build(20, 1), "Thatch, round");
        squareRoof ??= RoofMesh(ThatchShape.Build(4, 2), "Thatch, four sides");
        longRoof ??= RoofMesh(ThatchShape.Long(20, 3), "Thatch, long");
        roundRoofPlain ??= RoofMesh(ThatchShape.Plain(20), "Thatch, round, plain");
        squareRoofPlain ??= RoofMesh(ThatchShape.Plain(4), "Thatch, four sides, plain");
        longRoofPlain ??= RoofMesh(ThatchShape.Long(ThatchShape.Plain(20)), "Thatch, long, plain");
        for (int level = 0; level < (roofsBanded ? 2 : 1); level++)
        {
            if (roofsBanded && !TreeLevels.Drawn(roofBands[level])) continue;
            for (int k = 0; k < RoofKinds; k++)
            {
                var list = roofs[k];
                if (list.Count == 0) continue;
                int i = level * RoofKinds + k;
                if (roofBuffers[i] == null || roofsChanged[i])
                {
                    if (roofBuffers[i] == null || roofBuffers[i].count != list.Count)
                    {
                        roofBuffers[i]?.Release();
                        roofBuffers[i] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, list.Count, 64);
                    }
                    roofBuffers[i].SetData(roofsBanded ? Banded(list, roofBands[level]) : list);
                    roofsChanged[i] = false;
                }
                var block = roofBlocks[i] ??= new MaterialPropertyBlock();
                block.SetBuffer(TreesId, roofBuffers[i]);
                var shadows = level == 0 ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
                var rp = new RenderParams(straw) { shadowCastingMode = shadows, receiveShadows = true, worldBounds = roofBounds, matProps = block, renderingLayerMask = 1u | IndoorLight.Roomed };
                Graphics.RenderMeshPrimitives(rp, RoofOf(k, level == 0), 0, list.Count);
            }
        }
    }

    public void BandRoofs(Vector2 whole, Vector2 plain)
    {
        if (roofsBanded && whole == roofBands[0] && plain == roofBands[1]) return;
        roofsBanded = true;
        for (int k = 0; k < RoofKinds; k++)
        {
            if (whole != roofBands[0]) roofsChanged[k] = true;
            if (plain != roofBands[1]) roofsChanged[RoofKinds + k] = true;
        }
        roofBands[0] = whole;
        roofBands[1] = plain;
    }

    public void UnbandRoofs()
    {
        roofsBanded = false;
        roofBands[0] = new Vector2(0f, 1f);
        roofBands[1] = Vector2.zero;
        for (int i = 0; i < roofsChanged.Length; i++) roofsChanged[i] = true;
    }

    static Mesh RoofOf(int k, bool whole) => k switch
    {
        0 => whole ? roundRoof : roundRoofPlain,
        1 => whole ? squareRoof : squareRoofPlain,
        _ => whole ? longRoof : longRoofPlain,
    };

    static List<Matrix4x4> Banded(List<Matrix4x4> list, Vector2 band)
    {
        var banded = new List<Matrix4x4>(list.Count);
        foreach (var m in list) banded.Add(TreeLevels.Banded(m, band));
        return banded;
    }

    static Mesh RoofMesh(ForestShapes.Shape s, string name)
    {
        var m = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        m.SetVertices(s.verts);
        m.SetNormals(s.normals);
        m.SetColors(s.colors);
        m.SetUVs(3, s.sway);
        m.SetTriangles(s.tris, 0);
        m.RecalculateBounds();
        return m;
    }

    void Roof(int k, Matrix4x4 at)
    {
        var p = at.GetColumn(3);
        var b = new Bounds(new Vector3(p.x, p.y, p.z), at.lossyScale * (2.5f * (1f + ThatchShape.Ridge)));
        if (Roofs == 0) roofBounds = b;
        else roofBounds.Encapsulate(b);
        roofs[k].Add(at);
        roofsChanged[k] = roofsChanged[k + RoofKinds] = true;
    }

    public bool Unroof(Vector3 at)
    {
        for (int k = 0; k < RoofKinds; k++)
        {
            var list = roofs[k];
            for (int i = 0; i < list.Count; i++)
            {
                var p = list[i].GetColumn(3);
                if ((new Vector3(p.x, p.y, p.z) - at).sqrMagnitude > 0.01f) continue;
                unroofed.Add((k, list[i]));
                list.RemoveAt(i);
                roofsChanged[k] = roofsChanged[k + RoofKinds] = true;
                return true;
            }
        }
        return false;
    }

    readonly List<(int kind, Matrix4x4 at)> unroofed = new();

    public bool Reroof(Vector3 at)
    {
        for (int i = 0; i < unroofed.Count; i++)
        {
            var (k, m) = unroofed[i];
            var p = m.GetColumn(3);
            if ((new Vector3(p.x, p.y, p.z) - at).sqrMagnitude > 0.01f) continue;
            unroofed.RemoveAt(i);
            roofs[k].Add(m);
            roofsChanged[k] = roofsChanged[k + RoofKinds] = true;
            return true;
        }
        return false;
    }

    public Material For(KitLook look, KitTheme theme = KitTheme.Home, bool wet = false) => Of(look, theme, wet);

    public static Material Of(KitLook look, KitTheme theme = KitTheme.Home, bool wet = false) => MaterialFaces.Materials.For(look, theme, wet);

    static BuildingKit Found => Instance != null ? Instance : Instance = FindFirstObjectByType<BuildingKit>();

    public static bool IsPart(Transform t) => Found != null && Found.parts.Contains(t);

    static Transform Mark(Transform t)
    {
        if (Found != null) Found.parts.Add(t);
        return t;
    }

    public const float WetSleeve = 1.07f;

    public static Transform Post(Transform parent, Vector3 foot, Vector3 top, float thick, KitTheme theme = KitTheme.Home, KitLook look = KitLook.Log)
    {
        var post = Round("Post", Of(look, theme), (foot + top) * 0.5f, thick, (top - foot).magnitude, Quaternion.FromToRotation(Vector3.up, top - foot), parent);
        float wetTo = Mathf.Min(KitPalette.TideLine, top.y - 0.1f);
        if (wetTo > foot.y && top.y > foot.y)
        {
            float f = (wetTo - foot.y) / (top.y - foot.y);
            var sleeve = Round("Post, wet", Of(look, theme, true), foot, 1f, 1f, Quaternion.identity, post);
            sleeve.localRotation = Quaternion.identity;
            sleeve.localPosition = new Vector3(0f, f - 1f, 0f);
            sleeve.localScale = new Vector3(WetSleeve, f, WetSleeve);
        }
        return post;
    }

    public static Transform Beam(Transform parent, Vector3 from, Vector3 to, float thick, KitTheme theme = KitTheme.Home, KitLook look = KitLook.Log, string name = "Beam") =>
        Round(name, Of(look, theme), (from + to) * 0.5f, thick, (to - from).magnitude, Quaternion.FromToRotation(Vector3.up, to - from), parent);

    public static Transform Lashing(Transform parent, Vector3 at, Vector3 along, float round, KitTheme theme = KitTheme.Home) =>
        Round("Lashing", Of(KitLook.Rope, theme), at, round + 0.05f, 0.1f, Quaternion.FromToRotation(Vector3.up, along), parent);

    public static Transform Plank(Transform parent, Vector3 at, Quaternion turn, float length, float wide, float thick, int strip, KitTheme theme = KitTheme.Home)
    {
        var s = new DockDeck.Shape();
        DockDeck.Plank(s, new Vector3(-length * 0.5f, thick * 0.5f, -wide * 0.5f), new Vector3(length * 0.5f, thick * 0.5f, -wide * 0.5f), new Vector3(0f, 0f, wide), thick, strip);
        var t = Drawn("Plank", s, Of(KitLook.WornPlank, theme), parent);
        t.SetPositionAndRotation(at, turn);
        return t;
    }

    public static Transform Decking(Transform parent, float walkWidth, float walkLength, float headWidth, float headDepth, int seed, KitTheme theme = KitTheme.Home) =>
        Drawn("Planks", DockDeck.Build(walkWidth, walkLength, headWidth, headDepth, seed), Of(KitLook.WornPlank, theme), parent);

    public static Transform Pitch(Transform parent, Vector3 at, Vector3 size, Quaternion turn, bool round, KitTheme theme = KitTheme.Home)
    {
        var go = new GameObject("Thatch");
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = size;
        if (Instance != null) Instance.Roof(round ? 0 : 1, Matrix4x4.TRS(at, turn, size));
        return Mark(go.transform);
    }

    public static Transform LongPitch(Transform parent, Vector3 at, float halfLong, float halfAcross, float rise, Quaternion turn)
    {
        var go = new GameObject("Thatch, long");
        go.transform.SetParent(parent, false);
        var size = new Vector3(halfLong / (1f + ThatchShape.Ridge), rise, halfAcross);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = size;
        if (Instance != null) Instance.Roof(2, Matrix4x4.TRS(at, turn, size));
        return Mark(go.transform);
    }

    public static Transform Panel(Transform parent, Vector3 at, Vector3 size, Quaternion turn, KitTheme theme = KitTheme.Home, KitLook look = KitLook.Mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Panel";
        Drop(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = Of(look, theme);
        return Mark(go.transform);
    }

    public static Transform Floor(Transform parent, Vector3 at, float reach, float high, KitTheme theme = KitTheme.Home, KitLook look = KitLook.Earth)
    {
        var floor = Round("Floor", Of(look, theme), at + Vector3.up * (high * 0.5f), reach * 2f, high, Quaternion.identity, parent);
        floor.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return floor;
    }

    public static Transform Tub(Transform parent, Vector3 at, float wide, float high, Quaternion turn, KitTheme theme = KitTheme.Home, KitLook look = KitLook.Pole)
    {
        tub ??= Mesh(TubShape.Build(TubShape.Sides), "Carved tub");
        var go = new GameObject("Tub");
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = new Vector3(wide, high, wide);
        go.AddComponent<MeshFilter>().sharedMesh = tub;
        go.AddComponent<MeshRenderer>().sharedMaterial = Of(look, theme);
        return Mark(go.transform);
    }

    static Mesh tub;

    public static void Footing(Transform parent, Vector3 at, float reach, int stones, int seed, KitTheme theme = KitTheme.Home, float size = 1f)
    {
        for (int i = 0; i < stones; i++)
        {
            float a = (i + 0.3f * Seeded.Sine(seed * 53 + i)) / stones * Mathf.PI * 2f;
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Footing stone";
            Drop(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * reach, Quaternion.Euler(0f, a * Mathf.Rad2Deg * 1.7f, 0f));
            go.transform.localScale = new Vector3(0.3f, 0.18f, 0.25f) * (size * Mathf.Lerp(0.8f, 1.2f, Seeded.Sine(seed * 71 + i)));
            go.GetComponent<MeshRenderer>().sharedMaterial = Of(KitLook.Stone, theme);
            Mark(go.transform);
        }
    }

    public static void Drop(Object thing)
    {
        if (thing == null) return;
        if (Application.isPlaying) Object.Destroy(thing);
        else Object.DestroyImmediate(thing);
    }

    static Transform Round(string name, Material m, Vector3 at, float thick, float length, Quaternion turn, Transform parent)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        Drop(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = new Vector3(thick, length * 0.5f, thick);
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return Mark(go.transform);
    }

    static Mesh Mesh(DockDeck.Shape s, string name)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(s.verts);
        mesh.SetNormals(s.normals);
        mesh.SetUVs(0, s.uvs);
        mesh.SetTriangles(s.tris, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();
        return mesh;
    }

    static Transform Drawn(string name, DockDeck.Shape s, Material m, Transform parent)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(s.verts);
        mesh.SetNormals(s.normals);
        mesh.SetUVs(0, s.uvs);
        mesh.SetTriangles(s.tris, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = m;
        return Mark(go.transform);
    }
}
