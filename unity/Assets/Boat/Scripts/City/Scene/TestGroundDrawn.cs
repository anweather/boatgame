using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The test ground drawn (C143): its heights (the core's TestGround) as one mesh, a metre apart on the ground and wider apart past its edges out to the haze, with a collider of the same mesh; coloured by a picture of half-metre points over the square, each the core's look there blended (river bed, mud and shingle at the water, earth on the steep and the worn lines, grass lush in the hollows and by the water and dry on the crowns), so no edge runs in steps, past the square each edge's last 60 m folded back and forth, so the ground beyond keeps its edge's look; the depth under the river's water a picture of its own for the water's shader (_TestGroundDepth, a metre a point, 3 m at its darkest); made when enabled, in the Editor too, and never saved into the scene.
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class TestGroundDrawn : MonoBehaviour
{
    public const float Step = 1f, Beyond = 1600f, Grow = 1.05f, LookStep = 0.5f;
    const float HollowReach = 6f;

    public static readonly Color LushGrass = new(0.17f, 0.3f, 0.08f), DryGrass = new(0.34f, 0.37f, 0.16f), Seeding = new(0.5f, 0.46f, 0.3f), Bed = new(0.22f, 0.2f, 0.15f);

    public static Color Earth => KitPalette.SwatchOf(KitLook.Earth).colour;
    public static Color Wet => Earth * 0.5f;
    public static Color Shingle => Color.Lerp(KitPalette.SwatchOf(KitLook.Stone).colour, Earth, 0.25f);

    public const float DeepestDrawn = 3f;

    Mesh mesh;
    Texture2D look, depth;

    public Mesh Drawn => mesh;

    void OnEnable() => Draw();

    void OnDisable()
    {
        if (mesh != null) DestroyImmediate(mesh);
        if (look != null) DestroyImmediate(look);
        if (depth != null) DestroyImmediate(depth);
        mesh = null;
        look = null;
        depth = null;
    }

    public void Draw()
    {
        OnDisable();
        int m = Mathf.RoundToInt(TestGround.Size / LookStep) + 1;
        var fine = new float[m * m];
        Parallel.For(0, m, j =>
        {
            for (int i = 0; i < m; i++) fine[j * m + i] = TestGround.Height(i * LookStep, j * LookStep);
        });
        var colours = new Color32[m * m];
        Color earth = Earth, wet = Wet, shingle = Shingle;
        int reach = Mathf.RoundToInt(HollowReach / LookStep);
        Parallel.For(0, m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                float h = fine[j * m + i];
                float dx = (At(fine, m, i + 1, j) - At(fine, m, i - 1, j)) / (2f * LookStep);
                float dz = (At(fine, m, i, j + 1) - At(fine, m, i, j - 1)) / (2f * LookStep);
                float around = (At(fine, m, i + reach, j) + At(fine, m, i - reach, j) + At(fine, m, i, j + reach) + At(fine, m, i, j - reach)) * 0.25f;
                var l = TestGround.Look(i * LookStep, j * LookStep, h, Mathf.Sqrt(dx * dx + dz * dz), around - h);
                var grass = Color.Lerp(Color.Lerp(DryGrass, LushGrass, l.lush), Seeding, l.seeding * 0.55f);
                var c = grass * l.Grass + earth * l.earth + wet * l.mud + shingle * l.shingle + Bed * l.bed;
                c.a = l.Grass;
                colours[j * m + i] = c;
            }
        });

        var lines = TestGround.Lines(Step, Beyond, Grow);
        int n = lines.Length;
        var vertices = new Vector3[n * n];
        var uv = new Vector2[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = lines[i], z = lines[j];
                int fi = Mathf.RoundToInt(x / LookStep), fj = Mathf.RoundToInt(z / LookStep);
                bool inside = x >= 0f && x <= TestGround.Size && z >= 0f && z <= TestGround.Size && Mathf.Abs(fi * LookStep - x) < 1e-3f && Mathf.Abs(fj * LookStep - z) < 1e-3f;
                float y = inside ? fine[fj * m + fi] : TestGround.Height(x, z);
                int k = j * n + i;
                vertices[k] = new Vector3(x, y, z);
                uv[k] = new Vector2((Folded(x) / LookStep + 0.5f) / m, (Folded(z) / LookStep + 0.5f) / m);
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
        look = new Texture2D(m, m, TextureFormat.RGBA32, true) { name = "Test ground look", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.DontSave };
        look.SetPixels32(colours);
        look.Apply(true);
        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;
        int side = Mathf.RoundToInt(TestGround.Size) + 1, every = Mathf.RoundToInt(1f / LookStep);
        var under = new Color32[side * side];
        for (int j = 0; j < side; j++)
            for (int i = 0; i < side; i++)
            {
                float below = Mathf.Clamp01((TestGround.Water - fine[j * every * m + i * every]) / DeepestDrawn);
                under[j * side + i] = new Color32((byte)Mathf.RoundToInt(below * 255f), 0, 0, 255);
            }
        depth = new Texture2D(side, side, TextureFormat.RGBA32, false, true) { name = "Test ground depth", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        depth.SetPixels32(under);
        depth.Apply(false);
        Shader.SetGlobalTexture("_TestGroundDepth", depth);
        Shader.SetGlobalVector("_TestGroundDepthArea", new Vector4(-0.5f, -0.5f, side, side));
        var block = new MaterialPropertyBlock();
        block.SetTexture("_BaseMap", look);
        GetComponent<MeshRenderer>().SetPropertyBlock(block);
    }

    static float Folded(float v) => TestGround.Folded(v);

    static float At(float[] fine, int m, int i, int j) => fine[Mathf.Clamp(j, 0, m - 1) * m + Mathf.Clamp(i, 0, m - 1)];
}
