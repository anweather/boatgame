// The flat stones to sit on (#638, HomeVillageStones), on the village as it was and as made, on the game's grown home island: three by the fire and some on the beach by the dock, the same twice; each top flat, a seat's height over the ground all round and its foot in it; none in the water, in a way, a house, a thing or anything standing, none under a palm or a rock; its drawn shape reaches from its top into the ground; and each sat on by an empty hand from where one stands before it, facing the fire or the sea.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class SeatStonesTests
{
    static readonly Dictionary<(int, bool), (IslandPlan island, HomeVillagePlan plan)> kept = new();

    static (IslandPlan island, HomeVillagePlan plan) Laid(int seed, bool made)
    {
        if (!kept.TryGetValue((seed, made), out var k))
        {
            var island = new IslandWorld().Home(seed);
            kept[(seed, made)] = k = (island, HomeVillage.Lay(HomeVillageLaid.Site(island), made ? HomeVillageLayout.Made : HomeVillageLayout.Home));
        }
        return k;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static IEnumerable<Vector2> Rim(SeatStone s, float grow = 1f)
    {
        var side = Quaternion.Euler(0f, s.facing + 90f, 0f) * Vector3.forward;
        for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.PI / 12f;
            yield return Flat(s.top + side * (Mathf.Cos(a) * s.across * grow) + s.Way * (Mathf.Sin(a) * s.along * grow));
        }
    }

    static readonly object[] Villages = { new object[] { 1, false }, new object[] { 1, true }, new object[] { 2, false }, new object[] { 3, false }, new object[] { 2, true }, new object[] { 3, true } };

    [TestCaseSource(nameof(Villages))]
    public void SomeLieByTheFireAndSomeOnTheBeachDryAndASeatHigh(int seed, bool made)
    {
        var (_, plan) = Laid(seed, made);
        var stones = HomeVillageStones.Of(plan);
        foreach (var s in stones)
        {
            var l = plan.site.Local(Flat(s.top));
            TestContext.Out?.WriteLine($"seed {seed}{(made ? " made" : "")}: {(s.byTheFire ? "by the fire" : "on the beach")} at u {l.x:0.0} v {l.y:0.0}, ground {plan.Ground(Flat(s.top)):0.00}, top {s.top.y:0.00}, {Rim(s).Min(p => s.top.y - plan.Ground(p)):0.00} to {Rim(s).Max(p => s.top.y - plan.Ground(p)):0.00} m high");
        }
        Assert.AreEqual(HomeVillageStones.ByTheFire, stones.Count(s => s.byTheFire));
        Assert.GreaterOrEqual(stones.Count(s => !s.byTheFire), 2);
        foreach (var s in stones)
        {
            foreach (var p in Rim(s))
            {
                float ground = plan.Ground(p);
                Assert.Greater(ground, LandLook.HighWaterHighest, "dry");
                Assert.That(s.top.y - ground, Is.InRange(0.3f, 0.55f), "not half buried, nor a step up");
                Assert.Greater(ground, s.top.y - s.foot, "its foot is in the ground");
            }
            var to = s.byTheFire ? plan.site.middle - Flat(s.top) : plan.site.toSea;
            Assert.Greater(Vector2.Dot(Flat(s.Way), to.normalized), 0.99f);
        }
        var again = HomeVillageStones.Of(HomeVillage.Lay(plan.site, plan.layout));
        Assert.AreEqual(stones.Select(s => s.top), again.Select(s => s.top), "the same twice");
    }

    [TestCaseSource(nameof(Villages))]
    public void NoneIsInAWayNorInAnythingThatStands(int seed, bool made)
    {
        var (island, plan) = Laid(seed, made);
        var stands = HomeVillageStones.Stands(plan);
        if (made) Assert.Greater(stands.Count, 1000);
        foreach (var s in HomeVillageStones.Of(plan))
        {
            foreach (var p in Rim(s))
            {
                foreach (var w in plan.ways) Assert.Greater(w.Distance(p), w.wide * 0.5f + 0.2f, w.name);
                foreach (var h in plan.huts) Assert.Greater(h.Outside(p), 0.5f, h.name);
                foreach (var t in plan.things.Where(t => !t.inside)) Assert.Greater(t.Past(p), 0.2f, t.ToString());
                foreach (var b in plan.shore) Assert.Greater(b.Outside(p), 0.2f, b.name);
                foreach (var x in stands) Assert.Greater((Flat(x) - p).magnitude, 0.2f, "clear of what stands");
                foreach (var way in plan.site.keptWays)
                    for (int i = 1; i < way.Length; i++) Assert.Greater(HomeWay.Segment(p, way[i - 1], way[i]), 0.9f, "off the hill path");
            }
            if (made)
                foreach (var hour in new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk })
                    foreach (var f in HomeVillageFolk.At(hour)) Assert.Greater((plan.site.At(f.at.x, f.at.y) - Flat(s.top)).magnitude, s.Reach + 0.25f, f.what);
        }
    }

    [Test]
    public void NothingTheIslandGrowsOrLaysStandsInOne([Values(1, 2)] int seed, [Values] bool made)
    {
        var was = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, HomeVillageLaid.Made);
        try
        {
            HomeVillageLaid.Made = made;
            HomeVillageLaid.Fill();
            var plan = IslandPlan.MakeHome(seed);
            var stones = HomeVillageStones.Of(HomeVillageLaid.PlanOf(plan));
            Assert.IsNotEmpty(stones);
            var heights = BeachPlants.Heights(plan, out int n, out float step);
            var palms = PalmGroves.Place(plan, seed);
            var stems = palms.Select(p => p.Foot).ToList();
            var rocks = IslandRocks.Build(new IslandOptions(), plan, heights, n, step, stems);
            var fallen = FallenPalms.Place(plan, palms, heights, n, step);
            stems.AddRange(fallen.Select(f => f.Middle));
            var beach = BeachPlants.Build(new IslandOptions(), plan, heights, n, step, stems);
            var things = new List<(string what, Vector2 at, float reach)>();
            things.AddRange(palms.Select(p => ("a palm", p.Foot, 0.3f)));
            things.AddRange(rocks.rocks.Select(r => ("a rock", new Vector2(r.at.x, r.at.z), 0.5f * Mathf.Max(r.size.x, r.size.z))));
            things.AddRange(fallen.Select(f => ("a fallen palm", f.Middle, 1f)));
            things.AddRange(beach.Select(b => ($"{b.kind}", new Vector2(b.at.x, b.at.z), 0.2f)));
            Assert.Greater(things.Count, 500);
            var bad = new List<string>();
            foreach (var s in stones)
                foreach (var (what, at, reach) in things)
                    if ((at + plan.centre - Flat(s.top)).magnitude < s.Reach + reach) bad.Add($"{what} in the stone {(s.byTheFire ? "by the fire" : "on the beach")} at {plan.village - Flat(s.top)}");
            Assert.IsEmpty(bad);
        }
        finally
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, HomeVillageLaid.Made) = was;
        }
    }

    [Test]
    public void AnEmptyHandTakesEachFromWhereOneStandsBeforeIt([Values] bool made)
    {
        var (_, plan) = Laid(1, made);
        var stones = HomeVillageStones.Of(plan);
        var places = stones.Select(RestingPlaces.OnStone).ToList();
        for (int i = 0; i < places.Count; i++)
        {
            var s = stones[i];
            var stand = Flat(s.top) + Flat(s.Way) * 1.1f;
            var eye = new Vector3(stand.x, plan.Ground(stand) + 1.6f, stand.y);
            Assert.IsTrue(RestingPlaces.Meets(places, eye, s.top - eye, null, out var seat));
            Assert.AreEqual(i, seat.place);
            Assert.AreEqual(Rest.Pose.Sitting, seat.pose);
            Assert.IsTrue(seat.edge, "the legs over its front");
            Assert.AreEqual(s.facing, seat.facing);
            Assert.AreEqual(s.top.y, seat.at.y);
            Assert.Less((Flat(seat.at) - Flat(s.top)).magnitude, s.along * 0.6f, "on its flat top");
        }
    }

    sealed class Homes : IVillageHomes
    {
        public IReadOnlyList<SeatStone> stones;
        public IReadOnlyList<HutPlan.Hut> Huts(int seed) => null;
        public IReadOnlyList<VillageRoom> Rooms(int seed) => null;
        public IReadOnlyList<SeatStone> Stones(int seed) => stones;
        public bool CoversTheLoom => false;
        public bool InPlaceOfTheOld => false;
        public BonfireLight Bonfire => BonfireLight.TightPool;
    }

    [Test]
    public void TheVillagesRestingPlacesHoldThem()
    {
        var was = VillageHomes.Laid;
        try
        {
            VillageHomes.Laid = null;
            int before = RestingPlaces.Of(1).Count;
            var stones = HomeVillageStones.Of(Laid(1, false).plan);
            VillageHomes.Laid = new Homes { stones = stones };
            var places = RestingPlaces.Of(1);
            Assert.AreEqual(before + stones.Count, places.Count);
            Assert.AreEqual(stones.Count, places.Count(p => p.kind == RestingPlaces.Kind.Stone));
        }
        finally { VillageHomes.Laid = was; }
    }

    [Test]
    public void ItsShapeIsFlatOnTopAndReachesIntoTheGround()
    {
        var s = HomeVillageStones.Of(Laid(1, false).plan)[0];
        var r = new KitRecipe("plain", "stones to sit on", BuildingRole.Street, true, 1f, 1f, 638);
        HomeVillageStones.Make(r, s);
        var points = r.grown.SelectMany(g => g.vertices).ToList();
        Assert.AreEqual(s.top.y, points.Max(p => p.y), 1e-4f);
        Assert.AreEqual(s.top.y - s.foot, points.Min(p => p.y), 1e-4f);
        Assert.IsTrue(points.All(p => (Flat(p) - Flat(s.top)).magnitude <= s.Reach + 1e-3f));
        Assert.Greater(points.Where(p => p.y > s.top.y - 1e-3f).Max(p => (Flat(p) - Flat(s.top)).magnitude), 0.55f * s.across, "wide enough to sit on");
        foreach (var g in r.grown)
            for (int t = 0; t < g.triangles.Count; t += 3)
            {
                Vector3 a = g.vertices[g.triangles[t]], b = g.vertices[g.triangles[t + 1]], c = g.vertices[g.triangles[t + 2]];
                if (a.y > s.top.y - 1e-3f && b.y > s.top.y - 1e-3f && c.y > s.top.y - 1e-3f && Vector3.Cross(b - a, c - a).sqrMagnitude > 1e-9f) Assert.Greater(Vector3.Cross(b - a, c - a).y, 0f, "its top faces up");
            }
    }
}
