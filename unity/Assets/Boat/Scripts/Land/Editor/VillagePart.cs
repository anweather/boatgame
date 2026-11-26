using UnityEditor;
// The village's scene part (R02, D6, D18): the home village (huts, a fire and a dock on the home island's shore) and the building kit's looks, the materials every built thing is made from.
using UnityEngine;
using static SceneKit;

public class VillagePart : ScenePart
{
    public override int Order => 700;

    public override void Lay(SceneBuild scene)
    {
        var village = new GameObject("Village").AddComponent<Village>();
        var building = new GameObject("Building kit").AddComponent<BuildingKit>();
        building.looks = new Material[KitPalette.Looks];
        var grain = Tex(Paint.Grain());
        building.patchCells = AssetDatabase.LoadAssetAtPath<ComputeShader>(Folder + "/Shaders/PatchCells.compute");
        building.chartSheet = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "/Shaders/ChartSheet.shader");
        building.looks[(int)KitLook.WornPlank] = Mat("Dock planks", Kit(), new Color(0.56f, 0.49f, 0.4f), smoothness: 0.08f, texture: Tex(Paint.DockPlanks()));
        building.looks[(int)KitLook.FreshPlank] = Mat("Dock boards", Kit(), new Color(0.5f, 0.42f, 0.32f), smoothness: 0.1f, texture: Tex(Paint.Planks()));
        building.looks[(int)KitLook.Log] = Mat("Village bark", Kit(), new Color(0.42f, 0.33f, 0.24f), smoothness: 0.05f, texture: Tex(Paint.Bark()));
        building.looks[(int)KitLook.Pole] = Mat("Kit pole", Kit(), new Color(0.55f, 0.44f, 0.32f), smoothness: 0.1f, texture: grain);
        building.looks[(int)KitLook.Rope] = Mat("Coir rope", Kit(), new Color(0.5f, 0.38f, 0.24f), smoothness: 0.02f, texture: Tex(Paint.Bark()));
        building.looks[(int)KitLook.Thatch] = Mat("Thatch", Kit(), new Color(0.74f, 0.62f, 0.36f), smoothness: 0.02f, texture: Tex(Paint.Bark()));
        building.looks[(int)KitLook.Mat] = Mat("Reed wall", Kit(), new Color(0.6f, 0.5f, 0.33f), smoothness: 0.05f, texture: Tex(Paint.Cloth()));
        building.looks[(int)KitLook.Stone] = Mat("Hearth stone", Kit(), new Color(0.38f, 0.37f, 0.35f), smoothness: 0.1f);
        var cloth = building.looks[(int)KitLook.Cloth] = Mat("Kit cloth", Kit(), new Color(0.93f, 0.87f, 0.74f), smoothness: 0.05f, texture: Tex(Paint.Cloth()));
        cloth.SetFloat("_Cull", 0f);
        building.looks[(int)KitLook.Sealed] = Mat("Sealed wood", Kit(), new Color(0.32f, 0.17f, 0.06f), smoothness: 0.35f, texture: grain);
        building.looks[(int)KitLook.Tarred] = Mat("Tarred planks", Kit(), new Color(0.3f, 0.12f, 0.06f), smoothness: 0.28f, texture: Tex(Paint.HullPlanks()));
        building.looks[(int)KitLook.Opening] = Mat("Doorway", Kit(), new Color(0.07f, 0.055f, 0.04f), smoothness: 0f);
        var sail = building.looks[(int)KitLook.Sail] = Mat("Kit sail", Shader.Find("Boat/Sail"), cloth.GetColor("_BaseColor"), smoothness: 0.05f, texture: cloth.GetTexture("_BaseMap") as Texture2D);
        sail.SetFloat("_Cull", 0f);
        building.looks[(int)KitLook.Resin] = Mat("Kit resin", Kit(), new Color(0.78f, 0.45f, 0.08f), smoothness: 0.6f);
        building.looks[(int)KitLook.Flax] = Mat("Kit flax", Kit(), new Color(0.2f, 0.38f, 0.13f), smoothness: 0.25f);
        building.looks[(int)KitLook.Shell] = Mat("Kit shell", Kit(), new Color(0.93f, 0.88f, 0.8f), smoothness: 0.3f);
        village.earth = building.looks[(int)KitLook.Earth] = Mat("Trodden earth", Kit(), new Color(0.6f, 0.5f, 0.36f), smoothness: 0.02f);
        village.flame = Shader.Find("Boat/Flame");
        village.smoke = Shader.Find("Boat/Smoke");
        scene.Put("kit", building);
    }
}
