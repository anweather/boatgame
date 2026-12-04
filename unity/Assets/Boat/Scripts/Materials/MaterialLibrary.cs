using System.Collections.Generic;
using UnityEngine;

// The material library's Unity half (M02, round 2 of docs/design/studies/materials/): the building kit's looks as the scene's painted materials, one each, laid by the library's scene part (MaterialLibraryPart) from each look's swatch, and each look in a theme (KitPalette.Tint) or wet below the tide line made once from its painted one (For). It fills the materials' face (MaterialFaces) with the library in the open scene; a scene with none answers no material.
public class MaterialLibrary : MonoBehaviour
{
    public Material[] looks = new Material[0];

    public static MaterialLibrary Instance { get; private set; }

    readonly Dictionary<(KitLook, KitTheme, bool), Material> made = new();

    public IEnumerable<Material> Made
    {
        get
        {
            foreach (var m in looks) if (m != null) yield return m;
            foreach (var m in made.Values) yield return m;
        }
    }

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    static MaterialLibrary Found => Instance != null ? Instance : Instance = FindFirstObjectByType<MaterialLibrary>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void Fill() => MaterialFaces.Fill(new InScene());

    public Material For(KitLook look, KitTheme theme = KitTheme.Home, bool wet = false)
    {
        int i = (int)look;
        var painted = i < looks.Length ? looks[i] : null;
        if (painted == null || theme == KitTheme.Home && !wet) return painted;
        if (made.TryGetValue((look, theme, wet), out var m)) return m;
        m = new Material(painted) { name = $"{painted.name}, {theme}{(wet ? ", wet" : "")}", hideFlags = HideFlags.DontSave };
        m.color = KitPalette.Of(painted.color, theme, look, wet);
        made[(look, theme, wet)] = m;
        return m;
    }

    sealed class InScene : IMaterials
    {
        public Material For(KitLook look, KitTheme theme, bool wet) => Found != null ? Found.For(look, theme, wet) : null;

        public IEnumerable<Material> Made => Found != null ? Found.Made : System.Array.Empty<Material>();
    }
}
