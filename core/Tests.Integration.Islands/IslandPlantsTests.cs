// An ordinary island planted (#202, -island-plants), on the island maker's own islands raised by the game's raising steps: the same island every time and however many cores lay it; nothing on a way, a landing, a site or a bare cliff; nothing told to an island with the switch off or to a great city's; its kind's own plants really there; and what its plants cost to draw from along its trail never over what home's do today. Three kinds in the plain set, all ten long.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the island plants' switch and puts its own islands' world in place, which every island fixture reads")]
public class IslandPlantsTests
{
    static readonly (string biome, int seed, int key, IslandPlant own)[] quick =
    {
        ("downs", 1, 536936480, IslandPlant.Vane), ("pines", 1, 537067584, IslandPlant.Lampbell), ("jungle", 1, 536936432, IslandPlant.CloudHarp),
    };

    static readonly (string biome, int seed, int key, IslandPlant own)[] rest =
    {
        ("thorn", 4, 537067536, IslandPlant.JarTree), ("birdmount", 5, 537067536, IslandPlant.Cradle), ("palms", 3, 537067504, IslandPlant.Raincup), ("mangrove", 2, 536936432, IslandPlant.TideLily),
        ("organ", 4, 537591808, IslandPlant.ColumnStumps), ("cone", 5, 536543296, IslandPlant.FireLily), ("moor", 5, 536936544, IslandPlant.Heather),
    };

    const float HomeNear = 58000f, HomeMiddle = 1540000f, HomeFar = 2230000f;

    IslandWorld before;
    bool was;

    [SetUp]
    public void Mine()
    {
        was = IslandPlantsSwitch.On;
        before = IslandWorld.Use(new IslandWorld());
    }

    [TearDown]
    public void PutBack()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        IslandPlantsSwitch.On = was;
    }

    static RaisedIsland Raised(int seed, int key, bool on)
    {
        IslandPlantsSwitch.On = on;
        MadeIslands.Stop();
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var island = new RaisedIsland(into[0], seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    static List<PlantedPiece> PiecesOf(RaisedIsland island) => island.Of<IslandPlantsStep.Made>().planting.pieces;

    static bool Mark(IslandPlant k) => k is IslandPlant.Cairn or IslandPlant.StepLog or IslandPlant.LaidBranch;

    static void Same(int seed, int key)
    {
        var a = PiecesOf(Raised(seed, key, true));
        var b = PiecesOf(GridRows.Serially(() => Raised(seed, key, true)));
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreEqual(a[i].kind, b[i].kind);
            Assert.AreEqual(a[i].shape, b[i].shape);
            Assert.IsTrue(a[i].at.Equals(b[i].at) && a[i].size.Equals(b[i].size) && a[i].high.Equals(b[i].high) && a[i].turn.Equals(b[i].turn) && a[i].up.Equals(b[i].up), $"piece {i}, a {a[i].kind}");
        }
    }

    static void Clear(string biome, int seed, int key, IslandPlant own)
    {
        var island = Raised(seed, key, true);
        var planted = island.plan.planted;
        Assert.AreEqual(biome, planted.biome);
        var pieces = PiecesOf(island);
        Assert.Greater(pieces.Count(p => p.kind == own), 5, $"{biome}: its own {own}");
        Assert.Greater(pieces.Select(p => p.kind).Distinct().Count(), 6, biome);
        foreach (var p in pieces)
        {
            if (Mark(p.kind)) continue;
            string said = $"{biome}: a {p.kind} at {p.at}";
            Assert.Greater(planted.FromAWay(p.Local), 0f, said + " on a way");
            if (p.stem > 0f) Assert.Greater(planted.FromARound(p.Local), 0f, said + " on a landing or a site");
            var look = island.plan.made.GroundAt(p.Local);
            Assert.AreNotEqual(MadeLook.Road, look, said);
            if (biome != "mangrove") Assert.IsFalse(MadeLooks.Water(look) || MadeLooks.Water(island.plan.made.UnderAt(p.Local, out _)), said + " in water");
            if (look == MadeLook.Cliff) Assert.Less(Slope(island, p.Local), IslandPlanting.GreenBank + 0.01f, said + " on a bare cliff");
        }
    }

    static float Slope(RaisedIsland island, Vector2 p)
    {
        float H(Vector2 q) => BeachPlants.GroundAt(island.heights, island.n, island.step, island.plan.half, q);
        return new Vector2(H(p + new Vector2(1.5f, 0f)) - H(p - new Vector2(1.5f, 0f)), H(p + new Vector2(0f, 1.5f)) - H(p - new Vector2(0f, 1.5f))).magnitude / 3f;
    }

    static void Costs(string biome, int seed, int key)
    {
        var island = Raised(seed, key, true);
        var pieces = PiecesOf(island);
        var tris = new Dictionary<int, int[]>();
        foreach (int slot in pieces.Select(p => IslandPlantStand.Slot(p.kind, p.shape)).Distinct()) tris[slot] = IslandPlantStand.ShapesOf(slot).Select(s => s.tris.Count / 3).ToArray();
        float half = Mathf.Atan(Mathf.Tan(30f * Mathf.Deg2Rad) * 16f / 9f);
        const int ways = 12;
        foreach (var run in island.plan.planted.trodden)
            for (int k = 0; k < run.Count; k += 6)
            {
                var sums = new float[ways, 3];
                foreach (var p in pieces)
                {
                    var off = p.Local - run[k];
                    float away = off.magnitude;
                    var to = IslandPlantShapes.LevelsOf(p.kind);
                    int level = away < to.whole ? 0 : away < to.low ? 1 : away < to.far ? 2 : -1;
                    if (level < 0) continue;
                    float turn = Mathf.Atan2(off.x, off.y);
                    for (int w = 0; w < ways; w++)
                    {
                        float d = Mathf.Abs(Mathf.Repeat(turn - w * 2f * Mathf.PI / ways + Mathf.PI, 2f * Mathf.PI) - Mathf.PI);
                        if (d < half || away < 4f) sums[w, away < 30f ? 0 : away < 300f ? 1 : 2] += tris[IslandPlantStand.Slot(p.kind, p.shape)][level];
                    }
                }
                for (int w = 0; w < ways; w++)
                {
                    Assert.LessOrEqual(sums[w, 0], HomeNear, $"{biome} near, {run[k]}");
                    Assert.LessOrEqual(sums[w, 1], HomeMiddle, $"{biome} middle, {run[k]}");
                    Assert.LessOrEqual(sums[w, 2], HomeFar, $"{biome} far, {run[k]}");
                }
            }
    }

    [Test]
    public void TheSameIslandHoweverManyCoresLayIt() => Same(quick[0].seed, quick[0].key);

    [Test]
    public void NothingStandsOnAWayALandingASiteOrACliff()
    {
        foreach (var (biome, seed, key, own) in quick) Clear(biome, seed, key, own);
    }

    [Test]
    public void ItsPlantsCostNoMoreToDrawThanHomes()
    {
        foreach (var (biome, seed, key, _) in quick) Costs(biome, seed, key);
    }

    [Test, Category("Long")]
    public void TheOtherKindsToo()
    {
        foreach (var (biome, seed, key, own) in rest)
        {
            Same(seed, key);
            Clear(biome, seed, key, own);
            Costs(biome, seed, key);
        }
    }

    [Test]
    public void WithTheSwitchOffAnIslandIsToldNothing()
    {
        var island = Raised(quick[0].seed, quick[0].key, false);
        Assert.IsNull(island.plan.planted);
        Assert.IsNull(island.Of<IslandPlantsStep.Made>().planting);
        Assert.IsNull(island.Of<IslandPlantsStep.Made>().wood);
        var ground = (MadeGround)island.plan.made;
        Assert.IsNull(ground.covers);
        Assert.IsNull(ground.trodden);
    }

    [Test]
    public void AGreatCitysIslandIsLeftAsItWas()
    {
        IslandPlantsSwitch.On = true;
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        var sites = WorldSites.Make(1, placed);
        var city = placed.First(p => sites.cityKeys.Contains(p.key));
        var source = MadeIslands.Use();
        source.Only = city.key;
        var into = new List<IslandPlan>();
        source.In(1, city.i, city.j, into);
        Assert.IsNull(into[0].planted);
    }
}
