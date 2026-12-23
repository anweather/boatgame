using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A school swims as one body (#1603), on experiment #1157's four minutes of 90 baitfish and four jacks: one group streaming one way while it cruises, closed up and driven to the top while a jack is near, never out of its water, the same fish on every run and at any frame rate; which kinds stream and which hover about their patch; the true nearest found by the sorted grid; and a step that makes no garbage (its time: `dotnet run -c Release --project core/Experiments/E1157 -- cost`).
public class SchoolingTests
{
    const float Bed = -200f;

    struct Look
    {
        public float polar, mill, spread, nearTop;
        public int groups;
    }

    sealed class Trial
    {
        public readonly List<Look> cruising = new(), struck = new();
        public float highest = float.MinValue, lowest = float.MaxValue, furthestFromHome, furthestFromMiddleCalm, calmReach;
        public Vector3[] at;

        public static float Mean(List<Look> of, System.Func<Look, float> what) => of.Average(what);
    }

    static Look Measure(Vector3[] at, Vector3[] going, float link)
    {
        int n = at.Length;
        Vector3 centre = Vector3.zero, ways = Vector3.zero;
        foreach (var p in at) centre += p / n;
        float spin = 0f, spread = 0f, high = 0f;
        for (int i = 0; i < n; i++)
        {
            var way = going[i].normalized;
            ways += way;
            var off = at[i] - centre;
            spread += off.sqrMagnitude;
            off.y = 0f;
            if (off.magnitude > 1e-3f) spin += Vector3.Cross(off.normalized, new Vector3(way.x, 0f, way.z)).y;
            if (at[i].y > -Schooling.UnderSurface - 1f) high++;
        }
        return new Look { polar = ways.magnitude / n, mill = Mathf.Abs(spin) / n, spread = Mathf.Sqrt(spread / n), nearTop = high / n, groups = Groups(at, link) };
    }

    static int Groups(Vector3[] at, float link)
    {
        var left = new HashSet<int>(Enumerable.Range(0, at.Length));
        var open = new Stack<int>();
        int groups = 0;
        while (left.Count > 0)
        {
            int first = left.First();
            left.Remove(first);
            open.Push(first);
            groups++;
            while (open.Count > 0)
            {
                int a = open.Pop();
                foreach (int b in left.Where(b => (at[a] - at[b]).sqrMagnitude < link * link).ToArray())
                {
                    left.Remove(b);
                    open.Push(b);
                }
            }
        }
        return groups;
    }

    static Trial Run(FishKind kind, float range, float deep, float bed, bool jacks, float dt = 1f / 60f, float seconds = 240f, bool discPlaced = false)
    {
        var home = new Shoal { seed = 1157, kind = kind, home = new Vector3(0f, -deep, 0f), range = range, bed = bed };
        var pack = new Shoal { seed = 1158, kind = FishKind.Jack, home = new Vector3(25f, -deep - 2f, 0f), range = 50f, bed = Bed, every = 60f, strikeFor = 20f };
        var near = new List<Shoal> { home, pack };
        int n = kind.count;
        Vector3[] at = new Vector3[n], going = new Vector3[n], hunters = new Vector3[4], hunting = new Vector3[4];
        var school = new Schooling(kind);
        school.Place(at, going, home.Middle(0.0), home.Middle(1.0) - home.Middle(0.0), 0f, bed);
        if (discPlaced) Disc(kind, home.Middle(0.0), at, going);
        Disc(FishKind.Jack, pack.PackMiddle(0.0, near), hunters, hunting);
        var trial = new Trial { at = at };
        var seen = new List<Vector3>();
        double lastStrike = double.MinValue;
        int steps = Mathf.RoundToInt(seconds / dt), every = Mathf.Max(1, Mathf.RoundToInt(0.05f / dt));
        for (int step = 0; step <= steps; step++)
        {
            double clock = step * (double)dt;
            var middle = home.Middle(clock);
            bool strike = jacks && pack.Striking(clock, near, out _, out _);
            if (strike) lastStrike = clock;
            seen.Clear();
            if (jacks) seen.AddRange(hunters);
            school.Swim(at, going, middle, 0f, bed, seen, false, default, dt);
            Hunt(hunters, hunting, pack.PackMiddle(clock, near), strike, dt);
            bool calm = clock - lastStrike > 12.0;
            foreach (var p in at)
            {
                trial.highest = Mathf.Max(trial.highest, p.y);
                trial.lowest = Mathf.Min(trial.lowest, p.y);
                trial.furthestFromHome = Mathf.Max(trial.furthestFromHome, new Vector2(p.x, p.z).magnitude);
                if (calm) trial.furthestFromMiddleCalm = Mathf.Max(trial.furthestFromMiddleCalm, (p - middle).magnitude);
            }
            if (clock < 20.0 || step % every != 0) continue;
            var look = Measure(at, going, Mathf.Max(1.2f, kind.apart * 2f));
            var centre = Vector3.zero;
            foreach (var p in at) centre += p / n;
            if (calm) trial.cruising.Add(look);
            if (jacks && hunters.Min(h => (h - centre).magnitude) < 5f) trial.struck.Add(look);
        }
        return trial;
    }

    static void Disc(FishKind kind, Vector3 middle, Vector3[] at, Vector3[] going)
    {
        for (int i = 0; i < at.Length; i++)
        {
            float a = i * 2.39996f, r = kind.apart * Mathf.Sqrt(i + 0.5f) * 0.8f;
            at[i] = middle + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(i * 1.7f) * r * 0.35f, Mathf.Sin(a) * r);
            going[i] = new Vector3(Mathf.Cos(a + 1.5f), 0f, Mathf.Sin(a + 1.5f)) * kind.cruise;
        }
    }

    static void Hunt(Vector3[] at, Vector3[] going, Vector3 middle, bool strike, float dt)
    {
        var kind = FishKind.Jack;
        float fastest = strike ? kind.burst : kind.cruise * 1.5f;
        for (int i = 0; i < at.Length; i++)
        {
            float a = i * 2.1f;
            var place = middle + new Vector3(Mathf.Cos(a), 0.3f * Mathf.Sin(a * 1.3f), Mathf.Sin(a)) * kind.apart;
            var v = going[i] + (place - at[i]) * (dt * (strike ? 4f : 1.2f));
            float speed = v.magnitude;
            if (speed > fastest) v *= fastest / speed;
            going[i] = v * (1f - 0.4f * dt);
            at[i] += going[i] * dt;
        }
    }

    static Trial Baitfish(float dt = 1f / 60f, float seconds = 240f, bool discPlaced = false) => Run(FishKind.Bait, 30f, 4f, Bed, true, dt, seconds, discPlaced);

    static string Say(string what, List<Look> l) =>
        $"{what}: aligned {Trial.Mean(l, x => x.polar):0.00}, circling {Trial.Mean(l, x => x.mill):0.00}, spread {Trial.Mean(l, x => x.spread):0.00} m, within a metre of the top {Trial.Mean(l, x => x.nearTop):0.00}, groups {Trial.Mean(l, x => x.groups):0.00}";

    [TestCase(false)]
    [TestCase(true)]
    public void ASchoolStreamsAsOneAndIsDrivenUpWhenStruck(bool discPlaced)
    {
        var t = Baitfish(discPlaced: discPlaced);
        TestContext.Out?.WriteLine(Say("cruising", t.cruising));
        TestContext.Out?.WriteLine(Say("a jack within 5 m", t.struck));
        Assert.AreEqual(1f, Trial.Mean(t.cruising, x => x.groups), 0.001f, "one group cruising");
        Assert.Greater(Trial.Mean(t.cruising, x => x.polar), 0.9f);
        Assert.Less(Trial.Mean(t.cruising, x => x.mill), 0.15f);
        Assert.AreEqual(1f, Trial.Mean(t.struck, x => x.groups), 0.02f, "one group struck");
        Assert.Less(Trial.Mean(t.struck, x => x.spread), 0.55f * Trial.Mean(t.cruising, x => x.spread), "closed up to about half");
        Assert.Greater(Trial.Mean(t.struck, x => x.nearTop), 0.5f, "over half driven within a metre of the top");
    }

    [Test, Category("Smoke")]
    public void NoFishLeavesTheWaterItsBedOrItsHomeWater()
    {
        foreach (var (kind, range, deep, bed) in new[] { (FishKind.Bait, 30f, 4f, Bed), (FishKind.Bait, 16f, 3f, -7.1f), (FishKind.Reef, 7f, 1.4f, -2.6f), (FishKind.Parrot, 9f, 2.1f, -3f) })
        {
            var t = Run(kind, range, deep, bed, true, 1f / 30f, 130f);
            TestContext.Out?.WriteLine($"{kind.name}, range {range} m, bed {bed} m: from {t.lowest:0.00} to {t.highest:0.00} m, {t.furthestFromHome:0.0} m from home at most, {t.furthestFromMiddleCalm:0.0} m from the school's set middle when calm");
            Assert.Less(t.highest, -0.2f, $"{kind.name} under the surface");
            Assert.Greater(t.lowest, bed + 0.1f, $"{kind.name} over the bed");
            Assert.Less(t.furthestFromHome, range + 7f, $"{kind.name} chased a little way out at most");
            Assert.Less(t.furthestFromMiddleCalm, 6f, $"{kind.name} back at its school's middle once calm");
        }
    }

    [Test]
    public void TheSameFishOnEveryRunAndAsGoodASchoolAtAnyFrameRate()
    {
        var a = Baitfish(seconds: 70f);
        var b = Baitfish(seconds: 70f);
        for (int i = 0; i < a.at.Length; i++) Assert.AreEqual(a.at[i], b.at[i], $"fish {i}");
        foreach (float dt in new[] { 1f / 20f, 1f / 144f })
        {
            var t = Baitfish(dt, 130f);
            Assert.Greater(Trial.Mean(t.cruising, x => x.polar), 0.9f, $"aligned at steps of {dt:0.000} s");
            Assert.Greater(Trial.Mean(t.struck, x => x.nearTop), 0.45f, $"driven up at steps of {dt:0.000} s");
            Assert.Less(t.highest, -0.2f);
        }
    }

    [Test]
    public void TheReefsRoamersStreamAndItsHoverersKeepTodaysRule()
    {
        foreach (var (kind, range, deep, bed) in new[] { (FishKind.Reef, 7f, 1.4f, -2.6f), (FishKind.Parrot, 9f, 2.1f, -3f) })
        {
            var t = Run(kind, range, deep, bed, false, 1f / 30f, 130f);
            TestContext.Out?.WriteLine($"{kind.name}, {Say("cruising", t.cruising)}; {t.furthestFromHome:0.0} m from home at most");
            Assert.IsTrue(kind.streams, kind.name);
            Assert.AreEqual(1f, Trial.Mean(t.cruising, x => x.groups), 0.001f, kind.name);
            Assert.Less(t.furthestFromHome, range + 3f, $"{kind.name} keep to their patch");
        }
        Assert.IsFalse(FishKind.Damsel.streams, "a cloud of damselfish hovers over its coral");
        foreach (var kind in FishKind.All) Assert.IsFalse(kind.streams && kind.hunter, $"{kind.name}: a pack follows its own middle");
    }

    [Test]
    public void ASwimmerIsFledFromThreeMetres()
    {
        var kind = FishKind.Bait;
        Vector3[] at = new Vector3[kind.count], going = new Vector3[kind.count];
        var none = new List<Vector3>();
        var middle = new Vector3(0f, -3f, 0f);
        float NearestAfter(bool inWater)
        {
            var school = new Schooling(kind);
            school.Place(at, going, middle, Vector3.forward, 0f, Bed);
            var swimmer = middle + Vector3.right * 1.5f;
            for (int k = 0; k < 60; k++) school.Swim(at, going, middle, 0f, Bed, none, inWater, swimmer, 1f / 60f);
            Assert.AreEqual(0f, school.Alarm, "a swimmer is not a hunter: the school does not close up and rise");
            return at.Min(p => (p - swimmer).magnitude);
        }
        float calm = NearestAfter(false), fled = NearestAfter(true);
        Assert.Greater(fled, calm + 1f);
    }

    [Test]
    public void TheGridFindsTheTrueNearest()
    {
        const int Fish = 90, Most = Schooling.Neighbours;
        var at = new Vector3[Fish];
        var grid = new SchoolGrid(Most);
        for (int round = 0; round < 12; round++)
        {
            float wide = round < 6 ? 0.4f + round : 200f * round;
            for (int i = 0; i < Fish; i++) at[i] = new Vector3(Seeded.Shoal(round, i, 1) - 0.5f, Seeded.Shoal(round, i, 2) * 0.4f, Seeded.Shoal(round, i, 3) - 0.5f) * wide + new Vector3(91000f, 0f, -4000f) * (round & 1);
            grid.Sort(at, Fish, 0.6f);
            for (int i = 0; i < Fish; i++)
            {
                var truth = Enumerable.Range(0, Fish).Where(j => j != i).Select(j => (at[j] - at[i]).sqrMagnitude).OrderBy(d => d).Take(Most).ToArray();
                foreach (float within in new[] { float.MaxValue, truth[Most - 1] * 1.0001f + 1e-6f })
                {
                    grid.Nearest(at[i], i, within);
                    Assert.AreEqual(Most, grid.Found);
                    for (int k = 0; k < Most; k++) Assert.AreEqual(truth[k], (at[grid[k]] - at[i]).sqrMagnitude, 1e-5f * Mathf.Max(1f, truth[k]), $"round {round}, fish {i}, its {k + 1}th nearest");
                }
            }
        }
    }

    [Test]
    public void ThreeSchoolsStepWithNoGarbage()
    {
        var kinds = new[] { FishKind.Bait, FishKind.Bait, FishKind.Reef };
        var schools = kinds.Select(k => (school: new Schooling(k), at: new Vector3[k.count], going: new Vector3[k.count])).ToArray();
        var none = new List<Vector3>();
        foreach (var s in schools) s.school.Place(s.at, s.going, new Vector3(0f, -4f, 0f), Vector3.forward, 0f, Bed);
        int frame = 0;
        void Step()
        {
            var middle = new Vector3(++frame * 0.004f, -4f, 0f);
            foreach (var s in schools) s.school.Swim(s.at, s.going, middle, 0f, Bed, none, false, default, 1f / 60f);
        }
        for (int k = 0; k < 600; k++) Step();
        long before = System.GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 600; k++) Step();
        long after = System.GC.GetAllocatedBytesForCurrentThread();
        Assert.AreEqual(before, after, "no garbage");
    }
}
