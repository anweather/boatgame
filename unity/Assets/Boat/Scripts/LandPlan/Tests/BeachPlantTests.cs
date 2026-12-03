using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The plants of the beach (B95) as numbers, in the core and the Editor: the seed's and the same every run (D2), none in the water, in the village, on its way to the dock, on the hill path or where a swimmer washes up, and each on its own ground: vines rooted where the land's grass begins and reaching down onto the sand, sea grass on the dry upper beach, the wrack along the drawn line of weed and shell. BeachPlantTests.Table(1) prints the counts by island kind.
public class BeachPlantTests
{
    public static List<IslandPlan> Seeded(int seed, int squares = 2)
    {
        var plans = new List<IslandPlan> { IslandPlan.Home(seed) };
        for (int j = -squares; j <= squares; j++)
            for (int i = -squares; i <= squares; i++)
            {
                if (i == 0 && j == 0) continue;
                var p = IslandPlan.For(seed, i, j);
                if (p != null) plans.Add(p);
            }
        plans.Add(IslandPlan.Wreck(seed));
        return plans;
    }

    sealed class Built
    {
        public IslandPlan plan;
        public float[] heights;
        public int n;
        public float step;
        public List<BeachPlants.Piece> pieces;
        public double ms;
        public float Ground(Vector2 l) => BeachPlants.GroundAt(heights, n, step, plan.half, l);
        public float Upright(Vector2 l) => BeachPlants.NormalAt(heights, n, step, plan.half, l).y;
    }

    static readonly Dictionary<int, List<Built>> built = new();

    static List<Built> All(int seed)
    {
        lock (built)
        {
            if (built.TryGetValue(seed, out var all)) return all;
            all = new List<Built>();
            foreach (var p in Seeded(seed))
            {
                var b = new Built { plan = p, heights = BeachPlants.Heights(p, out int n, out float step) };
                b.n = n;
                b.step = step;
                var clock = Stopwatch.StartNew();
                b.pieces = BeachPlants.Build(p, b.heights, n, step, null);
                b.ms = clock.Elapsed.TotalMilliseconds;
                all.Add(b);
            }
            return built[seed] = all;
        }
    }

    static string Name(IslandPlan p, int seed) => p.villageRound > 0f ? "High (home)" : p == IslandPlan.Wreck(seed) ? "Cay (starting island)" : p.kind.ToString();

    [Test]
    public void TheyAreTheSameEveryRun()
    {
        var a = All(1)[0];
        var plan = IslandPlan.MakeHome(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var b = BeachPlants.Build(plan, heights, n, step, null);
        Assert.AreEqual(a.pieces.Count, b.Count);
        for (int k = 0; k < b.Count; k++)
        {
            Assert.AreEqual(a.pieces[k].kind, b[k].kind);
            Assert.AreEqual(a.pieces[k].at, b[k].at);
            Assert.AreEqual(a.pieces[k].size, b[k].size);
            Assert.AreEqual(a.pieces[k].turn, b[k].turn);
            Assert.AreEqual(a.pieces[k].shape, b[k].shape);
        }
    }

    [Test]
    public void EveryHighIslandAndCayHasAllThree()
    {
        foreach (var b in All(1))
        {
            if (b.plan.kind != IslandKind.High && b.plan.kind != IslandKind.Cay) continue;
            int vines = 0, grass = 0, wrack = 0;
            foreach (var p in b.pieces)
                if (p.kind == BeachPlants.Kind.Vine) vines++;
                else if (p.kind == BeachPlants.Kind.SeaGrass) grass++;
                else wrack++;
            string where = $"{Name(b.plan, 1)} at {b.plan.centre}";
            Assert.Greater(vines, 0, where + ": vines");
            Assert.Greater(grass, 0, where + ": sea grass");
            Assert.Greater(wrack, 0, where + ": wrack");
            Assert.Less(b.pieces.Count, BeachPlants.Most, where + ": short of the most, so no shore is left bare by the order it is read in");
        }
    }

    [Test]
    public void NoneInTheWater()
    {
        foreach (var b in All(1))
            foreach (var p in b.pieces)
                foreach (var q in BeachPlants.Footprint(p))
                    Assert.Greater(b.Ground(q), 0.3f, $"{Name(b.plan, 1)}: a {p.kind} at {p.at} reaches into the water");
    }

    [Test]
    public void EachOnItsGround()
    {
        foreach (var b in All(1))
            foreach (var p in b.pieces)
            {
                var at = p.Local;
                float up = b.Upright(at), water = LandLook.HighWaterAt(at), green = LandLook.GreenAt(at, p.at.y, up);
                string what = $"{Name(b.plan, 1)}: a {p.kind} at {p.at}";
                Assert.AreEqual(b.Ground(at), p.at.y, 1e-4f, what + " on the ground");
                if (p.kind == BeachPlants.Kind.Vine)
                {
                    Assert.That(green, Is.InRange(BeachPlants.VineGreenLow, BeachPlants.VineGreenHigh), what + ": rooted at the vegetation line");
                    var tip = p.Tip;
                    Assert.GreaterOrEqual(LandLook.SandAt(tip, b.Ground(tip), b.Upright(tip)), BeachPlants.OnSand, what + ": reaching onto the sand");
                    Assert.Less(b.Ground(tip), p.at.y, what + ": reaching down the beach");
                }
                else if (p.kind == BeachPlants.Kind.SeaGrass)
                {
                    Assert.LessOrEqual(green, BeachPlants.GrassGreenAtMost, what + ": on sand, not grass");
                    Assert.GreaterOrEqual(LandLook.SandAt(at, p.at.y, up), 0.6f, what + ": on sand");
                    Assert.GreaterOrEqual(p.at.y, water + BeachPlants.AboveWrack, what + ": above the high-water line");
                }
                else Assert.AreEqual(water, p.at.y, BeachPlants.WrackBand + 1e-4f, what + ": on the high-water line");
            }
    }

    [Test]
    public void ClearOfTheVillageTheDocksWayAndThePath()
    {
        var b = All(1)[0];
        var home = b.plan;
        Assert.NotNull(home.path);
        foreach (var p in b.pieces)
            foreach (var q in BeachPlants.Footprint(p))
            {
                var at = home.centre + q;
                Assert.Greater((at - home.village).magnitude, home.villageRound * 1.5f, $"a {p.kind} at {p.at} in the village");
                Assert.Greater((at - home.dockFrom).magnitude, 8f, $"a {p.kind} at {p.at} on the dock's foot");
                Assert.Greater(home.path.From(at), HillPath.Worn, $"a {p.kind} at {p.at} on the path");
            }
    }

    [Test]
    public void ClearOfWhereASwimmerWashesUp()
    {
        int checkedPlaces = 0;
        foreach (var b in All(1))
        {
            foreach (var p in b.pieces)
            {
                float low = float.MaxValue, high = float.MinValue;
                foreach (var q in BeachPlants.Footprint(p))
                {
                    low = Mathf.Min(low, b.Ground(q));
                    high = Mathf.Max(high, b.Ground(q));
                }
                Assert.IsFalse(high > BeachPlants.WashUpAt - BeachPlants.WashedUpBelow && low < BeachPlants.WashUpAt + BeachPlants.WashedUpClear, $"{Name(b.plan, 1)}: a {p.kind} at {p.at} across the line a swimmer washes up on");
            }
            for (int k = 0; k < 90; k++)
            {
                float a = k * 2f * Mathf.PI / 90f;
                if (!ComesTo(b.plan, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), out var place)) continue;
                checkedPlaces++;
                var local = place - b.plan.centre;
                foreach (var p in b.pieces)
                    foreach (var q in BeachPlants.Footprint(p))
                        Assert.Greater((q - local).magnitude, 0.4f, $"{Name(b.plan, 1)}: a {p.kind} at {p.at} where a swimmer comes to at {place}");
            }
        }
        Assert.Greater(checkedPlaces, 100);
    }

    static bool ComesTo(IslandPlan plan, Vector2 way, out Vector2 at)
    {
        at = default;
        float r = plan.half * 1.42f;
        bool Land(float d) => plan.Height(plan.centre + way * d) >= BeachPlants.WashUpAt;
        while (r > 0f && !(Land(r) && Land(r - 6f) && Land(r - 12f))) r -= 4f;
        if (r <= 0f) return false;
        float sea = r + 4f;
        for (int i = 0; i < 10; i++)
        {
            float mid = (r + sea) * 0.5f;
            if (Land(mid)) r = mid; else sea = mid;
        }
        at = plan.centre + way * r;
        return true;
    }

    [Test]
    public void ClearOfThePalmsAndFlaxItIsGiven()
    {
        var b = All(1)[0];
        var clearOf = new List<Vector2>();
        for (int k = 0; k < b.pieces.Count; k += 3) clearOf.Add(b.pieces[k].Local);
        var kept = BeachPlants.Build(b.plan, b.heights, b.n, b.step, clearOf);
        Assert.Greater(kept.Count, 0);
        foreach (var p in kept)
            foreach (var q in BeachPlants.Footprint(p))
                foreach (var c in clearOf)
                    Assert.GreaterOrEqual((q - c).magnitude, BeachPlants.ClearOfStem, $"a {p.kind} at {p.at} by a stem at {c}");
    }

    [Test]
    public void CheapEnoughForTheWorkerThread()
    {
        double worst = 0;
        foreach (var b in All(1)) worst = System.Math.Max(worst, b.ms);
        TestContext.Out?.WriteLine($"slowest island's beach plants: {worst:0} ms");
        Assert.Less(worst, 1500, "ms for one island (the ground's own heights take longer)");
    }

    [Test]
    public void PrintTheTable()
    {
        TestContext.Out?.WriteLine(Table(1));
    }

    public static string Table(int seed)
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Island kind | Islands | Pieces | Vines | Sea grass | Driftwood | Weed | Shells | Fewest-most on one | Slowest (ms) |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        var rows = new SortedDictionary<string, (int islands, int pieces, int[] kinds, int fewest, int most, double ms)>();
        foreach (var b in All(seed))
        {
            string name = Name(b.plan, seed);
            if (!rows.TryGetValue(name, out var row)) row = (0, 0, new int[5], int.MaxValue, 0, 0.0);
            row.islands++;
            row.pieces += b.pieces.Count;
            row.fewest = Mathf.Min(row.fewest, b.pieces.Count);
            row.most = Mathf.Max(row.most, b.pieces.Count);
            row.ms = System.Math.Max(row.ms, b.ms);
            foreach (var p in b.pieces) row.kinds[(int)p.kind]++;
            rows[name] = row;
        }
        foreach (var kv in rows)
        {
            var r = kv.Value;
            sb.AppendLine($"| {kv.Key} | {r.islands} | {r.pieces} | {r.kinds[0]} | {r.kinds[1]} | {r.kinds[2]} | {r.kinds[3]} | {r.kinds[4]} | {r.fewest}-{r.most} | {r.ms:0} |");
        }
        return sb.ToString();
    }
}
