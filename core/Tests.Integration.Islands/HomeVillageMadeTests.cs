// The home village as it is made (docs/design/studies/home-village-made/): its ten buildings with their names and their twenty-four people; every way and door walked to from the dock; nothing built or laid standing in a way a person walks, from the knee to the head; every home entered by its door, its hearth reached and no two furnished alike; the main way lit from the dock to the fire; water, the green, the fire and the dock a short walk from every home; each person of a morning, a day and an evening of a household and out of every wall; its triangles whole and plain counted; the same twice.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeVillageMadeTests
{
    static HomeVillagePlan plan;
    static SettlementPlan made;

    [OneTimeSetUp]
    public void Laid()
    {
        plan = HomeIslandGround.Made.Plan;
        made = TestGroundVillages.Plan(HomeVillageMade.Key);
    }

    static KitRecipe Made(SettlementBuilding b) => HomeVillageKit.Make(b, CottageDress.Below(b, plan.Ground));

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    [Test]
    public void EveryBuildingKeepsItsNameAndItsPeople()
    {
        Assert.AreEqual(plan.huts.Count + 1, made.buildings.Count, "nine houses and the sail house");
        Assert.AreEqual(9, HomeVillageData.Huts.Length);
        foreach (var h in HomeVillageData.Huts) Assert.IsTrue(made.buildings.Any(b => b.household.name == h.name), h.name);
        Assert.AreEqual(8, plan.huts.Count(h => h.household.People > 0));
        Assert.AreEqual(24, plan.huts.Sum(h => h.household.People));
    }

    [Test]
    public void NoPostOfTheSailHouseStandsInAWayOrBeforeTheWalkInHutsDoor()
    {
        const float body = 0.25f;
        var b = made.buildings.First(x => x.kit == HomeVillageKit.Sails);
        var corner = CottageDress.Corner(b);
        var turn = Quaternion.Euler(0f, b.Turn, 0f);
        var posts = Made(b).near.Where(s => s.look == CityLooks.TreeBark && s.size.y > 2f).Select(s => corner + Flat(turn * s.at)).ToList();
        Assert.AreEqual(14, posts.Count);
        var hut = plan.huts[HomeVillageData.Kept];
        foreach (var post in posts)
        {
            Assert.Greater(HomeWay.Segment(post, hut.Door, hut.DoorOut), HomeVillageKit.SailsPost * 0.5f + body, "before the door");
            foreach (var w in plan.ways) Assert.Greater(w.Distance(post), HomeVillageKit.SailsPost * 0.5f + body, w.name);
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
    public void EveryWayAndDoorIsWalkedToFromTheDock()
    {
        var hill = plan.site.keptWays[0];
        Assert.Less((hill[0] - plan.site.middle).magnitude, HomeVillage.FireClear, "the hill path comes in on the fire's trodden round");
        var reached = new HashSet<HomeWay>(plan.ways.Where(w => w.kind == HomeWayKind.Landing || hill.Any(p => (p - w.line[0]).magnitude < 1f)));
        Assert.IsNotEmpty(reached);
        for (bool more = true; more;)
        {
            more = false;
            foreach (var w in plan.ways)
                if (!reached.Contains(w) && (reached.Any(r => Between(r, w) < (r.wide + w.wide) * 0.5f + 0.2f) || (w.line[0] - plan.site.middle).magnitude < HomeVillage.FireRing + 0.3f)) more = reached.Add(w);
        }
        Assert.IsEmpty(plan.ways.Where(w => !reached.Contains(w)).Select(w => w.name));
        foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed)) Assert.Less(plan.ways.Min(w => w.Distance(h.DoorOut)), 0.6f, h.name);
    }

    static IEnumerable<(string type, Vector3 at)> Points()
    {
        foreach (var (recipe, corner, turn) in made.pieces)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            foreach (var s in recipe.near)
                for (int k = 0; k < 27; k++)
                {
                    var o = new Vector3((k % 3 - 1) * 0.45f * s.size.x, (k / 3 % 3 - 1) * 0.45f * s.size.y, (k / 9 - 1) * 0.45f * s.size.z);
                    yield return (recipe.type, corner + by * (s.at + s.turn * o));
                }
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
            if ((p - plan.site.middle).magnitude > 75f) continue;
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
        Assert.IsEmpty(bad.Select(b => $"{b.Key}: {b.Value.count} points, first at {b.Value.first}"));
    }

    [Test]
    public void EveryHomeIsEnteredByItsDoorAndItsHearthIsReached()
    {
        foreach (var b in made.buildings.Where(b => b.kit is HomeVillageKit.Round or HomeVillageKit.Long))
        {
            var r = Made(b);
            string name = b.household.name;
            Assert.AreEqual(1, r.doors.Count, name);
            Assert.GreaterOrEqual(r.doors[0].high, 1.8f, name);
            Assert.AreEqual(1, r.rooms.Count, name);
            var h = plan.huts[b.seed];
            var door = CottageDress.World(b, new Vector3(r.doors[0].at.x, 0f, r.doors[0].at.z));
            Assert.Less((new Vector2(door.x, door.z) - h.Door).magnitude, 0.15f, name);
            float x = r.doors[0].at.x, from = r.doors[0].at.z, to = r.depth * 0.5f - (h.HasHearth ? 0.75f : 0f);
            var stands = r.near.Concat(r.within).SelectMany(s => Enumerable.Range(0, 27).Select(k => s.at + s.turn * new Vector3((k % 3 - 1) * 0.45f * s.size.x, (k / 3 % 3 - 1) * 0.45f * s.size.y, (k / 9 - 1) * 0.45f * s.size.z)))
                .Concat(r.grown.Where(g => g.shown != GrownShown.Plain).SelectMany(g => g.vertices))
                .Where(p => Mathf.Abs(p.x - x) < 0.32f && p.z > from + 0.15f && p.z < to && p.y > 0.25f && p.y < 1.75f).ToList();
            Assert.IsEmpty(stands.Take(3).Select(p => $"{name}: something stands between its door and its hearth at {p}"));
        }
    }

    [Test]
    public void NoTwoHomesAreFurnishedAlike()
    {
        var said = made.buildings.Where(b => b.kit is HomeVillageKit.Round or HomeVillageKit.Long).Select(b =>
        {
            var h = plan.huts[b.seed];
            var r = new KitRecipe("plain", "inside", BuildingRole.House, false, 0f, 0f, 1);
            HomeInsides.Lay(r, plan, h, new HomeRim(3f, 2.1f, 1f));
            return (b.household.name, own: string.Join(",", r.near.GroupBy(s => (s.look, s.shape)).OrderBy(g => g.Key.ToString()).Select(g => $"{g.Key}{g.Count()}")), pieces: r.near.Count + r.grown.Sum(g => g.vertices.Count));
        }).ToList();
        Assert.AreEqual(8, said.Select(s => s.own).Distinct().Count());
        foreach (var (name, _, pieces) in said) Assert.Greater(pieces, 40, name);
    }

    static List<Vector3> Lamps() => made.pieces.SelectMany(p => p.recipe.glows.Select(g => p.corner + Quaternion.Euler(0f, p.turn, 0f) * g.at)).ToList();

    [Test]
    public void TheMainWayIsLitFromTheDocksHeadToTheFire()
    {
        var lamps = Lamps();
        var way = plan.ways.Single(w => w.kind == HomeWayKind.Landing);
        foreach (var p in way.line.Append(plan.site.DockHead).Append(plan.site.dockFrom + plan.site.toSea * 8f)) Assert.Less(lamps.Min(l => (Flat(l) - p).magnitude), 7.5f, $"dark at {plan.site.Local(p)}");
    }

    [Test]
    public void WaterTheGreenTheFireAndTheDockAreAShortWalkFromEveryHome()
    {
        foreach (var (what, at, most) in HomeVillageWalks.Places(plan))
            foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed))
            {
                float d = HomeVillageWalks.Walk(plan, h.DoorOut, at);
                Assert.Less(d, most, $"{h.name} to {what}");
            }
    }

    [TestCase(PlaceHour.Noon, 24)]
    [TestCase(PlaceHour.Dusk, 24)]
    [TestCase(PlaceHour.Dawn, 6)]
    public void EveryPersonIsOfAHouseholdAndOutOfTheWalls(PlaceHour hour, int many)
    {
        var folk = HomeVillageFolk.At(hour);
        Assert.AreEqual(many, folk.Count);
        foreach (var g in folk.GroupBy(f => f.hut)) Assert.LessOrEqual(g.Count(), plan.huts[g.Key].household.People, plan.huts[g.Key].name);
        foreach (var f in folk)
            foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed)) Assert.Greater(Mathf.Abs(h.Outside(plan.site.At(f.at.x, f.at.y))), 0.3f, $"{f.what} at {h.name}");
    }

    [Test]
    public void ItsTrianglesWholeAndPlainAreCounted()
    {
        (int whole, int plain) Count(IEnumerable<KitRecipe> some)
        {
            KitMesh whole = new(), plain = new() { plain = true, leavesWithin = true };
            foreach (var r in some)
            {
                whole.Add(r, Vector3.zero, Quaternion.identity);
                plain.Add(r, Vector3.zero, Quaternion.identity);
            }
            return (whole.Triangles, plain.Triangles);
        }
        int all = 0, far = 0;
        foreach (var kind in made.buildings.Select(b => (b.kit, recipe: Made(b))).Concat(made.pieces.Select(p => (kit: p.recipe.type, p.recipe))).GroupBy(x => x.kit))
        {
            var (whole, plain) = Count(kind.Select(k => k.recipe));
            TestContext.Out?.WriteLine($"{kind.Key}: {kind.Count()}, {whole} whole, {plain} plain");
            all += whole;
            far += plain;
        }
        TestContext.Out?.WriteLine($"the village: {all} whole, {far} plain");
        Assert.Less(all, 1500000);
        Assert.Less(far, 400000);
    }

    [Test]
    public void TheSameVillageIsMadeTwice()
    {
        var again = HomeVillageMade.Settlement(plan);
        Assert.AreEqual(made.pieces.Count, again.pieces.Count);
        for (int k = 0; k < again.pieces.Count; k += 3) Assert.AreEqual(Said(made.pieces[k].recipe), Said(again.pieces[k].recipe), made.pieces[k].recipe.type);
    }

    static double Said(KitRecipe r)
    {
        double sum = 0;
        int n = 1;
        foreach (var s in KitMesh.Of(r).skins)
            foreach (var v in s.vertices) sum += (v.x * 3.1 + v.y * 7.7 + v.z * 1.3) * (n++ % 97);
        return sum;
    }

    [Test]
    public void LaidLightItIsWithinATownsBudgetWhereverOneStands()
    {
        var town = new TownLight(made, plan.Ground);
        int most = 0;
        for (float x = town.lo.x; x <= town.hi.x; x += 8f)
            for (float z = town.lo.z; z <= town.hi.z; z += 8f)
                for (int turn = 0; turn < 360; turn += 40)
                    most = Mathf.Max(most, town.InSight(new Vector3(x, Mathf.Max(0f, plan.Ground(x, z)) + TownLight.EyeHigh, z), Quaternion.Euler(0f, turn, 0f) * Vector3.forward).triangles);
        TestContext.Out?.WriteLine($"{most} at most, {town.BlockTriangles} far off");
        Assert.LessOrEqual(most, TownLight.SightMost);
        Assert.LessOrEqual(town.BlockTriangles, TownLight.FarMost);
    }
}
