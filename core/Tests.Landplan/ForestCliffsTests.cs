// The forest island's cliffs' model (C184): made faces that hold one process each (the sea's notch by exposure, a soft bed under a hard one, columns that fall when undercut), the rain's flow over a made island, and the forest island's own cliffs: the same seed gives the same field, its face, caves, ledges, gullies and recess behind the fall, the field meeting the height map at the zone's edges, and the cost of making it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ForestCliffsTests
{
    const int Seed = 1;
    static readonly Lazy<(IslandPlan plan, ForestCliffs cliffs)> Made = new(() =>
    {
        var plan = IslandPlan.MakeForest(Seed, IslandPlan.MakeKeptHome(Seed));
        return (plan, ForestCliffs.Of(plan));
    });

    static CliffFace Face(IEnumerable<CliffBed> stack, float exposure)
    {
        var frame = CliffFrame.Straight(Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 1f), 60f);
        var face = new CliffFace(frame, new CliffBeds(stack), 3, 9000, 20f, 20f, -8f, 30f, (s, n) => 20f, (s, n) => -10f, 0f);
        for (int i = 0; i < face.ns; i++) face.exposure[i] = exposure;
        return face;
    }

    static void Run(CliffFace face, int steps)
    {
        int draws = 0;
        for (int step = 0; step < steps; step++)
        {
            face.Tops();
            face.Sea(ForestCliffs.SeaRate);
            face.Collapse(k => Seeded.Unit(5, 9100 + k, draws++, k));
        }
    }

    static float MeanUndercut(CliffFace face)
    {
        float sum = 0f;
        int n = 0;
        for (int i = face.ns / 4; i < face.ns * 3 / 4; i++, n++) sum += face.Undercut(i);
        return sum / n;
    }

    static float MeanFront(CliffFace face, float z)
    {
        float sum = 0f;
        int n = 0;
        for (int i = face.ns / 4; i < face.ns * 3 / 4; i++, n++) sum += face.FrontAt(i, face.RowOf(z));
        return sum / n;
    }

    static CliffBed Bed(float bottom, float top, CliffBedKind kind, float joint = 3f) => new(bottom, top, kind, 0, joint);

    [Test]
    public void TheSeaCutsItsNotchDeeperWhereItIsMoreExposed()
    {
        var stack = new[] { Bed(-20f, 40f, CliffBedKind.Sheeted, 4f) };
        var open = Face(stack, 1f);
        var sheltered = Face(stack, 0.3f);
        Run(open, 6);
        Run(sheltered, 6);
        float a = MeanUndercut(open), b = MeanUndercut(sheltered);
        Console.WriteLine($"notch after 6 steps: open {a:0.00} m, sheltered {b:0.00} m");
        Assert.Greater(a, 2f * b);
        Assert.Greater(b, 0.2f);
    }

    [Test]
    public void ASoftBedUnderAHardOneIsCutUnderIt()
    {
        var soft = Face(new[] { Bed(-20f, -2f, CliffBedKind.Colonnade, 1f), Bed(-2f, 3f, CliffBedKind.Tuff), Bed(3f, 40f, CliffBedKind.Sheeted, 4f) }, 0.5f);
        var hard = Face(new[] { Bed(-20f, -2f, CliffBedKind.Colonnade, 1f), Bed(-2f, 3f, CliffBedKind.Sheeted, 4f), Bed(3f, 40f, CliffBedKind.Sheeted, 4f) }, 0.5f);
        Run(soft, 8);
        Run(hard, 8);
        float softOver = MeanFront(soft, 3.3f) - MeanFront(soft, 0.8f), hardOver = MeanFront(hard, 3.3f) - MeanFront(hard, 0.8f);
        Console.WriteLine($"the hard bed reaches out over the bed below by {softOver:0.00} m on soft tuff, {hardOver:0.00} m on hard rock");
        Assert.Greater(softOver, 1.5f);
        Assert.Greater(softOver, hardOver + 1f);
    }

    [Test]
    public void ColumnsFallWhenTheyAreUndercut()
    {
        var face = Face(new[] { Bed(-20f, -2f, CliffBedKind.Colonnade, 1f), Bed(-2f, 3f, CliffBedKind.Tuff), Bed(3f, 40f, CliffBedKind.Colonnade, 1f) }, 1f);
        Run(face, 20);
        float most = 0f;
        for (int i = face.ns / 4; i < face.ns * 3 / 4; i++)
        {
            float below = face.FrontAt(i, face.RowOf(2.8f));
            most = Mathf.Max(most, face.FrontAt(i, face.RowOf(3.3f)) - below);
        }
        Console.WriteLine($"columns reach out over the notch by {most:0.00} m at most; the face went back {-MeanFront(face, 10f):0.0} m; {face.blocks.Count} blocks fell");
        Assert.Less(most, 0.4f + 1f + CliffFace.Ds);
        Assert.Greater(-MeanFront(face, 10f), 1f);
        Assert.Greater(face.blocks.Count, 0);
    }

    [Test]
    public void TheRainRunsDownToTheSeaAndNoneIsLost()
    {
        float Ground(Vector2 p) => 40f - p.magnitude * 0.2f + 3f * Mathf.Sin(p.x * 0.05f) * Mathf.Cos(p.y * 0.07f);
        var flow = new IslandFlow(Ground, _ => 1f, new Vector2(-250f, -250f), new Vector2(1f, 0f), new Vector2(0f, 1f), 126, 126, 4f);
        float rain = 0f, reached = 0f;
        for (int c = 0; c < flow.area.Length; c++)
        {
            if (flow.height[c] >= 0f) rain += 16f;
            if (flow.height[c] >= 0f && (flow.to[c] < 0 || flow.height[flow.to[c]] < 0f)) reached += flow.area[c];
        }
        Console.WriteLine($"rain {rain:0} m2, reaching the sea {reached:0} m2");
        Assert.AreEqual(rain, reached, rain * 1e-4f);
    }

    [Test]
    public void TheSameSeedGivesTheSameField()
    {
        var first = Made.Value.cliffs;
        var again = ForestCliffs.Of(IslandPlan.MakeForest(Seed, IslandPlan.MakeKeptHome(Seed)));
        Assert.IsTrue(first.sea.front.SequenceEqual(again.sea.front));
        Assert.IsTrue(first.sea.floor.SequenceEqual(again.sea.floor));
        Assert.IsTrue(first.falls.front.SequenceEqual(again.falls.front));
        Assert.AreEqual(first.sea.blocks.Count, again.sea.blocks.Count);
        for (int k = 0; k < 200; k++)
        {
            float s = Seeded.Unit(7, 9200, k) * first.sea.frame.length, n = Mathf.Lerp(-ForestCliffs.Inland, ForestCliffs.Outward, Seeded.Unit(7, 9201, k));
            var xz = first.sea.frame.World(s, n);
            var p = new Vector3(xz.x, Mathf.Lerp(-10f, 80f, Seeded.Unit(7, 9202, k)), xz.y);
            Assert.AreEqual(first.Distance(p), again.Distance(p));
        }
    }

    [Test]
    public void TheFaceStandsWhereTheHeightMapsCliffIs()
    {
        var sea = Made.Value.cliffs.sea;
        float sum = 0f, least = float.MaxValue, most = float.MinValue;
        int n = 0;
        for (int i = 0; i < sea.ns; i++)
        {
            if (sea.weight[i] < 0.99f) continue;
            float f = sea.MidFront(i);
            sum += f;
            least = Mathf.Min(least, f);
            most = Mathf.Max(most, f);
            n++;
        }
        Console.WriteLine($"the face's middle {sum / n:0.0} m out from the height map's edge ({least:0.0} to {most:0.0})");
        Assert.AreEqual(0f, sum / n, 4f);
        Assert.Greater(least, -ForestCliffs.Inland + 6f - 0.01f);
    }

    [Test]
    public void TheSeaWentFurtherBackWhereItComesFrom()
    {
        var sea = Made.Value.cliffs.sea;
        float open = 0f, sheltered = 0f;
        int a = 0, b = 0;
        for (int i = 0; i < sea.ns; i++)
        {
            if (sea.weight[i] < 0.99f || sea.hardness[i] > 1f) continue;
            float back = sea.oldReach[i] - sea.MidFront(i);
            if (sea.exposure[i] > 0.8f)
            {
                open += back;
                a++;
            }
            else if (sea.exposure[i] < 0.5f)
            {
                sheltered += back;
                b++;
            }
        }
        Console.WriteLine($"the face went back {open / a:0.0} m where the sea comes from ({a} places), {sheltered / b:0.0} m where it is sheltered ({b})");
        Assert.Greater(a, 0);
        Assert.Greater(b, 0);
        Assert.Greater(open / a, sheltered / b + 5f);
    }

    [Test]
    public void TheWeatherFaceHasANotchAnOverhangACaveAndLedgesByBed()
    {
        var cliffs = Made.Value.cliffs;
        var sea = cliffs.sea;
        int run = 0, longest = 0;
        float caveMost = 0f;
        float hard = 0f, soft = 0f;
        int nh = 0, nsft = 0;
        for (int i = 0; i < sea.ns; i++)
        {
            bool plain = sea.weight[i] > 0.9f && sea.hardness[i] <= 1f && sea.weak[i] <= 1f;
            run = plain && sea.Undercut(i) >= 2f ? run + 1 : 0;
            longest = Mathf.Max(longest, run);
            if (sea.weak[i] > 1.5f && sea.weight[i] > 0.9f)
            {
                float around = 0.5f * (sea.FrontAt(Mathf.Max(0, i - 30), sea.RowOf(1f)) + sea.FrontAt(Mathf.Min(sea.ns - 1, i + 30), sea.RowOf(1f)));
                caveMost = Mathf.Max(caveMost, around - sea.FrontAt(i, sea.RowOf(1f)));
            }
            if (!plain) continue;
            for (int k = sea.RowOf(12f); k < sea.nz && sea.Row(k) < sea.topZ[i] - CliffFace.FrostDepth; k++)
            {
                var bed = sea.BedOf(i, k);
                float f = sea.FrontAt(i, k) - sea.MidFront(i);
                if (bed.Hard)
                {
                    hard += f;
                    nh++;
                }
                else
                {
                    soft += f;
                    nsft++;
                }
            }
        }
        Console.WriteLine($"undercut 2 m or more along {longest * CliffFace.Ds:0.0} m at most; deepest cave {caveMost:0.0} m in; {sea.cuts.Count} arches or stacks; hard beds stand {hard / nh - soft / nsft:0.00} m out from soft ones; {sea.blocks.Count} blocks at the foot");
        Assert.GreaterOrEqual(longest * CliffFace.Ds, 5f);
        Assert.IsTrue(caveMost >= 6f || sea.cuts.Count > 0);
        Assert.Greater(hard / nh - soft / nsft, 0.3f);
        Assert.Greater(sea.blocks.Count, 50);
    }

    [Test]
    public void TheBiggestGullyCutsBackTheLip()
    {
        var sea = Made.Value.cliffs.sea;
        int at = 0;
        for (int i = 0; i < sea.ns; i++)
            if (sea.lipArea[i] > sea.lipArea[at]) at = i;
        float Face(int i) => sea.FrontAt(i, sea.RowOf(sea.topZ[i] - 6f));
        float Top(int i) => sea.TopAt(i * CliffFace.Ds, -4f);
        int left = Mathf.Max(0, at - 60), right = Mathf.Min(sea.ns - 1, at + 60);
        float Recess(int i) => sea.MidFront(i) - Face(i);
        float around = 0f;
        for (int i = left; i <= right; i += 4) around += Recess(i);
        around /= (right - left) / 4 + 1;
        float back = Recess(at) - around, lower = 0.5f * (Top(left) + Top(right)) - Top(at);
        Console.WriteLine($"the largest gully drains {sea.lipArea[at]:0} m2 at {at * CliffFace.Ds:0} m; its upper face set back {back:0.0} m more than within 30 m either side, the ground over it {lower:0.0} m lower");
        Assert.Greater(sea.lipArea[at], ForestCliffs.LeastLipArea);
        Assert.Greater(back, 1f);
        Assert.Greater(lower, 2f);
    }

    [Test]
    public void AWalkerStandsBehindTheFallUnderItsCap()
    {
        var cliffs = Made.Value.cliffs;
        var falls = cliffs.falls;
        var xz = falls.frame.World(ForestCliffs.FallsReach, -Mathf.Min(2f, cliffs.recessDepth * 0.5f));
        float Field(float y) => cliffs.Distance(new Vector3(xz.x, y, xz.y));
        float feet = cliffs.beds.bench + 1f;
        while (feet > cliffs.beds.bench - 2f && Field(feet) > 0f) feet -= 0.02f;
        bool clear = true;
        for (float y = feet + 0.3f; y < feet + 1.9f; y += 0.1f) clear &= Field(y) > 0.05f;
        float roof = feet + 1.9f;
        while (roof < feet + 6f && Field(roof) > 0f) roof += 0.05f;
        Console.WriteLine($"behind the fall ({cliffs.recessDepth:0.0} m deep): feet at {feet:0.00} (bench {cliffs.beds.bench:0.00}), the roof {roof - feet:0.00} m over them, the lip {Made.Value.plan.tall.fallsHigh:0.0}");
        Assert.AreEqual(cliffs.beds.bench, feet, 0.6f);
        Assert.IsTrue(clear);
        Assert.Less(roof, feet + 5f);
        Assert.Greater(cliffs.recessDepth, 3f);
    }

    [Test]
    public void TheFieldMeetsTheHeightMapAtItsEdges()
    {
        var (plan, cliffs) = Made.Value;
        var sea = cliffs.sea;
        float worst = 0f;
        for (float s = 20f; s < sea.frame.length - 20f; s += 37f)
            foreach (float n in new[] { -ForestCliffs.Inland + 0.5f, ForestCliffs.Outward - 0.5f })
            {
                var xz = sea.frame.World(s, n);
                float h = plan.Height(xz + cliffs.centre);
                float y = h + 6f;
                while (y > h - 6f && sea.Rock(s, n, y) > 0f) y -= 0.02f;
                if (Mathf.Abs(y - h) > 0.75f) Console.WriteLine($"  off at s {s:0} n {n:0}: field {y:0.00}, height map {h:0.00}, top {sea.TopAt(s, n):0.00}, floor {sea.FloorAt(s, n):0.00}, front {sea.Front(s, h):0.00}");
                worst = Mathf.Max(worst, Mathf.Abs(y - h));
            }
        float jump = 0f;
        for (float s = 20f; s < sea.frame.length - 20f; s += 23f)
            for (float y = -20f; y < 60f; y += 4f)
            {
                var inside = sea.frame.World(s, -ForestCliffs.Inland + 0.01f);
                var outside = sea.frame.World(s, -ForestCliffs.Inland - 0.01f);
                jump = Mathf.Max(jump, Mathf.Abs(cliffs.Distance(new Vector3(inside.x, y, inside.y)) - cliffs.Distance(new Vector3(outside.x, y, outside.y))));
            }
        Console.WriteLine($"the model's ground at the zone's edges within {worst:0.00} m of the height map's; across the edge the field jumps {jump:0.000} m at most");
        Assert.Less(worst, 0.75f);
        Assert.Less(jump, 0.05f);
    }

    [Test]
    public void TheTalusPilesDifferAlongTheFaceAndAreHeapedWithRubble()
    {
        var sea = Made.Value.cliffs.sea;
        float least = float.MaxValue, most = 0f;
        for (float s = 0f; s < sea.frame.length; s += 5f)
        {
            least = Mathf.Min(least, sea.Spread(s));
            most = Mathf.Max(most, sea.Spread(s));
        }
        Console.WriteLine($"cones from {least:0.00} to {most:0.00} of their talus; {sea.rubble} rubble blocks of {sea.blocks.Count}");
        Assert.Less(least, 0.5f);
        Assert.Greater(most, 1.3f);
        Assert.Greater(sea.rubble, 100);
    }

    [Test]
    public void TheSpotUnderAnOverhangSeesItsLipAndTheSea()
    {
        var cliffs = Made.Value.cliffs;
        var (spot, ground) = ForestCliffs.UnderOverhang(cliffs, 310f);
        var eye = new Vector3(spot.x, ground + 1.6f, spot.y);
        Assert.Greater(cliffs.Distance(eye), 0f);
        float roof = 0f;
        while (roof < 12f && cliffs.Distance(eye + Vector3.up * roof) > 0f) roof += 0.25f;
        Console.WriteLine($"under the overhang: ground {ground:0.0} m, rock {roof + 1.6f:0.0} m over the ground");
        Assert.Less(roof, 9f);
    }

    [Test]
    public void TheCostOfMakingTheCliffsIsCounted()
    {
        var plan = IslandPlan.MakeForest(Seed + 1, IslandPlan.MakeKeptHome(Seed + 1));
        var cliffs = ForestCliffs.Of(plan);
        long work = (long)cliffs.seaSteps * cliffs.sea.ns * cliffs.sea.nz + (long)cliffs.fallsSteps * cliffs.falls.ns * cliffs.falls.nz;
        Console.WriteLine($"seed {Seed + 1}'s forest island's cliffs: the sea's {cliffs.seaSteps} steps over {cliffs.sea.ns * cliffs.sea.nz} rows, the fall's {cliffs.fallsSteps} over {cliffs.falls.ns * cliffs.falls.nz}, {work / 1e6:0} million rows stepped, {cliffs.sea.blocks.Count} blocks (the time: forest-cliffs in core/Islands)");
        Assert.Less(cliffs.seaSteps, ForestCliffs.MostSteps);
        Assert.Less(cliffs.fallsSteps, ForestCliffs.MostFallsSteps);
        Assert.Less(work, 250_000_000L);
    }
}
