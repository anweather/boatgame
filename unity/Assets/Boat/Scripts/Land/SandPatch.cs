using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Soft sand (B209, GLOSSARY: soft sand): a square of the beach's sand round this machine's player, 32 m at 3 cm, kept on the GPU (SandPatch.compute), that takes the shape of what touches it: everyone's footprints press into it, a scoop's mound heaps up out of the hollows it was dug from, a hull run up the beach ploughs its keel's line, and slopes steeper than sand stands slump. The sea smooths what it stands on, and blown sand what is shallow (#1731). Moving on, the square leaves its sand set in lasting squares behind (10 cm) and finds it there again. Drawn as a fine mesh with the land's own shader where the sand differs from the ground (the ground leaves out where it is dug lower). For looks only, from what each machine already has; not saved. SandPatchPlan holds the numbers.
public class SandPatch : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public ComputeShader compute;
    [Tooltip("How far round the player the soft sand is drawn (m, a side of the square).")]
    public float drawn = 24f;
    [Tooltip("The drawn mesh's spacing (m).")]
    public float spacing = 0.0625f;
    [Tooltip("Slumping passes a frame where something touched the sand in the last few seconds.")]
    public int settles = 2;
    [Tooltip("Lasting squares kept at most; the longest left go first.")]
    public int lasting = 64;
    [Tooltip("Off: the sand is kept but not drawn, the old mounds and prints drawn as before (a picture to compare).")]
    public bool shown = true;

    public static SandPatch Instance { get; private set; }

    public bool Live { get; private set; }
    public int Version { get; private set; }
    public int Stamped { get; private set; }
    public Vector2 Corner => corner;
    public Vector2 DrawCorner => drawCorner;

    struct Tile
    {
        public RenderTexture texture;
        public float leftAt;
    }

    RenderTexture now, next;
    Texture2D none;
    Mesh mesh;
    Material overlay;
    Material overlayOf;
    MaterialPropertyBlock block;
    Dictionary<Vector2Int, Tile> tiles;
    List<Vector2Int> under;
    List<SandPatchPlan.Stamp> stamps;
    Dictionary<int, float> heaps;
    List<int> heapsGone;
    System.Collections.Generic.IReadOnlyList<ILandBoat> boats = new System.Collections.Generic.List<ILandBoat>();
    List<Collider> colliders;
    float boatsAt = -1f;
    int lastPrint = -1;
    Vector2 corner, drawCorner;
    bool placed;
    float touchedUntil, washAt;
    RectInt touched;
    Vector3 islandOrigin;
    Texture bedOf;
    Vector4 bedRectOf;
    int shift, keep, stamp, settle, copy, wash;

    static readonly int PrevId = Shader.PropertyToID("_Prev"), NextId = Shader.PropertyToID("_Next"), PatchId = Shader.PropertyToID("_Patch"), PatchInId = Shader.PropertyToID("_PatchIn"),
        BedId = Shader.PropertyToID("_Bed"), BedRectId = Shader.PropertyToID("_BedRect"), SeaLevelId = Shader.PropertyToID("_SeaLevel"), WindowId = Shader.PropertyToID("_Window"),
        MovedId = Shader.PropertyToID("_Moved"), TilesAtId = Shader.PropertyToID("_TilesAt"), TileKeptId = Shader.PropertyToID("_TileKept"), TileOutId = Shader.PropertyToID("_TileOut"),
        TileRectId = Shader.PropertyToID("_TileRect"), StampAId = Shader.PropertyToID("_StampA"), StampBId = Shader.PropertyToID("_StampB"), StampCId = Shader.PropertyToID("_StampC"), FromId = Shader.PropertyToID("_From"),
        TalusId = Shader.PropertyToID("_Talus"), FlowId = Shader.PropertyToID("_Flow"), SmoothId = Shader.PropertyToID("_Smooth"), BlownId = Shader.PropertyToID("_Blown"), WetId = Shader.PropertyToID("_WetSand"), WetRectId = Shader.PropertyToID("_WetRect"),
        TexId = Shader.PropertyToID("_SandPatchTex"), RectId = Shader.PropertyToID("_SandPatchRect"), DrawRectId = Shader.PropertyToID("_SandDrawRect"), OriginId = Shader.PropertyToID("_SandIslandOrigin"),
        SeaBedId = Shader.PropertyToID("_SeaBed"), SeaBedRectId = Shader.PropertyToID("_SeaBedRect"), WetSandTexId = Shader.PropertyToID("_WetSandTex"), WetSandRectId = Shader.PropertyToID("_WetSandRect");
    static readonly int[] TileIds = { Shader.PropertyToID("_Tile00"), Shader.PropertyToID("_Tile10"), Shader.PropertyToID("_Tile01"), Shader.PropertyToID("_Tile11") };
    static UnityEngine.Rendering.GlobalKeyword patchKeyword;

    void OnEnable()
    {
        patchKeyword = UnityEngine.Rendering.GlobalKeyword.Create(SandPatchPlan.PatchKeyword);
        if (compute == null || !SystemInfo.supportsComputeShaders) { enabled = false; return; }
        Instance = this;
        block = new MaterialPropertyBlock();
        tiles = new Dictionary<Vector2Int, Tile>();
        under = new List<Vector2Int>();
        stamps = new List<SandPatchPlan.Stamp>();
        heaps = new Dictionary<int, float>();
        heapsGone = new List<int>();
        boats = new List<ILandBoat>();
        colliders = new List<Collider>();
        lastPrint = -1;
        boatsAt = -1f;
        shift = compute.FindKernel("Shift");
        keep = compute.FindKernel("Keep");
        stamp = compute.FindKernel("Stamp");
        settle = compute.FindKernel("Settle");
        copy = compute.FindKernel("Copy");
        wash = compute.FindKernel("Wash");
        now = Make("Soft sand A", SandPatchPlan.Texels, RenderTextureFormat.RGFloat);
        next = Make("Soft sand B", SandPatchPlan.Texels, RenderTextureFormat.RGFloat);
        none = new Texture2D(1, 1, TextureFormat.RFloat, false, true) { name = "No lasting sand", hideFlags = HideFlags.DontSave };
        none.SetPixelData(new[] { 0f }, 0);
        none.Apply(false, true);
        mesh = Grid(Mathf.RoundToInt(drawn / spacing), spacing);
        placed = false;
        Live = false;
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Shader.DisableKeyword(in patchKeyword);
        Shader.SetGlobalVector(RectId, Vector4.zero);
        if (tiles != null) foreach (var t in tiles.Values) if (t.texture != null) DestroyImmediate(t.texture);
        tiles?.Clear();
        foreach (var o in new Object[] { now, next, none, mesh, overlay }) if (o != null) DestroyImmediate(o);
        heaps?.Clear();
    }

    static RenderTexture Make(string name, int size, RenderTextureFormat format)
    {
        var t = new RenderTexture(size, size, 0, format, RenderTextureReadWrite.Linear)
        {
            name = name, enableRandomWrite = true, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        t.Create();
        var was = RenderTexture.active;
        RenderTexture.active = t;
        GL.Clear(false, true, Color.clear);
        RenderTexture.active = was;
        return t;
    }

    static Mesh Grid(int quads, float step)
    {
        int side = quads + 1;
        var verts = new Vector3[side * side];
        var colors = new Color32[side * side];
        for (int j = 0; j < side; j++)
            for (int i = 0; i < side; i++) verts[j * side + i] = new Vector3(i * step, 0f, j * step);
        var tris = new int[quads * quads * 6];
        int k = 0;
        for (int j = 0; j < quads; j++)
            for (int i = 0; i < quads; i++)
            {
                int a = j * side + i;
                tris[k++] = a; tris[k++] = a + side; tris[k++] = a + 1;
                tris[k++] = a + 1; tris[k++] = a + side; tris[k++] = a + side + 1;
            }
        var m = new Mesh { name = "Soft sand", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        m.vertices = verts;
        m.colors32 = colors;
        m.triangles = tris;
        var up = new Vector3[verts.Length];
        System.Array.Fill(up, Vector3.up);
        m.normals = up;
        m.bounds = new Bounds(new Vector3(quads * step * 0.5f, 0f, quads * step * 0.5f), new Vector3(quads * step, 400f, quads * step));
        return m;
    }

    public const int SeenTexels = 64;
    public const float SeenEvery = 0.2f;

    readonly Vector2[] seenSand = new Vector2[SeenTexels * SeenTexels];
    Vector2 seenCorner;
    Vector2Int seenFrom;
    bool seenReady, seeing;
    float seenAt = float.MinValue;

    public void Watch(Vector2 at)
    {
        if (!Live || seeing || now == null || GameClock.Time < seenAt + SeenEvery) return;
        int fx = Mathf.Clamp(Mathf.FloorToInt((at.x - corner.x) / SandPatchPlan.Texel) - SeenTexels / 2, 0, SandPatchPlan.Texels - SeenTexels);
        int fz = Mathf.Clamp(Mathf.FloorToInt((at.y - corner.y) / SandPatchPlan.Texel) - SeenTexels / 2, 0, SandPatchPlan.Texels - SeenTexels);
        var from = new Vector2Int(fx, fz);
        var at0 = corner;
        seeing = true;
        seenAt = GameClock.Time;
        AsyncGPUReadback.Request(now, 0, fx, SeenTexels, fz, SeenTexels, 0, 1, r =>
        {
            seeing = false;
            if (this == null || r.hasError) return;
            r.GetData<Vector2>().CopyTo(seenSand);
            seenCorner = at0;
            seenFrom = from;
            seenReady = true;
        });
    }

    public bool PeakNear(Vector2 at, float within, out Vector3 top, out float height)
    {
        top = Vector3.zero;
        height = 0f;
        if (!Live || !seenReady || seenCorner != corner) return false;
        for (int z = 0; z < SeenTexels; z++)
            for (int x = 0; x < SeenTexels; x++)
            {
                var w = new Vector2(seenCorner.x + (seenFrom.x + x + 0.5f) * SandPatchPlan.Texel, seenCorner.y + (seenFrom.y + z + 0.5f) * SandPatchPlan.Texel);
                if ((w - at).sqrMagnitude > within * within) continue;
                var v = seenSand[z * SeenTexels + x];
                if (v.x <= height) continue;
                height = v.x;
                top = new Vector3(w.x, v.x + v.y, w.y);
            }
        return height > 0f;
    }

    public bool SandUnder(Vector2 at, float within, float wider, System.Action<float, float> done)
    {
        if (!Live || now == null) return false;
        int r = Mathf.CeilToInt(wider / SandPatchPlan.Texel) + 1, n = r * 2 + 1;
        int fx = Mathf.Clamp(Mathf.FloorToInt((at.x - corner.x) / SandPatchPlan.Texel) - r, 0, SandPatchPlan.Texels - n);
        int fz = Mathf.Clamp(Mathf.FloorToInt((at.y - corner.y) / SandPatchPlan.Texel) - r, 0, SandPatchPlan.Texels - n);
        var at0 = corner;
        AsyncGPUReadback.Request(now, 0, fx, n, fz, n, 0, 1, req =>
        {
            if (this == null || req.hasError || corner != at0) return;
            var data = req.GetData<Vector2>();
            float high = float.NegativeInfinity, low = float.PositiveInfinity;
            for (int z = 0; z < n; z++)
                for (int x = 0; x < n; x++)
                {
                    var w = new Vector2(at0.x + (fx + x + 0.5f) * SandPatchPlan.Texel, at0.y + (fz + z + 0.5f) * SandPatchPlan.Texel);
                    float d2 = (w - at).sqrMagnitude, top = data[z * n + x].x + data[z * n + x].y;
                    if (d2 <= within * within) high = Mathf.Max(high, top);
                    if (d2 <= wider * wider) low = Mathf.Min(low, top);
                }
            if (!float.IsInfinity(high)) done(high, Mathf.Min(low, high));
        });
        return true;
    }

    readonly List<SandPatchPlan.Stamp> touches = new();

    public void Touch(SandPatchPlan.Stamp s) => touches.Add(s);

    public bool Shows(Vector3 at)
    {
        if (!Live || !shown) return false;
        float margin = 0.6f;
        return at.x > drawCorner.x + margin && at.z > drawCorner.y + margin && at.x < drawCorner.x + drawn - margin && at.z < drawCorner.y + drawn - margin;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("SandPatch.LateUpdate");
        var isles = Islands.Instance;
        var cam = Camera.main;
        var me = Crews.Here;
        Vector3 focus = me != null && !me.Aboard ? me.transform.position : cam != null ? cam.transform.position : Vector3.zero;
        var focusXZ = new Vector2(focus.x, focus.z);
        var ground = isles != null ? isles.GroundPartAt(focusXZ) : null;
        bool near = ground != null && Shader.GetGlobalVector(SeaBedRectId).w > 0.5f && isles.HeightAt(focusXZ) > -4f && focus.y - isles.HeightAt(focusXZ) < 30f;
        if (!near)
        {
            if (Live) Leave();
            return;
        }
        float seaLevel = theSea.Here ? theSea.InScene.transform.position.y : 0f;
        var bedNow = Shader.GetGlobalTexture(SeaBedId);
        var bedRectNow = Shader.GetGlobalVector(SeaBedRectId);
        if (!placed || SandPatchPlan.Moves(corner, focusXZ) || bedNow != bedOf || bedRectNow != bedRectOf) Move(placed && !SandPatchPlan.Moves(corner, focusXZ) ? corner : SandPatchPlan.Corner(focusXZ), seaLevel);
        Live = true;
        float clock = GameClock.Time;
        Gather();
        foreach (var s in stamps) Press(s);
        if (stamps.Count > 0) touchedUntil = clock + 4f;
        stamps.Clear();
        if (clock < touchedUntil && touched.width > 0) Settle();
        else touched = new RectInt(0, 0, 0, 0);
        if (clock >= washAt)
        {
            washAt = clock + 0.25f;
            Wash();
        }
        var newDraw = new Vector2(Snapped(focusXZ.x - drawn * 0.5f), Snapped(focusXZ.y - drawn * 0.5f));
        if (newDraw != drawCorner) { drawCorner = newDraw; Version++; }
        islandOrigin = ground.transform.position;
        Shader.SetGlobalTexture(TexId, now);
        Shader.SetGlobalVector(RectId, new Vector4(corner.x, corner.y, 1f / SandPatchPlan.Side, shown ? 1f : 0f));
        Shader.SetGlobalVector(DrawRectId, new Vector4(drawCorner.x, drawCorner.y, drawn, 0f));
        Shader.SetGlobalVector(OriginId, islandOrigin);
        if (!shown)
        {
            Shader.DisableKeyword(in patchKeyword);
            return;
        }
        Shader.EnableKeyword(in patchKeyword);
        Draw(ground);
    }

    float Snapped(float v) => Mathf.Round(v / (spacing * 2f)) * spacing * 2f;

    void Draw(Renderer ground)
    {
        var material = ground.sharedMaterial;
        if (material == null) return;
        if (overlay == null || overlayOf != material)
        {
            if (overlay != null) DestroyImmediate(overlay);
            overlay = new Material(material) { name = "Soft sand", hideFlags = HideFlags.DontSave };
            overlay.EnableKeyword(SandPatchPlan.OverlayKeyword);
            overlayOf = material;
        }
        UnderfootStep.Lie(overlay);
        ground.GetPropertyBlock(block);
        var matrix = Matrix4x4.Translate(new Vector3(drawCorner.x, 0f, drawCorner.y));
        var rp = new RenderParams(overlay)
        {
            worldBounds = new Bounds(new Vector3(drawCorner.x + drawn * 0.5f, 0f, drawCorner.y + drawn * 0.5f), new Vector3(drawn, 400f, drawn)),
            shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, layer = ground.gameObject.layer, matProps = block,
        };
        DrawsTold.Tell("sand", rp, mesh, 0, 1);
        Graphics.RenderMesh(rp, mesh, 0, matrix);
    }

    void Leave()
    {
        KeepAll();
        Live = false;
        placed = false;
        heaps.Clear();
        Shader.DisableKeyword(in patchKeyword);
        Shader.SetGlobalVector(RectId, Vector4.zero);
        Version++;
    }

    Vector4 Window(Vector2 at) => new(at.x, at.y, SandPatchPlan.Texel, SandPatchPlan.Texels);

    static int Groups(int n) => (n + 7) / 8;

    void Move(Vector2 to, float seaLevel)
    {
        if (placed) KeepAll();
        var bed = Shader.GetGlobalTexture(SeaBedId);
        bedOf = bed;
        bedRectOf = Shader.GetGlobalVector(SeaBedRectId);
        compute.SetTexture(shift, BedId, bed != null ? bed : none);
        compute.SetVector(BedRectId, bed != null ? bedRectOf : Vector4.zero);
        compute.SetFloat(SeaLevelId, seaLevel);
        compute.SetVector(WindowId, Window(to));
        var moved = placed ? to - corner : Vector2.zero;
        compute.SetInts(MovedId, Mathf.RoundToInt(moved.x / SandPatchPlan.Texel), Mathf.RoundToInt(moved.y / SandPatchPlan.Texel), placed ? 1 : 0, 0);
        var first = SandPatchPlan.TileOf(to);
        var kept = new Vector4();
        float clock = GameClock.Time;
        for (int k = 0; k < 4; k++)
        {
            var key = first + new Vector2Int(k & 1, k >> 1);
            bool has = tiles.TryGetValue(key, out var t);
            compute.SetTexture(shift, TileIds[k], has ? t.texture : none);
            kept[k] = has ? SandPatchPlan.Kept(clock - t.leftAt, true) : 1f;
        }
        var tileCorner = SandPatchPlan.TileCorner(first);
        compute.SetVector(TilesAtId, new Vector4(tileCorner.x, tileCorner.y, SandPatchPlan.TileSide, 0f));
        compute.SetVector(TileKeptId, kept);
        compute.SetTexture(shift, PrevId, now);
        compute.SetTexture(shift, NextId, next);
        compute.Dispatch(shift, Groups(SandPatchPlan.Texels), Groups(SandPatchPlan.Texels), 1);
        (now, next) = (next, now);
        corner = to;
        placed = true;
        touched = new RectInt(0, 0, 0, 0);
        Version++;
    }

    void KeepAll()
    {
        SandPatchPlan.TilesUnder(corner, under);
        float clock = GameClock.Time;
        compute.SetVector(WindowId, Window(corner));
        compute.SetTexture(keep, PatchInId, now);
        foreach (var key in under)
        {
            if (!tiles.TryGetValue(key, out var t)) t = new Tile { texture = Make("Lasting sand", SandPatchPlan.TileTexels, RenderTextureFormat.RFloat) };
            t.leftAt = clock;
            tiles[key] = t;
            var c = SandPatchPlan.TileCorner(key);
            compute.SetVector(TileRectId, new Vector4(c.x, c.y, SandPatchPlan.TileSide / SandPatchPlan.TileTexels, 0f));
            compute.SetTexture(keep, TileOutId, t.texture);
            compute.Dispatch(keep, Groups(SandPatchPlan.TileTexels), Groups(SandPatchPlan.TileTexels), 1);
        }
        while (tiles.Count > lasting)
        {
            var oldest = default(Vector2Int);
            float when = float.MaxValue;
            foreach (var kv in tiles) if (kv.Value.leftAt < when) { when = kv.Value.leftAt; oldest = kv.Key; }
            tiles[oldest].texture.Release();
            Object.Destroy(tiles[oldest].texture);
            tiles.Remove(oldest);
        }
    }

    bool Inside(Vector2 at, float reach) => at.x - reach > corner.x && at.y - reach > corner.y && at.x + reach < corner.x + SandPatchPlan.Side && at.y + reach < corner.y + SandPatchPlan.Side;

    void Gather()
    {
        var prints = Footprints.Instance;
        if (prints != null)
        {
            int newest = lastPrint;
            foreach (var p in prints.Book.prints)
            {
                if (p.id <= lastPrint) continue;
                newest = Mathf.Max(newest, p.id);
                if (!float.IsNaN(p.taken)) continue;
                var s = SandPatchPlan.Print(p.at, p.forward, p.left);
                if (!Inside(s.at, SandPatchPlan.Reach(s))) continue;
                s.rim = SandPatchPlan.PrintRimFor(s, corner);
                stamps.Add(s);
            }
            lastPrint = newest;
        }
        var castles = Sandcastles.Instance;
        if (castles != null)
        {
            heapsGone.Clear();
            foreach (var id in heaps.Keys) heapsGone.Add(id);
            foreach (var h in castles.Book.heaps)
            {
                heapsGone.Remove(h.id);
                var middle = new Vector2(h.at.x, h.at.z);
                if (!Inside(middle, SandcastleBook.Radius(SandcastleBook.Tallest) + 0.6f)) continue;
                bool seen = heaps.TryGetValue(h.id, out float was);
                if (h.poured && !seen)
                {
                    heaps[h.id] = h.height;
                    continue;
                }
                if (seen && h.height <= was) { heaps[h.id] = Mathf.Min(was, h.height); continue; }
                bool fresh = !seen && h.height <= SandcastleBook.ScoopAdds + 1e-4f;
                if (!seen) was = 0f;
                if (seen || fresh) SandPatchPlan.Heaped(h.at, was, h.height, Scooper(h.at), stamps);
                else stamps.Add(new SandPatchPlan.Stamp { kind = SandPatchPlan.Kind.Heap, at = middle, radius = SandcastleBook.Radius(h.height), amount = h.height, way = Vector2.zero });
                heaps[h.id] = h.height;
            }
            foreach (var id in heapsGone) heaps.Remove(id);
        }
        Furrows();
        foreach (var s in touches)
            if (Inside(s.at, SandPatchPlan.Reach(s))) stamps.Add(s);
        touches.Clear();
    }

    Vector3 Scooper(Vector3 heap)
    {
        Vector3 best = heap + Vector3.back;
        float nearest = float.MaxValue;
        var me = Crews.Here;
        if (me != null)
        {
            nearest = (me.transform.position - heap).sqrMagnitude;
            best = me.transform.position;
        }
        foreach (var other in Crews.Shared)
        {
            if (!Crews.Alive(other) || !other.IsSpawned || other.IsOwner) continue;
            float d = (other.Feet - heap).sqrMagnitude;
            if (d < nearest) { nearest = d; best = other.Feet; }
        }
        return best;
    }

    void Furrows()
    {
        float clock = GameClock.Time;
        if (clock >= boatsAt)
        {
            boatsAt = clock + 2f;
            boats = LandFaces.BoatsHere;
        }
        var isles = Islands.Instance;
        if (isles == null) return;
        for (int one = 0; one < boats.Count; one++)
        {
            var b = boats[one];
            if (LandFaces.Gone(b) || !b.isActiveAndEnabled || b.design == null || b.Stowed) continue;
            var t = b.transform;
            var middle = new Vector2(t.position.x, t.position.z);
            if (!Inside(middle, b.design.length)) continue;
            var keel = KeelDepth(b);
            var forward = new Vector3(t.forward.x, 0f, t.forward.z);
            if (forward.sqrMagnitude < 1e-4f) continue;
            forward.Normalize();
            for (int k = -2; k <= 2; k++)
            {
                var at = t.position + forward * (k * b.design.length * 0.2f);
                at.y = keel;
                float g = isles.HeightAt(new Vector2(at.x, at.z));
                if (at.y > g + 0.05f) continue;
                float river = RiverRaisingStep.Water(new Vector3(at.x, g, at.z), out float stands, out _) ? stands : float.MinValue;
                if (!SandPatchPlan.FurrowSeen(g, theSea.Level, river)) continue;
                at.y = SandPatchPlan.FurrowTo(keel, g, theSea.Level);
                var s = SandPatchPlan.Furrow(at, forward, b.design.beam);
                if (Inside(s.at, SandPatchPlan.Reach(s))) stamps.Add(s);
            }
        }
    }

    float KeelDepth(ILandBoat b)
    {
        float low = float.MaxValue;
        b.GetComponentsInChildren(colliders);
        foreach (var c in colliders)
            if (c.enabled && !c.isTrigger) low = Mathf.Min(low, c.bounds.min.y);
        return low == float.MaxValue ? b.transform.position.y : low;
    }

    readonly int[] cutOut = new int[4];

    void Press(SandPatchPlan.Stamp s)
    {
        var from = SandPatchPlan.TexelsFrom(s, corner, out int size);
        int fx = from.x, fz = from.y;
        compute.SetVector(WindowId, Window(corner));
        compute.SetVector(StampAId, new Vector4(s.at.x, s.at.y, s.radius, s.amount));
        compute.SetVector(StampBId, new Vector4(s.way.x, s.way.y, (float)s.kind, s.left ? 1f : 0f));
        compute.SetVector(StampCId, new Vector4(s.rim, 0f, 0f, 0f));
        (cutOut[0], cutOut[1], cutOut[2], cutOut[3]) = (fx, fz, size, size);
        compute.SetInts(FromId, cutOut);
        compute.SetTexture(stamp, PatchId, now);
        compute.Dispatch(stamp, Groups(size), Groups(size), 1);
        var r = new RectInt(fx - 24, fz - 24, size + 48, size + 48);
        if (touched.width == 0) touched = r;
        else
        {
            int x0 = Mathf.Min(touched.xMin, r.xMin), z0 = Mathf.Min(touched.yMin, r.yMin);
            touched = new RectInt(x0, z0, Mathf.Max(touched.xMax, r.xMax) - x0, Mathf.Max(touched.yMax, r.yMax) - z0);
        }
        Stamped++;
    }

    void Settle()
    {
        int x0 = Mathf.Max(touched.xMin, 1), z0 = Mathf.Max(touched.yMin, 1);
        int x1 = Mathf.Min(touched.xMax, SandPatchPlan.Texels - 1), z1 = Mathf.Min(touched.yMax, SandPatchPlan.Texels - 1);
        if (x1 <= x0 || z1 <= z0) return;
        compute.SetVector(WindowId, Window(corner));
        compute.SetFloat(TalusId, SandPatchPlan.Talus * SandPatchPlan.Texel);
        compute.SetFloat(FlowId, 0.2f);
        compute.SetInts(FromId, x0, z0, x1 - x0, z1 - z0);
        compute.SetTexture(settle, PrevId, now);
        compute.SetTexture(settle, NextId, next);
        compute.SetTexture(copy, PatchInId, next);
        compute.SetTexture(copy, PatchId, now);
        for (int i = 0; i < settles; i++)
        {
            compute.Dispatch(settle, Groups(x1 - x0), Groups(z1 - z0), 1);
            compute.Dispatch(copy, Groups(x1 - x0), Groups(z1 - z0), 1);
        }
    }

    void Wash()
    {
        var wet = Shader.GetGlobalTexture(WetSandTexId);
        var rect = Shader.GetGlobalVector(WetSandRectId);
        if (wet == null || rect.w < 0.5f) return;
        compute.SetVector(WindowId, Window(corner));
        compute.SetTexture(wash, WetId, wet);
        compute.SetVector(WetRectId, rect);
        compute.SetFloat(SmoothId, Mathf.Exp(-0.25f / SandPatchPlan.SeaSmooths));
        var sea = theSea.InScene;
        compute.SetVector(BlownId, new Vector4(RunningSandStep.On && sea != null ? RunningSand.Kept(sea.weather.WindSpeed, 0.25f) : 1f, RunningSand.ShallowMost));
        compute.SetTexture(wash, PatchId, now);
        compute.Dispatch(wash, Groups(SandPatchPlan.Texels), Groups(SandPatchPlan.Texels), 1);
    }
}
