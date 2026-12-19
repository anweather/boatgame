using System.Collections.Generic;
using UnityEngine;

// The material library's Unity half (M02, round 2 of docs/design/studies/materials/): the building kit's looks as the scene's painted materials, one each, laid by the library's scene part (MaterialLibraryPart) from each look's swatch, and each look in a theme (KitPalette.Tint) or wet below the tide line made once from its painted one (For); and since M04 a look's material for a city, made new for its caller (Averaging: its colour divided by its painting's mean, so it averages the city look's colour, or over a painting the caller hands it, C149's plaited frond; Coloured: a colour of the city's own, both sides drawn if asked); and since C109 the one material of a part a city's kit does not have (Missing: Swatches.Missing's magenta over Paint's checker, glowing, made once from the stone's). It fills the materials' face (MaterialFaces) with the library in the open scene; a scene with none answers no material.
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
            if (missing != null) yield return missing;
        }
    }

    Material missing;

    public Material Missing => missing != null ? missing : missing = MadeMissing();

    Material MadeMissing()
    {
        var painted = For(KitLook.Stone);
        if (painted == null) return null;
        var checks = Paint.Checker();
        var m = new Material(painted) { name = "Missing (magenta and black)", hideFlags = HideFlags.DontSave };
        m.SetTexture("_BaseMap", checks);
        m.SetColor("_BaseColor", Swatches.Missing.colour);
        m.SetFloat("_Smoothness", Swatches.Missing.gloss);
        m.SetTexture("_EmissionMap", checks);
        m.SetColor("_EmissionColor", Swatches.Missing.colour * Swatches.MissingGlow);
        m.EnableKeyword("_EMISSION");
        return m;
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

    public Material Averaging(KitLook look, Color average, int side, string name)
    {
        var painted = For(look);
        if (painted == null) return null;
        var m = new Material(painted) { name = name };
        m.SetColor("_BaseColor", StandInLooks.Under(average, StandInLooks.MeanOf(painted.GetTexture("_BaseMap"), side)));
        return m;
    }

    public Material Averaging(KitLook look, Texture painting, Color average, int side, string name)
    {
        var painted = For(look);
        if (painted == null) return null;
        var m = new Material(painted) { name = name };
        m.SetTexture("_BaseMap", painting);
        m.SetTextureScale("_BaseMap", Vector2.one);
        m.SetTextureOffset("_BaseMap", Vector2.zero);
        m.SetColor("_BaseColor", StandInLooks.Under(average, StandInLooks.MeanOf(painting, side)));
        return m;
    }

    public Material Coloured(KitLook look, Color? colour, bool bothSides, string name)
    {
        var painted = For(look);
        if (painted == null) return null;
        var m = new Material(painted) { name = name };
        if (bothSides) m.SetFloat("_Cull", 0f);
        if (colour is { } c) m.SetColor("_BaseColor", c);
        return m;
    }

    sealed class InScene : IMaterials
    {
        public Material For(KitLook look, KitTheme theme, bool wet) => Found != null ? Found.For(look, theme, wet) : null;

        public Material Averaging(KitLook look, Color average, int side, string name) => Found != null ? Found.Averaging(look, average, side, name) : null;

        public Material Averaging(KitLook look, Texture painting, Color average, int side, string name) => Found != null ? Found.Averaging(look, painting, average, side, name) : null;

        public Material Coloured(KitLook look, Color? colour, bool bothSides, string name) => Found != null ? Found.Coloured(look, colour, bothSides, name) : null;

        public Material Missing => Found != null ? Found.Missing : null;

        public IEnumerable<Material> Made => Found != null ? Found.Made : System.Array.Empty<Material>();
    }
}
