using UnityEngine;

// The material library's swatches (M01, round 1 of docs/design/studies/materials/): every substance's look defined once, the building kit's numbers as they were in its scene part (BuildingKitPart), and the layers over them as sums: a kind's tint, wood's forms (a plank, a pole, a log in its bark) and its variants (worn, fresh, sealed, tarred, weathered: a log left bare to sun and rain, silver-grey). Of(substance, kind, form, variant) lays them in that order; a form or variant a substance has no layer for leaves it as it is. Missing (C109): no substance, the look of a part a city's kit does not have yet, magenta checked with black every MissingCheck metres, glowing at MissingGlow, so it is seen at a glance from 300 m.
public static class Swatches
{
    public const float MissingCheck = 0.5f, MissingGlow = 0.5f;
    public static readonly Swatch Missing = new(new Color(1f, 0f, 1f), 0f, PaintRecipe.Checker);

    public static Swatch Base(Substance s) => s switch
    {
        Substance.Wood => new Swatch(new Color(0.5f, 0.42f, 0.32f), 0.1f, PaintRecipe.Planks, 5),
        Substance.Straw => new Swatch(new Color(0.74f, 0.62f, 0.36f), 0.02f, PaintRecipe.Bark),
        Substance.Reed => new Swatch(new Color(0.6f, 0.5f, 0.33f), 0.05f, PaintRecipe.Cloth),
        Substance.Rope => new Swatch(new Color(0.5f, 0.38f, 0.24f), 0.02f, PaintRecipe.Bark),
        Substance.Cloth => new Swatch(new Color(0.93f, 0.87f, 0.74f), 0.05f, PaintRecipe.Cloth, twoSided: true),
        Substance.Stone => new Swatch(new Color(0.38f, 0.37f, 0.35f), 0.1f),
        Substance.Shell => new Swatch(new Color(0.93f, 0.88f, 0.8f), 0.3f),
        Substance.Earth => new Swatch(new Color(0.6f, 0.5f, 0.36f), 0.02f),
        Substance.Resin => new Swatch(new Color(0.78f, 0.45f, 0.08f), 0.6f),
        Substance.Leaf => new Swatch(new Color(0.2f, 0.38f, 0.13f), 0.25f),
        Substance.Skin => new Swatch(new Color(0.55f, 0.38f, 0.26f), 0.05f),
        Substance.Bone => new Swatch(new Color(0.86f, 0.84f, 0.76f), 0.05f),
        Substance.Hair => new Swatch(new Color(0.09f, 0.08f, 0.075f), 0.05f),
        Substance.Fish => new Swatch(new Color(0.86f, 0.88f, 0.88f), 0.4f, PaintRecipe.Scales),
        _ => new Swatch(new Color(0.07f, 0.055f, 0.04f), 0f),
    };

    public static SwatchLayer FormOf(Substance s, SwatchForm form) => (s, form) switch
    {
        (Substance.Wood, SwatchForm.Pole) => new SwatchLayer(new TintRatio(1.1, 1.0476191, 1), 0.1f, PaintRecipe.Grain, 3),
        (Substance.Wood, SwatchForm.Bark) => new SwatchLayer(new TintRatio(0.84, 0.78571434, 0.75), 0.05f, PaintRecipe.Bark, 0),
        _ => SwatchLayer.None,
    };

    public static SwatchLayer VariantOf(Substance s, SwatchVariant variant) => (s, variant) switch
    {
        (Substance.Wood, SwatchVariant.Worn) => new SwatchLayer(new TintRatio(1.12, 1.1666667, 1.25000005), 0.08f, PaintRecipe.DockPlanks, 16, 6f),
        (Substance.Wood, SwatchVariant.Tarred) => new SwatchLayer(new TintRatio(0.44, 0.3809524, 0.328125), 0.22f, PaintRecipe.HullPlanks, 16, 6f),
        (Substance.Wood, SwatchVariant.Adzed) => new SwatchLayer(new TintRatio(0.88, 0.80952384, 0.75), 0.06f, PaintRecipe.Adzed, 0, 2f),
        (Substance.Wood, SwatchVariant.Weathered) => new SwatchLayer(new TintRatio(1.11904762, 1.3787879, 1.75), 0.06f),
        (Substance.Fish, SwatchVariant.Fresh) => new SwatchLayer(TintRatio.Same, 0.7f),
        (Substance.Fish, SwatchVariant.Worn) => new SwatchLayer(new TintRatio(0.9, 0.9, 0.88), 0.12f),
        (Substance.Wood, SwatchVariant.Sealed) => new SwatchLayer(new TintRatio(0.58181816, 0.38636364, 0.1875), 0.35f),
        _ => SwatchLayer.None,
    };

    public static Swatch Of(Substance s, SubstanceKind kind = null, SwatchForm form = SwatchForm.Plank, SwatchVariant variant = SwatchVariant.Plain)
    {
        if (kind != null && kind.family != s) throw new System.ArgumentException($"{kind} is not a kind of {s}");
        var swatch = Base(s);
        if (kind != null) swatch = swatch.Under(new SwatchLayer(kind.tint));
        swatch = swatch.Under(FormOf(s, form));
        if (kind != null && form == SwatchForm.Bark) swatch = swatch.Under(new SwatchLayer(kind.bark));
        return swatch.Under(VariantOf(s, variant));
    }

    public static Swatch Of(SubstanceKind kind, SwatchForm form = SwatchForm.Plank, SwatchVariant variant = SwatchVariant.Plain) => Of(kind.family, kind, form, variant);
}
