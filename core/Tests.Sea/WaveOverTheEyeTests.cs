using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;

// A wave that stands higher than the eye over a beach's shallows is water over the horizon as under it (SeaNear.hlsl's SheetDeep, said again in plain code, and Sea.shader's edge of the wash), the wash's thin edge is where it was, and what lies over the waterline of the bed (the skin, Waterline.shader) is drawn only where the sea has drawn nothing.
public class WaveOverTheEyeTests
{
    const float Strays = 0.15f, Grazes = 0.05f, ThickestEdge = 0.003f + 0.065f + 0.012f, Eye = 1.73f, Sky = 1000f, Post = 6f;

    static float Smooth(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static float SheetDeep(float along, float up, float stands) => Mathf.Max(along * Mathf.Clamp01(up), (stands - Strays) * (1f - Smooth(0f, Grazes, up)));

    static string Shader(string at, [CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", at));

    [TestCase(Sky)]
    [TestCase(Post)]
    public void AWaveIsWaterFromItsFootToItsCrestWhateverStandsBehindIt(float behind)
    {
        const float away = 8f, bed = -0.6f;
        for (float high = 0.2f; high < 4f; high += 0.01f)
        {
            float up = (Eye - high) / Mathf.Sqrt(away * away + (Eye - high) * (Eye - high));
            Assert.That(SheetDeep(behind, up, high - bed), Is.GreaterThan(ThickestEdge), $"{high} m up a wave seen from {Eye} m");
        }
    }

    [Test]
    public void TheWashOnTheSandIsAsDeepAsItIsSeenWhereTheBedsMapStraysAHandsBreadth()
    {
        for (float deep = 0f; deep < 0.5f; deep += 0.005f)
            foreach (float up in new[] { 0.01f, 0.03f, 0.1f, 0.5f, 1f })
                foreach (float strays in new[] { -0.14f, 0f, 0.14f })
                    Assert.That(SheetDeep(deep / up, up, deep + strays), Is.EqualTo(deep).Within(1e-4f), $"{deep} m deep, seen down {up}");
    }

    [Test]
    public void ItIsWhatTheShaderDraws()
    {
        string near = Shader("Sea/Shaders/SeaNear.hlsl"), sea = Shader("Sea/Shaders/Sea.shader");
        Assert.That(near, Does.Contain("SheetStrays = 0.15, SheetGrazes = 0.05;"));
        Assert.That(near, Does.Contain("return max(along * saturate(up), (stands - SheetStrays) * (1.0 - smoothstep(0.0, SheetGrazes, up)));"));
        Assert.That(sea, Does.Contain("float sheetDeep = SheetDeep(along, v.y, p.y + WorldDrop(length(p.xz - _WorldSpaceCameraPos.xz)) - bedHere.x);"));
        Assert.That(sea, Does.Contain("smoothstep(edgeAt, edgeAt + 0.012, sheetDeep)"));
    }

    [Test]
    public void NothingLiesOverTheLineButWhereTheSeaHasDrawnNothingAndThereTheBedSeenThroughWater()
    {
        Assert.That(Shader("Sea/Shaders/Sea.shader"), Does.Match(@"Stencil\s*\{\s*Ref 9\s+ReadMask 8\s+WriteMask 1\s+Comp NotEqual\s+Pass Replace\s*\}"), "the hull's lid keeps its bit, 8, and the sea sets its own, 1");
        Assert.That(Shader("Sea/Shaders/Waterline.shader"), Does.Match(@"Name ""Skin""[^}]*\}\s*Stencil\s*\{\s*Ref 1\s+ReadMask 1\s+Comp NotEqual\s*\}[\s\S]*?return UnderSkin\("));
        string sheet = Shader("Sea/Shaders/UnderLine.hlsl");
        Assert.That(sheet, Does.Match(@"half4 UnderSkin\([\s\S]*?return half4\(UnderSeen\("), "the bed through the water, never one flat grey");
        Assert.That(sheet.Substring(sheet.IndexOf("half4 UnderSheet(", System.StringComparison.Ordinal)), Does.Not.Contain("SkinHigh"));
    }
}
