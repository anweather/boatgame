// The near village as it is made (#1571, D61; its study is on feature/near-village-made): its five homes, its twelve people by name in their households and what each does at three hours; what D61 fixes left where it was; every way and door walked to from the landing, nothing built or laid standing in one from the knee to the brow; every door entered and every home furnished unlike the others; six berths for a crew; the way up lit; the leading line true, the fish under the tern from the middle of the gap and beside it from either stake; no weaver's cloth and no coconut to sell; the round of the isle walked dry; the same village made twice; laid light, half a town's budget wherever one stands.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearVillageMadeTests
{
    const int SightMost = 70000;

    static HomeVillagePlan plan;
    static SettlementPlan made;

    [OneTimeSetUp]
    public void Laid()
    {
        plan = NearIsleGround.Made.Plan;
        made = TestGroundVillages.Plan(NearVillageMade.Key);
    }

    static KitRecipe Made(SettlementBuilding b) => NearVillageKit.Make(b, CottageDress.Below(b, plan.Ground));

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Vector2 At(Vector2 local) => plan.site.At(local.x, local.y);

    [Test]
    public void WhatD61FixesStandsWhereItWas()
    {
        var before = NearIsle.Isle.Village(NearIsleGround.Seed);
        Assert.AreEqual(before.huts.Count, plan.huts.Count);
        for (int i = 0; i < before.huts.Count; i++)
        {
            Assert.AreEqual(before.huts[i].name, plan.huts[i].name);
            Assert.Less((before.huts[i].at + NearIsleGround.Fire - plan.huts[i].at).magnitude, 0.01f, before.huts[i].name);
            Assert.AreEqual(before.huts[i].floor, plan.huts[i].floor, 0.02f, before.huts[i].name);
        }
        for (int i = 0; i < before.pieces.Count; i++) Assert.Less((before.pieces[i].at + NearIsleGround.Fire - plan.pieces[i].at).magnitude, 0.01f, before.pieces[i].name);
        for (int i = 0; i < before.ways.Count; i++) Assert.AreEqual(before.ways[i].name, plan.ways[i].name);
        Assert.IsEmpty(plan.Faults());
        Assert.IsFalse(NearVillageMade.On, "off unless asked for");
        Assert.AreEqual(NearVillage.Settlement(plan).pieces.Count, NearVillageMade.Raised(plan).pieces.Count);
    }

    [Test]
    public void TwelvePeopleByNameEachOfAHome()
    {
        Assert.AreEqual(12, NearVillageFolk.People.Length);
        CollectionAssert.AllItemsAreUnique(NearVillageFolk.People.Select(p => p.name));
        foreach (var h in plan.huts) Assert.AreEqual(h.household.People, NearVillageFolk.People.Count(p => p.hut == h.index), h.name);
        foreach (var h in plan.huts) Assert.AreEqual(h.household.children, NearVillageFolk.People.Count(p => p.hut == h.index && p.tall < PlacePerson.Child), h.name);
        foreach (var p in NearVillageFolk.People) Assert.IsNotEmpty(p.trade + p.kin, p.name);
    }

    [TestCase(PlaceHour.Dawn)]
    [TestCase(PlaceHour.Noon)]
    [TestCase(PlaceHour.Dusk)]
    public void EveryoneIsSomewhereAndOutOfTheWalls(PlaceHour hour)
    {
        var folk = NearVillageFolk.At(hour);
        CollectionAssert.AreEquivalent(Enumerable.Range(0, 12), folk.Select(f => f.who));
        foreach (var f in folk)
        {
            foreach (var h in plan.huts) Assert.Greater(h.Outside(At(f.at)), 0.3f, $"{NearVillageFolk.People[f.who].name}, {f.what}, at {h.name}");
            float ground = plan.Ground(At(f.at));
            Assert.That(ground, Is.InRange(f.wades ? -0.75f : -0.12f, f.wades ? -0.1f : 30f), $"{NearVillageFolk.People[f.who].name}, {f.what}");
        }
    }

    static float Between(HomeWay a, HomeWay b)
    {
        float best = float.MaxValue;
        foreach (var p in a.line) best = Mathf.Min(best, b.Distance(p));
        foreach (var p in b.line) best = Mathf.Min(best, a.Distance(p));
        return best;
    }

    [Test]
    public void EveryWayAndDoorIsWalkedToFromTheLanding()
    {
        var reached = new HashSet<HomeWay>(plan.ways.Where(w => w.kind == HomeWayKind.Landing));
        for (bool more = true; more;)
        {
            more = false;
            foreach (var w in plan.ways)
                if (!reached.Contains(w) && (reached.Any(r => Between(r, w) < (r.wide + w.wide) * 0.5f + 0.2f) || (w.line[0] - plan.site.middle).magnitude < HomeVillage.FireRing + 0.3f)) more = reached.Add(w);
        }
        Assert.IsEmpty(plan.ways.Where(w => !reached.Contains(w)).Select(w => w.name));
        foreach (var h in plan.huts) Assert.Less(plan.ways.Min(w => w.Distance(h.DoorOut)), 0.6f, h.name);
    }

    static IEnumerable<(string type, Vector3 at)> Points()
    {
        foreach (var (recipe, corner, turn) in made.pieces)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            foreach (var s in recipe.near)
                for (int k = 0; k < 27; k++) yield return (recipe.type, corner + by * (s.at + s.turn * new Vector3((k % 3 - 1) * 0.45f * s.size.x, (k / 3 % 3 - 1) * 0.45f * s.size.y, (k / 9 - 1) * 0.45f * s.size.z)));
            foreach (var g in recipe.grown.Where(g => g.shown != GrownShown.Plain))
                foreach (var v in g.vertices) yield return (recipe.type, corner + by * v);
        }
    }

    [Test]
    public void NothingStandsInAWay()
    {
        var bad = new Dictionary<string, (int count, string first)>();
        foreach (var (type, at) in Points())
        {
            var p = Flat(at);
            float up = at.y - plan.Ground(p);
            if (up < 0.35f || up > 1.8f) continue;
            foreach (var w in plan.ways)
            {
                if (w.Distance(p) > w.wide * 0.4f) continue;
                var l = plan.site.Local(p);
                string key = $"{type} in {w.name}";
                bad[key] = (bad.TryGetValue(key, out var was) ? was.count + 1 : 1, was.first ?? $"u {l.x:0.0} v {l.y:0.0} up {up:0.00}");
            }
        }
        Assert.IsEmpty(bad, string.Join("\n", bad.Select(b => $"{b.Key}: {b.Value.count} points, first at {b.Value.first}")));
    }

    [Test]
    public void EveryHomeIsEnteredAndNoTwoAreFurnishedAlike()
    {
        var said = new List<string>();
        foreach (var b in made.buildings.Where(b => b.seed >= 0))
        {
            var r = Made(b);
            string name = b.household.name;
            Assert.AreEqual(1, r.doors.Count, name);
            Assert.AreEqual(1, r.rooms.Count, name);
            var h = plan.huts[b.seed];
            var door = CottageDress.World(b, new Vector3(r.doors[0].at.x, 0f, r.doors[0].at.z));
            Assert.Less((new Vector2(door.x, door.z) - h.Door).magnitude, 0.15f, name);
            var own = new KitRecipe("plain", "inside", BuildingRole.House, false, 0f, 0f, 1);
            NearInsides.Lay(own, plan, h, new HomeRim(3f, 2.1f, 1f));
            Assert.Greater(own.near.Count, 60, name);
            said.Add(string.Join(",", own.near.GroupBy(s => (s.look, s.shape)).OrderBy(g => g.Key.ToString()).Select(g => $"{g.Key}{g.Count()}")));
        }
        Assert.AreEqual(5, said.Distinct().Count());
    }

    [Test]
    public void ACrewHasSixBerths()
    {
        var r = Made(made.buildings.Single(b => b.seed == NearVillageMade.HammockHouse));
        Assert.AreEqual(NearVillageKit.Berths, 6);
        Assert.AreEqual(1, r.doors.Count);
        Assert.IsTrue(r.open);
    }

    static float Bearing(Vector2 eye, Vector2 at) => Mathf.Atan2(at.x - eye.x, eye.y - at.y) * Mathf.Rad2Deg;

    [Test]
    public void TheFishStandsUnderTheTernOnlyInTheGap()
    {
        var tern = NearVillageMade.Summit;
        var fish = new Vector2(0f, NearTern.FishAt);
        float Apart(float u, float v) => Mathf.Abs(Bearing(new Vector2(u, v), tern) - Bearing(new Vector2(u, v), fish));
        foreach (float v in new[] { 145f, 300f, 800f }) Assert.Less(Apart(0f, v), 0.01f);
        Assert.Greater(Apart(NearIsleFinds.GapHalf, NearIsleFinds.GapAt), 4f, "well off the line at the gap's edge");
        for (float v = 100f; v < 260f; v += 2f)
            foreach (float u in new[] { -8f, 0f, 8f }) Assert.Less(plan.Ground(At(new Vector2(u, v))), -2f, $"no water for a raft at {u}, {v}");
        float ground = plan.Ground(At(tern)), eye = 1.7f, far = 145f - tern.y, near = 145f - fish.y;
        float ternFoot = (ground + NearTern.Body - 4f - eye) / far, fishTop = (plan.Ground(At(fish)) + NearTern.FishUp + 1.7f - eye) / near;
        Assert.Less(fishTop, (ground + NearTern.High - eye) / far, "the fish under the wings");
        Assert.Greater(fishTop, ternFoot - 0.06f, "and close under them");
    }

    [Test]
    public void TheWayUpIsLitAndWaterIsNear()
    {
        var lamps = made.pieces.SelectMany(p => p.recipe.glows.Select(g => p.corner + Quaternion.Euler(0f, p.turn, 0f) * g.at)).ToList();
        foreach (var p in plan.ways.Single(w => w.kind == HomeWayKind.Landing).line) Assert.Less(lamps.Min(l => (Flat(l) - p).magnitude), 7.5f, $"dark at {plan.site.Local(p)}");
        foreach (var h in plan.huts) Assert.Less(HomeVillageWalks.Walk(plan, h.DoorOut, At(NearVillageMade.Well + Vector2.up * 1.5f)), 60f, $"{h.name} to the well");
    }

    [Test]
    public void TheIsleIsWalkedRoundDryInAboutTwelveMinutes()
    {
        var line = NearIsleFinds.Round(plan);
        float length = 0f;
        for (int i = 1; i < line.Length; i++)
        {
            length += (line[i] - line[i - 1]).magnitude;
            Assert.That(plan.Ground(line[i]), Is.InRange(0.2f, 2.5f), $"at {plan.site.Local(line[i])}");
        }
        Assert.That(length / 1.4f / 60f, Is.InRange(9f, 14f), "minutes at a stroll");
    }

    [Test]
    public void TheSameVillageIsMadeTwice()
    {
        var again = NearVillageMade.Settlement(plan);
        Assert.AreEqual(made.pieces.Count, again.pieces.Count);
        for (int k = 0; k < again.pieces.Count; k += 3)
        {
            double Said(KitRecipe r) => KitMesh.Of(r).skins.SelectMany(s => s.vertices).Select((v, n) => (v.x * 3.1 + v.y * 7.7 + v.z * 1.3) * (n % 97)).Sum();
            Assert.AreEqual(Said(made.pieces[k].recipe), Said(again.pieces[k].recipe), made.pieces[k].recipe.type);
        }
    }

    [Test]
    public void LaidLightItIsWithinHalfATownsBudgetWhereverOneStands()
    {
        var town = new TownLight(made, plan.Ground, NearVillageMade.SightMost);
        int most = 0;
        var where = Vector3.zero;
        for (float u = -52f; u <= 64f; u += 8f)
            for (float v = -140f; v <= 60f; v += 8f)
                for (int turn = 0; turn < 360; turn += 40)
                {
                    var p = At(new Vector2(u, v));
                    var eye = new Vector3(p.x, Mathf.Max(0f, plan.Ground(p)) + TownLight.EyeHigh, p.y);
                    int seen = town.InSight(eye, Quaternion.Euler(0f, turn, 0f) * Vector3.forward).triangles;
                    if (seen > most) (most, where) = (seen, new Vector3(u, turn, v));
                }
        TestContext.Out?.WriteLine($"{most} at most, from {where.x:0}, {where.z:0} looking {where.y:0}; {town.BlockTriangles} far off");
        Assert.LessOrEqual(most, SightMost);
        Assert.LessOrEqual(town.BlockTriangles, TownLight.FarMost);
    }
}
