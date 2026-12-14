// The sea's scene part (R02): the sea and what works on it round the view (D12): the wake, the small waves, the foam that stays, the wet sand, the spray and rain, the clouds of spray and the cliffs' plumes. Its numbers are set on the material here, not left to the shader's defaults, as a material keeps the numbers it was first given.
using UnityEditor;
using UnityEngine;
using static SceneKit;

public class SeaPart : ScenePart
{
    public override int Order => 300;

    public override void Lay(SceneBuild scene)
    {
        var seaMat = Mat("Sea", Shader.Find("Boat/Sea"), Color.white);
        seaMat.SetFloat("_WaterBright", 1.1f);
        seaMat.SetFloat("_CrestBright", 1f);
        var sea = new GameObject("Sea").AddComponent<Sea>();
        sea.material = seaMat;
        sea.gameObject.AddComponent<Wake>().shader = Shader.Find("Hidden/Boat/Wake");
        var iceWall = sea.gameObject.AddComponent<IceWallDrawn>();
        iceWall.shader = Shader.Find("Boat/IceWall");
        iceWall.mistShader = Shader.Find("Boat/IceMist");
        iceWall.reflectShader = Shader.Find("Boat/IceReflect");
        iceWall.surgeShader = Shader.Find("Boat/IceSurge");
        sea.gameObject.AddComponent<IceDriftDrawn>().shader = Shader.Find("Boat/IceDrift");
        sea.gameObject.AddComponent<IceBrashDrawn>().shader = Shader.Find("Boat/IceBrash");
        sea.gameObject.AddComponent<SmallWaves>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Scripts/Sea/Shaders/SmallWaves.compute");
        sea.gameObject.AddComponent<SeaFoam>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Scripts/Sea/Shaders/SeaFoam.compute");
        sea.gameObject.AddComponent<WetSand>().compute = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Scripts/Sea/Shaders/WetSand.compute");
        sea.gameObject.AddComponent<Spray>().shader = Shader.Find("Boat/Spray");
        sea.gameObject.AddComponent<SprayClouds>().shader = Shader.Find("Boat/Spray");
        scene.Put("sea", sea);
    }
}
