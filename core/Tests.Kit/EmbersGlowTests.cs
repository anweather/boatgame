using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// No coal of a fire is only painted red (#647): the look CityLooks.Ember glows by the alpha of its colour (KitEmbers) under whatever name it is laid, and every file that makes a material or a palette out of looks hands their colours through it. A new way of drawing by looks is found here, and so is a coal painted in another red.
public class EmbersGlowTests
{
    static readonly string Scripts = Found();

    static string Found()
    {
        var at = new DirectoryInfo(AppContext.BaseDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        return Path.Combine(at.FullName, "unity", "Assets", "Boat", "Scripts");
    }

    static IEnumerable<(string name, string text)> Code() => Directory.EnumerateFiles(Scripts, "*.cs", SearchOption.AllDirectories)
        .Select(f => (Path.GetRelativePath(Scripts, f).Replace('\\', '/'), File.ReadAllText(f)));

    [TestCase("")]
    [TestCase(KitMesh.Indoors)]
    [TestCase(KitMesh.Sheltered)]
    [TestCase(KitMesh.Sooted)]
    [TestCase(KitMesh.Afar)]
    [TestCase(KitMesh.Worn)]
    public void ACoalIsKnownUnderEveryNameItIsLaidUnder(string laid)
    {
        Assert.AreEqual(0f, KitEmbers.In(CityLooks.Ember + laid, KitMesh.ColourOf(CityLooks.Ember + laid)).a);
    }

    [Test]
    public void NothingElseTheKitDrawsHasACoalsColour()
    {
        foreach (string look in CityLooks.All.Select(l => l.id).Concat(CityLooks.Shared).Distinct().Where(l => l != CityLooks.Ember))
            Assert.AreEqual(1f, KitEmbers.In(look, KitMesh.ColourOf(look)).a, look);
    }

    static readonly Dictionary<string, string> NoLooks = new()
    {
        ["Materials/StandInLooks.cs"] = "makes the material, for whoever asks",
        ["Materials/MaterialLibrary.cs"] = "makes the material, for whoever asks",
        ["Materials/MaterialFaces.cs"] = "the face of it",
        ["Materials/ColourTable.cs"] = "makes the table, for whoever asks",
        ["Boats/BoatStandIns.cs"] = "a boat from far off: hull, deck and sail, no fire",
        ["CastleTown/InWorld/CastleDrawn.cs"] = "its fires are stuffs of its own that glow (CastleStuff.Lamp)",
        ["City/Scene/CapFolkShown.cs"] = "people",
        ["City/Scene/CityFolkDrawn.cs"] = "people and what they hold",
        ["City/Scene/TownFolkShown.cs"] = "people",
        ["Play/RobotBodyThread.cs"] = "people",
        ["City/Scene/CityGround.cs"] = "the ground and its paving",
        ["City/Scene/CityHouses.cs"] = "walls and roofs in colours of their own",
    };

    [Test]
    public void WhoeverMakesAMaterialOrAPaletteOfLooksLetsTheirCoalsGlow()
    {
        var makes = new Regex(@"StandInLooks\.Paletted\(|new ColourTable\(|\.Averaging\(|SetPixel\([^;]*ColourOf\(");
        var missed = Code().Where(c => !c.name.Contains("/Tests/") && !c.name.Contains("/Editor/") && makes.IsMatch(c.text) && !NoLooks.ContainsKey(c.name))
            .Where(c => !c.text.Contains("KitGlows.") && !c.text.Contains("KitEmbers.")).Select(c => c.name).ToList();
        Assert.IsEmpty(missed, "a coal drawn here is only painted red: its material goes through KitGlows.Own or KitGlows.Embers, its colour through KitEmbers.In");
    }

    [Test]
    public void EveryFireOfTheListIsLaidInTheLookThatGlows()
    {
        var laid = Code().Where(c => c.name.StartsWith("IslandMaker/") || c.name.StartsWith("Boats/") || c.name.StartsWith("City/"))
            .Select(c => (c.name, many: Regex.Matches(c.text, @"CityLooks\.Ember\b").Count)).Where(c => c.many > 0).ToList();
        foreach (var (name, many) in laid) TestContext.Out?.WriteLine($"{name}: {many}");
        Assert.Greater(laid.Count, 25);
        var ownRed = Code().Where(c => c.name != "Kit/CityLooks.cs").Where(c => Regex.IsMatch(c.text, "\"kit\\.ember")).Select(c => c.name).ToList();
        Assert.IsEmpty(ownRed);
    }

    [Test]
    public void NoCoalAmongSootIsPaintedWithARedBoard()
    {
        var painted = new Regex(@"CityLooks\.(Soot|Ember) : CityLooks\.(RedBoard|OchreBoard|RustBoard|OldRed|FlameDeep)\b|j == 0 \? CityLooks\.RedBoard : CityLooks\.OchreBoard");
        Assert.IsEmpty(Code().Where(c => painted.IsMatch(c.text)).Select(c => c.name).ToList(), "a coal in a board's paint is only red: it is laid in CityLooks.Ember");
    }

    [Test]
    public void NoMaterialOfOursLaysADetailOverItsPaintingWhereTheCoalsNumberLies()
    {
        foreach (string file in Directory.EnumerateFiles(Path.Combine(Scripts, "..", "Materials"), "*.mat"))
            StringAssert.Contains("_DetailAlbedoMapScale: 1\n", File.ReadAllText(file) is var text && text.Contains("_DetailAlbedoMapScale") ? text : "_DetailAlbedoMapScale: 1\n", file);
    }
}
