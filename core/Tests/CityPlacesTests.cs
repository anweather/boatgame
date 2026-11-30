// Where a city's main roads meet (C97, the user: "how do main roads join together and why"): on Rik, Mawas and the other bone cities every meeting of three or more major-road arms is the market or a named place with its use, each place as wide as its roads ask (twice the widest half, and out to where two arms under 60 degrees part, to its most), the market's mouth a place where two of its arms part past its edge, and no house or open plot in a place.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityPlacesTests
{
    static readonly (int seed, string which)[] Bone = { (13, "bone"), (1, "bone"), (3, "bone"), (9, "bone"), (15, "bone") };

    static CityPlan Plan(int seed, string which)
    {
        CityPlanTests.OnlyInPlay(seed, which);
        return CityPlanTests.Settle(seed, which).sites.city;
    }

    [Test]
    public void EveryMeetingOfMainRoadsIsTheMarketOrANamedPlaceWithItsUse([ValueSource(nameof(Bone))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        var meetings = CityPlaces.Find(plan);
        TestContext.Out?.WriteLine($"seed {city.seed}: {meetings.Count} meetings, {string.Join(", ", meetings.Select(m => $"{m.degrees:0}"))} degrees");
        foreach (var m in meetings)
        {
            if (m.atMarket) continue;
            Assert.IsNotNull(m.place, $"seed {city.seed}: the meeting at {m.at - plan.market} ({m.arms.Count} arms, {m.degrees:0} degrees) is no place");
            Assert.IsFalse(string.IsNullOrEmpty(m.place.name), $"seed {city.seed}: a place at {m.at - plan.market} has no name");
            Assert.Contains(m.place.use, new[] { CityPlaces.Well, CityPlaces.Stalls, CityPlaces.Yard });
        }
    }

    [Test]
    public void EveryPlaceIsAsWideAsItsRoadsAsk([ValueSource(nameof(Bone))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        foreach (var m in CityPlaces.Find(plan))
        {
            if (m.atMarket)
            {
                for (int k = 0; k < m.arms.Count; k++)
                {
                    var a = m.arms[k];
                    var b = m.arms[(k + 1) % m.arms.Count];
                    float gap = Mathf.Repeat(b.bearing - a.bearing, 360f);
                    if (gap >= CityPlaces.SquareLeast) continue;
                    float parted = (a.street.way.halfWidth + b.street.way.halfWidth) / (2f * Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad));
                    if (parted <= plan.marketRadius) continue;
                    float mid = a.bearing + gap * 0.5f;
                    var mouth = plan.market + new Vector2(Mathf.Cos(mid * Mathf.Deg2Rad), Mathf.Sin(mid * Mathf.Deg2Rad)) * (plan.marketRadius + 2f);
                    Assert.IsNotNull(CityPlaces.PlaceAt(plan, mouth), $"seed {city.seed}: {a.street.name} and {b.street.name} leave the market {gap:0} degrees apart with no place at its mouth");
                }
                continue;
            }
            Assert.GreaterOrEqual(m.place.radius + 0.01f, Mathf.Min(CityPlaces.RadiusFor(m), 2f * m.NarrowestHalves), $"seed {city.seed}: {m.place.name}");
            if (m.place.radius + 0.01f < CityPlaces.RadiusFor(m)) TestContext.Out?.WriteLine($"seed {city.seed}: {m.place.name} {m.place.radius:0.0} m of {CityPlaces.RadiusFor(m):0.0} asked, shrunk for a building");
        }
    }

    [Test]
    public void NoHouseOrOpenPlotStandsInAPlace([ValueSource(nameof(Bone))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        foreach (var place in plan.areas.Where(CityPlaces.IsPlace))
            foreach (var p in plan.plots.Where(PlotsInAPlace).Concat(plan.open))
                Assert.GreaterOrEqual(CityPlaces.RectOff(p.at, p.front, p.width, p.depth, place.at), place.radius - 0.01f, $"seed {city.seed}: a {p.type.name} in {place.name}");
    }

    static bool PlotsInAPlace(CityPlot p) => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse;
}
