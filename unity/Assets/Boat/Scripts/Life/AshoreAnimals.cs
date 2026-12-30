using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The animals ashore in play (#246, -animals-ashore): the life of each planted island near the eye made on a worker once it stands (AshoreLife), then each frame stepped, posed and written as one mesh on a worker and drawn the frame it is done, one draw an island and its shadow. The main thread hands over the moment and where the crew is, puts the finished corners up and hears the few deeds a hand does.
public class AshoreAnimals : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public Material material;

    public const float Within = 520f, ForgetPast = 900f, NearestLand = 9000f, ComingLead = 150f, Settled = 0.25f;
    public const string Putting = "AshoreAnimals.Put", Asking = "AshoreAnimals.Ask";

    public static AshoreAnimals Instance { get; private set; }

    sealed class Isle
    {
        public long key;
        public RaisedIsland island;
        public Task<AshoreLife> making;
        public AshoreLife life;
        public readonly AshoreTrack crew = new();
        public AshoreBody written = new(), shown = new();
        public Task drawing;
        public Mesh mesh;
        public AshoreLife.Seen seen;
        public bool touches;
        public AshoreLife.Touched touched;
        public float storm, coming;
        public long comingAt = long.MinValue;
        public readonly List<AshoreTold> told = new();
        public readonly List<HeardThing> heard = new();
        public double heardTo = double.MaxValue;
    }

    readonly Dictionary<long, Isle> isles = new();
    readonly List<long> gone = new();
    readonly Dictionary<Loose, double> fish = new();
    readonly List<Loose> lost = new();
    readonly WeatherCells.Systems systems = new();
    float nextLook;
    bool shaderMissing;

    public static long KeyOf(IslandPlan p) => ((long)Mathf.RoundToInt(p.centre.x) << 32) ^ (uint)Mathf.RoundToInt(p.centre.y);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (AshoreSwitch.On && Instance == null) new GameObject("Animals ashore").AddComponent<AshoreAnimals>();
    }

    void OnEnable()
    {
        Instance = this;
        if (material != null || !AshoreSwitch.On) return;
        var shader = Shader.Find("Boat/Ashore");
        shaderMissing = shader == null;
        if (shaderMissing) Debug.LogError("ASHORE: no Boat/Ashore shader in this build: build the scene again (LifePart)");
        else material = new Material(shader) { hideFlags = HideFlags.DontSave };
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        foreach (var i in isles.Values) Release(i);
        isles.Clear();
    }

    static void Release(Isle i)
    {
        i.drawing?.Wait();
        if (i.mesh != null) Destroy(i.mesh);
    }

    static readonly Dictionary<int, float> talls = new();

    static float Tall(PlantedPiece p)
    {
        int key = (int)p.kind * 16 + p.shape;
        lock (talls)
        {
            if (!talls.TryGetValue(key, out float high))
            {
                high = CutLeaves.On ? PlantedCrowns.Tall(p.kind, p.shape) : 0f;
                if (high <= 0f)
                    foreach (var v in IslandPlantShapes.Make(p.kind, p.shape, IslandPlantShapes.Level.Far).verts) high = Mathf.Max(high, v.y);
                talls[key] = high;
            }
            return high * p.high;
        }
    }

    static AshoreLife Make(IslandPlan plan, int worldSeed, float[] heights, int n, float step, List<PlantedPiece> tall, List<Vector3> solid, IBrokenRock rock, float hourSeconds)
    {
        var ground = new AshoreGround(plan.planted, plan.made, heights, n, step, plan.half, plan.radius, tall, solid, rock);
        var others = new List<IslandPlan>();
        IslandPlan.Near(worldSeed, plan.centre, NearestLand, others);
        Vector2? land = null, bait = null;
        float nearest = float.MaxValue, closest = float.MaxValue;
        foreach (var o in others)
        {
            var to = World.Offset(plan.centre, o.centre);
            if (to.magnitude < 1f || to.magnitude >= nearest) continue;
            nearest = to.magnitude;
            land = to;
        }
        foreach (var s in Shoal.Of(plan))
        {
            if (s.kind != FishKind.Bait) continue;
            var at = new Vector2(s.home.x, s.home.z) - plan.centre;
            if ((at - ground.landing).magnitude >= closest) continue;
            closest = (at - ground.landing).magnitude;
            bait = at;
        }
        return new AshoreLife(ground, hourSeconds, Tall, land, bait, SeaLionSwitch.On);
    }

    void Look(Vector3 eye)
    {
        gone.Clear();
        foreach (long key in isles.Keys) gone.Add(key);
        if (Islands.Instance != null)
            foreach (var island in Islands.Instance.Raised)
            {
                var plan = island.plan;
                var g = island.Of<IslandPlantsStep.Made>();
                if (island.owner == null || plan.planted == null || plan.made == null || g.tall == null || island.heights == null) continue;
                float away = (new Vector2(eye.x, eye.z) - plan.centre).magnitude - plan.radius;
                long key = KeyOf(plan);
                if (away > ForgetPast) continue;
                gone.Remove(key);
                if (away > Within || isles.ContainsKey(key)) continue;
                var made = new Isle { key = key, island = island };
                int seed = WorldSeed, n = island.n;
                float step = island.step, hour = Pace.HourSeconds;
                var heights = island.heights;
                var rock = island.Of<BrokenCliffsStep.Made>().rock;
                made.making = LowWork.Run(() => Make(plan, seed, heights, n, step, g.tall, g.solid, rock, hour));
                isles[key] = made;
            }
        foreach (long key in gone)
        {
            Release(isles[key]);
            isles.Remove(key);
        }
    }

    void Update()
    {
        using var cost = Cost.Of("AshoreAnimals.Update");
        if (!AshoreSwitch.On || shaderMissing || material == null) return;
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            Look(eye);
        }
        if (isles.Count == 0) return;
        double clock = GameClock.World;
        Lying(clock);
        foreach (var isle in isles.Values)
        {
            if (isle.life == null)
            {
                if (GameClock.Scripted) isle.making.Wait();
                if (!isle.making.IsCompleted) continue;
                if (isle.making.IsFaulted)
                {
                    Debug.LogException(isle.making.Exception);
                    isle.making = Task.FromResult<AshoreLife>(null);
                    continue;
                }
                isle.life = isle.making.Result;
                if (isle.life == null) continue;
                Debug.Log(Said(isle));
            }
            if (isle.drawing == null || isle.drawing.IsCompleted)
            {
                if (isle.drawing != null) Taken(isle);
                Ask(isle, cam, eye, clock);
                if (GameClock.Scripted)
                {
                    isle.drawing.Wait();
                    Taken(isle);
                }
            }
            Draw(isle);
        }
    }

    static string Said(Isle isle)
    {
        var text = new System.Text.StringBuilder("ASHORE ").Append(isle.life.ground.biome).Append(':');
        foreach (var h in isle.life.herds) text.Append(' ').Append(h.count).Append(' ').Append(h.kind);
        return text.ToString();
    }

    void Taken(Isle isle)
    {
        using var cost = Cost.Of(Putting);
        if (isle.drawing.IsFaulted) Debug.LogException(isle.drawing.Exception);
        isle.drawing = null;
        if (Camera.main is { } ears) HeardHere.Play(isle.heard, isle.island.Centre, ears.transform.position);
        (isle.written, isle.shown) = (isle.shown, isle.written);
        var b = isle.shown;
        if (isle.mesh == null)
        {
            isle.mesh = new Mesh { name = "Animals ashore", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
            isle.mesh.MarkDynamic();
        }
        isle.mesh.Clear();
        if (b.indices == 0) return;
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds;
        isle.mesh.SetVertices(b.verts, 0, b.corners, quick);
        isle.mesh.SetNormals(b.normals, 0, b.corners, quick);
        isle.mesh.SetColors(b.colours, 0, b.corners, quick);
        isle.mesh.SetTriangles(b.tris, 0, b.indices, 0, false);
        isle.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (isle.island.plan.half * 2f + 1200f));
    }

    void Draw(Isle isle)
    {
        if (isle.mesh == null || isle.shown.indices == 0) return;
        var centre = isle.island.Centre;
        var rp = new RenderParams(material) { shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, worldBounds = new Bounds(centre, isle.mesh.bounds.size) };
        DrawsTold.Tell("animals ashore", rp, isle.mesh, 0, 1);
        Graphics.RenderMesh(rp, isle.mesh, 0, Matrix4x4.Translate(centre));
    }

    void Lying(double clock)
    {
        var things = LooseThings.Instance;
        lost.Clear();
        foreach (var f in fish.Keys)
            if (f == null || f.State != LooseState.Free) lost.Add(f);
        foreach (var f in lost) fish.Remove(f);
        if (things == null) return;
        foreach (var x in things.All)
            if (x != null && x.IsFish && x.State == LooseState.Free && !fish.ContainsKey(x) && (x.Body == null || x.Body.linearVelocity.magnitude < Settled)) fish[x] = clock;
    }

    AshoreFood[] FoodOn(Isle isle)
    {
        if (fish.Count == 0) return null;
        var on = new List<AshoreFood>();
        var centre = isle.island.plan.centre;
        foreach (var (f, since) in fish)
        {
            var at = new Vector2(f.transform.position.x, f.transform.position.z) - centre;
            if (at.magnitude < isle.life.ground.half && isle.life.ground.Height(at) > 0f) on.Add(new AshoreFood { at = at, since = since });
        }
        return on.Count > 0 ? on.ToArray() : null;
    }

    void Weather(Isle isle, double clock)
    {
        long turn = (long)System.Math.Floor(clock / 5.0);
        if (turn == isle.comingAt) return;
        isle.comingAt = turn;
        var place = World.Of(isle.island.plan.centre);
        isle.storm = theSky.Here ? theSky.StormAt(isle.island.plan.centre) : 0f;
        var ahead = WeatherAhead.At(WorldSeed, place, turn * 5.0 + ComingLead, Pace.Settings, theSky.Here ? theSky.HourShift : 0f, theSky.Here ? theSky.Latitude : 15f, systems);
        isle.coming = Mathf.Max(ahead.storm, isle.storm);
    }

    void Ask(Isle isle, Camera cam, Vector3 eye, double clock)
    {
        using var cost = Cost.Of(Asking);
        Weather(isle, clock);
        var centre = isle.island.plan.centre;
        long tick = AshoreTrack.TickOf(clock);
        bool ticks = tick != isle.crew.Newest;
        if (ticks) isle.crew.Begin(tick);
        System.Array.Clear(isle.life.hands, 0, AshoreTrack.MostCrew);
        bool any = false;
        foreach (var mate in Crews.Shared)
        {
            if (!Crews.Alive(mate) || !mate.IsSpawned) continue;
            any = true;
            Crew(isle, tick, ticks, mate.Who, mate.Feet, mate.Eyes, mate.LookYaw, centre);
        }
        if (!any && Crews.Here is { } here) Crew(isle, tick, ticks, 0, here.transform.position, eye, cam.transform.eulerAngles.y, centre);
        var life = isle.life;
        foreach (var told in isle.told) life.Told(told);
        isle.told.Clear();
        var wind = theSky.Here && theSky.InScene != null ? theSky.InScene.WindHere : Vector2.zero;
        var now = new AshoreNow { clock = clock, hour = theSky.Here ? SlowSun.Now.ClockHour(theSky.HourAt(clock, centre)) : 12f, hourSeconds = Pace.HourSeconds, held = Colony.hourStandsStill, storm = isle.storm, coming = isle.coming, wind = wind, food = FoodOn(isle) };
        life.LetGoOfTheGone(now, isle.crew);
        var from = eye - new Vector3(centre.x, 0f, centre.y);
        var looks = cam.transform.forward;
        float tall = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad), wide = tall * cam.aspect, cos = 1f / Mathf.Sqrt(1f + tall * tall + wide * wide) - 0.05f, reach = Crews.Here?.ArmsReach ?? 1f;
        var body = isle.written;
        var crew = isle.crew;
        double heardFrom = isle.heardTo;
        isle.heardTo = clock;
        isle.heard.Clear();
        isle.drawing = LowWork.Run(() =>
        {
            body.Clear();
            life.Step(now, crew);
            AshoreHeard.Hear(life, from, heardFrom, now, isle.heard);
            isle.seen = life.Draw(body, from, looks, cos, now, crew);
            isle.touches = life.Within(from, looks, reach, now, crew, out isle.touched);
        });
    }

    static float SeenAs(int who) => LidLamps.HeldBy(who, out var lamp) && SkyInScene.Handed.Here ? LampSeen.SeenFromAsFar(1f, lamp.Shows, Torches.Daylight(SkyInScene.Handed.Hour)) : 1f;

    static void Crew(Isle isle, long tick, bool ticks, int who, Vector3 feet, Vector3 eyes, float yaw, Vector2 centre)
    {
        var seen = SeenAs(who);
        who = AshoreTrack.Seat(who);
        if (ticks) isle.crew.Put(tick, who, new Vector2(feet.x, feet.z) - centre, seen);
        float turn = yaw * Mathf.Deg2Rad;
        var ahead = new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn));
        isle.life.hands[who] = eyes - new Vector3(centre.x, 0f, centre.y) + ahead * 0.5f + Vector3.down * 0.42f + new Vector3(ahead.z, 0f, -ahead.x) * 0.18f;
    }

    public bool Touching(out AshoreTold would, out Vector3 at)
    {
        would = default;
        at = default;
        foreach (var isle in isles.Values)
        {
            if (isle.life == null || isle.drawing != null && !isle.drawing.IsCompleted || !isle.touches) continue;
            var t = isle.touched;
            at = t.at + isle.island.Centre;
            would = new AshoreTold { island = isle.key, herd = t.herd, which = t.which, deed = t.deed, take = true, who = Shared.Me, clock = GameClock.World };
            return true;
        }
        return false;
    }

    public Vector2 From(long island, Vector3 scene) => isles.TryGetValue(island, out var isle) ? new Vector2(scene.x, scene.z) - isle.island.plan.centre : Vector2.zero;

    public static int WorldSeed => Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;

    public bool LionsOn(long island, out AshoreGround ground, out Vector2 centre)
    {
        ground = null;
        centre = default;
        if (!isles.TryGetValue(island, out var isle) || isle.life == null) return false;
        ground = isle.life.ground;
        centre = isle.island.plan.centre;
        return true;
    }

    public bool LionsNear(Vector3 at, out long island, out AshoreGround ground, out Vector2 centre)
    {
        island = 0L;
        foreach (var isle in isles.Values)
        {
            if (isle.life == null || (new Vector2(at.x, at.z) - isle.island.plan.centre).magnitude > isle.life.ground.half || !isle.life.herds.Exists(h => h is SeaLionRocks)) continue;
            island = isle.key;
            return LionsOn(island, out ground, out centre);
        }
        ground = null;
        centre = default;
        return false;
    }

    public bool Near(long island) => isles.ContainsKey(island);

    public static void Heard(AshoreTold told)
    {
        if (Instance != null && Instance.isles.TryGetValue(told.island, out var isle)) isle.told.Add(told);
    }

    public string Report()
    {
        var text = new System.Text.StringBuilder();
        foreach (var isle in isles.Values)
            if (isle.life != null) text.Append(Said(isle)).Append($", {isle.seen.bodies} in sight, {isle.seen.triangles} triangles; ");
        return text.Length > 0 ? text.ToString() : "no animals ashore near";
    }
}
