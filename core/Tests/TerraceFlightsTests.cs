// The terrace stairs laid as a switchback down the face (C91): the steps shared evenly among flights of at most MostSteps, ending at the foot's height; down a cliff each flight runs along the face a lane farther out than the one above it, turning back on a landing at its foot, no tread under the ground, a rib rail on the outer side of a flight or landing over 2 m above the ground, the arch at the first head and the fan at the last foot, the walker's way from the street down every flight to the foot; the same stair laid twice is the same; and every plan stair of the bone cities in play laid on its island's ground, said for each.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TerraceFlightsTests
{
    const float Top = 23.5f, Foot = 12.3f;

    static CityStair Cliff(out System.Func<Vector2, float> ground)
    {
        var street = new CityStreet { name = "Test Rib", way = new Way { halfWidth = 3f } };
        street.way.points.Add(new Vector3(-20f, Top, 0f));
        street.way.points.Add(new Vector3(0f, Top, 0f));
        ground = p => p.x < 0.5f ? Top : Foot;
        return new CityStair { street = street, top = new Vector3(0f, Top, 0f), foot = new Vector3(3f, Foot, 0f) };
    }

    [Test]
    public void TheStepsAreSharedEvenlyAndEndAtTheFoot()
    {
        foreach (float drop in new[] { 3f, 5.4f, 6.4f, 11.2f, 18f, 22f })
        {
            var each = TerraceFlights.Steps(drop);
            Assert.That(each.All(n => n <= TerraceFlights.MostSteps && n > 0), $"{drop} m: {string.Join(",", each)}");
            Assert.LessOrEqual(each.Max() - each.Min(), 1, $"{drop} m");
            Assert.AreEqual(drop, each.Sum() * BoneKit.StairRiser, BoneKit.StairRiser * 0.5f + 1e-4f, $"{drop} m");
        }
    }

    [Test]
    public void DownACliffTheFlightsZigzagAlongTheFaceEachALaneFartherOut()
    {
        var t = Cliff(out var ground);
        var w = TerraceFlights.Lay(t, ground);
        Assert.IsTrue(w.room, w.ToString());
        Assert.AreEqual(3, w.flights.Count, w.ToString());
        Assert.AreEqual(w.flights.Count, w.landings.Count, "a head landing and one between each two flights");
        Assert.IsTrue(w.flights[0].head && !w.flights[0].foot && w.flights[2].foot && !w.flights[2].head, "the arch at the first head, the fan at the last foot");
        for (int i = 0; i < w.flights.Count; i++)
        {
            var f = w.flights[i];
            Assert.Greater(f.lane, 0f, "off the terrace");
            Assert.AreEqual(0f, Vector2.Dot(f.Up, Vector2.right), 1e-4f, "along the face");
            if (i > 0)
            {
                var a = w.flights[i - 1];
                Assert.GreaterOrEqual(f.lane, a.lane + TerraceFlights.Lane - 1e-4f, "a lane farther out");
                Assert.Less(Vector2.Dot(f.Up, a.Up), 0f, "turned back on the landing");
                Assert.AreEqual(a.y0, f.y0 + f.Rise, 1e-4f, "starts where the one above ends");
            }
        }
        Assert.LessOrEqual(w.buried, TerraceFlights.Buried, "no tread under the ground");
        Assert.AreEqual(t.top.y - TerraceFlights.Steps(Top - Foot).Sum() * BoneKit.StairRiser, w.flights[2].y0, 1e-4f);
        Assert.LessOrEqual(w.footOff, BoneKit.StairRiser, "the foot on the ground below");
        var last = w.way[w.way.Count - 1];
        Assert.AreEqual(Foot, last.y, BoneKit.StairRiser);
        for (int k = 1; k < w.way.Count; k++) Assert.LessOrEqual(w.way[k].y, w.way[k - 1].y + 1e-4f, "the way only goes down");
    }

    [Test]
    public void AFlightOrLandingHighOverTheGroundHasARibRailOnItsOuterSide()
    {
        var t = Cliff(out var ground);
        var w = TerraceFlights.Lay(t, ground);
        foreach (var f in w.flights)
        {
            if (f.rail == 0) continue;
            var right = f.Turn * Vector3.right;
            Assert.Greater(f.rail * right.x, 0f, "the rail on the side away from the face");
            var r = BoneKit.Flight(f.steps, 1, f.head, f.foot, f.rail);
            Assert.That(r.near.Any(x => x.look == "bone.rib" && Mathf.Abs(x.at.x - (f.rail > 0 ? r.frontage - BoneKit.RailIn : BoneKit.RailIn)) < 0.01f), "rib posts along that side");
        }
        Assert.That(w.flights.Skip(1).All(f => f.rail != 0), "the lower flights stand high over the ground below the cliff and are railed");
        Assert.That(w.landings.Skip(1).All(l => l.rail), "and so are their landings");
        Assert.Greater(BoneKit.Landing(4f, 3f, 1, true).near.Count(x => x.look == "bone.rib"), BoneKit.Landing(4f, 3f, 1).near.Count(x => x.look == "bone.rib"));
    }

    [Test]
    public void TheSameStairIsLaidTheSameTwice()
    {
        var t = Cliff(out var ground);
        Assert.AreEqual(TerraceFlights.Lay(t, ground).ToString() + string.Join(";", TerraceFlights.Lay(t, ground).way), TerraceFlights.Lay(t, ground).ToString() + string.Join(";", TerraceFlights.Lay(t, ground).way));
    }

    [Test]
    public void AFlightsRampRunsFromItsFootToItsHeadStep()
    {
        var f = new TerraceFlights.Flight { headAt = Vector2.up * 9.9f, footAt = Vector2.zero, steps = 18 };
        var (centre, size, turn) = TerraceFlights.RampOf(f)[0];
        var top = centre + turn * (Vector3.up * (size.y * 0.5f));
        var foot = top - turn * (Vector3.forward * (size.z * 0.5f));
        var head = top + turn * (Vector3.forward * (size.z * 0.5f));
        Assert.AreEqual(0f, foot.y, 0.01f, "the ramp meets the ground at the foot");
        Assert.AreEqual(f.Rise, head.y, 0.01f, "and the landing at the head");
        Assert.Less(Mathf.Atan2(f.Rise, f.Run) * Mathf.Rad2Deg, 30f);
    }

    [Test]
    public void EachLandingIsWalledButWhereItJoinsTheStreetOrAFlight()
    {
        var t = Cliff(out var ground);
        var w = TerraceFlights.Lay(t, ground);
        foreach (var l in w.landings)
        {
            var kerbs = TerraceFlights.FloorOf(l).Skip(1).ToList();
            Assert.GreaterOrEqual(kerbs.Count, 3, "kerbed round but where it is joined");
            foreach (var (at, half) in l.open)
                foreach (var (centre, size, turn) in kerbs)
                {
                    var c = l.Corner + l.Turn * centre;
                    var reach = l.Turn * size;
                    float r = Mathf.Max(Mathf.Abs(reach.x), Mathf.Abs(reach.z)) * 0.5f;
                    Assert.Greater((new Vector2(c.x, c.z) - at).magnitude, half - r - 0.2f > 0f ? 0.5f : 0f, "no kerb across a way in");
                }
        }
        Assert.AreEqual(1, TerraceFlights.RampOf(w.flights[0]).Count, "a ramp, no kerbs: a kerb along it stopped the walker at its head");
    }
}

[Category("Long")]
public class TerraceFlightsCityTests
{
    static readonly (int seed, string which)[] Stairs = { (9, "bone"), (3, "bone"), (1, "bone") };

    [Test]
    public void EveryPlanStairIsLaidDownItsFace([ValueSource(nameof(Stairs))] (int seed, string which) city)
    {
        CityPlanTests.OnlyInPlay(city.seed, city.which);
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        foreach (var t in plan.stairs)
        {
            var w = TerraceFlights.Lay(t, shape.Height);
            TestContext.Out?.WriteLine($"{plan.name}: {w}");
            Assert.IsNotEmpty(w.flights, t.street.name);
            Assert.That(w.flights.All(f => f.steps <= TerraceFlights.MostSteps), t.street.name);
            Assert.AreEqual(t.foot.y, w.flights[w.flights.Count - 1].y0, BoneKit.StairRiser * 0.5f + 1e-3f, t.street.name);
            Assert.AreEqual(w.ToString(), TerraceFlights.Lay(t, shape.Height).ToString(), "the same twice");
        }
    }
}
