using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The rocks on the islands (B82) without Play mode: the seed's and the same every time (D2), none on a cay, clear of the village and its way to the dock, and each one sitting on the ground as drawn: its lowest point within 0.3 m of the ground under it, its top well clear of it. RockTests.Table(1) prints the counts by island kind. The rocks' and the ground's near line falls at SmallLevels.RocksNearTo (1.6 km) as the game draws it, whatever the LoD bias and the view (F51).
public class RockTests
{
    public const float Within = 0.3f;

    public static List<IslandPlan> Seeded(int seed, int squares = 2)
    {
        var plans = new List<IslandPlan>();
        for (int j = -squares; j <= squares; j++)
            for (int i = -squares; i <= squares; i++)
            {
                var p = IslandPlan.For(seed, i, j);
                if (p != null) plans.Add(p);
            }
        plans.Add(IslandPlan.Wreck(seed));
        return plans;
    }

    public struct Fit
    {
        public float gap, worst, clear;
    }

    public static Fit FitOf(IslandRocks.Made made, IslandRocks.Rock r, float[] heights, int n, float step, float half)
    {
        var lowest = made.verts[r.first];
        float top = float.MinValue;
        for (int k = 0; k < r.count; k++)
        {
            var v = made.verts[r.first + k];
            if (v.y < lowest.y) lowest = v;
            top = Mathf.Max(top, v.y);
        }
        float gap = lowest.y - IslandRocks.GroundAt(heights, n, step, half, new Vector2(lowest.x, lowest.z));
        float clear = top - IslandRocks.GroundAt(heights, n, step, half, new Vector2(r.at.x, r.at.z));
        return new Fit { gap = gap, worst = Mathf.Abs(gap), clear = clear / r.size.y };
    }

    [Test]
    public void TheyAreTheSameEveryTime()
    {
        var home = IslandPlan.Home(1);
        var a = Islands.RocksOf(home, 1, out _, out _, out _);
        var b = Islands.RocksOf(IslandPlan.Home(1), 1, out _, out _, out _);
        Assert.Greater(a.rocks.Count, 20, "rocks on the home island");
        Assert.AreEqual(a.rocks.Count, b.rocks.Count);
        Assert.AreEqual(a.verts.Length, b.verts.Length);
        for (int k = 0; k < a.verts.Length; k += 97) Assert.AreEqual(a.verts[k], b.verts[k]);
    }

    [Test]
    public void TheForestIslandHasDarkColumnsAndTumbledBlocksAtTheCliffsFoot()
    {
        var forest = IslandPlan.Forest(1);
        var t = forest.tall;
        var made = Islands.RocksOf(forest, 1, out var heights, out int n, out float step);
        int columns = 0, blocks = 0, outcrops = 0, scree = 0, atTheFoot = 0, footColumns = 0, onTheCove = 0, inTheStream = 0, inThePool = 0, roundAway = 0;
        foreach (var r in made.rocks)
        {
            var at = forest.centre + new Vector2(r.at.x, r.at.z);
            if (r.kind == IslandRocks.Kind.Column) columns++;
            else if (r.kind == IslandRocks.Kind.Block) blocks++;
            else if (r.kind == IslandRocks.Kind.Outcrop) outcrops++;
            else if (r.kind == IslandRocks.Kind.Scree) scree++;
            float h = IslandRocks.GroundAt(heights, n, step, forest.half, new Vector2(r.at.x, r.at.z));
            bool cove = (at - t.cove).magnitude < TallLand.CoveRound + IslandRocks.CoveOut && h < IslandRocks.BeachTop + 1.5f;
            if (r.kind == IslandRocks.Kind.Boulder && cove) onTheCove++;
            float stream = float.MaxValue;
            for (int i = 1; i < t.stream.Count; i++) stream = Mathf.Min(stream, DistanceTo(t.stream[i - 1], t.stream[i], at));
            if (r.kind == IslandRocks.Kind.Stone && stream < IslandRocks.StreamBed + 0.5f) inTheStream++;
            if (r.kind == IslandRocks.Kind.Stone && (at - t.waterfallFoot).magnitude < IslandRocks.PoolClear - 2f) inThePool++;
            if (h <= IslandRocks.WaterlineTo && r.kind != IslandRocks.Kind.Stone)
            {
                atTheFoot++;
                if (r.kind == IslandRocks.Kind.Column) footColumns++;
            }
            if (r.kind == IslandRocks.Kind.Boulder) Assert.Greater((at - t.landing).magnitude, IslandRocks.LandingClear - 1f, "no boulder on the landing");
            var fit = FitOf(made, r, heights, n, step, forest.half);
            Assert.LessOrEqual(fit.worst, Within, $"a {r.kind} at {r.at}, its lowest point {fit.gap:0.00} m from the ground");
            if (r.kind == IslandRocks.Kind.Column) Assert.Greater(r.size.y, r.size.x * 0.8f, "a column stands taller than it is wide");
        }
        TestContext.Out?.WriteLine($"the forest island (seed 1): {made.rocks.Count} rocks, {columns} columns, {blocks} blocks, {outcrops} outcrops, {scree} scree; {onTheCove} boulders on the cove, {inTheStream} stones in the stream; {atTheFoot} at the waterline under the cliffs, {footColumns} of them columns");
        Assert.Greater(columns, 40, "columns of basalt");
        Assert.Greater(blocks, 40, "tumbled blocks");
        Assert.Greater(outcrops, 40, "outcrops on the ridges and the steep slopes");
        Assert.Greater(scree, 40, "scree under the cliffs");
        Assert.Greater(onTheCove, 5, "boulders along the cove's sand");
        Assert.Greater(inTheStream, 30, "stones in the stream's bed");
        Assert.AreEqual(0, inThePool, "the waterfall's pool is left for B151");
        Assert.Greater(atTheFoot, 20, "rocks at the cliffs' foot");
        var again = Islands.RocksOf(IslandPlan.Forest(1), 1, out _, out _, out _);
        Assert.AreEqual(made.verts.Length, again.verts.Length, "the same every time");
    }

    static float DistanceTo(Vector2 a, Vector2 b, Vector2 p)
    {
        var ab = b - a;
        float l = ab.sqrMagnitude;
        float u = l < 1e-8f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / l);
        return (a + ab * u - p).magnitude;
    }

    [Test]
    public void TheHomeIslandHasAFewRocksOnItsHeadlands()
    {
        const int Worlds = 3;
        int all = 0;
        for (int seed = 1; seed <= Worlds; seed++)
        {
            var home = IslandPlan.Home(seed);
            var made = Islands.RocksOf(home, seed, out var heights, out int n, out float step);
            int headland = 0;
            foreach (var r in made.rocks)
            {
                if (r.kind != IslandRocks.Kind.Boulder) continue;
                int sea = 0;
                for (int k = 0; k < 12; k++)
                {
                    float a = k * Mathf.PI / 6f;
                    if (IslandRocks.GroundAt(heights, n, step, home.half, new Vector2(r.at.x, r.at.z) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * IslandRocks.HeadlandSea) < -0.5f) sea++;
                }
                if (sea >= 7) headland++;
            }
            TestContext.Out?.WriteLine($"the home island (seed {seed}): {made.rocks.Count} rocks, {headland} boulders on its headlands");
            Assert.LessOrEqual(headland, IslandRocks.MostHeadland + 10, "a few, not a field");
            all += headland;
        }
        Assert.GreaterOrEqual(all, 3 * Worlds, "a few rocks at the headlands, world by world");
    }

    [Test]
    public void NoneOnACay()
    {
        Assert.AreEqual(0, Islands.RocksOf(IslandPlan.Wreck(1), 1, out _, out _, out _).rocks.Count, "the starting island");
        foreach (var p in Seeded(1))
            if (p.kind == IslandKind.Cay) Assert.AreEqual(0, Islands.RocksOf(p, 1, out _, out _, out _).rocks.Count);
    }

    [Test]
    public void ClearOfTheVillageAndItsWayToTheDock()
    {
        var home = IslandPlan.Home(1);
        foreach (var r in Islands.RocksOf(home, 1, out _, out _, out _).rocks)
        {
            var at = home.centre + new Vector2(r.at.x, r.at.z);
            Assert.Greater((at - home.village).magnitude, home.villageRound * 1.5f, "not in the village");
            Assert.Greater((at - home.dockFrom).magnitude, 8f, "not on the dock's foot");
        }
    }

    [Test]
    public void EachSitsOnTheGround()
    {
        foreach (var p in Seeded(1))
        {
            var made = Islands.RocksOf(p, 1, out var heights, out int n, out float step);
            foreach (var r in made.rocks)
            {
                var fit = FitOf(made, r, heights, n, step, p.half);
                Assert.LessOrEqual(fit.worst, Within, $"{p.kind} at {p.centre}: a {r.kind} at {r.at}, its lowest point {fit.gap:0.00} m from the ground");
                Assert.Greater(fit.clear, 0.4f, $"{p.kind} at {p.centre}: a {r.kind} at {r.at} mostly buried");
            }
        }
    }

    public static string Table(int seed)
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Island kind | Islands | Rocks | Outcrops | Boulders | Scree | Stones | Columns | Blocks | Fewest-most on one | Far off | Lowest point from the ground, worst (m) |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
        var plans = Seeded(seed);
        plans.Insert(0, IslandPlan.Home(seed));
        plans.Add(IslandPlan.Forest(seed));
        var rows = new SortedDictionary<string, (int islands, int rocks, int[] kinds, int fewest, int most, int far, float worst)>();
        var seen = new HashSet<Vector2>();
        foreach (var p in plans)
        {
            if (!seen.Add(p.centre)) continue;
            string name = p.villageRound > 0f ? "High (home)" : p == IslandPlan.Wreck(seed) ? "Cay (starting island)" : p.kind.ToString();
            var made = Islands.RocksOf(p, seed, out var heights, out int n, out float step);
            if (!rows.TryGetValue(name, out var row)) row = (0, 0, new int[6], int.MaxValue, 0, 0, 0f);
            row.islands++;
            row.rocks += made.rocks.Count;
            row.fewest = Mathf.Min(row.fewest, made.rocks.Count);
            row.most = Mathf.Max(row.most, made.rocks.Count);
            foreach (var r in made.rocks)
            {
                row.kinds[(int)r.kind]++;
                if (r.size.x >= IslandRocks.FarFrom) row.far++;
                row.worst = Mathf.Max(row.worst, FitOf(made, r, heights, n, step, p.half).worst);
            }
            rows[name] = row;
        }
        foreach (var kv in rows)
        {
            var r = kv.Value;
            sb.AppendLine($"| {kv.Key} | {r.islands} | {r.rocks} | {r.kinds[0]} | {r.kinds[1]} | {r.kinds[2]} | {r.kinds[3]} | {r.kinds[4]} | {r.kinds[5]} | {r.fewest}-{r.most} | {r.far} | {r.worst:0.00} |");
        }
        return sb.ToString();
    }

    [Test]
    public void TheGroundsNearLineIsWhereTheGameDrawsIt()
    {
        var go = new GameObject("Ground lods");
        try
        {
            var group = go.AddComponent<LODGroup>();
            foreach (float bias in new[] { 1f, 2f })
                foreach (float fov in new[] { 60f, 20f, 3f })
                {
                    var lods = new IslandLods { group = group, near = new Renderer[0], far = new Renderer[0], size = SmallLevels.GroundGroupSize, sized = true, nearAsSeen = true, nearTo = Reach.GroundNear, farTo = Reach.NearDrawnTo };
                    lods.Set(fov, bias);
                    float share = group.GetLODs()[0].screenRelativeTransitionHeight;
                    float seenAt = group.size * bias / (share * 2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
                    Assert.That(seenAt, Is.EqualTo(1600f).Within(1f), $"bias {bias}, {fov} degrees");
                    Assert.That(group.GetLODs()[1].screenRelativeTransitionHeight, Is.LessThan(share));
                }
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }
}
