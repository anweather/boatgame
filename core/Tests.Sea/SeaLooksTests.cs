using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The sea's compiled variants (SeaLooks): each mix of looks drawn by a variant that holds it, and the shader naming the very keywords the game sets.
public class SeaLooksTests
{
    [Test]
    public void ABuildWithoutTheSingleLooksDrawsThemByTheMixAndLeavesOnlyTheirOwnOut()
    {
        foreach (string look in SeaLooks.NeedSingleLooks) Assert.That(SeaLooks.For(look, false, false, false), Is.EqualTo(SeaLooks.All), look);
        Assert.That(SeaLooks.For(SeaLooks.None, false, false, false), Is.EqualTo(SeaLooks.None));
        Assert.That(new[] { SeaLooks.None, SeaLooks.All }.Concat(SeaLooks.NeedSingleLooks), Is.EquivalentTo(SeaLooks.Every.Where(k => k != SeaLooks.AllStars && k != SeaLooks.AllLow && k != SeaLooks.AllStarsLamp).Append(SeaLooks.None)));
        Assert.That(SeaLooks.NeedSingleLooks, Does.Not.Contain(SeaLooks.AllStars));
    }

    [Test]
    public void NoLookNoKeyword() => Assert.That(SeaLooks.Drawn(0f, 0f, 0f, 0f), Is.EqualTo(SeaLooks.None));

    [Test]
    public void ALookAloneHasItsOwnVariant()
    {
        Assert.That(SeaLooks.Drawn(0.5f, 0f, 0f, 0f), Is.EqualTo(SeaLooks.Blue));
        Assert.That(SeaLooks.Drawn(0f, 1f, 0f, 0f), Is.EqualTo(SeaLooks.Torn));
        Assert.That(SeaLooks.Drawn(0f, 0f, 1f, 0f), Is.EqualTo(SeaLooks.Glow));
        Assert.That(SeaLooks.Drawn(0f, 0f, 0f, 1f), Is.EqualTo(SeaLooks.Silver));
    }

    [Test]
    public void AnyMixIsDrawnByTheVariantThatHoldsThemAll()
    {
        for (int asked = 0; asked < 16; asked++)
            if (System.Numerics.BitOperations.PopCount((uint)asked) > 1)
                Assert.That(SeaLooks.Drawn(asked & 1, asked & 2, asked & 4, asked & 8), Is.EqualTo(SeaLooks.All), $"{asked}");
    }

    [Test]
    public void ABeachOrASteadyDuskIsDrawnByTheMixAndNothingAskedByNone()
    {
        foreach (string asked in SeaLooks.Every.Append(SeaLooks.None))
        {
            Assert.That(SeaLooks.For(asked, false, false), Is.EqualTo(asked));
            Assert.That(SeaLooks.For(asked, true, false), Is.EqualTo(SeaLooks.All));
            Assert.That(SeaLooks.For(asked, false, true), Is.EqualTo(SeaLooks.All));
        }
    }

    [Test]
    public void TheManyStarsAreMirroredByTheMixThatHoldsThemWhateverElseIsAsked()
    {
        foreach (string asked in SeaLooks.Every.Append(SeaLooks.None))
            foreach (bool single in new[] { false, true })
                Assert.That(SeaLooks.For(asked, false, true, single, true), Is.EqualTo(SeaLooks.AllStars));
    }

    [Test]
    public void LowDetailDrawsTheMixWithoutWhatNobodyMissesThereAndTheOldGameNothingNew()
    {
        foreach (string asked in SeaLooks.Every.Append(SeaLooks.None)) Assert.That(SeaLooks.For(asked, false, true, manyStars: true, low: true), Is.EqualTo(SeaLooks.AllLow));
        Assert.That(SeaLooks.For(SeaLooks.None, false, false, low: true), Is.EqualTo(SeaLooks.None));
        Assert.That(SeaLooks.For(SeaLooks.All, false, true, manyStars: true, lamp: true, low: true), Is.EqualTo(SeaLooks.AllStarsLamp), "the lamp's light lies in the water at low detail too");
    }

    [Test]
    public void OnlyTheMixAsksAboutTheBeachAndTheDusk()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shaders = Path.Combine(folder, "unity/Assets/Boat/Scripts/Sea/Shaders");
        Assert.That(File.ReadAllText(Path.Combine(shaders, "SeaLooks.hlsl")), Does.Match(@"#ifdef SEA_ALL\s+float4 _BeachLook;\s+float _DuskSteady;\s+#else\s+static const float4 _BeachLook = 0\.0;\s+static const float _DuskSteady = 0\.0;"));
        foreach (string other in new[] { "Sea.shader", "SeaShallows.hlsl", "SeaNear.hlsl" })
            Assert.That(File.ReadAllText(Path.Combine(shaders, other)), Does.Not.Match(@"float4? [^;(]*(_BeachLook|_DuskSteady)\b[^.<>]*;"), other);
    }

    [Test]
    public void TheShaderNamesTheKeywordsTheGameSets()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shaders = Path.Combine(folder, "unity/Assets/Boat/Scripts/Sea/Shaders");
        string known = File.ReadAllText(Path.Combine(shaders, "SeaLooks.hlsl"));
        foreach (string k in SeaLooks.Every) Assert.That(known, Does.Contain($"defined({k})"), k);
        var line = Regex.Matches(File.ReadAllText(Path.Combine(shaders, "Sea.shader")), @"multi_compile_fragment (.*)").Select(m => m.Groups[1].Value.Split(' ')).Single(l => l.Contains(SeaLooks.All));
        Assert.That(line.Where(k => k != "_"), Is.EquivalentTo(SeaLooks.Every));
    }
}
