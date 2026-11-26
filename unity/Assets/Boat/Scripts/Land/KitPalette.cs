using UnityEngine;

// The building kit's looks and themes (B223; GLOSSARY: building kit), as numbers: the few looks every built thing is made of (worn and fresh plank, a log with its bark, a pole without, coir rope, thatch, a woven mat, stone, cloth, wood sealed dark with resin, the dark of a doorway, a sail's cloth, a lump of resin, a bundle of flax, a shell, trodden earth and a hull's tarred planks, B302), how many planks run across each wooden look's painting, one a strip, and how long a painted plank is (Strips, PlankLength: a plank takes one strip along its length, as the dock's planks do), and each island's people's theme as a tint over them (the home village's pale weathered wood, coral stone, palm thatch and coir rope as the looks are painted; the forest island's dark wood, basalt and bark), so a later island adds a palette, not new parts. Wet below the tide line. BuildingKit makes the materials; KitTests (core) proves it.
public enum KitLook { WornPlank, FreshPlank, Log, Pole, Rope, Thatch, Mat, Stone, Cloth, Sealed, Opening, Sail, Resin, Flax, Shell, Earth, Tarred }

public enum KitTheme { Home, Forest }

public static class KitPalette
{
    static readonly Color[] Dyes =
    {
        new Color(0.55f, 0.24f, 0.17f), new Color(0.22f, 0.31f, 0.42f), new Color(0.68f, 0.52f, 0.22f),
        new Color(0.27f, 0.38f, 0.28f), new Color(0.4f, 0.27f, 0.41f), new Color(0.8f, 0.76f, 0.66f),
    };

    public static Color Dye(int player) => Dyes[Mathf.Abs(player) % Dyes.Length];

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

    public const float StripFill = 0.9f;

    public static int Strips(KitLook look) => look switch
    {
        KitLook.WornPlank => 16,
        KitLook.Tarred => 16,
        KitLook.FreshPlank => 5,
        KitLook.Pole => 3,
        KitLook.Sealed => 3,
        _ => 0,
    };

    public static float PlankLength(KitLook look) => look == KitLook.WornPlank || look == KitLook.Tarred ? 6f : 3f;
}
