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
public class Village : MonoBehaviour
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
    public static System.Func<Transform, int, System.Func<Material, VillageLevels.Shape>, Transform> HomesDrawn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ForgetHomesDrawn() => HomesDrawn = null;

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
    public const float GlowHigh = 4f, ClearGlowHigh = 1f, ClearGlowLeast = 1.2f, ClearGlowWide = 0.0025f, GlowLowInFog = 1.2f, GlowRisesInFog = 0.3f, TorchGlow = 0.5f, TorchGlowWide = 0.6f;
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

    void Start()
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
        Bench(middle + new Vector3(toSea.z, 0f, -toSea.x) * VillageLayout.BenchOut, facing + 90f);

        Fire = middle;
        BuildingKit.Footing(transform, middle + Vector3.up * 0.1f, 0.8f, 9, seed * 11 + 3, size: 1.2f);
        var fuel = new List<Transform>();
        for (int i = 0; i < 3; i++)
        {
            var along = Quaternion.Euler(0f, i * 60f, 72f) * Vector3.up * 0.55f;
            fuel.Add(BuildingKit.Beam(transform, middle + Vector3.up * 0.22f - along, middle + Vector3.up * 0.22f + along, 0.13f, name: "Fire log"));
        }
        for (int i = 0; i < FireSticks; i++)
        {
            var round = Quaternion.Euler(0f, i * 360f / FireSticks + 25f * Hash(40 + i), 0f) * Vector3.forward;
            fuel.Add(BuildingKit.Beam(transform, middle + round * (0.5f + 0.08f * Hash(50 + i)) + Vector3.up * 0.04f, middle + round * 0.07f + Vector3.up * (0.95f + 0.2f * Hash(60 + i)), 0.075f, name: "Fire stick"));
        }
        if (FireOption.Big) Burns(middle, fuel);
        for (int i = 0; i < VillageLayout.Logs; i++)
        {
            float a = VillageLayout.LogAngle(facing, i);
            var at = middle + Quaternion.Euler(0f, a, 0f) * Vector3.forward * VillageLayout.LogOut + Vector3.up * VillageLayout.LogUp;
            var across = Quaternion.Euler(0f, a, 0f) * Vector3.forward * VillageLayout.LogHalf;
            var seat = BuildingKit.Beam(transform, at - across, at + across, VillageLayout.LogThick, name: "Seat");
            seat.gameObject.AddComponent<CapsuleCollider>();
        }
        LayPost("Game post", VillageLayout.PostAt(middle, facing, false), facing, false);
        LayPost("Race stake", VillageLayout.PostAt(middle, facing, true), facing, true);
        AddFire(middle + Vector3.up * 0.35f, 1f);
        if (smoke != null) AddSmoke(middle + Vector3.up * (FireOption.Big ? SmokeFromTips : 0.8f));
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
        Smokehouse = SmokehousePlan.Find(huts, dockEnd, facing, p => plan.Height(p), laidByTheDock, SmokehousePlan.ByTheDock, SmokehousePlan.OffTheWalk, paths) ?? SmokehousePlan.Find(huts, middle, facing, p => plan.Height(p), laidByTheDock, null, 0f, paths) ?? SmokehousePlan.Find(huts, middle, facing, p => plan.Height(p), houses);
        if (Smokehouse is { } smokehouse) BuildSmokehouse(smokehouse);
        VillagePatches.Make(transform, huts, transform.Find("Dock"), dockWidth, plan.dockLength, OwnRaftPlan.HeadHalfWidth * 2f, 2.6f, Smokehouse);
        if (!Merged) Unmerged();
        NewMast(plan, toSea);
        PlaceMould(plan, toSea);
        if (LooseThings.Instance != null) LooseThings.Instance.MakeTorches();
        if (LooseThings.Instance != null) LooseThings.Instance.MakePoles();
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

    void PlaceMould(IslandPlan plan, Vector3 toSea)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var at = ShelfAt(plan, toSea);
        var turn = Quaternion.LookRotation(-side, Vector3.up);
        float low = float.MaxValue;
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, 0f, 0f);
            low = Mathf.Min(low, plan.Height(new Vector2(foot.x, foot.z)));
        }
        at.y = Mathf.Max(low, 0.2f);
        Shelf(at, turn);
        Moulds.SetShelf(at, turn);
        for (int i = 0; i < Moulds.Places; i++)
        {
            int place = Moulds.ShelfPlaceOf(i);
            if (place >= 0) Moulds.SetPlace(i, Moulds.ShelfAt(place));
        }
    }

    void Shelf(Vector3 at, Quaternion turn)
    {
        var shelf = new GameObject("Mould shelf").transform;
        shelf.SetParent(transform, false);
        shelf.SetPositionAndRotation(at, turn);
        float top = Moulds.ShelfHigh;
        for (int end = -1; end <= 1; end += 2)
            for (int face = -1; face <= 1; face += 2)
            {
                var foot = at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, 0f, face * Moulds.ShelfDeep * 0.35f);
                BuildingKit.Post(shelf, foot + Vector3.down * 0.15f, foot + Vector3.up * (top - 0.03f), 0.07f);
                BuildingKit.Lashing(shelf, foot + Vector3.up * (top - 0.08f), Vector3.up, 0.07f);
            }
        for (int end = -1; end <= 1; end += 2)
            BuildingKit.Beam(shelf, at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, top - 0.06f, -Moulds.ShelfDeep * 0.5f), at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, top - 0.06f, Moulds.ShelfDeep * 0.5f), 0.06f, name: "Shelf bearer");
        BuildingKit.Plank(shelf, at + Vector3.up * top, turn, Moulds.ShelfLength, Moulds.ShelfDeep, 0.05f, DockDeck.StripOf(seed, 901));
        var solid = shelf.gameObject.AddComponent<BoxCollider>();
        solid.center = new Vector3(0f, top * 0.5f, 0f);
        solid.size = new Vector3(Moulds.ShelfLength, top, Moulds.ShelfDeep);
    }

    static Vector2 Flat(Vector3 at) => new(at.x, at.z);

    Vector3 ByTheDockEnd(IslandPlan plan, Vector3 toSea, float landward, float aside) => new Vector3(plan.dockFrom.x, 0f, plan.dockFrom.y) - toSea * landward + new Vector3(toSea.z, 0f, -toSea.x) * (dockWidth * 0.5f + aside);

    Vector3 MastAt(IslandPlan plan, Vector3 toSea) => ByTheDockEnd(plan, toSea, 1.5f, 1.3f);

    Vector3 RackAt(IslandPlan plan, Vector3 toSea) => ByTheDockEnd(plan, toSea, 3.5f, -2.6f - dockWidth);

    Vector3 ShelfAt(IslandPlan plan, Vector3 toSea) => ByTheDockEnd(plan, toSea, 2.4f, 3.2f);

    void NewMast(IslandPlan plan, Vector3 toSea)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var foot = MastAt(plan, toSea);
        foot.y = Mathf.Max(plan.Height(new Vector2(foot.x, foot.z)), 0.2f);
        VillageMast.Make(foot, -side);
        var rackAt = RackAt(plan, toSea);
        rackAt.y = Mathf.Max(plan.Height(new Vector2(rackAt.x, rackAt.z)), 0.2f);
        FlaxRack.Make(rackAt, toSea);
    }


    readonly List<HutPlan.Hut> huts = new();

    readonly List<VillageRoom> rooms = new();
    readonly List<(Light light, ParticleSystem flames, float size)> hearths = new();
    readonly List<Light> daylit = new();
    public const float HearthBright = 3.2f, LampBright = 1.4f, HearthSize = 0.28f, LampSize = 0.12f, HearthUp = 0.25f, LampUp = 0.3f;
    public const float DaylightBright = 2.4f, DaylightUp = 1.6f, DaylightReach = 1.15f, DaylightFrom = 6.4f, DaylightTo = 17.6f, DaylightRises = 1.2f;
    public static readonly Color DaylightColour = new(1f, 0.93f, 0.8f);

    public IReadOnlyList<VillageRoom> Rooms => rooms;
    public int HomeHearths => hearths.Count;

    public bool Indoors(Vector3 p)
    {
        foreach (var h in huts)
            if (HutPlan.Inside(h, p)) return true;
        foreach (var r in rooms)
            if (r.Inside(p)) return true;
        return false;
    }

    void HomeFires()
    {
        if (VillageHomes.Laid == null) return;
        foreach (var h in huts) AddHearth(h.middle + Vector3.up * (HutPlan.FloorUp + HearthUp), HearthSize, h.r + 0.4f);
        if (VillageHomes.Laid.Rooms(seed) is not { } laid) return;
        rooms.AddRange(laid);
        foreach (var r in rooms)
        {
            if (r.hearth || r.lamp) AddHearth(r.fire + Vector3.up * (r.hearth ? HearthUp : LampUp), r.hearth ? HearthSize : LampSize, r.Reach);
            AddDaylight(r);
        }
    }

    public const float HearthEmbers = 0.12f, DoorIn = 0.3f, DoorEye = 1f, HutWallIn = 0.04f, RoomsLitWithin = 150f;
    readonly Vector4[] roomAt = new Vector4[IndoorLight.Rooms], roomSize = new Vector4[IndoorLight.Rooms], roomDoor = new Vector4[IndoorLight.Rooms], roomDoorTwo = new Vector4[IndoorLight.Rooms], roomFire = new Vector4[IndoorLight.Rooms], roomLamp = new Vector4[IndoorLight.Rooms];
    int roomsLit;
    bool roomsShown;

    void Roomed()
    {
        foreach (var shown in GetComponentsInChildren<Renderer>(true)) shown.renderingLayerMask |= IndoorLight.Roomed;
        foreach (var h in huts)
        {
            if (roomsLit >= IndoorLight.Rooms) break;
            float floor = h.middle.y + HutPlan.FloorUp;
            var inward = (h.middle - h.Door).normalized;
            var door = h.Door + inward * DoorIn;
            roomAt[roomsLit] = new Vector4(h.middle.x, floor, h.middle.z, 1f);
            roomSize[roomsLit] = new Vector4(h.r - HutWallIn, h.peak + 0.5f, -1f, 0f);
            roomDoor[roomsLit] = new Vector4(door.x, floor + DoorEye, door.z, h.wall - HutPlan.FloorUp);
            roomFire[roomsLit] = new Vector4(h.middle.x, floor + HearthUp, h.middle.z, HearthEmbers);
            roomsLit++;
        }
        foreach (var r in rooms)
        {
            if (roomsLit >= IndoorLight.Rooms) break;
            float a = r.turn * Mathf.Deg2Rad;
            var inward = new Vector3(r.floor.x - r.door.x, 0f, r.floor.z - r.door.z).normalized;
            var door = r.door + inward * DoorIn;
            roomAt[roomsLit] = new Vector4(r.floor.x, r.floor.y, r.floor.z, Mathf.Cos(a));
            roomSize[roomsLit] = new Vector4(r.halfWide + HutWallIn, r.high + 0.5f, r.halfDeep + HutWallIn, -Mathf.Sin(a));
            roomDoor[roomsLit] = new Vector4(door.x, r.floor.y + DoorEye, door.z, r.wall);
            roomFire[roomsLit] = r.hearth ? new Vector4(r.fire.x, r.fire.y + HearthUp, r.fire.z, HearthEmbers) : Vector4.zero;
            roomsLit++;
        }
    }

    void LightRooms(Vector3 eye)
    {
        if (roomsLit == 0) return;
        bool near = (eye - Fire).sqrMagnitude < RoomsLitWithin * RoomsLitWithin;
        if (near) IndoorLight.Lit(roomAt, roomSize, roomDoor, roomDoorTwo, roomFire, roomLamp, roomsLit);
        else if (roomsShown) IndoorLight.None();
        roomsShown = near;
    }

    void AddDaylight(VillageRoom r)
    {
        var go = new GameObject("Daylight in");
        go.transform.SetParent(transform, false);
        go.transform.position = r.floor + Vector3.up * Mathf.Min(r.high * 0.6f, DaylightUp);
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = DaylightColour;
        light.range = Mathf.Max(r.halfWide, r.halfDeep) * DaylightReach;
        light.shadows = LightShadows.None;
        daylit.Add(light);
    }

    void AddHearth(Vector3 at, float size, float reach)
    {
        var (light, flames) = Flames("Hearth", at, size);
        light.range = reach;
        hearths.Add((light, flames, size));
    }

    void LayPost(string what, Vector3 foot, float facing, bool race)
    {
        var go = new GameObject(what);
        go.transform.SetParent(transform, true);
        var up = Vector3.up * VillageLayout.PostHigh;
        var across = Quaternion.Euler(0f, facing, 0f) * Vector3.right * VillageLayout.BarHalf;
        var bar = foot + up - Vector3.up * VillageLayout.BarDown;
        BuildingKit.Post(go.transform, foot, foot + up, VillageLayout.PostThick, look: KitLook.Pole);
        BuildingKit.Beam(go.transform, bar - across, bar + across, VillageLayout.PostThick * 0.5f, look: KitLook.Pole, name: "Crossbar");
        BuildingKit.Lashing(go.transform, bar, across.normalized, VillageLayout.PostThick * 0.6f);
        if (!race) BuildingKit.Beam(go.transform, bar + across * 0.7f - Vector3.up * 0.05f, bar + across * 0.7f - Vector3.up * 0.4f, 0.07f, look: KitLook.Log, name: "Knocker");
        var post = go.AddComponent<GamePost>();
        post.race = race;
        post.Top = foot + up;
        post.BarFrom = bar - across;
        post.BarTo = bar + across;
    }

    public IReadOnlyList<HutPlan.Hut> Huts => huts;

    public HutPlan.Hut? Smokehouse { get; private set; }

    public const float SmokehousePuffs = 2.4f;

    void BuildSmokehouse(HutPlan.Hut h)
    {
        var house = new GameObject("Smokehouse").transform;
        house.SetParent(transform, false);
        house.position = h.middle;
        Wall(house, h);
        var floor = BuildingKit.Floor(house, h.middle, h.r - 0.02f, HutPlan.FloorUp, look: KitLook.Earth);
        floor.gameObject.AddComponent<MeshCollider>().convex = true;
        BuildingKit.Pitch(house, h.middle + Vector3.up * h.eaves, new Vector3(h.RoofReach, h.roofHigh, h.RoofReach), Quaternion.Euler(0f, 17f, 0f), true);
        if (Block(BuildingKit.Of(KitLook.Mat)) is { } walls) VillageLevels.Hut(walls, h);
        var floorAt = h.middle + Vector3.up * HutPlan.FloorUp;
        BuildingKit.Footing(house, floorAt + Vector3.up * 0.04f, 0.45f, 7, seed * 13 + 5, size: 0.7f);
        var across = Quaternion.Euler(0f, h.doorTo + 90f, 0f) * Vector3.forward;
        var along = Quaternion.Euler(0f, h.doorTo, 0f) * Vector3.forward;
        float rackHigh = h.wall - 0.35f, rackHalf = h.r - 0.25f;
        for (int k = -1; k <= 1; k++)
        {
            var mid = floorAt + Vector3.up * (rackHigh - HutPlan.FloorUp) + along * (k * 0.55f);
            BuildingKit.Beam(house, mid - across * rackHalf, mid + across * rackHalf, 0.05f, name: "Smoking rack");
            for (int f = 0; f < 5; f++)
            {
                var hang = mid + across * ((f - 2f) * 0.32f + k * 0.08f);
                BuildingKit.Beam(house, hang, hang + Vector3.down * 0.16f, 0.012f, look: KitLook.Rope, name: "Hanging line");
                var fish = BuildingKit.Plank(house, hang + Vector3.down * 0.36f, Quaternion.LookRotation(across, Vector3.up) * Quaternion.Euler(0f, 0f, 90f), 0.4f, 0.11f, 0.03f, (k + 1) * 5 + f);
                fish.name = "Fish smoking";
            }
        }
        AddHearth(floorAt + Vector3.up * HearthUp, HearthSize * 0.6f, h.r + 0.6f);
        Smoke("Smokehouse smoke", h.middle + Vector3.up * (h.peak - 0.2f), SmokehousePuffs, 17);
        Debug.Log($"VILLAGE the smokehouse at {h.middle.x:0.0}, {h.middle.z:0.0}, {h.Across:0.0} m across");
    }

    void Hut(HutPlan.Hut h, int i)
    {
        huts.Add(h);
        var hut = new GameObject("Hut").transform;
        hut.SetParent(transform, false);
        hut.position = h.middle;
        Wall(hut, h);
        var floor = BuildingKit.Floor(hut, h.middle, h.r - 0.02f, HutPlan.FloorUp, look: KitLook.Earth);
        var underfoot = floor.gameObject.AddComponent<MeshCollider>();
        underfoot.convex = true;
        BuildingKit.Pitch(hut, h.middle + Vector3.up * h.eaves, new Vector3(h.RoofReach, h.roofHigh, h.RoofReach), Quaternion.Euler(0f, i * 37f, 0f), true);
        if (Block(BuildingKit.Of(KitLook.Mat)) is { } walls) VillageLevels.Hut(walls, h);
        Inside(hut, h, i);
    }

    static float RoofAt(HutPlan.Hut h, float from)
    {
        float f = 1f - from / h.RoofReach;
        return h.middle.y + h.eaves + h.roofHigh * (f - ThatchShape.Sag * Mathf.Sin(f * Mathf.PI));
    }

    static void Wall(Transform hut, HutPlan.Hut h)
    {
        var at = h.middle;
        int n = HutPlan.Panels(h.r);
        float step = 360f / n, half = step * 0.5f * Mathf.Deg2Rad;
        float chord = 2f * h.r * Mathf.Sin(half), inset = h.r * Mathf.Cos(half);
        for (int k = 0; k < n; k++)
        {
            var turn = Quaternion.Euler(0f, h.doorTo + k * step, 0f);
            var middle = at + turn * Vector3.forward * inset;
            if (k == 0)
            {
                var doorway = new GameObject("Doorway").transform;
                doorway.SetParent(hut, false);
                doorway.SetPositionAndRotation(middle, turn);
                BuildingKit.Beam(hut, middle + turn * new Vector3(-chord * 0.5f - 0.05f, HutPlan.DoorHigh, 0f), middle + turn * new Vector3(chord * 0.5f + 0.05f, HutPlan.DoorHigh, 0f), 0.09f, name: "Lintel");
                BuildingKit.Panel(hut, middle + Vector3.up * ((HutPlan.DoorHigh + h.wall) * 0.5f), new Vector3(chord + 0.06f, h.wall - HutPlan.DoorHigh, 0.08f), turn);
                float rise = HutPlan.FloorUp + 0.02f, run = 0.9f;
                var ramp = BuildingKit.Plank(hut, middle + turn * new Vector3(0f, rise * 0.5f - 0.04f, run * 0.5f - 0.12f), turn * Quaternion.Euler(0f, 90f, Mathf.Atan2(rise, run) * Mathf.Rad2Deg), run + 0.1f, chord - 0.1f, 0.04f, 3);
                ramp.name = "Threshold";
                ramp.gameObject.AddComponent<BoxCollider>();
            }
            else BuildingKit.Panel(hut, middle + Vector3.up * (h.wall * 0.5f), new Vector3(chord + 0.06f, h.wall, 0.08f), turn).gameObject.AddComponent<BoxCollider>().size = new Vector3(1f, 1f, HutPlan.WallSolid / 0.08f);
            if (k % 2 == 0 || k == n - 1)
            {
                var foot = at + Quaternion.Euler(0f, h.doorTo + k * step + step * 0.5f, 0f) * Vector3.forward * (h.r + 0.1f);
                BuildingKit.Post(hut, foot + Vector3.down * 0.2f, foot + Vector3.up * (h.wall + 0.05f), 0.11f).gameObject.AddComponent<CapsuleCollider>();
                BuildingKit.Lashing(hut, foot + Vector3.up * (h.wall - 0.15f), Vector3.up, 0.11f);
            }
        }
    }

    void Inside(Transform hut, HutPlan.Hut h, int i)
    {
        var at = h.middle;
        float floor = at.y + HutPlan.FloorUp;
        const int rafters = 8;
        var hung = new Vector3[rafters];
        for (int k = 0; k < rafters; k++)
        {
            var way = Quaternion.Euler(0f, h.doorTo + (k + 0.5f) * 360f / rafters, 0f) * Vector3.forward;
            float mid = h.RoofReach * 0.5f;
            var foot = at + way * (h.r - 0.08f);
            foot.y = RoofAt(h, h.r - 0.08f) - 0.1f;
            var knee = at + way * mid;
            knee.y = RoofAt(h, mid) - 0.12f;
            var top = at + way * 0.15f;
            top.y = RoofAt(h, 0.15f) - 0.15f;
            BuildingKit.Beam(hut, foot, knee, 0.09f, name: "Rafter");
            BuildingKit.Beam(hut, knee, top, 0.08f, name: "Rafter");
            BuildingKit.Lashing(hut, knee, knee - foot, 0.09f);
            hung[k] = Vector3.Lerp(foot, knee, 0.5f);
        }
        BuildingKit.Footing(hut, new Vector3(at.x, floor + 0.04f, at.z), 0.45f, 7, seed * 17 + i, size: 0.8f);
        for (int m = 0; h.beds == null && m < VillageLayout.BedsAHut; m++)
        {
            float a = VillageLayout.BedAngle(seed, h.doorTo, i, m);
            var place = VillageLayout.BedMiddle(h, a);
            place.y = floor + VillageLayout.BedUp;
            BuildingKit.Panel(hut, place, new Vector3(VillageLayout.BedLong, VillageLayout.BedThick, VillageLayout.BedWide), Quaternion.Euler(0f, a + 90f, 0f));
        }
        var netAt = hung[(i + 2) % rafters];
        var outward = netAt - new Vector3(at.x, netAt.y, at.z);
        var along = Vector3.Cross(Vector3.up, outward).normalized;
        var stick = netAt + Vector3.down * 0.3f;
        BuildingKit.Beam(hut, netAt, stick, 0.012f, look: KitLook.Rope, name: "Net's cord");
        BuildingKit.Beam(hut, stick - along * 0.5f, stick + along * 0.5f, 0.035f, name: "Net's stick");
        for (int k = 0; k <= 6; k++)
        {
            var from = stick + along * (-0.42f + k * 0.14f);
            float sag = 0.06f * Mathf.Sin(k / 6f * Mathf.PI);
            BuildingKit.Beam(hut, from, from + Vector3.down * (0.75f + sag), 0.01f, look: KitLook.Rope, name: "Net");
        }
        for (int k = 1; k <= 5; k++)
        {
            var row = stick + Vector3.down * (k * 0.14f);
            BuildingKit.Beam(hut, row - along * 0.42f, row + along * 0.42f, 0.01f, look: KitLook.Rope, name: "Net");
        }
        var flaxAt = hung[(i + 5) % rafters];
        var tie = flaxAt + Vector3.down * 0.12f;
        BuildingKit.Beam(hut, flaxAt, tie, 0.012f, look: KitLook.Rope, name: "Flax's cord");
        BuildingKit.Lashing(hut, tie + Vector3.down * 0.06f, Vector3.up, 0.08f);
        for (int k = 0; k < 9; k++)
        {
            float turn = k * 40f + i * 13f, spread = 0.04f + 0.05f * Hash(i * 11 + k + 200), length = 0.65f + 0.2f * Hash(i * 11 + k + 220);
            var lean = Quaternion.Euler(0f, turn, 0f) * Vector3.forward * spread;
            BuildingKit.Beam(hut, tie, tie + lean * 2f + Vector3.down * length, 0.028f, look: KitLook.Flax, name: "Flax leaf");
        }
    }

    void Dock(IslandPlan plan, Vector3 toSea, float facing)
    {
        var from = new Vector3(plan.dockFrom.x, deck, plan.dockFrom.y);
        float length = plan.dockLength;
        var turn = Quaternion.Euler(0f, facing, 0f);
        var dock = new GameObject("Dock").transform;
        dock.SetParent(transform, false);
        dock.SetPositionAndRotation(from, turn);
        Fend(dock, "Walk", new Vector3(0f, -0.06f, length * 0.5f), new Vector3(dockWidth, 0.12f, length));
        var head = new Vector3(OwnRaftPlan.HeadHalfWidth * 2f, 0.12f, 2.6f);
        Fend(dock, "Head", new Vector3(0f, -0.06f, length + 1.3f), head);
        if (Block(BuildingKit.Of(KitLook.WornPlank)) is { } boards)
        {
            boards.Box(dock.TransformPoint(new Vector3(0f, -0.06f, length * 0.5f)), turn, new Vector3(dockWidth, 0.12f, length));
            boards.Box(dock.TransformPoint(new Vector3(0f, -0.06f, length + 1.3f)), turn, head);
        }
        Deck(dock, length);
        DockHead = from + toSea * (length + 1.3f);
        Fend(dock, "Under the walk", new Vector3(0f, -1.3f, length * 0.5f), new Vector3(dockWidth, 2.4f, length));
        Fend(dock, "Under the head", new Vector3(0f, -1.3f, length + 1.3f), new Vector3(OwnRaftPlan.HeadHalfWidth * 2f, 2.4f, 2.6f));
        for (float z = 1.5f; z < length; z += 3f)
            for (int side = -1; side <= 1; side += 2)
                Pile(plan, dock, new Vector3(side * (dockWidth * 0.5f - 0.1f), 0f, z), 0.15f);
        for (int i = 0; i < 4; i++)
        {
            var at = new Vector3(i % 2 == 0 ? -OwnRaftPlan.HeadPostOut : OwnRaftPlan.HeadPostOut, 0f, length + (i < 2 ? 0.1f : OwnRaftPlan.HeadPostAlong));
            var pile = Pile(plan, dock, at, i < 2 ? 0.15f : 1.9f);
            if (i >= 2)
            {
                Torches.SetPlace(i - 2, dock.TransformPoint(at + new Vector3(Mathf.Sign(at.x) * 0.2f, 2.1f - Torches.Length * 0.5f, 0f)), Torches.Upright(facing));
                TiePost(pile, dock.TransformPoint(at), 1.9f);
            }
        }
        for (int i = 0; i < Poles.Places; i++)
            Poles.SetPlace(i, dock.TransformPoint(new Vector3((i == 0 ? -1f : 1f) * (dockWidth * 0.5f - 0.3f), Poles.Thick * 0.5f, length - Poles.Of(Poles.KindAt(i)).length * 0.5f - 0.4f)), turn);
        for (int side = -1; side <= 1; side += 2)
        {
            var at = new Vector3(side * (dockWidth * 0.5f + OwnRaftPlan.PostOut), 0f, length * OwnRaftPlan.WalkPost);
            TiePost(Pile(plan, dock, at, 0.6f), dock.TransformPoint(at), 0.6f);
        }
        Bell(dock, length);
    }

    public const float BellAcross = VillageLayout.BellAcross, BellIn = VillageLayout.BellIn, BellPost = 1.9f, BellArm = 0.5f, BellHangs = 0.32f;

    void Bell(Transform dock, float length)
    {
        var foot = dock.TransformPoint(new Vector3(BellAcross, 0f, length + BellIn));
        var top = foot + Vector3.up * BellPost;
        BuildingKit.Post(dock, foot, top, 0.11f);
        var arm = top - dock.right * BellArm - Vector3.up * 0.08f;
        BuildingKit.Beam(dock, top - Vector3.up * 0.08f + dock.right * 0.05f, arm, 0.06f, name: "Bell arm");
        BuildingKit.Lashing(dock, top - Vector3.up * 0.08f, dock.right, 0.08f);
        var bell = arm - Vector3.up * BellHangs;
        BuildingKit.Beam(dock, arm, bell + Vector3.up * 0.15f, 0.015f, look: KitLook.Rope, name: "Bell rope");
        BuildingKit.Tub(dock, bell + Vector3.up * 0.18f, 0.34f, 0.36f, Quaternion.Euler(180f, 0f, 0f));
        var rung = dock.gameObject.AddComponent<DockBell>();
        rung.Bell = bell;
    }

    public const float GongOut = 5.5f, GongHigh = 1.55f, ShrineAside = HillPath.ShrineAside;
    Transform storm, calm;

    void Switches(IslandPlan plan, Vector3 middle, Vector3 toSea)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var gong = new GameObject("Gong").transform;
        gong.SetParent(transform, false);
        var at = middle - side * GongOut + toSea * 1.5f;
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = at + toSea * (end * 0.7f);
            BuildingKit.Post(gong, foot, foot + Vector3.up * (GongHigh + 0.45f), 0.12f);
            BuildingKit.Lashing(gong, foot + Vector3.up * (GongHigh + 0.38f), Vector3.up, 0.12f);
        }
        var bar = at + Vector3.up * (GongHigh + 0.38f);
        BuildingKit.Beam(gong, bar - toSea * 0.8f, bar + toSea * 0.8f, 0.08f, name: "Gong bar");
        var drum = at + Vector3.up * GongHigh * 0.62f;
        BuildingKit.Beam(gong, bar, drum + Vector3.up * 0.3f, 0.015f, look: KitLook.Rope, name: "Gong rope");
        BuildingKit.Tub(gong, drum, 0.6f, 0.22f, Quaternion.FromToRotation(Vector3.up, side));
        Switch(gong, WorldSwitch.Kind.Gong, drum);

        if (plan.path == null) return;
        var top = plan.path.top;
        Vector3 Ground(Vector3 p) => new(p.x, plan.Height(new Vector2(p.x, p.z)), p.z);
        storm = new GameObject("Storm shrine").transform;
        storm.SetParent(transform, false);
        var altar = Ground(top + Vector3.right * ShrineAside);
        BuildingKit.Footing(storm, altar + Vector3.up * 0.04f, 0.55f, 7, seed * 13 + 5, size: 1.1f);
        BuildingKit.Post(storm, altar, altar + Vector3.up * 0.75f, 0.22f);
        var bowl = altar + Vector3.up * 0.8f;
        BuildingKit.Tub(storm, bowl, 0.5f, 0.18f, Quaternion.identity);
        Switch(storm, WorldSwitch.Kind.Storm, bowl + Vector3.up * 0.1f);

        calm = new GameObject("Calm stone").transform;
        calm.SetParent(transform, false);
        var stone = Ground(top - Vector3.right * ShrineAside);
        BuildingKit.Footing(calm, stone + Vector3.up * 0.25f, 0.05f, 1, seed * 17 + 3, size: 4.5f);
        Switch(calm, WorldSwitch.Kind.Calm, stone + Vector3.up * 0.5f);
    }

    static void Switch(Transform on, WorldSwitch.Kind kind, Vector3 at)
    {
        var w = on.gameObject.AddComponent<WorldSwitch>();
        w.kind = kind;
        w.At = at;
    }

    void Spares(Vector3 middle, Vector3 toSea, float facing)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var bar = middle - toSea * 4.2f;
        BuildingKit.Beam(transform, bar - side * 1.05f + Vector3.up * 0.55f, bar + side * 1.05f + Vector3.up * 0.55f, 0.07f, name: "Torch rack");
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = bar + side * (end * 1.05f);
            BuildingKit.Post(transform, foot, foot + Vector3.up * 0.6f, 0.08f);
            BuildingKit.Lashing(transform, foot + Vector3.up * 0.55f, Vector3.up, 0.08f);
        }
        for (int i = 0; i < Torches.Spares; i++)
            Torches.SetPlace(Torches.OnPosts + i, bar + toSea * 0.08f + side * (-0.75f + i * 0.5f) + Vector3.up * (Torches.Length * 0.5f - Torches.SunkIn), Torches.Upright(facing + 180f));
    }

    Transform Pile(IslandPlan plan, Transform dock, Vector3 local, float above)
    {
        var top = dock.TransformPoint(local);
        float bed = Mathf.Max(plan.Height(new Vector2(top.x, top.z)), -8f) - 0.5f;
        var pile = BuildingKit.Post(dock, new Vector3(top.x, bed, top.z), top + Vector3.up * above, 0.22f);
        Block(BuildingKit.Of(KitLook.Log))?.Round(new Vector3(top.x, Mathf.Max(bed, -0.5f), top.z), top + Vector3.up * above, 0.11f, 4);
        if (above < 0.3f) BuildingKit.Lashing(pile, top + Vector3.down * (DockDeck.Thick + 0.08f), Vector3.up, 0.22f);
        return pile;
    }

    void Deck(Transform dock, float length)
    {
        BuildingKit.Decking(dock, dockWidth, length, OwnRaftPlan.HeadHalfWidth * 2f, 2.6f, seed);
        float under = -DockDeck.Thick - 0.08f;
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * (dockWidth * 0.5f - 0.1f);
            BuildingKit.Beam(dock, dock.TransformPoint(new Vector3(x, under, 0f)), dock.TransformPoint(new Vector3(x, under, length)), 0.16f, name: "Bearer");
            float z = length + 1.3f + side * 1.1f;
            BuildingKit.Beam(dock, dock.TransformPoint(new Vector3(-OwnRaftPlan.HeadHalfWidth, under, z)), dock.TransformPoint(new Vector3(OwnRaftPlan.HeadHalfWidth, under, z)), 0.16f, name: "Bearer");
        }
    }

    void Bench(Vector3 at, float facing)
    {
        var bench = new GameObject("Bench").transform;
        bench.SetParent(transform, false);
        var turn = Quaternion.Euler(0f, facing, 0f);
        bench.SetPositionAndRotation(at, turn);
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = at + turn * new Vector3(end * 0.75f, 0f, 0f);
            BuildingKit.Footing(bench, foot + Vector3.up * 0.04f, 0.18f, 3, seed * 7 + end);
            BuildingKit.Post(bench, foot, foot + Vector3.up * 0.42f, 0.14f);
            BuildingKit.Lashing(bench, foot + Vector3.up * 0.36f, Vector3.up, 0.14f);
        }
        BuildingKit.Plank(bench, at + Vector3.up * (VillageLayout.BenchTop - 0.03f), turn, 2.1f, VillageLayout.BenchDeep, 0.06f, DockDeck.StripOf(seed, 900));
        var seat = bench.gameObject.AddComponent<BoxCollider>();
        seat.center = new Vector3(0f, 0.24f, 0f);
        seat.size = new Vector3(2.1f, 0.48f, 0.34f);
    }

    static void TiePost(Transform pile, Vector3 onBoards, float above)
    {
        var post = new GameObject("Bollard").AddComponent<Bollard>();
        post.transform.SetParent(pile, true);
        post.transform.position = onBoards;
        post.above = above - 0.05f;
    }

    void AddFire(Vector3 at, float size)
    {
        var (light, ps) = Flames("Fire", at, size, BonfireLightUp);
        light.color = new Color(1f, 0.4f, 0.12f);
        light.range = BonfireReach * Mathf.Sqrt(size);
        FireShadow.Cast(light);
        if (FireOption.Big)
        {
            FireOption.Bonfire(ps, size);
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = FireOption.For(flameMaterial, "bonfire");
            licks = FireOption.Licks(transform, at - Vector3.up * FireOption.BonfireLow, flameMaterial, "bonfire", size, (uint)(seed * 3571 + 7));
        }
        else Bonfire(ps, size);
        sparks = Sparks(at + Vector3.up * 0.4f, size);
        fires.Add((light, ps, size));
    }

    Material wood0, bed;
    static readonly int BurningId = Shader.PropertyToID("_Burning"), BedAtId = Shader.PropertyToID("_BedAt"), BedId = Shader.PropertyToID("_Bed");
    public const float BedWide = 0.62f;

    void Burns(Vector3 middle, List<Transform> fuel)
    {
        if (coals == null) return;
        var bedAt = new Vector4(middle.x, middle.y, middle.z, BedWide);
        wood0 = new Material(coals) { hideFlags = HideFlags.DontSave, name = "Charred wood" };
        wood0.SetVector(BedAtId, bedAt);
        foreach (var f in fuel)
            if (f != null && f.GetComponent<MeshRenderer>() is { } r) r.sharedMaterial = wood0;
        bed = new Material(coals) { hideFlags = HideFlags.DontSave, name = "Coals" };
        bed.SetFloat(BedId, 1f);
        bed.SetVector(BedAtId, bedAt);
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "Coals";
        BuildingKit.Drop(quad.GetComponent<Collider>());
        quad.transform.SetParent(transform, false);
        quad.transform.SetPositionAndRotation(middle + Vector3.up * 0.06f, Quaternion.Euler(90f, 0f, 0f));
        quad.transform.localScale = Vector3.one * (BedWide * 2.2f);
        var qr = quad.GetComponent<MeshRenderer>();
        qr.sharedMaterial = bed;
        qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    public const float FlameCover = 0.35f;
    public const int FlamesQueue = 3010;
    public const float BonfireRootBelow = 0.3f, BonfireRate = 70f, BonfireReach = 8f, BonfireBright = 5.5f, BonfireLightUp = 0.7f, SparksRate = 60f, EmberLeast = 0.012f, EmberMost = 0.028f;

    public static float Flicker(float t, int i) => 1f + 0.025f * Mathf.Sin(t * 10.7f + i * 2.3f) + 0.015f * Mathf.Sin(t * 23.1f + i * 1.1f) + 0.012f * Mathf.Sin(t * 4.3f + i * 0.7f);

    ParticleSystem sparks, licks;

    static void Bonfire(ParticleSystem ps, float size)
    {
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f * size, 1.1f * size);
        main.startSize = new ParticleSystem.MinMaxCurve(0.9f * size, 1.7f * size);
        ps.GetComponent<ParticleSystemRenderer>().pivot = new Vector3(0f, BonfireRootBelow, 0f);
        main.maxParticles = 160;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.86f, 0.55f), new Color(1f, 0.6f, 0.24f));
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = ps.emission;
        emission.rateOverTime = BonfireRate;
        var shape = ps.shape;
        shape.angle = 6f;
        shape.radius = 0.34f * size;
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.3f;
        noise.frequency = 1.4f;
        noise.scrollSpeed = 1.1f;
        noise.quality = ParticleSystemNoiseQuality.Low;
    }

    ParticleSystem Sparks(Vector3 at, float size)
    {
        var go = new GameObject("Sparks");
        go.transform.SetParent(transform, false);
        go.transform.position = at;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(seed * 6271 + 9);
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 2.4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f * size, 4.5f * size);
        main.startSize = new ParticleSystem.MinMaxCurve(EmberLeast, EmberMost);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.97f, 0.85f), new Color(1f, 0.8f, 0.5f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 260;
        main.gravityModifier = -0.05f;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = ps.emission;
        emission.rateOverTime = SparksRate;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 14f;
        shape.radius = 0.45f * size;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var drag = ps.limitVelocityOverLifetime;
        drag.enabled = true;
        drag.drag = 0.6f;
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 1.6f;
        noise.frequency = 1.3f;
        noise.octaveCount = 2;
        noise.scrollSpeed = 0.6f;
        noise.quality = ParticleSystemNoiseQuality.Low;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.95f, 0.8f), 0f), new GradientColorKey(new Color(1f, 0.6f, 0.2f), 0.5f), new GradientColorKey(new Color(0.8f, 0.2f, 0.05f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.5f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.012f;
        r.lengthScale = 1f;
        r.sharedMaterial = glowMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return ps;
    }

    (Light light, ParticleSystem flames) Flames(string name, Vector3 at, float size, float lightUp = 0f)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.position = at;
        var lit = new GameObject(name + " light");
        lit.transform.SetParent(go.transform, false);
        lit.transform.localPosition = Vector3.up * lightUp;
        var light = lit.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.56f, 0.22f);
        light.range = 22f * Mathf.Sqrt(size);
        light.shadows = LightShadows.None;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(seed * 7919 + fires.Count + hearths.Count * 131 + 1);
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.95f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.9f * size, 1.9f * size);
        main.startSize = new ParticleSystem.MinMaxCurve(0.5f * size, 0.95f * size);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.62f, 0.2f), new Color(1f, 0.35f, 0.08f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 80;
        var emission = ps.emission;
        emission.rateOverTime = 34f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 9f;
        shape.radius = 0.28f * size;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.9f, 0.6f), 0f), new GradientColorKey(new Color(1f, 0.45f, 0.12f), 0.45f), new GradientColorKey(new Color(0.5f, 0.1f, 0.03f), 1f) },
            FlameLife.Fades);
        fade.color = g;
        var shrink = ps.sizeOverLifetime;
        shrink.enabled = true;
        shrink.size = FlameLife.Size;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = flameMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return (light, ps);
    }

    void AddSmoke(Vector3 at)
    {
        smokes = Smoke("Smoke", at, SmokePuffs, 5);
        if (!FireOption.Big) return;
        var fade = smokes.colorOverLifetime;
        var g = fade.color.gradient;
        g.SetKeys(new[] { new GradientColorKey(SmokeSooty, 0f), new GradientColorKey(new Color(0.5f, 0.48f, 0.46f), 0.12f), new GradientColorKey(SmokePale, 0.4f), new GradientColorKey(SmokePale, 1f) }, g.alphaKeys);
        fade.color = g;
    }

    public const float SmokeFromTips = 1.9f;
    static readonly Color SmokeSooty = new(0.22f, 0.2f, 0.19f);

    ParticleSystem Smoke(string name, Vector3 at, float puffs, int salt)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.position = at;
        var smokes = go.AddComponent<ParticleSystem>();
        allSmokes.Add((smokes, at));
        smokes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        smokes.useAutoRandomSeed = false;
        smokes.randomSeed = (uint)(seed * 104729 + salt);
        var main = smokes.main;
        main.startLifetime = SmokeLasts;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
        main.startColor = new Color(0.8f, 0.79f, 0.77f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 320;
        main.prewarm = true;
        var emission = smokes.emission;
        emission.rateOverTime = puffs;
        var shape = smokes.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 4f;
        shape.radius = 0.25f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var grow = smokes.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(SmokeSpreads, new AnimationCurve(new Keyframe(0f, 0.12f), new Keyframe(0.15f, 0.35f), new Keyframe(0.5f, 0.7f), new Keyframe(1f, 1f)));
        var fade = smokes.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(0.55f, 0.53f, 0.5f), 0f), new GradientColorKey(SmokePale, 0.25f), new GradientColorKey(SmokePale, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(SmokeThick, 0.03f), new GradientAlphaKey(SmokeThin, 0.2f), new GradientAlphaKey(SmokeThin * 0.35f, 0.45f), new GradientAlphaKey(SmokeThin * 0.1f, 0.75f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var stir = smokes.noise;
        stir.enabled = true;
        stir.strength = new ParticleSystem.MinMaxCurve(SmokeStir, new AnimationCurve(new Keyframe(0f, 0.1f), new Keyframe(0.4f, 1f), new Keyframe(1f, 1f)));
        stir.frequency = 0.12f;
        stir.scrollSpeed = 0.15f;
        stir.damping = true;
        stir.octaveCount = 1;
        stir.quality = ParticleSystemNoiseQuality.Medium;
        var carried = smokes.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.World;
        smokeMaterial ??= new Material(smoke) { hideFlags = HideFlags.DontSave };
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = smokeMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.sortMode = ParticleSystemSortMode.YoungestInFront;
        Carry(smokes, at);
        smokes.Play();
        return smokes;
    }

    readonly List<(ParticleSystem ps, Vector3 at)> allSmokes = new();

    public const float SmokeLasts = 30f, SmokeRise = 3f, SmokePuffs = 6.5f, SmokeSpreads = 10f, SmokeThick = 0.38f, SmokeThin = 0.2f, SmokeStir = 0.6f, SmokeCarried = 0.8f, SmokeCarriedMost = 7f;

    AnimationCurve smokeRise, smokeDrift;

    AnimationCurve SmokeRising() => smokeRise ??= new(new Keyframe(0f, 1f), new Keyframe(0.1f, 0.75f), new Keyframe(0.3f, 0.35f), new Keyframe(1f, 0.12f));
    AnimationCurve SmokeDrifting() => smokeDrift ??= new(new Keyframe(0f, 0.08f), new Keyframe(0.12f, 0.35f), new Keyframe(0.35f, 0.85f), new Keyframe(1f, 1f));

    void Carry(ParticleSystem ps, Vector3 at)
    {
        var wind = theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(at) * SmokeCarried, SmokeCarriedMost) : Vector3.zero;
        var carried = ps.velocityOverLifetime;
        carried.x = new ParticleSystem.MinMaxCurve(wind.x, SmokeDrifting());
        carried.y = new ParticleSystem.MinMaxCurve(SmokeRise, SmokeRising());
        carried.z = new ParticleSystem.MinMaxCurve(wind.z, SmokeDrifting());
    }

    static readonly Color SmokePale = new(0.86f, 0.86f, 0.85f);

    void Update()
    {
        using var cost = Cost.Of("Village.Update");
        if (fires.Count == 0) return;
        foreach (var (ps, at) in allSmokes) Carry(ps, at);
        float hour = theSky.Here ? theSky.Hour : 12f;
        bool lit = hour < 6.4f || hour > 17.6f;
        Lit = lit;
        float t = (float)(GameClock.Now % 1000.0);
        var cam = Camera.main;
        for (int i = 0; i < fires.Count; i++)
        {
            var (light, flames, size) = fires[i];
            if (lit != flames.isEmitting)
            {
                if (lit) flames.Play();
                else flames.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            light.enabled = lit;
            if (i == 0 && wood0 != null)
            {
                wood0.SetFloat(BurningId, lit ? 1f : 0f);
                bed.SetFloat(BurningId, lit ? 1f : 0.15f);
            }
            float flicker = Flicker(t, i);
            light.intensity = size * BonfireBright * flicker;
            var p = flames.transform.position;
            if (i < fireAt.Length) fireAt[i] = new Vector4(p.x, p.y, p.z, lit ? size * flicker : 0f);
            if (i == 0)
            {
                if (lit)
                {
                    FireLights.Hold(FireLights.VillageFire, light.transform.position, BonfireReach * Mathf.Sqrt(size), light.color, size * BonfireBright);
                    FireLights.ShadowFrom(FireLights.VillageFire, light);
                }
                else FireLights.Drop(FireLights.VillageFire);
            }
        }
        if (licks != null && lit != licks.isEmitting)
        {
            if (lit) licks.Play();
            else licks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        if (sparks != null && lit != sparks.isEmitting)
        {
            if (lit) sparks.Play();
            else sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        for (int i = 0; i < hearths.Count; i++)
        {
            var (light, flames, size) = hearths[i];
            if (lit != flames.isEmitting)
            {
                if (lit) flames.Play();
                else flames.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            light.enabled = lit;
            float flicker = Flicker(t, i + 11);
            light.intensity = (size >= HearthSize ? HearthBright : LampBright) * flicker;
        }
        float day = Mathf.Clamp01((hour - DaylightFrom) / DaylightRises) * Mathf.Clamp01((DaylightTo - hour) / DaylightRises);
        var eye = cam != null ? cam.transform.position : Fire;
        for (int i = 0; i < daylit.Count; i++)
        {
            daylit[i].enabled = day > 0.01f && rooms[i].Inside(eye);
            daylit[i].intensity = DaylightBright * day;
        }
        LightRooms(eye);
        Nearest(cam != null ? cam.transform.position : Fire, hour);
        Shader.SetGlobalVectorArray(FireAtId, fireAt);
        var sky = theSky.InScene;
        if (glow != null && cam != null)
        {
            float far = (cam.transform.position - Fire).magnitude;
            float clear = lit ? Mathf.Clamp01((seenFrom - far) / 400f) * Mathf.Clamp01((far - 80f) / 200f) : 0f;
            float fogged = 0f, wide = 0f, held = 0f;
            if (sky != null)
            {
                clear *= sky.ShapeThrough(far);
                fogged = lit ? sky.GlowThrough(far, out wide) : 0f;
                held = sky.AirHere.HoldsGlow;
            }
            float shows = Mathf.Max(clear, fogged);
            glow.gameObject.SetActive(shows > 0.001f);
            if (shows > 0.001f)
            {
                float k = fogged / Mathf.Max(clear + fogged, 1e-4f);
                float high = Mathf.Lerp(ClearGlowHigh, GlowHigh, held), across = Mathf.Lerp(Mathf.Max(ClearGlowLeast, far * ClearGlowWide), Mathf.Max(4f, far * 0.022f), held);
                glow.SetPositionAndRotation(Fire + Vector3.up * Mathf.Lerp(high, Mathf.Max(GlowLowInFog, wide * GlowRisesInFog), k), cam.transform.rotation);
                glow.localScale = Vector3.one * Mathf.Lerp(across, wide, k);
                var c = new Color(1f, 0.55f, 0.2f, shows * (0.8f + 0.2f * Mathf.Sin(t * 7.3f)));
                for (int i = 0; i < 4; i++) glowColors[i] = c;
                glowMesh.SetColors(glowColors);
            }
        }
        if (cam != null && sky != null) TorchGlows(cam.transform, sky);
        Shader.SetGlobalColor(FireColorId, new Color(1f, 0.5f, 0.17f));
    }

    void TorchGlows(Transform eye, Sky sky)
    {
        if (sky.FogLook <= 0f || torchGlowMesh == null) return;
        glowTint ??= new MaterialPropertyBlock();
        foreach (var torch in Torch.All)
        {
            if (torch == null || !torch.Burning) continue;
            var head = torch.Head;
            float shows = sky.GlowThrough((eye.position - head).magnitude, out float wide) * torch.Bright * TorchGlow;
            if (shows < 0.001f) continue;
            glowTint.SetColor(TintId, new Color(1f, 0.55f, 0.2f, shows));
            Graphics.DrawMesh(torchGlowMesh, Matrix4x4.TRS(head, eye.rotation, Vector3.one * (wide * TorchGlowWide)), glowMaterial, 0, null, 0, glowTint, false, false);
        }
    }

    void Nearest(Vector3 eye, float hour)
    {
        bool night = Torches.LitByTheVillage(hour);
        for (int slot = fires.Count; slot < fireAt.Length; slot++)
        {
            Torch best = null;
            float bestFar = float.MaxValue;
            foreach (var torch in Torch.All)
            {
                if (torch == null || !torch.Burning || !night || System.Array.IndexOf(lighting, torch, fires.Count, slot - fires.Count) >= 0) continue;
                float far = (torch.Head - eye).sqrMagnitude;
                if (far >= bestFar) continue;
                bestFar = far;
                best = torch;
            }
            lighting[slot] = best;
            var p = best != null ? best.Head : Vector3.zero;
            fireAt[slot] = new Vector4(p.x, p.y, p.z, best != null ? Torches.Size * best.Bright : 0f);
            int held = FireLights.FirstTorch + slot - fires.Count;
            if (held >= FireLights.FirstTorch + FireLights.TorchSlots) continue;
            if (best != null) FireLights.Hold(held, p, TorchReach, TorchLight, best.Flame * TorchBright);
            else FireLights.Drop(held);
        }
        var away = FireLooks.Far;
        if (away.w > 0f) fireAt[fireAt.Length - 1] = away;
    }

    public const int FireSticks = 7;
    public const float TorchReach = 5f, TorchBright = 2.2f;
    static readonly Color TorchLight = new(1f, 0.45f, 0.15f);

    float Hash(int i) => Seeded.Sine(seed * 131 + i);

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
