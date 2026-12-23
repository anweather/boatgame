// The legends' scene part (K44, #1634): the island of dinosaurs' drawer with its one material, laid in the scene so its shader is in every build; it draws only with -dinosaurs.
using UnityEngine;
using static SceneKit;

public class LegendPart : ScenePart
{
    public override int Order => 410;

    public override void Lay(SceneBuild scene) => new GameObject("Dinosaurs").AddComponent<Dinosaurs>().material = Mat("Beast", Shader.Find("Boat/Beast"), Color.white);
}
