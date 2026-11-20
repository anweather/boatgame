using System.Threading.Tasks;
using UnityEngine;

// The forest island seen from far off (B148): the one island tall enough to be a beacon across the crossing (D04), drawn from wherever it stands over the horizon (to SeenTo) as one coarse dark shape with its canopy (ForestFar), until the island itself is built and near (Islands, within NearWithin of its middle), with the rain that hangs on its weather side under its cloud cap (ForestCap, from Sky). It sets the far air (FarAir.hlsl) the forest island's ground and trees are hazed by: clear air keeps it in sight for tens of kilometres, damp air less, the weather's own haze (rain, fog) hides it as it hides the rest.
[ExecuteAlways]
public class ForestBeacon : MonoBehaviour
{
    [Tooltip("Within this of the island's middle (m) the island itself is drawn (Islands), past it this far shape.")]
    public float nearWithin = 1200f;
    [Tooltip("How far off it is drawn at all (m), and from how far it is drawn nearer and smaller to stay within the camera's reach.")]
    public float seenTo = 60000f, drawnAt = 7000f;
    [Tooltip("How far a dark shape stays half seen in clear dry air and in damp air (m).")]
    public float clearReach = 30000f, dampReach = 9000f;
    [Tooltip("The rain under the cap: how far upwind of the peak (m), how far round, how wide each way (degrees) and how thick at most.")]
    public float rainUpwind = 60f, rainRound = 320f, rainArc = 70f, rainThick = 0.75f;
    [Tooltip("The cap: how many heaps along its streak, how high its base stands over the peak (m), and how wide, high and long the first heap is and the last (m).")]
    public int capHeaps = 10;
    public float capOver = 20f, capAside = 0.3f;
    public Vector3 capFirst = new(150f, 55f, 170f), capLast = new(260f, 70f, 300f);

    public const string IslandShader = "Boat/Far Island", RainShader = "Boat/Far Rain", CapShader = "Boat/Far Cap";

    public static ForestBeacon Instance { get; private set; }

    public static readonly int FarAirId = Shader.PropertyToID("_FarAir"), FarRainId = Shader.PropertyToID("_FarRain"), FarCapId = Shader.PropertyToID("_FarCap");

    Task<ForestFar.Shape> making;
    int madeFor = int.MinValue;
    IslandPlan plan;
    [System.NonSerialized] Mesh mesh, curtain, heap;
    [System.NonSerialized] Material island, rain, cap;
    [System.NonSerialized] MaterialPropertyBlock rainBlock;
    [System.NonSerialized] MaterialPropertyBlock[] heapBlocks;
    float highest;

    public bool Drawn { get; private set; }

    void OnEnable()
    {
        Instance = this;
        island = Made(IslandShader);
        rain = Made(RainShader);
        cap = Made(CapShader);
    }

    static Material Made(string name)
    {
        var shader = Shader.Find(name);
        if (shader == null)
        {
            Debug.LogError($"ForestBeacon: no shader {name} in this build");
            return null;
        }
        return new Material(shader) { name = name, hideFlags = HideFlags.DontSave };
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Shader.SetGlobalVector(FarAirId, Vector4.zero);
        Free(ref mesh);
        Free(ref curtain);
        Free(ref heap);
        foreach (var m in new[] { island, rain, cap })
            if (m != null)
            {
                if (Application.isPlaying) Destroy(m);
                else DestroyImmediate(m);
            }
        island = rain = cap = null;
        madeFor = int.MinValue;
        making = null;
    }

    static void Free(ref Mesh m)
    {
        if (m == null) return;
        if (Application.isPlaying) Destroy(m);
        else DestroyImmediate(m);
        m = null;
    }

    void Update()
    {
        using var cost = Cost.Of("ForestBeacon.Update");
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        if (madeFor != seed)
        {
            madeFor = seed;
            Free(ref mesh);
            plan = IslandPlan.Forest(seed);
            var p = plan;
            making = Task.Run(() => ForestFar.Make(p, ForestTrees.Place(p)));
        }
        if (mesh == null && making != null && (making.IsCompleted || !Application.isPlaying))
        {
            if (making.IsFaulted) Debug.LogException(making.Exception);
            else Raise(making.Result);
            making = null;
        }
        Air();
        Drawn = false;
        var cam = Camera.main;
        if (cam == null || mesh == null || island == null) return;
        var eye = new Vector2(cam.transform.position.x, cam.transform.position.z);
        var centre = Nearest(plan.centre, eye);
        float away = (centre - eye).magnitude;
        if (away > seenTo) return;
        Drawn = islands == null || !islands.TallShown;
        if (Drawn)
        {
            var at = new Vector3(centre.x, 0f, centre.y);
            var rp = new RenderParams(island) { worldBounds = Bounds(cam.transform.position, at, plan.half, highest), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.Translate(at));
        }
        var sky = Sky.Instance;
        if (sky == null) return;
        float drift = (float)(GameClock.Now % 4000.0);
        Rain(cam, sky.Cap, drift);
        Heaps(cam, sky.Cap, drift);
    }

    void Rain(Camera cam, ForestCap.Cap c, float drift)
    {
        if (rain == null || c.rain <= 0.01f) return;
        curtain ??= Curtain(24, rainArc);
        var upwind = -c.downwind;
        var middle = c.over + upwind * rainUpwind;
        float top = highest + capOver;
        var at = new Vector3(middle.x, 0f, middle.y);
        var turn = Quaternion.LookRotation(new Vector3(upwind.x, 0f, upwind.y));
        rainBlock ??= new MaterialPropertyBlock();
        rainBlock.SetVector(FarRainId, new Vector4(c.rain * rainThick, drift, 0f, 0f));
        var rp = new RenderParams(rain) { worldBounds = Bounds(cam.transform.position, at, rainRound * 1.5f, top), matProps = rainBlock, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
        Graphics.RenderMesh(rp, curtain, 0, Matrix4x4.TRS(at - new Vector3(upwind.x, 0f, upwind.y) * rainRound, turn, new Vector3(rainRound, top, rainRound)));
    }

    void Heaps(Camera cam, ForestCap.Cap c, float drift)
    {
        if (cap == null || c.amount <= 0.01f || capHeaps <= 0) return;
        heap ??= Ball(32, 16);
        if (heapBlocks == null || heapBlocks.Length != capHeaps)
        {
            heapBlocks = new MaterialPropertyBlock[capHeaps];
            for (int i = 0; i < capHeaps; i++) heapBlocks[i] = new MaterialPropertyBlock();
        }
        var way = new Vector3(c.downwind.x, 0f, c.downwind.y);
        var turn = Quaternion.LookRotation(way);
        float grown = Mathf.Lerp(0.55f, 1f, c.amount);
        for (int i = 0; i < capHeaps; i++)
        {
            float k = capHeaps > 1 ? (float)i / (capHeaps - 1) : 0f;
            var size = Vector3.Lerp(capFirst, capLast, k) * grown;
            float along = c.length * 0.85f * k;
            var aside = new Vector3(-way.z, 0f, way.x) * ((Islands.Unit(madeFor, i) - 0.5f) * 2f * capAside * size.x);
            var at = new Vector3(c.over.x, highest + capOver + size.y * (0.1f + 0.3f * Islands.Unit(madeFor, i + 50)) - 30f * k, c.over.y) + way * along + aside;
            heapBlocks[i].SetVector(FarCapId, new Vector4(c.amount * (1f - 0.75f * k), drift * 0.004f + i * 3.7f, 0f, 0f));
            var rp = new RenderParams(cap) { worldBounds = Bounds(cam.transform.position, at - Vector3.up * size.y, Mathf.Max(size.x, size.z), size.y * 2f), matProps = heapBlocks[i], shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            Graphics.RenderMesh(rp, heap, 0, Matrix4x4.TRS(at, turn, size));
        }
    }

    void Air()
    {
        var sky = Sky.Instance;
        float humidity = sky != null ? sky.Here.humidity : 0.4f;
        float reach = Mathf.Lerp(clearReach, dampReach, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.9f, humidity)));
        float clear = sky != null ? sky.ClearHaze : RenderSettings.fogDensity;
        float felt = sky != null ? sky.HazeFelt : RenderSettings.fogDensity;
        float extra = Mathf.Sqrt(Mathf.Max(0f, felt * felt - clear * clear));
        Shader.SetGlobalVector(FarAirId, new Vector4(1f / reach, extra, drawnAt, 0f));
    }

    void Raise(ForestFar.Shape s)
    {
        mesh = new Mesh { name = "Forest island, far", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.vertices = s.verts;
        mesh.normals = s.normals;
        mesh.colors = s.colors;
        mesh.triangles = s.tris;
        mesh.RecalculateBounds();
        highest = s.highest;
    }

    static Vector2 Nearest(Vector2 centre, Vector2 eye) => new Vector2(centre.x + Mathf.Round((eye.x - centre.x) / World.Around) * World.Around, centre.y);

    public static Bounds Bounds(Vector3 eye, Vector3 at, float half, float high)
    {
        var b = new Bounds(at + Vector3.up * high * 0.5f, new Vector3(half * 2f, high + 10f, half * 2f));
        float far = (at - eye).magnitude;
        if (far < 6500f) return b;
        float k = 6500f / far;
        return new Bounds(eye + (b.center - eye) * k, b.size * k + Vector3.one);
    }

    static Mesh Ball(int round, int up)
    {
        var verts = new Vector3[(round + 1) * (up + 1)];
        var normals = new Vector3[verts.Length];
        var tris = new int[round * up * 6];
        for (int j = 0; j <= up; j++)
            for (int i = 0; i <= round; i++)
            {
                float a = 2f * Mathf.PI * i / round, b = Mathf.PI * ((float)j / up - 0.5f);
                var v = new Vector3(Mathf.Cos(b) * Mathf.Cos(a), Mathf.Sin(b), Mathf.Cos(b) * Mathf.Sin(a));
                float lump = 1f + 0.16f * Mathf.Sin(3f * a + 1f) * Mathf.Cos(2f * b) + 0.1f * Mathf.Sin(5f * a + 2f * b + 0.5f) + (v.y > 0f ? 0.12f * Mathf.Sin(7f * a) * v.y : 0f);
                verts[j * (round + 1) + i] = v * lump;
                normals[j * (round + 1) + i] = v;
            }
        int t = 0;
        for (int j = 0; j < up; j++)
            for (int i = 0; i < round; i++)
            {
                int a = j * (round + 1) + i, b = a + 1, c = a + round + 1, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        var m = new Mesh { name = "Forest island's cap", vertices = verts, triangles = tris };
        m.RecalculateNormals();
        m.bounds = new Bounds(Vector3.zero, Vector3.one * 3f);
        return m;
    }

    static Mesh Curtain(int steps, float arc)
    {
        var verts = new Vector3[(steps + 1) * 2];
        var uv = new Vector2[verts.Length];
        var tris = new int[steps * 6];
        for (int i = 0; i <= steps; i++)
        {
            float u = (float)i / steps, a = Mathf.Lerp(-arc, arc, u) * Mathf.Deg2Rad;
            var round = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            verts[i * 2] = round;
            verts[i * 2 + 1] = round + Vector3.up;
            uv[i * 2] = new Vector2(u, 0f);
            uv[i * 2 + 1] = new Vector2(u, 1f);
            if (i == steps) continue;
            int t = i * 6, v = i * 2;
            tris[t] = v; tris[t + 1] = v + 1; tris[t + 2] = v + 2;
            tris[t + 3] = v + 2; tris[t + 4] = v + 1; tris[t + 5] = v + 3;
        }
        var m = new Mesh { name = "Forest island's rain", vertices = verts, uv = uv, triangles = tris };
        m.bounds = new Bounds(new Vector3(0f, 0.5f, 0.5f), new Vector3(2f, 1f, 2f));
        return m;
    }
}
