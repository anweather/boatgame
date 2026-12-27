using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;

// The clear water under the surface and its line (-under-clear, UnderwaterClear): on with the other looks (D65) and left out by its name; the water round the eye read back from its heights; a view all over, all under or cut by the line, sliding from one to the other with no jump; a splash once a crossing and none for a lap at the lens; deep water bluer and darker, shoal water greener; the bed's fall round the eye; and which face of the sea one sees said by its triangles, never by a normal that leaves the surf and a great wave's slope out.
public class UnderwaterClearTests
{
    static UnderwaterClear.Line Level(float depth, Vector2 slope = default) =>
        UnderwaterClear.Seen(UnderwaterClear.Round(off => Vector2.Dot(off, slope), -depth), Vector3.forward, Vector3.right, Vector3.up, Mathf.Tan(30f * Mathf.Deg2Rad), 16f / 9f);

    [Test]
    public void OnWithEveryLookAndLeftOutByItsNameOrWithThemAll()
    {
        Assert.That(UnderwaterClear.Asked(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(UnderwaterClear.Asked(new[] { "Boat.exe", AllNew.Without, "under-clear" }), Is.EqualTo(0f));
        Assert.That(UnderwaterClear.Asked(new[] { "Boat.exe", AllNew.Without, "all-looks" }), Is.EqualTo(0f));
        Assert.That(UnderwaterClear.Asked(new[] { "Boat.exe", UnderwaterClear.Flag, "0" }), Is.EqualTo(0f));
    }

    [Test]
    public void TheWaterRoundTheEyeIsReadFromItsHeights()
    {
        var water = UnderwaterClear.Round(off => 0.3f + 0.1f * off.x - 0.2f * off.y + 0.05f * off.x * off.x + 0.02f * off.y * off.y + 0.03f * off.x * off.y, -0.7f);
        Assert.That(water.depth, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(water.slope.x, Is.EqualTo(0.1f).Within(1e-4f));
        Assert.That(water.slope.y, Is.EqualTo(-0.2f).Within(1e-4f));
        Assert.That(water.bend.x, Is.EqualTo(0.05f).Within(1e-4f));
        Assert.That(water.bend.y, Is.EqualTo(0.02f).Within(1e-4f));
        Assert.That(water.bend.z, Is.EqualTo(0.03f).Within(1e-4f));
    }

    [Test]
    public void TheViewIsOverCutOrUnderAndTheShareFallsWithNoJump()
    {
        Assert.That(Level(-0.3f).side, Is.EqualTo(UnderwaterClear.Over));
        Assert.That(Level(0f).side, Is.EqualTo(UnderwaterClear.Cut));
        Assert.That(Level(0f).overShare, Is.EqualTo(0.5f).Within(1e-3f));
        Assert.That(Level(0.3f).side, Is.EqualTo(UnderwaterClear.Under));
        float was = 1f;
        for (float depth = -0.2f; depth <= 0.2f; depth += 0.002f)
        {
            float share = Level(depth).overShare;
            Assert.That(share, Is.LessThanOrEqualTo(was + 1e-5f));
            Assert.That(was - share, Is.LessThan(0.03f));
            was = share;
        }
    }

    [Test]
    public void ASteepSeaCutsTheViewLonger()
    {
        Assert.That(Level(0.14f).side, Is.EqualTo(UnderwaterClear.Under));
        Assert.That(Level(0.14f, new Vector2(0.5f, 0f)).side, Is.EqualTo(UnderwaterClear.Cut));
    }

    [Test]
    public void FarFromTheLineOneHeightIsEnoughAndSaysTheSame()
    {
        Assert.That(UnderwaterClear.FarFromTheLine(0.9f), Is.False);
        foreach (float depth in new[] { -1.2f, 1.2f })
        {
            Assert.That(UnderwaterClear.FarFromTheLine(depth), Is.True);
            var (water, line) = UnderwaterClear.Still(0.4f, 0.4f - depth);
            Assert.That(water.depth, Is.EqualTo(depth).Within(1e-6f));
            Assert.That(line.side, Is.EqualTo(Level(depth, new Vector2(1f, 0f)).side));
            Assert.That(line.overShare, Is.EqualTo(Level(depth).overShare));
        }
    }

    [Test]
    public void ThingsAreNoLargerOnceTheLineHasLeftTheView()
    {
        Assert.That(UnderwaterClear.Larger(0f), Is.EqualTo(0f));
        Assert.That(UnderwaterClear.Larger(0.5f), Is.EqualTo(UnderwaterClear.LargerNear).Within(1e-6f));
    }

    [Test]
    public void ASplashOnceACrossingAndNoneForALapAtTheLens()
    {
        var crossing = new UnderwaterClear.Crossing();
        Assert.That(crossing.Step(UnderwaterClear.Over, -1f), Is.EqualTo(UnderwaterClear.Unbroken));
        Assert.That(crossing.Step(UnderwaterClear.Cut, -0.05f), Is.EqualTo(UnderwaterClear.Unbroken));
        Assert.That(crossing.Step(UnderwaterClear.Cut, 0.01f), Is.EqualTo(UnderwaterClear.WentUnder));
        Assert.That(crossing.Step(UnderwaterClear.Cut, -0.01f), Is.EqualTo(UnderwaterClear.Unbroken));
        Assert.That(crossing.Step(UnderwaterClear.Cut, 0.01f), Is.EqualTo(UnderwaterClear.Unbroken));
        Assert.That(crossing.Step(UnderwaterClear.Under, 0.5f), Is.EqualTo(UnderwaterClear.Unbroken));
        Assert.That(crossing.Step(UnderwaterClear.Over, -0.5f), Is.EqualTo(UnderwaterClear.CameUp));
        Assert.That(crossing.Step(UnderwaterClear.Over, -0.5f), Is.EqualTo(UnderwaterClear.Unbroken));
    }

    [Test]
    public void DeeperIsDarkerAndBluerAndOverSandGreener()
    {
        Color At(float under, float bed) => UnderwaterClear.Level(new Color(0.3f, 0.4f, 0.5f), Color.white, 0.9f, 1f, under, bed);
        Color near = At(1f, 100f), deep = At(20f, 100f), sand = At(1f, 2f);
        Assert.That(deep.b, Is.LessThan(near.b));
        Assert.That(deep.b, Is.GreaterThan(0.4f * near.b));
        Assert.That(deep.r / deep.b, Is.LessThan(0.1f * near.r / near.b));
        Assert.That(deep.g / deep.b, Is.LessThan(near.g / near.b));
        Assert.That(sand.g / sand.b, Is.GreaterThan(1.3f * near.g / near.b));
    }

    [Test]
    public void ANightHasNoSunInTheWater()
    {
        Assert.That(UnderwaterClear.SunThrough(1f, -0.1f), Is.EqualTo(0f));
        Assert.That(UnderwaterClear.SunThrough(1f, 0.5f), Is.EqualTo(1f));
        Assert.That(UnderwaterClear.SunThrough(0.3f, 0.5f), Is.EqualTo(0.3f).Within(1e-6f));
    }

    [Test]
    public void TheBedsFallIsReadRoundTheEye()
    {
        var slope = UnderwaterClear.Bed(off => 20f + 0.5f * off.x);
        Assert.That(slope.x, Is.EqualTo(20f).Within(1e-4f));
        Assert.That(slope.y, Is.EqualTo(0.5f).Within(1e-4f));
        Assert.That(slope.z, Is.EqualTo(0f).Within(1e-4f));
        Assert.That(UnderwaterClear.Bed(off => 1000f).x, Is.EqualTo(UnderwaterClear.OpenBed));
    }

    [Test]
    public void WhichFaceOfTheSeaIsSeenIsSaidByItsTriangles()
    {
        var (at, corners, _) = SeaRings.Grid(new List<float> { -2f, -1f, 0f, 1f, 3f });
        for (int k = 0; k < corners.Length; k += 3)
            Assert.That(Vector3.Cross(at[corners[k + 1]] - at[corners[k]], at[corners[k + 2]] - at[corners[k]]).y, Is.GreaterThan(0f), "the front of every triangle is its top");
        string sea = Shader("Sea.shader");
        Assert.That(sea, Does.Contain("half4 Frag(Varyings input, bool front : SV_IsFrontFace)"));
        Assert.That(sea, Does.Contain("if (under == front && -mul((float3x3)UNITY_MATRIX_V, fromEye).z < _UnderLine.w) discard;"));
        Assert.That(sea, Does.Contain("return half4(front ? UnderOpen(normalize(fromEye)) : fromBelow, 1.0);"));
    }

    static string Shader(string name, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sea/Shaders", name));
}
