// The wash as the sea's shader draws it (SeaWaves.hlsl's SurfSheet, Sea.shader's fringe), said again in plain code: from every wet place on a beach a wet way leads down to the sea, on flat and steep beaches, in a bay and round stones; the tongues differ, and what they leave dries from the top.
using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;
using static Unity.Mathematics.math;

public class WashTonguesTests
{
    const int Cells = 81, Fine = 400, FewDots = 4;
    const float Step = 1f, Span = 60f, Dot = Span / Fine;
    const float LobeSpan = 6f, Lobes = 2.2f, FringeSpan = 0.7f, FringeDrift = 0.9f;

    static readonly (string name, Func<float2, float> ground)[] Beaches =
    {
        ("flat", p => (p.y - 25f) * 0.045f + 0.02f * sin(p.x * 0.5f) * sin(p.y * 0.4f)),
        ("steep", p => (p.y - 25f) * 0.16f),
        ("bay", p => (length(p - new float2(30f, -10f)) - 38f) * 0.07f),
        ("islet", p => (18f - length(p - new float2(30f, 30f))) * 0.07f),
        ("stones", p => max((p.y - 25f) * 0.06f, max(Stone(p, new float2(22f, 27f), 1.4f), Stone(p, new float2(36f, 29f), 2f)))),
    };

    static float Stone(float2 p, float2 at, float wide) => 1.4f * (1f - dot(p - at, p - at) / (wide * wide));

    static SurfBed Bed(Func<float2, float> ground)
    {
        var heights = new float[Cells * Cells];
        for (int k = 0; k < heights.Length; k++) heights[k] = ground((new float2(k % Cells, k / Cells) + 0.5f) * Step - 10f);
        var (cells, ways) = ShoreField.Make(heights, Cells, Step, false);
        return new SurfBed { cells = new NativeArray<float4>(cells), ways = new NativeArray<float4>(ways), n = Cells, corner = -10f, step = Step, present = true };
    }

    static float Saturate(float v) => clamp(v, 0f, 1f);

    static float Hash(float2 cell, float wash)
    {
        float x = frac(cell.x * 0.1031f), y = frac(cell.y * 0.1030f), z = frac(wash * 0.0973f);
        float d = x * (y + 33.33f) + y * (z + 33.33f) + z * (x + 33.33f);
        return frac((x + d + y + d) * (z + d));
    }

    static float Noise(float2 at, float wash)
    {
        float2 i = floor(at), f = at - i;
        float u = f.x * f.x * (3f - 2f * f.x), v = f.y * f.y * (3f - 2f * f.y);
        return lerp(lerp(Hash(i, wash), Hash(i + new float2(1f, 0f), wash), u), lerp(Hash(i + new float2(0f, 1f), wash), Hash(i + 1f, wash), u), v) * 2f - 1f;
    }

    static float Reach(float2 foot, float wash)
    {
        float2 at = (foot + 10f) / LobeSpan;
        float n = 0.7f * Noise(at, wash) + 0.3f * Noise(at * 2.3f + 17f, wash + 101f);
        return max(1f + Lobes * n, 0.15f);
    }

    static float Fringe(float2 foot, float washes)
    {
        float2 at = (foot + 10f) / FringeSpan, drift = new float2(0.83f, 0.56f) * washes * FringeDrift;
        return 0.42f * Noise(at + drift, 7f) + 0.15f * Noise(at * 2.7f + 5f - new float2(drift.y, drift.x) * 2.1f, 13f) + 0.04f * Noise(at * 7.9f + 11f + drift * 5.3f, 19f);
    }

    static bool[] Wet(SurfBed beds, Func<float2, float> ground, SurfSea s, float hs, bool tied)
    {
        var wet = new bool[Fine * Fine];
        System.Threading.Tasks.Parallel.For(0, Fine, j =>
        {
            for (int i = 0; i < Fine; i++)
            {
                float2 p = (new float2(i, j) + 0.5f) * Dot;
                float4 bed = beds.At(p);
                float2 foot = tied ? p + beds.WayAt(p) * bed.w : p;
                float wobble = Surf.Wobble(p), h0 = Surf.Height0(hs, 1f);
                float rushA = Surf.Rush(s.phaseA, wobble), rushB = Surf.Rush(s.phaseB, wobble);
                float runUp = min(Surf.RunUpPerHeight * clamp(bed.z / Surf.BreakDepthPerHeight, 0f, h0), Surf.HighestRunUp);
                float ashore = Saturate((bed.x + 0.15f) / 0.3f);
                float a = rushA * lerp(1f, Reach(foot, s.washA + MathF.Floor(s.phaseA + wobble - 0.25f)), ashore);
                float b = rushB * lerp(1f, Reach(foot, s.washB + MathF.Floor(s.phaseB + wobble - 0.25f) + 2048f), ashore);
                float sheet = runUp * lerp(a, b, s.blend) - Surf.SheetFalls * max(bed.w, 0f) - 0.2f * max(-bed.w - 15f, 0f);
                float height = max(Surf.Roller(bed, p, h0, s, 0f), sheet);
                float shoreNear = Saturate((bed.x + 1.2f) / 0.6f), fringe = Saturate(Fringe(tied ? p + beds.WayAt(p) * (0.85f * bed.w) : p, s.washA + s.phaseA) + 0.5f);
                float edge = shoreNear * (0.003f + 0.065f * fringe * fringe) + 0.006f;
                wet[j * Fine + i] = height - ground(p) > edge;
            }
        });
        return wet;
    }

    static int CutOff(bool[] wet, Func<float2, float> ground)
    {
        var reached = new bool[wet.Length];
        var next = new Stack<int>();
        void Go(int k)
        {
            if (!wet[k] || reached[k]) return;
            reached[k] = true;
            next.Push(k);
        }
        for (int k = 0; k < wet.Length; k++) if (ground((new float2(k % Fine, k / Fine) + 0.5f) * Dot) < -0.6f) Go(k);
        while (next.Count > 0)
        {
            int k = next.Pop(), i = k % Fine, j = k / Fine;
            for (int b = max(j - 1, 0); b <= min(j + 1, Fine - 1); b++)
                for (int a = max(i - 1, 0); a <= min(i + 1, Fine - 1); a++) Go(b * Fine + a);
        }
        int cut = 0;
        for (int k = 0; k < wet.Length; k++) if (wet[k] && !reached[k]) cut++;
        return cut;
    }

    static SurfSea SeaAt(double time, float blend)
    {
        const double A = 4.0, B = 5.2;
        return new SurfSea
        {
            periodA = (float)A, periodB = (float)B, blend = blend, on = true, phaseA = (float)(time / A - Math.Floor(time / A)), phaseB = (float)(time / B - Math.Floor(time / B)),
            washA = (float)Surf.WashCount(time, A), washB = (float)Surf.WashCount(time, B), toward = new float2(0f, 1f)
        };
    }

    static IEnumerable<string> Named()
    {
        foreach (var beach in Beaches) yield return beach.name;
    }

    [TestCaseSource(nameof(Named))]
    public void EveryWetPlaceHangsTogetherWithTheSea(string name)
    {
        var ground = Array.Find(Beaches, b => b.name == name).ground;
        var bed = Bed(ground);
        foreach (float blend in new[] { 0f, 0.5f, 1f })
            for (int m = 0; m < 8; m++)
                Assert.That(CutOff(Wet(bed, ground, SeaAt(2400.3 + m * 0.6, blend), 1.1f, true), ground), Is.LessThanOrEqualTo(FewDots), $"{name}, blend {blend}, moment {m}");
    }

    [Test]
    public void TonguesNotTiedToTheirFootOnTheShoreFallApart()
    {
        var ground = Beaches[0].ground;
        var bed = Bed(ground);
        int worst = 0;
        for (int m = 0; m < 8; m++) worst = max(worst, CutOff(Wet(bed, ground, SeaAt(2400.3 + m * 0.6, 0f), 1.1f, false), ground));
        Assert.That(worst, Is.GreaterThan(10 * FewDots));
    }

    [Test]
    public void TheWashReachesFurtherInSomePlacesAndEachWashInOthers()
    {
        var ground = Beaches[0].ground;
        var bed = Bed(ground);
        float[] one = Highest(Wet(bed, ground, SeaAt(4.0 * 600 + 2.1, 0f), 1.1f, true)), next = Highest(Wet(bed, ground, SeaAt(4.0 * 601 + 2.1, 0f), 1.1f, true));
        float apart = 0f, longest = 0f, shortest = Span;
        for (int i = 0; i < Fine; i++)
        {
            apart += abs(one[i] - next[i]) / Fine;
            longest = max(longest, one[i]);
            shortest = min(shortest, one[i]);
        }
        Assert.That(longest - shortest, Is.GreaterThan(3f), "metres up the beach");
        Assert.That(apart, Is.GreaterThan(0.5f), "metres between one wash and the next");
    }

    static float[] Highest(bool[] wet)
    {
        var up = new float[Fine];
        for (int k = 0; k < wet.Length; k++) if (wet[k]) up[k % Fine] = max(up[k % Fine], k / Fine * Dot);
        return up;
    }

    [Test]
    public void ItIsWhatTheShaderDraws()
    {
        string here = Path.Combine(RepoRoot(), "unity/Assets/Boat/Scripts/Sea/Shaders"), waves = File.ReadAllText(Path.Combine(here, "SeaWaves.hlsl")), sea = File.ReadAllText(Path.Combine(here, "Sea.shader"));
        foreach (string line in new[]
        {
            "#define WashLobeSpan 6.0", "#define WashLobes 2.2", "#define WashFringeSpan 0.7", "#define WashFringeDrift 0.9", "return world + shoreward * inland;",
            "float n = 0.7 * WashNoise(at, wash) + 0.3 * WashNoise(at * 2.3 + 17.0, wash + 101.0);", "return max(1.0 + WashLobes * n, 0.15);",
            "float2 foot = WashFoot(world, shoreward, bed.w);", "return saturate(0.42 * WashNoise(at + drift, 7.0) + 0.15 * WashNoise(at * 2.7 + 5.0 - drift.yx * 2.1, 13.0)",
            "return runUp * lerp(a, b, _SeaSurf.z) - SheetFalls * max(bed.w, 0.0) - 0.2 * max(-bed.w - 15.0, 0.0);"
        })
            Assert.That(waves, Does.Contain(line));
        Assert.That(sea, Does.Contain("fringe = WashFringe(WashFoot(p.xz, shoreward, 0.85 * bedHere.w));"));
        Assert.That(sea, Does.Contain("float edgeAt = shoreNear * (0.003 + 0.065 * fringe * fringe);"));
    }

    static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string here = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here), "../.."));
}
