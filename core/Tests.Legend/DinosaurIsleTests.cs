// The island of dinosaurs as the game raises it (#1634): over a whole day no long-neck, calf or raptor goes through a trunk, each browses from a tree that stands before it, the giant trees about their stands are stripped, the pack's prints and the pack keep off the camp, and the wood without the switch is as it was.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DinosaurIsleTests
{
    static readonly Dictionary<int, (DinosaurIsle isle, List<PlantedPiece> pieces)> kept = new();

    public static (DinosaurIsle isle, List<PlantedPiece> pieces) Raised(int seed)
    {
        lock (kept)
        {
            if (kept.TryGetValue(seed, out var known)) return known;
            var (placed, w) = LegendGrounds.WorldOf(seed);
            var p = placed.First(x => x.key == w.dinosaurKey);
            var (shape, sites) = IslandsKeptInTheCore.Settled(seed, p, w);
            bool plants = IslandPlantsSwitch.On, dinosaurs = DinosaurSwitch.On;
            var settles = WildWoods.Settles;
            try
            {
                IslandPlantsSwitch.On = DinosaurSwitch.On = true;
                WildWoods.Settles = DinosaurIsle.Settle;
                var r = shape.recipe;
                var plan = new IslandPlan { kind = IslandKind.High, seed = r.seed, half = Mathf.Ceil(r.Reach / 8f) * 8f, radius = r.radius, stretch = r.stretch, turn = r.turn, rough = r.rough, peak = r.peak };
                int n = plan.GridPoints(out float step);
                var made = new MadeGround(shape, plan.half, step);
                plan.made = made;
                IslandPlantsHanded.Fill(plan, shape, sites, seed, made);
                var heights = new float[n * n];
                GridRows.Each(n, j =>
                {
                    for (int i = 0; i < n; i++) heights[j * n + i] = plan.Shape(new Vector2(-plan.half + i * step, -plan.half + j * step), out _, out _, out _);
                });
                var solid = IslandRocks.Build(new IslandOptions(), plan, heights, n, step, new List<Vector2>(), GroundLayers.WeatherFrom(seed)).rocks.Select(k => new Vector3(k.at.x, k.at.z, Mathf.Max(k.size.x, k.size.z) * 0.42f)).ToList();
                var isle = (DinosaurIsle)plan.planted.wild(solid, null);
                isle.Clear(plan.planted);
                var planting = IslandPlanting.Lay(plan.planted, made, heights, n, step, plan.half, solid);
                isle.Grown(planting.pieces, planting.Height);
                return kept[seed] = (isle, planting.pieces);
            }
            finally
            {
                IslandPlantsSwitch.On = plants;
                DinosaurSwitch.On = dinosaurs;
                WildWoods.Settles = settles;
            }
        }
    }

    static float OffATrunk(DinosaurIsle isle, Vector2 p) => isle.trunks.Min(t => (new Vector2(t.x, t.y) - p).magnitude - t.z);

    [Test]
    public void NobodyWalksThroughATrunkInAWholeDay([Values(1, 18)] int seed)
    {
        var (isle, _) = Raised(seed);
        double day = isle.range.WorldAt(4.0);
        float body = float.MaxValue, foot = float.MaxValue, calf = float.MaxValue, pack = float.MaxValue;
        for (double t = day; t < day + 1200.0; t += 0.7)
        {
            for (int h = 0; h < isle.herds.Herds; h++)
            {
                for (int m = 0; m < isle.herds.Count(h); m++)
                {
                    var a = isle.herds.At(h, m, t);
                    body = Mathf.Min(body, OffATrunk(isle, a.at));
                    if (a.doing != LongNeckDoing.Walking) continue;
                    for (int f = 0; f < 4; f++) foot = Mathf.Min(foot, OffATrunk(isle, Gait.LongNeck.At(f, a.gone, a.trail, LongNecks.TurnOver).at));
                }
                if (isle.herds.HasCalf(h)) calf = Mathf.Min(calf, OffATrunk(isle, isle.herds.Calf(h, t).at));
            }
            for (int k = 0; k < RaptorPack.Count; k++) pack = Mathf.Min(pack, OffATrunk(isle, isle.pack.At(k, t).at));
        }
        System.Console.WriteLine($"seed {seed}: nearest to a trunk: a long-neck's middle {body:0.0} m, a foot {foot:0.0}, a calf {calf:0.0}, a raptor {pack:0.0}; {isle.trunks.Count} trunks");
        Assert.Greater(body, 2.8f, "a long-neck's flank in a trunk");
        Assert.Greater(foot, 0.75f, "a foot in a trunk");
        Assert.Greater(calf, 0.6f, "a calf in a trunk");
        Assert.Greater(pack, 0.12f, "a raptor in a trunk");
    }

    [Test]
    public void EachBrowsesFromATreeThatStandsBeforeIt()
    {
        var (isle, pieces) = Raised(1);
        int with = 0, all = 0;
        for (int h = 0; h < isle.herds.Herds; h++)
            foreach (var spot in isle.herds.Ways(h).places.Skip(1).SelectMany(p => p.spots))
            {
                all++;
                if (!spot.tree.HasValue) continue;
                with++;
                Assert.IsTrue(pieces.Any(p => p.kind == IslandPlant.BrowsedTree && (p.Local - spot.tree.Value).magnitude < 0.1f), "its tree was planted");
                Assert.AreEqual(1f, Vector2.Dot((spot.tree.Value - spot.at).normalized, spot.facing), 1e-3f, "it faces its tree");
            }
        Assert.GreaterOrEqual(with, all * 0.6f, "most places to stand have a tree");
        int stripped = pieces.Count(p => p.kind == IslandPlant.BrowsedTree);
        Assert.Greater(stripped, 40);
        Assert.That(pieces.Count(p => p.kind == IslandPlant.BrowsedTree && p.up.y is > 0.7f and < 0.97f), Is.InRange(4, DinosaurIsle.Leaning), "some lean");
        Assert.That(pieces.Count(p => p.kind == IslandPlant.BrowsedTree && p.up.y < 0.7f), Is.InRange(3, DinosaurIsle.Felled), "some are down");
    }

    [Test]
    public void ItsMouthIsInTheLeavesWhenItBites()
    {
        var (isle, _) = Raised(1);
        var show = new DinosaurShow(isle);
        double from = isle.range.WorldAt(4.0 + 10.0 / 24.0);
        int bites = 0;
        for (double t = from; t < from + 60.0; t += 0.5)
        {
            show.Frame(t, 0f, new Vector3(0f, 400f, 0f), Vector3.down, -1f, null);
            for (int h = 0; h < isle.herds.Herds; h++)
                for (int m = 0; m < isle.herds.Count(h); m++)
                {
                    var act = show.Actor(h, m);
                    if (act.grip < 0.99f) continue;
                    var a = isle.herds.At(h, m, t);
                    var spot = isle.herds.Ways(h).places.SelectMany(p => p.spots).OrderBy(s => (s.at - a.at).magnitude).First();
                    if (!spot.tree.HasValue) continue;
                    var mouth = act.pose.Mouth;
                    bites++;
                    Assert.Less((new Vector2(mouth.x, mouth.z) - spot.tree.Value).magnitude, 9.4f, "its mouth is in its tree's crown");
                    Assert.Greater(mouth.y - isle.height(a.at), 18f);
                }
        }
        Assert.Greater(bites, 5);
    }

    [Test]
    public void ThePackAndItsPrintsKeepOffTheCamp()
    {
        var (isle, _) = Raised(1);
        var signs = new DinosaurSigns(isle);
        Assert.IsTrue(signs.camp.HasValue);
        Assert.IsTrue(isle.pack.Camp(signs.camp.Value), "the old crew's fire is inside the round the pack keeps off");
        var prints = signs.Prints(isle.range.WorldAt(6.9));
        Assert.Greater(prints.Count(p => p.look is BeastLook.HindPrint or BeastLook.ForePrint), 60);
        var pack = prints.Where(p => p.look == BeastLook.PackPrint).ToList();
        Assert.Greater(pack.Count, 10);
        foreach (var p in pack) Assert.IsFalse(isle.pack.Camp(new Vector2(p.at.x, p.at.z)));
        Assert.Greater((signs.camp.Value - isle.pack.lair).magnitude, LegendSettings.Default.packOffTheLanding);
    }

    [Test]
    public void WithoutTheSwitchNothingIsHandedIn()
    {
        var (placed, w) = LegendGrounds.WorldOf(1);
        var p = placed.First(x => x.key == w.dinosaurKey);
        var (shape, sites) = IslandsKeptInTheCore.Settled(1, p, w);
        bool plants = IslandPlantsSwitch.On;
        try
        {
            IslandPlantsSwitch.On = true;
            var plan = new IslandPlan { centre = p.centre, half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
            plan.GridPoints(out float step);
            var made = new MadeGround(shape, plan.half, step);
            IslandPlantsHanded.Fill(plan, shape, sites, 1, made);
            Assert.IsNotNull(plan.planted);
            Assert.IsNull(plan.planted.wild);
        }
        finally
        {
            IslandPlantsSwitch.On = plants;
        }
    }
}
