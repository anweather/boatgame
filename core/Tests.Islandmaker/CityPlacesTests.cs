// Where a city's main roads meet (C97, the user: "how do main roads join together and why"; and, seeing its pictures, "fix the cause"): on Rik, Mawas and the other bone cities every meeting of three or more major-road arms is the market or a named place with its use, each place as wide as its roads ask (twice the widest half, and out to where two arms under 60 degrees part, to its most), the market's mouth a place where two of its arms part past its edge, and no house or open plot in a place; no two arms of a meeting off the market part under ForkLeast (the works spurs, the road joins, the road to the great building and the road out run to a place or meet a road near square, so no slanted fork is made) and no place is over CityMeetings.MostRadius round; a bone city with two wells or more makes the one nearest its sacred ground a shrine.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityPlacesTests
{
    static readonly (int seed, string which)[] Laid = { (13, "bone"), (1, "bone"), (3, "bone"), (9, "bone"), (15, "bone"), (6, "chalk") };

    const float ForkLeast = 55f;

    static CityPlan Plan(int seed, string which)
    {
        CityPlanTests.OnlyInPlay(seed, which);
        return CityPlanTests.Settle(seed, which).sites.city;
    }

    [Test]
    public void EveryMeetingOfMainRoadsIsTheMarketOrANamedPlaceWithItsUse([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        var meetings = CityMeetings.Find(plan);
        TestContext.Out?.WriteLine($"seed {city.seed}: {meetings.Count} meetings, {string.Join(", ", meetings.Select(m => $"{m.degrees:0}"))} degrees");
        foreach (var m in meetings)
        {
            if (m.atMarket) continue;
            Assert.IsNotNull(m.place, $"seed {city.seed}: the meeting at {m.at - plan.market} ({m.arms.Count} arms, {m.degrees:0} degrees) is no place");
            Assert.IsFalse(string.IsNullOrEmpty(m.place.name), $"seed {city.seed}: a place at {m.at - plan.market} has no name");
            Assert.Contains(m.place.use, new[] { CityPlaces.Well, CityPlaces.Stalls, CityPlaces.Yard, CityPlaces.Shrined });
        }
    }

    [Test]
    public void EveryPlaceIsAsWideAsItsRoadsAsk([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        foreach (var m in CityMeetings.Find(plan))
        {
            if (m.atMarket)
            {
                for (int k = 0; k < m.arms.Count; k++)
                {
                    var a = m.arms[k];
                    var b = m.arms[(k + 1) % m.arms.Count];
                    float gap = Mathf.Repeat(b.bearing - a.bearing, 360f);
                    if (gap >= CityMeetings.SquareLeast) continue;
                    float parted = (a.street.way.halfWidth + b.street.way.halfWidth) / (2f * Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad));
                    if (parted <= plan.marketRadius) continue;
                    float mid = a.bearing + gap * 0.5f;
                    var mouth = plan.market + new Vector2(Mathf.Cos(mid * Mathf.Deg2Rad), Mathf.Sin(mid * Mathf.Deg2Rad)) * (plan.marketRadius + 2f);
                    Assert.IsNotNull(CityPlaces.PlaceAt(plan, mouth), $"seed {city.seed}: {a.street.name} and {b.street.name} leave the market {gap:0} degrees apart with no place at its mouth");
                }
                continue;
            }
            Assert.GreaterOrEqual(m.place.radius + 0.01f, Mathf.Min(CityMeetings.RadiusFor(m), 2f * m.NarrowestHalves), $"seed {city.seed}: {m.place.name}");
            if (m.place.radius + 0.01f < CityMeetings.RadiusFor(m)) TestContext.Out?.WriteLine($"seed {city.seed}: {m.place.name} {m.place.radius:0.0} m of {CityMeetings.RadiusFor(m):0.0} asked, shrunk for a building");
        }
    }

    [Test]
    public void NoHouseOrOpenPlotStandsInAPlace([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        foreach (var place in plan.areas.Where(CityPlaces.IsPlace))
            foreach (var p in plan.plots.Where(PlotsInAPlace).Concat(plan.open))
                Assert.GreaterOrEqual(CityPlaces.RectOff(p.at, p.front, p.width, p.depth, place.at), place.radius - 0.01f, $"seed {city.seed}: a {p.type.name} in {place.name}");
    }

    [Test]
    public void NoMeetingOffTheMarketIsASharpForkAndNoPlaceIsOverItsMost([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        foreach (var m in CityMeetings.Find(plan))
            if (!m.atMarket) Assert.GreaterOrEqual(m.degrees, ForkLeast, $"seed {city.seed}: the meeting at {m.at - plan.market} ({string.Join(", ", m.arms.Select(a => a.street.name))}) forks at {m.degrees:0} degrees");
        foreach (var place in plan.areas.Where(CityPlaces.IsPlace))
            Assert.LessOrEqual(place.radius, CityMeetings.MostRadius + 0.01f, $"seed {city.seed}: {place.name}");
    }

    [Test]
    public void ABoneCityWithTwoWellsHasAShrineNearestItsSacredGround([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var plan = Plan(city.seed, city.which);
        var places = plan.areas.Where(CityPlaces.IsPlace).ToList();
        var shrines = places.Where(p => p.use == CityPlaces.Shrined).ToList();
        var wells = places.Where(p => p.use == CityPlaces.Well).ToList();
        TestContext.Out?.WriteLine($"seed {city.seed}: {string.Join("; ", places.Select(p => $"{p.name} ({p.use}) {p.radius:0.0} m"))}");
        if (!plan.theme.Rules.wellShrine)
        {
            Assert.IsEmpty(shrines, $"seed {city.seed}: a {plan.theme.id} city makes no well a shrine");
            return;
        }
        Assert.LessOrEqual(shrines.Count, 1, $"seed {city.seed}: one shrine at most");
        if (shrines.Count == 0)
        {
            Assert.Less(wells.Count, 2, $"seed {city.seed}: two wells and no shrine");
            return;
        }
        var sacred = plan.plots.Find(p => p.type.role == BuildingRole.Sacred);
        var toward = sacred != null ? sacred.at : plan.great.at;
        foreach (var w in wells) Assert.GreaterOrEqual((w.at - toward).magnitude, (shrines[0].at - toward).magnitude, $"seed {city.seed}: {w.name} is nearer the sacred ground than {shrines[0].name}");
        Assert.IsTrue(plan.furniture.Exists(f => f.kind == "censer" && (f.at - shrines[0].at).magnitude <= shrines[0].radius + 8f), $"seed {city.seed}: {shrines[0].name} has its censer");
    }

    static bool PlotsInAPlace(CityPlot p) => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse;
}
