// The test ground's scene (C143, the user 2026-12-08: one quarter made right first on made ground, no seed): laid only into ModuleScenes' "CityTestGround", beside the building kit's looks: the hand-shaped ground (TestGround, drawn by TestGroundDrawn in its own material, Boat/Test ground) in grass, earth and a river bed, its stones and tufts (TestGroundScattered), grass blades round the camera (TestGroundGrass), the river's water a still plane at its level in its own shader (Boat/Test ground water: rippled, turbid, deeper darker), a sun and the procedural sky held at noon (TestGroundSky), a figure 1.8 m high on the flat by the river bend for scale, and a camera (Test ground camera) the tools aim. No sea, weather, islands, boats, player or net: tools/measure/city/ground.mjs pictures it in the Editor, without Play mode.
using UnityEngine;

public class TestGroundPart : ScenePart
{
    public const string CameraName = "Test ground camera", GroundName = "Test ground", WaterName = "Test ground water", FigureName = "Figure, 1.8 m", ScatteredName = "Test ground stones and tufts", GrassName = "Test ground grass", ShaderName = "Boat/Test ground", WaterShaderName = "Boat/Test ground water";
    public const float FigureHigh = 1.8f;
    public static readonly Vector2 FigureAt = new(230f, 192f);

    public override int Order => 1400;

    public override bool Wanted => false;

    public override void Lay(SceneBuild scene)
    {
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Soft;
        RenderSettings.sun = sun;
        RenderSettings.skybox = SceneKit.Mat("Test ground sky", Shader.Find("Skybox/Procedural"), Color.white);
        var ground = new GameObject(GroundName, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
        var shader = Shader.Find(ShaderName);
        ground.GetComponent<MeshRenderer>().sharedMaterial = SceneKit.Mat("Test ground", shader, Color.white, 0.08f);
        ground.AddComponent<TestGroundDrawn>();
        var scattered = new GameObject(ScatteredName).AddComponent<TestGroundScattered>();
        scattered.stones = SceneKit.Mat("Test ground stones", shader, Color.white, 0.12f);
        scattered.stones.SetFloat("_Glow", 0f);
        scattered.stones.SetFloat("_Grain", 0.7f);
        scattered.tufts = SceneKit.Mat("Test ground tufts", shader, Color.white, 0.05f);
        scattered.tufts.SetFloat("_Cull", 0f);
        scattered.tufts.SetFloat("_Grain", 0f);
        scattered.tufts.SetFloat("_Glow", 1.2f);
        UnityEditor.EditorUtility.SetDirty(scattered.stones);
        scattered.bark = SceneKit.Mat("Test ground bark", shader, Color.white, 0.04f);
        scattered.bark.SetFloat("_Glow", 0f);
        scattered.bark.SetFloat("_Grain", 0.6f);
        UnityEditor.EditorUtility.SetDirty(scattered.tufts);
        UnityEditor.EditorUtility.SetDirty(scattered.bark);
        scattered.Draw();
        var grass = new GameObject(GrassName).AddComponent<TestGroundGrass>();
        grass.blades = SceneKit.Mat("Test ground blades", shader, Color.white, 0.05f);
        grass.blades.SetFloat("_Cull", 0f);
        grass.blades.SetFloat("_Grain", 0f);
        grass.blades.SetFloat("_Glow", 1.2f);
        UnityEditor.EditorUtility.SetDirty(grass.blades);
        float across = TestGround.Size + 2f * TestGroundDrawn.Beyond;
        var water = GameObject.CreatePrimitive(PrimitiveType.Quad);
        water.name = WaterName;
        Object.DestroyImmediate(water.GetComponent<Collider>());
        water.transform.SetPositionAndRotation(new Vector3(TestGround.Size * 0.5f, TestGround.Water, TestGround.Size * 0.5f), Quaternion.Euler(90f, 0f, 0f));
        water.transform.localScale = new Vector3(across, across, 1f);
        water.GetComponent<MeshRenderer>().sharedMaterial = SceneKit.Mat("Test ground water", Shader.Find(WaterShaderName), new Color(0.13f, 0.22f, 0.22f));
        var drawn = ground.GetComponent<TestGroundDrawn>();
        drawn.water = water.GetComponent<MeshRenderer>().sharedMaterial;
        drawn.Draw();
        var figure = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        figure.name = FigureName;
        Object.DestroyImmediate(figure.GetComponent<Collider>());
        figure.transform.position = new Vector3(FigureAt.x, TestGround.Height(FigureAt.x, FigureAt.y) + FigureHigh * 0.5f, FigureAt.y);
        figure.transform.localScale = new Vector3(0.45f, FigureHigh * 0.5f, 0.45f);
        figure.GetComponent<MeshRenderer>().sharedMaterial = SceneKit.Mat("Workbench figure", SceneKit.Lit(), new Color(0.75f, 0.35f, 0.2f));
        var cam = new GameObject(CameraName).AddComponent<Camera>();
        var eye = new Vector3(200f, TestGround.Height(200f, 120f) + 1.7f, 120f);
        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(new Vector3(230f, eye.y, 260f) - eye));
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 50f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 4000f;
        TestGroundSky.Hold(TestGroundLight.Noon, cam.transform.forward);
    }
}
