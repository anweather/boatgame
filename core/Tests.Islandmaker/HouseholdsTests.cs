// A city's households (K34, K35): a home holds one to three by the seed; where a city's ground holds fewer homes than CityPlans.LeastHouseholds, each holds several households, as many as make that floor, the bigger homes first, a storey for every two households.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class HouseholdsTests
{
    static List<CityPlot> Homes(int n)
    {
        var house = new BuildingType("house", BuildingRole.House, 8f, 10f, 2);
        var homes = new List<CityPlot>();
        for (int k = 0; k < n; k++) homes.Add(new CityPlot { type = house, width = 6f + k % 3, depth = 10f });
        return homes;
    }

    [Test]
    public void AFewHomesHoldSeveralHouseholdsEachTheBiggerFirst()
    {
        var homes = Homes(13);
        var count = CityPlans.HouseholdsAHome(homes);
        Assert.AreEqual(CityPlans.LeastHouseholds, count.Sum());
        Assert.That(count.Min(), Is.GreaterThanOrEqualTo(CityPlans.LeastHouseholds / 13));
        Assert.That(count.Max(), Is.LessThanOrEqualTo(CityPlans.LeastHouseholds / 13 + 1));
        for (int a = 0; a < homes.Count; a++)
            for (int b = 0; b < homes.Count; b++)
                if (homes[a].BuildingWidth > homes[b].BuildingWidth) Assert.GreaterOrEqual(count[a], count[b]);
        homes[0].households = new int[count[0]];
        Assert.AreEqual((count[0] + 1) / CityPlans.HouseholdsAStorey, CityPlans.StoreysOf(homes[0]));
    }

    [Test]
    public void EnoughHomesHoldOneHouseholdEach()
    {
        var count = CityPlans.HouseholdsAHome(Homes(CityPlans.LeastHouseholds + 7));
        Assert.IsTrue(count.All(c => c == 1));
        var plan = new CityPlan();
        plan.plots.AddRange(Homes(20));
        int people = CityPlans.Households(plan, 13);
        Assert.AreEqual(people, plan.plots.Sum(p => p.dwellers));
        Assert.AreEqual(CityPlans.LeastHouseholds, plan.plots.Sum(p => p.households.Length));
        Assert.IsTrue(plan.plots.SelectMany(p => p.households).All(h => h >= 1 && h <= CityPlans.HouseholdShares.Length));
        Assert.That(people, Is.GreaterThanOrEqualTo(CityPlans.LeastHouseholds));
    }
}
