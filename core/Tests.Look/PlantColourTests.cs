using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The home island's plants in the flora palette's colours (F60, A1 to A4): today's shapes are lifted off their near-black to the palette's greens, every leaf carries a paler underside, a bush shows some copper new leaves and some yellow dead ones and a fern a brown skirt, and each kind takes its own range of hue, not brightness alone.
public class PlantColourTests
{
    static float MeanLuminance(IEnumerable<Color> cs) => cs.Average(c => FloraPalette.Luminance(c));

    static bool Near(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.02f;

    [Test]
    public void TheBushIsLiftedOffItsNearBlack()
    {
        var bush = PlantShapes.Bush(false);
        Assert.That(MeanLuminance(bush.colors), Is.GreaterThan(FloraPalette.Luminance(PlantShapes.BushLeafDark) * 2f));
    }

    [Test]
    public void EveryLeafyShapeHasPalerUndersides()
    {
        var shapes = new Dictionary<string, ForestShapes.Shape>
        {
            ["vine"] = PlantShapes.Vine(), ["bush"] = PlantShapes.Bush(false), ["flowering bush"] = PlantShapes.Bush(true),
            ["screwpine"] = PlantShapes.Screwpine(), ["fern"] = PlantShapes.Fern(),
        };
        foreach (var (name, s) in shapes)
        {
            var unders = s.Unders();
            Assert.That(unders.Count, Is.EqualTo(s.verts.Count), name);
            int differ = Enumerable.Range(0, unders.Count).Count(i => !Near(unders[i], s.colors[i]));
            Assert.That(differ, Is.GreaterThan(s.verts.Count / 4), name + ": leaves with an underside of their own");
        }
    }

    [Test]
    public void ABushHasNewLeavesAndDeadOnes()
    {
        var c = FloraPalette.Of(FloraKind.Bush);
        var bush = PlantShapes.Bush(false);
        int leaves = PlantShapes.BushStems * PlantShapes.BushTwigs * PlantShapes.BushLeavesOnATwig;
        int newLeaves = bush.colors.Count(x => Near(x, c.newLeaf)) / 4, deadLeaves = bush.colors.Count(x => Near(x, c.deadLeaf)) / 4;
        Assert.That(newLeaves, Is.InRange(5, leaves / 6), "a few new leaves");
        Assert.That(deadLeaves, Is.InRange(5, leaves / 6), "a few dead leaves");
    }

    [Test]
    public void AFernHasABrownSkirt()
    {
        var c = FloraPalette.Of(FloraKind.Fern);
        var fern = PlantShapes.Fern();
        float dead = fern.colors.Count(x => Mathf.Abs(x.r - c.deadLeaf.r) < 0.08f && x.r > x.g);
        Assert.That(dead / fern.colors.Count, Is.InRange(0.1f, 0.6f));
    }

    [Test]
    public void EachKindTurnsItsHueWithinItsOwnRange()
    {
        foreach (var k in new[] { FloraKind.BeachVine, FloraKind.SeaGrassTuft, FloraKind.Bush, FloraKind.FloweringBush, FloraKind.Screwpine, FloraKind.Fern, FloraKind.Thicket })
        {
            var tint = FloraPalette.ShaderTint(k);
            Assert.That(tint.y - tint.x, Is.GreaterThan(0f), k + " turns its hue");
            Assert.That(Mathf.Max(Mathf.Abs(tint.x), Mathf.Abs(tint.y)), Is.LessThanOrEqualTo(FloraPalette.HueMost), k.ToString());
        }
        Assert.That(FloraPalette.ShaderTint(null), Is.EqualTo(new Vector4(0f, 0f, FloraPalette.BrightLeast, FloraPalette.BrightMost)), "the forest's trees keep brightness alone");
    }
}
