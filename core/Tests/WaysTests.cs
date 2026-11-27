// Streets, ramps, paths, farmland and island sizes (D30): a way up a steep hill winds rather than climbing straight, keeps to its grade but where it climbs as steps, never fills the sea and never cuts deeper than its cap; farmland is plots of more than one crop with hedges, kept out of a town's clearing; islands come in every size from islets to huge; one great city stands on a sleeping giant; a settled island keeps its landing and the site rules.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class WaysTests
{
    static float Cone(Vector2 p) => 60f - p.magnitude * 0.45f;

    [Test]
    public void AWayUpASteepHillWindsAndKeepsItsGrade()
    {
        var from = new Vector2(120f, 0f);
        var way = WayFinder.Find(Cone, from, Vector2.zero, WayKind.Ramp);
        Assert.IsNotNull(way);
        Assert.Greater(way.Length, (from - Vector2.zero).magnitude * 1.5f, "a ramp up a 1 in 2 hill switches back");
        Assert.Less(way.steps, way.points.Count * 0.35f, "most of it is ramp, not steps");
        int over = 0;
        for (int k = 1; k < way.points.Count; k++)
        {
            var a = way.points[k - 1];
            var b = way.points[k];
            float run = new Vector2(b.x - a.x, b.z - a.z).magnitude;
            if (Mathf.Abs(b.y - a.y) > run * way.grade + 1e-3f) over++;
        }
        Assert.LessOrEqual(over, way.steps + 2);
    }

    [Test]
    public void AWayIsTheSameEveryTime()
    {
        var a = WayFinder.Find(Cone, new Vector2(100f, 30f), new Vector2(-20f, 5f), WayKind.Path);
        var b = WayFinder.Find(Cone, new Vector2(100f, 30f), new Vector2(-20f, 5f), WayKind.Path);
        Assert.AreEqual(a.points.Count, b.points.Count);
        for (int k = 0; k < a.points.Count; k++) Assert.AreEqual(a.points[k], b.points[k]);
    }

    [Test]
    public void AWayNeverFillsTheSeaNorCutsTooDeep()
    {
        var way = WayFinder.Find(Cone, new Vector2(120f, 0f), Vector2.zero, WayKind.MainStreet);
        Assert.AreEqual(-2f, way.Apply(new Vector2(120f, 0f), -2f));
        foreach (var p in way.points)
        {
            var at = new Vector2(p.x, p.z);
            float ground = Cone(at);
            Assert.GreaterOrEqual(p.y, ground - WayFinder.MostCut - 1e-3f);
            Assert.LessOrEqual(p.y, ground + WayFinder.MostFill + 1e-3f);
            Assert.AreEqual(p.y, way.Apply(at, ground), 1e-3f, "on the way the ground is the way's level");
        }
    }

    [Test]
    public void FarmlandIsPlotsOfManyCropsWithHedges()
    {
        var patch = new FieldPatch { at = Vector2.zero, radius = 200f, hole = 50f, turn = 0.4f, seed = 77 };
        var crops = new HashSet<int>();
        int hedges = 0, plots = 0;
        for (int x = -150; x <= 150; x += 3)
            for (int y = -150; y <= 150; y += 3)
                if (patch.Plot(new Vector2(x, y), out int crop, out bool hedge))
                {
                    plots++;
                    crops.Add(crop % Biomes.Crops.Length);
                    if (hedge) hedges++;
                }
        Assert.Greater(plots, 1000);
        Assert.GreaterOrEqual(crops.Count, 4);
        Assert.That(hedges / (float)plots, Is.InRange(0.03f, 0.25f));
        Assert.IsFalse(patch.Holds(new Vector2(10f, 10f)), "no fields in the town's clearing");
    }

    [Test]
    public void IslandsComeInEverySize()
    {
        var seen = new HashSet<IslandScale>();
        float least = float.MaxValue, most = 0f;
        for (int j = -6; j <= 6; j++)
            for (int i = -10; i <= 10; i++)
            {
                var r = IslandRecipe.Roll(1, i, j);
                seen.Add(r.scale);
                least = Mathf.Min(least, r.radius);
                most = Mathf.Max(most, r.radius);
            }
        Assert.AreEqual(5, seen.Count);
        Assert.Less(least, 60f);
        Assert.Greater(most, 560f);
        foreach (var scale in new[] { IslandScale.Islet, IslandScale.Huge })
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find("palms"), 31, scale), out _);
            Assert.AreEqual(scale, shape.recipe.scale);
            Assert.Greater(IslandCheck.Landings(shape).Count, 0);
        }
    }

    [Test]
    public void OneGreatCityStandsOnASleepingGiant()
    {
        var w = WorldSites.Make(1, (i, j) => IslandPlan.For(1, i, j) != null);
        Assert.IsTrue(w.cities.Exists(c => IslandRecipe.Roll(1, c.x, c.y).biome.id == WorldSites.GiantBiome));
    }

    [Test]
    public void ASettledIslandKeepsItsLandingAndItsRules()
    {
        var w = WorldSites.Make(1, (i, j) => IslandPlan.For(1, i, j) != null);
        int settled = 0;
        foreach (var c in w.cities)
        {
            var shape = IslandMaker.For(1, c.x, c.y);
            var plan = IslandMaker.Settle(shape, SiteGrant.City);
            Assert.IsEmpty(SiteRules.Faults(plan), shape.recipe.Line());
            Assert.Greater(IslandCheck.Landings(shape).Count, 0, shape.recipe.Line());
            Assert.Greater(plan.city.streets.Count, 2, "a city has its streets: " + shape.recipe.Line());
            settled++;
        }
        for (int j = -2; j <= 2; j++)
            for (int i = -3; i <= 3; i++)
            {
                if ((i == 0 && j == 0) || IslandPlan.For(1, i, j) == null) continue;
                var shape = IslandMaker.For(1, i, j);
                var plan = IslandMaker.Settle(shape, w.GrantOf(i, j));
                Assert.IsEmpty(SiteRules.Faults(plan), shape.recipe.Line());
                Assert.Greater(IslandCheck.Landings(shape).Count, 0, shape.recipe.Line());
                settled++;
            }
        Assert.Greater(settled, 15);
    }

    [Test]
    public void APastoralIslandIsFarmed()
    {
        var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find("downs"), 12, IslandScale.Large), out _);
        IslandMaker.Settle(shape, SiteGrant.Own);
        Assert.Greater(shape.fields.Count, 1);
        var draft = new IslandDraft(shape, 121);
        Assert.Greater(draft.Count(IslandGround.Field) * draft.CellArea, 20000f, "at least two hectares of fields");
    }
}
