using UnityEngine;

// The building kit's looks and themes (B223; GLOSSARY: building kit), as numbers: the few looks every built thing is made of (worn and fresh plank, a log with its bark, a pole without, coir rope, thatch, a woven mat, stone, cloth, wood sealed dark with resin, the dark of a doorway, a sail's cloth, a lump of resin, a bundle of flax, a shell, trodden earth and a hull's tarred planks, B302), how many planks run across each wooden look's painting, one a strip, and how long a painted plank is (Strips, PlankLength: a plank takes one strip along its length, as the dock's planks do), and each island's people's theme as a tint over them (the home village's pale weathered wood, coral stone, palm thatch and coir rope as the looks are painted; the forest island's dark wood, basalt and bark), so a later island adds a palette, not new parts. Wet below the tide line. In the material library since M01: each look is a substance in a form and a variant (SwatchOf, the library's Swatches), its strips and plank length its swatch's; BuildingKit makes the materials; KitTests and SwatchTests (core) prove it.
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

    static readonly Swatch[] Kit = Painted();

    static Swatch[] Painted()
    {
        var all = new Swatch[Looks];
        for (int i = 0; i < Looks; i++) all[i] = Made((KitLook)i);
        return all;
    }

    public static Swatch SwatchOf(KitLook look) => Kit[(int)look];

    static Swatch Made(KitLook look) => look switch
    {
        KitLook.WornPlank => Swatches.Of(Substance.Wood, null, SwatchForm.Plank, SwatchVariant.Worn),
        KitLook.FreshPlank => Swatches.Of(Substance.Wood, null, SwatchForm.Plank, SwatchVariant.Fresh),
        KitLook.Log => Swatches.Of(Substance.Wood, null, SwatchForm.Bark),
        KitLook.Pole => Swatches.Of(Substance.Wood, null, SwatchForm.Pole),
        KitLook.Sealed => Swatches.Of(Substance.Wood, null, SwatchForm.Pole, SwatchVariant.Sealed),
        KitLook.Tarred => Swatches.Of(Substance.Wood, null, SwatchForm.Plank, SwatchVariant.Tarred),
        KitLook.Rope => Swatches.Of(Substance.Rope),
        KitLook.Thatch => Swatches.Of(Substance.Straw),
        KitLook.Mat => Swatches.Of(Substance.Reed),
        KitLook.Stone => Swatches.Of(Substance.Stone),
        KitLook.Cloth => Swatches.Of(Substance.Cloth),
        KitLook.Sail => Swatches.Of(Substance.Cloth),
        KitLook.Resin => Swatches.Of(Substance.Resin),
        KitLook.Flax => Swatches.Of(Substance.Leaf),
        KitLook.Shell => Swatches.Of(Substance.Shell),
        KitLook.Earth => Swatches.Of(Substance.Earth),
        _ => Swatches.Of(Substance.Opening),
    };

    public static int Strips(KitLook look) => SwatchOf(look).strips;

    public static float PlankLength(KitLook look) => SwatchOf(look).plankLength;
}
