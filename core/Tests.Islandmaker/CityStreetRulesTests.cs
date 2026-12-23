// What every great city's plan is laid by, its streets and quarters (C94, C104): each kind of city has its own rules; a main road is wider than a street and a street than a lane, with room for two to pass in the narrowest; the chalk city's one main street is the widest, set in flint and lined with shops, its side streets homes, its poor quarter's lanes the narrowest; and between two quarters stands the stronger of their two edges, whichever side it is seen from, and none inside a quarter.
using System.Linq;
using NUnit.Framework;

public class CityStreetRulesTests
{
    static readonly CityPlanRules Chalk = CityPlanRules.Of(CityLayout.StreetAndPlots);

    static CityStreet Street(RoadRank rank, bool main = false, CityStreetKind kind = CityStreetKind.Street) => new() { rank = rank, main = main, kind = kind };

    [Test]
    public void EveryKindOfCityHasItsOwnRulesAndItsRoadsNarrowByRank()
    {
        foreach (CityLayout layout in System.Enum.GetValues(typeof(CityLayout)))
        {
            var rules = CityPlanRules.Of(layout);
            Assert.AreEqual(layout, rules.layout);
            Assert.Greater(rules.HalfOf(RoadRank.Major), rules.HalfOf(RoadRank.Minor), layout + ": a main road no wider than a street");
            Assert.Greater(rules.HalfOf(RoadRank.Minor), rules.HalfOf(RoadRank.Lane), layout + ": a street no wider than a lane");
            Assert.GreaterOrEqual(rules.MainHalf, rules.HalfOf(RoadRank.Major), layout.ToString());
            foreach (var q in rules.quarters.Select(q => q.kind).Append(null))
                Assert.That(rules.LaneHalfIn(q), Is.InRange(1f, rules.HalfOf(RoadRank.Lane)), $"{layout}, {q}: two cannot pass in its lanes");
        }
    }

    [Test]
    public void TheChalkCitysMainStreetIsItsWidestSetInFlintAndLinedWithShops()
    {
        var main = Chalk.OrderOf(Street(RoadRank.Major, true));
        Assert.AreEqual(StreetFloor.Set, main.floor);
        Assert.AreEqual(StreetFronts.Shops, main.fronts);
        Assert.Greater(Chalk.MainHalf, Chalk.HalfOf(RoadRank.Major));
        var street = Chalk.OrderOf(Street(RoadRank.Minor));
        var lane = Chalk.OrderOf(Street(RoadRank.Lane));
        Assert.AreEqual(StreetFloor.Packed, street.floor);
        Assert.AreEqual(StreetFloor.Track, lane.floor);
        Assert.AreSame(lane, Chalk.OrderOf(Street(RoadRank.Minor, false, CityStreetKind.Lane)), "a lane by its kind is a lane");
        Assert.AreEqual(StreetFronts.Homes, street.fronts);
        Assert.AreEqual(StreetFronts.Homes, lane.fronts);
        CollectionAssert.Contains(Chalk.HalvesOf(Street(RoadRank.Major, true), "market").ToList(), Chalk.MainHalf);
        CollectionAssert.DoesNotContain(Chalk.HalvesOf(Street(RoadRank.Major), "market").ToList(), Chalk.MainHalf);
        Assert.IsNull(CityPlanRules.Of(CityLayout.SpineAndRibs).OrderOf(Street(RoadRank.Major, true)), "the bone city has no such order");
    }

    [Test]
    public void ThePoorQuartersLanesAreTheNarrowest()
    {
        Assert.Less(Chalk.LaneHalfIn("poor"), Chalk.LaneHalfIn("market"));
        Assert.AreEqual(Chalk.HalfOf(RoadRank.Lane), Chalk.LaneHalfIn("high"));
        Assert.AreEqual(Chalk.HalfOf(RoadRank.Lane), Chalk.LaneHalfIn("no such quarter"));
    }

    [Test]
    public void BetweenTwoQuartersStandsTheStrongerEdgeSeenFromEitherSide()
    {
        var quarters = Chalk.quarters;
        Assert.IsTrue(Chalk.Edged);
        foreach (var a in quarters)
            foreach (var b in quarters)
            {
                string edge = Chalk.EdgeBetween(a.kind, b.kind);
                Assert.AreEqual(edge, Chalk.EdgeBetween(b.kind, a.kind), $"{a.kind} and {b.kind}");
                if (a == b) Assert.IsNull(edge, a.kind + " has an edge through its middle");
                else Assert.AreEqual(a.edgeRank > b.edgeRank ? a.edge : b.edge, edge, $"{a.kind} and {b.kind}");
            }
        Assert.AreEqual(Chalk.LookOf("works").edge, Chalk.EdgeBetween("works", "no such quarter"));
        Assert.AreEqual(Chalk.LookOf("works").edge, Chalk.EdgeBetween("no such quarter", "works"));
        Assert.IsNull(Chalk.EdgeBetween("nor this", "no such quarter"));
        Assert.IsNull(CityPlanRules.Of(CityLayout.SpineAndRibs).EdgeBetween("poor", "high"));
    }
}
