using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// A stream's signs on the water (#784, -find-the-way; StreamSigns, SeaStream.hlsl): they lie where the boats are truly carried and drift the way they are carried, the same for everybody and for one who comes later, and cost nothing with no stream near.
public class StreamSignsTests
{
    static SeaCurrents Of(int seed) => new(new WindBelts(seed), new (Vector2 centre, float radius)[0]);

    static Vector2 Middle(SeaCurrents c, float x, int band) => new(x, (band + 0.5f) * c.belts.width + c.belts.offset + c.belts.Edge(x));

    [Test]
    public void TheMiddleOfTheSignsIsTheMiddleOfTheStream([Values(3, 7, 40000)] int seed, [Values(-1, 0, 1)] int band)
    {
        var c = Of(seed);
        var by = new Vector2(1200f, -700f);
        foreach (float x in new[] { -90000f, 0f, 61000f })
        {
            var eye = Middle(c, x, band) + new Vector2(0f, 1300f);
            Assert.IsTrue(StreamSigns.At(c, eye, by, 5000.0, out var laid));
            foreach (float along in new[] { -1500f, 0f, 1500f })
                foreach (float off in new[] { -2500f, -2000f, -1700f, 0f, 1700f, 2000f })
                {
                    var at = Middle(c, x + along, band) + new Vector2(0f, off);
                    float said = StreamSigns.Off(laid, at - by);
                    Assert.That(said, Is.EqualTo(off).Within(4f));
                    float share = 1f - Mathf.SmoothStep(0f, 1f, (Mathf.Abs(said) - SeaCurrents.StreamHalf) / SeaCurrents.StreamFade);
                    Assert.That(share, Is.EqualTo(c.StreamShare(at)).Within(0.01f));
                }
        }
    }

    [Test]
    public void WhatFloatsInItGoesTheWayAndThePaceABoatIsCarried([Values(0, 1)] int band)
    {
        var c = Of(7);
        var eye = Middle(c, 4000f, band);
        const double now = 86000.0, later = 100.0;
        StreamSigns.At(c, eye, Vector2.zero, now, out var was);
        StreamSigns.At(c, eye, Vector2.zero, now + later, out var next);
        float went = Mathf.Repeat(was.run.x - next.run.x, StreamSigns.Period);
        var carried = c.Stream(eye) * (float)later;
        Assert.That(went, Is.EqualTo(carried.magnitude).Within(0.1f));
        Assert.That(was.run.z, Is.EqualTo(Mathf.Sign(carried.x)));
        var line = eye + new Vector2(0f, StreamSigns.Line);
        Assert.That(c.StreamShare(line), Is.EqualTo(0.5f).Within(1e-3f));
        Assert.That(c.Stream(line).magnitude, Is.EqualTo(StreamSigns.LineSpeed).Within(1e-3f));
    }

    [Test]
    public void TheWeedStaysWhereItIsAsTheEyeMovesAndAsTheSceneIsShifted()
    {
        var c = Of(7);
        var eye = Middle(c, 4000f, 0);
        StreamSigns.At(c, eye, Vector2.zero, 900.0, out var a);
        StreamSigns.At(c, eye + new Vector2(812f, 40f), new Vector2(3000f, 500f), 900.0, out var b);
        var weed = eye + new Vector2(300f, 0f);
        float InPattern(StreamSigns.Laid laid, Vector2 scene) => Mathf.Repeat((scene.x - laid.middle.x) * laid.run.z + laid.run.x, StreamSigns.Period);
        Assert.That(InPattern(a, weed), Is.EqualTo(InPattern(b, weed - new Vector2(3000f, 500f))).Within(0.02f));
    }

    [Test]
    public void TwoFriendsAndALateOneSeeTheSameWeed()
    {
        var mine = Of(40000);
        var eye = Middle(mine, -20000f, 1);
        StreamSigns.At(mine, eye, Vector2.zero, 123456.5, out var a);
        StreamSigns.At(Of(40000), eye, Vector2.zero, 123456.5, out var b);
        Assert.AreEqual((a.middle, a.run), (b.middle, b.run));
    }

    [Test]
    public void FarFromEveryStreamThereIsNothing()
    {
        var c = Of(7);
        var slack = Middle(c, 0f, 0) + new Vector2(0f, c.belts.width * 0.5f);
        Assert.IsFalse(StreamSigns.At(c, slack, Vector2.zero, 0.0, out var laid));
        Assert.AreEqual(Vector4.zero, laid.run);
        float x = StreamSigns.Period;
        Assert.That(World.Around % x, Is.Zero, "the pattern must meet itself where the world comes round");
    }

    static string Boat(string at, [System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", at));

    [Test]
    public void TheShaderHasTheSameNumbersAndIsCompiledInOnlyWhileOneIsNear()
    {
        string signs = Boat("Sea/Shaders/SeaStream.hlsl"), sea = Boat("Sea/Shaders/Sea.shader"), without = Regex.Replace(sea, @"#ifdef SEA_MET.*?#endif", "", RegexOptions.Singleline);
        float Number(string name) => float.Parse(Regex.Match(signs, name + @" = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.AreEqual((SeaCurrents.StreamHalf, SeaCurrents.StreamFade, StreamSigns.Line, StreamSigns.Period), (Number("StreamHalf"), Number("StreamFade"), Number("StreamLine"), Number("StreamPeriod")));
        Assert.That(without, Does.Not.Contain("StreamSeaAt").And.Not.Contain("stream."));
        Assert.That(sea, Does.Contain("[branch] if (_SeaStreamRun.w > 0.0) stream = StreamSeaAt("));
        Assert.That(Boat("Sky/LooksCompiled.cs"), Does.Match(@"SetKeyword\(SeaMet, Any\([^)]*Word\.Stream"));
        foreach (float cell in new[] { 40f, 20f }) Assert.That(StreamSigns.Period % cell, Is.Zero);
    }
}
