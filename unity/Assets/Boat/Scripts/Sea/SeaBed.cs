using UnityEngine;
using UnityEngine.Rendering;

// The ground under the sea round the test island (U1): deep water, a reef ring with one deeper gap, a
// sandy lagoon inside it and a small island, and rocks just under the surface. It's fixed by its numbers
// and the seed (D2): learn it once and it's the same next time. Boats hit it (a mesh collider): a
// longship draws about a metre and can only enter the lagoon through the gap; the canoe crosses the
// reef anywhere but the rocks. Its signs (docs/IDEAS.md): pale water over the shallows and white water
// breaking over the reef and the rocks, drawn by the sea shader from the depth map this hands it.
[ExecuteAlways]
public class SeaBed : MonoBehaviour
{
    public Material material;
    public int seed = 1;
    [Tooltip("The island's centre (x, z), and the area the bed covers each way from it (m).")]
    public Vector2 centre = new(0f, 300f);
    public float half = 280f;
    public float step = 2f;
    [Tooltip("The island's radius, the lagoon's out to the reef, and the reef's width (m).")]
    public float islandRadius = 55f, reefRadius = 135f, reefWidth = 16f;
    [Tooltip("Depths (m, below the sea's level) of the deep sea, the lagoon, the reef top, the gap, and the rocks' tops.")]
    public float deep = 28f, lagoon = 3.2f, reefTop = 0.45f, gapDepth = 2.2f, rockTop = 0.25f;
    [Tooltip("Which way from the island the gap in the reef is (degrees, 0 toward -z: toward the start).")]
    public float gapBearing = 20f;
    public float gapWidth = 22f;

    static readonly int BedId = Shader.PropertyToID("_SeaBed"), BedRectId = Shader.PropertyToID("_SeaBedRect");

    GameObject ground;
    Texture2D map;

    void OnEnable() => Build();

    void OnDisable()
    {
        if (ground != null)
        {
            if (Application.isPlaying) Destroy(ground);
            else DestroyImmediate(ground);
        }
        ground = null;
        Shader.SetGlobalVector(BedRectId, Vector4.zero);
    }

    void OnValidate()
    {
        if (isActiveAndEnabled) rebuild = true;
    }

    bool rebuild;

    void Update()
    {
        if (rebuild)
        {
            rebuild = false;
            OnDisable();
            Build();
        }
        Publish();
    }

    void Publish()
    {
        if (map == null) return;
        Shader.SetGlobalTexture(BedId, map);
        Shader.SetGlobalVector(BedRectId, new Vector4(centre.x - half, centre.y - half, 1f / (half * 2f), 1f));
    }

    /// <summary>The bed's height (world y) at a point: below 0 is under the sea's level.</summary>
    public float HeightAt(Vector2 xz)
    {
        var d = xz - centre;
        float r = d.magnitude;
        float bearing = Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg;
        float n = Noise(xz * 0.03f) * 0.6f + Noise(xz * 0.11f) * 0.25f;

        // The island: a low hill with a beach, a little uneven.
        float hill = 10f * Mathf.Clamp01(1f - r / islandRadius);
        hill = hill * hill / 10f + 1.2f;
        float beach = Mathf.SmoothStep(-lagoon, hill, Mathf.Clamp01((islandRadius + 10f - r) / 18f));

        // The lagoon, the reef, and the drop to the deep outside it.
        float reefShape = Mathf.Exp(-Mathf.Pow((r - reefRadius) / (reefWidth * 0.5f), 2f));
        float gap = Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(bearing, gapBearing)) * Mathf.Deg2Rad * reefRadius / gapWidth * 2f - 0.6f);
        float reefDepth = Mathf.Lerp(gapDepth, reefTop + n * 0.35f, gap);
        float outside = Mathf.Lerp(-lagoon - n, -deep, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - reefRadius) / 55f)));
        float floor = r < reefRadius ? -lagoon - n * 0.6f : outside;
        float h = Mathf.Max(floor, Mathf.Lerp(floor, -reefDepth, reefShape));
        if (r < islandRadius + 10f) h = Mathf.Max(h, beach); // only the island's own shore: beyond it the slope would floor the open sea

        // Rocks: just under the surface, in the lagoon and off the reef. Where they are is the seed's.
        for (int i = 0; i < 14; i++)
        {
            float a = Hash(seed, i) * 360f, rr = Mathf.Lerp(islandRadius + 20f, reefRadius + 30f, Hash(seed, i + 40));
            if (Mathf.Abs(Mathf.DeltaAngle(a, gapBearing)) < 14f) continue; // the gap stays clear
            var at = centre + new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), -Mathf.Cos(a * Mathf.Deg2Rad)) * rr;
            float size = Mathf.Lerp(3f, 7f, Hash(seed, i + 80));
            float k = (xz - at).magnitude / size;
            if (k < 1.6f) h = Mathf.Max(h, Mathf.Lerp(-rockTop - Hash(seed, i + 120) * 0.4f, floor, Mathf.SmoothStep(0f, 1f, k / 1.6f)));
        }
        return h;
    }

    void Build()
    {
        int n = Mathf.CeilToInt(half * 2f / step) + 1;
        var verts = new Vector3[n * n];
        var uv = new Vector2[n * n];
        int texSize = 512;
        map = new Texture2D(texSize, texSize, TextureFormat.RFloat, false, true)
        {
            name = "Sea bed",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        var pixels = new float[texSize * texSize];
        for (int j = 0; j < texSize; j++)
            for (int i = 0; i < texSize; i++)
            {
                var xz = new Vector2(centre.x - half + (i + 0.5f) / texSize * half * 2f, centre.y - half + (j + 0.5f) / texSize * half * 2f);
                pixels[j * texSize + i] = HeightAt(xz);
            }
        map.SetPixelData(pixels, 0);
        map.Apply(false, false);

        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var xz = new Vector2(centre.x - half + i * step, centre.y - half + j * step);
                verts[j * n + i] = new Vector3(xz.x, HeightAt(xz), xz.y);
                uv[j * n + i] = xz * 0.1f;
            }
        var tris = new int[(n - 1) * (n - 1) * 6];
        int t = 0;
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        var mesh = new Mesh { name = "Sea bed", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.vertices = verts;
        mesh.uv = uv;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        ground = new GameObject("Sea bed (built)") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        ground.transform.SetParent(transform, false);
        ground.AddComponent<MeshFilter>().sharedMesh = mesh;
        ground.AddComponent<MeshRenderer>().sharedMaterial = material;
        ground.AddComponent<MeshCollider>().sharedMesh = mesh;
        Publish();
    }

    static float Hash(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x27D4EB2Fu ^ (uint)(i + 1) * 0x165667B1u;
            h ^= h >> 15;
            h *= 0x85EBCA77u;
            h ^= h >> 13;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    // Smooth value noise in about [-0.5, 0.5], fixed by position.
    static float Noise(Vector2 p)
    {
        int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y);
        float fx = p.x - x, fy = p.y - y;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        float Corner(int cx, int cy) => Hash(cx * 73856093 ^ cy * 19349663, 7);
        return Mathf.Lerp(Mathf.Lerp(Corner(x, y), Corner(x + 1, y), fx), Mathf.Lerp(Corner(x, y + 1), Corner(x + 1, y + 1), fx), fy) - 0.5f;
    }
}
