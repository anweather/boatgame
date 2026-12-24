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
        planted.Add(new Vector2(-30f, 88f), new Vector2(30f, 90f), 0.8f);
        var all = planted.Worn(Vector2.zero).ToList();
        var worn = all[0];
        Assert.Greater(worn.line[0].y, landing.y + 3f, "from the shore");
        Assert.AreEqual(89f, worn.line[^1].y, 0.2f, "to the way that passes");
        Assert.Greater(worn.WearAt(worn.line.Count - 1), worn.WearAt(0));
        Assert.Greater(all.Count(p => !p.Area), 2, "more tracks than one");
        foreach (var p in all) Assert.LessOrEqual(p.halfWide.Max(), 1.2f, "no wide smooth patch");
        Assert.IsTrue(all.Where(p => !p.Area).Skip(1).All(p => worn.From(p.line[^1]) < 1f), "each joins the first");
        Assert.AreEqual(PlantedIsland.LandingGrass, planted.GrassLeftByLandings(landing), 1e-4f);
        Assert.AreEqual(1f, planted.GrassLeftByLandings(landing + new Vector2(PlantedIsland.LandingGrown + 1f, 0f)), 1e-4f);
        Assert.Greater(PlantedIsland.LandingGrass, 0.5f, "short grass, not none");
    }
}
