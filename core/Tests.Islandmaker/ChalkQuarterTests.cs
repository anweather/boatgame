// The chalk city's harbour quarter (docs/design/studies/city-from-ground/quarters/chalk/plan.md) held to its own rules: 30 to 50 buildings of its own kinds, none in another or in a way; every way walked to from the quay, none ending at a cliff or in the sea; every home near fresh water, a green, the market and its work; the main street lit; everyone with a bed, a fire, a table and one thing no neighbour has; the ship in her five states; and what it all weighs.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChalkQuarterTests
{
    static ChalkQuarterPlan Plan => ChalkQuarter.Plan;

    static KitRecipe Made(SettlementBuilding b) => SettlementKinds.Make(b, CottageDress.Below(b, ChalkQuarter.HeightAt));

    static IEnumerable<SettlementBuilding> Homes => Plan.buildings.Where(b => b.people > 0).Select(b => b.building);

    [Test]
    public void ItIsAQuarterOfItsOwnKindsWithNothingInAnythingElse()
    {
        Assert.That(Plan.buildings.Count, Is.InRange(30, 50));
        foreach (var kind in ChalkQuarterKit.Kinds) Assert.IsTrue(Plan.buildings.Any(b => b.building.kit == kind), kind);
        Assert.AreEqual(Plan.buildings.Count, Plan.buildings.Select(b => b.building.household.name).Distinct().Count());
        Assert.IsEmpty(ChalkQuarter.Clashes(Plan));
    }

    [Test]
    public void EveryWayIsWalkedToFromTheQuayAndNoneEndsAtACliffOrInTheSea()
    {
        var town = new ChalkTown(Plan);
        var (far, _) = town.From(town.Nearest(new Vector2(299f, 218f)));
        for (int i = 0; i < far.Length; i++) Assert.Less(far[i], 700f, $"{town.on[i]} at {town.at[i]}");
        foreach (var w in Plan.ways)
        {
            for (float s = 0f; s <= w.Length; s += 1f)
            {
                var (at, _, level) = w.At(s);
                Assert.Greater(ChalkQuarterGround.Inland(at.x, at.y), 1f, $"{w.name} at {at}");
                Assert.Greater(level, 1.2f, $"{w.name} is washed by the sea at {at}");
                Assert.AreEqual(ChalkQuarter.HeightAt(at.x, at.y), level, w.rank == ChalkRank.Path ? 1.3f : 0.75f, $"{w.name}'s ground at {at}");
            }
            foreach (float end in new[] { 0f, w.Length })
            {
                var p = w.At(end).at;
                bool place = Plan.ways.Any(o => o != w && o.Nearest(p, out _) < o.half + 1.6f) || Plan.squares.Concat(Plan.greens).Any(q => q.Off(p) < 2.5f) || Plan.buildings.Any(b => ChalkQuarterPlan.Outside(b.building, p) < 4f);
                Assert.IsTrue(place || w.name is ChalkQuarter.HorsePath or ChalkQuarter.MillPath or ChalkQuarter.Quay, $"{w.name} ends nowhere at {p}");
            }
        }
        Assert.Less(Plan.Way(ChalkQuarter.Fleece).Steepest, 0.18f);
        Assert.Less(Plan.Way(ChalkQuarter.Climb).Steepest, 0.18f);
        foreach (var w in Plan.ways) Assert.Less(w.Steepest, w.rank is ChalkRank.Path or ChalkRank.Stair ? 0.6f : 0.32f, $"{w.name} is too steep to walk");
    }

    [Test]
    public void EveryHomeHasWaterAGreenAndItsWorkWithinAWalk()
    {
        foreach (var w in new ChalkTown(Plan).Walks())
        {
            Assert.LessOrEqual(w.water, 100f, $"{w.home.household.name}: fresh water");
            Assert.LessOrEqual(w.green, 230f, $"{w.home.household.name}: a green");
            Assert.LessOrEqual(w.market, 220f, $"{w.home.household.name}: the market");
            Assert.LessOrEqual(w.work, 330f, $"{w.home.household.name}: work");
        }
    }

    [Test]
    public void TheMainStreetTheStairAndTheSquaresAreLit()
    {
        var lamps = TestGroundVillages.Plan(ChalkQuarter.Key).pieces.Where(p => p.recipe.type == "cresset post").Select(p => new Vector2(p.corner.x, p.corner.z)).ToList();
        foreach (var (name, within) in new[] { (ChalkQuarter.Fleece, 15f), (ChalkQuarter.Climb, 15f), (ChalkQuarter.CutStair, 15f), (ChalkQuarter.Quay, 15f), (ChalkQuarter.Cloth, 25f), (ChalkQuarter.Rows, 25f), (ChalkQuarter.YardLane, 25f) })
        {
            var w = Plan.Way(name);
            for (float s = 0f; s <= w.Length; s += 1f) Assert.IsTrue(lamps.Any(l => Vector2.Distance(l, w.At(s).at) <= within), $"{name} is dark at {s:0} m");
        }
        Assert.GreaterOrEqual(lamps.Count(l => Plan.Square(ChalkQuarter.MarketHill).Off(l) < 1f), 4);
    }

    [Test]
    public void EveryoneHasABedAndEveryHomeItsFireTableWaterAndOwnThing()
    {
        foreach (var b in Homes)
        {
            var r = Made(b);
            Assert.IsEmpty(ChalkRooms.LeftOut(b), b.household.name);
            Assert.GreaterOrEqual(r.rests.Where(q => q.lying).Sum(q => q.piece == "cot" && q.takes == 1 ? 1 : q.takes) + (b.household.people > 1 ? 1 : 0), b.household.people, $"{b.household.name}: beds");
            Assert.IsTrue(r.placed.Contains("trestle table"), $"{b.household.name}: a table");
            Assert.IsTrue(r.placed.Contains("water jar"), $"{b.household.name}: water");
            Assert.IsNotNull(r.storeys[0].fire, $"{b.household.name}: a fire");
        }
        string Laid(SettlementBuilding b) => string.Join(";", Made(b).placed.OrderBy(p => p));
        Assert.IsEmpty(Homes.GroupBy(Laid).Where(g => g.Count() > 1).Select(g => string.Join(" and ", g.Select(b => b.household.name))), "homes furnished alike");
    }

    [Test]
    public void TheSlipHoldsTheShipAtEachOfHerFiveStates()
    {
        for (int state = 1; state <= ChalkQuarter.States; state++)
        {
            var place = PlaceList.Find(ChalkQuarter.KeyOf(state));
            Assert.AreEqual(state, place.ship.Value.stage);
            Assert.AreEqual(ChalkShip.Middle, Vector2.Distance(new Vector2(place.ship.Value.at.x, place.ship.Value.at.z), ChalkQuarterGround.OnSlip(ChalkShip.Foot, 0f)), 0.01f, "her middle is half her length up the slip");
            Assert.IsTrue(place.Plan.pieces.Any(p => p.recipe.type == "keel blocks and shores") && place.Plan.pieces.Any(p => p.recipe.type == "the sheer legs"), "the city's own slip under her");
            Assert.IsNotEmpty(ChalkQuarterFolk.At(PlaceHour.Noon, state));
        }
        Assert.Greater(ChalkShip.Top(1f) + ChalkQuarterGround.SlipLevel(ChalkShip.Foot), 9.5f, "her stern stands over the roofs of the quay's sheds");
    }

    [Test]
    public void ItWeighsUnderThreeHundredThousandTrianglesPlain()
    {
        foreach (int state in new[] { ChalkQuarter.Standing, ChalkQuarter.States })
        {
            var v = TestGroundVillages.Plan(ChalkQuarter.KeyOf(state));
            var plain = new KitMesh { plain = true, leavesWithin = true };
            foreach (var b in v.buildings) plain.Add(Made(b), Vector3.zero, Quaternion.identity);
            foreach (var (recipe, _, _) in v.pieces) plain.Add(recipe, Vector3.zero, Quaternion.identity);
            TestContext.Out?.WriteLine($"state {state}: {plain.Triangles} plain");
            Assert.Less(plain.Triangles, 300000);
        }
        foreach (var b in Plan.buildings)
            foreach (var look in Made(b.building).Looks) Assert.IsTrue(CityLooks.IsShared(look) || look.StartsWith("chalk."), $"{b.building.household.name}: {look}");
    }
}
