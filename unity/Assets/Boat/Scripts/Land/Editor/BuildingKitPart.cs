using UnityEditor;
// The building kit's scene part (R02, D18): the kit, and what it carries so a build has it (the patches' compute shader, the chart's shader); its looks, the materials every built thing is made from, are the material library's (MaterialLibraryPart, M02); laid before the village, the boats and the city, which take it (scene "kit").
using UnityEngine;
using static SceneKit;

public class BuildingKitPart : ScenePart
{
    public override int Order => 690;

    public override void Lay(SceneBuild scene)
    {
        var building = new GameObject("Building kit").AddComponent<BuildingKit>();
        building.patchCells = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Scripts/Land/Shaders/PatchCells.compute");
        building.chartSheet = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "/Scripts/Play/Shaders/ChartSheet.shader");
        scene.Put("kit", building);
    }
}
