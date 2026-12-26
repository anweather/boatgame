// Where nothing can lie near the eye (UnderfootBare, #1709): a triangle called bare has no dot at which the land's shader would ask for what lies on it, by the shader's own numbers; low flat sand and the bed are found, and grass, steep ground, rock, shells and worn ways are not; and the cells keep such triangles last and never near, but for those rain shows on, near while it is wet.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class UnderfootBareTests
{
    static readonly System.Func<Vector2, Vector2, bool> NoWays = (_, _) => false;

    static string Shader(string at)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        return File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts", at));
    }

    static float Said(string text, string pattern, int group = 1) => float.Parse(Regex.Match(text, pattern).Groups[group].Value, CultureInfo.InvariantCulture);

    static float Smooth(float from, float to, float at)
    {
        float t = Mathf.Clamp01((at - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static float Green(Vector3 at)
    {
        var q = new Vector2(at.x, at.z);
        float rough = UnderfootBare.Noise(q * 0.35f) * 0.6f + UnderfootBare.Noise(q * 1.7f) * 0.4f, patchy = UnderfootBare.Noise(q * 0.06f);
        return Smooth(1.7f, 3.6f, at.y + (patchy - 0.5f) * 2.2f + (rough - 0.5f) * 0.8f);
    }

    [Test]
    public void TheNumbersAreTheShadersOwn()
    {
        string land = Shader("Land/Shaders/Land.shader"), layers = Shader("Look/Shaders/GroundLayers.hlsl");
        Assert.AreEqual(UnderfootBare.MudFrom, Said(land, @"\bMudFrom = (-?[\d.]+)"));
        Assert.AreEqual(UnderfootBare.ShellsFrom, Said(land, @"\bRubbleFrom = ([\d.]+)"));
        Assert.AreEqual(UnderfootBare.PatchSize, Said(land, @"patchy = Noise\(q \* ([\d.]+)\);"));
        Assert.AreEqual(UnderfootBare.DryTo, Said(land, @"sandHere \* smoothstep\(([\d.]+), [\d.]+, p\.y - _SeaLevel\)\)"));
        const string rough = @"return GroundNoise\(local \* ([\d.]+)\) \* ([\d.]+) \+ GroundNoise\(local \* ([\d.]+)\) \* 0\.4;";
        Assert.AreEqual(UnderfootBare.RoughWide, Said(layers, rough));
        Assert.AreEqual(UnderfootBare.RoughWideShare, Said(layers, rough, 2));
        Assert.AreEqual(UnderfootBare.RoughFine, Said(layers, rough, 3));
        const string green = @"smoothstep\(([\d.]+), 3\.6, height \+ \(patchy - 0\.5\) \* ([\d.]+) \+ \(rough - 0\.5\) \* ([\d.]+)\)";
        Assert.AreEqual(UnderfootBare.GrassFrom, Said(layers, green));
        Assert.AreEqual(UnderfootBare.GrassPatches, Said(layers, green, 2));
        Assert.AreEqual(UnderfootBare.GrassRough, Said(layers, green, 3));
        Assert.That(layers, Does.Contain("(1.0 - smoothstep(0.42, 0.58, upright + (rough - 0.5) * 0.12))"));
        Assert.GreaterOrEqual(UnderfootBare.FaceUp, 0.58f + 0.06f);
        Assert.GreaterOrEqual(UnderfootBare.CornerUp - 0.1f, 0.58f + 0.06f);
        Assert.That(land, Does.Match(@"bool bareSandHere = _MadeLook <= 0\.0 && !floorStrewn && _TroddenWet\.x <= 0\.0 && input\.color\.b <= 0\.0 && pathHere\.mapped <= 0\.0 && !any\(village > 0\.004\)\s+"
            + @"&& GroundGreen\(p\.y, 1\.0, rough, patchy\) <= 0\.0 && GroundBare\(input\.color\.g, leastUpright, rough, p\.y\) <= 0\.0;"), "what the shader calls bare sand has changed: change UnderfootBare with it");
    }

    [Test]
    public void ATriangleCalledBareHasNoGrassAnywhere()
    {
        var bare = new UnderfootBare(UnderfootFloor.Home, Vector2.zero, NoWays);
        int held = 0, could = 0;
        var roll = new System.Random(5);
        for (int k = 0; k < 6000; k++)
        {
            float x = (float)roll.NextDouble() * 900f - 450f, z = (float)roll.NextDouble() * 900f - 450f, y = (float)roll.NextDouble() * 2.2f - 0.2f;
            Vector3 a = new(x, y, z), b = new(x, y + 0.1f, z + 2f), c = new(x + 2f, y - 0.1f, z);
            bool any = false;
            for (int i = 0; i <= 12; i++)
                for (int j = 0; i + j <= 12; j++) any |= Green(a + (b - a) * (i / 12f) + (c - a) * (j / 12f)) > 0f;
            var lies = bare.Lies(a, b, c, 1f, 0f);
            bool said = lies != UnderfootLies.Something;
            if (lies == UnderfootLies.Nothing) Assert.LessOrEqual(y + 0.1f, UnderfootBare.DryTo, "rain shows there");
            Assert.IsFalse(said && any, $"grass on a triangle at {a}");
            if (said) held++;
            if (!any) could++;
        }
        TestContext.Out.WriteLine($"{held} of {could} that hold nothing are called bare");
        Assert.Greater(held, could * 0.85f);
    }

    [Test]
    public void WhatCanHoldSomethingIsNotBare()
    {
        Vector3 a = new(0f, 0f, 0f), b = new(0f, 0f, 2f), c = new(2f, 0f, 0f), up = Vector3.up;
        var home = new UnderfootBare(UnderfootFloor.Home, Vector2.zero, NoWays);
        Assert.AreEqual(UnderfootLies.Nothing, home.Lies(a, b, c, 1f, 0f));
        Assert.AreEqual(UnderfootLies.Nothing, home.Lies(a - up * 9f, b - up * 9f, c - up * 9f, 1f, 0f));
        Assert.AreEqual(UnderfootLies.Something, home.Lies(a + up * 3f, b + up * 3f, c + up * 3f, 1f, 0f));
        Assert.AreEqual(UnderfootLies.Something, home.Lies(a, b, c, 0.7f, 0f));
        Assert.AreEqual(UnderfootLies.Something, home.Lies(a, b, c, 1f, 0.01f));
        Assert.AreEqual(UnderfootLies.Something, home.Lies(a - up * 3f, b, c, 1f, 0f));
        Assert.AreEqual(UnderfootLies.Something, new UnderfootBare(UnderfootFloor.Home, Vector2.zero, (_, hi) => hi.x > 1f).Lies(a, b, c, 1f, 0f));
        Assert.AreEqual(UnderfootLies.Something, new UnderfootBare(UnderfootFloor.Cay, Vector2.zero, NoWays).Lies(a + up * 0.55f, b + up * 0.55f, c + up * 0.55f, 1f, 0f));
        Assert.AreEqual(UnderfootLies.Something, new UnderfootBare(UnderfootFloor.Of("mangrove"), Vector2.zero, NoWays).Lies(a, b, c, 1f, 0f));
    }

    [Test]
    public void BareTrianglesStandLastAndAreNeverNear()
    {
        var at = new Vector3[81 * 81];
        for (int k = 0; k < at.Length; k++) at[k] = new Vector3(k % 81 * 2f, k % 81 < 40 ? -1f : 3f, k / 81 * 2f);
        var tris = new List<int>();
        for (int j = 0; j < 80; j++)
            for (int i = 0; i < 80; i++) tris.AddRange(new[] { j * 81 + i, (j + 1) * 81 + i, j * 81 + i + 1, j * 81 + i + 1, (j + 1) * 81 + i, (j + 1) * 81 + i + 1 });
        var sorted = tris.ToArray();
        bool Low(int a, int b, int c) => at[a].y < 0f && at[b].y < 0f && at[c].y < 0f;
        var cells = UnderfootCells.Sort(at, sorted, (a, b, c) => Low(a, b, c) ? UnderfootLies.Nothing : UnderfootLies.Something);
        Assert.IsTrue(Threes(tris.ToArray()).ToHashSet().SetEquals(Threes(sorted)));
        for (float x = 0f; x <= 160f; x += 10f)
        {
            cells.Look(new Vector3(x, 1f, 80f), true);
            int next = 0;
            foreach (var run in cells.Runs)
            {
                Assert.AreEqual(next, run.first);
                next += run.count;
                for (int t = run.first; t < next; t += 3)
                {
                    bool low = Low(sorted[t], sorted[t + 1], sorted[t + 2]);
                    if (run.near) Assert.IsFalse(low);
                    else if (!low) Assert.Greater((at[sorted[t]] - new Vector3(x, 1f, 80f)).magnitude, UnderfootNear.FloorTo);
                }
            }
            Assert.AreEqual(sorted.Length, next);
        }
        var all = UnderfootCells.Sort(at, sorted, (_, _, _) => UnderfootLies.Nothing);
        Assert.IsFalse(all.Look(at[0], true));
        Assert.AreEqual(1, all.Runs.Count);
        Assert.IsFalse(all.AnyNear);
    }

    [Test]
    public void WhereOnlyRainShowsItIsNearOnlyInTheRain()
    {
        var at = new Vector3[41 * 41];
        for (int k = 0; k < at.Length; k++) at[k] = new Vector3(k % 41 * 4f, 0f, k / 41 * 4f);
        var tris = new List<int>();
        for (int j = 0; j < 40; j++)
            for (int i = 0; i < 40; i++) tris.AddRange(new[] { j * 41 + i, (j + 1) * 41 + i, j * 41 + i + 1 });
        var sorted = tris.ToArray();
        UnderfootLies Lies(int a) => (UnderfootLies)((int)(at[a].x / 8f) % 3);
        var cells = UnderfootCells.Sort(at, sorted, (a, _, _) => Lies(a));
        Assert.IsTrue(Threes(tris.ToArray()).ToHashSet().SetEquals(Threes(sorted)));
        var eye = new Vector3(80f, 1f, 80f);
        foreach (bool wet in new[] { false, true, false })
        {
            Assert.IsTrue(cells.Look(eye, true, wet));
            Assert.AreEqual(sorted.Length, cells.Runs.Sum(r => r.count));
            foreach (var run in cells.Runs)
                for (int t = run.first; t < run.first + run.count; t += 3)
                {
                    var lies = Lies(sorted[t]);
                    if (run.near) Assert.IsTrue(lies == UnderfootLies.Something || wet && lies == UnderfootLies.OnlyRain);
                    else if (lies == UnderfootLies.Something || wet && lies == UnderfootLies.OnlyRain) Assert.Greater((at[sorted[t]] - eye).magnitude, UnderfootNear.FloorTo);
                }
        }
    }

    static IEnumerable<(int, int, int)> Threes(int[] tris) => Enumerable.Range(0, tris.Length / 3).Select(t => (tris[3 * t], tris[3 * t + 1], tris[3 * t + 2]));
}
