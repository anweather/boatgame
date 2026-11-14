using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Builds the sailing test scene (U1: the water and the boats for real): the open sea, the test island
// with its reef, lagoon and rocks, and the three boats (log raft, dugout canoe, longship) side by side
// at the start, a few hundred metres off the reef. Scenes are made by builder scripts, never edited
// by hand (D1); run Boat > Build Sailing Test after changing this.
public static class SailingTestBuilder
{
    const string Folder = "Assets/Boat";
    const string ScenePath = Folder + "/Scenes/SailingTest.unity";

    [MenuItem("Boat/Build Sailing Test")]
    public static void Build()
    {
        EnsureFolder(Folder + "/Scenes");
        EnsureFolder(Folder + "/Materials");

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
        RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0011f;
        RenderSettings.fogColor = new Color(0.62f, 0.72f, 0.8f);

        // The sea and the ground under it.
        var seaMat = Mat("Sea", Shader.Find("Boat/Sea"), Color.white);
        var sea = new GameObject("Sea").AddComponent<Sea>();
        sea.material = seaMat;
        var bed = new GameObject("Sea bed").AddComponent<SeaBed>();
        bed.material = Mat("Sand", Lit(), new Color(0.76f, 0.69f, 0.52f), smoothness: 0.1f);

        // The boats, side by side, bows toward the island.
        var wood = Mat("Wood", Lit(), new Color(0.45f, 0.3f, 0.18f), smoothness: 0.25f);
        var darkWood = Mat("Dark wood", Lit(), new Color(0.26f, 0.17f, 0.1f), smoothness: 0.2f);
        var cloth = Mat("Sail cloth", Lit(), new Color(0.86f, 0.8f, 0.66f), smoothness: 0.05f);
        cloth.SetFloat("_Cull", 0f); // both sides
        var bilge = Mat("Bilge water", Lit(), new Color(0.12f, 0.22f, 0.22f), smoothness: 0.9f);
        var mask = Mat("Hull mask", Shader.Find("Boat/Hull Mask"), Color.white);
        var boats = new[]
        {
            MakeBoat(BoatDesign.Canoe, new Vector3(0f, 0f, 0f), wood, cloth, darkWood, bilge, mask),
            MakeBoat(BoatDesign.Raft, new Vector3(-22f, 0f, -4f), wood, cloth, darkWood, bilge, mask),
            MakeBoat(BoatDesign.Longship, new Vector3(28f, 0f, -8f), darkWood, cloth, wood, bilge, mask),
        };

        var helmGo = new GameObject("Helm");
        var helm = helmGo.AddComponent<Helm>();
        helm.boats = boats;
        helmGo.AddComponent<HelmHud>().helm = helm;

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 8000f;
        camGo.AddComponent<AudioListener>();
        var overview = camGo.AddComponent<BoatCamera>();
        overview.helm = helm;
        camGo.transform.SetPositionAndRotation(new Vector3(0f, 5f, -16f), Quaternion.Euler(12f, 0f, 0f));

        // The player aboard the canoe with two hands (D7).
        var sailor = new GameObject("Sailor").AddComponent<Sailor>();
        sailor.view = cam;
        sailor.boat = boats[0];
        sailor.handMaterial = Mat("Skin", Lit(), new Color(0.78f, 0.58f, 0.44f), smoothness: 0.3f);
        helm.sailor = sailor;
        helm.overview = overview;
        helm.aboard = true;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log($"Built {ScenePath}");
    }

    static Boat MakeBoat(BoatDesign design, Vector3 at, Material hull, Material sail, Material trim, Material water, Material mask)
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
        boat.waterMaterial = water;
        boat.maskMaterial = mask;
        return boat;
    }

    static Shader Lit() => Shader.Find("Universal Render Pipeline/Lit");

    // A material in the boat's folder, made or brought up to date.
    static Material Mat(string name, Shader shader, Color color, float smoothness = 0.3f)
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
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(m);
        return m;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }
}
