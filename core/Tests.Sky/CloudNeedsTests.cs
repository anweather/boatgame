using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The map of where no cloud can stand: at places between its samples, and with the wind's wobble at its worst, it never asks for damper air than the shader's own sums do, nor names a lower top; it says something worth reading; and the shader's sums are still those it was made from.
public class CloudNeedsTests
{
    static byte[] shape, r, g;
    static CloudNeeds plain, gathered;

    [OneTimeSetUp]
    public void Made()
    {
        shape = CloudNoise.Volume(CloudNoise.ShapeSize, CloudNoise.Shape);
        CloudNoise.Footprints(CloudNoise.FootprintSize, out r, out g);
        plain = CloudNeeds.Plain(shape, r, g);
        gathered = CloudNeeds.Gathered(shape, r, g);
    }

    static float At(CloudNeeds n, float x, float z, int channel)
    {
        int i = (int)(Mathf.Repeat(x / n.span, 1f) * n.cells) % n.cells, j = (int)(Mathf.Repeat(z / n.span, 1f) * n.cells) % n.cells;
        return n.needs[(j * n.cells + i) * 4 + channel];
    }

    [Test]
    public void AHeapNeverStandsInDrierAirThanTheMapAllows()
    {
        const float margin = 0.03f;
        for (int k = 0; k < 40000; k++)
        {
            float x = Seeded.Sky(3, k, 1) * plain.span, z = Seeded.Sky(3, k, 2) * plain.span;
            float dx = (Seeded.Sky(3, k, 3) * 2f - 1f), dz = (Seeded.Sky(3, k, 4) * 2f - 1f);
            var (heap, sheet) = CloudNeeds.PlainAt(shape, r, g, x, z);
            Assert.That(At(plain, x + dx * plain.near, z + dz * plain.near, 0), Is.LessThanOrEqualTo(heap + margin));
            Assert.That(At(plain, x + dx * plain.near, z + dz * plain.near, 1), Is.LessThanOrEqualTo(sheet + margin));
            Assert.That(At(plain, x + dx * plain.wide, z + dz * plain.wide, 2), Is.LessThanOrEqualTo(heap + margin));
            Assert.That(At(plain, x + dx * plain.wide, z + dz * plain.wide, 3), Is.LessThanOrEqualTo(sheet + margin));
        }
    }

    [Test]
    public void AGatheredHeapNeverStandsInDrierAirNorHigherThanTheMapAllows()
    {
        const float margin = 0.01f;
        float wobble = CloudNeeds.WobbleMost(shape);
        for (int k = 0; k < 40000; k++)
        {
            float x = Seeded.Sky(5, k, 1) * gathered.span, z = Seeded.Sky(5, k, 2) * gathered.span;
            float dx = (Seeded.Sky(5, k, 3) * 2f - 1f), dz = (Seeded.Sky(5, k, 4) * 2f - 1f), turn = Seeded.Sky(5, k, 5) * 6.2831853f;
            var (need, tall) = CloudNeeds.GatheredAt(r, g, x, z, new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * wobble);
            Assert.That(At(gathered, x + dx * gathered.near, z + dz * gathered.near, 0), Is.LessThanOrEqualTo(need + margin));
            Assert.That(At(gathered, x + dx * gathered.near, z + dz * gathered.near, 1), Is.GreaterThanOrEqualTo(tall - margin));
            Assert.That(At(gathered, x + dx * gathered.wide, z + dz * gathered.wide, 2), Is.LessThanOrEqualTo(need + margin));
            Assert.That(At(gathered, x + dx * gathered.wide, z + dz * gathered.wide, 3), Is.GreaterThanOrEqualTo(tall - margin));
        }
        Assert.That(gathered.highest, Is.InRange(0.5f, 1.1f));
    }

    [Test]
    public void AFairSkysAirIsTooDryForAHeapOverAGoodShareOfTheMap()
    {
        int dry = 0;
        for (int k = 0; k < plain.cells * plain.cells; k++) if (plain.needs[k * 4] > 0.45f) dry++;
        Assert.That(dry / (float)(plain.cells * plain.cells), Is.GreaterThan(0.25f));
    }

    [Test]
    public void TheShadersSumsAreStillTheOnesTheMapWasMadeFrom()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shaders = Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders");
        string sky = string.Concat(new[] { "OpenSkies.hlsl", "HeapShapes.hlsl", "HeapForms.hlsl", "HeapsDensity.hlsl", "PlainHeaps.hlsl" }.Select(f => File.ReadAllText(Path.Combine(shaders, f)))).Replace("\n", " ");
        while (sky.Contains("  ")) sky = sky.Replace("  ", " ");
        Assert.That(File.ReadAllText(Path.Combine(shaders, "ClearAir.hlsl")), Does.Contain("DampMargin = 0.03"));
        foreach (string line in new[]
        {
            "float foot = saturate((m.heapCells.r - (1.0 - lerp(f.air, HeapsAir(f.air) * GatherFat, gather) * (0.8 + 0.4 * m.heapCells.g))) / 0.5);",
            "float sheet = saturate((m.small * 0.85 + m.cells.r * 0.15 - (1.0 - sheetAir * (1.2 + 0.3 * m.cells.g))) / 0.35);",
            "Footprints(q.xz * 4.0 + warp * 1500.0 + m.push * 2400.0, 24000.0)", "Footprints(q.xz + warp * 3000.0 + seaBend, 24000.0)",
            "float type = saturate(0.75 + (m.kind", " - 0.5) * 0.5 - smoothstep(0.5, 0.8, f.air) * 0.9 - m.rainSheet * 2.0);",
            "lerp((0.03 + 0.06 * m.cells.g) * (0.55 + 0.45 * m.small), lerp(0.16, GatherTall * SplitLowered * (0.6 + 0.4 * m.heapCells.g), gather), type) * lerp(1.0, 0.015 + 0.985 * lerp(pow(heap, 1.35), 1.0 - pow(saturate(1.0 - heap), CottonDome), gather), type)",
            "cells = lerp(field.r, field.a, SplitShared);", "SplitShared = SplitHere * SplitShare;", "SplitLowered = 1.0 - SplitLower * SplitHere;", "float heap = saturate((cells - (1.0 - HeapsAir(air) * (0.8 + 0.4 * field.g) * GatherFat)) / 0.5);",
            "SplitShare = 0.5, SplitLower = 0.5, SplitScale = 0.6", "SplitShift = 15000.0",
            "GatherScale = 0.2, GatherShift = 7000.0, GatherTall = 0.5", "GatherFat = 1.8", "GatherWobbleLod = 3.0, GatherWobble = 1600.0", "FluffTower = 0.5", "SwellSize = 40000.0, SwellShift = 8000.0, SwellFrom = 0.5, SwellFull = 0.95, SwellRidgeShift = 9000.0", "SeaMountain = 2.0", "SeaRidge = 0.5",
        }) Assert.That(sky, Does.Contain(line));
    }
}
