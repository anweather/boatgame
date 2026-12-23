// The material library's rules its CLAUDE.md and its files' heads say, a test a rule: a layer changes only what it sets, a form or variant a substance has no layer for leaves it as it is, a ratio is never a colour of its own, the missing look is magenta on the checker with no gloss and like no look of the kit's, every player's dye is one of the few for any number, and wet is below the tide line only.
using NUnit.Framework;
using UnityEngine;

public class MaterialRulesTests
{
    static readonly Swatch Sample = new(new Color(0.4f, 0.3f, 0.2f, 0.8f), 0.25f, PaintRecipe.Grain, 7, 4.5f, true);

    [Test]
    public void ALayerChangesOnlyWhatItSets()
    {
        var tinted = Sample.Under(new SwatchLayer(new TintRatio(0.5, 1, 2)));
        Assert.AreEqual(new Color(0.2f, 0.3f, 0.4f, 0.8f), tinted.colour);
        Assert.AreEqual(Sample.gloss, tinted.gloss);
        Assert.AreEqual(Sample.paint, tinted.paint);
        Assert.AreEqual(Sample.strips, tinted.strips);
        Assert.AreEqual(Sample.plankLength, tinted.plankLength);
        Assert.AreEqual(Sample.twoSided, tinted.twoSided);
        var none = Sample.Under(SwatchLayer.None);
        Assert.AreEqual(Sample.colour, none.colour);
        Assert.AreEqual(Sample.gloss, none.gloss);
        var set = Sample.Under(new SwatchLayer(TintRatio.Same, 0f, PaintRecipe.None, 0, 1f));
        Assert.AreEqual(Sample.colour, set.colour);
        Assert.AreEqual(0f, set.gloss, "a gloss set to none is set");
        Assert.AreEqual(PaintRecipe.None, set.paint);
        Assert.AreEqual(0, set.strips, "strips set to none are set");
        Assert.AreEqual(1f, set.plankLength);
        Assert.IsTrue(set.twoSided, "no layer changes whether both faces are drawn");
    }

    [Test]
    public void AFormOrVariantASubstanceHasNoLayerForLeavesItAsItIs()
    {
        foreach (Substance s in System.Enum.GetValues(typeof(Substance)))
        {
            var plain = Swatches.Of(s);
            foreach (SwatchForm form in System.Enum.GetValues(typeof(SwatchForm)))
                foreach (SwatchVariant variant in System.Enum.GetValues(typeof(SwatchVariant)))
                {
                    var formLayer = Swatches.FormOf(s, form);
                    var variantLayer = Swatches.VariantOf(s, variant);
                    if (!formLayer.Equals(SwatchLayer.None) || !variantLayer.Equals(SwatchLayer.None)) continue;
                    var got = Swatches.Of(s, null, form, variant);
                    Assert.AreEqual(plain.colour, got.colour, $"{s} {form} {variant}");
                    Assert.AreEqual(plain.gloss, got.gloss, $"{s} {form} {variant} gloss");
                    Assert.AreEqual(plain.paint, got.paint, $"{s} {form} {variant} painting");
                    Assert.AreEqual(plain.strips, got.strips, $"{s} {form} {variant} strips");
                }
        }
        Assert.AreEqual(Swatches.Of(Substance.Stone).colour, Swatches.Of(Substance.Stone, null, SwatchForm.Bark, SwatchVariant.Tarred).colour, "stone has no bark and no tar");
    }

    [Test]
    public void ARatioIsNeverAColourOfItsOwn()
    {
        var ratio = new TintRatio(0.5, 0.75, 1.25);
        var c = new Color(0.4f, 0.2f, 0.6f, 0.3f);
        var over = ratio.Over(c);
        Assert.AreEqual(c.a, over.a, "the alpha is the colour's");
        Assert.AreEqual(new Color(0f, 0f, 0f, 0.3f), ratio.Over(new Color(0f, 0f, 0f, 0.3f)), "over black a ratio is black");
        var brighter = ratio.Over(new Color(0.8f, 0.4f, 1.2f, 0.3f));
        Assert.AreEqual(over.r * 2f, brighter.r, 1e-6f, "a change to the substance moves what is laid over it");
        Assert.AreEqual(over.g * 2f, brighter.g, 1e-6f);
        Assert.AreEqual(over.b * 2f, brighter.b, 1e-6f);
        Assert.IsTrue(TintRatio.Same.IsSame);
        Assert.IsFalse(ratio.IsSame);
        Assert.AreEqual(c, TintRatio.Same.Over(c));
    }

    [Test]
    public void TheMissingLookIsMagentaOnTheCheckerWithNoGlossAndLikeNoLookOfTheKits()
    {
        Assert.AreEqual(new Color(1f, 0f, 1f, 1f), Swatches.Missing.colour);
        Assert.AreEqual(0f, Swatches.Missing.gloss);
        Assert.AreEqual(PaintRecipe.Checker, Swatches.Missing.paint);
        Assert.AreEqual(0.5f, Swatches.MissingCheck);
        Assert.Greater(Swatches.MissingGlow, 0f, "it glows, so it reads in shade");
        foreach (KitLook look in System.Enum.GetValues(typeof(KitLook)))
        {
            Assert.AreNotEqual(PaintRecipe.Checker, KitPalette.SwatchOf(look).paint, look + " painted as the missing look");
            var c = KitPalette.SwatchOf(look).colour;
            Assert.Greater(Mathf.Abs(c.r - 1f) + c.g + Mathf.Abs(c.b - 1f), 0.5f, look + " near the missing magenta");
        }
    }

    [Test]
    public void EveryPlayersDyeIsOneOfTheFewForAnyNumber()
    {
        var first = KitPalette.Dye(0);
        Assert.AreEqual(first, KitPalette.Dye(6), "the dyes go round");
        var dyes = new System.Collections.Generic.HashSet<Color>();
        for (int a = 0; a < 6; a++) dyes.Add(KitPalette.Dye(a));
        foreach (int player in new[] { -1, -7, 1000, int.MaxValue }) Assert.Contains(KitPalette.Dye(player), new System.Collections.Generic.List<Color>(dyes), $"player {player}");
        for (int a = 0; a < 6; a++)
            for (int b = a + 1; b < 6; b++)
                Assert.AreNotEqual(KitPalette.Dye(a), KitPalette.Dye(b), $"players {a} and {b} dyed alike");
    }

    [Test]
    public void WetIsBelowTheTideLineOnly()
    {
        Assert.IsTrue(KitPalette.Wet(KitPalette.TideLine - 1e-4f));
        Assert.IsFalse(KitPalette.Wet(KitPalette.TideLine));
        Assert.IsFalse(KitPalette.Wet(KitPalette.TideLine + 1e-4f));
        var c = new Color(0.5f, 0.5f, 0.5f, 0.7f);
        var wet = KitPalette.Of(c, KitTheme.Home, KitLook.Stone, true);
        Assert.AreEqual(c.a, wet.a, "wet keeps its alpha");
        Assert.Less(wet.r, c.r, "wet is darker");
    }

    [Test]
    public void APersonsPiecesShineAndAreDyedByWhatTheyAre()
    {
        Assert.That(PersonPart.Over(PersonPart.Dye, 1), Is.EqualTo(KitPalette.Dye(1)));
        Assert.That(PersonPart.Over(PersonPart.Dye, 0), Is.Not.EqualTo(KitPalette.Dye(1)), "each player's own dye");
        Assert.That(PersonPart.Over(PersonPart.Cloth, 1), Is.EqualTo(Color.white), "undyed cloth keeps the figure's own colours");
        Assert.That(PersonPart.Gloss(PersonPart.Eye), Is.GreaterThan(PersonPart.Gloss(PersonPart.Plain)));
        Assert.That(PersonPart.BothSides(PersonPart.Cloth) && PersonPart.BothSides(PersonPart.Dye) && !PersonPart.BothSides(PersonPart.Plain), "only cloth is a sheet seen from both sides");
    }
}
