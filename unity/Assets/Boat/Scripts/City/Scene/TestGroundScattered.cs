using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What lies and stands on the test ground drawn (C143's overnight rounds): the scatter of the ground in use (TestGrounds.Current) as meshes made when enabled, in the Editor too, never saved: each stone a rough faceted lump (an icosahedron pushed in and out by a fixed hash, flattened, turned and half sunk), each tuft a clump of thin blades leaning out from its foot (a tussock's arching, a rush's upright), coloured from two small palette pictures by their tone, a blade darker at its foot and paler at its tip; each tree a tapering trunk of six sides under its crown (a conifer's tiers of cones narrowing to its tip, a broadleaf's heap of rough lumps), bark and leaves from a palette by its tone; all cast shadows.
[ExecuteAlways]
public class TestGroundScattered : MonoBehaviour
{
    public Material stones, tufts;

    const int Tones = 8;
    static readonly Color[] StoneTones =
    {
        new(0.42f, 0.4f, 0.36f), new(0.5f, 0.47f, 0.41f), new(0.35f, 0.33f, 0.3f), new(0.56f, 0.53f, 0.42f),
        new(0.46f, 0.42f, 0.35f), new(0.38f, 0.37f, 0.35f), new(0.52f, 0.5f, 0.46f), new(0.44f, 0.41f, 0.32f),
    };
    static readonly Color[] TuftFoot = { new(0.2f, 0.27f, 0.1f), new(0.24f, 0.3f, 0.11f), new(0.3f, 0.3f, 0.14f), new(0.18f, 0.25f, 0.09f) };
    static readonly Color[] TuftTip = { new(0.5f, 0.56f, 0.26f), new(0.66f, 0.62f, 0.36f), new(0.42f, 0.52f, 0.2f), new(0.72f, 0.66f, 0.42f) };
    static readonly Color RushFoot = new(0.16f, 0.24f, 0.09f), RushTip = new(0.42f, 0.5f, 0.22f);

    readonly List<Object> made = new();

    void OnEnable() => Draw();

    void OnDisable()
    {
        foreach (var o in made) if (o != null) DestroyImmediate(o);
        made.Clear();
    }

    public void Draw()
    {
        OnDisable();
        var scatter = TestGrounds.Current.Scatter();
        var stonePalette = Palette("Test ground stone tones", Tones, 1, (i, _) => { var c = StoneTones[i]; c.a = 0f; return c; });
        var tuftPalette = Palette("Test ground tuft tones", Tones, 8, TuftColour);
        Child("Stones", StoneMesh(scatter.stones), stones, stonePalette);
        Child("Tufts", TuftMesh(scatter.tufts), tufts, tuftPalette);
        if (scatter.trees.Count > 0) Child("Trees", TreeMesh(scatter.trees), tufts, Palette("Test ground tree tones", Tones, 2, TreeColour));
    }

    static readonly Color[] Bark = { new(0.24f, 0.2f, 0.16f), new(0.32f, 0.3f, 0.26f), new(0.2f, 0.15f, 0.11f), new(0.38f, 0.35f, 0.3f) };
    static readonly Color[] Needles = { new(0.07f, 0.12f, 0.055f), new(0.055f, 0.1f, 0.06f), new(0.09f, 0.13f, 0.055f), new(0.06f, 0.1f, 0.075f) };
    static readonly Color[] Leaves = { new(0.12f, 0.2f, 0.05f), new(0.15f, 0.22f, 0.06f), new(0.1f, 0.17f, 0.05f), new(0.17f, 0.21f, 0.07f) };

    static Color TreeColour(int i, int j)
    {
        var c = j == 0 ? Bark[i % 4] : i < Tones / 2 ? Needles[i % 4] : Leaves[i % 4];
        c.a = j;
        return c;
    }

    static Mesh TreeMesh(List<TestTree> list)
    {
        var lump = Lump(0);
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var uv = new List<Vector2>();
        var tri = new List<int>();
        int salt = 0;
        foreach (var t in list)
        {
            salt++;
            bool conifer = t.kind == TestTreeKind.Conifer;
            int tone = Mathf.Min(Tones / 2 - 1, (int)(t.tone * Tones / 2));
            var bark = new Vector2((tone + 0.5f) / Tones, 0.25f);
            var leaf = new Vector2(((conifer ? 0 : Tones / 2) + tone + 0.5f) / Tones, 0.75f);
            var turn = Quaternion.Euler(t.lean * 57f, t.turn, 0f);
            float trunkTop = conifer ? 0.95f : 0.7f;
            Cone(v, n, uv, tri, t.foot + Vector3.down * 0.3f, t.foot + turn * Vector3.up * (t.height * trunkTop), t.girth, t.girth * 0.35f, 6, bark);
            if (conifer)
            {
                int tiers = 7 + (int)(t.tone * 5f);
                float from = Mathf.Lerp(0.25f, 0.45f, TestGround.Hash(salt, 1, 811) * 0.5f + 0.5f);
                for (int k = 0; k < tiers; k++)
                {
                    float a = from + (1f - from) * k / tiers - 0.02f, b = from + (1f - from) * (k + 2.2f) / tiers;
                    float wide = t.crown * (1f - 0.85f * k / tiers) * (0.7f + 0.6f * (TestGround.Hash(salt, k, 812) * 0.5f + 0.5f));
                    var aside = new Vector3(TestGround.Hash(salt, k, 818), 0f, TestGround.Hash(salt, k, 819)) * wide * 0.15f;
                    Cone(v, n, uv, tri, t.foot + aside + turn * Vector3.up * (t.height * a), t.foot + turn * Vector3.up * (t.height * Mathf.Min(1f, b)), wide, 0.05f, 7, leaf);
                }
                continue;
            }
            int lumps = 6 + (int)(t.tone * 5f);
            var middle = t.foot + turn * Vector3.up * (t.height - t.crown * 1.1f);
            for (int k = 0; k < lumps; k++)
            {
                var off = new Vector3(TestGround.Hash(salt, k, 813), 0.6f * TestGround.Hash(salt, k, 814), TestGround.Hash(salt, k, 815)) * t.crown * 0.75f;
                float size = t.crown * Mathf.Lerp(0.9f, 1.4f, TestGround.Hash(salt, k, 816) * 0.5f + 0.5f);
                var at = middle + off;
                var spin = Quaternion.Euler(0f, TestGround.Hash(salt, k, 817) * 180f, 0f);
                for (int q = 0; q < lump.Length; q += 3)
                {
                    var a = at + spin * (lump[q] * size);
                    var b = at + spin * (lump[q + 1] * size);
                    var c = at + spin * (lump[q + 2] * size);
                    var face = Vector3.Cross(b - a, c - a).normalized;
                    var outward = ((a + b + c) / 3f - middle).normalized;
                    var normal = (face + outward).normalized;
                    int i0 = v.Count;
                    v.Add(a); v.Add(b); v.Add(c);
                    n.Add(normal); n.Add(normal); n.Add(normal);
                    uv.Add(leaf); uv.Add(leaf); uv.Add(leaf);
                    tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2);
                }
            }
        }
        return Made("Test ground trees", v, n, uv, tri);
    }

    static void Cone(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> tri, Vector3 foot, Vector3 top, float footRadius, float topRadius, int sides, Vector2 tone)
    {
        var up = (top - foot).normalized;
        var side = Vector3.Cross(up, Vector3.forward).sqrMagnitude > 1e-4f ? Vector3.Cross(up, Vector3.forward).normalized : Vector3.right;
        var other = Vector3.Cross(up, side);
        int i0 = v.Count;
        for (int s = 0; s < sides; s++)
        {
            float a = s * Mathf.PI * 2f / sides;
            var out_ = side * Mathf.Cos(a) + other * Mathf.Sin(a);
            var slope = (out_ * (top - foot).magnitude + up * (footRadius - topRadius)).normalized;
            v.Add(foot + out_ * footRadius); v.Add(top + out_ * topRadius);
            n.Add(slope); n.Add(slope);
            uv.Add(tone); uv.Add(tone);
        }
        for (int s = 0; s < sides; s++)
        {
            int a = i0 + s * 2, b = i0 + (s + 1) % sides * 2;
            tri.Add(a); tri.Add(a + 1); tri.Add(b);
            tri.Add(b); tri.Add(a + 1); tri.Add(b + 1);
        }
    }

    static Color TuftColour(int i, int j)
    {
        float up = j / 7f;
        Color c = i == Tones - 1 ? Color.Lerp(RushFoot, RushTip, up) : Color.Lerp(TuftFoot[i % 4], TuftTip[(i + i / 4) % 4], up * up);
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

    void Child(string name, Mesh mesh, Material material, Texture2D palette)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.On;
        var block = new MaterialPropertyBlock();
        block.SetTexture("_BaseMap", palette);
        r.SetPropertyBlock(block);
        made.Add(go);
        made.Add(mesh);
    }

    static Mesh StoneMesh(List<TestStone> list)
    {
        var shapes = new Vector3[TestGroundScatter.Shapes][];
        for (int s = 0; s < shapes.Length; s++) shapes[s] = Lump(s);
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var uv = new List<Vector2>();
        var tri = new List<int>();
        foreach (var st in list)
        {
            var shape = shapes[st.shape];
            var turn = Quaternion.Euler(0f, st.turn, 0f);
            var scale = new Vector3(st.size, st.size * st.flat, st.size * (0.7f + 0.3f * st.tone));
            var foot = st.at + Vector3.down * st.size * st.flat * 0.35f;
            var tone = new Vector2((Mathf.Floor(st.tone * Tones) + 0.5f) / Tones, 0.5f);
            for (int k = 0; k < shape.Length; k += 3)
            {
                var a = foot + turn * Vector3.Scale(shape[k], scale);
                var b = foot + turn * Vector3.Scale(shape[k + 1], scale);
                var c = foot + turn * Vector3.Scale(shape[k + 2], scale);
                var face = Vector3.Cross(b - a, c - a).normalized;
                int i0 = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(face); n.Add(face); n.Add(face);
                uv.Add(tone); uv.Add(tone); uv.Add(tone);
                tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2);
            }
        }
        return Made("Test ground stones", v, n, uv, tri);
    }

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

    static Mesh TuftMesh(List<TestTuft> list)
    {
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var uv = new List<Vector2>();
        var tri = new List<int>();
        int salt = 0;
        foreach (var t in list)
        {
            bool rush = t.kind == TestTuftKind.Rush;
            int blades = rush ? 22 : 18 + (int)(t.tone * 14f);
            float column = rush ? (Tones - 0.5f) / Tones : (Mathf.Floor(t.tone * (Tones - 1)) + 0.5f) / Tones;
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
