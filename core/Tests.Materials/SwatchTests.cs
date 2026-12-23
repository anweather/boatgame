using NUnit.Framework;
using UnityEngine;

// The material library's swatches (M01; people's skin and bone, M03; people's hair and darker skin, and a kit look in a kind, M04): every building kit look's colour, gloss, painting, strips and plank length from the library are the numbers the kit's scene part wrote before (BuildingKitPart at origin/develop db9a146, kept here word for word), bit for bit; each kind lands its own tone on its family exactly; a kind, a form and a variant are layers over their substance, so a kind's worn plank is its plank worn; and a kind belongs to its family.
public class SwatchTests
{
    static readonly (KitLook look, float r, float g, float b, float gloss, PaintRecipe paint, int strips, float length)[] Today =
    {
        (KitLook.WornPlank, 0.56f, 0.49f, 0.4f, 0.08f, PaintRecipe.DockPlanks, 16, 6f),
        (KitLook.FreshPlank, 0.5f, 0.42f, 0.32f, 0.1f, PaintRecipe.Planks, 5, 3f),
        (KitLook.Log, 0.42f, 0.33f, 0.24f, 0.05f, PaintRecipe.Bark, 0, 3f),
        (KitLook.Pole, 0.55f, 0.44f, 0.32f, 0.1f, PaintRecipe.Grain, 3, 3f),
        (KitLook.Rope, 0.5f, 0.38f, 0.24f, 0.02f, PaintRecipe.Bark, 0, 3f),
        (KitLook.Thatch, 0.74f, 0.62f, 0.36f, 0.02f, PaintRecipe.Bark, 0, 3f),
        (KitLook.Mat, 0.6f, 0.5f, 0.33f, 0.05f, PaintRecipe.Cloth, 0, 3f),
        (KitLook.Stone, 0.38f, 0.37f, 0.35f, 0.1f, PaintRecipe.None, 0, 3f),
        (KitLook.Cloth, 0.93f, 0.87f, 0.74f, 0.05f, PaintRecipe.Cloth, 0, 3f),
        (KitLook.Sealed, 0.32f, 0.17f, 0.06f, 0.35f, PaintRecipe.Grain, 3, 3f),
        (KitLook.Opening, 0.07f, 0.055f, 0.04f, 0f, PaintRecipe.None, 0, 3f),
        (KitLook.Sail, 0.93f, 0.87f, 0.74f, 0.05f, PaintRecipe.Cloth, 0, 3f),
        (KitLook.Resin, 0.78f, 0.45f, 0.08f, 0.6f, PaintRecipe.None, 0, 3f),
        (KitLook.Flax, 0.2f, 0.38f, 0.13f, 0.25f, PaintRecipe.None, 0, 3f),
        (KitLook.Shell, 0.93f, 0.88f, 0.8f, 0.3f, PaintRecipe.None, 0, 3f),
        (KitLook.Earth, 0.6f, 0.5f, 0.36f, 0.02f, PaintRecipe.None, 0, 3f),
        (KitLook.Adzed, 0.44f, 0.34f, 0.24f, 0.06f, PaintRecipe.Adzed, 0, 2f),
        (KitLook.Tarred, 0.22f, 0.16f, 0.105f, 0.22f, PaintRecipe.HullPlanks, 16, 6f),
        (KitLook.Fish, 0.86f, 0.88f, 0.88f, 0.7f, PaintRecipe.Scales, 0, 3f),
    };

    static int Bits(float f) => System.BitConverter.SingleToInt32Bits(f);

    static void Same(float expected, float actual, string what) => Assert.AreEqual(Bits(expected), Bits(actual), $"{what}: {expected:R} against {actual:R}");

    static void SameColour(float r, float g, float b, Color c, string what)
    {
        Same(r, c.r, what + " red");
        Same(g, c.g, what + " green");
        Same(b, c.b, what + " blue");
        Same(1f, c.a, what + " alpha");
    }

    [Test]
    public void EveryKitLookIsTodaysToTheBit()
    {
        Assert.AreEqual(KitPalette.Looks, Today.Length, "a row for every look");
        foreach (var t in Today)
        {
            var s = KitPalette.SwatchOf(t.look);
            SameColour(t.r, t.g, t.b, s.colour, t.look.ToString());
            Same(t.gloss, s.gloss, t.look + " gloss");
            Assert.AreEqual(t.paint, s.paint, t.look + " painting");
            Assert.AreEqual(t.strips, s.strips, t.look + " strips");
            Same(t.length, s.plankLength, t.look + " plank length");
            Assert.AreEqual(t.strips, KitPalette.Strips(t.look), t.look + " KitPalette.Strips");
            Same(t.length, KitPalette.PlankLength(t.look), t.look + " KitPalette.PlankLength");
        }
    }

    [Test]
    public void OnlyClothAndItsSailAreTwoSided()
    {
        foreach (var t in Today)
            Assert.AreEqual(t.look == KitLook.Cloth || t.look == KitLook.Sail, KitPalette.SwatchOf(t.look).twoSided, t.look.ToString());
    }

    [Test]
    public void ALogLeftBareWeathersSilverGreyWithItsBarksPainting()
    {
        var log = Swatches.Of(Substance.Wood, null, SwatchForm.Bark, SwatchVariant.Weathered);
        SameColour(0.47f, 0.455f, 0.42f, log.colour, "a weathered log");
        Assert.AreEqual(PaintRecipe.Bark, log.paint);
    }

    [Test]
    public void EachKindLandsItsOwnToneExactly()
    {
        SameColour(0.46f, 0.34f, 0.2f, Swatches.Of(SubstanceKind.Oak).colour, "oak, the downs' tone");
        SameColour(0.72f, 0.63f, 0.48f, Swatches.Of(SubstanceKind.Ash).colour, "ash, the downs' tone");
        SameColour(0.47f, 0.4f, 0.31f, Swatches.Of(SubstanceKind.Palm, SwatchForm.Bark).colour, "the palm's bark, the palm trunk's");
        SameColour(0.25f, 0.24f, 0.26f, Swatches.Of(SubstanceKind.Flint).colour, "flint nodules");
        SameColour(0.93f, 0.92f, 0.87f, Swatches.Of(SubstanceKind.Chalk).colour, "chalk");
        SameColour(0.62f, 0.6f, 0.55f, Swatches.Of(SubstanceKind.Sarsen).colour, "sarsen stones");
        SameColour(0.88f, 0.85f, 0.76f, Swatches.Of(SubstanceKind.Wool).colour, "wool");
        Assert.AreEqual(Swatches.Of(Substance.Wood).colour, Swatches.Of(SubstanceKind.Pine).colour, "pine is the wood's own until its numbers are chosen");
        Assert.AreEqual(Swatches.Of(Substance.Cloth).colour, Swatches.Of(SubstanceKind.Flax).colour, "the kit's cloth is flax");
    }

    [Test]
    public void AKindsFormsAndVariantsAreLayersOverItsPlank()
    {
        foreach (var kind in SubstanceKind.All)
        {
            var family = Swatches.Base(kind.family);
            var plank = family.Under(new SwatchLayer(kind.tint));
            Assert.AreEqual(plank.colour, Swatches.Of(kind).colour, kind + " is its tint over its family");
            foreach (SwatchForm form in System.Enum.GetValues(typeof(SwatchForm)))
            {
                var formed = plank.Under(Swatches.FormOf(kind.family, form));
                if (form == SwatchForm.Bark) formed = formed.Under(new SwatchLayer(kind.bark));
                foreach (SwatchVariant variant in System.Enum.GetValues(typeof(SwatchVariant)))
                {
                    var s = Swatches.Of(kind, form, variant);
                    var expected = formed.Under(Swatches.VariantOf(kind.family, variant));
                    Assert.AreEqual(expected.colour, s.colour, $"{kind} {form} {variant}");
                    Assert.AreEqual(expected.gloss, s.gloss, $"{kind} {form} {variant} gloss");
                    Assert.AreEqual(expected.paint, s.paint, $"{kind} {form} {variant} painting");
                }
            }
        }
        Assert.AreNotEqual(Swatches.Of(SubstanceKind.Oak, SwatchForm.Plank, SwatchVariant.Worn).colour, KitPalette.SwatchOf(KitLook.WornPlank).colour, "worn oak is oak worn, not the kit's worn plank");
    }

    [Test]
    public void PeoplesSkinAndBoneAreTodaysToTheBit()
    {
        SameColour(0.55f, 0.38f, 0.26f, Swatches.Of(Substance.Skin).colour, "people's skin, as the ship's hands and the city's people drew it");
        SameColour(0.86f, 0.84f, 0.76f, Swatches.Of(Substance.Bone).colour, "people's bone, as the ship's hands and the city's people drew it");
        Assert.IsFalse(SubstanceFamily.Of(Substance.Bone).chars, "bone only soots");
        Assert.AreEqual(Swatches.Of(Substance.Leaf).colour, KitPalette.SwatchOf(KitLook.Flax).colour, "the palm's leaf is the kit's flax, one leaf");
    }

    [Test]
    public void PeoplesHairAndDarkerSkinAreTodaysToTheBit()
    {
        SameColour(0.09f, 0.08f, 0.075f, Swatches.Of(Substance.Hair).colour, "people's hair, as the ship's hands and the city's people drew it");
        SameColour(0.36f, 0.24f, 0.16f, Swatches.Of(SubstanceKind.DarkSkin).colour, "the city's people's darker skin");
        Assert.AreEqual(Substance.Skin, SubstanceKind.DarkSkin.family, "the darker skin is a shade of skin");
    }

    [Test]
    public void AKitLookInAKindIsTheKindInTheLooksFormAndVariant()
    {
        foreach (KitLook look in System.Enum.GetValues(typeof(KitLook)))
        {
            Assert.AreEqual(KitPalette.SwatchOf(look).colour, KitPalette.SwatchOf(look, null).colour, look + " in no kind");
            var (substance, form, variant) = KitPalette.RecipeOf(look);
            Assert.AreEqual(KitPalette.SwatchOf(look).colour, Swatches.Of(substance, null, form, variant).colour, look + "'s recipe");
        }
        SameColour(0.46f, 0.34f, 0.2f, KitPalette.SwatchOf(KitLook.FreshPlank, SubstanceKind.Oak).colour, "the chalk city's oak, painted as the fresh plank");
        Assert.AreEqual(Swatches.Of(SubstanceKind.Palm, SwatchForm.Bark).colour, KitPalette.SwatchOf(KitLook.Log, SubstanceKind.Palm).colour, "a palm log is the palm's bark");
        Assert.Throws<System.ArgumentException>(() => KitPalette.SwatchOf(KitLook.Stone, SubstanceKind.Oak));
    }

    [Test]
    public void AKindSharesItsFamilysProperties()
    {
        var wood = SubstanceFamily.Of(Substance.Wood);
        Assert.IsTrue(wood.floats);
        Assert.IsTrue((wood.makes & MadeInto.Oar) != 0, "an oar can be made of wood");
        Assert.IsFalse(SubstanceFamily.Of(Substance.Stone).floats);
        Assert.IsFalse(SubstanceFamily.Of(Substance.Stone).chars, "stone only soots");
        foreach (var kind in SubstanceKind.All) Assert.AreSame(kind, SubstanceKind.Named(kind.name));
        Assert.Throws<System.ArgumentException>(() => Swatches.Of(Substance.Stone, SubstanceKind.Oak));
    }
}
