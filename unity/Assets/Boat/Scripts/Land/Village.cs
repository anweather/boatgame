using System.Collections.Generic;
using UnityEngine;

// The home village (D6; GLOSSARY: village), as it looks: grass huts in a ring round a clearing of
// trodden earth (since C149 drawn into the island's own ground, IslandPlan.VillageGround, where the village's plan gives one; else a disc) on the home island's shore by the gap, an open shelter, logs to sit on round a fire,
// and a dock out into the lagoon to bring a boat to. Where it stands is the island plan's
// (IslandPlan.village: the ground is levelled for it and no palms grow on it), so it is the same every
// time (D2). The fire and the two torches at the dock's head are lit from dusk to dawn, by the shared
// hour: a light to steer home by at night, and their light lies on the water (Sea.shader, _FireAt).
// The torches are loose things (B83: Torches), the dock's two and four spares on a rack by the fire.
// By day the fire is banked; day and night its smoke stands over the village and leans with the wind:
// the sign of home from out at sea; by day a soft shadowless fill stands in each long house, the light through its door and plaited walls (C149). No one lives in it yet. The hill path leaves it for the shrine at the
// island's top (B81: HillPath, Shrine). Laid, its parts are merged by look into whole, plain and block levels by distance
// (F50: VillageStandIns, VillageLevels), the block laid by the same calls; its glow and smoke are drawn as they were.
public partial class Village : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Material thatch, wall, wood, bark, stone, earth;
    public Shader flame, smoke, coals;
    public int seed = 1;
    [Tooltip("The dock's deck above the sea's level, and its width (m).")]
    public float deck = 1f, dockWidth = 2.4f;
    public const float HeadDepth = 2.6f;
    [Tooltip("How far off the fire's glow is seen at night (m). The smoke by day carries about as far.")]
    public float seenFrom = 2700f;

    public static Village Instance { get; private set; }
    public static Material FlameLook => Instance != null ? Instance.flameMaterial : null;
    public static bool FireLit => Instance != null && Instance.Lit;

    public static System.Func<bool, float> FireBurns;
    public static System.Func<Vector3, bool> HearthBurns;
    public static System.Func<Transform, int, System.Func<Material, VillageLevels.Shape>, Transform> HomesDrawn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ForgetHomesDrawn()
    {
        HomesDrawn = null;
        FireHeld.Forget();
        FireBurns = null;
        HearthBurns = null;
    }

    public static float Lid { get; private set; }
    public static bool InFog { get; private set; }

    public static void Weathers(float lid, bool fog) => (Lid, InFog) = (lid, fog);

    public const float OilyPuffs = 1.7f, LidPuffs = 0.55f, LidGlow = 0.12f, LidHush = 0.3f;
    static readonly Color OilySmoke = new(0.36f, 0.33f, 0.3f, 1f), UsualSmoke = new(0.8f, 0.79f, 0.77f, 1f);
    bool smokesOily;
    float puffsShown = SmokePuffs;

    public Vector3 Fire { get; private set; }
    public Vector3 DockHead { get; private set; }
    public bool Lit { get; private set; }
    public Vector3 Hearth => Fire + Vector3.up * 0.35f;
    public Material FlameMaterial => flameMaterial;
    public Vector3 GlowPlace => glow != null ? glow.position : Fire;

    readonly List<(Light light, ParticleSystem flames, float size)> fires = new();
    public int Hearths => fires.Count;
    public int FireCount => fires.Count + Torch.All.Count;
    public (Vector3 at, float size) FireAt(int i) => i < fires.Count ? (fires[i].flames.transform.position, fires[i].size) : (Torch.All[i - fires.Count].Head, Torches.Size * Torch.All[i - fires.Count].Flame);
    Material flameMaterial, smokeMaterial, glowMaterial;
    ParticleSystem smokes;
    Transform glow;
    Mesh glowMesh, torchGlowMesh;
    MaterialPropertyBlock glowTint;
    public const float GlowHigh = VillageLights.GlowHigh, ClearGlowHigh = VillageLights.ClearGlowHigh, TorchGlow = 0.5f, TorchGlowWide = 0.6f;
    static readonly int TintId = Shader.PropertyToID("_Tint");
    readonly Color[] glowColors = new Color[4];
    readonly Vector4[] fireAt = new Vector4[4];
    readonly Torch[] lighting = new Torch[4];
    static readonly int FireAtId = Shader.PropertyToID("_FireAt"), FireColorId = Shader.PropertyToID("_FireColor");
    GameObject shrine;

    void OnEnable()
    {
        Instance = this;
        FireLooks.Flame = flame;
        FireLooks.Smoke = smoke;
    }

    void OnDestroy()
    {
        if (shrine != null) Destroy(shrine);
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Torches.Forget();
        Poles.Forget();
        Moulds.Forget();
        Shader.SetGlobalVectorArray(FireAtId, new Vector4[4]);
    }

    public const float BuiltWithin = 4600f;

    void Start()
    {
        if (StartPlace.Away) StartCoroutine(BuiltOnComing());
        else Built();
    }

    System.Collections.IEnumerator BuiltOnComing()
    {
        while (StartPlace.Eye != null || Camera.main == null || (IslandPlan.Home(seed).village - World.Of(new Vector2(Camera.main.transform.position.x, Camera.main.transform.position.z))).magnitude > BuiltWithin) yield return GameClock.WaitReal(1f);
        Built();
    }

    void Built()
    {
        var plan = IslandPlan.Home(seed);
        if (plan.villageRound <= 0f) return;
        var kit = BuildingKit.Instance;
        if (kit != null)
        {
            thatch = kit.For(KitLook.Thatch);
            wall = kit.For(KitLook.Mat);
            wood = kit.For(KitLook.FreshPlank);
            bark = kit.For(KitLook.Log);
            stone = kit.For(KitLook.Stone);
        }
        flameMaterial = new Material(flame) { hideFlags = HideFlags.DontSave };
        flameMaterial.SetFloat("_Cover", FlameCover);
        flameMaterial.renderQueue = FlamesQueue;
        glowMaterial = new Material(flame) { hideFlags = HideFlags.DontSave };
        glowMaterial.SetFloat("_FogThrough", 1f);
        glowMaterial.SetFloat("_Round", 1f);
        var c = plan.village;
        float y = plan.villageLevel;
        var middle = new Vector3(c.x, y, c.y);
        var toSea = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y);
        float facing = Mathf.Atan2(toSea.x, toSea.z) * Mathf.Rad2Deg;

        if (plan.VillageGround == null)
        {
            var ground = Round("Clearing", earth, middle + Vector3.up * 0.02f, 16f, 0.04f, Quaternion.identity, false);
            Block(earth)?.Disc(middle + Vector3.up * 0.02f, 8f, 0.04f, VillageLevels.WideSides);
            ground.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        var laid = HutPlan.All(seed, middle, facing);
        for (int i = 0; i < laid.Count; i++) Hut(laid[i], i);
        homesDrawn = HomesDrawn?.Invoke(transform, seed, Farther);
        HomeFires();
        var back = middle - toSea * 6.5f;
        if (VillageHomes.Laid is not { CoversTheLoom: true }) Shelter(back, facing);
        Bench(middle + new Vector3(toSea.z, 0f, -toSea.x) * VillageLayout.BenchOut, facing + 90f);

        Fire = middle;
        BuildingKit.Footing(transform, middle + Vector3.up * 0.1f, 0.8f, 9, seed * 11 + 3, size: 1.2f);
        var fuel = new List<Transform>();
        for (int i = 0; i < 3; i++)
        {
            VillageLights.FireLog(middle, i, out var from, out var to);
            fuel.Add(BuildingKit.Beam(transform, from, to, 0.13f, name: "Fire log"));
        }
        for (int i = 0; i < FireSticks; i++)
        {
            VillageLights.FireStick(seed, FireSticks, middle, i, out var from, out var to);
            fuel.Add(BuildingKit.Beam(transform, from, to, 0.075f, name: "Fire stick"));
        }
        Burns(middle, fuel);
        for (int i = 0; i < VillageLayout.Logs; i++)
        {
            float a = VillageLayout.LogAngle(facing, i);
            var at = middle + Quaternion.Euler(0f, a, 0f) * Vector3.forward * VillageLayout.LogOut + Vector3.up * VillageLayout.LogUp;
            var across = Quaternion.Euler(0f, VillageLayout.LogLies(facing, i), 0f) * Vector3.forward * VillageLayout.LogHalf;
            var seat = BuildingKit.Beam(transform, at - across, at + across, VillageLayout.LogThick, name: "Seat");
            seat.gameObject.AddComponent<CapsuleCollider>();
        }
        LayPost("Game post", VillageLayout.PostAt(middle, facing, false), facing, false);
        LayPost("Race stake", VillageLayout.PostAt(middle, facing, true), facing, true);
        AddFire(middle + Vector3.up * 0.35f, 1f);
        if (smoke != null) AddSmoke(middle + Vector3.up * SmokeFromTips, plan.VillageGround?.crown ?? default);
        glowMesh = new Mesh { name = "Glow", hideFlags = HideFlags.DontSave };
        glowMesh.SetVertices(new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f) });
        glowMesh.SetUVs(0, new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) });
        glowMesh.SetTriangles(new[] { 0, 2, 1, 1, 2, 3 }, 0);
        glowMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100f);
        torchGlowMesh = Instantiate(glowMesh);
        torchGlowMesh.hideFlags = HideFlags.DontSave;
        torchGlowMesh.SetColors(new[] { Color.white, Color.white, Color.white, Color.white });
        glow = Shape("Glow", glowMesh, glowMaterial, middle + Vector3.up * GlowHigh, Vector3.one, Quaternion.identity);
        glow.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Spares(middle, toSea, facing);
        Dock(plan, toSea, facing);
        var houses = new List<(Vector2 at, float reach)>();
        foreach (var r in rooms) houses.Add((new Vector2(r.floor.x, r.floor.z), r.Reach + HutPlan.Overhang));
        var dockEnd = new Vector3(plan.dockFrom.x, 0f, plan.dockFrom.y);
        var laidByTheDock = new List<(Vector2 at, float reach)>(houses)
        {
            (Flat(ShelfAt(plan, toSea)), Moulds.ShelfLength * 0.5f),
            (Flat(MastAt(plan, toSea)), 0.5f),
            (Flat(RackAt(plan, toSea)), FlaxRack.Long * 0.5f),
        };
        if (CanoeBuild.Yard(plan, out var yard, out _, out _)) laidByTheDock.Add((Flat(yard), Haul.TimberLength * 0.5f));
        var paths = plan.WornPaths();
        if (VillageHomes.Laid is not { InPlaceOfTheOld: true }) Smokehouse = SmokehousePlan.Find(huts, dockEnd, facing, p => plan.Height(p), laidByTheDock, SmokehousePlan.ByTheDock, SmokehousePlan.OffTheWalk, paths) ?? SmokehousePlan.Find(huts, middle, facing, p => plan.Height(p), laidByTheDock, null, 0f, paths) ?? SmokehousePlan.Find(huts, middle, facing, p => plan.Height(p), houses);
        if (Smokehouse is { } smokehouse) BuildSmokehouse(smokehouse);
        VillagePatches.Make(transform, huts, transform.Find("Dock"), dockWidth, plan.dockLength, OwnRaftPlan.HeadHalfWidth * 2f, 2.6f, Smokehouse);
        if (!Merged) Unmerged();
        NewMast(plan, toSea);
        PlaceMould(plan, toSea);
        if (LooseThings.Instance != null) LooseThings.Instance.MakeTorches();
        if (LooseThings.Instance != null) LooseThings.Instance.MakeLidLamps();
        if (LooseThings.Instance != null) LooseThings.Instance.MakePoles();
        if (LooseThings.Instance != null) LooseThings.Instance.MakeMarks(plan, seed);
        if (LooseThings.Instance != null) LooseThings.Instance.MakeMoulds();
        if (LooseThings.Instance != null) LooseThings.Instance.MakeTimbers(seed);
        CanoeYard.Make(plan, bark);
        shrine = Shrine.Make(plan.path, seed);
        Switches(plan, middle, toSea);
        Loom.Make(back, Quaternion.Euler(0f, facing, 0f), smoke, seed);
        if (Merged)
        {
            foreach (var kv in farther) Block(kv.Key).Add(kv.Value);
            VillageStandIns.Make(this, new[] { glow }, new[] { storm, calm }, blocks, middle, homesDrawn, farther);
        }
        if (VillageHomes.Laid != null) Roomed();
    }

    void Shelter(Vector3 back, float facing)
    {
        var shelter = new GameObject("Shelter").transform;
        shelter.SetParent(transform, false);
        shelter.SetPositionAndRotation(back, Quaternion.Euler(0f, facing, 0f));
        for (int i = 0; i < 4; i++)
        {
            var foot = back + Quaternion.Euler(0f, facing, 0f) * new Vector3(i % 2 == 0 ? -2.2f : 2.2f, 0f, i < 2 ? -1.3f : 1.3f);
            var post = BuildingKit.Post(shelter, foot, foot + Vector3.up * 2.2f, 0.16f);
            var solid = post.gameObject.AddComponent<CapsuleCollider>();
            solid.height = 2f;
            Block(BuildingKit.Of(KitLook.Log))?.Round(foot, foot + Vector3.up * 2.2f, 0.08f, 4);
            BuildingKit.Lashing(shelter, foot + Vector3.up * 2.05f, Vector3.up, 0.16f);
        }
        BuildingKit.Pitch(shelter, back + Vector3.up * 2.1f, new Vector3(3.6f, 1.5f, 2.5f), Quaternion.Euler(0f, facing + 45f, 0f), false);
    }

    readonly Dictionary<Material, VillageLevels.Shape> blocks = new();
    readonly Dictionary<Material, VillageLevels.Shape> farther = new();
    Transform homesDrawn;

    VillageLevels.Shape Farther(Material look)
    {
        if (look == null || !Merged) return null;
        if (!farther.TryGetValue(look, out var s)) farther[look] = s = new VillageLevels.Shape();
        return s;
    }

    VillageLevels.Shape Block(Material look)
    {
        if (look == null || !Merged) return null;
        if (!blocks.TryGetValue(look, out var s)) blocks[look] = s = new VillageLevels.Shape();
        return s;
    }

    public void Without(IReadOnlyList<Transform> gone, Transform instead)
    {
        foreach (var t in gone)
            if (t != null) t.gameObject.SetActive(false);
        MergedAgain(instead);
    }

    public void MergedAgain(Transform instead)
    {
        if (GetComponent<VillageStandIns>() is { } merged) merged.Again(new[] { glow, instead }, new[] { storm, calm }, Fire);
    }

    static bool Merged => !VillageLevels.Off && BuildingKit.Instance != null;

    void Unmerged()
    {
        var group = gameObject.AddComponent<LODGroup>();
        var near = new List<Renderer>();
        foreach (var r in GetComponentsInChildren<Renderer>())
            if (!(r is ParticleSystemRenderer) && (glow == null || r.transform != glow)) near.Add(r);
        group.SetLODs(new[] { new LOD(VillageLevels.UnmergedLeast, near.ToArray()) });
        group.RecalculateBounds();
    }

    void Update()
    {
        using var cost = Cost.Of("Village.Update");
        if (fires.Count == 0) return;
        foreach (var (ps, at) in allSmokes) Carry(ps, at);
        float hour = theSky.Here ? theSky.Hour : 12f;
        bool lit = VillageLights.Lit(hour) || InFog;
        float burns = FireBurns?.Invoke(lit) ?? 1f;
        if (FireBurns != null) lit = burns > 0.02f;
        Smoking();
        Lit = lit;
        float t = (float)(GameClock.Now % 1000.0);
        var cam = Camera.main;
        for (int i = 0; i < fires.Count; i++)
        {
            var (light, flames, size) = fires[i];
            bool open = lit && (i > 0 || Lid < 0.5f);
            if (open != flames.isEmitting)
            {
                if (open) flames.Play();
                else flames.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            light.enabled = lit;
            if (i == 0 && wood0 != null)
            {
                wood0.SetFloat(BurningId, lit ? 1f : 0f);
                bed.SetFloat(BurningId, lit ? 1f : 0.15f);
            }
            float flicker = Flicker(t, i) * (i == 0 ? Mathf.Lerp(1f, LidGlow, Lid) : 1f);
            if (FireBurns != null)
            {
                size *= burns;
                flames.transform.localScale = Vector3.one * Mathf.Lerp(0.45f, 1f, burns);
            }
            light.intensity = size * bonfire.bright * flicker;
            var p = flames.transform.position;
            if (i < fireAt.Length) fireAt[i] = new Vector4(p.x, p.y, p.z, lit ? size * flicker : 0f);
            if (i == 0 && !FireHeld.Elsewhere)
            {
                if (lit)
                {
                    FireLights.Hold(FireLights.VillageFire, light.transform.position, bonfire.reach * Mathf.Sqrt(size), light.color, size * bonfire.bright * Mathf.Lerp(1f, LidGlow, Lid), bonfire.wide);
                    FireLights.ShadowFrom(FireLights.VillageFire, light);
                }
                else FireLights.Drop(FireLights.VillageFire);
            }
        }
        bool flares = lit && Lid < 0.5f;
        if (licks != null && flares != licks.isEmitting)
        {
            if (flares) licks.Play();
            else licks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        if (sparks != null && flares != sparks.isEmitting)
        {
            if (flares) sparks.Play();
            else sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        EmberBook.Here.Begin(this, GameClock.Now);
        for (int i = 0; i < hearths.Count; i++)
        {
            var (light, flames, size) = hearths[i];
            bool kept = HearthBurns == null || HearthBurns(flames.transform.position), burning = (VillageLights.Lit(hour) || InFog) && kept;
            if (size >= HearthSize) EmberBook.Here.Say(this, flames.transform.position, kept ? VillageLights.Embers(hour, burning) : VillageLights.WashedOut);
            if (burning != flames.isEmitting)
            {
                if (burning) flames.Play();
                else flames.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            light.enabled = burning;
            float flicker = Flicker(t, i + 11) * (burning && size >= HearthSize ? SoftGlow(flames.transform.position, SoftHearth, i + 31, GameClock.Now) : 1f);
            light.intensity = (size >= HearthSize ? HearthBright : LampBright) * flicker;
        }
        float day = VillageLights.Day(hour);
        var eye = cam != null ? cam.transform.position : Fire;
        for (int i = 0; i < daylit.Count; i++)
        {
            daylit[i].enabled = day > 0.01f && rooms[i].Inside(eye);
            daylit[i].intensity = DaylightBright * day;
        }
        LightRooms(eye);
        if (HearthFlames.On) SoftFires(cam);
        Nearest(cam != null ? cam.transform.position : Fire, hour);
        Shader.SetGlobalVectorArray(FireAtId, fireAt);
        var sky = theSky.InScene;
        if (glow != null && cam != null)
        {
            float far = (cam.transform.position - Fire).magnitude;
            float clear = VillageLights.ClearGlow(lit, VillageLights.SeenFrom(seenFrom, DarkNights.Switched), far);
            float fogged = 0f, wide = 0f, held = 0f;
            if (sky != null)
            {
                clear *= sky.ShapeThrough(far);
                if (DarkNights.Switched) clear *= LightsOverSea.Seen(cam.transform.position, Fire + Vector3.up * ClearGlowHigh);
                fogged = lit ? sky.GlowThrough(far, out wide) : 0f;
                held = sky.AirHere.HoldsGlow;
            }
            float shows = Mathf.Max(clear, fogged);
            glow.gameObject.SetActive(shows > 0.001f);
            if (shows > 0.001f)
            {
                VillageLights.Glow(clear, fogged, wide, held, far, out float glowUp, out float glowSize);
                glow.SetPositionAndRotation(Fire + Vector3.up * glowUp, cam.transform.rotation);
                glow.localScale = Vector3.one * VillageLights.Wide(glowSize, far, DarkNights.Switched);
                var c = VillageLights.GlowColor(shows, t);
                for (int i = 0; i < 4; i++) glowColors[i] = c;
                glowMesh.SetColors(glowColors);
            }
        }
        if (cam != null && sky != null) TorchGlows(cam.transform, sky);
        Shader.SetGlobalColor(FireColorId, new Color(1f, 0.5f, 0.17f));
    }

    void Smoking()
    {
        if (smokes == null) return;
        float puffs = SmokePuffs * (Lid > 0.5f ? LidPuffs : InFog ? OilyPuffs : 1f);
        bool oily = InFog && Lid <= 0.5f;
        if (puffs != puffsShown)
        {
            puffsShown = puffs;
            var emission = smokes.emission;
            emission.rateOverTime = puffs;
        }
        if (oily == smokesOily) return;
        smokesOily = oily;
        var main = smokes.main;
        main.startColor = oily ? OilySmoke : UsualSmoke;
    }

    Transform Round(string name, Material m, Vector3 at, float thickness, float length, Quaternion turn, bool solid)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        if (!solid) BuildingKit.Drop(go.GetComponent<Collider>());
        go.transform.SetParent(transform, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = new Vector3(thickness, length * 0.5f, thickness);
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }

    static void Fend(Transform parent, string name, Vector3 at, Vector3 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        go.AddComponent<BoxCollider>().size = size;
    }

    Transform Shape(string name, Mesh mesh, Material m, Vector3 at, Vector3 size, Quaternion turn)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.localScale = size;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = m;
        return go.transform;
    }
}
