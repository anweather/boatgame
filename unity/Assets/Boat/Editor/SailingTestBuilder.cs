using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Builds the sailing test scene (U1: the water and the boats for real): the open sea, the test island
// with its reef, lagoon and rocks, and the boats (log raft, dugout canoe, longship, and a second canoe
// alongside the first to lash on, and an outrigger canoe) side by side at the start, a few hundred
// metres off the reef. Scenes are made by builder scripts, never edited by hand (D1); run
// Boat > Build Sailing Test after changing this.
public static class SailingTestBuilder
{
    const string Folder = "Assets/Boat";
    const string ScenePath = Folder + "/Scenes/SailingTest.unity";

    [MenuItem("Boat/Build Sailing Test")]
    public static void Build()
    {
        EnsureFolder(Folder + "/Scenes");
        EnsureFolder(Folder + "/Materials");
        EnsureFolder(Folder + "/Textures");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Physics: a finer step than the default, for the light canoe on short waves.
        Time.fixedDeltaTime = 1f / 80f;
        var timeManager = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TimeManager.asset")[0];
        EditorUtility.SetDirty(timeManager);

        // Light and sky: a low-ish sun, a hazy horizon.
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        sun.color = new Color(1f, 0.95f, 0.86f);
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(28f, -35f, 0f);
        RenderSettings.sun = sun;
        // The sky: blue, cirrus, cumulus up to towering heads, from the seed (Sky).
        var skyMat = Mat("Sky", Shader.Find("Boat/Sky"), Color.white);
        var sky = new GameObject("Sky").AddComponent<Sky>();
        sky.material = skyMat;
        sky.ambientCompute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Shaders/SkyAmbient.compute");
        sky.fogWall = Shader.Find("Boat/Fog Wall");
        // Lightning and thunder from the storms (D11).
        sky.gameObject.AddComponent<Lightning>().boltShader = Shader.Find("Boat/Bolt");
        sky.sun = sun;
        RenderSettings.skybox = skyMat;
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = Air.Clear;
        RenderSettings.fogColor = new Color(0.66f, 0.77f, 0.88f); // Sky sets it from the air as the sun moves

        // The sea and the ground under it.
        var seaMat = Mat("Sea", Shader.Find("Boat/Sea"), Color.white);
        // (Set here, not left to the shader's defaults: a material keeps the numbers it was first given.)
        seaMat.SetFloat("_WaterBright", 1.1f);
        seaMat.SetFloat("_CrestBright", 1f);
        var sea = new GameObject("Sea").AddComponent<Sea>();
        sea.material = seaMat;
        // The wake: ripples and foam round the view, pushed by hulls, oars and things falling in (D12).
        sea.gameObject.AddComponent<Wake>().shader = Shader.Find("Hidden/Boat/Wake");
        // The small waves: every wave too short for the wave bank, worked out on the graphics card (D12).
        sea.gameObject.AddComponent<SmallWaves>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Shaders/SmallWaves.compute");
        // Foam that stays where crests have broken, round the view (D12).
        sea.gameObject.AddComponent<SeaFoam>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Shaders/SeaFoam.compute");
        sea.gameObject.AddComponent<WetSand>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Shaders/WetSand.compute");
        // Water in the air: spray off the crests and the bows, rain round the view (D12).
        sea.gameObject.AddComponent<Spray>().shader = Shader.Find("Boat/Spray");
        // What it sounds like: wind, wash, water along the hull, rain, landings, the motor.
        sea.gameObject.AddComponent<SeaSound>();
        sea.gameObject.AddComponent<WorldSound>();
        sea.gameObject.AddComponent<DeedSound>();
        // Under the water: its colour, the sun's shafts, bubbles.
        var under = sea.gameObject.AddComponent<Underwater>();
        under.shader = Shader.Find("Boat/Underwater");
        under.specks = Shader.Find("Boat/Spray");
        // The wind, seen: lines in the air that ride it.
        sea.gameObject.AddComponent<WindLines>().shader = Shader.Find("Boat/Wind Line");
        // The birds: each island's colonies, out fishing by day and home to roost at dusk (D14).
        new GameObject("Birds").AddComponent<Birds>().shader = Shader.Find("Boat/Bird");
        // What grows on the reef and the lagoon's bed (D13, D14).
        new GameObject("Reef").AddComponent<Reef>().shader = Shader.Find("Boat/Reef");
        // Fish (D14): schools of prey and the packs that hunt them.
        new GameObject("Fish").AddComponent<Fish>().shader = Shader.Find("Boat/Fish");
        new GameObject("Footprints").AddComponent<Footprints>().shader = Shader.Find("Boat/Footprint");
        new GameObject("Soft sand").AddComponent<SandPatch>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Shaders/SandPatch.compute");
        new GameObject("Sandcastles").AddComponent<Sandcastles>().material = Mat("Heaped sand", Lit(), new Color(0.7f, 0.62f, 0.46f), smoothness: 0.08f);
        var bed = new GameObject("Islands").AddComponent<Islands>();
        // The ground coloured by what it is (sand, grass, rock, reef), and palms behind the beaches.
        bed.material = Mat("Land", Shader.Find("Boat/Land"), Color.white);
        bed.material.SetColor("_Lush", new Color(0.09f, 0.22f, 0.07f));
        bed.material.SetColor("_Dry", new Color(0.52f, 0.5f, 0.27f));
        bed.material.SetColor("_Earth", new Color(0.43f, 0.34f, 0.23f));
        bed.grass = Mat("Grass", Shader.Find("Boat/Grass"), Color.white);
        bed.grass.SetColor("_Lush", new Color(0.09f, 0.22f, 0.07f));
        bed.grass.SetColor("_Dry", new Color(0.52f, 0.5f, 0.27f));
        bed.grass.SetColor("_Earth", new Color(0.43f, 0.34f, 0.23f));
        bed.palmTrunk = Mat("Palm trunk", Palm(), new Color(0.47f, 0.4f, 0.31f), smoothness: 0.05f, texture: Tex(Paint.PalmBark(), clampUp: true));
        bed.palmLeaf = Mat("Palm leaf", Lit(), new Color(0.2f, 0.38f, 0.13f), smoothness: 0.25f);
        bed.palmLeaf.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Back);
        bed.palmFrond = Mat("Palm frond", Palm(), Color.white, smoothness: 0.25f, texture: Tex(Paint.Frond()));
        bed.palmFrond.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Back);
        bed.palmTrunk.enableInstancing = true;
        bed.palmLeaf.enableInstancing = true;
        bed.palmFrond.enableInstancing = true;

        // The home village (D6): huts, a fire and a dock on the home island's shore.
        var village = new GameObject("Village").AddComponent<Village>();
        var building = new GameObject("Building kit").AddComponent<BuildingKit>();
        building.looks = new Material[KitPalette.Looks];
        var grain = Tex(Paint.Grain());
        building.looks[(int)KitLook.WornPlank] = Mat("Dock planks", Lit(), new Color(0.56f, 0.49f, 0.4f), smoothness: 0.08f, texture: Tex(Paint.DockPlanks()));
        building.looks[(int)KitLook.FreshPlank] = Mat("Dock boards", Lit(), new Color(0.5f, 0.42f, 0.32f), smoothness: 0.1f, texture: Tex(Paint.Planks()));
        building.looks[(int)KitLook.Log] = Mat("Village bark", Lit(), new Color(0.42f, 0.33f, 0.24f), smoothness: 0.05f, texture: Tex(Paint.Bark()));
        building.looks[(int)KitLook.Pole] = Mat("Kit pole", Lit(), new Color(0.55f, 0.44f, 0.32f), smoothness: 0.1f, texture: grain);
        building.looks[(int)KitLook.Rope] = Mat("Coir rope", Lit(), new Color(0.5f, 0.38f, 0.24f), smoothness: 0.02f, texture: Tex(Paint.Bark()));
        building.looks[(int)KitLook.Thatch] = Mat("Thatch", Lit(), new Color(0.74f, 0.62f, 0.36f), smoothness: 0.02f, texture: Tex(Paint.Bark()));
        building.looks[(int)KitLook.Mat] = Mat("Reed wall", Lit(), new Color(0.6f, 0.5f, 0.33f), smoothness: 0.05f, texture: Tex(Paint.Cloth()));
        building.looks[(int)KitLook.Stone] = Mat("Hearth stone", Lit(), new Color(0.38f, 0.37f, 0.35f), smoothness: 0.1f);
        var cloth = building.looks[(int)KitLook.Cloth] = Mat("Kit cloth", Lit(), new Color(0.93f, 0.87f, 0.74f), smoothness: 0.05f, texture: Tex(Paint.Cloth()));
        cloth.SetFloat("_Cull", 0f);
        building.looks[(int)KitLook.Sealed] = Mat("Sealed wood", Lit(), new Color(0.32f, 0.17f, 0.06f), smoothness: 0.35f, texture: grain);
        building.looks[(int)KitLook.Opening] = Mat("Doorway", Lit(), new Color(0.07f, 0.055f, 0.04f), smoothness: 0f);
        var sail = building.looks[(int)KitLook.Sail] = Mat("Kit sail", Shader.Find("Boat/Sail"), cloth.GetColor("_BaseColor"), smoothness: 0.05f, texture: cloth.GetTexture("_BaseMap") as Texture2D);
        sail.SetFloat("_Cull", 0f);
        building.looks[(int)KitLook.Resin] = Mat("Kit resin", Lit(), new Color(0.78f, 0.45f, 0.08f), smoothness: 0.6f);
        building.looks[(int)KitLook.Flax] = Mat("Kit flax", Lit(), new Color(0.2f, 0.38f, 0.13f), smoothness: 0.25f);
        building.looks[(int)KitLook.Shell] = Mat("Kit shell", Lit(), new Color(0.93f, 0.88f, 0.8f), smoothness: 0.3f);
        village.earth = building.looks[(int)KitLook.Earth] = Mat("Trodden earth", Lit(), new Color(0.6f, 0.5f, 0.36f), smoothness: 0.02f);
        village.flame = Shader.Find("Boat/Flame");
        village.smoke = Shader.Find("Boat/Smoke");

        var wood = building.looks[(int)KitLook.Pole];
        var darkWood = building.looks[(int)KitLook.Sealed];
        var planking = building.looks[(int)KitLook.FreshPlank];
        var bark = building.looks[(int)KitLook.Log];
        var rope = building.looks[(int)KitLook.Rope];
        var bilge = Mat("Bilge water", Lit(), new Color(0.12f, 0.22f, 0.22f), smoothness: 0.9f);
        var mask = Mat("Hull mask", Shader.Find("Boat/Hull Mask"), Color.white);
        // The raft alone for now (the user, 2026-11-14): the water, the weather and the effects are got
        // right round one boat before the other designs come back. RaftOnly = false brings them back.
        // (And the motor canoe beside it, Tab: the test's own, to feel the sea at speed.)
        var boats = RaftOnly ? new[]
        {
            MakeBoat(BoatDesign.Raft, new Vector3(0f, 0f, 0f), bark, sail, darkWood, rope, bilge, mask),
            MakeBoat(BoatDesign.MotorCanoe, new Vector3(7f, 0f, 0f), wood, sail, darkWood, rope, bilge, mask),
            MakeBoat(BoatDesign.Canoe, new Vector3(-14f, 0f, 0f), wood, sail, darkWood, rope, bilge, mask),
        } : new[]
        {
            MakeBoat(BoatDesign.Canoe, new Vector3(0f, 0f, 0f), wood, sail, darkWood, rope, bilge, mask),
            MakeBoat(BoatDesign.Raft, new Vector3(-22f, 0f, -4f), bark, sail, darkWood, rope, bilge, mask),
            MakeBoat(BoatDesign.Longship, new Vector3(28f, 0f, -8f), planking, sail, wood, rope, bilge, mask),
            // A second canoe alongside the first, to lash into a catamaran with a spar (D9).
            MakeBoat(BoatDesign.Canoe, new Vector3(3.2f, 0f, 0f), wood, sail, darkWood, rope, bilge, mask),
            // An outrigger canoe: a canoe with a float lashed out to port on two booms (D9).
            MakeBoat(Named(BoatDesign.Canoe, "Outrigger canoe"), new Vector3(-10f, 0f, 6f), wood, sail, darkWood, rope, bilge, mask),
        };
        if (RaftOnly)
        {
            boats[2].name = CanoeYard.CanoeName;
            boats[2].stowedAtStart = true;
            var floatAt = boats[2].transform.position + LashPlan.OutriggerAt(BoatDesign.Canoe);
            var lashing = MakeBoat(BoatDesign.Float, floatAt, wood, sail, darkWood, rope, bilge, mask).gameObject.AddComponent<LashedAtStart>();
            lashing.to = boats[2];
            lashing.beams = LashPlan.OutriggerBooms;
        }
        if (!RaftOnly)
        {
            boats[3].name = "Second canoe";
            var outrigger = MakeBoat(BoatDesign.Float, new Vector3(-12.1f, 0f, 6.2f), wood, sail, darkWood, rope, bilge, mask);
            var lash = outrigger.gameObject.AddComponent<LashedAtStart>();
            lash.to = boats[4];
            lash.beams = 2;
        }

        // Playing together (D1, Scripts/Net): the network's manager and how players meet; the world's clock;
        // each boat the host's to run; and the player every machine has one of.
        var netGo = new GameObject("Network");
        var manager = netGo.AddComponent<Unity.Netcode.NetworkManager>();
        var transport = netGo.AddComponent<Unity.Netcode.Transports.UTP.UnityTransport>();
        transport.MaxPacketQueueSize = 512;
        var player = NetPlayerPrefab();
        manager.NetworkConfig = new Unity.Netcode.NetworkConfig { NetworkTransport = transport, PlayerPrefab = player, ConnectionApproval = true };
        manager.NetworkConfig.Prefabs.Add(new Unity.Netcode.NetworkPrefab { Prefab = player });
        netGo.AddComponent<NetSession>();
        var world = new GameObject("Net world");
        world.AddComponent<Unity.Netcode.NetworkObject>();
        world.AddComponent<NetWorld>();
        var ownRafts = new Boat[OwnRaftsInScene];
        for (int i = 0; i < ownRafts.Length; i++)
        {
            ownRafts[i] = MakeBoat(BoatDesign.Raft, new Vector3(-30f - 8f * i, 0f, -20f), bark, sail, darkWood, rope, bilge, mask);
            ownRafts[i].name = OwnRafts.RaftName + " " + (i + 1);
            ownRafts[i].ownRaft = true;
            ownRafts[i].stowedAtStart = true;
        }
        var berth = new GameObject("Own rafts").AddComponent<OwnRafts>();
        berth.rafts = ownRafts;
        berth.ship = MakeBoat(BoatDesign.Ship, new Vector3(-30f, 0f, -60f), planking, sail, darkWood, rope, bilge, mask);
        berth.ship.stowedAtStart = true;
        foreach (var b in System.Linq.Enumerable.Concat(System.Linq.Enumerable.Concat(boats, ownRafts), new[] { berth.ship }))
        {
            b.gameObject.AddComponent<Unity.Netcode.NetworkObject>();
            var moved = b.gameObject.AddComponent<Unity.Netcode.Components.NetworkTransform>();
            moved.SyncScaleX = moved.SyncScaleY = moved.SyncScaleZ = false;
            b.gameObject.AddComponent<Unity.Netcode.Components.NetworkRigidbody>();
            b.gameObject.AddComponent<NetBoat>();
        }

        // The players' body: the 5e game's robot (Unity's Starter Assets), where it has been copied in
        // (it is not ours to keep in git); without it a plain body of limbs is drawn.
        const string figure = "Assets/Starter Assets/Runtime/ThirdPersonController/Character";
        var kit = new GameObject("Robot kit").AddComponent<RobotKit>();
        kit.figure = AssetDatabase.LoadAssetAtPath<GameObject>(figure + "/Models/Armature.fbx");
        kit.idle = Clip(figure + "/Animations/Stand--Idle.anim.fbx");
        kit.walk = Clip(figure + "/Animations/Locomotion--Walk_N.anim.fbx");
        kit.run = Clip(figure + "/Animations/Locomotion--Run_N.anim.fbx");
        kit.cloth = cloth;
        kit.straw = building.looks[(int)KitLook.Thatch];
        if (!kit.Whole) Debug.LogWarning("No robot figure in " + figure + ": players get the plain body.");

        var helmGo = new GameObject("Helm");
        var helm = helmGo.AddComponent<Helm>();
        helm.boats = boats;
        helmGo.AddComponent<HelmHud>().helm = helm;
        // Frame times on screen (F3), and the benchmark run of a build ("-bench <file>").
        helmGo.AddComponent<FrameMeter>();
        // What a stretch of play was like, in numbers (tools/tour.sh).
        helmGo.AddComponent<Probe>();
        // The menu (Esc): play together, save, load, leave.
        helmGo.AddComponent<PauseMenu>();
        helmGo.AddComponent<Hurrying>();
        PlayerSettings.enableFrameTimingStats = true;

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f; // (close: the view is inside a body, beside hulls and logs)
        cam.farClipPlane = Reach.CameraFar;
        camGo.AddComponent<AudioListener>();
        var overview = camGo.AddComponent<BoatCamera>();
        overview.helm = helm;
        camGo.transform.SetPositionAndRotation(new Vector3(0f, 5f, -16f), Quaternion.Euler(12f, 0f, 0f));

        // The player aboard the first boat with two hands (D7).
        var sailor = new GameObject("Sailor").AddComponent<Sailor>();
        // How a played game begins: wrecked on the island east of the village, with a raft to build (Land/Castaway).
        var castaway = new GameObject("Castaway").AddComponent<Castaway>();
        castaway.bark = bark;
        castaway.cloth = cloth;
        castaway.wood = planking;
        castaway.gameObject.AddComponent<WashUp>();
        sailor.view = cam;
        sailor.boat = boats[0];
        sailor.handMaterial = Mat("Skin", Lit(), new Color(0.78f, 0.58f, 0.44f), smoothness: 0.3f);
        sailor.sleeveMaterial = Mat("Sleeve", Lit(), new Color(0.55f, 0.5f, 0.42f), smoothness: 0.1f);
        helm.sailor = sailor;
        helm.overview = overview;
        helm.aboard = true;

        EnsureCloudFeature();
        EditorSceneManager.SaveScene(scene, ScenePath);
        KeepIdsStable();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log($"Built {ScenePath}");
    }

    static void KeepIdsStable()
    {
        var file = System.IO.Path.GetFullPath(ScenePath);
        var was = System.IO.File.ReadAllText(file);
        var made = SceneIds.Stable(was);
        if (made == was) return;
        System.IO.File.WriteAllText(file, made, new System.Text.UTF8Encoding(false));
        AssetDatabase.ImportAsset(ScenePath, ImportAssetOptions.ForceUpdate);
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    // The player every machine has one of (Net/NetSailor): made here, kept in git (its id must be the
    // same on every machine).
    static GameObject NetPlayerPrefab()
    {
        const string path = Folder + "/Prefabs/NetSailor.prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null && existing.GetComponent<NetSailor>() != null) return existing;
        if (!AssetDatabase.IsValidFolder(Folder + "/Prefabs")) AssetDatabase.CreateFolder(Folder, "Prefabs");
        var go = new GameObject("NetSailor");
        go.AddComponent<Unity.Netcode.NetworkObject>();
        go.AddComponent<NetSailor>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    // A motion out of a model file.
    static AnimationClip Clip(string path)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is AnimationClip clip && !clip.name.StartsWith("__preview__")) return clip;
        return null;
    }

    static Boat MakeBoat(BoatDesign design, Vector3 at, Material hull, Material sail, Material trim, Material rope, Material water, Material mask)
    {
        var go = new GameObject(design.name);
        go.transform.position = at;
        go.AddComponent<Rigidbody>();
        go.AddComponent<Hull>();
        var boat = go.AddComponent<Boat>();
        boat.design = design;
        boat.hullMaterial = hull;
        boat.sailMaterial = sail;
        boat.trimMaterial = trim;
        boat.ropeMaterial = rope;
        boat.waterMaterial = water;
        boat.maskMaterial = mask;
        return boat;
    }

    static BoatDesign Named(BoatDesign d, string name)
    {
        d.name = name;
        return d;
    }

    // One boat in the test, the raft, or all the designs.
    static readonly bool RaftOnly = true;
    const int OwnRaftsInScene = 5;

    // The clouds' own render pass (CloudFeature) on each URP renderer, once.
    static void EnsureCloudFeature()
    {
        // The sea shows what is behind it through the water: it needs the camera's picture of the solid
        // things and their depth (Sea.shader).
        foreach (var path in new[] { "Assets/Settings/PC_RPAsset.asset", "Assets/Settings/Mobile_RPAsset.asset" })
        {
            var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(path);
            if (asset == null) continue;
            asset.supportsCameraOpaqueTexture = true;
            asset.supportsCameraDepthTexture = true;
            // At full size: at half, a thing's edge under water is ragged.
            var so = new SerializedObject(asset);
            var down = so.FindProperty("m_OpaqueDownsampling");
            if (down != null)
            {
                down.intValue = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(asset);
        }
        foreach (var path in new[] { "Assets/Settings/PC_Renderer.asset", "Assets/Settings/Mobile_Renderer.asset" })
        {
            var data = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(path);
            if (data == null || data.rendererFeatures.Exists(f => f is CloudFeature)) continue;
            var feature = ScriptableObject.CreateInstance<CloudFeature>();
            feature.name = "Clouds";
            feature.shader = Shader.Find("Hidden/Boat/Cloud Pass");
            AssetDatabase.AddObjectToAsset(feature, data);
            data.rendererFeatures.Add(feature);
            data.SetDirty();
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
    }

    static Shader Lit() => Shader.Find("Universal Render Pipeline/Lit");

    static Shader Palm() => Shader.Find("Boat/Palm");

    // A material in the boat's folder, made or brought up to date.
    static Material Mat(string name, Shader shader, Color color, float smoothness = 0.3f, Texture2D texture = null)
    {
        string path = $"{Folder}/Materials/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
        }
        m.shader = shader;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", texture);
        EditorUtility.SetDirty(m);
        return m;
    }

    // A painted texture saved as a PNG in the boat's folder, repeating, and loaded back as the asset.
    static Texture2D Tex(Texture2D painted, bool clampUp = false)
    {
        string path = $"{Folder}/Textures/{painted.name}.png";
        System.IO.File.WriteAllBytes(path, painted.EncodeToPNG());
        Object.DestroyImmediate(painted);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        if (clampUp) importer.wrapModeV = TextureWrapMode.Clamp;
        importer.anisoLevel = 4;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }
}
