using UnityEngine;

// The building kit's paints as the city's look draws with them (T111): the kit's materials by their look's name (KitLook's names: "Stone", "Thatch", "Earth" ...), copied in when a scene is laid (the city's scene part and the workbench's, from the scene's BuildingKit), so the city's look, an assembly of its own, never names the game's kit. Of(name) is the scene's one, found once.
public sealed class KitPaints : MonoBehaviour
{
    public string[] names = new string[0];
    public Material[] materials = new Material[0];

    static KitPaints found;

    public static KitPaints Found
    {
        get
        {
            if (found == null) found = FindFirstObjectByType<KitPaints>();
            return found;
        }
    }

    public static Material Of(string name)
    {
        var p = Found;
        if (p == null) return null;
        for (int i = 0; i < p.names.Length && i < p.materials.Length; i++)
            if (p.names[i] == name) return p.materials[i];
        return null;
    }
}
