using NUnit.Framework;
using UnityEngine;

// A fire's colour from its heat (X36, X41): a dim red at its edge, a deep red where it first shows, a bright orange body and a cream core a little past white, never a lemon yellow nor darker as it grows hotter.
public class FireHeatTests
{
    static Color Shown(Color c) => new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1f);

    [Test]
    public void TheEdgeIsADimRed()
    {
        var edge = FireHeat.Seen(0f);
        Assert.That(edge.r, Is.LessThan(0.3f));
        Assert.That(edge.g, Is.LessThan(edge.r * 0.35f));
        Assert.That(edge.b, Is.EqualTo(0f));
    }

    [Test]
    public void WhereItFirstShowsItIsADeepRed()
    {
        var ramp = FireHeat.Ramp();
        int first = System.Array.FindIndex(ramp, c => c.r >= 0.55f);
        Assert.That(first, Is.GreaterThan(0));
        Assert.That(ramp[first].g / ramp[first].r, Is.LessThanOrEqualTo(0.35f));
        Assert.That(ramp[first].b, Is.EqualTo(0f));
    }

    [Test]
    public void TheBodyIsABrightOrange()
    {
        var body = FireHeat.Seen(0.5f);
        Assert.That(body.r, Is.GreaterThan(0.85f));
        Assert.That(body.g / body.r, Is.InRange(0.4f, 0.6f));
        Assert.That(body.b, Is.LessThan(0.05f));
    }

    [Test]
    public void TheCoreIsCreamALittlePastWhite()
    {
        var core = FireHeat.Seen(1f);
        Assert.That(core.r, Is.GreaterThan(1.1f));
        Assert.That(core.g, Is.GreaterThanOrEqualTo(1f));
        Assert.That(core.b, Is.InRange(0.7f, 0.95f));
        var shown = Shown(core);
        Assert.That((shown.r - shown.b) / shown.r, Is.InRange(0.1f, 0.3f));
    }

    [Test]
    public void NeverALemonYellow()
    {
        var ramp = FireHeat.Ramp();
        for (int i = 0; i < ramp.Length; i++)
        {
            var shown = Shown(ramp[i]);
            if (shown.g >= 0.85f * shown.r) Assert.That(shown.b, Is.GreaterThanOrEqualTo(0.55f * shown.r), $"texel {i}");
        }
    }

    [Test]
    public void HotterIsNeverDarkerNorRedder()
    {
        var ramp = FireHeat.Ramp();
        for (int i = 1; i < ramp.Length; i++)
        {
            float was = ramp[i - 1].r + ramp[i - 1].g + ramp[i - 1].b, now = ramp[i].r + ramp[i].g + ramp[i].b;
            Assert.That(now, Is.GreaterThanOrEqualTo(was), $"texel {i}");
            Assert.That(ramp[i].g / ramp[i].r, Is.GreaterThanOrEqualTo(ramp[i - 1].g / ramp[i - 1].r - 1e-4f), $"texel {i}");
        }
    }

    [Test]
    public void TheBrightnessOpensFromTheEdgeToTheCore()
    {
        Assert.That(FireHeat.Bright(0f), Is.EqualTo(FireHeat.EdgeBright).Within(1e-5f));
        Assert.That(FireHeat.Bright(1f), Is.EqualTo(FireHeat.CoreBright).Within(1e-5f));
        Assert.That(FireHeat.Bright(0.25f) - FireHeat.Bright(0f), Is.GreaterThan(FireHeat.Bright(1f) - FireHeat.Bright(0.75f)));
    }

    [Test]
    public void TheLightIsTheSeenColourInLinearSpaceSoTheScreenShowsItOrange()
    {
        var seen = FireHeat.Seen(0.5f);
        var light = FireHeat.Light(0.5f);
        Assert.That(Mathf.Pow(light.g, 1f / FireHeat.ScreenGamma), Is.EqualTo(seen.g).Within(1e-4f));
        Assert.That(light.g / light.r, Is.LessThan(seen.g / seen.r));
        Assert.That(FireHeat.LightRamp().Length, Is.EqualTo(FireHeat.RampTexels));
    }
}
