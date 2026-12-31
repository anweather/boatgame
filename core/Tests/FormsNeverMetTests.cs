// The shader forms a build leaves out (FormsNeverMet) and what each reason rests on, read from the game's scenes, materials and code: a scene with another fog, a light with a hard shadow or a skyless look drawn many at once turns one of these red, and then its rule goes, not the test.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class FormsNeverMetTests
{
    const string OneRing = "_MAIN_LIGHT_SHADOWS", Cookie = "_LIGHT_COOKIES";
    static readonly string[][] Fogs = { new string[0], new[] { "FOG_EXP" }, new[] { FormsNeverMet.GameFog } };
    static readonly string[][] Suns = { new[] { OneRing }, new[] { FormsNeverMet.Rings } };

    static string Boat
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/Boat"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity/Assets/Boat");
        }
    }

    static IEnumerable<(string name, string text)> Files(string kind) =>
        Directory.GetFiles(Boat, kind, SearchOption.AllDirectories).Where(f => Path.GetFileName(f) != "FormsNeverMet.cs").Select(f => (Path.GetFileNameWithoutExtension(f), File.ReadAllText(f)));

    static string[][] Mixes(params string[][][] rows) => rows.Aggregate(new[] { new string[0] }, (sets, row) => sets.SelectMany(s => row.Select(w => s.Concat(w).ToArray())).ToArray());

    static string[][] OnOrOff(string word) => new[] { new string[0], new[] { word } };

    static string[][] Kept(string[][] forms)
    {
        var against = FormsNeverMet.Against(forms);
        return forms.Where((_, i) => against[i] == null).ToArray();
    }

    static readonly string[][] House = Mixes(Fogs, Suns, OnOrOff(FormsNeverMet.Soft), OnOrOff(FormsNeverMet.NoSky), OnOrOff(FormsNeverMet.ManyInOneDraw), OnOrOff(Cookie));

    [Test]
    public void NoThingInTheKitsPaintAsksForAGlowByTheWordEveryMaterialOfItHasSwitchedOff()
    {
        foreach (var (name, text) in Files("*.cs").Where(f => f.name is not ("MaterialLibrary" or "FormsNeverMetTests")))
            Assert.That(text, Does.Not.Contain("\"_EmissionColor\""), $"{name}: a coal or a glass glows by KitGlows; _EMISSION is off, and in a build it is not there at all");
        Assert.That(File.ReadAllText(Path.Combine(Boat, "Scripts/Materials/Shaders/KitPatches.hlsl")), Does.Contain("+ _KitGlow.z)"), "what KitGlows gives is read by the kit's shader");
    }

    [Test]
    public void AHousesFormsAreThreeSixteenthsOfTheirMixes()
    {
        Assert.That(House, Has.Length.EqualTo(96));
        Assert.That(Kept(House), Has.Length.EqualTo(18));
    }

    [Test]
    public void EveryFormLeftOutHasOneLeftInItsPlace()
    {
        var against = FormsNeverMet.Against(House);
        var kept = Kept(House).Select(f => new HashSet<string>(f)).ToList();
        for (int i = 0; i < House.Length; i++)
        {
            var form = new HashSet<string>(House[i]);
            foreach (var _ in FormsNeverMet.Rules)
                form = FormsNeverMet.Rules.FirstOrDefault(r => r.never(form))?.InItsPlace(form) ?? form;
            Assert.That(kept.Any(k => k.SetEquals(form)), Is.True, string.Join(" ", House[i]) + ", left out by: " + against[i]?.name);
        }
    }

    [TestCase(OneRing, TestName = "A night with no moon and no fire keeps its form")]
    [TestCase(OneRing, FormsNeverMet.Soft, TestName = "A night with no moon beside a fire that throws shadows keeps its form")]
    [TestCase(FormsNeverMet.Rings, FormsNeverMet.Soft, Cookie, TestName = "The giant bird's shadow on the sun keeps its form")]
    public void WhatTheGameMeetsStays(params string[] words)
    {
        var form = new HashSet<string>(words.Append(FormsNeverMet.GameFog));
        Assert.That(Kept(House).Any(form.SetEquals), Is.True);
    }

    [Test]
    public void AShaderWithoutTheWordInItsPlaceLosesNothing()
    {
        var fogByNumber = Mixes(OnOrOff(OneRing), OnOrOff(Cookie));
        var ringsWrittenIn = Mixes(Suns, OnOrOff("LOD_FADE_CROSSFADE"));
        Assert.That(Kept(fogByNumber), Has.Length.EqualTo(fogByNumber.Length));
        Assert.That(Kept(ringsWrittenIn), Has.Length.EqualTo(ringsWrittenIn.Length));
    }

    [Test]
    public void EveryScenesFogIsTheGamesOrNone()
    {
        var other = Files("*.unity").Where(s => s.text.Contains("\n  m_Fog: 1\n") && !s.text.Contains("\n  m_FogMode: 3\n")).Select(s => s.name);
        Assert.That(other, Is.EqualTo(new[] { "CityTestGround" }), "the test ground is pictured in the Editor alone, which compiles what it asks for");
        var written = Files("*.cs").SelectMany(f => Regex.Matches(f.text, @"FogMode\.(\w+)").Select(m => f.name + " " + m.Groups[1].Value));
        Assert.That(written, Is.EquivalentTo(new[] { "SkyPart ExponentialSquared", "TestGroundSky Exponential" }));
        Assert.That(Files("*.cs").Where(f => Regex.IsMatch(f.text, @"RenderSettings\.fog\s*=(?!\s*true)")).Select(f => f.name), Is.Empty);
    }

    [Test]
    public void EveryShadowIsSoft()
    {
        Assert.That(Files("*.cs").Where(f => f.text.Contains("LightShadows." + "Hard")).Select(f => f.name), Is.Empty);
        foreach (string kind in new[] { "*.unity", "*.prefab" })
            Assert.That(Files(kind).Where(s => Regex.IsMatch(s.text, @"\n  m_Shadows:\n    m_Type: 1\n")).Select(s => s.name), Is.Empty);
    }

    [Test]
    public void NoSkylessLookIsDrawnManyAtOnce()
    {
        var skyless = Files("*.mat").Where(m => m.text.Contains("\n  - " + FormsNeverMet.NoSky + "\n")).ToList();
        Assert.That(skyless.Select(m => m.name), Is.EqualTo(new[] { "Bilge water below a deck" }));
        Assert.That(skyless.Where(m => m.text.Contains("m_EnableInstancingVariants: 1")).Select(m => m.name), Is.Empty);
        Assert.That(Files("*.cs").Where(f => f.text.Contains('"' + FormsNeverMet.NoSky + '"')).Select(f => f.name), Is.EqualTo(new[] { "BoatsPart" }));
    }

    [Test]
    public void APavedFloorInRockIsOfOneKindAndOneMaterialAsksForIt()
    {
        var kinds = new[] { new string[0] }.Concat(new[] { "_ROCK_COLUMNS", "_ROCK_LAYERS", "_ROCK_GORGE", "_ROCK_GORGE_LAYERS", "_ROCK_PEAK", "_ROCK_STEM", "_ROCK_POOLS" }.Select(k => new[] { k })).ToArray();
        var rock = Mixes(new[] { new[] { FormsNeverMet.GameFog } }, kinds, OnOrOff("STAND_IN_FADES"), OnOrOff("DARK_PLACES"), OnOrOff(FormsNeverMet.Paved));
        Assert.That(rock, Has.Length.EqualTo(64));
        Assert.That(Kept(rock), Has.Length.EqualTo(34));
        var asks = Directory.GetFiles(Path.Combine(Boat, ".."), "*.mat", SearchOption.AllDirectories).Where(f => File.ReadAllText(f).Contains(FormsNeverMet.Paved)).ToArray();
        Assert.That(asks.Select(Path.GetFileName), Is.EqualTo(new[] { "Hollow rock.mat" }));
        Assert.That(File.ReadAllText(asks[0]), Does.Not.Match("_ROCK_(COLUMNS|LAYERS|GORGE|PEAK|STEM|POOLS)|STAND_IN_FADES"));
        Assert.That(Files("*.cs").Where(f => f.text.Contains('"' + FormsNeverMet.Paved)).Select(f => f.name), Is.Empty);
    }

    [Test]
    public void TheSkyIsLaidRoundAMountainsCoastOnlyWhileNoCloudGoesRoundIt()
    {
        var over = Mixes(new[] { new string[0], new[] { "SKY_ALL" } }, OnOrOff(FormsNeverMet.Mountain), OnOrOff(FormsNeverMet.Coast));
        Assert.That(over, Has.Length.EqualTo(8));
        Assert.That(Kept(over), Has.Length.EqualTo(6));
        string clouds = Files("CloudFeature.cs").Single().text, sky = Files("SkyMountain.cs").Single().text;
        Assert.That(clouds, Does.Contain("bool round = theSky.InScene.RoundAMountain;").And.Contain("over.coast = theSky.InScene is { mountainStands: true } && !round;"));
        Assert.That(Regex.Matches(clouds + sky, @"GlobalKeyword\.Create\(SkyParts\.Coast\)|SetKeyword\(Coast, d\.coast\)"), Has.Count.EqualTo(2), "one place turns it");
        Assert.That(sky, Does.Contain("if (round) Shader.EnableKeyword(CloudsBeforeLand.Keyword);"));
    }

    [TestCase("CutLeaf", "ShadowCaster", "_ CUT_STOOD CUT_PALM CUT_GARDEN")]
    [TestCase("CutLeaf", "DepthOnly", "_ CUT_STOOD CUT_PALM CUT_GARDEN PLANTS_TOGETHER")]
    [TestCase("CutLeaf", "DepthNormals", "_ CUT_STOOD CUT_PALM CUT_GARDEN PLANTS_TOGETHER")]
    [TestCase("Spray", "Spray", "_ _FALLING _MIST _CLOUD _TORN")]
    public void AWordIsDeclaredOnceInAPass(string shader, string pass, string words)
    {
        string text = Files(shader + ".shader").Single().text, own = Regex.Split(text, @"Name """ + pass + @"""")[1].Split("ENDHLSL")[0];
        Assert.That(Regex.Match(own, @"#pragma multi_compile_local (.*)").Groups[1].Value.Trim(), Is.EqualTo(words), "Unity calls a word in two declarations of a pass an error, and the build is refused");
        Assert.That(own, Does.Not.Match(@"#pragma multi_compile_local_(vertex|fragment) _ (CUT_|_FALLING|_MIST)"));
    }
}
