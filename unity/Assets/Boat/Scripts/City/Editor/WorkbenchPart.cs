// The city's workbench (T111, the user: "a dedicated scene per building type"): a scene to look at one kind of a city's things alone, laid only into ModuleScenes' "CityWorkbench" beside the building kit's looks (MaterialLibraryPart): a sun as the game's by day (from the south-east, 50 degrees up, warm white) and the sky's light round it, a bare pad of 60 by 40 m in a mid grey, a figure 1.8 m high at its corner for scale, a camera (Workbench camera) the tools aim, and the kit's paints for the city's look (KitPaints, Paints: the building kit's looks by their names). No sea, sky, weather, islands, boats, player or net: tools/measure/city/kit.mjs draws a kind here in the Editor, without Play mode.
using UnityEngine;

public class WorkbenchPart : ScenePart
{
    public const string CameraName = "Workbench camera", PadName = "Workbench pad";
    public const float PadWide = 60f, PadDeep = 40f, FigureHigh = 1.8f;

    public override int Order => 1400;

    public override bool Wanted => false;

    public static void Paints(GameObject on)
    {
        var kit = Object.FindFirstObjectByType<MaterialLibrary>();
        var paints = on.AddComponent<KitPaints>();
        var names = System.Enum.GetNames(typeof(KitLook));
        paints.names = names;
        paints.materials = new Material[names.Length];
        for (int i = 0; i < names.Length; i++) paints.materials[i] = kit != null && i < kit.looks.Length ? kit.looks[i] : null;
    }

    public override void Lay(SceneBuild scene)
    {
        var bench = new GameObject("Workbench");
        Paints(bench);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.96f, 0.88f);
        sun.intensity = 1.6f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(50f, -40f, 0f);
        RenderSettings.sun = sun;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.7f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.55f, 0.56f, 0.55f);
        RenderSettings.ambientGroundColor = new Color(0.35f, 0.33f, 0.3f);
        var pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pad.name = PadName;
        pad.transform.position = new Vector3(PadWide * 0.5f - 10f, -0.1f, PadDeep * 0.5f - 10f);
        pad.transform.localScale = new Vector3(PadWide, 0.2f, PadDeep);
        pad.GetComponent<MeshRenderer>().sharedMaterial = SceneKit.Mat("Workbench pad", Shader.Find("Universal Render Pipeline/Lit"), new Color(0.5f, 0.5f, 0.49f));
        var figure = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        figure.name = "Figure, 1.8 m";
        figure.transform.position = new Vector3(-3f, FigureHigh * 0.5f, -3f);
        figure.transform.localScale = new Vector3(0.45f, FigureHigh * 0.5f, 0.45f);
        figure.GetComponent<MeshRenderer>().sharedMaterial = SceneKit.Mat("Workbench figure", Shader.Find("Universal Render Pipeline/Lit"), new Color(0.75f, 0.35f, 0.2f));
        var cam = new GameObject(CameraName).AddComponent<Camera>();
        cam.transform.SetPositionAndRotation(new Vector3(5f, 6f, -18f), Quaternion.LookRotation(new Vector3(0f, -0.25f, 1f)));
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.72f, 0.78f, 0.84f);
        cam.fieldOfView = 40f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 1000f;
    }
}
