// The players' body's scene part (R02): the 5e game's robot (Unity's Starter Assets) where it has been copied in (it is not ours to keep in git); without it a plain body of limbs is drawn.
using UnityEditor;
using UnityEngine;
using static SceneKit;

public class RobotKitPart : ScenePart
{
    public override int Order => 1000;

    const string Figure = "Assets/Starter Assets/Runtime/ThirdPersonController/Character", People = "Assets/Boat/People";

    public override void Lay(SceneBuild scene)
    {
        var looks = scene.Get<MaterialLibrary>("materials").looks;
        var kit = new GameObject("Robot kit").AddComponent<RobotKit>();
        kit.figure = AssetDatabase.LoadAssetAtPath<GameObject>(Figure + "/Models/Armature.fbx");
        kit.idle = Clip(Figure + "/Animations/Stand--Idle.anim.fbx");
        kit.walk = Clip(Figure + "/Animations/Locomotion--Walk_N.anim.fbx");
        kit.run = Clip(Figure + "/Animations/Locomotion--Run_N.anim.fbx");
        kit.cloth = looks[(int)KitLook.Cloth];
        kit.straw = looks[(int)KitLook.Thatch];
        kit.man = AssetDatabase.LoadAssetAtPath<GameObject>(People + "/man.fbx");
        kit.woman = AssetDatabase.LoadAssetAtPath<GameObject>(People + "/woman.fbx");
        kit.manColours = AssetDatabase.LoadAssetAtPath<Texture2D>(People + "/man.png");
        kit.womanColours = AssetDatabase.LoadAssetAtPath<Texture2D>(People + "/woman.png");
        if (!kit.Whole) Debug.LogWarning("No robot figure in " + Figure + ": players get the plain body.");
    }
}
