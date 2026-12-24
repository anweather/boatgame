using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The other falls of the world followed by the Evening Door's sums (#1707): the forest island's, home's, the gorges' and the fjord's test ground's, each over its own ground as it stands, small and great. Each comes down to its pool, and what each would cost is said.
public class FallsOfTheWorldTests
{
    static void Falls(string name, Vector2 lip, float high, Vector2 way, float level, float wide, float flow, Func<Vector2, float> ground, Vector2[] line = null)
    {
        var place = new FallPlace { lip = new Vector3(lip.x, high, lip.y), way = way.normalized, wide = wide, flow = flow, level = level, pool = lip + way.normalized * 8f, lands = lip + way.normalized * 8f, line = line ?? Array.Empty<Vector2>() };
        var water = FallingWater.Of(place, (x, z, _) => ground(new Vector2(x, z)));
        TestContext.Out.WriteLine($"{name}: {high - level:0} m, {water.strands.Count} strands, {water.seconds:0.0} s in the air at the longest, struck {water.struck.Count} times, lands {(new Vector2(water.lands.x, water.lands.z) - lip).magnitude:0} m out; {water.falling.tris.Count / 3} triangles and {water.mist.tris.Count / 3} of mist");
        Assert.That(water.strands.Count, Is.GreaterThan(FallingWater.Strands(flow) / 2), name + " comes down");
        Assert.That(water.falling.tris.Count / 3, Is.LessThan(5000), name);
    }

    [Test]
    public void TheForestIslandsFall()
    {
        var plan = IslandPlan.Forest(1);
        var t = plan.tall;
        var down = -t.FallsWay;
        Falls("the forest island's", t.Pool - down * (TallLand.PoolBack + 1f), t.fallsHigh, down, t.poolLevel, 3.2f, 0.8f, plan.Height);
    }

    [Test]
    public void HomesFall()
    {
        var plan = IslandPlan.MakeGrownHome(1);
        var g = plan.Grown;
        int lip = Mathf.Clamp(g.fallsLip, 0, g.falls.at.Count - 2);
        Falls("home's", g.falls.at[lip], g.falls.bed[lip] + 0.35f, g.falls.at[lip + 1] - g.falls.at[lip], g.falls.bed[lip + 1] + 0.35f, 3.2f, 1f, plan.Height);
    }

    [Test]
    public void AGorgesFall()
    {
        int met = 0;
        for (int k = 0; k < 60 && met < 3; k++)
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(k % 2 == 0 ? "jungle" : "bamboo"), 300 + k * 17, k % 3 == 0 ? IslandScale.Huge : IslandScale.Large), out _);
            var plan = SitePlanner.Plan(shape, SiteGrant.Own);
            if (!plan.sites.Any(x => x.type.work == SiteWork.Gorge)) continue;
            IslandMaker.Shape(shape, plan);
            if (shape.gorge == null) continue;
            met++;
            var r = shape.gorge.river;
            int at = shape.gorge.falls;
            Falls($"a gorge's (recipe {k})", r[at].at, r[at].bed + 0.3f, r[at + 1].at - r[at].at, r[at + 1].bed + 0.3f, 4f, 3f, shape.Height);
        }
        Assert.That(met, Is.GreaterThan(0));
    }

    [Test]
    public void TheFjordsFall()
    {
        var line = FjordGround.FallLine;
        Falls("the fjord's", line[0], FjordGround.Height(line[0].x, line[0].y) + 0.3f, line[^1] - line[0], FjordGround.Height(line[^1].x, line[^1].y) + 0.3f, 3f, 1.5f, p => FjordGround.Height(p.x, p.y), line);
    }
}
