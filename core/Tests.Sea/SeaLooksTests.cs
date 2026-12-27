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
        Assert.That(new[] { SeaLooks.None, SeaLooks.All }.Concat(SeaLooks.NeedSingleLooks), Is.EquivalentTo(SeaLooks.Every.Where(k => k != SeaLooks.AllStars && k != SeaLooks.AllStarsLamp && k != SeaLooks.AllLow).Append(SeaLooks.None)));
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
        Assert.That(SeaLooks.For(SeaLooks.None, false, true, manyStars: true, lamp: true, low: true), Is.EqualTo(SeaLooks.AllStarsLamp));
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

    static string Boat(string at, [System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", at));

    [Test]
    public void ABuildHoldsFortyFormsOfTheSeasPixels()
    {
        var rows = Regex.Matches(Boat("Sea/Shaders/Sea.shader"), @"#pragma multi_compile\w* ([^\r\n]*\bSEA_[^\r\n]*)").Select(m => m.Groups[1].Value.Split(' ', System.StringSplitOptions.RemoveEmptyEntries)).ToArray();
        int forms = rows.Aggregate(1, (all, row) => all * row.Except(SeaLooks.NeedSingleLooks).Count());
        Assert.That(forms, Is.EqualTo(40), "a word more doubles what every build compiles: carry a passing look by SEA_MET (LooksCompiled)");
    }

    [Test]
    public void TheChalksMilkIsCarriedByTheWordForWhatIsMetAndAsksNothingWithoutIt()
    {
        string sea = Boat("Sea/Shaders/Sea.shader"), without = Regex.Replace(sea, @"#ifdef SEA_MET.*?#endif", "", RegexOptions.Singleline);
        Assert.That(sea, Does.Contain("[branch] if (_SeaChalkMilk.w > 0.0) milk = SeaChalkMilk("));
        Assert.That(without, Does.Not.Contain("SeaChalkMilk(").And.Not.Contain("milk"));
        Assert.That(Boat("Sea/Shaders/SeaChalkMilk.hlsl"), Does.Match(@"#ifdef SEA_MET\r?\nfloat4 _SeaChalkMilk;"));
        Assert.That(Boat("World/LooksCompiled.cs"), Does.Match(@"SetKeyword\(SeaMet, Any\([^)]*Word\.Milk"));
        Assert.That(Boat("Sea/SeaMilk.cs"), Does.Contain("LooksCompiled.Milk(middleReachThick.w > 0f)"));
    }

    [Test]
    public void TheRunOffIsCarriedByTheWordForWhatIsMetAndLeavesNoNumbersWhenItGoes()
    {
        string sea = Boat("Sea/Shaders/Sea.shader"), without = Regex.Replace(sea, @"#ifdef SEA_MET.*?#endif", "", RegexOptions.Singleline), handed = Boat("Sea/SeaRunOff.cs");
        Assert.That(sea, Does.Match(@"float2 fan = 0\.0;\s*\[branch\] if \(_SeaFans\[0\]\.z > 0\.0\)\s*\{\s*fan = FanAt\([^;]*;\s*color = FanOver\("));
        Assert.That(Regex.Matches(sea, @"\bFanAt\(|\bFanOver\(").Count, Is.EqualTo(2), "nowhere else, for elsewhere it would be paid for with no stain about");
        Assert.That(sea, Does.Contain("[branch] if (fan.x > 0.0) color = FanHides("));
        Assert.That(without, Does.Not.Contain("Fan"));
        Assert.That(Boat("World/LooksCompiled.cs"), Does.Match(@"SetKeyword\(SeaMet, Any\([^)]*Word\.RunOff"));
        Assert.That(handed, Does.Match(@"None\(\)\s*\{\s*System\.Array\.Clear\(fans, 0, Most\);\s*Shader\.SetGlobalVectorArray\(FansId, fans\);"));
    }

    [Test]
    public void AMurkWithNoStormHandedPalesNothing() =>
        Assert.That(Boat("Sea/Shaders/SeaStorm.hlsl"), Does.Contain("(_SeaStorm.x > 0.0 ? saturate(_StormMurk) : 0.0) * WavesSeen"), "the milky sea wears the storm's word with no storm about");

    [Test]
    public void AWhaleGoneLeavesNoNumbersForWhatElseWearsHerWord() =>
        Assert.That(Boat("Sea/SeaBodies.cs"), Does.Match(@"SetGlobalVector\(CountsId, new Vector4\(bodies, printed, 0f, 0f\)\);\s+if \(!drawn\) return;"));
}
