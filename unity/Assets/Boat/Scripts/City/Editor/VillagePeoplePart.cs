// The home village's people's scene part (#149; City/Game/VillagePeople, off without -people): an object holding who there is, their moves, the far and the near figures (Assets/Boat/People) and the looks they are drawn with.
using System.Linq;
using UnityEditor;
using UnityEngine;

public class VillagePeoplePart : ScenePart
{
    public override int Order => 1410;

    const string People = "Assets/Boat/People";

    public override void Lay(SceneBuild scene)
    {
        var people = new GameObject("Village people").AddComponent<VillagePeople>();
        people.rows = Text("people.txt");
        people.parts = Text("parts.txt");
        people.bodies = Text("bodies.txt");
        people.moves = All("Moves");
        people.crowd = All("Crowd");
        people.whole = All("Whole");
        people.crowdLook = Shader.Find("Boat/Crowd Person");
        people.wholeLook = SceneKit.Mat("Villager", Shader.Find("Universal Render Pipeline/Lit"), Color.white);
        people.wholeLook.SetFloat("_Smoothness", 0.16f);
        people.talkLetters = SceneKit.Mat("Talk letters", Shader.Find("Boat/WordsInAir"), Color.white);
    }

    static TextAsset Text(string file) => AssetDatabase.LoadAssetAtPath<TextAsset>(People + "/" + file);

    static TextAsset[] All(string folder) => AssetDatabase.FindAssets("t:TextAsset", new[] { People + "/" + folder }).Select(AssetDatabase.GUIDToAssetPath).Where(p => p.EndsWith(".bytes")).OrderBy(p => p, System.StringComparer.Ordinal).Select(AssetDatabase.LoadAssetAtPath<TextAsset>).ToArray();
}
