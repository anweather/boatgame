using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The plant kit (F60, PlantKit): every flora kind has a recipe with a height range, a zone and a band within it; it is made in three or four variations, flowering only when its palette has flowers or fruit; the young stand at the bottom of the range and the old at the top, the wind-combed lower than the old and combed; a recipe made twice is the same; every zone of the land has a home kind; and the palette lifts today's near-black plants so they read against the home island's grass.
public class PlantKitTests
{
    [Test]
    public void EveryKindHasARecipe()
    {
        foreach (var k in FloraKinds.All)
        {
            var r = PlantKit.Of(k);
            Assert.That(r.kind, Is.EqualTo(k));
            Assert.That(r.heightFrom, Is.GreaterThan(0f), k.ToString());
            Assert.That(r.heightTo, Is.GreaterThan(r.heightFrom), k.ToString());
            Assert.That(r.bandFrom, Is.InRange(0f, 1f), k.ToString());
            Assert.That(r.bandTo, Is.InRange(r.bandFrom, 1f), k.ToString());
            Assert.That(r.leafLong, Is.GreaterThan(0f), k.ToString());
            Assert.That(r.leafWide, Is.InRange(0f, r.leafLong), k.ToString());
            Assert.That(r.crownShare, Is.GreaterThan(0f), k.ToString());
            Assert.That(r.zone, Is.Not.EqualTo(FloraZone.Deep), k.ToString());
            Assert.That(r.where, Is.Not.Empty, k.ToString());
            Assert.That(r.also, Does.Not.Contain(r.zone), k.ToString());
        }
    }

    [Test]
    public void VariationsFollowTheirRules()
    {
        foreach (var k in FloraKinds.All)
        {
            var r = PlantKit.Of(k);
            var vars = PlantKit.Variations(k);
            Assert.That(vars.Length, Is.InRange(3, 4), k.ToString());
            Assert.That(vars.Contains(PlantVariation.Flowering), Is.EqualTo(r.Blooms), k.ToString());
            var young = PlantKit.Make(k, PlantVariation.Young);
            var old = PlantKit.Make(k, PlantVariation.Old);
            var combed = PlantKit.Make(k, PlantVariation.WindCombed);
            Assert.That(young.height, Is.EqualTo(r.heightFrom));
            Assert.That(old.height, Is.EqualTo(r.heightTo));
            Assert.That(young.flowerShare, Is.Zero);
            Assert.That(young.fruitShare, Is.Zero);
            Assert.That(combed.height, Is.LessThan(old.height), k.ToString());
            Assert.That(combed.comb, Is.GreaterThan(0f));
            Assert.That(combed.leafScale, Is.LessThan(1f));
            Assert.That(old.deadShare, Is.GreaterThanOrEqualTo(young.deadShare));
            foreach (var v in vars)
            {
                var s = PlantKit.Make(k, v);
                Assert.That(s.height, Is.InRange(r.heightFrom * 0.5f, r.heightTo), $"{k} {v}");
                Assert.That(s.crownWide, Is.GreaterThan(0f));
                foreach (float share in new[] { s.flowerShare, s.fruitShare, s.deadShare, s.newShare, s.undersideShare }) Assert.That(share, Is.InRange(0f, 1f));
            }
            if (r.Blooms)
            {
                var f = PlantKit.Make(k, PlantVariation.Flowering);
                Assert.That(f.flowerShare + f.fruitShare, Is.GreaterThan(0f), k.ToString());
            }
        }
    }

    [Test]
    public void ARecipeMadeTwiceIsTheSame()
    {
        foreach (var a in PlantKit.Every())
        {
            var b = PlantKit.Make(a.Kind, a.variation);
            Assert.That(b.height, Is.EqualTo(a.height));
            Assert.That(b.crownWide, Is.EqualTo(a.crownWide));
            Assert.That(b.lean, Is.EqualTo(a.lean));
            Assert.That(b.flowerShare, Is.EqualTo(a.flowerShare));
        }
        Assert.That(PlantKit.Every().Count(), Is.EqualTo(FloraKinds.All.Sum(k => PlantKit.Variations(k).Length)));
    }

    [Test]
    public void EveryZoneOfTheLandHasAHomeKind()
    {
        foreach (FloraZone z in System.Enum.GetValues(typeof(FloraZone)))
        {
            if (z == FloraZone.Deep) continue;
            Assert.That(PlantKit.All().Any(r => r.onHome && r.zone == z), Is.True, z.ToString());
        }
        Assert.That(PlantKit.Of(FloraKind.RedMangrove).onHome, Is.False);
    }

    [Test]
    public void ThePaletteLiftsTodaysPlantsAboveTheirNearBlack()
    {
        float drawn = FloraPalette.Luminance(PlantShapes.BushLeafDark);
        float grass = FloraPalette.Luminance(new Color(FloraPalette.Linear(GroundPalette.Home.grass.r), FloraPalette.Linear(GroundPalette.Home.grass.g), FloraPalette.Linear(GroundPalette.Home.grass.b)));
        foreach (var k in new[] { FloraKind.Bush, FloraKind.FloweringBush, FloraKind.BeachVine, FloraKind.Thicket })
        {
            Assert.That(FloraPalette.Luminance(FloraPalette.Of(k).sunlit), Is.GreaterThan(drawn * 3f), k.ToString());
            Assert.That(FloraPalette.Luminance(FloraPalette.Of(k).mid), Is.GreaterThan(drawn * 1.5f), k.ToString());
        }
        Assert.That(FloraPalette.Luminance(FloraPalette.Of(FloraKind.Naupaka).sunlit), Is.GreaterThan(grass), "the hedge reads against the grass");
    }
}
