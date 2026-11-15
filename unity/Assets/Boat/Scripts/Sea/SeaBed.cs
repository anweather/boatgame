using UnityEngine;
using UnityEngine.Rendering;

// The ground round the test island (U1): an island with hills, slopes and beaches, a lagoon with coral
// heads, a reef round it with a deep gap and a few shallow breaks, rocks just under the surface, and
// the deep sea beyond. Nothing is a circle: the shore, the reef and the hills are all bent by the
// seed's noise, so it reads as a place. It's fixed by its numbers and the seed (D2): learn it once and
// it's the same next time. Boats hit it (a mesh collider): a longship draws about a metre and can only
// enter the lagoon through the gap; the canoe crosses the reef at the breaks. Its signs
// (docs/IDEAS.md): pale water over the shallows and white water breaking over the reef and the rocks,
// drawn by the sea shader from the depth map this hands it. Palms stand behind the beaches.
[ExecuteAlways]
public class SeaBed : MonoBehaviour
{
    public Material material;
    [Tooltip("The palms' trunk and fronds.")]
    public Material palmTrunk, palmLeaf;
    public int seed = 1;
    [Tooltip("The island's centre (x, z), and the area the bed covers each way from it (m).")]
    public Vector2 centre = new(0f, 300f);
    public float half = 300f;
    public float step = 2f;
    [Tooltip("The island's usual radius, the reef's, and the reef's usual width (m): each varies round the island.")]
    public float islandRadius = 96f, reefRadius = 180f, reefWidth = 16f;
    [Tooltip("The highest hill (m).")]
    public float peak = 24f;
    [Tooltip("Depths (m, below the sea's level) of the deep sea, the lagoon, the reef top, the gap, and the rocks' tops.")]
    public float deep = 28f, lagoon = 3.2f, reefTop = 0.45f, gapDepth = 2.2f, rockTop = 0.25f;
    [Tooltip("Which way from the island the gap in the reef is (degrees, 0 toward -z: toward the start).")]
    public float gapBearing = 20f;
    public float gapWidth = 22f;
    [Tooltip("How many palms at most.")]
    public int palms = 160;

    static readonly int BedId = Shader.PropertyToID("_SeaBed"), BedRectId = Shader.PropertyToID("_SeaBedRect");

    GameObject ground;
    Texture2D map;
    Mesh[] palmMeshes;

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
    public float HeightAt(Vector2 xz) => Shape(xz, out _, out _, out _);

    // The ground's height at a point, how much it is reef or coral there (0..1), how much rock, and how
    // far inside the island's shore the point is (m; negative out in the water).
    float Shape(Vector2 xz, out float coral, out float rock, out float ashore)
    {
        // Everything is laid out round the centre, then pushed about by noise: no circles.
        var bent = xz - centre + new Vector2(Noise(xz * 0.011f + new Vector2(11f, 3f)), Noise(xz * 0.011f + new Vector2(47f, 29f))) * 46f
            + new Vector2(Noise(xz * 0.04f + new Vector2(5f, 61f)), Noise(xz * 0.04f + new Vector2(91f, 17f))) * 10f;
        float r = bent.magnitude;
        var way = r > 1e-3f ? bent / r : Vector2.up;
        float bearing = Mathf.Atan2(bent.x, -bent.y) * Mathf.Rad2Deg;
        // A number that varies smoothly round the island, -1 to 1 (it comes back to itself all the way round).
        float Round(float turns, float offset) => Noise(way * turns + new Vector2(offset, offset * 0.7f)) * 2f;
        float n = Noise(xz * 0.03f) * 0.6f + Noise(xz * 0.11f) * 0.25f;

        float shore = islandRadius * (1f + 0.3f * Round(1.3f, 3f) + 0.13f * Round(3.1f, 17f));
        float reefAt = Mathf.Max(reefRadius * (1f + 0.17f * Round(1.1f, 29f) + 0.08f * Round(2.7f, 53f)), shore + 42f);
        float reefAcross = reefWidth * (0.55f + 0.95f * (Round(2.3f, 71f) * 0.5f + 0.5f));
        ashore = shore - r;

        // The lagoon's floor, deeper and shallower in patches; the reef; and the drop to the deep outside.
        float floorIn = -lagoon * (0.75f + 0.9f * (Noise(xz * 0.02f + new Vector2(7f, 7f)) + 0.5f)) - n * 0.6f;
        float reefShape = Mathf.Exp(-Mathf.Pow((r - reefAt) / (reefAcross * 0.5f), 2f));
        // The gap (deep: the way in for a boat that draws water) and two shallow breaks the seed places.
        float open = 1f, openDepth = gapDepth;
        for (int i = 0; i < 3; i++)
        {
            float at = i == 0 ? gapBearing : gapBearing + 70f + Hash(seed, 200 + i) * 220f;
            float width = i == 0 ? gapWidth : Mathf.Lerp(11f, 17f, Hash(seed, 210 + i));
            float o = Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(bearing, at)) * Mathf.Deg2Rad * reefAt / width * 2f - 0.6f);
            if (o < open)
            {
                open = o;
                openDepth = i == 0 ? gapDepth : 1.15f;
            }
        }
        float reefDepth = Mathf.Lerp(openDepth, Mathf.Max(0.15f, reefTop + n * 0.35f + Noise(xz * 0.21f) * 0.45f), open);
        float fall = 38f + 30f * (Round(1.9f, 97f) * 0.5f + 0.5f);
        float outside = Mathf.Lerp(floorIn, -deep, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - reefAt) / fall)));
        float floor = r < reefAt ? floorIn : outside;
        float h = Mathf.Max(floor, Mathf.Lerp(floor, -reefDepth, reefShape));
        coral = reefShape * open;
        rock = 0f;

        // Coral heads in the lagoon: lumps that come up to just under the surface.
        if (ashore < -16f && r < reefAt - reefAcross)
        {
            float head = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Noise(xz * 0.075f + new Vector2(123f, 45f)) - 0.27f) / 0.1f));
            head *= Mathf.Clamp01((-ashore - 16f) / 10f) * Mathf.Clamp01((reefAt - reefAcross - r) / 10f);
            h = Mathf.Lerp(h, Mathf.Max(h, -0.9f + n * 0.5f), head);
            coral = Mathf.Max(coral, head);
        }

        // The island: a beach (broad on some shores, narrow on others), then ground that climbs to the
        // hills. Three hills where the seed puts them, and rough ground between.
        if (ashore > -12f)
        {
            float beach = Mathf.Lerp(5f, 22f, Round(1.7f, 83f) * 0.5f + 0.5f);
            float hills = 0f;
            for (int i = 0; i < 3; i++)
            {
                float a = Hash(seed, 300 + i) * Mathf.PI * 2f, off = islandRadius * Mathf.Lerp(0.2f, 0.58f, Hash(seed, 310 + i)) * (i == 0 ? 0.75f : 1.15f);
                var top = centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
                float high = peak * (i == 0 ? 1f : Mathf.Lerp(0.6f, 0.95f, Hash(seed, 320 + i)));
                float wide = islandRadius * (i == 0 ? 0.48f : Mathf.Lerp(0.32f, 0.46f, Hash(seed, 330 + i)));
                float k = (xz - top).magnitude / wide;
                hills += high * Mathf.Exp(-k * k);
            }
            hills = Mathf.Max(0f, hills + (Noise(xz * 0.045f + new Vector2(31f, 77f)) * 9f + Noise(xz * 0.13f) * 3f) * Mathf.Clamp01(hills / 6f + 0.3f));
            float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ashore - beach * 0.5f) / (beach * 0.5f + 34f)));
            float land = Mathf.SmoothStep(floorIn, 1.15f + n * 0.5f, Mathf.Clamp01((ashore + 12f) / (12f + beach))) + hills * up;
            h = Mathf.Max(h, land);
        }

        // Rocks: just under the surface, in the lagoon and off the reef. Where they are is the seed's.
        for (int i = 0; i < 14; i++)
        {
            float a = Hash(seed, i) * 360f, rr = Mathf.Lerp(islandRadius + 28f, reefRadius + 30f, Hash(seed, i + 40));
            if (Mathf.Abs(Mathf.DeltaAngle(a, gapBearing)) < 14f) continue; // the gap stays clear
            var at = centre + new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), -Mathf.Cos(a * Mathf.Deg2Rad)) * rr;
            float size = Mathf.Lerp(3f, 7f, Hash(seed, i + 80));
            float k = (xz - at).magnitude / size;
            if (k < 1.6f)
            {
                float t = Mathf.SmoothStep(0f, 1f, k / 1.6f);
                h = Mathf.Max(h, Mathf.Lerp(-rockTop - Hash(seed, i + 120) * 0.4f, floor, t));
                rock = Mathf.Max(rock, 1f - t);
            }
        }
        return h;
    }

    void Build()
    {
        int n = Mathf.CeilToInt(half * 2f / step) + 1;
        var verts = new Vector3[n * n];
        var uv = new Vector2[n * n];
        var colors = new Color[n * n];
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
                verts[j * n + i] = new Vector3(xz.x, Shape(xz, out float coral, out float rock, out _), xz.y);
                uv[j * n + i] = xz * 0.1f;
                colors[j * n + i] = new Color(coral, rock, 0f, 1f);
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
        mesh.colors = colors;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        ground = new GameObject("Sea bed (built)") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        ground.transform.SetParent(transform, false);
        ground.AddComponent<MeshFilter>().sharedMesh = mesh;
        ground.AddComponent<MeshRenderer>().sharedMaterial = material;
        ground.AddComponent<MeshCollider>().sharedMesh = mesh;
        Palms();
        Publish();
    }

    // Palms: thick behind the beaches, thinner up the slopes, none where it's steep or the sea reaches.
    // Where each stands, how tall it is and which way it leans are the seed's.
    void Palms()
    {
        if (palmTrunk == null || palmLeaf == null) return;
        if (palmMeshes == null)
        {
            palmMeshes = new Mesh[5];
            for (int i = 0; i < palmMeshes.Length; i++) palmMeshes[i] = PalmShape.Build(seed * 31 + i, Mathf.Lerp(5.5f, 9.5f, i / (palmMeshes.Length - 1f)));
        }
        const float cell = 6.5f;
        float reach = islandRadius * 1.6f;
        int made = 0, index = 0;
        for (float z = centre.y - reach; z < centre.y + reach && made < palms; z += cell)
            for (float x = centre.x - reach; x < centre.x + reach && made < palms; x += cell, index++)
            {
                var xz = new Vector2(x + (Hash(seed, 1000 + index) - 0.5f) * cell, z + (Hash(seed, 5000 + index) - 0.5f) * cell);
                float h = Shape(xz, out _, out _, out float ashore);
                if (h < 1.25f || ashore < 4f) continue;
                // Gentle ground only.
                float dx = HeightAt(xz + new Vector2(1.5f, 0f)) - HeightAt(xz - new Vector2(1.5f, 0f));
                float dz = HeightAt(xz + new Vector2(0f, 1.5f)) - HeightAt(xz - new Vector2(0f, 1.5f));
                float slope = Mathf.Sqrt(dx * dx + dz * dz) / 3f;
                if (slope > 0.55f) continue;
                // Most stand just behind the beach; fewer the higher the ground. In groves, not evenly.
                float grove = Noise(xz * 0.045f + new Vector2(201f, 88f)) + 0.5f;
                float chance = Mathf.Lerp(0.8f, 0.14f, Mathf.Clamp01((h - 2f) / 9f)) * Mathf.Lerp(0.25f, 1.3f, grove);
                if (Hash(seed, 9000 + index) > chance) continue;
                var palm = new GameObject("Palm") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
                palm.transform.SetParent(ground.transform, false);
                palm.transform.position = new Vector3(xz.x, h - 0.15f, xz.y);
                palm.transform.rotation = Quaternion.Euler(0f, Hash(seed, 13000 + index) * 360f, 0f);
                palm.transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1.2f, Hash(seed, 17000 + index));
                palm.AddComponent<MeshFilter>().sharedMesh = palmMeshes[Mathf.Min((int)(Hash(seed, 21000 + index) * palmMeshes.Length), palmMeshes.Length - 1)];
                palm.AddComponent<MeshRenderer>().sharedMaterials = new[] { palmTrunk, palmLeaf };
                made++;
            }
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
