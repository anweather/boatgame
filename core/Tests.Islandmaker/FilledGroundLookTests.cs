// Ground a city has raised out of the sea looks like ground (C48): on the bone city's island no point of the ground as drawn stands over the sea where the ground's map says sea, the foot of each fill's bank taking the beach's look.
using NUnit.Framework;
using UnityEngine;

public class FilledGroundLookTests
{
    [Test]
    public void NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea()
    {
        var (shape, sites) = CityPlanTests.Settle(13, "bone");
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var drawn = new MadeGround(shape, grid.half, step);
        int over = 0, sea = 0;
        string first = null;
        for (float x = -700f; x <= 700f; x += 2f)
            for (float z = -700f; z <= 700f; z += 2f)
            {
                var at = sites.city.centre + new Vector2(x, z);
                if (drawn.Shape(at, out _, out _, out _) < 0.2f) continue;
                over++;
                if (drawn.GroundAt(at) != MadeLook.Sea) continue;
                sea++;
                first ??= $"({at.x:0}, {at.y:0})";
            }
        Assert.Greater(over, 100000);
        Assert.AreEqual(0, sea, $"ground drawn 0.2 m or more over the sea that looks like the sea, the first at {first} (85 before C48, 183 in play at 2 m)");
    }
}
