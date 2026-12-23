// Hill lakes, their streams and the springs (#1593): the ten islands of experiment #1119 have its seven lakes, flat, held by their banks and each with a stream from its lip to the sea, none under a site, a way or a landing; the ten of #1316 have a spring in no crest with 1% of the land draining to it; and the wet, high islands of seeds 1 to 20 are as fit as before and the same made twice.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class HillWaterTests
{
    static readonly (string biome, int seed, int lakes)[] Trial =
    {
        ("pines", 34757, 0), ("jungle", 82271, 2), ("pines", 98109, 0), ("jungle", 145623, 0), ("glowmoss", 193137, 0),
        ("palms", 201056, 2), ("jungle", 208975, 3), ("pines", 224813, 0), ("jungle", 272327, 0), ("pines", 288165, 0),
    };

    static readonly (string biome, int seed)[] Sprung =
    {
        ("jungle", 32838), ("moor", 64514), ("cone", 80352), ("thorn", 214975), ("pines", 230813),
        ("moor", 238732), ("dryreef", 317922), ("ashgarden", 341679), ("jungle", 381274), ("pines", 405031),
    };

    static IslandShape Bare(string biome, int seed) => IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(biome), seed), out _);

    static (IslandShape shape, IslandSites sites) Settled(string biome, int seed)
    {
        var shape = Bare(biome, seed);
        return (shape, IslandMaker.Settle(shape, SiteGrant.Own));
    }

    [Test]
    public void TheFloodFindsTheTrialsSevenLakes()
    {
        var found = new List<(float area, float deep)>();
        foreach (var (biome, seed, lakes) in Trial)
        {
            var shape = Bare(biome, seed);
            var flood = new Flood(shape.recipe.Reach, shape.Natural);
            var hollows = HillWater.LakesOf(flood, HillWater.Hollows(flood));
            Assert.AreEqual(lakes, hollows.Count, $"{biome} {seed}");
            found.AddRange(hollows.Select(h => (h.Count * flood.step * flood.step, h.Max(c => flood.filled[c] - flood.ground[c]))));
        }
        Assert.AreEqual(7, found.Count);
        Assert.AreEqual(2197f, found.Min(x => x.area), 1f);
        Assert.AreEqual(6526f, found.Max(x => x.area), 1f);
        Assert.AreEqual(1.7f, found.Min(x => x.deep), 0.05f);
        Assert.AreEqual(3.4f, found.Max(x => x.deep), 0.05f);
    }

    [Test]
    public void EachLakeLiesFlatInItsBanksAndRunsToTheSea()
    {
        var lakes = Trial.Where(x => x.lakes > 0).AsParallel().Select(x => (x, made: Settled(x.biome, x.seed))).ToList();
        foreach (var (x, (shape, sites)) in lakes)
        {
            Assert.AreEqual(x.lakes, shape.Water.lakes.Count, $"{x.biome} {x.seed}");
            Assert.AreEqual("", string.Join("; ", Faults(shape, sites)), $"{x.biome} {x.seed}");
            foreach (var l in shape.Water.lakes) TestContext.Out?.WriteLine($"{x.biome} {x.seed}: {l.area:0} m2, {l.deepest:0.0} m deep, {l.surface:0.0} m up");
        }
    }

    [Test]
    public void ALakeKeepsItsBedBesideItsWater()
    {
        var shape = Bare("jungle", 208975);
        HillWater.Lay(shape, true);
        foreach (var l in shape.Water.lakes)
        {
            float deepest = 0f;
            foreach (var p in Round(l))
                if (l.Off(p) == 0f) deepest = Mathf.Max(deepest, shape.Height(p) - shape.LakeBed(p));
            Assert.AreEqual(l.deepest, deepest, 0.01f);
        }
    }

    [Test]
    public void ASettledLakeIsKeptAndReadBackTheSame()
    {
        var (shape, _) = Settled("jungle", 82271);
        var back = (IslandShape)KeptGraph.Read(KeptGraph.Write(shape));
        Assert.AreEqual(2, back.Water.lakes.Count);
        foreach (var p in Round(shape.Water.lakes[0]))
        {
            Assert.AreEqual(shape.Height(p), back.Height(p));
            Assert.AreEqual(shape.GroundAt(p), back.GroundAt(p));
        }
    }

    [Test]
    public void ADryOrLowIslandAndACitysHaveNoHillLake()
    {
        var dry = Bare("ashgarden", 341679);
        HillWater.Lay(dry, true);
        Assert.AreEqual(0, dry.Water.lakes.Count);
        var city = Bare("jungle", 208975);
        HillWater.Lay(city, false);
        Assert.AreEqual(0, city.Water.lakes.Count);
        Assert.AreEqual(city.Dry(Vector2.zero), city.Height(Vector2.zero));
    }

    [Test]
    public void ASpringRisesInNoCrestWithAHundredthOfTheLandDrainingToIt()
    {
        var made = Sprung.AsParallel().AsOrdered().Select(x => (x, made: Settled(x.biome, x.seed))).ToList();
        int springs = 0;
        foreach (var (x, (shape, sites)) in made)
        {
            var flood = new Flood(shape.recipe.Reach, shape.Dry);
            var first = shape.Water.Springs(shape)[0];
            var spring = sites.sites.Find(s => s.type.id == SiteTypes.Spring);
            if (spring != null) springs++;
            foreach (var at in spring == null ? new[] { first } : new[] { first, spring.at })
            {
                Assert.LessOrEqual(HillWater.OverIts(shape, at), 0f, $"{x.biome} {x.seed} stands on no crest");
                Assert.GreaterOrEqual(shape.Water.DrainedTo(flood, at), flood.Land * HillWater.HeadShare, $"{x.biome} {x.seed} is fed");
            }
        }
        Assert.AreEqual(9, springs);
    }

    [Test, Category("Long")]
    public void TheWetHighIslandsOfTwentySeedsAreFitAndHoldTheirWater()
    {
        var islands = new List<(int seed, PlacedIsland p, SiteGrant grant)>();
        for (int seed = 1; seed <= 20; seed++)
        {
            var all = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var world = WorldSites.Make(seed, all);
            foreach (var p in all)
                if (HillWater.Wants(p.recipe) && world.GrantOf(p) != SiteGrant.City) islands.Add((seed, p, world.GrantOf(p)));
        }
        var wrong = new List<string>();
        int lakes = 0;
        Parallel.ForEach(islands, x =>
        {
            var shape = IslandMaker.Fitted(x.p.recipe, out _);
            bool fit = IslandCheck.Fit(shape);
            var faults = Faults(shape, IslandMaker.Settle(shape, x.grant));
            if (fit && !IslandCheck.Fit(shape)) faults.Add("no longer fit");
            lock (wrong)
            {
                if (shape.Water.lakes.Count > 0) lakes++;
                if (faults.Count > 0) wrong.Add($"seed {x.seed} island {x.p.key}: {string.Join("; ", faults)}");
            }
        });
        TestContext.Out?.WriteLine($"{lakes} of {islands.Count} wet, high islands have a hill lake");
        Assert.AreEqual("", string.Join("\n", wrong));
        Assert.That(lakes / (float)islands.Count, Is.InRange(0.2f, 0.4f));
    }

    [Test]
    public void TheSameIslandHasTheSameWaterTwice()
    {
        var (a, first) = Settled("palms", 201056);
        var (b, second) = Settled("palms", 201056);
        Assert.AreEqual(first.sites.Select(s => (s.type.id, s.at)), second.sites.Select(s => (s.type.id, s.at)));
        float reach = a.recipe.Reach;
        for (int k = 0; k < 4000; k++)
        {
            var p = new Vector2(-reach + k % 64 * reach / 32f, -reach + k / 64 * reach / 32f);
            Assert.AreEqual(a.Height(p), b.Height(p));
        }
    }

    static IEnumerable<Vector2> Round(HillLake lake)
    {
        const float Far = 260f;
        for (float y = -Far; y <= Far; y += HillLake.Fine)
            for (float x = -Far; x <= Far; x += HillLake.Fine) yield return lake.lip + new Vector2(x, y);
    }

    static List<string> Faults(IslandShape shape, IslandSites sites)
    {
        var faults = new List<string>();
        var water = shape.Water;
        foreach (var s in sites.sites)
            if (s.type.need != SiteNeed.Lake && s.type.work != SiteWork.Gorge && water.Within(s.at, s.type.radius * 0.99f)) faults.Add($"a lake under the {s.type.id}");
        foreach (var w in shape.ways)
            if (w.points.Exists(q => water.Within(new Vector2(q.x, q.z), w.halfWidth))) faults.Add($"a {w.kind} through a lake");
        foreach (var l in IslandCheck.Landings(shape))
            if (water.Within(l.shore, HillWater.LandingClear)) faults.Add("a lake at a landing");
        foreach (var l in water.lakes)
        {
            foreach (var p in Round(l))
            {
                float off = l.Off(p), h = shape.Height(p);
                if (off == 0f && shape.LakeOn(p) == l && (h != l.surface || shape.GroundAt(p) != IslandGround.Lake)) faults.Add($"not flat at {p}");
                if (off > 0f && off < HillLake.Fine * 1.5f && (p - l.lip).magnitude > 6f && h < l.surface - 0.05f) faults.Add($"its bank low at {p}");
            }
            if (!Runs(shape, l)) faults.Add("no stream from its lip to the sea");
        }
        return faults;
    }

    static bool Runs(IslandShape shape, HillLake lake)
    {
        var at = lake.lip;
        HillLake last = lake;
        var been = new HashSet<RiverPlace>();
        while (true)
        {
            var here = shape.rivers.SelectMany(r => r.plan.river.Select((q, k) => new RiverPlace(r, k))).FirstOrDefault(r => (r.Point.at - at).magnitude < 0.1f && !been.Contains(r) && r.k < r.work.plan.river.Count - 1);
            if (here.work == null) return false;
            for (int k = here.k; k < here.work.plan.river.Count; k++)
            {
                been.Add(new RiverPlace(here.work, k));
                if (k > here.k && here.work.plan.river[k].bed > here.work.plan.river[k - 1].bed) return false;
            }
            at = here.work.plan.river[here.work.plan.river.Count - 1].at;
            if (shape.Dry(at) <= IslandShape.LandFloor + 0.05f) return true;
            var into = shape.LakeOn(at);
            if (into == null || into == last) continue;
            last = into;
            at = into.lip;
        }
    }

    readonly struct RiverPlace
    {
        public readonly RiverWork work;
        public readonly int k;

        public RiverPlace(RiverWork work, int k)
        {
            this.work = work;
            this.k = k;
        }

        public RiverPoint Point => work.plan.river[k];
    }
}
