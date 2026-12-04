using UnityEditor;
// The building kit's scene part (R02, D18): the kit's looks, the materials every built thing is made from, and what the kit carries so a build has it (the patches' compute shader, the chart's shader); laid before the village, the boats and the city, which take it (scene "kit").
using UnityEngine;
using static SceneKit;

public class BuildingKitPart : ScenePart
{
    public override int Order => 690;

    public override void Lay(SceneBuild scene)
    {
        var building = new GameObject("Building kit").AddComponent<BuildingKit>();
        building.looks = new Material[KitPalette.Looks];
        var grain = Tex(Paint.Grain()));
        building.patchCells = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Scripts/Land/Shaders/PatchCells.compute");
        building.chartSheet = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "/Scripts/Play/Shaders/ChartSheet.shader");
        building.looks[(int)KitLook.WornPlank] = Look(KitLook.WornPlank, "Dock planks", Tex(Paint.DockPlanks()));
        building.looks[(int)KitLook.FreshPlank] = Look(KitLook.FreshPlank, "Dock boards", Tex(Paint.Planks()));
        building.looks[(int)KitLook.Log] = Look(KitLook.Log, "Village bark", Tex(Paint.Bark()));
        building.looks[(int)KitLook.Pole] = Look(KitLook.Pole, "Kit pole", grain);
        building.looks[(int)KitLook.Rope] = Look(KitLook.Rope, "Coir rope", Tex(Paint.Bark()));
        building.looks[(int)KitLook.Thatch] = Look(KitLook.Thatch, "Thatch", Tex(Paint.Bark()));
        building.looks[(int)KitLook.Mat] = Look(KitLook.Mat, "Reed wall", Tex(Paint.Cloth()));
        building.looks[(int)KitLook.Stone] = Look(KitLook.Stone, "Hearth stone");
        var cloth = building.looks[(int)KitLook.Cloth] = Look(KitLook.Cloth, "Kit cloth", Tex(Paint.Cloth()));
        cloth.SetFloat("_Cull", 0f);
        building.looks[(int)KitLook.Sealed] = Look(KitLook.Sealed, "Sealed wood", grain);
        building.looks[(int)KitLook.Tarred] = Look(KitLook.Tarred, "Tarred planks", Tex(Paint.HullPlanks()));
        building.looks[(int)KitLook.Opening] = Look(KitLook.Opening, "Doorway");
        var sail = building.looks[(int)KitLook.Sail] = Mat("Kit sail", Shader.Find("Boat/Sail"), cloth.GetColor("_BaseColor"), smoothness: 0.05f, texture: cloth.GetTexture("_BaseMap") as Texture2D);
        sail.SetFloat("_Cull", 0f);
        building.looks[(int)KitLook.Resin] = Look(KitLook.Resin, "Kit resin");
        building.looks[(int)KitLook.Flax] = Look(KitLook.Flax, "Kit flax");
        building.looks[(int)KitLook.Shell] = Look(KitLook.Shell, "Kit shell");
        building.looks[(int)KitLook.Earth] = Look(KitLook.Earth, "Trodden earth");
        scene.Put("kit", building);
    }

    static Material Look(KitLook look, string name, Texture2D texture = null)
    {
        var swatch = KitPalette.SwatchOf(look);
        return Mat(name, Kit(), swatch.colour, smoothness: swatch.gloss, texture: texture);
    }
}
