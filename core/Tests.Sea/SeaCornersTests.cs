using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// What the sea's shader no longer works out at every dot (624, SeaCorners.hlsl): the noise's picture holds the very numbers GustHash gives, and what is read between the mesh's corners is the thing itself as long as the corners are trusted.
public class SeaCornersTests
{
    static string Shaders([CallerFilePath] string here = "") => Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sea/Shaders");

    static string Text(string file) => File.ReadAllText(Path.Combine(Shaders(), file));

    static float Number(string text, string name) => float.Parse(Regex.Match(text, $@"\b{name} = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    [Test]
    public void TheNoisesPictureHoldsWhatTheShaderWorkedOut()
    {
        string sea = Text("Sea.shader");
        StringAssert.Contains("float3 q = frac(float3(c.xyx) * float3(0.1031, 0.1030, 0.0973));", sea);
        StringAssert.Contains("q += dot(q, q.yzx + 33.33);", sea);
        StringAssert.Contains("return frac((q.x + q.y) * q.z);", sea);
        Assert.That(Number(sea, "GustNoiseCells"), Is.EqualTo(SeaTextures.Side));
        var pixels = SeaTextures.NoisePixels();
        float mean = 0f;
        for (int y = 0; y < SeaTextures.Side; y++)
            for (int x = 0; x < SeaTextures.Side; x++)
            {
                Vector3 q = new(Frac(x * 0.1031f), Frac(y * 0.1030f), Frac(x * 0.0973f));
                float all = Vector3.Dot(q, new Vector3(q.y, q.z, q.x) + 33.33f * Vector3.one);
                q += all * Vector3.one;
                float own = pixels[y * SeaTextures.Side + x].r, off = Mathf.Abs(own - Frac((q.x + q.y) * q.z));
                Assert.That(Mathf.Min(off, 1f - off), Is.LessThan(2e-3f), $"{x}, {y}");
                Assert.That(own, Is.InRange(0f, 1f));
                mean += own / pixels.Length;
            }
        Assert.That(mean, Is.EqualTo(0.5f).Within(0.01f));
    }

    static float Frac(float x) => x - Mathf.Floor(x);

    [Test]
    public void AGustReadBetweenCornersIsTheGust()
    {
        string corners = Text("SeaCorners.hlsl");
        float trusted = Number(corners, "GustCornersTo"), given = Number(corners, "GustDotsFrom"), worst = 0f;
        var gusts = new WindGusts();
        gusts.Set(1, 2400.0);
        for (int i = 0; i < 4000; i++)
        {
            float x = i * 3.7f % 900f, z = i * 9.1f % 1100f, apart = Mathf.Lerp(0.5f * trusted, given, i % 40 / 39f);
            float between = 0f;
            for (int k = 0; k < 4; k++) between += 0.25f * gusts.At(new Vector3(x + (k & 1) * apart, 0f, z + (k >> 1) * apart), 1f);
            worst = Mathf.Max(worst, (1f - Mathf.InverseLerp(trusted, given, apart)) * Mathf.Abs(between - gusts.At(new Vector3(x + 0.5f * apart, 0f, z + 0.5f * apart), 1f)));
        }
        Assert.That(worst, Is.LessThan(0.03f), "of the wind");
    }

    [Test]
    public void WhereCornersAreTrustedTheyGoOverToTheDotsByDegrees()
    {
        string corners = Text("SeaCorners.hlsl");
        foreach (string what in new[] { "Gust", "Cloud", "Weather" }) Assert.That(Number(corners, what + "DotsFrom"), Is.GreaterThan(1.4f * Number(corners, what + "CornersTo")), what);
    }
}
