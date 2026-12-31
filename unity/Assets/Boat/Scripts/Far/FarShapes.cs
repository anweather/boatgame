using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// Every island seen from far off (B148, B164, B168): the one drawer of the islands' far shapes. Which islands want one, and how far each is seen, is Reach's (over the curve of the world from the eye, and the air not yet hiding it); which islands are wanted is worked out on a worker after the first look (T80: on the main thread it took 16 ms in a frame arriving at the gorge island), each shape is made on a worker from its plan (IslandFar.For), nearest first, the stand-in until the island's own shape from afar is there and that until the coarse island is (#1672; one taking another's place while it may be looked at grows into it, FarGrown), and drawn where the island itself is not (Islands shows it within its hand-over, once it is built), with what another module hands it to draw beside an island (Beside: a great city's skyline and its lights, F46, D53) in the same air and pull, fading in by its own distance and over BesideComesIn seconds once handed, and across the hand-over's band over the island itself, pulled a little toward the eye and fading out (F40: handingOver, Reach.FarLeft), a great city laid there drawn under it as the island itself is (CitiesInWorld, F44), and the things handed it to draw at their own place and turn (Thing: a boat's block past its LODGroup's last line, F48, drawn there in the same shader, so the two are one picture where they meet), from their own distance on while over the horizon and not hidden by the air; all in the air (Air.hlsl), sunk by the curve of the world and drawn nearer and smaller past Reach.DrawnAt. ForestBeacon draws the forest island's rain and cloud cap.
[ExecuteAlways]
[DefaultExecutionOrder(100)]
public class FarShapes : MonoBehaviour
{
    public const string IslandShader = "Boat/Far Island";
    public const int Workers = 2;
    public const float LookAgainPast = 250f, LookAgainHigher = Reach.LooksFrom, DropPast = 1.2f, HandOverPull = 0.02f;
    public const int BeforeCloudsFallsAndSmoke = 30;
    static readonly int SrcBlendId = Shader.PropertyToID("_SrcBlend"), DstBlendId = Shader.PropertyToID("_DstBlend"), ZWriteId = Shader.PropertyToID("_ZWrite"), PullId = Shader.PropertyToID("_Pull"), FarLeftId = Shader.PropertyToID("_FarLeft"), CullId = Shader.PropertyToID("_Cull"), LitId = Shader.PropertyToID("_Lit"), StillWasId = Shader.PropertyToID("_StillWas");

    public static FarShapes Instance { get; private set; }

    sealed class Far
    {
        public IslandSeen plan;
        public Task<ForestFar.Shape> making, next;
        public IslandSeen nextPlan;
        public Mesh mesh;
        public float highest;
        public FarSight smoke, birds;
        public FarCoarse.Part[] parts;
        public int part;
        public int drawnAt = -1;
        public float grown = 1f, changesFor, lingers;
        public bool mayBeSeen, bare;
        public MaterialPropertyBlock left;
    }

    readonly Dictionary<long, Far> far = new();

    sealed class Besides
    {
        public Mesh shape, lights;
        public Material lit;
        public float from, fadesOver, highest, shown;
        public MaterialPropertyBlock block, glow;
        public System.Func<float> litBy;
        public System.Func<bool> holds;
        public float held;
    }

    readonly Dictionary<long, Besides> besides = new();
    [System.NonSerialized] Material beside, besideFading, besideHanding;

    public const float BesideComesIn = 2f, BesideGoes = 2f;

    public static float LightsLit;

    sealed class FarThing
    {
        public Transform at;
        public Mesh shape;
        public float from;
    }

    readonly List<FarThing> things = new();

    public int DrawnThings { get; private set; }

    public static bool Thing(Transform at, Mesh shape, float from)
    {
        if (Instance == null || at == null) return false;
        foreach (var t in Instance.things)
            if (t.at == at)
            {
                t.shape = shape;
                t.from = from;
                return true;
            }
        Instance.things.Add(new FarThing { at = at, shape = shape, from = from });
        return true;
    }

    public static void LetGoThing(Transform at) => Instance?.things.RemoveAll(t => t.at == at);

    public int DrawnBeside { get; private set; }
    readonly List<IslandSeen> near = new(), wanted = new();
    readonly List<long> gone = new();
    int madeFor = int.MinValue, changesSeen = -1, round, cleared, sourcesSeen;
    Task<List<IslandSeen>> looking;
    int lookingFor;
    Vector2 lookedFrom;
    float lookedHeight = float.NaN;
    [System.NonSerialized] Material island, handingOver;

    public int Drawn { get; private set; }
    readonly FarSightsDrawn sights = new();

    public string Holding()
    {
        var detail = new int[4];
        foreach (var f in far.Values) detail[Mathf.Clamp(f.plan.FarDetail, 0, 3)]++;
        return $"{far.Count} far shapes, their plans {detail[0]} stand-ins, {detail[1]} their own shape from afar, {detail[2]} coarse, {detail[3]} whole; {besides.Count} drawn beside them";
    }

    public void LetGoAll() => Clear();

    public bool Ready
    {
        get
        {
            foreach (var p in wanted)
                if (!far.TryGetValue(Key(p), out var f) || f.mesh == null) return false;
            return !float.IsNaN(lookedHeight) && looking == null;
        }
    }

    public static long Key(IslandSeen p) => Key(p.centre);

    public static long Key(Vector2 centre) => FarKeys.Of(centre);

    public static bool Beside(Vector2 centre, Mesh shape, Mesh lights, Material lit, float from, float fadesOver, float highest, System.Func<float> litBy = null, System.Func<bool> holds = null)
    {
        if (Instance == null) return false;
        var key = FarKeys.Beside(centre);
        Instance.LetGoBeside(key);
        Instance.besides[key] = new Besides { shape = shape, lights = lights, lit = lit, from = from, fadesOver = Mathf.Max(fadesOver, 1f), highest = highest, litBy = litBy, holds = holds };
        return true;
    }

    public static void BesideLeft(Vector2 centre, List<int> triangles)
    {
        if (Instance != null && Instance.besides.TryGetValue(FarKeys.Beside(centre), out var b) && b.shape != null) b.shape.SetTriangles(triangles, 0, false);
    }

    static float Held(Besides b, bool handing)
    {
        if (b.holds == null) return 0f;
        return b.held = handing && b.holds() ? 1f : Mathf.MoveTowards(b.held, 0f, GameClock.Step / BesideGoes);
    }

    public static bool HasBeside(Vector2 centre) => Instance != null && Instance.besides.ContainsKey(FarKeys.Beside(centre));

    public static void NotBeside(Vector2 centre) => Instance?.LetGoBeside(FarKeys.Beside(centre));

    void LetGoBeside(long key)
    {
        if (!besides.TryGetValue(key, out var b)) return;
        besides.Remove(key);
        Gone(b.shape);
        Gone(b.lights);
    }

    static void Gone(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Destroy(o);
        else DestroyImmediate(o);
    }

    public static bool Has(IslandSeen plan) => Instance != null && Instance.isActiveAndEnabled && Instance.far.TryGetValue(Key(plan), out var f) && f.mesh != null;

    public static bool Top(IslandSeen plan, out float highest)
    {
        highest = 0f;
        if (Instance == null || !Instance.far.TryGetValue(Key(plan), out var f) || f.mesh == null) return false;
        highest = f.highest;
        return true;
    }

    public static bool DrewLast(IslandSeen plan, out float highest)
    {
        highest = 0f;
        if (Instance == null || !Instance.far.TryGetValue(Key(plan), out var f) || f.mesh == null || f.drawnAt != Instance.round) return false;
        highest = f.highest;
        return true;
    }

    void OnEnable()
    {
        Instance = this;
        var shader = Shader.Find(IslandShader);
        if (shader == null) Debug.LogError($"FarShapes: no shader {IslandShader} in this build");
        else
        {
            island = new Material(shader) { name = IslandShader, hideFlags = HideFlags.DontSave };
            handingOver = HandingOver(shader);
            beside = new Material(shader) { name = IslandShader + ", beside", hideFlags = HideFlags.DontSave };
            beside.SetFloat(CullId, (float)UnityEngine.Rendering.CullMode.Off);
            besideFading = HandingOver(shader);
            besideFading.name = IslandShader + ", beside, coming in";
            besideFading.SetFloat(PullId, 0f);
            besideFading.SetFloat(CullId, (float)UnityEngine.Rendering.CullMode.Off);
            besideHanding = HandingOver(shader);
            besideHanding.name = IslandShader + ", beside, handing over";
            besideHanding.SetFloat(CullId, (float)UnityEngine.Rendering.CullMode.Off);
        }
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Clear();
        if (island != null)
        {
            if (Application.isPlaying) Destroy(island);
            else DestroyImmediate(island);
        }
        if (handingOver != null)
        {
            if (Application.isPlaying) Destroy(handingOver);
            else DestroyImmediate(handingOver);
        }
        island = handingOver = null;
        Gone(beside);
        Gone(besideFading);
        Gone(besideHanding);
        beside = besideFading = besideHanding = null;
        madeFor = int.MinValue;
    }

    void Clear()
    {
        foreach (var f in far.Values) Free(f);
        far.Clear();
        foreach (var b in besides.Values)
        {
            Gone(b.shape);
            Gone(b.lights);
        }
        besides.Clear();
        sights.Clear();
        wanted.Clear();
        lookedHeight = float.NaN;
        looking = null;
        cleared++;
    }

    static void Free(Far f)
    {
        if (f.mesh == null) return;
        if (Application.isPlaying) Destroy(f.mesh);
        else DestroyImmediate(f.mesh);
        f.mesh = null;
    }

    void Update()
    {
        using var cost = Cost.Of("FarShapes.Update");
        Drawn = DrawnBeside = DrawnThings = 0;
        round++;
        var islands = FarFaces.Islands;
        int seed = islands.Here ? islands.Seed : 1;
        if (madeFor != seed || sourcesSeen != IslandsSeen.Sources)
        {
            Clear();
            madeFor = seed;
            sourcesSeen = IslandsSeen.Sources;
        }
        var cam = Camera.main;
        if (cam == null) return;
        var eye = new Vector2(cam.transform.position.x, cam.transform.position.z);
        float height = cam.transform.position.y;
        Looked();
        if (looking == null && (float.IsNaN(lookedHeight) || (eye - lookedFrom).magnitude > LookAgainPast || Mathf.Abs(height - lookedHeight) > LookAgainHigher || changesSeen != IslandsSeen.Changes)) Look(seed, eye, height);
        Make(seed, cam);
        if (island == null || ShutIn.Now) return;
        var air = AirInPlay.Written;
        if (FarSights.SmokeShown) sights.Begin();
        foreach (var f in far.Values)
        {
            if (f.mesh == null) continue;
            f.grown = FarGrown.Next(f.grown, f.changesFor, GameClock.Step, f.mayBeSeen);
            bool seen = f.mayBeSeen;
            f.mayBeSeen = false;
            var centre = World.Near(f.plan.centre, eye);
            float away = (centre - eye).magnitude;
            bool handing = islands != null && islands.ShowsNear(f.plan);
            f.lingers = FarGrown.Lingers(f.lingers, handing, f.drawnAt == round - 1, seen, GameClock.Step);
            float left = handing ? Mathf.Max(f.lingers, Reach.FarLeft(f.plan, Reach.Away(centre, eye, FarGrown.Over(height, f.plan.Extent.peak)))) : 1f;
            if (FarSights.SmokeShown) sights.Draw(Key(f.plan), f.smoke, centre, cam.transform.position, air, left);
            if (FarSights.On) sights.Draw(Key(f.plan), f.birds, centre, cam.transform.position, air, left);
            bool gone = left <= 0f || handing && handingOver == null;
            var b = HeldBeside(f, handing, gone, centre, away, cam.transform.position, out float held);
            if (gone) continue;
            if (away - f.plan.half > Reach.SeenTo(f.plan, air, height, f.highest)) continue;
            var at = new Vector3(centre.x, 0f, centre.y);
            var rp = new RenderParams(handing ? handingOver : island) { worldBounds = Bounds(cam.transform.position, at, f.plan.half, f.highest), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            if (handing || f.grown < 1f)
            {
                f.left ??= new MaterialPropertyBlock();
                f.left.SetFloat(FarLeftId, left);
                f.left.SetFloat(StillWasId, 1f - f.grown);
                rp.matProps = f.left;
            }
            f.mayBeSeen = FarGrown.MaySee(cam.transform.forward, at - cam.transform.position, f.plan.half, cam.fieldOfView, cam.aspect);
            DrawPart(f, rp, at, handing ? 0f : away - f.plan.half, cam);
            f.drawnAt = round;
            Drawn++;
            if (b != null) DrawBeside(b, at, away, handing && held <= 0f, Mathf.Max(left, held), cam.transform.position, f.plan.half, Mathf.Max(f.highest, b.highest));
        }
        if (FarSights.SmokeShown) sights.End();
        DrawThings(cam.transform.position, air);
    }

    static void DrawPart(Far f, RenderParams rp, Vector3 at, float away, Camera cam)
    {
        f.part = f.parts == null || f.grown < 1f ? 0 : FarCoarse.At(f.parts, away, FarSkyline.PixelOf(cam.fieldOfView, cam.pixelHeight), f.part);
        DrawsTold.Tell("far islands", rp, f.mesh, f.part, 1);
        Graphics.RenderMesh(rp, f.mesh, f.part, Matrix4x4.Translate(at));
    }

    void DrawThings(Vector3 eye, Air air)
    {
        things.RemoveAll(t => t.at == null);
        foreach (var t in things)
        {
            if (t.shape == null || !t.at.gameObject.activeInHierarchy) continue;
            var shape = t.shape.bounds;
            var middle = t.at.TransformPoint(shape.center);
            float away = (middle - eye).magnitude;
            if (away < t.from) continue;
            float half = shape.extents.magnitude, top = middle.y + shape.extents.y, bottom = middle.y - shape.extents.y;
            if (away - half > Mathf.Min(Reach.OverHorizon(eye.y, top), Reach.AirSeenTo(LowHaze.Toward(air, eye.y, top)))) continue;
            var rp = new RenderParams(island) { worldBounds = Bounds(eye, new Vector3(middle.x, bottom, middle.z), half, top - bottom), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            DrawsTold.Tell("far things", rp, t.shape, 0, 1);
            Graphics.RenderMesh(rp, t.shape, 0, t.at.localToWorldMatrix);
            DrawnThings++;
        }
    }

    Besides HeldBeside(Far f, bool handing, bool alone, Vector2 centre, float away, Vector3 eye, out float held)
    {
        held = besides.TryGetValue(FarKeys.Beside(f.plan.centre), out var b) ? Held(b, handing) : 0f;
        if (alone && held > 0f) DrawBeside(b, new Vector3(centre.x, 0f, centre.y), away, false, held, eye, f.plan.half, Mathf.Max(f.highest, b.highest));
        return b;
    }

    void DrawBeside(Besides b, Vector3 at, float away, bool handing, float left, Vector3 eye, float half, float high)
    {
        b.shown = Mathf.MoveTowards(b.shown, 1f, GameClock.Step / BesideComesIn);
        float shown = Mathf.Min(b.shown, Mathf.Clamp01((b.from - away) / b.fadesOver)) * left;
        if (shown <= 0f || beside == null) return;
        var rp = new RenderParams(handing ? besideHanding : shown < 1f ? besideFading : beside) { worldBounds = Bounds(eye, at, half, high), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
        if (shown < 1f)
        {
            b.block ??= new MaterialPropertyBlock();
            b.block.SetFloat(FarLeftId, shown);
            rp.matProps = b.block;
        }
        var put = Matrix4x4.Translate(at);
        if (b.shape != null)
        {
            DrawsTold.Tell("far islands' towns", rp, b.shape, 0, 1);
            Graphics.RenderMesh(rp, b.shape, 0, put);
            DrawnBeside++;
        }
        float lit = b.litBy != null ? b.litBy() : LightsLit;
        if (b.lights == null || b.lit == null || lit <= 0f) return;
        b.glow ??= new MaterialPropertyBlock();
        b.glow.SetFloat(LitId, lit * shown);
        b.glow.SetFloat(PullId, handing ? HandOverPull : 0f);
        Graphics.RenderMesh(new RenderParams(b.lit) { worldBounds = rp.worldBounds, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, matProps = b.glow }, b.lights, 0, put);
        DrawnBeside++;
    }

    static Material HandingOver(Shader shader)
    {
        var m = new Material(shader) { name = IslandShader + ", handing over", hideFlags = HideFlags.DontSave, renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent - BeforeCloudsFallsAndSmoke };
        m.SetFloat(SrcBlendId, (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat(DstBlendId, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetFloat(ZWriteId, 0f);
        m.SetFloat(PullId, HandOverPull);
        return m;
    }

    void Look(int seed, Vector2 eye, float height)
    {
        using var cost = Cost.Of("FarShapes.Look");
        bool first = float.IsNaN(lookedHeight);
        lookedFrom = eye;
        lookedHeight = height;
        changesSeen = IslandsSeen.Changes;
        if (first || !Application.isPlaying)
        {
            Reach.Wanted(seed, eye, height, near, wanted);
            DropFar(eye, height);
            return;
        }
        lookingFor = cleared;
        looking = LowWork.Run(() =>
        {
            var into = new List<IslandSeen>();
            Reach.Wanted(seed, eye, height, new List<IslandSeen>(), into);
            return into;
        });
    }

    void Looked()
    {
        if (looking == null || !looking.IsCompleted) return;
        using var cost = Cost.Of("FarShapes.Looked");
        var done = looking;
        looking = null;
        if (lookingFor != cleared) return;
        if (done.IsFaulted)
        {
            Debug.LogException(done.Exception);
            return;
        }
        wanted.Clear();
        wanted.AddRange(done.Result);
        DropFar(lookedFrom, lookedHeight);
    }

    void DropFar(Vector2 eye, float height)
    {
        gone.Clear();
        foreach (var pair in far)
        {
            var f = pair.Value;
            if (f.making != null || f.next != null) continue;
            if ((World.Near(f.plan.centre, eye) - eye).magnitude - f.plan.half > Reach.LooksTo(f.plan, height) * DropPast)
            {
                Free(f);
                gone.Add(pair.Key);
            }
        }
        foreach (long key in gone) far.Remove(key);
    }

    public const int RaisedAFrame = 1;

    static bool MayRaise() => !Application.isPlaying || FrameShare.Now.Begin("FarShapes.Raise", GameClock.Frame, GameClock.WorkerSeconds, true);

    void Make(int seed, Camera cam)
    {
        using var cost = Cost.Of("FarShapes.Make");
        int busy = 0, raised = 0;
        foreach (var f in far.Values)
        {
            if (f.making == null) continue;
            if (!f.making.IsCompleted && Application.isPlaying || Application.isPlaying && raised >= RaisedAFrame && !f.making.IsFaulted || !MayRaise())
            {
                busy++;
                continue;
            }
            raised++;
            if (f.making.IsFaulted) Debug.LogException(f.making.Exception);
            else Raise(f, f.making.Result);
            FrameShare.Now.End(GameClock.WorkerSeconds);
            f.making = null;
        }
        foreach (var f in far.Values)
        {
            if (f.next == null) continue;
            if (!f.next.IsCompleted && Application.isPlaying || Application.isPlaying && raised >= RaisedAFrame && !f.next.IsFaulted || !MayRaise())
            {
                busy++;
                continue;
            }
            raised++;
            if (f.next.IsFaulted) Debug.LogException(f.next.Exception);
            else
            {
                Free(f);
                Raise(f, f.next.Result);
                f.plan = f.nextPlan;
            }
            FrameShare.Now.End(GameClock.WorkerSeconds);
            f.next = null;
            f.nextPlan = default;
        }
        foreach (var p in wanted)
        {
            if (Application.isPlaying && busy >= Workers) break;
            long key = Key(p);
            if (far.TryGetValue(key, out var had))
            {
                if (p.FarDetail < had.plan.FarDetail && had.making == null && had.next == null) had.plan = p;
                else if ((p.FarDetail > had.plan.FarDetail || had.bare && !LowWork.InTheDark && Reach.WoodsAsked(p, cam.transform.position)) && had.making == null && had.next == null)
                {
                    had.nextPlan = p;
                    had.bare = false;
                    had.next = had.mayBeSeen ? Changing(had.plan, p, seed, cam) : Packed(p, seed);
                    busy++;
                }
                continue;
            }
            far[key] = new Far { plan = p, bare = LowWork.InTheDark && !p.WoodsKnown, making = Packed(p, seed) };
            busy++;
        }
        if (Application.isPlaying) return;
        foreach (var f in far.Values)
        {
            if (f.making == null) continue;
            if (f.making.IsFaulted) Debug.LogException(f.making.Exception);
            else Raise(f, f.making.Result);
            f.making = null;
        }
    }

    static Task<ForestFar.Shape> Packed(IslandSeen plan, int seed) => LowWork.First(() => FarCoarse.With(IslandFar.For(plan, seed)).Packed());

    static Task<ForestFar.Shape> Changing(IslandSeen old, IslandSeen to, int seed, Camera cam)
    {
        var eye = cam.transform.position;
        var toEye = new Vector2(eye.x, eye.z) - World.Near(to.centre, new Vector2(eye.x, eye.z));
        float away = Mathf.Max(toEye.magnitude, 1f), up = Mathf.Max(eye.y, WorldShapes.LowestEye), pixel = FarSkyline.PixelOf(cam.fieldOfView, cam.pixelHeight);
        return LowWork.Run(() =>
        {
            var changing = FarGrown.From(IslandFar.For(old, seed), IslandFar.For(to, seed), to.half, IslandFar.DryFrom);
            changing.changesFor = FarGrown.Seconds(FarGrown.Moved(changing, to.half, away, toEye / away, WorldShapes.Now, up, pixel));
            return FarCoarse.With(changing).Packed();
        });
    }

    static void Raise(Far f, ForestFar.Shape s)
    {
        f.mesh = new Mesh { name = "Island, far", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        f.mesh.SetVertices(s.verts);
        f.mesh.SetNormals(s.normals);
        f.mesh.SetColors(s.colors);
        if (s.lets != null) f.mesh.SetUVs(2, s.lets);
        if (s.was != null)
        {
            f.mesh.SetUVs(0, s.was);
            f.mesh.SetUVs(1, s.wasNormals);
        }
        f.grown = s.was != null && f.mayBeSeen ? 0f : 1f;
        f.changesFor = s.changesFor;
        const UnityEngine.Rendering.MeshUpdateFlags quick = UnityEngine.Rendering.MeshUpdateFlags.DontValidateIndices | UnityEngine.Rendering.MeshUpdateFlags.DontNotifyMeshUsers;
        f.mesh.SetIndexBufferParams(s.tris.Length, UnityEngine.Rendering.IndexFormat.UInt32);
        f.mesh.SetIndexBufferData(s.tris, 0, 0, s.tris.Length, quick | UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        f.parts = s.parts;
        f.part = 0;
        f.mesh.subMeshCount = s.parts?.Length ?? 1;
        for (int k = 0; k < f.mesh.subMeshCount; k++) f.mesh.SetSubMesh(k, new UnityEngine.Rendering.SubMeshDescriptor(s.parts?[k].first ?? 0, s.parts?[k].count ?? s.tris.Length, MeshTopology.Triangles), quick);
        f.mesh.UploadMeshData(true);
        f.highest = s.highest;
        f.smoke = s.smoke;
        f.birds = s.birds;
    }

    public static Bounds Bounds(Vector3 eye, Vector3 at, float half, float high)
    {
        var b = new Bounds(at + Vector3.up * high * 0.5f, new Vector3(half * 2f, high + 10f, half * 2f));
        float away = (at - eye).magnitude;
        if (away < Reach.BoundsShrunkFrom) return b;
        float k = Reach.BoundsShrunkFrom / away;
        return new Bounds(eye + (b.center - eye) * k, b.size * k + Vector3.one);
    }
}
