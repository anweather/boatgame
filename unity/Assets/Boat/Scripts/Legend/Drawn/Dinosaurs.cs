using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The island of dinosaurs in play (K44, #1634, -dinosaurs): while the island stands near, each frame a worker writes what the eye sees of it (DinosaurShow) and the main thread hands the finished bones to the shader, one draw a shape and distance; the sounds of that moment are asked for by name; the ground's shake moves the view; and the machine that masters the place runs the pack's hunt and tells the crew (PackHunt, PackWatch). What a knock does to this machine's own sailor is the player's (Knocked).
[DefaultExecutionOrder(900)]
public class Dinosaurs : MonoBehaviour, IRemembersTime
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public Material material;

    public const float Within = 2600f, RunNoise = 3.4f, JoltMetres = 0.035f, JoltDegrees = 0.45f;
    public const string Putting = "Dinosaurs.Put", Asking = "Dinosaurs.Ask", Hunting = "Dinosaurs.Hunt";

    public static bool On => DinosaurSwitch.On;

    public static Dinosaurs Instance { get; private set; }

    public static event System.Action<Vector3, float> Knocked;
    public static event System.Action<long, byte[]> Tells;
    public static System.Func<IShared, bool> HoldsATorch;
    public static System.Func<bool> TorchHere;

    static readonly int BonesId = Shader.PropertyToID("_Bones"), BonesEachId = Shader.PropertyToID("_BonesEach");

    RaisedIsland island;
    Task<DinosaurShow> making;
    DinosaurShow show;
    DinosaurVoices voices;
    PackHunt hunt;
    readonly PackWatch watch = new();

    public void ClockWentBack(double was, double now) => wentBack = true;

    bool wentBack;

    public bool HuntsMe => !wentBack && watch.After(Shared.Me, GameClock.World);

    Task<DinosaurShow.Seen> drawing;
    DinosaurShow.Seen seen;
    readonly GraphicsBuffer[] buffers = new GraphicsBuffer[BeastLooks.Count];
    readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[BeastLooks.Count];
    readonly Mesh[] meshes = new Mesh[BeastLooks.Count];
    readonly int[] counts = new int[BeastLooks.Count];
    Mesh laid;
    GraphicsBuffer laidBones;
    MaterialPropertyBlock laidBlock;
    readonly Matrix4x4[] laidRows = { Matrix4x4.identity, Matrix4x4.identity };
    readonly List<PackHunt.Mate> mates = new();
    readonly List<PackTold> tell = new(), heardTold = new();
    readonly List<DinosaurVoices.Heard> heard = new();
    readonly Dictionary<int, (Vector3 at, float noise)> moved = new();
    double heardTo = double.MinValue;
    float nextLook;
    bool mastered, trodden, shaderMissing;
    Vector3? alarm;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Settles()
    {
        if (DinosaurSwitch.On) WildWoods.Settles = DinosaurIsle.Settle;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (DinosaurSwitch.On && Instance == null) new GameObject("Dinosaurs").AddComponent<Dinosaurs>();
    }

    void OnEnable()
    {
        Instance = this;
        if (!DinosaurSwitch.On) return;
        WentBack.Tells(this);
        DinosaurIsle.Pace = Pace.Settings;
        if (material != null) return;
        var shader = Shader.Find("Boat/Beast");
        shaderMissing = shader == null;
        if (shaderMissing) Debug.LogError("DINOSAURS: no Boat/Beast shader in this build: build the scene again (DinosaurPart)");
        else material = new Material(shader) { hideFlags = HideFlags.DontSave };
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Leave();
        foreach (var m in meshes)
            if (m != null) Destroy(m);
        System.Array.Clear(meshes, 0, meshes.Length);
    }

    void Leave()
    {
        drawing?.Wait();
        drawing = null;
        for (int k = 0; k < buffers.Length; k++)
        {
            buffers[k]?.Release();
            buffers[k] = null;
            counts[k] = 0;
        }
        laidBones?.Release();
        laidBones = null;
        if (laid != null) Destroy(laid);
        island = null;
        making = null;
        show = null;
        voices = null;
        hunt = null;
        heardTo = double.MinValue;
        mastered = false;
    }

    static long KeyOf(IslandPlan p) => ((long)Mathf.RoundToInt(p.centre.x) << 32) ^ (uint)Mathf.RoundToInt(p.centre.y);

    void Look(Vector3 eye)
    {
        if (Islands.Instance == null) return;
        if (island != null && island.owner == null) Leave();
        if (island != null) return;
        foreach (var raised in Islands.Instance.Raised)
        {
            if (raised.owner == null || raised.Of<IslandPlantsStep.Made>().wild is not DinosaurIsle isle || isle.pack == null) continue;
            if ((new Vector2(eye.x, eye.z) - raised.plan.centre).magnitude - raised.plan.radius > Within) continue;
            island = raised;
            making = LowWork.Run(() =>
            {
                foreach (var look in BeastLooks.All) BeastLooks.Shape(look);
                return new DinosaurShow(isle);
            });
            return;
        }
    }

    bool Ready()
    {
        if (show != null) return true;
        if (making == null) return false;
        if (GameClock.Scripted) making.Wait();
        if (!making.IsCompleted) return false;
        if (making.IsFaulted)
        {
            Debug.LogException(making.Exception);
            making = null;
            return false;
        }
        show = making.Result;
        voices = new DinosaurVoices(show);
        hunt = new PackHunt(show.Isle);
        laid = Made("Laid by the dinosaurs", show.signs.laid);
        laidBones = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 2, 64);
        laidBlock = new MaterialPropertyBlock();
        Debug.Log(Said());
        return true;
    }

    static Mesh Made(string name, BeastMesh from)
    {
        var m = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        m.SetVertices(from.verts);
        m.SetNormals(from.normals);
        m.SetColors(from.colours);
        m.SetUVs(0, from.marks);
        m.SetUVs(1, from.bones);
        m.SetUVs(2, from.weights);
        m.SetTriangles(from.tris, 0, false);
        m.bounds = new Bounds(Vector3.zero, Vector3.one * 2000f);
        m.UploadMeshData(true);
        return m;
    }

    string Said()
    {
        var isle = show.Isle;
        var text = new System.Text.StringBuilder("DINOSAURS: herds of");
        for (int h = 0; h < isle.herds.Herds; h++) text.Append(' ').Append(isle.herds.Count(h));
        return text.Append(", lair ").Append(isle.pack.lair).Append(", camp ").Append(show.signs.camp).ToString();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Dinosaurs.LateUpdate");
        if (!DinosaurSwitch.On || shaderMissing || material == null) return;
        var cam = Camera.main;
        if (cam == null) return;
        if (theSky.Here) DinosaurIsle.HourShift = theSky.NightShift;
        var eye = cam.transform.position;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            Look(eye);
        }
        if (!Ready()) return;
        double world = GameClock.World;
        float storm = theSky.Here ? theSky.StormAt(island.plan.centre) : 0f;
        if (drawing == null || drawing.IsCompleted)
        {
            if (drawing != null) Taken();
            if (wentBack) watch.Forget();
            wentBack = false;
            show.Isle.range.hourShift = DinosaurIsle.HourShift;
            Crew(world);
            Hunt(world, storm);
            Hear(world, storm, eye);
            Tread(world);
            Ask(cam, eye, world, storm);
            if (GameClock.Scripted)
            {
                drawing.Wait();
                Taken();
            }
        }
        Draw();
        Jolt(cam, world);
    }

    void Crew(double world)
    {
        mates.Clear();
        alarm = null;
        float loudest = 0f;
        bool any = false;
        foreach (var mate in Crews.Shared)
        {
            if (!Crews.Alive(mate) || !mate.IsSpawned) continue;
            any = true;
            Mate(mate.Who, mate.Feet, mate.Deck != null, HoldsATorch != null && HoldsATorch(mate), ref loudest);
        }
        if (!any && Crews.Here is { } here) Mate(0, here.transform.position, here.Aboard, TorchHere != null && TorchHere(), ref loudest);
    }

    void Mate(int who, Vector3 feet, bool aboard, bool torch, ref float loudest)
    {
        var at = new Vector2(feet.x, feet.z) - island.plan.centre;
        if (at.magnitude > island.plan.radius + PackHunt.NearIsland) return;
        mates.Add(new PackHunt.Mate { who = who, near = new SailorNear { at = at, depth = Mathf.Max(0f, -show.Isle.height(at)), aboard = aboard, torch = torch } });
        float step = Mathf.Max(GameClock.Step, 1e-3f);
        var was = moved.TryGetValue(who, out var kept) ? kept : (feet, 0f);
        float runs = Mathf.Clamp01(((feet - was.Item1).magnitude / step - RunNoise) / 1.5f), noise = Mathf.MoveTowards(was.Item2, runs, step * (runs > was.Item2 ? 1.6f : 0.25f));
        moved[who] = (feet, noise);
        if (noise <= loudest || aboard) return;
        loudest = noise;
        alarm = new Vector3(at.x, noise, at.y);
    }

    void Hunt(double world, float storm)
    {
        using var cost = Cost.Of(Hunting);
        bool master = mates.Count > 0 && PackHunt.Master(mates) == Shared.Me;
        if (master && !mastered) hunt.GoOn(watch.Last, world);
        mastered = master;
        tell.Clear();
        if (master) hunt.Go(world, storm, mates, tell);
        foreach (var t in tell)
        {
            if (Shared.Joined) Tells?.Invoke(KeyOf(island.plan), t.Write());
            Told(t);
        }
        var prey = watch.Last.prey;
        watch.prey = null;
        foreach (var m in mates)
            if (m.who == prey) watch.prey = new Vector3(m.near.at.x, show.Isle.height(m.near.at) + 1.4f, m.near.at.y);
    }

    void Told(PackTold t)
    {
        if (t.clock <= watch.Last.clock) return;
        watch.Told(t);
        heardTold.Add(t);
        if (t.knocks < 0 || t.prey != Shared.Me) return;
        var s = show.Isle.range.settings;
        float turn = t.Turn(t.knocks);
        Knocked?.Invoke(new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn)) * s.knockPush, s.knockDownSeconds);
    }

    public static void Heard(long key, byte[] message)
    {
        if (Instance == null || Instance.show == null || KeyOf(Instance.island.plan) != key || !PackTold.Read(message, out var told)) return;
        Instance.Told(told);
    }

    void Hear(double world, float storm, Vector3 eye)
    {
        heard.Clear();
        var centre = island.Centre;
        if (heardTo > world - 0.5 && heardTo < world) voices.Between(heardTo, world, new Vector2(eye.x - centre.x, eye.z - centre.z), storm, heard);
        heardTo = world;
        foreach (var t in heardTold) voices.Told(t, heard);
        heardTold.Clear();
        foreach (var h in heard) Sounds.Once(h.name, h.at + centre, h.loud, h.pitch, h.near, h.far, late: h.late);
    }

    void Tread(double world)
    {
        if (Crews.Here is not { } here || here.Aboard) return;
        var at = new Vector2(here.transform.position.x, here.transform.position.z) - island.plan.centre;
        bool under = show.Isle.herds.Treads(at, world);
        if (under && !trodden) Knocked?.Invoke(Vector3.zero, show.Isle.range.settings.knockDownSeconds);
        trodden = under;
    }

    void Ask(Camera cam, Vector3 eye, double world, float storm)
    {
        using var cost = Cost.Of(Asking);
        var from = eye - island.Centre;
        var looks = cam.transform.forward;
        float tall = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad), wide = tall * cam.aspect, cos = 1f / Mathf.Sqrt(1f + tall * tall + wide * wide) - 0.04f;
        var noise = alarm;
        drawing = LowWork.Run(() => show.Frame(world, storm, from, looks, cos, watch, noise));
    }

    void Taken()
    {
        using var cost = Cost.Of(Putting);
        if (drawing.IsFaulted) Debug.LogException(drawing.Exception);
        else seen = drawing.Result;
        drawing = null;
        for (int k = 0; k < counts.Length; k++)
        {
            var d = show.drawn[k];
            counts[k] = d.count;
            if (d.count == 0) continue;
            int rows = BeastLooks.Rows((BeastLook)k), all = d.count * rows;
            if (buffers[k] == null || buffers[k].count < all)
            {
                buffers[k]?.Release();
                buffers[k] = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(all), 64);
            }
            buffers[k].SetData(d.rows, 0, 0, all);
            blocks[k] ??= new MaterialPropertyBlock();
            blocks[k].SetBuffer(BonesId, buffers[k]);
            blocks[k].SetFloat(BonesEachId, rows);
            if (meshes[k] == null) meshes[k] = Made(((BeastLook)k).ToString(), BeastLooks.Shape((BeastLook)k));
        }
        laidRows[0] = new Matrix4x4 { m00 = 1f, m01 = 1f, m02 = 1f, m03 = seen.shake };
        laidBones.SetData(laidRows);
        laidBlock.SetBuffer(BonesId, laidBones);
        laidBlock.SetFloat(BonesEachId, 2f);
    }

    void Draw()
    {
        var bounds = new Bounds(island.Centre, Vector3.one * (island.plan.half * 2f + 200f));
        material.SetVector("_Island", island.Centre);
        for (int k = 0; k < counts.Length; k++)
        {
            if (counts[k] == 0 || meshes[k] == null) continue;
            var rp = new RenderParams(material) { matProps = blocks[k], worldBounds = bounds, receiveShadows = true, shadowCastingMode = BeastLooks.Shades((BeastLook)k) ? ShadowCastingMode.On : ShadowCastingMode.Off };
            DrawsTold.Tell("dinosaurs", rp, meshes[k], 0, counts[k]);
            Graphics.RenderMeshPrimitives(rp, meshes[k], 0, counts[k]);
        }
        Graphics.RenderMeshPrimitives(new RenderParams(material) { matProps = laidBlock, worldBounds = bounds, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }, laid, 0, 1);
    }

    void Jolt(Camera cam, double world)
    {
        if (seen.shake < 0.02f || Crews.Here is not { } here || here.Aboard || here.InAir) return;
        float beat = Mathf.Sin((float)(world * 34.0 % (System.Math.PI * 2.0))) * seen.shake;
        cam.transform.position += Vector3.up * (beat * JoltMetres);
        cam.transform.rotation *= Quaternion.Euler(beat * JoltDegrees, 0f, 0f);
    }

    public string Report() => show == null ? "no dinosaurs near" : $"{Said()}; {seen.bodies} in sight, {seen.triangles} triangles in {seen.draws} draws, shake {seen.shake:0.00}, the pack {watch.Doing}, {(mastered ? "run here" : "told")}";
}
