using System.IO;
using System.Linq;
using NUnit.Framework;

// Which of the game's shaders ask Unity's newer compiler on Metal for good (#1647, unity/docs/shader-compilers.md): the sky's, which the older one refuses or draws slower. Every other line that asks was written by tools/make/quick-shaders.mjs for a build one only tries, and is not to be committed.
public class NewerCompilerTests
{
    static readonly string[] ForGood = { "CloudPass.shader", "CloudTrace.compute", "LowSunRays.compute", "Sky.shader", "SkyAmbient.compute" };

    static string Assets
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity/Assets");
        }
    }

    [Test]
    public void OnlyTheSkyAsksTheNewerCompiler()
    {
        var asks = new[] { "*.shader", "*.compute" }.SelectMany(kind => Directory.GetFiles(Assets, kind, SearchOption.AllDirectories)).Where(f => File.ReadAllText(f).Contains("#pragma use_dxc metal"));
        Assert.That(asks.Select(Path.GetFileName).OrderBy(n => n, System.StringComparer.Ordinal), Is.EqualTo(ForGood), "node tools/make/quick-shaders.mjs off");
    }
}
