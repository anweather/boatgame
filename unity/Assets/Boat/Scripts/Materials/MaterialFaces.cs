using System.Collections.Generic;
using UnityEngine;

// The material library's face (M02, round 2 of docs/design/studies/materials/; as WaterFaces is the hull's water): what a module asks of the library, and all it asks: the material a building kit look is drawn with, in an island's people's theme and wet below the tide line or dry (For), and every material the library has handed out (Made); since M04 a look's material for a city (Averaging: its colour so it averages a city look's own over its painting, measured side by side texels; Coloured: in a colour of the city's own, drawn from both sides if asked), each made new for its caller to keep; since C109 the one shared material of a part a city's kit does not have (Missing: magenta checked with black). The library fills it once the game's assemblies load, after the face's reset and before any scene, and in the Editor as it loads (MaterialLibrary.Fill); read unfilled it throws naming its filler. A library missing from the scene answers no material, as the kit did.
public static class MaterialFaces
{
    static IMaterials materials;

    public static bool Filled => materials != null;

    public static void Fill(IMaterials materials) => MaterialFaces.materials = materials ?? throw new System.ArgumentNullException(nameof(materials));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => materials = null;

    public static IMaterials Materials => materials ?? throw new System.InvalidOperationException("MaterialFaces.Materials is read before the library filled it (Materials/MaterialLibrary.Fill); a test that reset the faces fills them again");
}

public interface IMaterials
{
    Material For(KitLook look, KitTheme theme, bool wet);

    Material Averaging(KitLook look, Color average, int side, string name);

    Material Averaging(KitLook look, Texture painting, Color average, int side, string name);

    Material Coloured(KitLook look, Color? colour, bool bothSides, string name);

    Material Missing { get; }

    IEnumerable<Material> Made { get; }
}
