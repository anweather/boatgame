using UnityEngine;

// A substance's look as numbers (the material library, M01; GLOSSARY: swatch): its colour, its gloss, the recipe its texture is painted by (Paint), the planks its painting holds across, one a strip, and how long a painted plank is, and whether both its faces are drawn; and a layer over a swatch (a kind, a form, a variant, a theme), which changes only what it sets.
public enum PaintRecipe { None, Planks, DockPlanks, Grain, HullPlanks, Bark, Cloth, Checker, Adzed, Scales }

public enum SwatchForm { Plank, Pole, Bark }

public enum SwatchVariant { Plain, Fresh, Worn, Sealed, Tarred, Adzed, Weathered }

public readonly struct Swatch
{
    public const float PlankLength = 3f;

    public readonly Color colour;
    public readonly float gloss;
    public readonly PaintRecipe paint;
    public readonly int strips;
    public readonly float plankLength;
    public readonly bool twoSided;

    public Swatch(Color colour, float gloss, PaintRecipe paint = PaintRecipe.None, int strips = 0, float plankLength = PlankLength, bool twoSided = false)
    {
        this.colour = colour;
        this.gloss = gloss;
        this.paint = paint;
        this.strips = strips;
        this.plankLength = plankLength;
        this.twoSided = twoSided;
    }

    public Swatch Under(SwatchLayer layer) => new(
        layer.ratio.Over(colour),
        layer.gloss ?? gloss,
        layer.paint ?? paint,
        layer.strips ?? strips,
        layer.plankLength ?? plankLength,
        twoSided);
}

public readonly struct SwatchLayer
{
    public readonly TintRatio ratio;
    public readonly float? gloss;
    public readonly PaintRecipe? paint;
    public readonly int? strips;
    public readonly float? plankLength;

    public SwatchLayer(TintRatio ratio, float? gloss = null, PaintRecipe? paint = null, int? strips = null, float? plankLength = null)
    {
        this.ratio = ratio;
        this.gloss = gloss;
        this.paint = paint;
        this.strips = strips;
        this.plankLength = plankLength;
    }

    public static readonly SwatchLayer None = new(TintRatio.Same);
}
