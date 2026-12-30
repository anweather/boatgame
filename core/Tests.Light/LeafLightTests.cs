using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// The light through a leaf (#1122): nothing unless asked for, nothing away from the sun, the most looking straight toward it, a crown dark within and bright at its rim, the sky behind a leaf only once the sun is down; and the shader's numbers the same as these.
public class LeafLightTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    [Test]
    public void OnWithNoSwitchAndNothingWhenLeftOut()
    {
        Assert.That(LeafLight.Asked(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(LeafLight.Asked(new[] { "Boat.exe", "-not", "leaf-light" }), Is.EqualTo(0f));
        Assert.That(LeafLight.Asked(new[] { "Boat.exe", "-leaf-light" }), Is.EqualTo(1f));
        Assert.That(LeafLight.Asked(new[] { "Boat.exe", "-leaf-light", "0.5" }), Is.EqualTo(0.5f));
        foreach (float degrees in new[] { 75f, 7f, -6f, -40f }) Assert.That(LeafLight.Shown(0f, Up(degrees)), Is.EqualTo(Vector4.zero), $"the sun at {degrees}");
    }

    [Test]
    public void NothingChangesAwayFromTheSun()
    {
        for (float eyeToSun = -1f; eyeToSun <= 0f; eyeToSun += 0.05f)
            for (float turned = -1f; turned <= 1f; turned += 0.1f) Assert.That(LeafLight.Facing(turned, eyeToSun), Is.EqualTo(0f), $"{turned}, {eyeToSun}");
        foreach (float degrees in new[] { 75f, 29f, 7f, 3f })
        {
            var shown = LeafLight.Shown(1f, Up(degrees));
            Assert.That(shown.y, Is.EqualTo(0f).Within(1e-6f), $"the sky behind a leaf at {degrees}");
            Assert.That(shown.w, Is.EqualTo(0f).Within(1e-6f), $"a leaf's share of the sky at {degrees}");
        }
    }

    [Test]
    public void SharpestStraightTowardTheSunAndNoneOnALeafTurnedToIt()
    {
        float before = 0f;
        for (float a = 0.05f; a <= 1f; a += 0.05f)
        {
            float here = LeafLight.Toward(a);
            Assert.That(here, Is.GreaterThan(before));
            before = here;
        }
        Assert.That(LeafLight.Toward(1f), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(LeafLight.Toward(Mathf.Cos(45f * Mathf.Deg2Rad)), Is.LessThan(0.2f));
        Assert.That(LeafLight.Facing(-1f, 1f), Is.EqualTo(1f).Within(1e-5f), "the sun square on its back");
        Assert.That(LeafLight.Facing(0.8f, 1f), Is.EqualTo(0f), "a face the sun lights already");
    }

    [Test]
    public void ACrownIsDarkWithinAndBrightAtItsRim()
    {
        var sun = new Vector3(1f, 0f, 0f);
        Assert.That(LeafLight.Crown(new Vector3(1f, 0f, 0f), sun), Is.EqualTo(1f).Within(1e-4f), "the side toward the sun");
        Assert.That(LeafLight.Crown(new Vector3(0f, 1f, 0f), sun), Is.EqualTo(1f).Within(1e-2f), "the top");
        Assert.That(LeafLight.Crown(Vector3.zero, sun), Is.InRange(0.2f, 0.35f), "the middle");
        Assert.That(LeafLight.Crown(new Vector3(-1f, 0f, 0f), sun), Is.LessThan(0.1f), "the far side, behind it all");
        Assert.That(LeafLight.Crown(new Vector3(0f, 0f, 3f), sun), Is.EqualTo(1f), "beside it");
    }

    [Test]
    public void YellowerAndBrighterThanItsFace()
    {
        var frond = new Vector3(0.024f, 0.107f, 0.012f);
        var through = LeafLight.Tint(frond);
        Assert.That(through.x / through.y, Is.GreaterThan(frond.x / frond.y), "yellower");
        Assert.That(through.z / through.y, Is.LessThan(frond.z / frond.y), "less blue");
        Assert.That(through.y, Is.GreaterThan(frond.y), "brighter");
    }

    [Test]
    public void TheSkyComesThroughOnceTheSunIsDown()
    {
        Assert.That(LeafLight.Dusk(Up(4f)), Is.EqualTo(0f).Within(1e-6f));
        Assert.That(LeafLight.Dusk(Up(0f)), Is.InRange(0.3f, 0.8f));
        Assert.That(LeafLight.Dusk(Up(-3f)), Is.EqualTo(1f).Within(1e-6f));
        Assert.That(LeafLight.Dusk(Up(-40f)), Is.EqualTo(1f).Within(1e-6f), "all night");
        Assert.That(LeafLight.Spots(Up(7f)), Is.EqualTo(0f).Within(1e-6f), "no spots from a low sun");
        Assert.That(LeafLight.Spots(Up(60f)), Is.EqualTo(1f).Within(1e-6f));
    }

    [Test]
    public void WoodsDarkenWithTheSkyOnlyWhereAsked()
    {
        Assert.That(WoodsAtDusk.Asked(new[] { "Boat.exe" }), Is.False);
        Assert.That(WoodsAtDusk.Asked(new[] { "Boat.exe", "-all-new" }), Is.False);
        Assert.That(WoodsAtDusk.Asked(new[] { "Boat.exe", "-woods-at-dusk" }), Is.True);
    }

    static float CutShare(Vector4 dusk, float low, float open) => Mathf.Lerp(Mathf.Lerp(LeafLight.CutLeastSky, dusk.z, low), 1f, open) * dusk.x + dusk.y;

    static float LowAt(float degrees) => Mathf.Clamp01(1f - Up(degrees) / 0.3f);

    [Test]
    public void ByDayALeafIsLitToTheBitAsBefore()
    {
        foreach (float degrees in new[] { 18f, 29f, 45f, 75f })
        {
            Assert.That(LeafLight.Shown(1f, Up(degrees), true), Is.EqualTo(LeafLight.Shown(1f, Up(degrees))), $"the sun at {degrees}");
            Vector4 today = LeafLight.Dusked(1f, Up(degrees)), asked = LeafLight.Dusked(1f, Up(degrees), true);
            Assert.That(LowAt(degrees), Is.EqualTo(0f));
            for (float open = 0f; open <= 1f; open += 0.125f) Assert.That(CutShare(asked, 0f, open), Is.EqualTo(CutShare(today, 0f, open)), $"the sun at {degrees}, open {open}");
        }
    }

    [Test]
    public void ACrownKeepsItsNoonShareOfTheSkyAllNight()
    {
        foreach (float degrees in new[] { 10f, 3f, 0f, -3f, -9f, -60f })
        {
            var dusk = LeafLight.Dusked(1f, Up(degrees), true);
            for (float open = 0f; open <= 1f; open += 0.25f) Assert.That(CutShare(dusk, LowAt(degrees), open), Is.EqualTo(Mathf.Lerp(LeafLight.CutLeastSky, 1f, open)).Within(1e-6f), $"the sun at {degrees}, open {open}");
            Assert.That(dusk.w, Is.EqualTo(0f), "no sky from behind a cut leaf");
            Assert.That(LeafLight.Shown(1f, Up(degrees), true).y, Is.EqualTo(0f), "nor through any other");
        }
    }

    [Test]
    public void TheCutLeavesShaderKeepsTheseNumbers()
    {
        string shader = Script("Look/Shaders/CutLight.hlsl");
        Assert.That(float.Parse(Regex.Match(shader, @"\bCutLeastSky = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture), Is.EqualTo(LeafLight.CutLeastSky));
        Assert.That(float.Parse(Regex.Match(shader, @"\bCutDuskFrom = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture), Is.EqualTo(0.3f));
        foreach (string number in new[] { "x", "y", "z", "w" }) Assert.That(shader, Does.Contain("_LeafDusk." + number));
        foreach (string leaf in new[] { "Look/Shaders/CutLeaf.shader", "Look/Shaders/TreePicture.shader", "Look/Shaders/ForestTree.shader", "Look/Shaders/Grass.shader" }) Assert.That(Script(leaf), Does.Not.Match(@"#pragma \w+ [^\n]*DUSK"), leaf);
    }

    [Test]
    public void TheShadersNumbersAreThese()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        string shader = File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts/Light/Shaders/LeafLight.hlsl"));
        var ours = new Dictionary<string, float>
        {
            ["Broad"] = LeafLight.Broad, ["Sharp"] = LeafLight.Sharp, ["Edge"] = LeafLight.Edge, ["Turned"] = LeafLight.Turned, ["Bright"] = LeafLight.Bright, ["Yellower"] = LeafLight.Yellower,
            ["Bluer"] = LeafLight.Bluer, ["Held"] = LeafLight.Held, ["Greener"] = LeafLight.Greener, ["Soft"] = LeafLight.Soft, ["Dense"] = LeafLight.Dense,
        };
        foreach (var (name, value) in ours)
        {
            var said = Regex.Match(shader, $@"\bLeaf{name} = ([\d.]+)");
            Assert.That(said.Success, Is.True, name);
            Assert.That(float.Parse(said.Groups[1].Value, CultureInfo.InvariantCulture), Is.EqualTo(value), name);
        }
    }

    static string Script(string at)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        return File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts", at));
    }

    [TestCase("KIT_WET KIT_CUT", "Materials/Shaders/Kit.shader")]
    [TestCase("SAND_RUNS", "Land/Shaders/Land.shader")]
    [TestCase("GROUND_UNDERFOOT", "Look/Shaders/Grass.shader", "City/Game/Shaders/TestGround.shader")]
    [TestCase("GREAT_SHADOW", "Land/Shaders/CliffRock.shader", "Life/Shaders/Reef.shader", "Look/Shaders/Bird.shader")]
    [TestCase("SEA_MET", "Sea/Shaders/Sea.shader")]
    public void WhatIsOffIsNotCompiledIn(string words, params string[] shaders)
    {
        foreach (string word in words.Split(' ')) Assert.That(Script("Sky/LooksCompiled.cs"), Does.Contain($"\"{word}\""));
        foreach (string shader in shaders) Assert.That(Script(shader), Does.Match($@"#pragma multi_compile\w* _ {words}\r?\n"), shader);
    }

    [TestCase("Sea/Shaders/SeaWhale.hlsl", "SEA_MET")]
    public void WithoutItsWordTheAnswerIsAConstantNo(string shader, string word) =>
        Assert.That(Script(shader), Does.Match($@"#if[^\n]*{word}[^\n]*\s+return [^;]+;\s+#else\s+return false;\s+#endif"));

    [Test]
    public void WhatEverybodyHasNeedsNoWord()
    {
        Assert.That(Script("Light/Shaders/LeafLight.hlsl"), Does.Match(@"bool LeafLit\(\)\s+\{\s+return _LeafLight\.x > 0\.0;\s+\}"));
        foreach (string shader in new[] { "Look/Shaders/Palm.shader", "Look/Shaders/PalmStand.shader", "Look/Shaders/ForestTree.shader", "Look/Shaders/Grass.shader", "Materials/Shaders/Kit.shader" })
            Assert.That(Script(shader), Does.Not.Match(@"#pragma \w+ [^\n]*(LEAF_LIT|KIT_LEAF|GROUND_LEGEND)"), shader);
        foreach (string shader in new[] { "Land/Shaders/Land.shader", "Look/Shaders/ForestTree.shader", "Look/Shaders/Grass.shader" })
        {
            Assert.That(Script(shader), Does.Not.Contain("GROUND_NEW"), shader);
            Assert.That(Script(shader), Does.Match(@"#define GREAT_SHADOW 1\r?\n\s*#include \S+GreatShadow\.hlsl"), shader);
        }
    }
}
