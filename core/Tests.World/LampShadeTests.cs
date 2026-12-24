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
    public void WhereAThingMeetsTheFloorIsDarkOnEverySide()
    {
        var jar = ShadeShape.Limb(new Vector3(2f, 0f, 0f), new Vector3(2f, 0.4f, 0f), 0.2f);
        Assert.That(Behind(jar, 1.78f), Is.LessThan(0.6f), "before it");
        Assert.That(Behind(jar, 1.6f), Is.EqualTo(1f).Within(1e-3f), "a step from it");
        Assert.That(LampShade.Left(Lamp, jar, new Vector3(1.78f, 0.2f, 0f)), Is.GreaterThan(0.99f), "its own side");
    }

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
                if (s.Apart(p) < LampShade.MeetsWithin) continue;
                Assert.That(LampShade.Left(to + turn * Lamp, s.Moved(to, turn), to + turn * p), Is.EqualTo(LampShade.Left(Lamp, s, p)).Within(2e-3f));
            }
    }

    static LampShades.Drawn Laid(IReadOnlyList<LampShades.Lamp> lamps, params ShadeShape[] shapes)
    {
        var drawn = new LampShades.Drawn();
        LampShades.Stands("a test", shapes, () => (Vector3.zero, Quaternion.identity));
        try { LampShades.Lay(lamps, Vector3.zero, 0f, drawn); }
        finally { LampShades.Gone("a test"); }
        return drawn;
    }

    [Test]
    public void AShadeStirsWithItsFlameALittleAndSlowly()
    {
        float most = 0f, fastest = 0f;
        for (float now = 0f; now < 20f; now += 0.02f)
        {
            var at = LampShades.Stirred(Lamp, LampShades.FireStirs, now);
            most = Mathf.Max(most, at.magnitude);
            fastest = Mathf.Max(fastest, (LampShades.Stirred(Lamp, LampShades.FireStirs, now + 0.02f) - at).magnitude / 0.02f);
        }
        Assert.That(most, Is.InRange(0.03f, 0.08f));
        Assert.That(fastest, Is.LessThan(0.35f), "metres a second");
        Assert.That(LampShades.Stirred(Lamp, LampShades.LampStirs, 3f).magnitude, Is.LessThan(0.015f), "a lamp behind glass hardly");
    }

    [Test]
    public void AWayOutOfALampHoldsEveryShapeThatDarkensWhatLiesThere()
    {
        var shapes = new List<ShadeShape> { Leg, Chest, ShadeShape.Limb(new Vector3(-1.2f, 0f, 0.6f), new Vector3(-1.2f, 14f, 0.6f), 0.25f), ShadeShape.BoxOf(new Vector3(0.2f, 0.7f, 0.9f), new Vector3(0.7f, 0.03f, 0.4f), Quaternion.Euler(5f, 20f, 0f)), ShadeShape.Limb(new Vector3(-0.6f, 0.05f, -1f), new Vector3(0.7f, 0.05f, -1.3f), 0.1f) };
        var drawn = Laid(new[] { new LampShades.Lamp(Lamp, 8f, 1f) }, shapes.ToArray());
        Assert.That(drawn.shapes, Is.EqualTo(shapes.Count));
        int dark = 0, worked = 0, points = 0;
        for (float x = -5f; x < 5f; x += 0.13f)
            for (float z = -5f; z < 5f; z += 0.13f)
                for (float y = 0f; y < 1.5f; y += 0.7f)
                {
                    var p = new Vector3(x, y, z);
                    int cell = LampShade.CellOf(p - Lamp), held = (int)(new[] { drawn.ways[cell / 4].x, drawn.ways[cell / 4].y, drawn.ways[cell / 4].z, drawn.ways[cell / 4].w }[cell % 4]);
                    points++;
                    for (int k = 0; k < drawn.shapes; k++)
                    {
                        worked += held >> k & 1;
                        if (LampShade.Left(Lamp, new ShadeShape { a = drawn.a[k], b = drawn.b[k], c = drawn.c[k] }, p) > 0.995f) continue;
                        dark++;
                        Assert.That(held >> k & 1, Is.EqualTo(1), $"shape {k} at {p}");
                    }
                }
        Assert.That(dark, Is.GreaterThan(500));
        Assert.That(worked, Is.LessThan(points * drawn.shapes / 2), "and few that do not");
    }

    [Test]
    public void AFifthLampTakesOverWithoutAJump()
    {
        float Fourth(float x)
        {
            var lamps = new List<LampShades.Lamp>();
            for (int i = 0; i < 3; i++) lamps.Add(new LampShades.Lamp(new Vector3(0.5f * i, 2f, 1f), 8f, 1f));
            lamps.Add(new LampShades.Lamp(new Vector3(5f, 2f, 0f), 8f, 1f));
            lamps.Add(new LampShades.Lamp(new Vector3(x, 2f, 0f), 8f, 1f));
            return Laid(lamps, Leg, Chest, ShadeShape.Limb(new Vector3(-3f, 0.1f, 1f), new Vector3(-3f, 0.9f, 1f), 0.1f)).at[3].w;
        }
        Assert.That(Fourth(-30f), Is.EqualTo(1f));
        Assert.That(Fourth(-5.01f), Is.LessThan(0.05f));
        Assert.That(Fourth(-4.99f), Is.LessThan(0.05f));
        Assert.That(Fourth(-3f), Is.EqualTo(1f));
    }

    [Test]
    public void PeopleComeBeforeThings()
    {
        var things = new List<ShadeShape>();
        for (int i = 0; i < 30; i++) things.Add(ShadeShape.BoxOf(new Vector3(1.6f, 0.2f, 0.1f * i - 1.5f), Vector3.one * 0.3f, Quaternion.identity));
        var somebody = new List<ShadeShape>();
        BodyShade.Of(new Vector3(-2.2f, 0.9f, 0f), new Vector3(-2.2f, 1.5f, 0f), new Vector3(-2.3f, 0.5f, 0f), new Vector3(-2.3f, 0.1f, 0f), new Vector3(-2.1f, 0.5f, 0f), new Vector3(-2.1f, 0.1f, 0f), 1f, somebody);
        Assert.That(somebody.Count, Is.EqualTo(3), "one who stands");
        LampShades.Moves("somebody", into => into.AddRange(somebody));
        try
        {
            var drawn = Laid(new[] { new LampShades.Lamp(Lamp, 8f, 1f) }, things.ToArray());
            foreach (var s in somebody) Assert.That(drawn.a, Does.Contain(s.a));
        }
        finally { LampShades.Gone("somebody"); }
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
        Assert.That(new[] { Of("ShadeWide"), Of("ShadeCrispest"), Of("ShadeThins"), Of("ShadeDarkest"), Of("ShadeSame"), Of("ShadeSeen"), Of("ShadeNears"), Of("ShadeAtFoot"), Of("ShadeMeets"), Of("ShadeMeetsWithin"), Of("ShadeFlatHalf") }, Is.EqualTo(new[] { LampShade.Wide, LampShade.Crispest, LampShade.Thins, LampShade.Darkest, LampShade.Same, LampShade.Seen, LampShade.Nears, LampShade.AtFoot, LampShade.Meets, LampShade.MeetsWithin, LampShade.FlatHalf }));
        Assert.That(text, Does.Contain($"#define SHADE_LAMPS {LampShade.Lamps}\n").And.Contain($"#define SHADE_SHAPES {LampShade.Shapes}\n").And.Contain($"#define SHADE_MOST {LampShade.Most}\n").And.Contain($"#define SHADE_WAYS {LampShade.Ways}\n"));
    }

    [Test]
    public void OffItIsNotCompiledIn()
    {
        Assert.That(Shader("World/Shaders/LampShade.hlsl"), Does.Match(@"#define BOAT_LAMP_SHADE\s+#if defined\(LAMP_SHADE\)"));
        Assert.That(Regex.Matches(Shader("World/Shaders/KitIndoors.hlsl"), @"LampShadeAt").Count, Is.EqualTo(1));
        Assert.That(Shader("World/Shaders/KitIndoors.hlsl"), Does.Match(@"#if defined\(LAMP_SHADE\)\s+\[branch\][^\n]*LampShadeAt[^\n]*\s+#endif"));
    }
}
