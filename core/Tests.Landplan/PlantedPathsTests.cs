using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// An ordinary island's trail and landings as worn ground (PlantedIsland.Worn, #1709): the trail narrower and fainter where the hill is steep, each landing a strip of earth from the shore in with short grass round it, and a path's wear told at each point of the path kit's near map.
public class PlantedPathsTests
{
    [Test]
    public void ATrailIsNarrowerAndFainterWhereTheHillIsSteep()
    {
        var planted = new PlantedIsland { seed = 7 };
        var run = Enumerable.Range(0, 21).Select(k => new Vector2(k * 5f, 0f)).ToList();
        planted.trodden.Add(run);
        foreach (var p in run) planted.steep[p] = p.x < 50f ? 0f : 1f;
        var worn = planted.Worn(Vector2.zero).Single();
        Assert.Less(worn.halfWide.Skip(10).Average(), worn.halfWide.Take(10).Average() * 0.8f);
        Assert.AreEqual(PlantedIsland.TroddenWear, worn.WearAt(0), 1e-4f);
        Assert.AreEqual(PlantedIsland.SteepWear, worn.WearAt(20), 1e-4f);
        var map = PathNear.Of(new List<WornPath> { worn }, Vector2.zero);
        Assert.That(map.WearAt(new Vector2(10f, 0f)), Is.EqualTo(PlantedIsland.TroddenWear).Within(0.02f));
        Assert.That(map.WearAt(new Vector2(90f, 0f)), Is.EqualTo(PlantedIsland.SteepWear).Within(0.02f));
    }

    [Test]
    public void ALandingIsTroddenFromTheShoreInWithShortGrassRoundIt()
    {
        var landing = new Vector2(0f, 100f);
        var planted = new PlantedIsland { seed = 7 };
        planted.landings.Add(new PlantedIsland.Round { at = landing, reach = PlantedIsland.LandingOut });
        var worn = planted.Worn(Vector2.zero).Single();
        Assert.Greater(worn.line[0].y, landing.y + 3f, "from the shore");
        Assert.Less(worn.line[^1].y, landing.y - 2f, "inland");
        Assert.LessOrEqual(worn.halfWide.Max(), PathNear.MostHalfWide);
        Assert.AreEqual(PlantedIsland.LandingGrass, planted.GrassLeftByLandings(landing), 1e-4f);
        Assert.AreEqual(1f, planted.GrassLeftByLandings(landing + new Vector2(PlantedIsland.LandingGrown + 1f, 0f)), 1e-4f);
        Assert.Greater(PlantedIsland.LandingGrass, 0.5f, "short grass, not none");
    }
}
