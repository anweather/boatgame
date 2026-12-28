using System.IO;
using System.Linq;
using NUnit.Framework;

// The air's two looks (AirLooks): asked for by either; every shader that draws a thing through the air has them written in, once and not as a word that doubles it, and where the word is not written both are a constant nothing.
public class AirLooksTests
{
    [Test]
    public void EitherLookAsksForThem()
    {
        Assert.That(AirLooks.Drawn(0f, 0f), Is.False);
        Assert.That(AirLooks.Drawn(1f, 0f), Is.True);
        Assert.That(AirLooks.Drawn(0f, 0.5f), Is.True);
    }

    static string Scripts([System.Runtime.CompilerServices.CallerFilePath] string here = "") => Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat");

    [Test]
    public void WhereTheyAreNotWrittenInTheyAreNothing()
    {
        foreach (var (file, number, also) in new[] { ("Scripts/Air/Shaders/Air.hlsl", "_AirAloft", ""), ("Scripts/Sea/Shaders/UnderClear.hlsl", "_UnderClear", " || defined(DEEP_WATER)") })
            Assert.That(File.ReadAllText(Path.Combine(Scripts(), file)).Replace("\r", ""), Does.Contain($"#if defined(AIR_LOOKS){also}\nfloat4 {number};\n#else\nstatic const float4 {number} = 0.0;"), number);
    }

    [Test]
    public void EveryShaderThatHazesAThingHasThemWrittenIn()
    {
        foreach (string file in Directory.GetFiles(Scripts(), "*.shader", SearchOption.AllDirectories))
        {
            string text = File.ReadAllText(file);
            if (new[] { "Aired(", "AiredToward(", "AiredOrSceneFog(", "HazeBehind(" }.Any(text.Contains) && !text.Contains("SkyCommon.hlsl") && !text.Contains("SkyOver.hlsl"))
                Assert.That(text, Does.Contain("#define AIR_LOOKS"), Path.GetFileName(file));
            Assert.That(text, Does.Not.Match(@"#pragma [^\n]*AIR_LOOKS"), Path.GetFileName(file));
        }
    }
}
