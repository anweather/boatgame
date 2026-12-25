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

    static (Vector4[] a, Vector4[] b, int count) Crossing(double time, double x = 0.0, double z = 0.0, int from = 12)
    {
        Vector4[] a = new Vector4[FarWaves.PickMost], b = new Vector4[FarWaves.PickMost];
        return (a, b, SeaFromHigh.Crossed(new Vector2(0.6f, 0.8f), 1.9f, time, x, z, a, b, from));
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

    [Test]
    public void ItIsCompiledInOrOut()
    {
        string sea = Shader("Sea.shader"), high = Shader("SeaFromHigh.hlsl");
        Assert.That(sea, Does.Contain($"#pragma multi_compile_fragment _ {SeaFromHigh.Keyword}"));
        Assert.That(high, Does.Contain($"#if defined({SeaFromHigh.Keyword})"));
    }
}
