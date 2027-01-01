// The ground's pieces drawn with what lies near the eye (UnderfootNear, #1709): one takes it on before the shader shows any of it and lets it go well after, the distance is the shader's own, and the ground asks for its word a piece at a time.
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class UnderfootNearTests
{
    static string Script(string at)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        return File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts", at));
    }

    [Test]
    public void APieceHasItBeforeAnyOfItShows()
    {
        var said = Regex.Match(Script("Look/Shaders/Underfoot.hlsl"), @"\bFloorTo = ([\d.]+)");
        Assert.AreEqual(UnderfootNear.FloorTo, float.Parse(said.Groups[1].Value, CultureInfo.InvariantCulture));
        Assert.Greater(UnderfootNear.Within, UnderfootNear.FloorTo + 2f * UnderfootNear.LooksPast);
        Assert.Greater(UnderfootNear.Till, UnderfootNear.Within + 2f * UnderfootNear.LooksPast);
    }

    [Test]
    public void StandingOnTheLineChangesNothing()
    {
        Assert.IsTrue(UnderfootNear.At(45f, false));
        Assert.IsFalse(UnderfootNear.At(50f, false));
        Assert.IsTrue(UnderfootNear.At(50f, true));
        Assert.IsFalse(UnderfootNear.At(55f, true));
    }

    [Test]
    public void APieceIsAsFarAsItsNearestPoint()
    {
        Vector3 lo = new(0f, -1f, 0f), hi = new(48f, 3f, 48f);
        Assert.AreEqual(0f, UnderfootNear.Away(new Vector3(20f, 1f, 30f), lo, hi));
        Assert.AreEqual(5f, UnderfootNear.Away(new Vector3(-3f, 7f, 30f), lo, hi), 1e-4f);
    }

    [Test]
    public void TheGroundTakesTheWordFromItsMaterialAndNoGlobalOne()
    {
        string land = Script("Land/Shaders/Land.shader");
        Assert.That(land, Does.Match(@"#pragma multi_compile_local _ LAND_UNDERFOOT LAND_LEFT ROCK_WORN\r?\n"));
        Assert.That(land, Does.Not.Match(@"#pragma \w+ [^\n]*GROUND_UNDERFOOT"));
        Assert.That(Script("Land/Raising/UnderfootStep.cs"), Does.Contain("\"LAND_UNDERFOOT\""));
    }

    [Test]
    public void SandTooLowForMudOrShellsIsBareSand()
    {
        string land = Script("Land/Shaders/Land.shader");
        Assert.That(land, Does.Contain("smoothstep(MudFrom, "));
        Assert.That(land, Does.Contain("smoothstep(RubbleFrom, "));
        Assert.That(land, Does.Match(@"bool floorStrewn = \(_FloorOpen\.y > 0\.0 && p\.y - _SeaLevel > MudFrom\) \|\| \(_FloorOpen\.z > 0\.0 && p\.y - _SeaLevel > RubbleFrom\);"));
        Assert.That(land, Does.Match(@"bool bareSandHere = [^;]*!floorStrewn"));
        Assert.That(land, Does.Match(@"bool floorOnSand = [^;]*\|\| floorStrewn;"));
    }

    [Test]
    public void OfTwoIslandsWithStreamsTheNearerDrawsThem()
    {
        Assert.IsTrue(UnderfootNear.StreamsTake(100f, false, false, 0f));
        Assert.IsFalse(UnderfootNear.StreamsTake(100f, false, true, 105f));
        Assert.IsTrue(UnderfootNear.StreamsTake(100f, false, true, 120f));
        Assert.IsTrue(UnderfootNear.StreamsTake(200f, true, true, 200f));
        Assert.IsFalse(UnderfootNear.StreamsTake(400f, true, true, 400f));
    }
}
