// The cut leaves' corners and the soft flames' sum (#1709): a corner's two numbers give back its place on the sheet, its share of the sky and its looseness; both are off unless asked for, and on in everything new; and a hearth is the same fire for the same second, its cards born and gone at nothing, its smoke over its flames, its glow about one, and each flame's own look made with the fire's pictures, which a plain copy of a material loses.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class CutLeavesTests
{
    [Test]
    public void BothAreOffUnlessAskedForAndAllNewTurnsThemOn()
    {
        Assert.IsFalse(CutLeaves.On);
        Assert.IsFalse(HearthFlames.On);
        var given = AllNew.Given(new[] { AllNew.Flag });
        foreach (string flag in new[] { CutLeaves.Flag, HearthFlames.Flag }) CollectionAssert.Contains(given, flag);
        CollectionAssert.DoesNotContain(AllNew.Given(new[] { AllNew.Flag, AllNew.Without, "cut-leaves" }), CutLeaves.Flag);
    }

    [Test]
    public void LowDetailKeepsThePlantsAsTheyWere()
    {
        Assert.IsFalse(CutLeaves.Chosen(true, 0));
        Assert.IsTrue(CutLeaves.Chosen(true, 1));
        Assert.IsFalse(CutLeaves.Chosen(false, 2));
    }

    [Test]
    public void ACornerGivesBackWhatItWasTold()
    {
        foreach (LeafSpray spray in System.Enum.GetValues(typeof(LeafSpray)))
            foreach (float u in new[] { 0f, 0.4f, 1f })
                foreach (float v in new[] { 0f, 0.5f, 1f })
                {
                    var c = CutLeaves.Corner(spray, u, v, 0.6f, 1f);
                    Vector2 whole = new(Mathf.Floor(c.x), Mathf.Floor(c.y)), at = c - whole;
                    Assert.AreEqual(0.6f, whole.x / CutLeaves.Steps, 0.51f / CutLeaves.Steps);
                    Assert.AreEqual(1f, whole.y / CutLeaves.Steps, 1e-4f);
                    Assert.AreEqual((int)spray % CutLeaves.Each, Mathf.FloorToInt(at.x * CutLeaves.Across) + CutLeaves.Across * Mathf.FloorToInt(at.y * CutLeaves.Down));
                }
    }

    [Test]
    public void ALeafThatStandsAloneIsAmongTheLastOfItsSheet()
    {
        foreach (var alone in new[] { LeafSpray.Taro, LeafSpray.TaroTorn, LeafSpray.FernFronds, LeafSpray.Blades, LeafSpray.FallenPetals }) Assert.IsTrue(CutLeaves.Alone(alone), alone.ToString());
        foreach (var twig in new[] { LeafSpray.Flowers, LeafSpray.BroadCoral, LeafSpray.Breadfruit, LeafSpray.GreatLeaf }) Assert.IsFalse(CutLeaves.Alone(twig), twig.ToString());
        Assert.AreEqual((System.Enum.GetValues(typeof(LeafSpray)).Length + CutLeaves.Each - 1) / CutLeaves.Each, CutLeaves.Sheets);
    }

    [Test]
    public void APatchFollowsTheGroundAndALongLeafBendsFromItsRoot()
    {
        var p = new CutPieces();
        p.Patch(LeafSpray.FallenPetals, 2, new Vector3(3f, 0f, 1f), 0.7f, 0.6f, at => 0.1f * at.x);
        foreach (var v in p.at) Assert.AreEqual(0.1f * v.x, v.y, 1e-5f);
        p.Clear();
        p.Strip(LeafSpray.FernFronds, 0f, 0.5f, Vector3.up, new Vector3(1f, 1f, 0f), 1f, 0.4f, 0.6f, 4, 0.1f, 1f, 0.5f);
        Assert.AreEqual(4 * 4 * 3, p.triangles.Count);
        Assert.Less((p.at[1] - Vector3.up).magnitude, 1e-4f);
        Assert.Less(p.at[^2].y, 1f + 0.7072f - 0.5f);
        foreach (var n in p.normals) Assert.AreEqual(1f, n.magnitude, 1e-3f);
    }

    [Test]
    public void TheSameSecondIsTheSameFireAndNothingAppearsOrGoesAtOnce()
    {
        List<HearthFlames.Card> a = new(), b = new();
        for (int k = 0; k < 400; k++)
        {
            double t = 1000.0 + k * 0.05;
            HearthFlames.At(a, Vector3.zero, 1f, t, 7, Vector2.zero);
            HearthFlames.At(b, Vector3.zero, 1f, t, 7, Vector2.zero);
            Assert.AreEqual(a.Count, b.Count);
            for (int i = 0; i < a.Count; i++) Assert.AreEqual(a[i].foot, b[i].foot);
            HearthFlames.At(b, Vector3.zero, 1f, t + 0.01, 7, Vector2.zero);
            for (int i = 0; i < a.Count; i++) Assert.Less(Mathf.Abs(a[i].bright - b[i].bright), 0.2f, a[i].kind.ToString());
            foreach (var c in a.Where(c => c.bright > 0f && c.age < 0.01f)) Assert.Less(c.bright, 0.25f);
        }
    }

    [Test]
    public void ItsGlowIsTheSumOfItsFlamesAndStaysAboutOne()
    {
        var cards = new List<HearthFlames.Card>();
        float sum = 0f, least = 9f, most = 0f;
        const int Seconds = 600;
        for (int k = 0; k < Seconds; k++)
        {
            HearthFlames.At(cards, Vector3.zero, 0.42f, k * 0.37, 3, Vector2.zero);
            float g = HearthFlames.Glow(cards, 0.42f);
            (sum, least, most) = (sum + g, Mathf.Min(least, g), Mathf.Max(most, g));
        }
        TestContext.Out?.WriteLine($"mean {sum / Seconds}, from {least} to {most}");
        Assert.AreEqual(1f, sum / Seconds, 0.06f);
        Assert.Greater(least, 0.7f);
        Assert.Less(most, 1.3f);
        Assert.Greater(most - least, 0.08f);
        Assert.Less(HearthFlames.Glow(new List<HearthFlames.Card>(), 1f), 0.8f);
    }

    [Test]
    public void SmokeBeginsWhereTheFlamesEnd()
    {
        var cards = new List<HearthFlames.Card>();
        for (int k = 0; k < 200; k++)
        {
            HearthFlames.At(cards, Vector3.zero, 1f, k * 0.31, 5, Vector2.zero);
            float smoke = cards.Where(c => c.kind == HearthFlames.Kind.Smoke).Min(c => c.foot.y), body = cards.Where(c => c.kind == HearthFlames.Kind.Body).Max(c => c.foot.y + 0.5f * c.high);
            Assert.Greater(smoke, body);
        }
    }

    static string Scripts()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "CLAUDE.md"))) d = d.Parent;
        return Path.Combine(d!.FullName, "unity", "Assets", "Boat", "Scripts");
    }

    [Test]
    public void NoPlainCopyIsMadeOfAFiresLook()
    {
        var plain = new Regex(@"new Material\([^;{]*FireOption\.(For|LicksFor)\(");
        var plainly = Directory.EnumerateFiles(Scripts(), "*.cs", SearchOption.AllDirectories).Where(f => plain.IsMatch(File.ReadAllText(f))).Select(Path.GetFileName);
        CollectionAssert.IsEmpty(plainly, "a plain copy loses the fire's pictures, which Flame.shader names in no property, and burns as an orange rectangle: FireOption.CopyOf");
    }
}
