// An ordinary island planted (#202, -island-plants), on the island maker's own islands raised by the game's raising steps: the same island every time and however many cores lay it; nothing on a way, a landing, a site or a bare cliff; nothing told to an island with the switch off or to a great city's; its kind's own plants really there; and what its plants cost to draw from along its trail never over what home's do today. what holds on the steep banks only there and no steeper than it can hold; the beaches strewn thicker to the weather than in the lee; the hearth in the lee with room round it; and what each strange kind's rule says of where its own thing stands. Three kinds in the plain set with two strange ones, all twenty-two long.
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
        ("salt", 5, 536412048, IslandPlant.CrustedThorn), ("geode", 5, 536281168, IslandPlant.GeodeEgg),
    };

    static readonly (string biome, int seed, int key, IslandPlant own)[] rest =
    {
        ("thorn", 4, 537067536, IslandPlant.JarTree), ("birdmount", 5, 537067536, IslandPlant.Cradle), ("palms", 3, 537067504, IslandPlant.Raincup), ("mangrove", 2, 536936432, IslandPlant.TideLily),
        ("organ", 4, 537591808, IslandPlant.ColumnStumps), ("cone", 5, 536543296, IslandPlant.FireLily), ("moor", 5, 536936544, IslandPlant.Heather),
    };

    static readonly (string biome, int seed, int key, IslandPlant own)[] strange =
    {
        ("glass", 3, 535756720, IslandPlant.LightningTree), ("ashgarden", 5, 536543184, IslandPlant.SulphurVent), ("giant", 2, 535756720, IslandPlant.BreathingHole), ("whalefall", 4, 536674384, IslandPlant.WhaleRibs), ("fungus", 2, 537591744, IslandPlant.GiantCap),
        ("rust", 3, 536018944, IslandPlant.IronBeard), ("dryreef", 3, 536018912, IslandPlant.SeaFan), ("glowmoss", 2, 537329760, IslandPlant.LanternTree), ("bamboo", 1, 537591776, IslandPlant.BambooStand), ("ice", 5, 536281184, IslandPlant.FrostFern),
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

    static List<PlantedPiece> PiecesOf(RaisedIsland island) => IslandPlantsStep.Whole(island);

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
            if (look == MadeLook.Cliff) Assert.Less(Slope(island, p.Local), (PlantBanks.Is(p.kind) ? PlantBanks.Holds : IslandPlanting.GreenBank) + 0.01f, said + " on a bare cliff");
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
    public void WithLeavesCutNothingThatStandsMovesAndTheFarShapeHasTheWoodsCrowns()
    {
        var (_, seed, key, _) = quick[1];
        var plain = Raised(seed, key, true);
        Assert.IsEmpty(PlantedCrowns.Of(plain.plan));
        CutLeaves.On = true;
        try
        {
            var cut = Raised(seed, key, true);
            List<PlantedPiece> a = PiecesOf(plain), b = PiecesOf(cut);
            Assert.AreEqual(a.Count, b.Count);
            for (int i = 0; i < a.Count; i++) Assert.IsTrue(a[i].kind == b[i].kind && a[i].shape == b[i].shape && a[i].at.Equals(b[i].at) && a[i].size.Equals(b[i].size) && a[i].stem.Equals(b[i].stem));
            var laid = cut.Of<IslandPlantsStep.Made>().laid;
            Assert.AreEqual(LeafSheet.Fells, laid.sheet);
            int heather = IslandPlantStand.Slot(IslandPlant.Heather, 0);
            float was = 0f, now = 0f;
            foreach (var patch in laid.patches)
                if (patch.kinds.TryGetValue(heather, out var list)) (was, now) = (was + list.Count, now + IslandPlantStand.Leafed(heather, LeafSheet.Fells, list).Count);
            Assert.AreEqual(IslandPlantShapes.StandsFor(IslandPlant.Heather, LeafSheet.Fells).keeps, now / was, 0.05f);
            var crowns = PlantedCrowns.Of(cut.plan);
            int trees = b.Count(p => p.kind is IslandPlant.RedPine or IslandPlant.Birch);
            Assert.AreEqual(trees, crowns.Count, 0.1f * trees);
        }
        finally
        {
            CutLeaves.On = false;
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

    static void Long((string biome, int seed, int key, IslandPlant own)[] kinds, int from)
    {
        for (int k = from; k < kinds.Length; k += 2)
        {
            var (biome, seed, key, own) = kinds[k];
            Same(seed, key);
            Clear(biome, seed, key, own);
            Costs(biome, seed, key);
        }
    }

    [Test, Category("Long")]
    public void TheStrangeKindsToo() => Long(strange, 0);

    [Test, Category("Long")]
    public void AndTheOtherStrangeKinds() => Long(strange, 1);

    static PlantPlace At(RaisedIsland island, PlantedPiece p) => island.Of<IslandPlantsStep.Made>().planting.At(p.Local);

    [Test]
    public void TheHearthLiesInTheLeeWithRoomRoundIt()
    {
        var island = Raised(quick[4].seed, quick[4].key, true);
        var pieces = PiecesOf(island);
        var hearth = pieces.Single(p => p.kind == IslandPlant.Hearth);
        Assert.Less(At(island, hearth).exposed, 0.3f);
        var wall = pieces.Single(p => p.kind == IslandPlant.WindWall);
        float back = (wall.turn + 180f) * Mathf.Deg2Rad;
        Assert.Greater(Vector2.Dot(new Vector2(Mathf.Sin(back), Mathf.Cos(back)), island.plan.planted.weatherFrom), 0.99f, "the wall's curve stands to the weather");
        foreach (var p in pieces)
            if (p.kind is not (IslandPlant.Hearth or IslandPlant.WindWall or IslandPlant.Seat)) Assert.Greater((p.Local - hearth.Local).magnitude, IslandRests.HearthRoom - 0.01f, $"a {p.kind} in the camp");
        Assert.AreEqual(2, pieces.Count(p => p.kind == IslandPlant.Seat), "one by the hearth, one at the view");
        var crown = pieces.Single(p => p.kind == IslandPlant.EggSeat);
        Assert.Less((crown.Local - island.plan.planted.view.Value).magnitude, 14f);
    }

    [Test]
    public void ABeachLiesThickerToTheWeather()
    {
        var island = Raised(quick[3].seed, quick[3].key, true);
        var planting = island.Of<IslandPlantsStep.Made>().planting;
        float toIt = 0f, inLee = 0f, toItLies = 0f, inLeeLies = 0f;
        float half = island.plan.half;
        for (float y = -half; y < half; y += 6f)
            for (float x = -half; x < half; x += 6f)
            {
                var at = planting.At(new Vector2(x, y));
                if (!at.Beach) continue;
                if (at.weather > 0.6f) toIt++;
                if (at.weather < 0.2f) inLee++;
            }
        foreach (var p in PiecesOf(island))
        {
            if (p.kind is not (IslandPlant.Strewn or IslandPlant.StrewnMore or IslandPlant.StormLeft)) continue;
            float weather = planting.At(p.Local).weather;
            if (weather > 0.6f) toItLies++;
            if (weather < 0.2f) inLeeLies++;
        }
        Assert.Greater(toIt, 20f);
        Assert.Greater(inLee, 20f);
        Assert.Greater(toItLies / toIt, 1.7f * inLeeLies / inLee);
    }

    [Test]
    public void TheCrystalsDeepenTowardTheHeart()
    {
        var pieces = PiecesOf(Raised(quick[4].seed, quick[4].key, true)).Where(p => p.kind == IslandPlant.Amethyst).ToList();
        float Off(int depth) => pieces.Where(p => p.shape / 2 == depth).Average(p => p.Local.magnitude);
        Assert.Less(Off(2), Off(1));
        Assert.Less(Off(1), Off(0));
    }

    [Test, Category("Long")]
    public void EachStrangeThingKeepsItsRule()
    {
        RaisedIsland On(string biome) => Raised(strange.First(s => s.biome == biome).seed, strange.First(s => s.biome == biome).key, true);
        void All(RaisedIsland island, IslandPlant kind, Func<PlantedPiece, bool> holds, string rule)
        {
            var own = PiecesOf(island).Where(p => p.kind == kind).ToList();
            Assert.Greater(own.Count, 5, rule);
            Assert.AreEqual(own.Count, own.Count(holds), rule);
        }
        var glass = On("glass");
        All(glass, IslandPlant.LightningTree, p => p.shape == 2 || At(glass, p).hollow < 0f || At(glass, p).high > 0.35f, "no lightning tree in a hollow");
        All(glass, IslandPlant.GlassPipes, p => At(glass, p).hollow > -0.05f, "no pipes on a rise");
        var ash = On("ashgarden");
        float Warm(PlantedPiece p) => At(ash, p).Drift(PlantFields.HeatSalt, PlantFields.HeatWide);
        All(ash, IslandPlant.SulphurVent, p => Warm(p) > 0.66f, "a vent only where it is hottest");
        All(ash, IslandPlant.RingFlower, p => p.shape != 4 || Warm(p) < 0.44f, "violet only where it is cold");
        All(ash, IslandPlant.RingFlower, p => p.shape != 0 || Warm(p) > 0.58f, "red only where it is hot");
        var giant = On("giant");
        var holes = PiecesOf(giant).Where(p => p.kind == IslandPlant.BreathingHole).ToList();
        All(giant, IslandPlant.GiantHair, p => holes.All(h => (h.Local - p.Local).magnitude > 2.4f), "no hair round a breath");
        var bamboo = On("bamboo");
        All(bamboo, IslandPlant.BambooStand, p => p.shape < 2 || At(bamboo, p).exposed > 0.3f || At(bamboo, p).weather > 0.45f, "the silver culms only to the weather");
        var fungus = On("fungus");
        var whole = PiecesOf(fungus).Where(p => p.kind == IslandPlant.SmallCaps && p.shape > 1).Select(p => p.Local).ToList();
        Assert.Greater(whole.Count, 5);
        All(fungus, IslandPlant.SmallCaps, p => p.shape > 1 || At(fungus, p).Drift(9, 20f) > 0.5f, "bitten caps and whole ones in no patch together");
        var glow = On("glowmoss");
        All(glow, IslandPlant.GlowMoss, p => At(glow, p).way < 2.7f, "the moss glows only by the way");
        var rust = On("rust");
        All(rust, IslandPlant.IronBeard, p =>
        {
            var to = rust.plan.planted.view.Value - p.Local;
            return Mathf.Abs(Mathf.Repeat(p.turn - Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg + 180f, 360f) - 180f) < 9f;
        }, "every beard leans to the stone");
    }

    sealed class ListensWhileItGrows : IWildWood
    {
        public System.Action listens;
        public int before, after;

        public void Clear(PlantedIsland planted) { }

        public bool Bare(Vector2 at) => false;

        public void Grown(List<PlantedPiece> pieces, System.Func<Vector2, float> height)
        {
            before = pieces.Count;
            listens();
            pieces.RemoveAll(p => p.Local.x > 0f);
            after = pieces.Count;
        }
    }

    static Groves HeardOn(RaisedIsland island) => IslandPlantsStep.HeardOnceMade(island) is { } heard ? Groves.From(heard.wood) : null;

    [Test]
    public void TheGrovesAreHeardOnlyOnceTheIslandIsWholeAndStillWhenItsPlantingIsLetGo()
    {
        var island = Raised(quick[1].seed, quick[1].key, true);
        var made = new System.Threading.Tasks.TaskCompletionSource<bool>();
        var again = new RaisedIsland(island.plan, quick[1].seed) { making = made.Task };
        Groves early = null;
        var wild = new ListensWhileItGrows { listens = () => early = HeardOn(again) };
        again.plan.planted.wild = (_, _) => wild;
        foreach (var step in RaisingStep.ByMake) step.Make(again);
        Assert.Less(wild.after, wild.before, "the planting changes after it is first there to be read");
        Assert.IsNull(early, "heard while the planting was still changing");
        Assert.IsNull(HeardOn(again), "heard before the making's last word");
        made.SetResult(true);
        var g = again.Of<IslandPlantsStep.Made>();
        float stands = g.planting.pieces.Sum(p => WoodVoices.Of(p.kind).amount * p.size);
        Assert.Greater(stands, 100f);
        Assert.AreEqual(stands, HeardOn(again).stands.Sum(s => s.amount), stands * 0.001f);
        g.planting = null;
        Assert.AreEqual(stands, HeardOn(again).stands.Sum(s => s.amount), stands * 0.001f, "the wood of an island reached after it was raised");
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

    [Test]
    public void WhatLiesOnThePlantedIslandsLineAndLedgesIsRaisedThoughTheyHaveNoFlora()
    {
        int lies = 0;
        foreach (var (seed, key) in quick.Take(3).Select(q => (q.seed, q.key)))
        {
            var island = Raised(seed, key, true);
            var g = island.Of<PlantsStep.Made>();
            Assert.IsNull(g.flora);
            lies += g.beach.Count + g.inland.Count + g.fallen.Count;
            foreach (var f in g.fallen) Assert.GreaterOrEqual(island.plan.planted.FromAWay(f.Middle), f.length * 0.5f, "a palm fallen over a way");
            TestContext.Out?.WriteLine($"{island.plan.kind} {key}: {g.beach.Count} on the beach, {g.inland.Count} on ledges, {g.fallen.Count} fallen palms");
        }
        Assert.Greater(lies, 0);
        StringAssert.DoesNotContain("flora == null) yield break", Text("PlantsStep.cs"), "what is raised hangs on the flora, which these islands have none of");
    }

    static string Text(string step, [System.Runtime.CompilerServices.CallerFilePath] string here = "") => System.IO.File.ReadAllText(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Land/Raising", step));
}
