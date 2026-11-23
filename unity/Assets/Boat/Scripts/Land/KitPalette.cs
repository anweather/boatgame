using UnityEngine;

// The building kit's looks and themes (B223; GLOSSARY: building kit), as numbers: the few looks every built thing is made of (worn and fresh plank, a log with its bark, a pole without, coir rope, thatch, a woven mat, stone, cloth, wood sealed dark with resin, the dark of a doorway, a sail's cloth, a lump of resin, a bundle of flax, a shell and trodden earth), and each island's people's theme as a tint over them (the home village's pale weathered wood, coral stone, palm thatch and coir rope as the looks are painted; the forest island's dark wood, basalt and bark), so a later island adds a palette, not new parts. Wet below the tide line. BuildingKit makes the materials; KitTests (core) proves it.
public enum KitLook { WornPlank, FreshPlank, Log, Pole, Rope, Thatch, Mat, Stone, Cloth, Sealed, Opening, Sail, Resin, Flax, Shell, Earth }

public enum KitTheme { Home, Forest }

public static class KitPalette
{
    public const float TideLine = 0.35f;
    public static readonly Color WetBy = new(0.42f, 0.45f, 0.42f, 1f);
    public static readonly int Looks = System.Enum.GetValues(typeof(KitLook)).Length;

    public static Color Tint(KitTheme theme, KitLook look)
    {
        if (theme == KitTheme.Home) return Color.white;
        switch (look)
        {
            case KitLook.WornPlank:
            case KitLook.FreshPlank:
            case KitLook.Pole: return new Color(0.58f, 0.52f, 0.5f, 1f);
            case KitLook.Log: return new Color(0.6f, 0.58f, 0.55f, 1f);
            case KitLook.Rope: return new Color(0.7f, 0.66f, 0.6f, 1f);
            case KitLook.Thatch: return new Color(0.55f, 0.5f, 0.42f, 1f);
            case KitLook.Mat: return new Color(0.7f, 0.65f, 0.58f, 1f);
            case KitLook.Stone: return new Color(0.5f, 0.52f, 0.56f, 1f);
            default: return Color.white;
        }
    }

    public static Color Of(Color painted, KitTheme theme, KitLook look, bool wet)
    {
        var t = Tint(theme, look);
        var w = wet ? WetBy : Color.white;
        return new Color(painted.r * t.r * w.r, painted.g * t.g * w.g, painted.b * t.b * w.b, painted.a);
    }

    public static bool Wet(float y) => y < TideLine;
}
