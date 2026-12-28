using UnityEngine;

// The forest island's weather seen from far off (B148): the one island tall enough to be a beacon across the crossing (D04) keeps a cloud cap over its peak (ForestCap, from Sky; solid heaps, or with -cloud-fluff the same soft stuff as the banks behind it, marched through a box round it, PeakCap.shader) and, when the cap is thick, rain hanging on its weather side; both drawn here, as high as its far shape stands (FarShapes, which draws the island itself from afar, B168), in the air (Air.hlsl) the rest is hazed by.
[ExecuteAlways]
public class ForestBeacon : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [Tooltip("The rain under the cap: how far upwind of the peak (m), how far round, how wide each way (degrees) and how thick at most.")]
    public float rainUpwind = 60f, rainRound = 320f, rainArc = 70f, rainThick = 0.75f;
    [Tooltip("The cap: how many heaps along its streak, how high its base stands over the peak (m), and how wide, high and long the first heap is and the last (m).")]
    public int capHeaps = 10;
    public float capOver = 20f, capAside = 0.3f;
    public Vector3 capFirst = new(150f, 55f, 170f), capLast = new(260f, 70f, 300f);
    [Tooltip("How near the grown home island's cap is still drawn (m): its top stands in cloud seen from the village.")]
    public float homeCapNear = 120f;

    public const string RainShader = "Boat/Far Rain", CapShader = "Boat/Far Cap";
    public const string SoftShader = "Boat/Peak Cap";
    public const float CanopyOver = 30f;
    public const int GroundRowsAFrame = 2;
    public const string BareFlag = "-bench-peak-bare";

    static readonly bool bare = CommandLine.Has(BareFlag);

    public static ForestBeacon Instance { get; private set; }

    public static readonly int FarRainId = Shader.PropertyToID("_FarRain"), FarCapId = Shader.PropertyToID("_FarCap"), GroundId = Shader.PropertyToID("_PeakCapGround"), GroundAtId = Shader.PropertyToID("_PeakCapGroundAt");

    int madeFor = int.MinValue;
    [System.NonSerialized] Mesh curtain, heap, homeHeap, box;
    [System.NonSerialized] Material rain, cap, soft;
    [System.NonSerialized] MaterialPropertyBlock rainBlock;
    [System.NonSerialized] MaterialPropertyBlock[] heapBlocks, homeBlocks;
    [System.NonSerialized] MaterialPropertyBlock homeRainBlock, softBlock, homeSoftBlock;
    readonly Ground under = new(), homeUnder = new();
    readonly PeakLights lights = new();
    float highest, night, nearest;
    MaterialPropertyBlock nearestBlock;

    sealed class Ground
    {
        Texture2D heights;
        float[] rows;
        IslandSeen of;
        int laid;

        public bool Whole => laid >= ForestCap.GroundTexels;
        public Texture Heights => heights;

        public void Lay(IslandSeen isle, Vector2 top)
        {
            if (of != isle)
            {
                of = isle;
                laid = 0;
            }
            if (Whole) return;
            int n = ForestCap.GroundTexels;
            rows ??= new float[n * n];
            for (int till = Mathf.Min(laid + GroundRowsAFrame, n); laid < till; laid++)
                for (int x = 0; x < n; x++) rows[laid * n + x] = ForestCap.GroundUnder(isle, ForestCap.GroundAt(top, x, laid));
            if (!Whole) return;
            if (heights == null) heights = new Texture2D(n, n, TextureFormat.RFloat, false, true) { name = "The ground under a peak's cap", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
            heights.SetPixelData(rows, 0);
            heights.Apply(false);
        }

        public void Drop()
        {
            if (heights != null)
            {
                if (Application.isPlaying) Destroy(heights);
                else DestroyImmediate(heights);
            }
            heights = null;
            of = default;
            laid = 0;
        }
    }

    void OnEnable()
    {
        Instance = this;
        rain = Made(RainShader);
        cap = Made(CapShader);
        soft = Made(SoftShader);
    }

    public static Material Made(string name)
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
        PeakCloudShown.None();
        Free(ref curtain);
        Free(ref heap);
        Free(ref homeHeap);
        Free(ref box);
        under.Drop();
        homeUnder.Drop();
        lights.Drop();
        foreach (var m in new[] { rain, cap, soft })
            if (m != null)
            {
                if (Application.isPlaying) Destroy(m);
                else DestroyImmediate(m);
            }
        rain = cap = soft = null;
        madeFor = int.MinValue;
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
        nearest = float.MaxValue;
        Drawn();
        if (nearest == float.MaxValue || bare) PeakCloudShown.None();
        else lights.Draw(soft, nearestBlock, Camera.main.transform.position);
    }

    void Drawn()
    {
        int islands = IslandsSeen.FocusSeed;
        madeFor = islands != IslandsSeen.AnySeed ? islands : 1;
        var cam = Camera.main;
        if (cam == null) return;
        var plan = IslandsSeen.Forest(madeFor);
        plan = plan.Moved(World.Near(plan.centre.x, World.Of(cam.transform.position).x) - plan.centre.x);
        highest = FarShapes.Top(plan, out float top) ? top : plan.TallHighest + CanopyOver;
        var sky = theSky.InScene;
        if (sky == null) return;
        night = sky.Night;
        float drift = (float)(GameClock.Now % 4000.0);
        Rain(cam, sky.Cap, drift, highest + capOver, ref rainBlock);
        if (CloudFluff.Strength > 0f) Soft(cam, sky.Cap, drift, highest + capOver, ref softBlock, 1f, 0f, under, IslandsSeen.Forest(madeFor));
        else Heaps(cam, sky.Cap, drift, highest + capOver, ref heapBlocks, madeFor, 0f);
        var home = IslandsSeen.Home(madeFor);
        if (!home.Grown || sky.HomeCap.amount <= 0.01f) return;
        float homeBase = ForestCap.HomeBase(home);
        Rain(cam, sky.HomeCap, drift, homeBase, ref homeRainBlock);
        if (CloudFluff.Strength > 0f) Soft(cam, sky.HomeCap, drift, homeBase, ref homeSoftBlock, 2f, homeCapNear, homeUnder, home);
        else Heaps(cam, sky.HomeCap, drift, homeBase, ref homeBlocks, madeFor + 7919, homeCapNear);
    }

    void Soft(Camera cam, ForestCap.Cap c, float drift, float capBase, ref MaterialPropertyBlock block, float which, float near, Ground ground, IslandSeen isle)
    {
        if (soft == null || c.amount <= 0.01f) return;
        box ??= Box();
        block ??= new MaterialPropertyBlock();
        ground.Lay(isle, isle.Grown ? isle.GrownHighestAt : isle.Tall ? isle.TallTop : isle.centre);
        var laid = new ForestCap.Soft(c, World.InScene(c.over), capBase, drift, near, which);
        block.SetVector(PeakCloudShown.CapId, laid.cap);
        block.SetVector(PeakCloudShown.AtId, laid.at);
        block.SetVector(PeakCloudShown.WayId, laid.way);
        block.SetVector(PeakCloudShown.ReachId, laid.reach);
        block.SetVector(GroundAtId, new Vector4(laid.at.x, laid.at.z, ground.Whole ? ForestCap.GroundHalf : 0f, 0f));
        if (ground.Whole) block.SetTexture(GroundId, ground.Heights);
        OnWhatStandsInIt(laid, cam.transform.position, ground, block);
        Vector3 size = laid.Size, middle = laid.Middle;
        var rp = new RenderParams(soft) { worldBounds = FarShapes.Bounds(cam.transform.position, middle - Vector3.up * size.y, size.magnitude, size.y * 2f), matProps = block, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
        Graphics.RenderMesh(rp, box, 0, Matrix4x4.TRS(middle, Quaternion.LookRotation(new Vector3(laid.way.x, 0f, laid.way.y)), size));
    }

    void OnWhatStandsInIt(ForestCap.Soft laid, Vector3 eye, Ground ground, MaterialPropertyBlock block)
    {
        float away = laid.Away(eye);
        if (away >= nearest) return;
        nearest = away;
        nearestBlock = block;
        PeakCloudShown.Lies(laid.cap, laid.at, laid.way, laid.reach);
        Shader.SetGlobalVector(GroundAtId, new Vector4(laid.at.x, laid.at.z, ground.Whole ? ForestCap.GroundHalf : 0f, 0f));
        if (ground.Whole) Shader.SetGlobalTexture(GroundId, ground.Heights);
    }

    public static Mesh Box()
    {
        var verts = new Vector3[8];
        for (int i = 0; i < 8; i++) verts[i] = new Vector3((i & 1) - 0.5f, (i >> 1 & 1) - 0.5f, (i >> 2 & 1) - 0.5f);
        var m = new Mesh { name = "The soft cap's box", vertices = verts, triangles = new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 } };
        m.bounds = new Bounds(Vector3.zero, Vector3.one * 3f);
        return m;
    }

    void Rain(Camera cam, ForestCap.Cap c, float drift, float top, ref MaterialPropertyBlock block)
    {
        if (rain == null || c.rain <= 0.01f) return;
        curtain ??= Curtain(24, rainArc);
        var upwind = -c.downwind;
        var middle = World.InScene(c.over) + upwind * rainUpwind;
        var at = new Vector3(middle.x, 0f, middle.y);
        var turn = Quaternion.LookRotation(new Vector3(upwind.x, 0f, upwind.y));
        block ??= new MaterialPropertyBlock();
        block.SetVector(FarRainId, new Vector4(c.rain * rainThick, drift, night, 0f));
        var rp = new RenderParams(rain) { worldBounds = FarShapes.Bounds(cam.transform.position, at, rainRound * 1.5f, top), matProps = block, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
        Graphics.RenderMesh(rp, curtain, 0, Matrix4x4.TRS(at - new Vector3(upwind.x, 0f, upwind.y) * rainRound, turn, new Vector3(rainRound, top, rainRound)));
    }

    void Heaps(Camera cam, ForestCap.Cap c, float drift, float capBase, ref MaterialPropertyBlock[] blocks, int salt, float near)
    {
        if (cap == null || c.amount <= 0.01f || capHeaps <= 0) return;
        heap ??= Ball(32, 16);
        homeHeap ??= Ball(32, 16, true);
        var drawn = near > 0f ? homeHeap : heap;
        if (blocks == null || blocks.Length != capHeaps)
        {
            blocks = new MaterialPropertyBlock[capHeaps];
            for (int i = 0; i < capHeaps; i++) blocks[i] = new MaterialPropertyBlock();
        }
        var way = new Vector3(c.downwind.x, 0f, c.downwind.y);
        var turn = Quaternion.LookRotation(way);
        float grown = Mathf.Lerp(0.55f, 1f, c.amount);
        for (int i = 0; i < capHeaps; i++)
        {
            float k = capHeaps > 1 ? (float)i / (capHeaps - 1) : 0f;
            var size = Vector3.Lerp(capFirst, capLast, k) * grown;
            float along = c.length * 0.85f * k;
            var aside = new Vector3(-way.z, 0f, way.x) * ((Seeded.Unit(salt, i) - 0.5f) * 2f * capAside * size.x);
            var over = World.InScene(c.over);
            var at = new Vector3(over.x, capBase + size.y * (0.1f + 0.3f * Seeded.Unit(salt, i + 50)) - 30f * k, over.y) + way * along + aside;
            blocks[i].SetVector(FarCapId, new Vector4(c.amount * (1f - 0.75f * k), drift * 0.004f + i * 3.7f, near, night));
            var rp = new RenderParams(cap) { worldBounds = FarShapes.Bounds(cam.transform.position, at - Vector3.up * size.y, Mathf.Max(size.x, size.z), size.y * 2f), matProps = blocks[i], shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            Graphics.RenderMesh(rp, drawn, 0, Matrix4x4.TRS(at, turn, size));
        }
    }

    static Mesh Ball(int round, int up, bool closed = false)
    {
        var verts = new Vector3[(round + 1) * (up + 1)];
        var normals = new Vector3[verts.Length];
        var tris = new int[round * up * 6];
        for (int j = 0; j <= up; j++)
            for (int i = 0; i <= round; i++)
            {
                float a = 2f * Mathf.PI * i / round, b = Mathf.PI * ((float)j / up - 0.5f);
                verts[j * (round + 1) + i] = ForestCap.HeapPoint(a, b, closed);
                normals[j * (round + 1) + i] = new Vector3(Mathf.Cos(b) * Mathf.Cos(a), Mathf.Sin(b), Mathf.Cos(b) * Mathf.Sin(a));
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
