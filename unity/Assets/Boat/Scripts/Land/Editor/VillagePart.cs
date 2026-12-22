// The village's scene part (R02, D6): the home village (huts, a fire and a dock on the home island's shore), made of the building kit's looks (the material library's, MaterialLibraryPart).
using UnityEngine;

public class VillagePart : ScenePart
{
    public override int Order => 700;

    public override void Lay(SceneBuild scene)
    {
        var library = scene.Get<MaterialLibrary>("materials");
        var village = new GameObject("Village").AddComponent<Village>();
        village.earth = library.looks[(int)KitLook.Earth];
        village.flame = Shader.Find("Boat/Flame");
        village.smoke = Shader.Find("Boat/Smoke");
        village.coals = Shader.Find("Boat/Coals");
    }
}
