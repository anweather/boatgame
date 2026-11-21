using System.Collections.Generic;
using UnityEngine;

// The building kit (B223; GLOSSARY: building kit; unity/docs/building-kit.md): the one set of materials and parts every built thing in the world is put together from. Its looks (KitLook) are the scene's painted materials, one each, made by the builder; a theme (KitPalette) tints them for an island's people and the tide line darkens them, each kept once (Made). The parts: a post (wet below the tide line), a beam or bearer, a lashing where two pieces cross, a plank, a decking of planks with gaps (DockDeck), a thatched pitch, a woven wall panel and a stone footing. A structure is a recipe of parts.
public class BuildingKit : MonoBehaviour
{
    public Material[] looks = new Material[0];

    public static BuildingKit Instance { get; private set; }

    readonly Dictionary<(KitLook, KitTheme, bool), Material> made = new();
    static Mesh cone, pyramid;

    public IEnumerable<Material> Made
    {
        get
        {
            foreach (var m in looks) if (m != null) yield return m;
            foreach (var m in made.Values) yield return m;
        }
    }

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    public Material For(KitLook look, KitTheme theme = KitTheme.Home, bool wet = false)
    {
        int i = (int)look;
        var painted = i < looks.Length ? looks[i] : null;
        if (painted == null || theme == KitTheme.Home && !wet) return painted;
        if (made.TryGetValue((look, theme, wet), out var m)) return m;
        m = new Material(painted) { name = $"{painted.name}, {theme}{(wet ? ", wet" : "")}", hideFlags = HideFlags.DontSave };
        m.color = KitPalette.Of(painted.color, theme, look, wet);
        made[(look, theme, wet)] = m;
        return m;
    }

    public static Material Of(KitLook look, KitTheme theme = KitTheme.Home, bool wet = false) => Instance != null ? Instance.For(look, theme, wet) : null;

    public static Transform Post(Transform parent, Vector3 foot, Vector3 top, float thick, KitTheme theme = KitTheme.Home, KitLook look = KitLook.Log)
    {
        var post = Round("Post", Of(look, theme), (foot + top) * 0.5f, thick, (top - foot).magnitude, Quaternion.FromToRotation(Vector3.up, top - foot), parent);
        float wetTo = Mathf.Min(KitPalette.TideLine, top.y - 0.1f);
        if (wetTo > foot.y && top.y > foot.y)
        {
            float f = (wetTo - foot.y) / (top.y - foot.y);
            var to = Vector3.Lerp(foot, top, f);
            Round("Post, wet", Of(look, theme, true), (foot + to) * 0.5f, thick * 1.07f, (to - foot).magnitude, Quaternion.FromToRotation(Vector3.up, top - foot), post);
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
        cone ??= Cone(20);
        pyramid ??= Cone(4);
        var go = new GameObject("Thatch");
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = size;
        go.AddComponent<MeshFilter>().sharedMesh = round ? cone : pyramid;
        go.AddComponent<MeshRenderer>().sharedMaterial = Of(KitLook.Thatch, theme);
        return go.transform;
    }

    public static Transform Panel(Transform parent, Vector3 at, Vector3 size, Quaternion turn, KitTheme theme = KitTheme.Home, KitLook look = KitLook.Mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Panel";
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = Of(look, theme);
        return go.transform;
    }

    public static void Footing(Transform parent, Vector3 at, float reach, int stones, int seed, KitTheme theme = KitTheme.Home)
    {
        for (int i = 0; i < stones; i++)
        {
            float a = (i + 0.3f * Seeded.Sine(seed * 53 + i)) / stones * Mathf.PI * 2f;
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Footing stone";
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * reach, Quaternion.Euler(0f, a * Mathf.Rad2Deg * 1.7f, 0f));
            go.transform.localScale = new Vector3(0.3f, 0.18f, 0.25f) * Mathf.Lerp(0.8f, 1.2f, Seeded.Sine(seed * 71 + i));
            go.GetComponent<MeshRenderer>().sharedMaterial = Of(KitLook.Stone, theme);
        }
    }

    static Transform Round(string name, Material m, Vector3 at, float thick, float length, Quaternion turn, Transform parent)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = new Vector3(thick, length * 0.5f, thick);
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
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
        return go.transform;
    }

    public static Mesh Cone(int sides)
    {
        const int rings = 5;
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        for (int ring = 0; ring <= rings; ring++)
        {
            float f = ring / (float)rings;
            float r = 1f - f, y = f - 0.12f * Mathf.Sin(f * Mathf.PI);
            for (int i = 0; i <= sides; i++)
            {
                float a = i / (float)sides * Mathf.PI * 2f;
                verts.Add(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
                normals.Add(new Vector3(Mathf.Cos(a), 0.8f, Mathf.Sin(a)).normalized);
                uvs.Add(new Vector2(i / (float)sides * 6f, f * 2f));
            }
        }
        for (int ring = 0; ring < rings; ring++)
            for (int i = 0; i < sides; i++)
            {
                int a = ring * (sides + 1) + i, b = a + sides + 1;
                tris.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1, a, a + 1, b, a + 1, b + 1, b });
            }
        var mesh = new Mesh { name = "Roof", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }
}
