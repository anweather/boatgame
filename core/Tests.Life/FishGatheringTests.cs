using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// The open sea's fish gather along a current's line of foam (#1619): a run along it passes three times or more the fishing grounds and the schools of an open run, the sea holds as many in all as spread evenly, an island's own waters are left as they were, and the same seed gives the same fish from wherever and on whatever thread they are looked for. Experiment #1323's sea with the made islands in it, and its charts: `dotnet run -c Release --project core/Experiments/E1323 -- <folder> built`.
public class FishGatheringTests
{
    const float Foam = FishGathering.FoamLine, Open = 5000f, Past = 100f;
    static readonly string[] OpenFish = { "flying fish", "skipjack", "tuna" };
    static readonly Vector2 Lo = new(15000f, -9000f), Hi = new(35000f, 11000f);

    sealed class Even : IFishingWater
    {
        readonly PlanWater water;

        public Even(PlanWater water) => this.water = water;

        public float Bed(Vector2 xz) => water.Bed(xz);

        public IReadOnlyList<string> Fish(Vector2 xz) => water.Fish(xz);

        public float Gathering(Vector2 xz) => 1f;
    }

    static PlanWater Water(int seed) => new(seed, Biomes.Find("palms").fish, OpenFish);

    static IEnumerable<Vector2> Line(int seed, float off, float step)
    {
        var belts = new WindBelts(seed);
        int band = belts.Band((Lo + Hi) * 0.5f);
        for (float x = Lo.x; x <= Hi.x; x += step) yield return new Vector2(x, belts.offset + belts.Edge(x) + (band + 0.5f) * belts.width + off);
    }

    static int GroundsPassed(FishingGrounds grounds, float off)
    {
        var near = new List<LineShoal>();
        var met = new HashSet<LineShoal>();
        foreach (var at in Line(grounds.seed, off, 50f))
        {
            grounds.Near(at, Past, near);
            met.UnionWith(near);
        }
        return met.Count;
    }

    static int SchoolsPassed(int seed, float off)
    {
        var near = new List<Shoal>();
        var islands = new List<IslandPlan>();
        var met = new HashSet<int>();
        foreach (var at in Line(seed, off, 50f))
        {
            Shoal.Near(seed, at, Past, near, islands);
            met.UnionWith(near.Where(s => s.kind == FishKind.Bait && s.bed <= -200f && (Flat(s) - at).magnitude <= Past).Select(s => s.seed));
        }
        return met.Count;
    }

    static Vector2 Flat(Shoal s) => new(s.home.x, s.home.z);

    [Test]
    public void ARunAlongTheFoamPassesThreeTimesTheFishOfAnOpenRun()
    {
        int foamGrounds = 0, openGrounds = 0, foamSchools = 0, openSchools = 0;
        var said = new object();
        Parallel.ForEach(new[] { 1, 2, 3, 4, 5, 6 }, seed =>
        {
            var grounds = new FishingGrounds(seed, Water(seed));
            int fg = GroundsPassed(grounds, Foam), og = GroundsPassed(grounds, Open), fs = SchoolsPassed(seed, Foam) + SchoolsPassed(seed, -Foam), os = SchoolsPassed(seed, Open) + SchoolsPassed(seed, -Open);
            lock (said)
            {
                foamGrounds += fg;
                openGrounds += og;
                foamSchools += fs;
                openSchools += os;
            }
        });
        TestContext.Out?.WriteLine($"20 km runs in six worlds: along the foam {foamGrounds} fishing grounds and {foamSchools} schools, in the open {openGrounds} and {openSchools}: {foamGrounds / (float)openGrounds:0.0} and {foamSchools / (float)openSchools:0.0} times");
        Assert.Greater(foamGrounds, 3 * openGrounds);
        Assert.Greater(foamSchools, 3 * openSchools);
        Assert.Greater(openSchools, 60, "the open sea is thinner, not empty");
    }

    [Test]
    public void TheSeaHoldsAsManyFishInAll()
    {
        int was = 0, are = 0, farWas = 0, farAre = 0;
        var said = new object();
        const float cell = FishingGrounds.Cell;
        Parallel.For(1, 7, seed =>
        {
            FishingGrounds before = new(seed, new Even(Water(seed))), now = new(seed, Water(seed));
            var water = Water(seed);
            float belt = new WindBelts(seed).width;
            int w = 0, n = 0, fw = 0, fn = 0;
            for (int j = Mathf.RoundToInt(Lo.y / cell); j < (Lo.y + belt) / cell; j++)
                for (int i = Mathf.RoundToInt(Lo.x / cell); i < Hi.x / cell; i++)
                {
                    var middle = new Vector2(i + 0.5f, j + 0.5f) * cell;
                    if (water.InIslandWaters(middle)) continue;
                    LineShoal a = before.In(i, j), b = now.In(i, j);
                    bool far = FishGathering.Of(seed, middle).Rich(middle) < 0.05f;
                    if (a != null) { w++; if (far) fw++; }
                    if (b != null) { n++; if (far) fn++; }
                }
            lock (said)
            {
                was += w;
                are += n;
                farWas += fw;
                farAre += fn;
            }
        });
        TestContext.Out?.WriteLine($"fishing grounds in the open sea a belt deep and 20 km long in six worlds: {was} spread evenly, {are} gathered; far from every gathering place {farWas} and {farAre}");
        Assert.AreEqual(1f, are / (float)was, 0.015f);
        Assert.AreEqual(0.8f, farAre / (float)farWas, 0.03f);
    }

    [Test]
    public void TheSchoolsInPlayAreAsManyInAll()
    {
        float area = 0f;
        int schools = 0;
        var said = new object();
        Parallel.For(1, 13, seed =>
        {
            var near = new List<Shoal>();
            var islands = new List<IslandPlan>();
            var met = new HashSet<int>();
            var water = Water(seed);
            int open = 0;
            const float tile = 250f;
            for (float y = Lo.y + tile * 0.5f; y < Hi.y; y += tile)
                for (float x = Lo.x + tile * 0.5f; x < Hi.x; x += tile)
                {
                    var at = new Vector2(x, y);
                    if (!water.InIslandWaters(at)) open++;
                    Shoal.Near(seed, at, tile * 0.71f, near, islands);
                    foreach (var s in near)
                        if (s.kind == FishKind.Bait && s.bed <= -200f && s.home.x >= Lo.x && s.home.x < Hi.x && s.home.z >= Lo.y && s.home.z < Hi.y && !water.InIslandWaters(Flat(s))) met.Add(s.seed);
                }
            lock (said)
            {
                area += open * tile * tile;
                schools += met.Count;
            }
        });
        float even = Shoal.Held * area / (Shoal.Square * Shoal.Square);
        TestContext.Out?.WriteLine($"twelve worlds: {schools} schools in {area / 1e6f:0} km² of open sea, {even:0} if spread evenly as before");
        Assert.AreEqual(1f, schools / even, 0.05f);
    }

    [Test]
    public void AnIslandsOwnWatersAreAsTheyWere()
    {
        const int Seed = 1;
        var home = IslandPlan.Home(Seed);
        FishingGrounds before = new(Seed, new Even(Water(Seed))), now = new(Seed, Water(Seed));
        var water = Water(Seed);
        int held = 0;
        for (float x = -home.half - 350f; x < home.half + 350f; x += FishingGrounds.Cell)
            for (float y = -home.half - 350f; y < home.half + 350f; y += FishingGrounds.Cell)
            {
                var at = home.centre + new Vector2(x, y);
                int i = Mathf.FloorToInt(at.x / FishingGrounds.Cell), j = Mathf.FloorToInt(at.y / FishingGrounds.Cell);
                if (new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one }.Any(c => !water.InIslandWaters((new Vector2(i, j) + c) * FishingGrounds.Cell))) continue;
                LineShoal a = before.In(i, j), b = now.In(i, j);
                Assert.AreEqual(a?.kind, b?.kind);
                Assert.AreEqual(a?.at, b?.at);
                if (a != null) held++;
            }
        Assert.Greater(held, 50);

        var schools = new List<Shoal>();
        var islands = new List<IslandPlan>();
        Shoal.Near(Seed, home.centre, home.half + 300f, schools, islands);
        var there = schools.Where(s => s.kind == FishKind.Bait && s.bed <= -200f && PlanWater.Inside(islands, Flat(s))).Select(s => Flat(s)).ToList();
        for (int j = -4; j <= 4; j++)
            for (int i = -4; i <= 4; i++)
            {
                int cell = Seed * 7919 + i * 92821 + j * 68917;
                var at = new Vector2((i + 0.15f + 0.7f * Seeded.Shoal(cell, 2)) * 420f, (j + 0.15f + 0.7f * Seeded.Shoal(cell, 3)) * 420f);
                if (Seeded.Shoal(cell, 1) > 0.34f || (at - home.centre).magnitude > home.half + 300f) continue;
                if (!PlanWater.Inside(islands, at) || islands.Any(p => (p.centre - at).magnitude < p.half + 60f)) continue;
                Assert.IsTrue(there.Remove(at), $"the school at {at} is where it was");
            }
        Assert.IsTrue(there.All(at => (at - home.centre).magnitude > home.half + 270f), "and no other is there");
    }

    [Test]
    public void TheOpenSeasPacksStrikeNoFasterThanJacksSwim()
    {
        const int Seed = 1;
        var near = new List<Shoal>();
        var packs = new HashSet<int>();
        int tooFast = 0;
        foreach (var at in Line(Seed, Foam, 400f))
        {
            Shoal.Near(Seed, at, 300f, near, new List<IslandPlan>());
            foreach (var pack in near.Where(s => s.kind == FishKind.Jack && s.bed <= -200f))
            {
                if (!packs.Add(pack.seed)) continue;
                for (double t = 0; t < 400; t += 0.5)
                    if ((pack.PackMiddle(t + 0.5, near) - pack.PackMiddle(t, near)).magnitude / 0.5f >= FishKind.Jack.burst * 1.5f)
                    {
                        tooFast++;
                        break;
                    }
            }
        }
        TestContext.Out?.WriteLine($"{tooFast} of {packs.Count} open-sea packs along the foam have a strike faster than jacks swim (a pack waiting right by its school turns about it)");
        Assert.Greater(packs.Count, 15);
        Assert.LessOrEqual(tooFast, packs.Count / 10);
    }

    [Test, Category("Smoke")]
    public void ASchoolIsTheSameFromWhereverAndOnWhateverThreadItIsLookedFor()
    {
        const int Seed = 3;
        var foam = Line(Seed, Foam, 400f).Take(20).ToArray();
        Dictionary<int, Vector3> Seen(Vector2 off, float within)
        {
            var all = new Dictionary<int, Vector3>();
            var near = new List<Shoal>();
            foreach (var at in foam)
            {
                Shoal.Near(Seed, at + off, within, near, new List<IslandPlan>());
                foreach (var s in near)
                    if ((Flat(s) - at).magnitude <= 120f) all[s.seed] = s.home;
            }
            return all;
        }
        var here = Seen(Vector2.zero, 120f);
        Assert.Greater(here.Count, 5);
        CollectionAssert.AreEquivalent(here, Seen(new Vector2(260f, -190f), 450f));
        Task.WaitAll(Enumerable.Range(0, 4).Select(k => Task.Run(() => CollectionAssert.AreEquivalent(here, Seen(new Vector2(-300f * k, 900f * k), 120f + 950f * k)))).ToArray());
    }
}
