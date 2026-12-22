// The sky's scene part (R02): the sun, the sky from the seed (Sky) with its lightning and thunder (D11), the skybox, the ambient light and the fog the sky sets from the air as the sun moves.
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static SceneKit;

public class SkyPart : ScenePart
{
    public override int Order => 200;

    public override void Lay(SceneBuild scene)
    {
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        sun.color = new Color(1f, 0.95f, 0.86f);
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(28f, -35f, 0f);
        RenderSettings.sun = sun;
        var skyMat = Mat("Sky", Shader.Find("Boat/Sky"), Color.white);
        var sky = new GameObject("Sky").AddComponent<Sky>();
        sky.material = skyMat;
        sky.ambientCompute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Scripts/Sky/Shaders/SkyAmbient.compute");
        sky.fogWall = Shader.Find("Boat/Fog Wall");
        sky.skyTable = Shader.Find("Hidden/Boat/Sky Table");
        sky.gameObject.AddComponent<Lightning>().boltShader = Shader.Find("Boat/Bolt");
        sky.sun = sun;
        RenderSettings.skybox = skyMat;
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = Air.Clear;
        RenderSettings.fogColor = new Color(0.66f, 0.77f, 0.88f);
    }
}
