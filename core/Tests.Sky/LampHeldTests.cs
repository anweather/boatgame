using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// A fire's light on who sits by it and on the floor round a hearth (LampHeld, brief 459): fair skin a metre off is a colour and not white, no channel is cut off, nothing jumps from one hand's breadth to the next, and from eight metres the village's light is as it was.
public class LampHeldTests
{
    static readonly Vector3 Skin = new(0.68f, 0.47f, 0.36f), Mat = new(0.5f, 0.38f, 0.22f);

    static Vector3 Light(Color colour, float bright) => new Vector3(Mathf.Pow(colour.r, 2.2f), Mathf.Pow(colour.g, 2.2f), Mathf.Pow(colour.b, 2.2f)) * bright;

    static Vector3 Fire => Light(BonfireColour, 29f);

    static readonly Color BonfireColour = new(1f, 0.48f, 0.185f), HearthColour = new(1f, 0.56f, 0.22f);

    static Vector3 Near(Vector3 light, float metres, float reach, bool held)
    {
        float r = metres / reach, edge = Mathf.Clamp01(1f - r * r * r * r);
        var near = light * (edge * edge / (metres * metres));
        return held ? near * LampHeld.Share(near.x) : near;
    }

    static (Vector3 seen, float white) Seen(Vector3 lit)
    {
        float most = Mathf.Max(lit.x, Mathf.Max(lit.y, lit.z)), held = ToneCurve.Held(most), white = ToneCurve.TowardWhite(most);
        return (Vector3.Lerp(lit * (held / most), new Vector3(held, held, held), white), white);
    }

    static Vector3 On(Vector3 surface, Vector3 light) => new(surface.x * light.x, surface.y * light.y, surface.z * light.z);

    [Test]
    public void ASittersSkinIsAColourAtEveryDistance([Values(1f, 2f, 4f, 8f)] float metres)
    {
        var (was, wasWhite) = Seen(On(Skin, Near(Fire, metres, 18f, false)));
        var (now, white) = Seen(On(Skin, Near(Fire, metres, 18f, true)));
        TestContext.Out.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} m: was {1:0.00} {2:0.00} {3:0.00}, {4:0%} white; now {5:0.00} {6:0.00} {7:0.00}, {8:0%} white", metres, was.x, was.y, was.z, wasWhite, now.x, now.y, now.z, white));
        Assert.Less(now.x, 0.97f);
        Assert.Less(white, 0.4f);
        Assert.Less(now.y, now.x * 0.6f, "still the fire's colour");
        if (metres <= 2f) Assert.Greater(wasWhite, 0.9f, "the fault as it was seen");
    }

    [Test]
    public void FromEightMetresTheVillageIsLitAsItWas()
    {
        for (float d = 8f; d < 18f; d += 0.5f) Assert.AreEqual(Near(Fire, d, 18f, false).x, Near(Fire, d, 18f, true).x, 0.02f * Near(Fire, d, 18f, false).x);
    }

    [Test]
    public void TheNearerTheFireTheStrongerAndNeverALeap()
    {
        float last = 0f;
        for (float d = 6f; d > 0.05f; d *= 0.98f)
        {
            float now = Near(Fire, d, 18f, true).x;
            Assert.Greater(now, last);
            if (last > 0f) Assert.Less(now - last, 0.06f);
            last = now;
        }
        Assert.Greater(Near(Fire, 2f, 18f, true).x, Near(Fire, 4f, 18f, true).x * 1.2f);
    }

    [Test]
    public void NoRingRoundAHearth()
    {
        var hearth = Light(HearthColour, 3.2f);
        float Whitens(float d, bool held) => Seen(On(Mat, Near(hearth, d, 4.2f, held))).white;
        Assert.Greater(Whitens(0.35f, false), 0.9f, "the white disc as it was seen");
        for (float d = 0.25f; d < 4f; d += 0.02f) Assert.Less(Whitens(d, true), 0.02f);
    }

    [Test]
    public void TheShadersSayTheSame()
    {
        string known = File.ReadAllText(Path.Combine(Path.GetDirectoryName(Here()), "../../unity/Assets/Boat/Scripts/World/Shaders/LampHeld.hlsl"));
        float Number(string name) => float.Parse(Regex.Match(known, name + @" = ([\d.]+);").Groups[1].Value, CultureInfo.InvariantCulture);
        Assert.AreEqual(LampHeld.From, Number("LampHeldFrom"));
        Assert.AreEqual(LampHeld.Gains, Number("LampHeldGains"));
        StringAssert.Contains("pow(1.0 + square * square, (LampHeldGains - 1.0) * 0.25)", known);
    }

    static string Here([CallerFilePath] string here = "") => here;
}
