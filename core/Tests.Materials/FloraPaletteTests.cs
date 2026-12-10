using NUnit.Framework;
using UnityEngine;

// The island flora's palette (F60, FloraPalette): every kind has its colours; each kind's three greens step down in light from a warm sunlit green to a cool deep shade, far enough apart to read; a leaf's underside is paler and greyer than its mid green; a dead leaf is warm and a new one warmer or lighter than the mid; a plant's own tint stays within the game's brightness spread and a small hue turn; the hex a painter reads comes back exactly.
public class FloraPaletteTests
{
    static float Hue(Color c)
    {
        FloraPalette.Hsv(c, out float h, out _, out _);
        return h;
    }

    static float Saturation(Color c)
    {
        FloraPalette.Hsv(c, out _, out float s, out _);
        return s;
    }

    [Test]
    public void EveryKindHasItsColours()
    {
        Assert.That(FloraKinds.All.Length, Is.EqualTo(FloraKinds.TodayCount + FloraKinds.NewCount));
        Assert.That(FloraKinds.NewCount, Is.EqualTo(27));
        foreach (var k in FloraKinds.All)
        {
            var c = FloraPalette.Of(k);
            Assert.That(c, Is.Not.Null, k.ToString());
            Assert.That(c.kind, Is.EqualTo(k));
            Assert.That(FloraKinds.Words(k), Is.Not.Empty);
        }
    }

    [Test]
    public void ThreeGreensStepFromWarmSunToCoolShade()
    {
        foreach (var k in FloraKinds.All)
        {
            var c = FloraPalette.Of(k);
            float sun = FloraPalette.Luminance(c.sunlit), mid = FloraPalette.Luminance(c.mid), shade = FloraPalette.Luminance(c.shade);
            Assert.That(sun, Is.GreaterThan(mid), k + " sunlit over mid");
            Assert.That(mid, Is.GreaterThan(shade), k + " mid over shade");
            Assert.That(sun / shade, Is.GreaterThanOrEqualTo(2.5f), k + " light against dark");
            Assert.That(Hue(c.sunlit), Is.LessThanOrEqualTo(Hue(c.shade) + 2f), k + " sunlit warmer than shade");
        }
    }

    [Test]
    public void UndersidesArePalerAndGreyer()
    {
        foreach (var k in FloraKinds.All)
        {
            var c = FloraPalette.Of(k);
            Assert.That(Saturation(c.underside), Is.LessThan(Saturation(c.mid)), k.ToString());
            Assert.That(FloraPalette.Luminance(c.underside), Is.GreaterThan(FloraPalette.Luminance(c.shade)), k.ToString());
        }
    }

    [Test]
    public void DeadLeavesAreWarmAndNewOnesWarmerOrLighter()
    {
        foreach (var k in FloraKinds.All)
        {
            var c = FloraPalette.Of(k);
            float dead = Hue(c.deadLeaf);
            Assert.That(dead <= 60f || dead >= 330f, Is.True, $"{k} dead leaf hue {dead}");
            bool warmer = Hue(c.newLeaf) < Hue(c.mid), lighter = FloraPalette.Luminance(c.newLeaf) > FloraPalette.Luminance(c.mid);
            Assert.That(warmer || lighter, Is.True, k.ToString());
        }
    }

    [Test]
    public void APlantsTintStaysWithinItsRange()
    {
        foreach (var k in FloraKinds.All)
        {
            var t = FloraPalette.Of(k).tint;
            Assert.That(t.hueFrom, Is.GreaterThanOrEqualTo(-FloraPalette.HueMost));
            Assert.That(t.hueTo, Is.LessThanOrEqualTo(FloraPalette.HueMost));
            Assert.That(t.brightFrom, Is.GreaterThanOrEqualTo(FloraPalette.BrightLeast - 1e-4f));
            Assert.That(t.brightTo, Is.LessThanOrEqualTo(FloraPalette.BrightMost + 1e-4f));
            var mid = FloraPalette.Of(k).mid;
            var middle = FloraPalette.Tinted(mid, t, 0.5f, 0.5f);
            Assert.That(middle.r, Is.EqualTo(mid.r).Within(1e-3f), k.ToString());
            Assert.That(middle.g, Is.EqualTo(mid.g).Within(1e-3f), k.ToString());
            Assert.That(middle.b, Is.EqualTo(mid.b).Within(1e-3f), k.ToString());
            Assert.That(FloraPalette.Luminance(FloraPalette.Tinted(mid, t, 0f, 1f)), Is.GreaterThan(FloraPalette.Luminance(FloraPalette.Tinted(mid, t, 0f, 0f))));
        }
    }

    [Test]
    public void TheHexComesBack()
    {
        foreach (var hex in new[] { "#8CB848", "#C4DC6A", "#000000", "#FFFFFF", "#D41E2A" })
            Assert.That(FloraPalette.HexOf(FloraPalette.Hex(hex)), Is.EqualTo(hex));
        foreach (var k in FloraKinds.All)
        {
            var c = FloraPalette.Of(k).mid;
            Assert.That(FloraPalette.HexOf(FloraPalette.Hex(FloraPalette.HexOf(c))), Is.EqualTo(FloraPalette.HexOf(c)));
        }
    }

    [Test]
    public void KindsWithFormsAndFlowersHaveThem()
    {
        Assert.That(FloraPalette.Of(FloraKind.Ti).forms.Length, Is.GreaterThanOrEqualTo(3));
        Assert.That(FloraPalette.Of(FloraKind.Croton).forms.Length, Is.GreaterThanOrEqualTo(4));
        Assert.That(FloraPalette.Of(FloraKind.TropicalAlmond).forms.Length, Is.GreaterThanOrEqualTo(2));
        foreach (var k in new[] { FloraKind.RedHibiscus, FloraKind.Frangipani, FloraKind.MorningGlory, FloraKind.Naupaka, FloraKind.DwarfOhia, FloraKind.Heliconia, FloraKind.Ginger, FloraKind.BeachHibiscus })
            Assert.That(FloraPalette.Of(k).Flowers, Is.True, k.ToString());
        foreach (var k in new[] { FloraKind.Fern, FloraKind.Uluhe, FloraKind.Amau, FloraKind.SeaGrassMeadow })
            Assert.That(FloraPalette.Of(k).Flowers, Is.False, k.ToString());
    }
}
