// The sea from a cliff (SeaFromHigh): nothing of it on a raft or a deck, or with the sea's blue off; it comes in evenly as one climbs; a second train runs across the wind's, moves as waves of its length do and has no step where the sea's origin moves.
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class SeaFromHighTests
{
    [Test]
    public void OnARaftOrADeckNothingOfItIsDrawn()
    {
        foreach (float up in new[] { -2f, 0f, 1.7f, 3f, 6f, 9f })
        {
            Assert.That(SeaFromHigh.Drawn(1f, up), Is.False, $"{up} m");
            Assert.That(SeaFromHigh.Packed(1f, up).x, Is.EqualTo(0f), $"{up} m");
        }
        Assert.That(SeaFromHigh.Drawn(0f, 170f), Is.False, "without the sea's blue");
        Assert.That(SeaFromHigh.Drawn(1f, 12f), Is.True);
        Assert.That(SeaFromHigh.Share(1f, 20f), Is.EqualTo(1f));
    }

    [Test]
    public void TheBlueAirUnderAHighEyeIsAskedOnlyWhereItIsCompiledIn()
    {
        string here = Path.Combine(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(here, "unity", "Assets", "Boat"))) here = Path.GetDirectoryName(here);
        string sea = File.ReadAllText(Path.Combine(here, "unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader"));
        int at = sea.IndexOf("HighAired(", System.StringComparison.Ordinal), from = sea.LastIndexOf("#if", at, System.StringComparison.Ordinal);
        Assert.That(sea.Substring(from, 27), Is.EqualTo("#if defined(SEA_FROM_HIGH)\n"));
        Assert.That(sea.IndexOf("HighAired(", at + 1, System.StringComparison.Ordinal), Is.EqualTo(-1));
    }

    [Test]
    public void ItComesInEvenlyAsOneClimbs()
    {
        float last = 0f;
        for (float up = 0f; up < 60f; up += 0.1f)
        {
            float share = SeaFromHigh.Share(1f, up);
            Assert.That(share - last, Is.InRange(0f, 0.02f), $"{up} m");
            last = share;
        }
    }

    [Test]
    public void TheEveningsColourComesInOverTheWholeMastAndNoFasterThanTheClimb()
    {
        Assert.That(SeaFromHigh.Packed(1f, 9f).w, Is.EqualTo(0f));
        Assert.That(SeaFromHigh.Packed(1f, 15f).w, Is.InRange(0.35f, 0.6f), "half in from the crow's nest");
        Assert.That(SeaFromHigh.Packed(1f, 27f).w, Is.EqualTo(1f).Within(1e-5f));
        for (float up = 9f; up < 30f; up += 0.1f)
            Assert.That(SeaFromHigh.Packed(1f, up + 0.1f).w - SeaFromHigh.Packed(1f, up).w, Is.InRange(-1e-5f, 0.0105f), $"{up} m");
    }

    [Test]
    public void TheMarksShrinkEvenlyWithEveryDoublingOfTheHeight()
    {
        float nest = SeaFromHigh.Packed(1f, 15f).y, last = nest;
        Assert.That(nest, Is.LessThan(0.1f), "from the nest the ripples are as large as they were");
        float first = 0f;
        for (float up = 30f; up <= 240f; up *= 2f)
        {
            float climbed = SeaFromHigh.Packed(1f, up).y, step = climbed - last;
            if (first == 0f) first = step;
            Assert.That(step, Is.EqualTo(first).Within(1e-4f), $"{up} m");
            last = climbed;
        }
        Assert.That(SeaFromHigh.Packed(1f, 250f).y, Is.EqualTo(1f));
        Assert.That(SeaFromHigh.Packed(1f, 5000f).y, Is.EqualTo(1f));
        Assert.That(SeaFromHigh.Packed(1f, 60f).z, Is.EqualTo(0f), "no blue air under a low eye");
    }

    static (Vector4[] a, Vector4[] b, int count) Crossing(double time, double x = 0.0, double z = 0.0, int from = 12)
    {
        Vector4[] a = new Vector4[FarWaves.PickMost], b = new Vector4[FarWaves.PickMost];
        var crossing = new SeaFromHigh.Crossing();
        crossing.Follow(new Vector2(0.6f, 0.8f), 1.9f, 0f);
        return (a, b, crossing.Into(1.9f, time, x, z, a, b, from));
    }

    [Test]
    public void WhereTheWindTurnsAndTheSeaGrowsNoWaveOfItJumps()
    {
        const float frame = 1f / 60f;
        var crossing = new SeaFromHigh.Crossing();
        Vector4[] a = new Vector4[3], b = new Vector4[3], wasA = new Vector4[3], wasB = new Vector4[3];
        double time = 5000.0;
        int changed = 0;
        float first = 0f;
        for (int i = 0; i < 1800; i++, time += frame)
        {
            float turned = i / 30 * 0.5f * 0.03f, height = 1f + i * frame * 0.05f;
            crossing.Follow(new Vector2(Mathf.Cos(turned), Mathf.Sin(turned)), height, i == 0 ? 0f : frame);
            crossing.Into(height, time, 40000.0, -30000.0, a, b, 0);
            for (int k = 0; k < 3 && i > 0; k++)
            {
                if (a[k].z == wasA[k].z && a[k].x == wasA[k].x)
                {
                    float ran = Mathf.Repeat(b[k].x - wasB[k].x, 2f * Mathf.PI);
                    Assert.That(ran, Is.EqualTo(Mathf.Sqrt(9.81f * a[k].z) * frame).Within(1e-2f), $"wave {k} at {i}");
                }
                else
                {
                    changed++;
                    Assert.That(a[k].w * a[k].z, Is.EqualTo(0f).Within(1e-4f), $"wave {k} is given its new way while nothing of it is seen");
                }
                Assert.That(Mathf.Abs(a[k].w * a[k].z - wasA[k].w * wasA[k].z), Is.LessThan(0.001f), $"wave {k} at {i}");
            }
            if (i == 0) first = a[0].z;
            System.Array.Copy(a, wasA, 3);
            System.Array.Copy(b, wasB, 3);
        }
        Assert.That(changed, Is.GreaterThan(3), "they do follow the wind");
        Assert.That(a[0].z, Is.Not.EqualTo(first));
    }

    [Test]
    public void WhatIsDrawnOfTheWindFollowsItAndNeverSteps()
    {
        var felt = new SeaWeather { windStrength = 3f, gusts = 0.5f, windToward = Vector2.up };
        var shown = new SeaWeather { windStrength = 2f, gusts = 0.1f, windToward = Vector2.right };
        for (int i = 0; i < 600; i++)
        {
            var next = SeaDrift.Follows(shown, felt, 1f / 60f);
            Assert.That(next.windStrength - shown.windStrength, Is.InRange(0f, 0.02f));
            shown = next;
        }
        Assert.That(shown.windStrength, Is.EqualTo(3f).Within(0.01f));
        Assert.That(shown.windToward.y, Is.EqualTo(1f).Within(0.01f));
    }

    [Test]
    public void ASecondTrainRunsAcrossTheWinds()
    {
        var (a, b, count) = Crossing(100.0);
        Assert.That(count, Is.EqualTo(12 + SeaFromHigh.CrossingWaves));
        Assert.That(a[11], Is.EqualTo(Vector4.zero), "what was picked is left alone");
        for (int i = 12; i < count; i++)
        {
            float aside = Mathf.Acos(a[i].x * 0.6f + a[i].y * 0.8f) * Mathf.Rad2Deg;
            Assert.That(aside, Is.InRange(40f, 75f));
            Assert.That(b[i].y, Is.InRange(14f * 0.6f, 90f * 1.1f + 0.1f));
            Assert.That(b[i].y * a[i].z, Is.EqualTo(2f * Mathf.PI).Within(1e-3f));
            Assert.That(b[i].z, Is.EqualTo(2f), "no wave of the sea's own, so nothing the mesh carries is taken out for it");
        }
    }

    [Test]
    public void NoMoreThanTheShaderHasRoomFor() => Assert.That(Crossing(1.0, from: FarWaves.PickMost - 1).count, Is.EqualTo(FarWaves.PickMost));

    [Test]
    public void WhereTheOriginMovesTheWavesStandStill()
    {
        var (a, near, _) = Crossing(5000.0);
        var (_, far, _) = Crossing(5000.0, 3200.0, -1600.0);
        for (int i = 12; i < 12 + SeaFromHigh.CrossingWaves; i++)
        {
            double turned = far[i].x - near[i].x + a[i].z * (a[i].x * 3200.0 - a[i].y * 1600.0);
            turned /= 2.0 * System.Math.PI;
            Assert.That(turned - System.Math.Round(turned), Is.EqualTo(0.0).Within(2e-3));
        }
    }

    static string Shader(string name, [System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sea/Shaders", name));

    static float Number(string name) => float.Parse(System.Text.RegularExpressions.Regex.Match(Shader("SeaFromHigh.hlsl"), $@"\b{name} = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);

    static float Eased(float from, float to, float at) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, at));

    [Test]
    public void AtALowSunTheWindsLanesComeInBeforeTheWavesGo()
    {
        for (float away = 500f; away < 14000f; away += 50f)
        {
            float waves = 1f - Eased(Number("HighGoneFrom"), Number("HighGoneBy"), away * Number("HighCarriesOn")), lanes = Eased(Number("HighLanesFrom"), Number("HighLanesWhole"), away);
            Assert.That(waves + lanes, Is.GreaterThan(1f - 1e-3f), $"{away} m off: no stretch of water with little of either");
        }
    }

    [Test]
    public void ItIsCompiledInOrOut()
    {
        string sea = Shader("Sea.shader"), high = Shader("SeaFromHigh.hlsl");
        Assert.That(sea, Does.Contain($"#pragma multi_compile_fragment _ {SeaFromHigh.Keyword}"));
        Assert.That(high, Does.Contain($"#if defined({SeaFromHigh.Keyword})"));
    }
}
