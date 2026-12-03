// The sand's scene part (R02): footprints, the soft sand's patch and the sandcastles.
using UnityEditor;
using UnityEngine;
using static SceneKit;

public class SandPart : ScenePart
{
    public override int Order => 500;

    public override void Lay(SceneBuild scene)
    {
        new GameObject("Footprints").AddComponent<Footprints>().shader = Shader.Find("Boat/Footprint");
        new GameObject("Soft sand").AddComponent<SandPatch>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Scripts/Land/Shaders/SandPatch.compute");
        new GameObject("Sandcastles").AddComponent<Sandcastles>().material = Mat("Heaped sand", Lit(), new Color(0.7f, 0.62f, 0.46f), smoothness: 0.08f);
    }
}
