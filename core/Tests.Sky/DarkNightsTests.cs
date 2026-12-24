using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// A moonless night as dark as its sky (DarkNights, D60): all of the sky's light by day, little of it at a moonless midnight, a high full moon as it was, and no step at dusk or at moonrise; and the stars of the sky's small picture held to those one sees.
public class DarkNightsTests
{
    static string Shaders()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        return Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders");
    }

    [Test]
    public void OffUnlessAskedFor() => Assert.That(DarkNights.Shown(1f, 0f, -1f), Is.EqualTo(1f));

    [Test]
    public void AllOfItByDayWhateverTheMoon()
    {
        foreach (float lit in new[] { 0f, 0.5f, 1f })
            foreach (float up in new[] { -1f, 0f, 1f })
                Assert.That(DarkNights.Kept(0f, lit, up), Is.EqualTo(1f));
    }

    [Test]
    public void LittleOfItWithNoMoonUpHoweverMuchOfItIsLit()
    {
        Assert.That(DarkNights.Kept(1f, 0f, 1f), Is.EqualTo(DarkNights.Moonless).Within(1e-5f));
        Assert.That(DarkNights.Kept(1f, 1f, 0f), Is.EqualTo(DarkNights.Moonless).Within(1e-5f));
        Assert.That(DarkNights.Kept(1f, 1f, -1f), Is.EqualTo(DarkNights.Moonless).Within(1e-5f));
    }

    [Test]
    public void AllOfItUnderAHighFullMoon()
    {
        Assert.That(DarkNights.Kept(1f, 1f, 0.9f), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(DarkNights.Moon(1f, 0.9f), Is.EqualTo(1f).Within(1e-5f), "and the whole of what the stars lent is given back");
    }

    [Test]
    public void MoreMoonIsNeverDarker()
    {
        for (float lit = 0f; lit < 1f; lit += 0.05f)
            for (float up = -0.2f; up < 1f; up += 0.05f)
            {
                float here = DarkNights.Kept(1f, lit, up);
                Assert.That(DarkNights.Kept(1f, lit + 0.05f, up), Is.GreaterThanOrEqualTo(here));
                Assert.That(DarkNights.Kept(1f, lit, up + 0.05f), Is.GreaterThanOrEqualTo(here));
            }
    }

    [Test]
    public void NoStepAtMoonriseOrInTheDusk()
    {
        const float step = 0.001f, most = 0.006f;
        for (float t = -0.5f; t < 1f; t += step)
        {
            Assert.That(Mathf.Abs(DarkNights.Kept(1f, 1f, t + step) - DarkNights.Kept(1f, 1f, t)), Is.LessThan(most), $"moon up {t}");
            if (t < 0f) continue;
            Assert.That(Mathf.Abs(DarkNights.Kept(t + step, 0f, 0f) - DarkNights.Kept(t, 0f, 0f)), Is.LessThan(most), $"night {t}");
            Assert.That(Mathf.Abs(DarkNights.Kept(1f, t + step, 1f) - DarkNights.Kept(1f, t, 1f)), Is.LessThan(most), $"moon lit {t}");
        }
    }

    [Test]
    public void AStarDrawnWiderIsFainterByTheSameShareInThePictureTheLightIsTakenFrom()
    {
        string sky = File.ReadAllText(Path.Combine(Shaders(), "Sky.shader"));
        Assert.That(sky, Does.Match(@"float share = min\(StarSeenWide / size, 1\.0\);\s+return StarsHeld \? share \* share : 1\.0;"));
        Assert.That(Regex.Matches(sky, @"(StarSheet\([^;]*|FigureStars\(s, size\)) \* held;").Count, Is.EqualTo(3), "both sheets and the figures, in the old sky and the new");
        Assert.That(SkyParts.Skybox(false, false, true, true), Is.EqualTo(SkyParts.StarsHeld));
        Assert.That(SkyParts.Skybox(false, false, true, false), Is.Null);
        Assert.That(SkyParts.Skybox(true, false, true, true), Is.EqualTo(SkyParts.KeptStars), "the sky one sees is drawn as before");
    }

    [Test]
    public void ANewStarIsNeverDrawnWideEnoughToGiveMuchMoreThanOnAScreen()
    {
        string brush = File.ReadAllText(Path.Combine(Shaders(), "ManyStars.hlsl"));
        float Said(string name) => float.Parse(Regex.Match(brush, $@"\b{name} = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);
        const float pixelOf720 = 0.0016f;
        float widest = Said("StarSpotReach") / Said("StarWidestPlain"), seen = Said("StarPixels") * pixelOf720;
        Assert.That(widest * widest / (seen * seen), Is.LessThan(2f));
    }
}
