using System.IO;
using System.Linq;
using NUnit.Framework;

// The air's two looks are compiled in or left out (AirLooks): asked for by either, and without the keyword both are a constant nothing in the shaders, so no pixel is asked about them; every shader that draws a thing through the air can be told.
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
    public void WithoutTheKeywordTheyAreNothing()
    {
        foreach (var (file, number) in new[] { ("Scripts/Air/Shaders/Air.hlsl", "_AirAloft"), ("Scripts/Sea/Shaders/UnderClear.hlsl", "_UnderClear") })
            Assert.That(File.ReadAllText(Path.Combine(Scripts(), file)).Replace("\r", ""), Does.Contain($"#if defined({AirLooks.Keyword})\nfloat4 {number};\n#else\nstatic const float4 {number} = 0.0;"), number);
    }

    [Test]
    public void EveryShaderThatHazesAThingCanBeTold()
    {
        foreach (string file in Directory.GetFiles(Scripts(), "*.shader", SearchOption.AllDirectories))
        {
            string text = File.ReadAllText(file);
            if (new[] { "Aired(", "AiredToward(", "AiredOrSceneFog(", "HazeBehind(" }.Any(text.Contains) && !text.Contains("SkyCommon.hlsl") && !text.Contains("SkyOver.hlsl"))
                Assert.That(text, Does.Contain(AirLooks.Keyword), Path.GetFileName(file));
        }
    }
}
