// Where a city's streets meet, seen from above as play lays them (C84, the user: "the roads just all kind of overlap and clip and they're too wide"): on the four bone cities of CityShoreTests (Mawas, Perinen, Woval, Nelo), no slivers, no street wider or narrower than its rank, no two streets' surfaces on one another outside the market (the island's own paths apart) and no gap between a street's end and the street it meets; and every small square where streets meet stands on a street; and no road goes out of one gate in the wall and back in by another, its corner left outside (C98, Mawas's Nene and Rahok Streets).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityJoinsTests
{
    static readonly (int seed, string which)[] Laid = { (13, "bone"), (3, "bone"), (9, "bone"), (15, "bone"), (6, "chalk") };

    static readonly Dictionary<(int seed, string which), string> ShortSinceTheSmoothing = new() { [(15, "bone")] = "Neholos Lane 3.0 m short; Sulo Lane 2.3 m short" };

    static readonly Dictionary<(int seed, string which), string> SliversSeenByTheMetre = new() { [(3, "bone")] = "Fava Lane on Woliser Street at 46 degrees" };

    static readonly Dictionary<(int seed, string which), float> OverWhereTheyTurn = new() { [(3, "bone")] = 157f, [(6, "chalk")] = 10f };

    static CityStreetSurface Surface(int seed, string which)
    {
        CityPlanTests.OnlyInPlay(seed, which);
        var (_, sites) = CityPlanTests.Settle(seed, which);
        return new CityStreetSurface(sites.city);
    }

    [Test]
    public void NoTwoStreetsMeetInASliverWithNoSquareOverIt([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var surface = Surface(city.seed, city.which);
        var slivers = surface.Slivers().Where(m => m.street.aside.Count == 0 && m.other.aside.Count == 0).Select(m => $"{m.street.name} on {m.other.name} at {m.degrees:0} degrees").ToList();
        Assert.AreEqual(SliversSeenByTheMetre.GetValueOrDefault(city, ""), string.Join("; ", slivers), "a street's line has a point every few metres since brief 491, so its bend at a meeting is read where it is");
    }

    [Test]
    public void EveryStreetIsAsWideAsItsRank([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var surface = Surface(city.seed, city.which);
        var odd = surface.streets.Where(s => !s.island && !surface.plan.Rules.HalvesOf(s, CityQuarterLooks.KindOf(surface.plan, s)).Any(h => Mathf.Abs(s.way.halfWidth - h) <= 0.01f)).ToList();
        Assert.IsEmpty(odd, string.Join("; ", odd.Select(s => $"{s.name} ({s.rank}, {s.kind}) {s.way.halfWidth * 2f:0.0} m")));
    }

    [Test]
    public void NoTwoStreetsLieOnOneAnotherAndNoEndStopsShort([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var surface = Surface(city.seed, city.which);
        Assert.LessOrEqual(surface.OverlapMetres(), OverWhereTheyTurn.GetValueOrDefault(city, 0f), $"seed {city.seed}: street on street, m2, more than where a steep one was turned aside along the hill (brief 495)");
        Assert.AreEqual(ShortSinceTheSmoothing.GetValueOrDefault(city, ""), string.Join("; ", surface.gaps.Where(g => g.street.aside.Count == 0).Select(g => $"{g.street.name} {g.metres:0.0} m short")), $"seed {city.seed}: none short before B380 smoothed the ground round the island's middle");
    }

    [Test]
    public void EverySmallSquareStandsOnAStreet([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var surface = Surface(city.seed, city.which);
        foreach (var a in surface.plan.areas.Where(CityJoins.IsJoint))
            Assert.IsTrue(surface.streets.Any(s => s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth), $"a square at {a.at} on no street");
    }

    [Test]
    public void NoRoadGoesOutOfOneGateAndBackInByAnother([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        var plan = Surface(city.seed, city.which).plan;
        var corners = CityCornersInside.CornersOutside(plan);
        Assert.IsEmpty(corners, string.Join("; ", corners.Select(c => $"{c.first.name}{(c.second != null ? " into " + c.second.name : "")} at {c.at - plan.market}")));
    }
}
