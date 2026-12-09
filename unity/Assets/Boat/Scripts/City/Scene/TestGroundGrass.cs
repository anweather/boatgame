using UnityEngine;
using UnityEngine.Rendering;

// The test ground's grass round the eye drawn (C143's overnight round 2): the core's TestGroundBlades within Reach of the test ground's camera as one mesh, made again when the camera has moved more than Moved from where it was last made (looked at as each camera begins to draw, in the Editor too), each blade three triangles narrowing to its tip, bending out, a seeding stem taller, straighter and pale, its colour from a small palette by how lush it is, darker at its foot; never saved.
[ExecuteAlways]
public class TestGroundGrass : MonoBehaviour
{
    public const float Reach = 36f, Moved = 3f;
    public Material blades;
    public string cameraName = "Test ground camera";

    static readonly Color DryFoot = new(0.3f, 0.3f, 0.14f), DryTip = new(0.6f, 0.57f, 0.33f), LushFoot = new(0.13f, 0.21f, 0.07f), LushTip = new(0.33f, 0.46f, 0.15f);

    Mesh mesh;
    Texture2D palette;
    GameObject drawn;
    Vector2 madeAt = new(float.MaxValue, float.MaxValue);

    void OnEnable() => RenderPipelineManager.beginCameraRendering += Look;

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= Look;
        if (drawn != null) DestroyImmediate(drawn);
        if (mesh != null) DestroyImmediate(mesh);
        if (palette != null) DestroyImmediate(palette);
        madeAt = new Vector2(float.MaxValue, float.MaxValue);
    }

    void Look(ScriptableRenderContext context, Camera cam)
    {
        if (cam.name != cameraName) return;
        var at = new Vector2(cam.transform.position.x, cam.transform.position.z);
        if (Vector2.Distance(at, madeAt) > Moved) Make(at);
    }

    public void Make(Vector2 at)
    {
        madeAt = at;
        if (palette == null) palette = Palette();
        if (drawn == null)
        {
            drawn = new GameObject("Grass round the eye", typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
            drawn.transform.SetParent(transform, false);
            var r = drawn.GetComponent<MeshRenderer>();
            r.sharedMaterial = blades;
            r.shadowCastingMode = ShadowCastingMode.On;
            var block = new MaterialPropertyBlock();
            block.SetTexture("_BaseMap", palette);
            r.SetPropertyBlock(block);
        }
        if (mesh == null)
        {
            mesh = new Mesh { name = "Test ground grass", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
            drawn.GetComponent<MeshFilter>().sharedMesh = mesh;
        }
        var list = TestGroundBlades.Around(at, Reach);
        var v = new Vector3[list.Count * 5];
        var n = new Vector3[list.Count * 5];
        var uv = new Vector2[list.Count * 5];
        var tri = new int[list.Count * 9];
        for (int b = 0; b < list.Count; b++)
        {
            var bl = list[b];
            float a = bl.turn * Mathf.Deg2Rad;
            var face = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = new Vector3(-face.z, 0f, face.x) * bl.wide;
            var foot = bl.foot + Vector3.down * 0.02f;
            var mid = foot + face * bl.high * bl.lean * 0.35f + Vector3.up * bl.high * 0.55f;
            float high = bl.high * (1f + 0.9f * bl.seed);
            var tip = foot + face * high * bl.lean * (1f - 0.6f * bl.seed) + Vector3.up * high * (1f - 0.3f * bl.lean);
            int k = b * 5;
            v[k] = foot - side; v[k + 1] = foot + side; v[k + 2] = mid - side * 0.7f; v[k + 3] = mid + side * 0.7f; v[k + 4] = tip;
            var up = (Vector3.up + face * 0.3f).normalized;
            for (int q = 0; q < 5; q++) n[k + q] = up;
            float x = bl.seed > 0f ? 0.5f / 16f : (Mathf.Floor(bl.lush * 15.99f) + 0.5f) / 16f;
            uv[k] = uv[k + 1] = new Vector2(x, 0.07f);
            uv[k + 2] = uv[k + 3] = new Vector2(x, 0.5f);
            uv[k + 4] = new Vector2(x, bl.seed > 0f ? 1f : 0.93f);
            int t = b * 9;
            tri[t] = k; tri[t + 1] = k + 2; tri[t + 2] = k + 1;
            tri[t + 3] = k + 1; tri[t + 4] = k + 2; tri[t + 5] = k + 3;
            tri[t + 6] = k + 2; tri[t + 7] = k + 4; tri[t + 8] = k + 3;
        }
        mesh.Clear();
        mesh.vertices = v;
        mesh.normals = n;
        mesh.uv = uv;
        mesh.triangles = tri;
        mesh.RecalculateBounds();
    }

    static Texture2D Palette()
    {
        var t = new Texture2D(16, 8, TextureFormat.RGBA32, false) { name = "Test ground grass tones", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        for (int j = 0; j < 8; j++)
            for (int i = 0; i < 16; i++)
            {
                float lush = i / 15f, up = j / 7f;
                var c = Color.Lerp(Color.Lerp(DryFoot, LushFoot, lush), Color.Lerp(DryTip, LushTip, lush), up);
                c.a = 1f;
                t.SetPixel(i, j, c);
            }
        t.Apply(false);
        return t;
    }
}
