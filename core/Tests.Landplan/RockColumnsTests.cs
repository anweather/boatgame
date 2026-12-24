// The Evening Door's basalt columns held to plain rules (#1660): a place's own lines lead back to it, every column is found again from its middle, they are as slender as the real ones and as uneven, no set of them runs the way its neighbour does, and the shader counts the same columns by the same numbers.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class RockColumnsTests
{
    static Vector3 Somewhere(int k) => new(-430f + 280f * Seeded.Unit(k, 1, 1), -4f + 150f * Seeded.Unit(k, 2, 1), -260f + 500f * Seeded.Unit(k, 3, 1));

    [Test]
    public void APlaceIsFoundAgainAndSoIsItsColumn()
    {
        var met = new HashSet<ColumnSet>();
        for (int k = 0; k < 4000; k++)
        {
            var p = Somewhere(k);
            var f = RockColumns.FrameAt(p);
            var q = RockColumns.Laid(f, p);
            met.Add(f.set);
            if (f.set == ColumnSet.Vault && q.y < 12f) continue;
            Assert.That((RockColumns.Back(f, q) - p).magnitude, Is.LessThan(0.02f), $"{f.set} {p}");
            var c = RockColumns.At(f, q);
            var middle = RockColumns.Place(c);
            Assert.That(RockColumns.At(f, new Vector3(middle.x, q.y, middle.y)).Same(c), $"{f.set} {p}");
        }
        Assert.That(met, Has.Count.EqualTo(4));
    }

    [TestCase(-330f, 20f, 60f, 0.95f, 1.45f)]
    [TestCase(-330f, 20f, -62f, 0.95f, 1.45f)]
    [TestCase(-330f, 98f, 0f, 0.95f, 1.45f)]
    [TestCase(-330f, 120f, 30f, 0.8f, 1.2f)]
    [TestCase(-300f, 12f, 260f, 0.95f, 1.45f)]
    [TestCase(-20f, 12f, 330f, 0.95f, 1.45f)]
    public void ColumnsAreSlenderAndNoTwoAlike(float x, float y, float z, float least, float most)
    {
        var f = RockColumns.FrameAt(new Vector3(x, y, z));
        var q = RockColumns.Laid(f, new Vector3(x, y, z));
        var areas = new Dictionary<(int, int), float>();
        const float Fine = 0.05f, Half = 9f;
        for (float a = -Half; a < Half; a += Fine)
            for (float b = -Half; b < Half; b += Fine)
            {
                var c = RockColumns.At(f, new Vector3(q.x + a, q.y, q.z + b));
                areas[(c.i, c.j)] = areas.GetValueOrDefault((c.i, c.j)) + Fine * Fine;
            }
        var wide = areas.Where(p => (RockColumns.Place(new RockColumn(f.set, f.clump, p.Key.Item1, p.Key.Item2)) - new Vector2(q.x, q.z)).magnitude < Half - 2f).Select(p => 2f * Mathf.Sqrt(p.Value / 3.1416f)).OrderBy(w => w).ToList();
        TestContext.Out.WriteLine($"{f.set}: {wide.Count} columns, {wide[0]:0.00} to {wide[^1]:0.00} m, {wide.Average():0.00} on the mean");
        Assert.That(wide.Average(), Is.InRange(least, most));
        Assert.That(wide[0], Is.GreaterThan(0.55f));
        Assert.That(wide[^1], Is.LessThan(1.8f));
        Assert.That(wide[^1] / wide[0], Is.GreaterThan(1.3f));
    }

    [Test]
    public void TheCoastLeansAnotherWayFromBayToBayAndNeverFar()
    {
        var bays = new Dictionary<int, (Vector3 along, float top)>();
        for (int k = 0; k < 6000; k++)
        {
            var p = Somewhere(k);
            p.y = 4f;
            var f = RockColumns.FrameAt(p);
            if (f.set != ColumnSet.Coast) continue;
            var low = p - Vector3.forward * RockColumns.North;
            uint own = RockColumns.Bay(low, out var middle, out _);
            bays[f.clump] = (f.along, RockColumns.BayTop(new Vector3(middle.x, 0f, middle.y), own, middle));
            Assert.That(f.along.y, Is.GreaterThan(0.72f));
            Assert.That(Mathf.Abs(Vector3.Dot(f.along, f.across)) + Mathf.Abs(Vector3.Dot(f.along, f.aside)), Is.LessThan(1e-4f));
        }
        Assert.That(bays.Count, Is.GreaterThan(12));
        Assert.That(bays.Values.Max(b => b.top) - bays.Values.Min(b => b.top), Is.GreaterThan(20f));
        Assert.That(bays.Values.Average(a => bays.Values.Average(b => Vector3.Dot(a.along, b.along))), Is.LessThan(0.985f));
    }

    static string Read(string file)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", file);
            if (File.Exists(at)) return File.ReadAllText(at);
        }
        throw new FileNotFoundException(file);
    }

    static string Body(string text, string name)
    {
        var m = Regex.Match(text, $@"\b{name}\([^;{{}}]*\)\s*(=>|\{{)");
        Assert.That(m.Success, name);
        int from = m.Index + m.Length, deep = 1, to = from;
        if (m.Groups[1].Value == "=>") return text[from..text.IndexOf(';', from)];
        for (; deep > 0; to++) deep += text[to] == '{' ? 1 : text[to] == '}' ? -1 : 0;
        return text[from..to];
    }

    static List<string> Numbers(string body) => Regex.Matches(body, @"(?<![\w.])(0x[0-9A-Fa-f]+|\d+\.?\d*)").Select(m => m.Value.StartsWith("0x") ? m.Value.ToUpperInvariant() : float.Parse(m.Value, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture)).ToList();

    [TestCase("Hash", "ColumnHash")]
    [TestCase("LegTop", "ColumnLegTop")]
    [TestCase("Turned", "ColumnTurned")]
    [TestCase("VaultTo", "ColumnVaultTo")]
    [TestCase("Swayed", "ColumnSwayed")]
    [TestCase("Drifted", "ColumnDrifted")]
    [TestCase("Tongue", "ColumnTongue")]
    [TestCase("AtArch", "ColumnAtArch")]
    [TestCase("BayTop", "ColumnBayTop")]
    public void TheShaderCountsByTheSameNumbers(string plain, string shader) => Assert.That(Numbers(Body(Read("Land/Shaders/RockColumns.hlsl"), shader)), Is.EqualTo(Numbers(Body(Read("LandPlan/RockColumns.cs"), plain))));

    [Test]
    public void TheShaderLaysItsLinesByTheSameNumbers()
    {
        string cs = Read("LandPlan/RockColumns.cs"), hlsl = Read("Land/Shaders/RockColumns.hlsl");
        HashSet<string> Plain(params string[] names) => names.SelectMany(n => Numbers(Body(cs, n))).ToHashSet();
        HashSet<string> Shader(params string[] names) => names.SelectMany(n => Numbers(Body(hlsl, n))).ToHashSet();
        Assert.That(Shader("ColumnTangled"), Is.EquivalentTo(Plain("Tangled")));
        Assert.That(Shader("ColumnBay"), Is.EquivalentTo(Plain("Bay")));
        Assert.That(Shader("ColumnCoasted"), Is.EquivalentTo(Plain("Coasted")));
        Assert.That(Shader("ColumnLaid"), Is.EquivalentTo(Plain("Laid", "Fanned", "Leant")));
        Assert.That(Shader("ColumnPlace"), Is.EquivalentTo(Plain("Place")));
        foreach (var (plain, shader, value) in new[] { ("North", "ColumnsNorth", RockColumns.North), ("Wide", "ColumnWide", RockColumns.Wide), ("ThinWide", "ColumnThinWide", RockColumns.ThinWide), ("Uneven", "ColumnUneven", RockColumns.Uneven), ("Row", "ColumnRow", RockColumns.Row), ("Clump", "ColumnClump", RockColumns.Clump), ("BayWide", "ColumnBayWide", RockColumns.BayWide) })
            Assert.That(float.Parse(Regex.Match(hlsl, $@"\b{shader} = (-?[\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture), Is.EqualTo(value), plain);
    }
}
