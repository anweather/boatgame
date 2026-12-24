// A flash within a cloud by the light there is (FlashSeen): whole by night, an eighth by day, never a step between; and the far storm's shader, which squares the flash's colour, takes the share once.
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class FlashSeenTests
{
    static readonly Color White = new(1f, 1f, 1f);

    [Test]
    public void WholeByNightAndFaintByDay()
    {
        Assert.That(FlashSeen.Share(FlashSeen.EyeWidest), Is.EqualTo(1f));
        Assert.That(FlashSeen.Share(1f), Is.EqualTo(0.125f).Within(1e-6f));
        Vector4 night = FlashSeen.Colour(White, 1f, FlashSeen.Share(FlashSeen.EyeWidest)), noon = FlashSeen.Colour(White, 1f, FlashSeen.Share(1f));
        Assert.That(night.x, Is.EqualTo(FlashSeen.Bright).Within(1e-6f), "as bright by night as before");
        Assert.That(noon.x, Is.EqualTo(FlashSeen.Bright / 8f).Within(1e-6f));
    }

    [Test]
    public void ItGrowsAsTheEyeOpens()
    {
        for (float eye = 1f; eye < FlashSeen.EyeWidest; eye += 0.1f)
            Assert.That(FlashSeen.Share(eye + 0.1f) - FlashSeen.Share(eye), Is.InRange(0f, 0.02f), $"the eye open {eye}");
    }

    [Test]
    public void TheFarStormsSquareTakesTheShareOnce()
    {
        string shader = File.ReadAllText(Path.Combine(Here(), "../../unity/Assets/Boat/Scripts/Sky/Shaders/StormAfar.hlsl"));
        Assert.That(shader, Does.Contain("_FlashColor.rgb * _FlashColor.rgb / max(_FlashColor.a, 0.01)"));
        Assert.That(FlashSeen.Colour(White, 0.3f, 0.125f).w, Is.EqualTo(0.125f), "the share alone, whatever the flicker");
    }

    static string Here([System.Runtime.CompilerServices.CallerFilePath] string here = "") => Path.GetDirectoryName(here);
}
