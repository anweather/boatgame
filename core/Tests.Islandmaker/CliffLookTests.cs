// A made island's cliff look stays on its sheer faces (F39): the downs' white chalk is drawn where the ground as drawn falls steeply on both sides of a cell (MadeGround.CliffDrawnFrom), never on the flat top above a cliff or the flat foot below it, which a cell's steepness taken across both its sides once painted white.
using NUnit.Framework;
using UnityEngine;

public class CliffLookTests
{
    [Test]
    public void TheDownsChalkIsDrawnOnTheCliffsFacesAndNotOnTheFlatGroundBesideThem()
    {
        int faces = 0, flat = 0;
        string first = null;
        foreach (int seed in new[] { 5150, 7, 21 })
        {
            var shape = new IslandShape(IslandRecipe.Of(Biomes.Find("downs"), seed));
            var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
            grid.GridPoints(out float step);
            var drawn = new MadeGround(shape, grid.half, step);
            for (float x = -grid.half; x < grid.half; x += 2f)
                for (float z = -grid.half; z < grid.half; z += 2f)
                {
                    var at = new Vector2(x, z);
                    float h = drawn.Shape(at, out _, out _, out _);
                    if (h < 0.5f || drawn.UnderAt(at, out _) != MadeLook.Cliff) continue;
                    float most = 0f;
                    foreach (var d in new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down })
                        most = Mathf.Max(most, Mathf.Abs(drawn.Shape(at + d * 2f, out _, out _, out _) - h) / 2f);
                    if (most > IslandShape.CliffSlope / 2f) { faces++; continue; }
                    flat++;
                    first ??= $"seed {seed} ({x:0}, {z:0}) {h:0.0} m up";
                }
        }
        Assert.Greater(faces, 150, "the downs' sheer cliffs keep their chalk (289 at 2 m)");
        Assert.AreEqual(0, flat, $"flat ground drawn as cliff, the first at {first}");
    }

    [Test]
    public void ACellAtTheTopOrFootOfAOneSidedDropIsNoFaceButOneWithADropBothSidesIs()
    {
        var h = new float[25];
        for (int j = 0; j < 5; j++)
            for (int i = 0; i < 5; i++)
                h[j * 5 + i] = i <= 1 ? 30f : i == 2 ? 15f : 0f;
        Assert.Less(MadeGround.FaceSlope(h, 1 * 5 + 1, 5, 4f), 0.01f);
        Assert.Greater(MadeGround.FaceSlope(h, 1 * 5 + 2, 5, 4f), IslandShape.CliffSlope);
        Assert.Less(MadeGround.FaceSlope(h, 1 * 5 + 3, 5, 4f), 0.01f);
    }
}
