// What one finds where the view pointed (D36, -trails-to-views; Finds, FoundThings, TrailFinds, FindsKnown, FarLampsLaid): something for every kind of goal, to use, to give and to know; the same on every machine and seldom the same as the last; taken once and never grown back, by a list every machine and every save has; lying on what it lies on and not in it or over it; what it tells never what the crew has; and the lamps of far homes one draw, none by day, the same lamp near and far.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class WhatOneFindsTests
{
    static List<PlacedIsland> placed;
    static WorldSites sites;

    [OneTimeSetUp]
    public void Laid()
    {
        placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        sites = WorldSites.Make(1, placed);
    }

    static FlaxPull Pulled(long island, int stand, double at) => new() { island = island, stand = stand, at = at };

    [Test]
    public void EveryPlaceHasSomethingToUseToGiveAndToKnow()
    {
        foreach (var place in new[] { FindPlace.Raft, FindPlace.Canoe, FindPlace.Isle, FindPlace.Homes })
            CollectionAssert.AreEquivalent(new[] { FindSort.Use, FindSort.Give, FindSort.Know }, Finds.At(place).Select(f => Finds.Of(f).sort), place.ToString());
        Assert.AreEqual(Finds.All.Length, Finds.All.Select(f => f.find).Distinct().Count());
        foreach (var f in Finds.All)
        {
            Assert.AreEqual(f.sort == FindSort.Give || f.find == Find.MarusSail, f.to != null, f.what);
            Assert.DoesNotThrow(() => FoundThings.KindOf(f.find));
        }
    }

    [Test]
    public void WhoeverItWasForIsOnTheNearIsleAndSaysNoMoreThanTwoShortSentences()
    {
        foreach (var f in Finds.All.Where(f => f.to != null))
        {
            Assert.IsTrue(NearVillageFolk.People.Any(p => p.name == f.to), f.to);
            foreach (string said in new[] { f.says, f.again }.Where(x => x != null))
            {
                Assert.LessOrEqual(TalkWords.Sentences(said), 2, said);
                Assert.LessOrEqual(said.Length, 90, said);
            }
        }
        Assert.IsFalse(Finds.Of(Find.MarusSail).TheirsToKeep, "Maru gives it back");
    }

    static int Left(List<FlaxPull> pulls, long island, int stand, double now) => Haul.Lumps(stand, Flax.Bundles) - pulls.Count(p => p.island == island && p.stand == stand && FoundThings.StillGone(stand, now - p.at, 1200.0));

    [Test]
    public void OneIsTakenOnceAndNeverGrowsBackAndTheFlaxStillDoes()
    {
        const long isle = 77;
        int stand = FoundThings.Stand(Find.CarvedTern, TrailFinds.ByTrail), other = FoundThings.Stand(Find.CarvedTern, TrailFinds.ByShore);
        var pulls = new List<FlaxPull>();
        Assert.AreEqual(1, Left(pulls, isle, stand, 0.0));
        pulls.Add(Pulled(isle, stand, 10.0));
        pulls.Add(Pulled(isle, 3, 10.0));
        Assert.AreEqual(0, Left(pulls, isle, stand, 1e7), "gone for good");
        Assert.AreEqual(1, Left(pulls, isle, other, 1e7), "the one by the landing still lies there");
        Assert.AreEqual(1, Left(pulls, isle + 1, stand, 1e7), "and the next island's");
        Assert.AreEqual(Flax.Bundles - 1, Left(pulls, isle, 3, 100.0));
        Assert.AreEqual(Flax.Bundles, Left(pulls, isle, 3, 1e7));
    }

    [Test]
    public void ItsNumberSaysWhatItIsAndIsNoCoconutsOrResins()
    {
        foreach (var f in Finds.All)
            foreach (int slot in new[] { TrailFinds.ByTrail, TrailFinds.ByShore })
            {
                int stand = FoundThings.Stand(f.find, slot);
                Assert.IsTrue(FoundThings.Known(stand));
                Assert.AreEqual(f.find, FoundThings.FindAt(stand));
                Assert.IsFalse(Haul.IsNut(stand) || Haul.IsResin(stand));
                Assert.IsFalse(FoundThings.IsFind(FoundThings.Given(f.find)), "what was given is no place to take from");
            }
        Assert.IsFalse(FoundThings.Known(FoundThings.Stand((Find)90, 0)), "a number of nothing gives nothing");
        Assert.IsTrue(Haul.IsNut(Haul.NutFirst + 500));
    }

    [Test]
    public void ASaveKeepsWhatWasTakenAndWhatIsCarried()
    {
        var save = new SaveGame();
        save.pulls.Add(Pulled(FoundThings.IslandKey(IslandPlan.NearIsleCentre), FoundThings.Stand(Find.MarusSail, TrailFinds.ByTrail), 321.0));
        save.loose.Add(new LooseSaved { kind = (int)LooseKind.MarusSail, state = LooseSaved.Aboard, at = new Vector3(0.4f, 0.6f, -1f) });
        var back = SaveGame.Parse(new SaveJson().Write(save), new SaveJson(), out _);
        Assert.AreEqual(0, Left(back.pulls, FoundThings.IslandKey(IslandPlan.NearIsleCentre), FoundThings.Stand(Find.MarusSail, TrailFinds.ByTrail), 1e8));
        Assert.AreEqual((int)LooseKind.MarusSail, back.loose.Single().kind);
    }

    [Test]
    public void TheNextIslandSeldomHoldsTheSameAndTwoMachinesDealAlike()
    {
        var had = TrailFinds.Deal(1, placed, sites);
        var again = TrailFinds.DealtOut(1, Enumerable.Reverse(placed).ToList(), sites);
        foreach (var (key, d) in had)
            foreach (var place in new[] { FindPlace.Raft, FindPlace.Canoe, FindPlace.Isle, FindPlace.Homes })
            {
                Assert.AreEqual(d.Of(place), again[key].Of(place));
                Assert.AreEqual(place, Finds.Of(d.Of(place)).place);
            }
        var holding = placed.Where(p => TrailFinds.Holds(p, sites)).ToList();
        int same = holding.Count(p => had[p.key].isle == had[holding.Where(o => o != p).OrderBy(o => World.Distance(o.centre, p.centre)).First().key].isle);
        TestContext.Out?.WriteLine($"{same} of {holding.Count} shores hold what the nearest other holds");
        Assert.Less(same / (float)holding.Count, 0.15f);
        foreach (var find in Finds.At(FindPlace.Isle)) Assert.Greater(holding.Count(p => had[p.key].isle == find), holding.Count / 6, find.ToString());
    }

    [Test]
    public void ItStandsDryByTheLandingOnGentleGround()
    {
        int looked = 0, stood = 0;
        foreach (var p in placed.Where(p => TrailFinds.Holds(p, sites)).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(8))
        {
            var (shape, on) = IslandsKeptInTheCore.Settled(1, p, sites);
            var growth = IslandGrowth.For(shape, on, 1, WorldSites.WeatherFrom(1));
            if (growth.trail.points.Count < 2) continue;
            looked++;
            var left = TrailFinds.Place(1, p.key, Find.Torch, false, growth.trail.landing, growth.Height, null);
            if (left == null) continue;
            stood++;
            Assert.That(growth.Height(left.at), Is.InRange(TrailFinds.Dry, TrailFinds.Highest));
            Assert.LessOrEqual((left.at - growth.trail.landing).magnitude, TrailFinds.FarthestFromLanding + 0.01f);
            var place = TrailLaid.Place(left, growth.Height, 24000);
            Assert.AreEqual(1, place.plan.pieces.Count);
            Assert.Greater(place.solids.Count, 0);
            Assert.Less(place.town.groups.Sum(g => g.Triangles(0)), 6000);
            Assert.That(TrailLaid.Lies(left, growth.Height).at.y - growth.Height(left.at), Is.InRange(0.38f, 0.75f), "on the stone, at a hand's height");
        }
        Assert.GreaterOrEqual(stood, looked - 1);
    }

    static float LowestOf(KitRecipe r) => KitMesh.Of(r).skins.SelectMany(s => s.vertices).Min(v => v.y);

    [Test]
    public void EveryFindHasAShapeThatFitsAHandAndLiesOnItsUnderside()
    {
        foreach (var f in Finds.All)
        {
            var skins = KitMesh.Of(FindPieces.Of(f.find)).skins;
            var all = skins.SelectMany(s => s.vertices).ToList();
            int triangles = skins.Sum(s => s.triangles.Count) / 3;
            Assert.That(triangles, Is.InRange(40, 3000), f.what);
            var kind = FoundThings.KindOf(f.find);
            if (FoundThings.Is(kind)) Assert.AreEqual(FoundThings.Size(kind).length, all.Max(v => v.z) - all.Min(v => v.z), 0.06f, f.what);
            TestContext.Out?.WriteLine($"{f.find} {triangles} triangles, {2f * (FindPieces.Over - LowestOf(FindPieces.Of(f.find))):0.000} thick");
            Assert.AreEqual(-FindPieces.Thick(f.find) * 0.5f, LowestOf(FindPieces.Of(f.find)) - FindPieces.Over, 0.003f, f.what);
        }
    }

    [Test]
    public void WhatOneTellsIsNeverWhatTheCrewHas()
    {
        Vector2 here = new(1000f, 1000f), near = new(6000f, 1000f), next = new(11000f, 1000f), whirl = new(1000f, 9000f);
        var shores = new[] { near, next };
        FindsKnown.Told Of(Find find, bool lived, params Vector2[] has) => FindsKnown.Of(find, here, shores, p => lived && p == next, new[] { whirl }, p => System.Array.IndexOf(has, p) >= 0, _ => false);
        Assert.AreEqual((near, SeenFar.Isle), (Of(Find.MarkedBark, false).at, Of(Find.MarkedBark, false).what));
        Assert.AreEqual(next, Of(Find.MarkedBark, false, near).at);
        Assert.AreEqual((whirl, SeenFar.Whirl), (Of(Find.WarningStick, false).at, Of(Find.WarningStick, false).what));
        Assert.AreEqual((near, SeenFar.Isle), (Of(Find.WarningStick, false, whirl).at, Of(Find.WarningStick, false, whirl).what), "a whirlpool known: a shore instead");
        Assert.AreEqual((next, SeenFar.Smoke), (Of(Find.KnottedWay, true).at, Of(Find.KnottedWay, true).what), "past the shore nobody lives on");
        Assert.AreEqual(near, Of(Find.KnottedWay, false).at, "nobody anywhere: a shore");
        Assert.IsTrue(Of(Find.NameBoard, false).name);
        Assert.IsFalse(Of(Find.Torch, true).any, "a torch tells nothing");
    }

    [Test]
    public void FarLampsAreNoneByDayOneByNightAndHandOverToTheNearOnes()
    {
        var isles = new List<FarLampsLaid.Isle>();
        for (int k = 0; k < 20; k++) isles.Add(new FarLampsLaid.Isle { centre = new Vector2(5000f + 440f * k, 100f * k), half = 300f, lamps = new[] { new Vector3(10f, 3f, 20f) } });
        var at = new List<Vector3>();
        var colours = new List<Color>();
        Assert.AreEqual(0, FarLampsLaid.Lay(isles, Vector2.zero, 4400f, 500f, _ => 12f, Color.white, at, colours));
        Assert.AreEqual(20, FarLampsLaid.Lay(isles, Vector2.zero, 4400f, 500f, _ => 22f, Color.white, at, colours));
        Assert.AreEqual(80, at.Count);
        Assert.AreEqual(at.Count, colours.Count);
        Assert.AreEqual(1f, FarLampsLaid.Shown(4400f, 300f, 4400f, 500f));
        Assert.AreEqual(0f, FarLampsLaid.Shown(3900f, 300f, 4400f, 500f), "the near drawing has it");
        Assert.AreEqual(0.5f, FarLampsLaid.Shown(4150f, 300f, 4400f, 500f), 1e-4f);
        Assert.AreEqual(0f, FarLampsLaid.Shown(15000f, 300f, 4400f, 500f));
        var clock = System.Diagnostics.Stopwatch.StartNew();
        for (int k = 0; k < 2000; k++) FarLampsLaid.Lay(isles, Vector2.zero, 4400f, 500f, _ => 22f, Color.white, at, colours);
        TestContext.Out?.WriteLine($"twenty lamps laid in {clock.Elapsed.TotalMilliseconds / 2000.0 * 1000.0:0.0} microseconds, once a second");
    }

    [Test]
    public void ALandingsLampIsTheOneTheMadePlaceHasAndTheIslandHidesItFromBehind()
    {
        int looked = 0;
        foreach (var p in placed.Where(p => sites.GrantOf(p) != SiteGrant.City).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(30))
        {
            if (looked >= 3) break;
            var (shape, on) = IslandsKeptInTheCore.Settled(1, p, sites);
            if (LitHomes.Of(1, p, sites, shape, on) is not { } lit) continue;
            var home = IslandHomes.On(1, p, sites, shape, on).First();
            var laid = HomesMaker.Lay(home);
            if (laid.faults.Count > 0) continue;
            looked++;
            var lamp = new Vector2(lit.lamps[0].x, lit.lamps[0].z);
            Assert.Less((laid.landing + IslandHomeGround.CornerOf(shape) - lamp).magnitude, 26f, home.Said);
            int shows = Enumerable.Range(0, 72).Count(k => lit.ShowsTo(0, lamp + IslandShape.Compass(5f * k) * 9000f, 25f));
            TestContext.Out?.WriteLine($"{home.Said}: its lamp {lit.lamps[0].y:0.0} m up is seen over {shows * 5} degrees of the sea");
            Assert.That(shows, Is.InRange(18, 71));
        }
        Assert.Greater(looked, 0);
    }
}
