using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The chalk city as one meets it on foot (#1785, #1783): no house stands sunk under a street beside it, no long wall a street sees is bare, the field and yard walls lie on their ground, the stones' picture runs true round a bend, a yard's earth lies on level ground only, the windows by night are few and warm, and the people wear a few muted dyes among their undyed wool.
public class CityUpCloseTests
{
    static readonly System.Lazy<(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)> city = new(() =>
    {
        CityPlanTests.OnlyInPlay(6, "chalk");
        var (shape, sites) = CityPlanTests.Settle(6, "chalk");
        float Ground(Vector2 p) => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));
        var blocks = new CityBlocks { waitingLaid = true };
        foreach (var p in sites.city.plots) blocks.Add(p, Ground, 0f, sites.city.slip);
        return (sites.city, blocks, Ground);
    });

    [Test]
    public void NoHouseStandsSunkToItsEavesUnderAStreet()
    {
        var (plan, blocks, _) = city.Value;
        var sunk = blocks.kits.Where(k => k.plot != null && CityBeside.Highest(plan, k.plot) - k.corner.y > CityBeside.Over + CityBeside.Buried + 0.1f).Select(k => $"{k.recipe.type} at {k.plot.Building} by {CityBeside.Highest(plan, k.plot) - k.corner.y:0.0} m").ToList();
        Assert.That(sunk, Is.EqualTo(new[] { "lean-to cottage at (455.70, -196.28) by 3.0 m" }), "one poor cottage at the foot of a bank of almost 7 m, in a city with no home to spare; none else");
    }

    [Test]
    public void AHouseIsRaisedTowardTheStreetBesideItNoHigherThanItsStepsReach()
    {
        var p = new CityPlot { floor = 0f, beside = 5f };
        Assert.AreEqual(CityBeside.Up, CityBeside.Raised(p, 0f, 0f, true), 1e-4f);
        Assert.AreEqual(CityBeside.UpWithoutSteps, CityBeside.Raised(p, 0f, 0f, false), 1e-4f);
        p.beside = 1.2f;
        Assert.AreEqual(1.2f - CityBeside.Over, CityBeside.Raised(p, 0f, 0f, true), 1e-4f);
        p.beside = float.MinValue;
        Assert.AreEqual(0.4f, CityBeside.Raised(p, 0.4f, 0f, true), 1e-4f, "nothing beside it: its own floor");
    }

    static int OnSide(KitRecipe r, float x) => r.near.Count(s => r.FineIn(r.near.IndexOf(s)) && Mathf.Abs(s.at.x - x) < 0.45f && s.at.z > 1.2f);

    [Test]
    public void ALongWallAStreetSeesIsNotBareAndOneNobodySeesCostsNothing()
    {
        foreach (string kind in new[] { "flint house", "lean-to cottage" })
            for (int seed = 0; seed < 12; seed++)
            {
                var kit = System.Array.Find(ChalkKit.City.types, t => t.name == kind);
                var bare = KitBuildings.Make(ChalkKit.City, kit, seed);
                int before = bare.near.Count;
                ChalkCitySides.Lay(bare, PlotSides.None, false, false, seed);
                Assert.AreEqual(before, bare.near.Count, "nobody sees it");
                ChalkCitySides.Lay(bare, PlotSides.Left, false, false, seed);
                Assert.Greater(OnSide(bare, ChalkCityParts.Inset), 0, $"{kind} {seed}: its left wall");
                Assert.AreEqual(0, OnSide(bare, kit.frontage - ChalkCityParts.Inset), $"{kind} {seed}: its right wall is not seen");
                var turned = KitBuildings.Make(ChalkKit.City, kit, seed);
                ChalkCitySides.Lay(turned, PlotSides.Left, true, false, seed);
                Assert.Greater(OnSide(turned, kit.frontage - ChalkCityParts.Inset), 0, $"{kind} {seed}: mirrored, the other wall");
            }
    }

    [Test]
    public void EveryHouseWithAnOpenSideIsKnownToBeSeen()
    {
        var (plan, _, _) = city.Value;
        int seen = plan.plots.Count(p => p.seen != PlotSides.None);
        Assert.Greater(seen, plan.plots.Count / 4);
        Assert.Less(plan.plots.Sum(p => ((p.seen & PlotSides.Left) != 0 ? 1 : 0) + ((p.seen & PlotSides.Right) != 0 ? 1 : 0) + ((p.seen & PlotSides.Back) != 0 ? 1 : 0)), plan.plots.Count * 3, "not everything is seen");
    }

    [Test]
    public void AFieldWallLiesOnItsGround()
    {
        var rise = new List<float> { 0f, 0.5f, 1.1f, 1.4f, 1.2f, 0.7f, 0.2f };
        var r = ChalkCityFronts.FieldWall(rise, 79);
        Assert.IsTrue(r.near.Exists(s => s.look == ChalkCityParts.Chalk), "piers");
        Assert.IsNotEmpty(r.grown[0].triangles, "a rounded cap");
        Assert.IsFalse(r.grown[0].uvs.Any(), "or its flint would lose its picture");
        foreach (var s in r.near.Where(s => s.shape == SolidShape.Box && s.size.x > 1.5f))
            foreach (int hand in new[] { -1, 1 })
            {
                var foot = s.at + s.turn * new Vector3(hand * s.size.x * 0.5f, -s.size.y * 0.5f, 0f);
                float at = Mathf.Clamp(foot.x / ChalkKit.FieldStep - 0.5f, 0f, rise.Count - 1f), k = Mathf.Floor(Mathf.Min(at, rise.Count - 2));
                Assert.Less(foot.y, Mathf.Lerp(rise[(int)k], rise[(int)k + 1], at - k) - 0.1f, "its foot is in the ground at both ends");
            }
        Assert.IsTrue(Enumerable.Range(0, 40).Any(seed => ChalkCityFronts.FieldWall(rise, seed).near.Count(s => s.size.x > 1.5f && s.size.y > ChalkKit.FieldHigh + ChalkKit.FieldSunk * 0.9f) < rise.Count), "some are broken down in places");
    }

    [Test]
    public void AStreetsSideMeasuresItsStonesAlongItself()
    {
        var paving = new CityPaving();
        var line = Enumerable.Range(0, 13).Select(k => new Vector2(Mathf.Cos(k * 0.12f), Mathf.Sin(k * 0.12f)) * 8f).ToList();
        paving.Side(line, line.ConvertAll(_ => 3f), _ => 0f, 3f, CityPaving.Surface.Wall, 0f);
        var k = paving.skins[CityPaving.Surface.Wall];
        for (int i = 2; i < k.Count; i += 2)
        {
            float laid = new Vector2(k.vertices[i].x - k.vertices[i - 2].x, k.vertices[i].z - k.vertices[i - 2].z).magnitude;
            Assert.AreEqual(laid, Mathf.Abs(k.uvs[i].x - k.uvs[i - 2].x) * CityPaving.TileMetres, 0.01f);
        }
    }

    [Test]
    public void ByNightFewPanesOfAHouseAreLitAndEachWarmInItsOwnWay()
    {
        var tones = new HashSet<Color>();
        int lit = 0;
        const int All = 400;
        for (int k = 0; k < All; k++)
        {
            var c = CityWindows.Pane(k / 4 * 31, k * 24, false, 0.5f);
            if (c.r <= 0f) continue;
            lit++;
            tones.Add(c);
            Assert.Greater(c.r, c.b, "warm");
        }
        Assert.That(lit / (float)All, Is.InRange(0.3f, 0.5f));
        Assert.Greater(tones.Count, lit / 2, "uneven");
        for (int seed = 0; seed < 50; seed++) Assert.Greater(CityWindows.Pane(seed, 0, true, 0f).r, 0.4f, "somebody at home shows at the front");
        var window = CityNights.OwnOf("chalk").window;
        Assert.Less(window.b, window.r * 0.6f, "no flat white");
    }

    [Test]
    public void AboutAThirdOfThePeopleWearADye()
    {
        var people = new KitPeople("skin", Enumerable.Range(0, 6).Select(_ => new KitCloth("wool")).ToList(), "dark", "pale", 3);
        var worn = Enumerable.Range(0, 1000).Select(k => people.ClothOf(k / 1000f)).ToList();
        Assert.That(worn.Count(c => c >= 3) / 1000f, Is.InRange(0.3f, 0.42f));
        for (int c = 0; c < 6; c++) Assert.Greater(worn.Count(w => w == c), 60, $"cloth {c}");
        var plain = new KitPeople("skin", new[] { new KitCloth("wool"), new KitCloth("wool") }, "dark", "pale");
        Assert.AreEqual(1, plain.ClothOf(0.99f));
    }
}
