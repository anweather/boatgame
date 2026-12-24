// The Evening Door's lava flows held to plain rules (#1660): real flows' thickness, one gentle dip through the whole mountain, every flow whole from its red soil to its rubbly top, a face that is eaten back only at the soil and the lip, and the shader counting the same flows.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class LavaFlowsTests
{
    static IEnumerable<(float x, float z)> Places()
    {
        for (float x = -480f; x <= 480f; x += 60f)
            for (float z = -480f; z <= 480f; z += 60f) yield return (x, z);
    }

    [Test]
    public void AFlowIsAsThickAsRealOnesAndNoTwoNeighboursAlike()
    {
        var thick = new List<float>();
        for (int k = 2; k < LavaFlows.Count - 1; k++) thick.Add(Places().Average(p => LavaFlows.TopOf(k, p.x, p.z) - LavaFlows.TopOf(k - 1, p.x, p.z)));
        TestContext.Out.WriteLine(string.Join(", ", thick.Select(t => t.ToString("0", CultureInfo.InvariantCulture))));
        Assert.That(thick, Is.All.InRange(10f, 44f));
        for (int k = 1; k < thick.Count; k++) Assert.That(Mathf.Abs(thick[k] - thick[k - 1]), Is.GreaterThan(1.5f));
    }

    [Test]
    public void TheWholeMountainDipsOneWayAndGently()
    {
        for (int k = 1; k < LavaFlows.Count; k++)
        {
            float rise = (LavaFlows.TopOf(k, 0f, 450f) - LavaFlows.TopOf(k, 0f, -450f)) / 900f;
            Assert.That(Mathf.Atan(rise) * Mathf.Rad2Deg, Is.InRange(1.8f, 4f), $"{k}");
        }
    }

    [Test]
    public void EveryFlowIsWholeAndItsPartsLieInOrder()
    {
        foreach (var (x, z) in Places())
        {
            int before = -1;
            var part = FlowPart.Rubble;
            for (float y = -20f; y < 330f; y += 0.25f)
            {
                var f = LavaFlows.At(new Vector3(x, y, z), 0f);
                Assert.That(f.flow, Is.InRange(before, before + 2));
                if (f.flow == before) Assert.That(f.Part, Is.GreaterThanOrEqualTo(part));
                (before, part) = (f.flow, f.Part);
                Assert.That(f.up, Is.InRange(0f, f.thick + 0.01f));
                Assert.That(LavaFlows.Back(f), Is.InRange(0f, 4.5f));
            }
        }
    }

    [Test]
    public void TheTopOfAFlowIsWhereTheNextBegins()
    {
        foreach (var (x, z) in Places())
            for (int k = 0; k < LavaFlows.Count - 1; k++)
            {
                float top = LavaFlows.TopOf(k, x, z);
                Assert.That(LavaFlows.At(new Vector3(x, top - 0.05f, z), 0f).flow, Is.EqualTo(k));
                Assert.That(LavaFlows.At(new Vector3(x, top + 0.05f, z), 0f).flow, Is.EqualTo(k + 1));
            }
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

    static List<float> Numbers(string text) => Regex.Matches(text, @"(?<![\w.])-?\d+\.?\d*").Select(m => float.Parse(m.Value, CultureInfo.InvariantCulture)).ToList();

    [TestCase(@"\btops = \{(.*?)\}", @"FlowTops\[Flows\] = \{(.*?)\}")]
    [TestCase(@"\bstanding = \{(.*?)\}", @"FlowStanding\[Flows\] = \{(.*?)\}")]
    [TestCase(@"\bsoils = \{(.*?)\}", @"FlowSoils\[Flows\] = \{(.*?)\}")]
    [TestCase(@"DipEast = (.*?);", @"FlowDipEast = (.*?);")]
    [TestCase(@"float Swell\(.*?=> (.*?);", @"float FlowSwell\(.*?return (.*?);")]
    [TestCase(@"new FlowHere\(k, (.*?);", @"f\.columns = (.*?)return f;")]
    public void TheShaderCountsTheSameFlows(string plain, string shader)
    {
        string One(string file, string what) => Regex.Match(Read(file), what, RegexOptions.Singleline) is { Success: true } m ? m.Groups[1].Value : throw new InvalidOperationException(what);
        var a = Numbers(One("LandPlan/LavaFlows.cs", plain));
        Assert.That(a, Is.Not.Empty);
        Assert.That(Numbers(One("Land/Shaders/RockColumns.hlsl", shader)), Is.EqualTo(a));
    }
}
