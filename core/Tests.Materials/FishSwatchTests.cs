using NUnit.Framework;
using UnityEngine;

// Fish in the material library (M10): a landed fish is fresh, wet and glossy, and dries duller; each of the sea's fish families is a kind of fish, the reef's warmest and the night's and the bottom's darkest; fish chars in fire and is made into nothing.
public class FishSwatchTests
{
    static float Light(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

    [Test]
    public void TheLandedFishIsTheFreshFishPaintedInScales()
    {
        var landed = KitPalette.SwatchOf(KitLook.Fish);
        Assert.AreEqual(PaintRecipe.Scales, landed.paint);
        Assert.AreEqual(Swatches.Of(Substance.Fish, null, SwatchForm.Plank, SwatchVariant.Fresh).gloss, landed.gloss);
    }

    [Test]
    public void AFishDriesDullerAndDarkerThanItLands()
    {
        foreach (var kind in SubstanceKind.Fish)
        {
            var fresh = Swatches.Of(kind, SwatchForm.Plank, SwatchVariant.Fresh);
            var dry = Swatches.Of(kind, SwatchForm.Plank, SwatchVariant.Worn);
            Assert.Greater(fresh.gloss, dry.gloss * 4f, kind.name);
            Assert.Greater(Light(fresh.colour), Light(dry.colour), kind.name);
        }
    }

    [Test]
    public void EveryFishFamilyIsAKindOfFishInItsOwnColour()
    {
        Assert.AreEqual(6, SubstanceKind.Fish.Length);
        foreach (var kind in SubstanceKind.Fish)
        {
            Assert.AreEqual(Substance.Fish, kind.family);
            Assert.AreSame(kind, SubstanceKind.Named(kind.name));
            var c = Swatches.Of(kind).colour;
            Assert.LessOrEqual(Mathf.Max(c.r, Mathf.Max(c.g, c.b)), 1f, kind.name);
        }
        var reef = Swatches.Of(SubstanceKind.ReefFish).colour;
        Assert.Greater(reef.r, reef.b * 1.5f, "the reef's fish run warm");
        float hunter = Light(Swatches.Of(SubstanceKind.HunterFish).colour);
        Assert.Less(Light(Swatches.Of(SubstanceKind.BottomFish).colour), hunter);
        Assert.Less(Light(Swatches.Of(SubstanceKind.NightFish).colour), hunter);
    }

    [Test]
    public void FishCharsInFireAndIsMadeIntoNothing()
    {
        var family = SubstanceFamily.Of(Substance.Fish);
        Assert.IsTrue(family.chars);
        Assert.AreEqual(MadeInto.Nothing, family.makes);
    }
}
