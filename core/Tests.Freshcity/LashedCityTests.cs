// The city that is lashed to its ground and never cuts it (#1794): the ground is given back to the island as it lies, with no wall and no bed in it; the ropes go down both flanks from one walk along the back; the market is round the well and the great house on the brow; and a house stands on posts over the highest of the ground under it, near enough its street for a ladder. The body it all lies on: land where it is over the water, wherever it is turned.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LashedCityTests
{
    static readonly System.Lazy<FreshCity> made = new(() =>
    {
        var r = CityRecipes.Kept("giant");
        return new FreshCity(FreshIsland.Shape(r.land, r.seed), GroundLayers.WeatherFrom(r.seed), r.seed, r);
    });

    static FreshCity City => made.Value;

    static IslandRecipe Body => City.land.shape.recipe;

    [Test]
    public void TheGroundIsGivenBackAsItLies()
    {
        for (int c = 0; c < City.level.ground.v.Length; c += 97)
        {
            var p = City.level.ground.At(c);
            float under = Vector2.Dot(p - City.Plan.quay, City.Plan.seaward) > 0f ? City.land.worn[p] : City.life.Ground(p);
            Assert.That(under, Is.EqualTo(City.land.worn[p]).Within(1e-3f), $"at {p}");
        }
        var on = new IslandShape(Body);
        City.life.Give(on);
        Assert.That(City.level.runs, Is.Empty);
        Assert.That(on.beds.Count, Is.Zero);
        Assert.That(City.Plan.lashed);
    }

    [Test]
    public void EveryRowLeavesTheWalkAlongTheBackAndGoesDownAFlank()
    {
        var back = City.districts.body.back;
        var rows = City.level.ways.Where(w => w.terrace).ToList();
        Assert.That(rows.Count, Is.GreaterThan(10));
        foreach (var w in rows)
        {
            Vector2 from = w.Flat(0), way = (w.Flat(w.line.Count - 1) - from).normalized;
            int k = Enumerable.Range(1, back.Count - 2).OrderBy(i => (back[i] - from).sqrMagnitude).First();
            Assert.That(Mathf.Abs(Vector2.Dot(way, (back[k + 1] - back[k - 1]).normalized)), Is.LessThan(0.35f), w.name);
            Assert.That(w.line[^1].y, Is.LessThan(w.line[0].y + 1.5f), $"{w.name} goes up the flank");
        }
    }

    [Test]
    public void TheMarketIsRoundTheWellAndTheGreatHouseOnTheBrow()
    {
        var well = SleepingBody.OnTheIsland(Body, SleepingBody.Blowhole);
        Assert.That((City.Plan.market - well).magnitude, Is.LessThan(1f));
        Assert.That(City.plots.all.Exists(p => p.type == City.land.recipe.market.middle && (p.at - well).magnitude < 1f));
        Assert.That((City.Plan.great.at - SleepingBody.OnTheIsland(Body, SleepingBody.Brow)).magnitude, Is.LessThan(40f));
        Assert.That(City.plots.all.Where(p => p.Home).All(p => p.y < City.Plan.great.floor));
    }

    [Test]
    public void AHouseStandsOverAllTheGroundUnderItAndALadderReachesIt()
    {
        foreach (var p in City.plots.all.Where(p => p.on != null))
        {
            var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
            foreach (float x in new[] { -1f, 0f, 1f })
                foreach (float z in new[] { -1f, 0f, 1f }) Assert.That(City.land.worn[box.At(x, z)], Is.LessThan(p.y), $"the ground comes through a {p.type} at {p.at}");
            p.on.Nearest(p.at + p.front * (p.deep * 0.5f), out float street);
            Assert.That(Mathf.Abs(p.y - street), Is.LessThan(LashedGround.Ladder), $"a {p.type} at {p.at}");
        }
    }

    [Test]
    public void TheBodyIsLandWhereItIsOverTheWaterWhereverItIsTurned()
    {
        for (int seed = 0; seed < 6; seed++)
        {
            var r = FreshIsland.Shape(CityRecipes.Kept("giant").land, seed).recipe;
            for (float y = -600f; y <= 600f; y += 23f)
                for (float x = -600f; x <= 600f; x += 23f)
                {
                    var p = new Vector2(x, y);
                    float h = SleepingBody.Height(r, p), inland = SleepingBody.Inland(r, p);
                    if (Mathf.Abs(inland) > 8f) Assert.That(h > 0f, Is.EqualTo(inland > 0f), $"{h} m high and {inland} m inland at {p}, seed {seed}");
                    Assert.That((SleepingBody.OnTheIsland(r, SleepingBody.OnTheBody(r, p)) - p).magnitude, Is.LessThan(0.01f));
                }
        }
    }

    [Test]
    public void TheSandEndsWhereTheBeachDoesOnASteepFlank()
    {
        const float Grid = 4f;
        var ground = new MadeGround(City.land.shape, Body.radius * 1.2f, Grid);
        int points = (int)(Body.radius * 2.2f / Grid), met = 0;
        float highest = 0f;
        for (int j = 0; j < points; j++)
            for (int i = 0; i < points; i++)
            {
                var p = new Vector2(i, j) * Grid - Vector2.one * (points / 2 * Grid);
                foreach (var way in new[] { Vector2.right, Vector2.up, Vector2.one })
                {
                    var (dry, wet) = (Edge(ground, p), Edge(ground, p + way * Grid));
                    if (dry.sand > wet.sand) (dry, wet) = (wet, dry);
                    if (dry.sand >= 0f || wet.sand <= 0f || wet.high > 0f) continue;
                    met++;
                    highest = Mathf.Max(highest, Mathf.Lerp(wet.high, dry.high, wet.sand / (wet.sand - dry.sand)));
                }
            }
        Assert.That(met, Is.GreaterThan(200), "places where the sand ends over the sea");
        Assert.That(highest, Is.LessThan(IslandShape.BeachBelow), "the sand's highest tooth, in metres");
    }

    static (float sand, float high) Edge(MadeGround ground, Vector2 p)
    {
        MadeLooks.Drawn(ground, p, out _, out var over);
        return (over.w - MadeLooks.SandShown, ground.Shape(p, out _, out _, out _));
    }

    [Test]
    public void OnlyThisCityIsLashedAndItsShipsLieAtAFloatingYard()
    {
        Assert.That(LashedGround.Of(CityRecipes.Kept("chalk")), Is.False);
        Assert.That(City.Plan.shipyard, Is.Not.Null);
        Assert.That(City.Plan.shipyard.type.floating);
        Assert.That(City.land.bed[City.Plan.shipyard.at], Is.LessThan(-CityPlans.FlagshipDepth));
    }
}
