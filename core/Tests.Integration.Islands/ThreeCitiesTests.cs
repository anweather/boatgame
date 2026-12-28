// The three cities nobody has seen in the game's own worlds (ThreeCities): every world has one of each at both settings, near and far; no island, city or lane is other than it was; what gives way to the peak is an ordinary island; each is seen from where a crew is on some days and not on others; and with the switch off nothing is worked out.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThreeCitiesTests
{
    static readonly PaceSettings Pace = PaceSettings.Default;

    static void Holds(int seed)
    {
        var hand = IslandWorld.Current.HandMade(seed);
        List<PlacedIsland> placed = IslandLayout.All(seed, hand), after = IslandLayout.All(seed, hand);
        var sites = WorldSites.Make(seed, placed);
        sites.LayWays(hand);
        var world = ThreeCitiesPlaced.WorldOf(seed, Pace, placed, sites, hand);
        var home = World.HomeCentre;
        foreach (bool far in new[] { false, true })
        {
            var t = new ThreeSites(world, far);
            string where = $"world {seed}, {(far ? "far" : "near")}";
            Assert.AreEqual("", t.Sound(), where);
            Assert.IsTrue(world.buildsShips, where);
            Assert.That(World.Distance(home, t.peak.at), Is.InRange(t.From, t.To), where);
            Assert.Greater(EveningDoorPlace.Off(t.peak.at), Reach.TallSeenTo, where + ": never drawn from the Door");
            Assert.AreEqual(!far, ThreeCitiesPlaced.Curve.Degrees(ThreeNumbers.PeakTop, World.Distance(home, t.peak.at), 1.7f) > 0f, where + ": over the sea's edge from home's beach");
            Assert.LessOrEqual(t.peak.way, t.peak.eased is ThreeEased.LongerWay or ThreeEased.AnotherCity ? ThreeNumbers.PeakLongerWay : ThreeNumbers.PeakByTheWay, where);
            Assert.GreaterOrEqual(world.Shore(t.peak.at, t.peak.insteadOf), ThreeNumbers.PeakReach + ThreeNumbers.Apart, where);
            Assert.GreaterOrEqual(world.Lane(t.peak.at), ThreeNumbers.PeakReach + ThreeNumbers.OffALane, where);
            if (t.peak.insteadOf >= 0)
            {
                var gives = placed.Find(p => p.key == t.peak.insteadOf);
                Assert.IsTrue(ThreeCitiesPlaced.Ordinary(gives, sites), where);
                Assert.IsFalse(sites.cityKeys.Contains(gives.key) || gives.key == sites.dinosaurKey || gives.key == sites.giantKey, where);
            }
            Assert.AreNotEqual(t.peak.eased == ThreeEased.AnotherCity, world.called.Contains(t.peak.by), where + ": by a city the song sends every crew to");
            Assert.Less(t.hollow.way, 1.25f, where + ": beside the way to the shipbuilders");
            Assert.GreaterOrEqual(world.Shore(t.hollow.at, -1), ThreeNumbers.HollowReach + ThreeNumbers.HollowClear, where);
            Assert.Greater(EveningDoorPlace.Off(t.deep.at) - t.deep.reach, EveningDoorPlace.Quiet, where);
            Assert.GreaterOrEqual(world.Shore(t.deep.at, -1), t.deep.reach + (t.deep.eased == ThreeEased.LandNearer ? ThreeNumbers.DeepLeastNoLand : ThreeNumbers.DeepNoLand), where);
        }
        WorldSites.Make(seed, after);
        CollectionAssert.AreEqual(after.Select(p => (p.key, p.centre, p.recipe.LandReach)), placed.Select(p => (p.key, p.centre, p.recipe.LandReach)), $"world {seed}: nothing that stands today moves");
    }

    [Test]
    public void EveryWorldHasOneOfEachAndNothingMoves([Values(1, 2, 3, 4)] int seed) => Holds(seed);

    [Test, Category("Long")]
    public void TwoHundredWorldsHaveOneOfEach([Values(0, 1, 2, 3)] int part)
    {
        for (int seed = 5 + part; seed <= 200; seed += 4) Holds(seed);
    }

    [Test]
    public void OffWithoutItsSwitch()
    {
        Assert.IsFalse(ThreeCitiesPlaced.On);
        Assert.IsNull(ThreeCitiesPlaced.Of(1));
    }

    [Test]
    public void SeenOnSomeDaysAndNotOnOthers([Values(1, 2)] int seed)
    {
        var t = ThreeCitiesPlaced.Of(seed, false);
        var systems = new WeatherCells.Systems();
        double At(int day, float hour) => WeatherAhead.DayBegins(day, Pace) + hour / 24.0 * Pace.DaySeconds;
        var days = Enumerable.Range(1, 24).ToList();
        int top = days.Count(d => ThreeCitiesPlaced.PeakNow(seed, t, World.HomeCentre, 1.7f, At(d, 6.5f), Pace, systems) == PeakAs.Top);
        int smoke = days.Count(d => ThreeCitiesPlaced.SmokeNow(seed, t, World.Wrap(t.hollow.at + ThreeSites.Toward(t.hollow.faces) * 1600f), 1.7f, At(d, 12f), Pace, systems));
        int lamps = days.Count(d => ThreeCitiesPlaced.LampsNow(seed, t, t.deep.at, 0f, At(d, 23f), Pace, systems) == LampsAs.OneStops);
        TestContext.Out.WriteLine($"world {seed}, of 24 days: the top from home at dawn {top}, the smoke from the way at noon {smoke}, the lamps at anchor {lamps}");
        Assert.That(top, Is.InRange(1, 20));
        Assert.That(smoke, Is.InRange(1, 23));
        Assert.Greater(lamps, 11);
    }
}
