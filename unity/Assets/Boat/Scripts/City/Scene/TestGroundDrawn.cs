using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The test ground drawn (C143): the test ground in use (TestGrounds.Current, the river valley by default): its heights as one mesh, a metre apart on the ground and wider apart past its edges out to the haze, with a collider of the same mesh; coloured by a picture of half-metre points over the square, each the core's look there blended (river bed, mud and shingle at the water, earth on the steep and the worn lines, grass lush in the hollows and by the water and dry on the crowns), so no edge runs in steps, past the square the ground beyond the square coloured from its own look at its own place in a coarser picture (3 m a point, _TestGroundFar), met by the square's edge folded back over the first metres past it, or, where the ground mirrors its whole square beyond (the field), the square's picture mirrored with it; the depth under the water a picture of its own for the water's shader (_TestGroundDepth, a metre a point, 3 m at its darkest), in its green and blue where a rippled ground (ITestGround.Rippled) has sand and wet sand, for the ground's ripples and sheen; water that lies at its own level (a stream falling, a tarn, a pond: ITestGround.WaterAt) drawn as a mesh of its own over the wet metres in the water's material; the square as large as the ground says (ITestGround.Size); a steep face darker toward its foot and at the water's mark (TestGrounds.FaceShade), a ground's cover read twice a few metres apart where it says its edges are ragged (ITestGround.Ragged: the fjord's and the mountain's snow and heather in soft torn edges, not strokes), and its bright cover (snow, foam) blurred over that reach at its edge, the bare face grained as granite where the ground says so (ITestGround.Granite, _TestGroundGranite); bare ground strewn with fallen leaves where it says so (ITestGround.Littered, _TestGroundLitter); a steep face's normals steadied over the 5 m round each point (the 1 m grid's columns down a cliff each faced their own way and striped it); made when enabled, in the Editor too, and never saved into the scene.
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class TestGroundDrawn : MonoBehaviour
{
    public const float Step = 1f, Beyond = 1600f, Grow = 1.03f, LookStep = 0.5f, FarStep = 3f, SteadyFrom = 0.8f, SteadyFull = 0.55f, SoftFrom = 0.5f;
    public const int SteadyReach = 2;
    const float HollowReach = 6f;

    public static readonly Color LushGrass = new(0.17f, 0.3f, 0.08f), DryGrass = new(0.34f, 0.37f, 0.16f), Seeding = new(0.5f, 0.46f, 0.3f), Bed = new(0.22f, 0.2f, 0.15f);

    public static Color Earth => KitPalette.SwatchOf(KitLook.Earth).colour;
    public static Color Wet => Earth * 0.5f;
    public static Color Shingle => Color.Lerp(KitPalette.SwatchOf(KitLook.Stone).colour, Earth, 0.25f);

    public const float DeepestDrawn = 3f;

    public Material water;

    Mesh mesh, waters;
    Texture2D look, depth, far;
    GameObject watersShown;

    public Mesh Drawn => mesh;

    void OnEnable() => Draw();

    void OnDisable()
    {
        if (mesh != null) DestroyImmediate(mesh);
        if (look != null) DestroyImmediate(look);
        if (depth != null) DestroyImmediate(depth);
        if (far != null) DestroyImmediate(far);
        if (waters != null) DestroyImmediate(waters);
        if (watersShown != null) DestroyImmediate(watersShown);
        mesh = null;
        look = null;
        depth = null;
        far = null;
    }

    public void Draw()
    {
        OnDisable();
        var ground = TestGrounds.Current;
        var palette = ground.Palette;
        float size = ground.Size;
        int m = Mathf.RoundToInt(size / LookStep) + 1;
        var fine = new float[m * m];
        Parallel.For(0, m, j =>
        {
            for (int i = 0; i < m; i++) fine[j * m + i] = ground.Height(i * LookStep, j * LookStep);
        });
        var colours = new Color32[m * m];
        bool rippled = ground.Rippled;
        var shore = rippled ? new Color32[m * m] : null;
        int reach = Mathf.RoundToInt(HollowReach / LookStep);
        Parallel.For(0, m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                float h = fine[j * m + i];
                float dx = (At(fine, m, i + 1, j) - At(fine, m, i - 1, j)) / (2f * LookStep);
                float dz = (At(fine, m, i, j + 1) - At(fine, m, i, j - 1)) / (2f * LookStep);
                float around = (At(fine, m, i + reach, j) + At(fine, m, i - reach, j) + At(fine, m, i, j + reach) + At(fine, m, i, j - reach)) * 0.25f;
                float x = i * LookStep, z = j * LookStep, slope = Mathf.Sqrt(dx * dx + dz * dz);
                var c = Seen(ground, palette, x, z, h, slope, around - h);
                if (rippled)
                {
                    var l = ground.Look(x, z, h, slope, around - h);
                    shore[j * m + i] = new Color32(0, (byte)Mathf.RoundToInt(Mathf.Clamp01(l.sand + l.bed) * 255f), (byte)Mathf.RoundToInt(Mathf.Clamp01(l.bed) * 255f), 0);
                }
                if (slope > TestGrounds.FaceFrom)
                {
                    float highest = h, lowest = h;
                    foreach (float r in TestGrounds.FaceReach)
                    {
                        int s = Mathf.RoundToInt(r / LookStep);
                        for (int a = 0; a < 8; a++)
                        {
                            float v = At(fine, m, i + Around[a].x * s, j + Around[a].y * s);
                            highest = Mathf.Max(highest, v);
                            lowest = Mathf.Min(lowest, v);
                        }
                    }
                    float shade = TestGrounds.FaceShade(x, z, slope, h, highest, lowest, ground.Water);
                    c = new Color(c.r * shade, c.g * shade, c.b * shade, c.a);
                }
                colours[j * m + i] = c;
            }
        });
        if (ground.Ragged > 0f) colours = Softened(colours, m, Mathf.RoundToInt(ground.Ragged / LookStep));
        Shader.SetGlobalFloat("_TestGroundGranite", ground.Granite ? 1f : 0f);
        Shader.SetGlobalFloat("_TestGroundLitter", ground.Littered ? 1f : 0f);

        var lines = TestGround.Lines(ground.MeshStep, Beyond, Grow, size);
        int n = lines.Length;
        var vertices = new Vector3[n * n];
        var uv = new Vector2[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = lines[i], z = lines[j];
                int fi = Mathf.RoundToInt(x / LookStep), fj = Mathf.RoundToInt(z / LookStep);
                bool inside = x >= 0f && x <= size && z >= 0f && z <= size && Mathf.Abs(fi * LookStep - x) < 1e-3f && Mathf.Abs(fj * LookStep - z) < 1e-3f;
                float y = inside ? fine[fj * m + fi] : ground.Height(x, z);
                int k = j * n + i;
                vertices[k] = new Vector3(x, y, z);
                uv[k] = new Vector2((ground.Folded(x) / LookStep + 0.5f) / m, (ground.Folded(z) / LookStep + 0.5f) / m);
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
        mesh.normals = Steadied(mesh.normals, n);
        mesh.RecalculateBounds();
        look = new Texture2D(m, m, TextureFormat.RGBA32, true) { name = "Test ground look", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.DontSave };
        look.SetPixels32(colours);
        look.Apply(true);
        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;
        int side = Mathf.RoundToInt(size) + 1, every = Mathf.RoundToInt(1f / LookStep);
        var surface = new float[side * side];
        Parallel.For(0, side, j =>
        {
            for (int i = 0; i < side; i++) surface[j * side + i] = ground.WaterAt(i, j);
        });
        var under = new Color32[side * side];
        for (int j = 0; j < side; j++)
            for (int i = 0; i < side; i++)
            {
                float below = Mathf.Clamp01((Mathf.Max(ground.Water, surface[j * side + i]) - fine[j * every * m + i * every]) / DeepestDrawn);
                var wet = rippled ? shore[j * every * m + i * every] : default;
                under[j * side + i] = new Color32((byte)Mathf.RoundToInt(below * 255f), wet.g, wet.b, 255);
            }
        depth = new Texture2D(side, side, TextureFormat.RGBA32, false, true) { name = "Test ground depth", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        depth.SetPixels32(under);
        depth.Apply(false);
        Shader.SetGlobalTexture("_TestGroundDepth", depth);
        Shader.SetGlobalVector("_TestGroundDepthArea", new Vector4(-0.5f, -0.5f, side, side));
        var block = new MaterialPropertyBlock();
        block.SetTexture("_BaseMap", look);
        block.SetVector("_TestGroundFold", new Vector4(size, ground.FoldBand, m, LookStep));
        far = ground.FoldBand < size ? Far(ground, palette, size) : null;
        block.SetTexture("_TestGroundFar", far != null ? far : Texture2D.grayTexture);
        block.SetVector("_TestGroundFarArea", new Vector4(-Beyond, -Beyond, size + 2f * Beyond, size + 2f * Beyond));
        GetComponent<MeshRenderer>().SetPropertyBlock(block);
        Waters(surface, fine, side, m, every);
    }

    static Texture2D Far(ITestGround ground, TestPalette palette, float size)
    {
        float from = -Beyond, span = size + 2f * Beyond;
        int n = Mathf.RoundToInt(span / FarStep) + 1;
        var heights = new float[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Height(from + i * FarStep, from + j * FarStep);
        });
        var colours = new Color32[n * n];
        int reach = Mathf.Max(1, Mathf.RoundToInt(HollowReach / FarStep));
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float h = heights[j * n + i];
                float dx = (At(heights, n, i + 1, j) - At(heights, n, i - 1, j)) / (2f * FarStep);
                float dz = (At(heights, n, i, j + 1) - At(heights, n, i, j - 1)) / (2f * FarStep);
                float around = (At(heights, n, i + reach, j) + At(heights, n, i - reach, j) + At(heights, n, i, j + reach) + At(heights, n, i, j - reach)) * 0.25f;
                var c = Seen(ground, palette, from + i * FarStep, from + j * FarStep, h, Mathf.Sqrt(dx * dx + dz * dz), around - h);
                colours[j * n + i] = float.IsNaN(c.r + c.g + c.b + c.a) ? new Color32(80, 80, 60, 128) : (Color32)c;
            }
        });
        var texture = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "Test ground far look", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.DontSave };
        texture.SetPixels32(colours);
        texture.Apply(true);
        return texture;
    }

    void Waters(float[] surface, float[] fine, int side, int m, int every)
    {
        var v = new System.Collections.Generic.List<Vector3>();
        var tri = new System.Collections.Generic.List<int>();
        bool Wet(int i, int j) => surface[j * side + i] > fine[j * every * m + i * every];
        for (int j = 0; j < side - 1; j++)
            for (int i = 0; i < side - 1; i++)
            {
                if (!Wet(i, j) && !Wet(i + 1, j) && !Wet(i, j + 1) && !Wet(i + 1, j + 1)) continue;
                float most = float.NegativeInfinity;
                for (int k = 0; k < 4; k++) most = Mathf.Max(most, surface[(j + k / 2) * side + i + k % 2]);
                int i0 = v.Count;
                for (int k = 0; k < 4; k++)
                {
                    int a = i + k % 2, b = j + k / 2;
                    float y = surface[b * side + a];
                    v.Add(new Vector3(a, y > float.NegativeInfinity ? y : most, b));
                }
                tri.Add(i0); tri.Add(i0 + 2); tri.Add(i0 + 1);
                tri.Add(i0 + 1); tri.Add(i0 + 2); tri.Add(i0 + 3);
            }
        if (v.Count == 0 || water == null) return;
        waters = new Mesh { name = "Test ground waters", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        waters.SetVertices(v);
        waters.SetTriangles(tri, 0);
        waters.RecalculateNormals();
        waters.RecalculateBounds();
        watersShown = new GameObject("Test ground waters", typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
        watersShown.transform.SetParent(transform, false);
        watersShown.GetComponent<MeshFilter>().sharedMesh = waters;
        var r = watersShown.GetComponent<MeshRenderer>();
        r.sharedMaterial = water;
        r.shadowCastingMode = ShadowCastingMode.Off;
    }

    static readonly Vector2Int[] Around = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1), new(1, 1), new(-1, 1), new(1, -1), new(-1, -1) };

    static Color32[] Softened(Color32[] colours, int m, int reach)
    {
        var across = new Color32[colours.Length];
        Parallel.For(0, m, j => Box(colours, across, m, reach, j * m, 1));
        var both = new Color32[colours.Length];
        Parallel.For(0, m, i => Box(across, both, m, reach, i, m));
        var soft = new Color32[colours.Length];
        Parallel.For(0, m * m, k =>
        {
            var a = colours[k];
            var b = both[k];
            float bright = Mathf.Max(a.r + a.g + a.b, b.r + b.g + b.b) / 765f;
            float w = Mathf.Clamp01((bright - SoftFrom) / 0.15f);
            soft[k] = Color32.Lerp(a, b, w);
        });
        return soft;
    }

    static void Box(Color32[] from, Color32[] into, int m, int reach, int start, int stride)
    {
        int r = 0, g = 0, b = 0, a = 0, count = 0;
        for (int t = -reach; t < m + reach; t++)
        {
            int add = t + reach, drop = t - reach - 1;
            if (add < m) { var c = from[start + add * stride]; r += c.r; g += c.g; b += c.b; a += c.a; count++; }
            if (drop >= 0 && drop < m) { var c = from[start + drop * stride]; r -= c.r; g -= c.g; b -= c.b; a -= c.a; count--; }
            if (t >= 0 && t < m) into[start + t * stride] = new Color32((byte)(r / count), (byte)(g / count), (byte)(b / count), (byte)(a / count));
        }
    }

    static Color Seen(ITestGround ground, TestPalette palette, float x, float z, float h, float slope, float hollow)
    {
        float ragged = ground.Ragged;
        if (ragged <= 0f) return palette.Of(ground.Look(x, z, h, slope, hollow));
        var a = TestGrounds.Rag(x, z, ragged, 2301);
        var b = TestGrounds.Rag(x, z, ragged, 2311);
        var one = palette.Of(ground.Look(x + a.x, z + a.y, h, slope, hollow));
        var two = palette.Of(ground.Look(x - b.x, z - b.y, h, slope, hollow));
        return (one + two) * 0.5f;
    }

    static float At(float[] fine, int m, int i, int j) => fine[Mathf.Clamp(j, 0, m - 1) * m + Mathf.Clamp(i, 0, m - 1)];

    static Vector3[] Steadied(Vector3[] normals, int n)
    {
        var steadied = (Vector3[])normals.Clone();
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var own = normals[j * n + i];
                if (own.y >= SteadyFrom) continue;
                var sum = Vector3.zero;
                for (int dj = -SteadyReach; dj <= SteadyReach; dj++)
                    for (int di = -SteadyReach; di <= SteadyReach; di++)
                    {
                        int a = Mathf.Clamp(i + di, 0, n - 1), b = Mathf.Clamp(j + dj, 0, n - 1);
                        sum += normals[b * n + a];
                    }
                float steep = Mathf.Clamp01((SteadyFrom - own.y) / (SteadyFrom - SteadyFull));
                steadied[j * n + i] = Vector3.Lerp(own, sum.normalized, steep).normalized;
            }
        });
        return steadied;
    }
}
