using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The palms in groves (B97, PalmGroves) in the core and the Editor: palms of every height in groves with gaps, not evenly spread as before (nearest neighbours and Clark and Evans' ratio, before and after), leaning to the sea on the coast, none in the water, the village, its way to the dock, on the hill path, by the shrine or where a swimmer washes up, each drawn today by the shape nearest it and laying its shade where it stands, and the same every run (D2). PalmGroveTests.Table(1) prints the numbers by island kind.
public class PalmGroveTests
{
    const int Seed = 1;

    sealed class Island
    {
        public IslandPlan plan;
        public string name;
        public List<PalmGroves.Palm> palms;
        public List<Vector2> before;
        public float area;
    }

    static readonly Dictionary<int, List<Island>> made = new();

    static List<IslandPlan> Seeded(int seed)
    {
        var plans = new List<IslandPlan> { IslandPlan.MakeKeptHome(seed) };
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
            {
                if (i == 0 && j == 0) continue;
                var p = IslandPlan.For(seed, i, j);
                if (p != null) plans.Add(p);
            }
        plans.Add(IslandPlan.Wreck(seed));
        return plans;
    }

    static List<Island> All(int seed)
    {
        lock (made)
        {
            if (made.TryGetValue(seed, out var all)) return all;
            all = new List<Island>();
            foreach (var p in Seeded(seed))
            {
                var island = new Island { plan = p, name = Name(p, seed), palms = PalmGroves.Place(p, seed), before = Evenly(p) };
                island.area = Standable(p);
                all.Add(island);
            }
            return made[seed] = all;
        }
    }

    static string Name(IslandPlan p, int seed) => p.villageRound > 0f ? "High (home)" : p == IslandPlan.Wreck(seed) ? "Cay (starting island)" : p.kind.ToString();

    static List<Vector2> Evenly(IslandPlan plan)
    {
        var feet = new List<Vector2>();
        if (plan.palms <= 0f) return feet;
        const float cell = 6.5f;
        float reach = plan.half - 60f;
        int index = 0;
        for (float z = -reach; z < reach && feet.Count < 240; z += cell)
            for (float x = -reach; x < reach && feet.Count < 240; x += cell, index++)
            {
                var xz = plan.centre + new Vector2(x + (global::Seeded.Unit(plan.seed, 1000 + index) - 0.5f) * cell, z + (global::Seeded.Unit(plan.seed, 50000 + index) - 0.5f) * cell);
                if (!PalmGroves.CanStand(plan, xz, out float h, out _)) continue;
                float grove = IslandPlan.Noise(xz * 0.045f + new Vector2(201f, 88f)) + 0.5f;
                float chance = Mathf.Lerp(0.8f, 0.14f, Mathf.Clamp01((h - 2f) / 9f)) * Mathf.Lerp(0.25f, 1.3f, grove) * plan.palms;
                if (global::Seeded.Unit(plan.seed, 90000 + index) > chance) continue;
                feet.Add(xz - plan.centre);
            }
        return feet;
    }

    static float Standable(IslandPlan plan)
    {
        const float cell = 6f;
        float reach = plan.half - 60f;
        int count = 0;
        for (float z = -reach; z < reach; z += cell)
            for (float x = -reach; x < reach; x += cell)
                if (PalmGroves.CanStand(plan, plan.centre + new Vector2(x + cell * 0.5f, z + cell * 0.5f), out _, out _)) count++;
        return count * cell * cell;
    }

    static List<float> Nearest(List<Vector2> feet)
    {
        var d = new List<float>();
        for (int i = 0; i < feet.Count; i++)
        {
            float best = float.MaxValue;
            for (int j = 0; j < feet.Count; j++)
                if (i != j) best = Mathf.Min(best, (feet[i] - feet[j]).magnitude);
            d.Add(best);
        }
        return d;
    }

    static float Mean(IEnumerable<float> xs) => xs.Any() ? xs.Average() : 0f;

    static float Spread(List<float> xs)
    {
        if (xs.Count < 2) return 0f;
        float m = Mean(xs);
        return Mathf.Sqrt(xs.Sum(x => (x - m) * (x - m)) / xs.Count) / m;
    }

    static float ClarkEvans(List<Vector2> feet, float area) => feet.Count < 2 || area <= 0f ? 0f : Mean(Nearest(feet)) / (0.5f / Mathf.Sqrt(feet.Count / area));

    static float Quantile(List<float> sorted, float q) => sorted.Count == 0 ? 0f : sorted[Mathf.Clamp(Mathf.RoundToInt(q * (sorted.Count - 1)), 0, sorted.Count - 1)];

    const float Near = 8f;

    static float Crowded(List<Vector2> feet)
    {
        if (feet.Count == 0) return 0f;
        int crowded = 0;
        foreach (var a in feet)
            if (feet.Count(b => (a - b).sqrMagnitude < Near * Near) - 1 >= 3) crowded++;
        return crowded / (float)feet.Count;
    }

    static List<Vector2> Feet(Island i) => i.palms.Select(p => p.Foot).ToList();

    public static string Table(int seed)
    {
        var all = All(seed);
        var text = new StringBuilder();
        text.AppendLine($"seed {seed}: the palms by island kind (B97)");
        text.AppendLine("island                 | islands | palms before | palms | groves (alone) | palms a grove min/median/max | height min/p10/median/p90/max m | coconuts on | nearest m before -> after (spread) | Clark-Evans before -> after | three within 8 m before -> after");
        foreach (var kind in all.GroupBy(i => i.name))
        {
            var palms = kind.SelectMany(i => i.palms).ToList();
            int before = kind.Sum(i => i.before.Count);
            var heights = palms.Select(p => p.height).OrderBy(h => h).ToList();
            var sizes = kind.SelectMany(i => i.palms.GroupBy(p => p.grove).Select(g => (float)g.Count())).OrderBy(c => c).ToList();
            int groves = sizes.Count(c => c >= 3), alone = sizes.Count(c => c < 3);
            float crowdedBefore = kind.Sum(i => Crowded(i.before) * i.before.Count) / Mathf.Max(1, before);
            float crowdedAfter = kind.Sum(i => Crowded(Feet(i)) * i.palms.Count) / Mathf.Max(1, palms.Count);
            var nb = kind.SelectMany(i => Nearest(i.before)).ToList();
            var na = kind.SelectMany(i => Nearest(Feet(i))).ToList();
            var ceB = kind.Where(i => i.before.Count >= 2).Select(i => ClarkEvans(i.before, i.area)).ToList();
            var ceA = kind.Where(i => i.palms.Count >= 2).Select(i => ClarkEvans(Feet(i), i.area)).ToList();
            float bearing = palms.Count > 0 ? palms.Count(p => p.coconuts > 0) / (float)palms.Count : 0f;
            text.AppendLine($"{kind.Key,-22} | {kind.Count(),7} | {before,12} | {palms.Count,5} | {groves,6} ({alone,3})   | {Quantile(sizes, 0f),4:F0} /{Quantile(sizes, 0.5f),4:F0} /{Quantile(sizes, 1f),4:F0}            | {Quantile(heights, 0f),4:F1} /{Quantile(heights, 0.1f),4:F1} /{Quantile(heights, 0.5f),4:F1} /{Quantile(heights, 0.9f),4:F1} /{Quantile(heights, 1f),4:F1}      | {bearing,10:P0} | {Mean(nb),4:F1} ({Spread(nb):F2}) -> {Mean(na),4:F1} ({Spread(na):F2})        | {Mean(ceB):F2} -> {Mean(ceA):F2}                 | {crowdedBefore:P0} -> {crowdedAfter:P0}");
        }
        var home = all[0].palms;
        text.AppendLine();
        text.AppendLine("the home island's heights, a bar a metre:");
        for (int m = Mathf.FloorToInt(PalmGroves.Shortest); m < Mathf.CeilToInt(PalmGroves.Tallest); m++)
        {
            int c = home.Count(p => p.height >= m && p.height < m + 1);
            text.AppendLine($"{m,2}-{m + 1,2} m {c,3} {new string('#', c)}");
        }
        var coast = all.SelectMany(i => i.palms.Where(p => p.coastal > 0.7f).Select(p => (p, i.plan))).ToList();
        float seaward = coast.Count > 0 ? coast.Count(c => Vector2.Dot(c.p.LeanWay, PalmGroves.Seaward(c.plan, c.plan.centre + c.p.Foot)) > 0.5f) / (float)coast.Count : 0f;
        text.AppendLine($"on the coast ({coast.Count} palms): {seaward:P0} lean within 60 degrees of the sea; lean {Mean(coast.Select(c => c.p.lean / c.p.height)):P0} of their height, inland {Mean(all.SelectMany(i => i.palms).Where(p => p.coastal < 0.2f).Select(p => p.lean / p.height)):P0}");
        return text.ToString();
    }

    [Test]
    public void PrintTheTable() => TestContext.Out?.WriteLine(Table(Seed));

    [Test]
    public void TheyAreTheSameEveryRun()
    {
        var a = All(Seed)[0].palms;
        var plan = IslandPlan.MakeKeptHome(Seed);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var b = PalmGroves.Place(plan, Seed);
        double after = clock.Elapsed.TotalMilliseconds;
        clock.Restart();
        Evenly(plan);
        TestContext.Out?.WriteLine($"the home island's palms placed in {after:F0} ms, as before in {clock.Elapsed.TotalMilliseconds:F0} ms");
        Assert.AreEqual(a.Count, b.Count);
        for (int k = 0; k < a.Count; k++)
        {
            Assert.AreEqual(a[k].at, b[k].at);
            Assert.AreEqual(a[k].height, b[k].height);
            Assert.AreEqual(a[k].lean, b[k].lean);
            Assert.AreEqual(a[k].leanTurn, b[k].leanTurn);
            Assert.AreEqual(a[k].crown, b[k].crown);
            Assert.AreEqual(a[k].coconuts, b[k].coconuts);
            Assert.AreEqual(a[k].shape, b[k].shape);
            Assert.AreEqual(a[k].turn, b[k].turn);
        }
    }

    [Test]
    public void OfEveryAge()
    {
        var home = All(Seed)[0].palms;
        Assert.Greater(home.Count, 60, "the home island has its groves");
        var heights = home.Select(p => p.height).OrderBy(h => h).ToList();
        Assert.Less(Quantile(heights, 0.1f), 5f, "young ones a few metres high");
        Assert.Greater(Quantile(heights, 0.9f), 9.5f, "tall old ones");
        Assert.Greater(Quantile(heights, 0.9f) - Quantile(heights, 0.1f), 5f, "not stamped out alike");
        foreach (var p in All(Seed).SelectMany(i => i.palms))
        {
            Assert.That(p.height, Is.InRange(PalmGroves.Shortest, PalmGroves.Tallest));
            Assert.That(p.lean / p.height, Is.InRange(0f, 0.45f));
            Assert.Greater(p.crown, 1.9f);
            Assert.That(p.coconuts, Is.InRange(0, 4));
            if (p.height < PalmGroves.BearsFrom) Assert.AreEqual(0, p.coconuts, "the young bear none");
        }
        Assert.Greater(home.Select(p => p.coconuts).Distinct().Count(), 3, "clusters of coconuts differ");
    }

    [Test]
    public void InGrovesWithGaps()
    {
        foreach (var island in All(Seed).Where(i => i.palms.Count >= 30 && i.before.Count >= 30))
        {
            float before = ClarkEvans(island.before, island.area), after = ClarkEvans(Feet(island), island.area);
            TestContext.Out?.WriteLine($"{island.name} at {island.plan.centre}: Clark-Evans {before:F2} -> {after:F2}, {island.before.Count} -> {island.palms.Count} palms");
            float closeBefore = Crowded(island.before), closeAfter = Crowded(Feet(island));
            TestContext.Out?.WriteLine($"    with three others within {Near} m: {closeBefore:P0} -> {closeAfter:P0}");
            Assert.Greater(closeAfter, closeBefore + 0.15f, $"{island.name}: more of them in company than before");
            Assert.Greater(closeAfter, 0.5f, $"{island.name}: in groves, not spread evenly");
            Assert.GreaterOrEqual(island.palms.GroupBy(p => p.grove).Count(g => g.Count() >= 5), 2, $"{island.name}: several groves");
        }
        foreach (var island in All(Seed))
            for (int i = 0; i < island.palms.Count; i++)
                for (int j = i + 1; j < island.palms.Count; j++)
                {
                    var a = island.palms[i];
                    var b = island.palms[j];
                    Assert.GreaterOrEqual((a.Foot - b.Foot).magnitude, PalmGroves.Apart(a.height, b.height) - 1e-3f, $"{island.name}: two trunks too close");
                }
    }

    [Test]
    public void LeaningToTheSeaOnTheCoast()
    {
        int coast = 0, toSea = 0;
        foreach (var island in All(Seed))
            foreach (var p in island.palms.Where(p => p.coastal > 0.7f))
            {
                coast++;
                if (Vector2.Dot(p.LeanWay, PalmGroves.Seaward(island.plan, island.plan.centre + p.Foot)) > 0.5f) toSea++;
            }
        TestContext.Out?.WriteLine($"{toSea} of {coast} palms on the coast lean within 60 degrees of the sea");
        Assert.Greater(coast, 30);
        Assert.Greater(toSea, coast * 0.9f);
    }

    static float Closest(List<Vector2> spots, List<Vector2> feet)
    {
        float best = float.PositiveInfinity;
        foreach (var s in spots)
            foreach (var f in feet) best = Mathf.Min(best, (s - f).magnitude);
        return best;
    }

    [Test]
    public void NoneInTheWay()
    {
        foreach (var island in All(Seed))
        {
            var plan = island.plan;
            var spots = BeachPlants.WashUpSpots(plan, l => plan.Height(plan.centre + l));
            foreach (var p in island.palms)
            {
                var xz = plan.centre + p.Foot;
                float h = plan.Shape(xz, out _, out float rock, out float ashore);
                Assert.GreaterOrEqual(h, PalmGroves.Dry, $"{island.name}: a palm in the water at {p.Foot}");
                Assert.GreaterOrEqual(ashore, PalmGroves.CoastFrom, $"{island.name}: a palm on the beach at {p.Foot}");
                Assert.LessOrEqual(rock, PalmGroves.MostRock, $"{island.name}: a palm on rock at {p.Foot}");
                Assert.AreEqual(h - PalmGroves.Sink, p.at.y, 1e-4f);
                if (plan.villageRound > 0f)
                {
                    var v = xz - plan.village;
                    Assert.GreaterOrEqual(v.magnitude, plan.villageRound * PalmGroves.VillageClear, $"{island.name}: a palm in the village");
                    float along = Vector2.Dot(v, plan.villageWay);
                    if (along > 0f && along < PalmGroves.DockWay) Assert.GreaterOrEqual((v - plan.villageWay * along).magnitude, PalmGroves.DockWide, $"{island.name}: a palm on the way to the dock");
                }
                if (plan.path != null)
                {
                    Assert.GreaterOrEqual(plan.path.From(xz), HillPath.Flat + PalmGroves.PathClear, $"{island.name}: a palm on the hill path");
                    Assert.GreaterOrEqual((xz - plan.path.Top).magnitude, HillPath.Pad * PalmGroves.TopClear, $"{island.name}: a palm by the shrine");
                }
                foreach (var s in spots) Assert.Greater((s - p.Foot).magnitude, PalmGroves.WashUpClear - 1e-3f, $"{island.name}: a palm where a swimmer washes up");
            }
            float after = Closest(spots, Feet(island)), before = Closest(spots, island.before);
            TestContext.Out?.WriteLine($"{island.name} at {plan.centre}: the nearest palm to where a swimmer washes up {before:F2} m before, {after:F2} m after");
        }
    }

    [Test]
    public void DrawnTodayByTheNearestShape()
    {
        float worst = 0f;
        foreach (var island in All(Seed))
            foreach (var p in island.palms)
            {
                Assert.That(p.shape, Is.InRange(0, PalmPlan.Shapes - 1));
                Assert.AreEqual(p.height, PalmPlan.Height(p.shape) * p.size, 1e-3f, "drawn as tall as it is");
                var drawn = PalmPlan.Stands(Seed, p.shape, p.Foot, p.turn, p.size);
                Assert.Greater(Vector2.Dot((drawn.crown - drawn.foot).normalized, p.LeanWay), 0.999f, "drawn leaning its own way");
                worst = Mathf.Max(worst, (drawn.crown - p.Crown).magnitude);
            }
        TestContext.Out?.WriteLine($"today's shapes put a crown at most {worst:F2} m from where its palm's own lean puts it");
    }

    [Test]
    public void TheShadeFollowsThePalms()
    {
        var island = All(Seed)[0];
        var map = PalmPlan.Map(PalmGroves.Shade(island.palms));
        Assert.IsNotNull(map);
        Assert.LessOrEqual(map.width, PalmPlan.MostTexels);
        Assert.LessOrEqual(map.height, PalmPlan.MostTexels);
        foreach (var p in island.palms)
        {
            Assert.Greater(map.At(p.Foot).x, PalmPlan.FootDeep * 0.7f, "dark at each foot");
            Assert.Greater(map.At(p.Crown).y, PalmPlan.CrownDeep * 0.8f, "shade under each crown");
        }
    }
}
