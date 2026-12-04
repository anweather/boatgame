using System.Collections.Generic;
using UnityEngine;

// The material library's face (M02, round 2 of docs/design/studies/materials/; as WaterFaces is the hull's water): what a module asks of the library, and all it asks: the material a building kit look is drawn with, in an island's people's theme and wet below the tide line or dry (For), and every material the library has handed out (Made). The library fills it once the game's assemblies load, after the face's reset and before any scene, and in the Editor as it loads (MaterialLibrary.Fill); read unfilled it throws naming its filler. A library missing from the scene answers no material, as the kit did.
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

    IEnumerable<Material> Made { get; }
}
