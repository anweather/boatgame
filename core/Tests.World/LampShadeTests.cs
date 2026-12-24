// The soft shade by lamplight (LampShade, LampShades, #1739): it lies behind a thing and not before it, longer the lower the lamp, softer the farther, gone at last; on a wall and a step as on the floor; two lamps throw two and a swung lamp moves it; a thing keeps its own lit side; the shader has the same numbers; and which shapes a lamp is given.
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class LampShadeTests
{
    static readonly Vector3 Lamp = new(0f, 2f, 0f);
    static readonly ShadeShape Leg = ShadeShape.Limb(new Vector3(2f, 0.1f, 0f), new Vector3(2f, 0.9f, 0f), 0.1f);
    static readonly ShadeShape Chest = ShadeShape.BoxOf(new Vector3(2f, 0.3f, 0f), new Vector3(0.4f, 0.3f, 0.3f), Quaternion.Euler(0f, 30f, 0f));

    static float Behind(ShadeShape s, float x, Vector3? lamp = null, float y = 0f, float z = 0f) => LampShade.Left(lamp ?? Lamp, s, new Vector3(x, y, z));

    [Test]
    public void AThingShadesWhatLiesBehindItAndNotWhatLiesBefore()
    {
        foreach (var s in new[] { Leg, Chest })
        {
            Assert.That(Behind(s, 2.6f), Is.LessThan(0.25f), "behind");
            Assert.That(Behind(s, 1.2f), Is.EqualTo(1f).Within(1e-4f), "before");
            Assert.That(Behind(s, 2.6f, z: 1.5f), Is.EqualTo(1f).Within(1e-4f), "beside");
        }
    }

    static float Length(Vector3 lamp)
    {
        float x = 2.6f;
        while (x < 12f && Behind(Leg, x, lamp) < 0.6f) x += 0.02f;
        return x - 2f;
    }

    [Test]
    public void ALowLampThrowsALongShade() => Assert.That(Length(new Vector3(0f, 1.4f, 0f)), Is.GreaterThan(1.5f * Length(new Vector3(0f, 3f, 0f))));

    static float Soft(float x)
    {
        float from = -1f, to = -1f;
        var lamp = new Vector3(0f, 0.5f, 0f);
        for (float z = 0f; z < 2f; z += 0.002f)
        {
            float left = Behind(Leg, x, lamp, 0.3f, z), most = Behind(Leg, x, lamp, 0.3f);
            if (from < 0f && left > most + 0.1f * (1f - most)) from = z;
            if (to < 0f && left > most + 0.9f * (1f - most)) to = z;
        }
        return to - from;
    }

    [Test]
    public void ItSoftensAndMeltsOutWithDistance()
    {
        Assert.That(Soft(4f), Is.GreaterThan(3f * Soft(2.2f)));
        Assert.That(LampShade.Left(new Vector3(0f, 0.5f, 0f), Leg, new Vector3(2f + LampShade.Thins + 0.5f, 0.4f, 0f)), Is.EqualTo(1f).Within(1e-4f));
    }

    [Test]
    public void NoLightCreepsInUnderAThing() => Assert.That(LampShade.Left(Lamp, ShadeShape.Limb(new Vector3(2f, 0f, 0f), new Vector3(2f, 0.5f, 0f), 0.25f), new Vector3(2.15f, 0f, 0f)), Is.LessThan(0.2f));

    [Test]
    public void ItClimbsAWall() => Assert.That(Behind(Chest, 2.8f, new Vector3(0f, 0.5f, 0f), 0.4f), Is.LessThan(0.3f));

    [Test]
    public void AThingKeepsItsOwnLitSide()
    {
        for (float x = 1.65f; x < 2.35f; x += 0.05f) Assert.That(LampShade.Left(Lamp, ShadeShape.BoxOf(new Vector3(2f, 0.7f, 0f), new Vector3(0.36f, 0.025f, 0.6f), Quaternion.identity), new Vector3(x, 0.7278f, 0.2f)), Is.GreaterThan(0.99f), "a table's top");
        Assert.That(LampShade.Left(Lamp, Leg, new Vector3(1.888f, 0.5f, 0f)), Is.GreaterThan(0.99f), "a leg's front");
    }

    [Test]
    public void AShapeMovesWithWhatItStandsOn()
    {
        var turn = Quaternion.Euler(8f, 70f, -12f);
        var to = new Vector3(30f, 4f, -9f);
        foreach (var s in new[] { Leg, Chest })
            for (int i = 0; i < 40; i++)
            {
                var p = new Vector3(1.5f + 0.05f * i, 0.02f * (i % 5), 0.1f * (i % 7 - 3));
                if (s.Apart(p) < 0.02f) continue;
                Assert.That(LampShade.Left(to + turn * Lamp, s.Moved(to, turn), to + turn * p), Is.EqualTo(LampShade.Left(Lamp, s, p)).Within(2e-3f));
            }
    }

    static LampShades.Drawn Laid(IReadOnlyList<LampShades.Lamp> lamps, params ShadeShape[] shapes)
    {
        var drawn = new LampShades.Drawn();
        LampShades.Stands("a test", shapes, () => (Vector3.zero, Quaternion.identity));
        try { LampShades.Lay(lamps, Vector3.zero, drawn); }
        finally { LampShades.Gone("a test"); }
        return drawn;
    }

    [Test]
    public void TwoLampsThrowTwoShades()
    {
        var drawn = Laid(new[] { new LampShades.Lamp(Lamp, 8f, 1f), new LampShades.Lamp(new Vector3(4f, 2f, 0f), 8f, 1f) }, Leg, Chest);
        Assert.That(drawn.lamps, Is.EqualTo(2));
        Assert.That(drawn.shapes, Is.EqualTo(4));
    }

    [Test]
    public void ALampsOwnGlassAndHoodAndWhatHangsOverItAreLeftOut()
    {
        var hood = ShadeShape.BoxOf(Lamp + Vector3.down * 0.05f, new Vector3(0.15f, 0.1f, 0.15f), Quaternion.identity);
        var beam = ShadeShape.BoxOf(Lamp + new Vector3(1f, 0.6f, 0f), new Vector3(0.4f, 0.1f, 0.4f), Quaternion.identity);
        var fuel = ShadeShape.Limb(Lamp + new Vector3(0.2f, -0.6f, 0f), Lamp + new Vector3(0.3f, -0.5f, 0f), 0.06f);
        Assert.That(Laid(new[] { new LampShades.Lamp(Lamp, 8f, 1f) }, hood, beam, fuel, Leg).shapes, Is.EqualTo(1));
    }

    [Test]
    public void OfManyThingsTheNearAndBroadAreKept()
    {
        var many = new List<ShadeShape>();
        for (int i = 0; i < 40; i++) many.Add(ShadeShape.Limb(new Vector3(3f + 0.04f * i, 0.1f, 1f), new Vector3(3f + 0.04f * i, 0.3f, 1f), 0.05f));
        many.Add(Chest);
        var drawn = Laid(new[] { new LampShades.Lamp(Lamp, 8f, 1f) }, many.ToArray());
        Assert.That(drawn.shapes, Is.EqualTo(LampShade.Shapes));
        Assert.That(drawn.a[0], Is.EqualTo(Chest.a), "the chest first");
    }

    static string Shader(string file) => File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory.Split("core")[0], "unity/Assets/Boat/Scripts", file));

    [Test]
    public void TheShaderHasTheSameNumbers()
    {
        string text = Shader("World/Shaders/LampShade.hlsl");
        float Of(string name) => float.Parse(Regex.Match(text, $@"\b{name} = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.That(new[] { Of("ShadeWide"), Of("ShadeCrispest"), Of("ShadeThins"), Of("ShadeDarkest"), Of("ShadeSame"), Of("ShadeNears"), Of("ShadeAtFoot") }, Is.EqualTo(new[] { LampShade.Wide, LampShade.Crispest, LampShade.Thins, LampShade.Darkest, LampShade.Same, LampShade.Nears, LampShade.AtFoot }));
        Assert.That(text, Does.Contain($"#define SHADE_LAMPS {LampShade.Lamps}\n").And.Contain($"#define SHADE_SHAPES {LampShade.Shapes}\n"));
    }

    [Test]
    public void OffItIsNotCompiledIn()
    {
        Assert.That(Shader("World/Shaders/LampShade.hlsl"), Does.Match(@"#define BOAT_LAMP_SHADE\s+#if defined\(LAMP_SHADE\)"));
        Assert.That(Regex.Matches(Shader("World/Shaders/KitIndoors.hlsl"), @"LampShadeAt").Count, Is.EqualTo(1));
        Assert.That(Shader("World/Shaders/KitIndoors.hlsl"), Does.Match(@"#if defined\(LAMP_SHADE\)\s+\[branch\][^\n]*LampShadeAt[^\n]*\s+#endif"));
    }
}
