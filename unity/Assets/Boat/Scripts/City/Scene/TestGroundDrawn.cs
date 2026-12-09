using UnityEngine;
using UnityEngine.Rendering;

// The test ground drawn (C143): its heights (the core's TestGround) as one mesh, 2 m apart on the ground and wider apart past its edges out to the haze, coloured grass, earth or river bed a point (a texture of a texel a point), with a collider of the same mesh; made when enabled, in the Editor too, and never saved into the scene.
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class TestGroundDrawn : MonoBehaviour
{
    public const float Step = 2f, Beyond = 1600f, Grow = 1.08f;

    public static readonly Color Grass = new(0.3f, 0.42f, 0.17f), Bed = new(0.25f, 0.22f, 0.17f);

    public static Color Earth => KitPalette.SwatchOf(KitLook.Earth).colour;

    Mesh mesh;
    Texture2D look;

    public Mesh Drawn => mesh;

    void OnEnable() => Draw();

    void OnDisable()
    {
        if (mesh != null) DestroyImmediate(mesh);
        if (look != null) DestroyImmediate(look);
        mesh = null;
        look = null;
    }

    public void Draw()
    {
        OnDisable();
        var lines = TestGround.Lines(Step, Beyond, Grow);
        int n = lines.Length;
        var heights = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                heights[j * n + i] = TestGround.Height(lines[i], lines[j]);
        var vertices = new Vector3[n * n];
        var uv = new Vector2[n * n];
        var colours = new Color32[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                vertices[k] = new Vector3(lines[i], heights[k], lines[j]);
                uv[k] = new Vector2((i + 0.5f) / n, (j + 0.5f) / n);
                colours[k] = ColourOf(TestGround.SurfaceOf(heights[k], SlopeAt(heights, lines, n, i, j)));
            }
        var triangles = new int[(n - 1) * (n - 1) * 6];
        int t = 0;
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }
        mesh = new Mesh { name = "Test ground", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        look = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Test ground look", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        look.SetPixels32(colours);
        look.Apply();
        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;
        var block = new MaterialPropertyBlock();
        block.SetTexture("_BaseMap", look);
        GetComponent<MeshRenderer>().SetPropertyBlock(block);
    }

    static float SlopeAt(float[] heights, float[] lines, int n, int i, int j)
    {
        int i0 = Mathf.Max(0, i - 1), i1 = Mathf.Min(n - 1, i + 1), j0 = Mathf.Max(0, j - 1), j1 = Mathf.Min(n - 1, j + 1);
        float dx = (heights[j * n + i1] - heights[j * n + i0]) / (lines[i1] - lines[i0]);
        float dz = (heights[j1 * n + i] - heights[j0 * n + i]) / (lines[j1] - lines[j0]);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    static Color32 ColourOf(TestSurface surface) => surface switch
    {
        TestSurface.Bed => Bed,
        TestSurface.Earth => Earth,
        _ => Grass,
    };
}
