// The outline a far tree's picture is drawn in (602, TreeOutline): the tree lies within it from every side and height of the eye, it is narrow where only a stem stands, and the slopes the picture leaves out begin past where the shade in corners ends.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class TreeOutlineTests
{
    const float High = 5f, Wide = 3f, Middle = 5f;

    static List<Vector3> Tree()
    {
        var at = new List<Vector3>();
        for (int k = 0; k <= 10; k++)
            for (int a = 0; a < 12; a++)
            {
                float y = k, r = y < 6f ? 0.15f : Mathf.Lerp(2.9f, 0.4f, (y - 6f) / 4f), round = a * Mathf.PI / 6f;
                at.Add(new Vector3(r * Mathf.Cos(round), y, r * Mathf.Sin(round)));
            }
        return at;
    }

    static string Root()
    {
        var at = new System.IO.DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!System.IO.File.Exists(System.IO.Path.Combine(at.FullName, "CLAUDE.md"))) at = at.Parent;
        return at.FullName;
    }

    static float Reach(Vector2[] outline, int span, float y)
    {
        for (int k = 1; k < TreeOutline.Levels; k++)
        {
            Vector2 under = outline[span * TreeOutline.Levels + k - 1], over = outline[span * TreeOutline.Levels + k];
            if (y <= over.y) return Mathf.Lerp(under.x, over.x, (y - under.y) / (over.y - under.y));
        }
        return 0f;
    }

    [Test]
    public void TheTreeLiesWithinItFromEverySide()
    {
        var tree = Tree();
        var outline = TreeOutline.Of(tree, Middle, Wide, High);
        Assert.That(outline.Length, Is.EqualTo(TreeOutline.Spans * TreeOutline.Levels));
        for (int span = 0; span < TreeOutline.Spans; span++)
            for (int tilt = 0; tilt <= 8; tilt++)
                for (int side = 0; side < 40; side++)
                {
                    float up = Mathf.Lerp(TreeOutline.Ups[span], TreeOutline.Ups[span + 1], tilt / 8f), a = side * Mathf.PI / 20f, half = High * Mathf.Cos(up) + Wide * Mathf.Sin(up);
                    foreach (var v in tree)
                    {
                        float x = (v.x * Mathf.Cos(a) - v.z * Mathf.Sin(a)) / Wide, y = (-Mathf.Sin(up) * (Mathf.Sin(a) * v.x + Mathf.Cos(a) * v.z) + Mathf.Cos(up) * (v.y - Middle)) / half;
                        Assert.That(Mathf.Abs(x), Is.LessThanOrEqualTo(Reach(outline, span, y) + 0.01f), $"span {span}, up {up}, side {a}, {v}");
                    }
                }
    }

    [Test]
    public void ItIsNarrowRoundAStem()
    {
        var outline = TreeOutline.Of(Tree(), Middle, Wide, High);
        Assert.That(Reach(outline, 0, -0.9f), Is.LessThan(0.35f));
        float asked = Enumerable.Range(0, 200).Sum(k => Reach(outline, 0, k / 100f - 0.995f)) / 200f;
        Assert.That(asked, Is.LessThan(0.6f));
    }

    [Test]
    public void UncutItIsTheWholeCard()
    {
        Assert.That(TreeOutline.Uncut.Length, Is.EqualTo(TreeOutline.Spans * TreeOutline.Levels));
        for (int span = 0; span < TreeOutline.Spans; span++)
            foreach (float y in new[] { -1f, -0.37f, 0.5f, 1f }) Assert.That(Reach(TreeOutline.Uncut, span, y), Is.EqualTo(1f));
    }

    [Test]
    public void SlopesAreLeftOutOnlyPastTheShadeInCorners()
    {
        string root = Root(), asset = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "unity/Assets/Settings/PC_Renderer.asset")), shader = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "unity/Assets/Boat/Scripts/Look/Shaders/TreePicture.shader"));
        float Of(string text, string pattern) => float.Parse(Regex.Match(text, pattern).Groups[1].Value, CultureInfo.InvariantCulture);
        Assert.That(Of(shader, @"TreeSlopesTo = ([\d.]+)"), Is.GreaterThan(Of(asset, @"Falloff: ([\d.]+)")));
        Assert.That(Regex.Match(shader, @"TreeUps = float4\(([^)]*)\)").Groups[1].Value.Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)), Is.EqualTo(TreeOutline.Ups).Within(1e-6));
        Assert.That(Of(shader, @"_TreeOutline\[(\d+)\]"), Is.EqualTo(TreeOutline.Spans * TreeOutline.Levels / 2));
    }
}
