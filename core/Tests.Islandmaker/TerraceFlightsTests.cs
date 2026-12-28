// The terrace stairs laid as a switchback down the face (C91): the steps shared evenly among flights of at most MostSteps, ending at the foot's height; down a cliff each flight runs along the face a lane farther out than the one above it, turning back on a landing at its foot, no tread under the ground, a rib rail on the outer side of a flight or landing over 2 m above the ground, the arch at the first head and the fan at the last foot, the walker's way from the street down every flight to the foot, a walker following it (to WayReach of each point) on the stair all the way down and up again (C91: off a spur like Rik's Kame Rib, the second flight 17 m out and a 20 m landing between); a landing carried down only where its support stands on the ground, not on the face (Perinen's head landing); the same stair laid twice is the same; and every plan stair of the bone cities in play laid on its island's ground, said for each.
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

    const float SpurTop = 16.8f, SpurFoot = 9.6f, Pace = 0.05f;

    static CityStair Spur(out System.Func<Vector2, float> ground)
    {
        var street = new CityStreet { name = "Spur Rib", way = new Way { halfWidth = 3f } };
        street.way.points.Add(new Vector3(-20f, SpurTop, 0f));
        street.way.points.Add(new Vector3(0f, SpurTop, 0f));
        float slope = BoneKit.StairRiser / BoneKit.StairTread, flight = 12 * BoneKit.StairRiser;
        ground = p =>
        {
            float lane = Mathf.Abs(p.y), x = p.x - TerraceFlights.OffTheEdgeFrom;
            if (lane < 10f) return x < 0f ? SpurTop : Mathf.Max(2f, SpurTop - BoneKit.StairRiser - x * slope);
            if (lane < 18f) return 2f;
            return Mathf.Min(SpurFoot + flight - BoneKit.StairRiser, SpurFoot - BoneKit.StairRiser + Mathf.Max(0f, x) * slope);
        };
        return new CityStair { street = street, top = new Vector3(0f, SpurTop, 0f), foot = new Vector3(3f, SpurFoot, 0f) };
    }

    static bool OnTheStair(TerraceFlights.Way w, Vector2 p)
    {
        foreach (var l in w.landings)
        {
            var d = p - new Vector2(l.Corner.x, l.Corner.z);
            var x = l.Turn * Vector3.right;
            var z = l.Turn * Vector3.forward;
            float along = d.x * x.x + d.y * x.z, deep = d.x * z.x + d.y * z.z;
            if (along >= 0f && along <= l.wide && deep >= 0f && deep <= l.deep) return true;
            float o = TerraceFlights.Overlap;
            if (along >= -o && along <= l.wide + o && deep >= -o && deep <= l.deep + o && l.open.Any(g => (g.at - p).magnitude <= g.half + o)) return true;
        }
        var street = w.stair.street.way;
        for (int k = 1; k < street.points.Count; k++)
        {
            var a = new Vector2(street.points[k - 1].x, street.points[k - 1].z);
            var b = new Vector2(street.points[k].x, street.points[k].z);
            float u = Mathf.Clamp01(Vector2.Dot(p - a, b - a) / (b - a).sqrMagnitude);
            if ((a + (b - a) * u - p).magnitude <= street.halfWidth) return true;
        }
        var last = w.flights[w.flights.Count - 1];
        foreach (var f in w.flights)
        {
            var d = p - f.footAt;
            var right = new Vector2(f.Up.y, -f.Up.x);
            float up = Vector2.Dot(d, f.Up), across = Mathf.Abs(Vector2.Dot(d, right));
            float from = f == last ? -TerraceFlights.PastTheFoot - BoneKit.StairTread : -BoneKit.StairTread * 0.5f;
            if (up >= from && up <= f.Run && across <= BoneKit.StairWide * 0.5f - 0.3f) return true;
        }
        return false;
    }

    internal static string Walked(TerraceFlights.Way w, bool up)
    {
        var way = w.way.Select(q => new Vector2(q.x, q.z)).ToList();
        if (up) way.Reverse();
        var at = way[0];
        int next = 1;
        for (int k = 0; k < 100000; k++)
        {
            while (next < way.Count && (way[next] - at).magnitude < TerraceFlights.WayReach) next++;
            if (next >= way.Count) return null;
            if (next >= 2 && next <= way.Count - 2 && !OnTheStair(w, at)) return $"{(up ? "up" : "down")}: off the stair at {at} heading for way point {next} of {way.Count} ({way[next]})";
            var to = way[next] - at;
            at += to.magnitude <= Pace ? to : to.normalized * Pace;
        }
        return "never reached the end";
    }

    [Test]
    public void AWalkerFollowingTheWayStaysOnTheStairDownAndUp()
    {
        foreach (var t in new[] { Cliff(out var cliff), Spur(out var spur) })
        {
            var ground = t.street.name == "Spur Rib" ? spur : cliff;
            var w = TerraceFlights.Lay(t, ground);
            Assert.IsTrue(w.room, w.ToString());
            Assert.IsNull(Walked(w, false), w.ToString());
            Assert.IsNull(Walked(w, true), w.ToString());
        }
    }

    [Test]
    public void OffASpurTheSecondFlightStandsFarOutAndItsLandingBridgesTheGap()
    {
        var t = Spur(out var ground);
        var w = TerraceFlights.Lay(t, ground);
        Assert.AreEqual(TerraceFlights.Runs.OffTheEdge, w.runs, w.ToString());
        Assert.AreEqual(2, w.flights.Count, w.ToString());
        Assert.Greater(w.flights[1].lane - w.flights[0].lane, 15f, "Rik's Kame Rib: the flights far apart over a gully");
        Assert.Greater(w.landings[1].wide, 15f);
        Assert.IsTrue(w.Fits, w.ToString());
    }

    [Test]
    public void ALandingIsCarriedDownOnlyWhereItsSupportStandsOnTheGroundNotOnTheFace()
    {
        var t = Cliff(out _);
        float steep = 2.2f;
        System.Func<Vector2, float> face = p => Mathf.Clamp(Top - (p.x - 0.5f) * steep, Foot, Top);
        var w = TerraceFlights.Lay(t, face);
        int stood = 0;
        foreach (var l in w.landings)
        {
            var r = BoneKit.Landing(l.wide, l.deep, 1, l.rail);
            int before = r.near.Count;
            TerraceFlights.CarryDown(r, l.Corner, l.Turn, face, true);
            foreach (var column in r.near.Skip(before).GroupBy(x => (x.at.x, x.at.z)))
            {
                var s = column.First();
                s.Bounds(out var lo, out var hi);
                float low = TerraceFlights.Foot(l.Corner, l.Turn, lo, hi, 0f).Min(face), high = TerraceFlights.Foot(l.Corner, l.Turn, lo, hi, 0f).Max(face), near = TerraceFlights.Foot(l.Corner, l.Turn, lo, hi, TerraceFlights.FaceReach).Min(face);
                Assert.LessOrEqual(l.Corner.y + column.Min(x => x.at.y - x.size.y * 0.5f), low + 1e-3f, "down to the ground under it");
                Assert.LessOrEqual(low - near, TerraceFlights.FaceDrop, $"a support at {l.Corner + l.Turn * s.at} ends on the face {low:0.0} m up, the ground {near:0.0} m within reach: it reads as hanging in the air");
                Assert.LessOrEqual(high - low, TerraceFlights.FaceDrop, $"a support at {l.Corner + l.Turn * s.at} stands across the face, {low:0.0} to {high:0.0} m under its foot");
                stood++;
            }
        }
        Assert.Greater(stood, 0, "the landings that stand over the foot of the face are carried down to it");
    }

    [Test]
    public void TheHeadLandingStandsLevelWithTheRimAndARampMeetsItFromTheStreet()
    {
        var t = Cliff(out _);
        const float Bed = 0.3f;
        t.top.y = Top + 1f;
        System.Func<Vector2, float> ground = p => p.x >= 0.5f ? Foot : p.x < 0.2f && Mathf.Abs(p.y) < 3f ? Top - Bed : Top;
        var w = TerraceFlights.Lay(t, ground);
        var head = w.landings[0];
        Assert.GreaterOrEqual(head.y, Top - 1e-3f, "Perinen's head landing lay 0.2 m under the rim of its terrace: a walker coming up met the rim as a ledge");
        var ramp = TerraceFlights.FloorOf(head).Where(b => !b.turn.Equals(Quaternion.identity)).ToList();
        Assert.AreEqual(1, ramp.Count, "a ramp from the street's bed up to the landing");
        var (centre, size, turn) = ramp[0];
        var top = head.Corner + head.Turn * (centre + turn * (Vector3.up * (size.y * 0.5f)));
        var along = head.Turn * (turn * (Vector3.forward * (size.z * 0.5f)));
        float low = Mathf.Min((top - along).y, (top + along).y), high = Mathf.Max((top - along).y, (top + along).y);
        Assert.AreEqual(Top - Bed, low, 0.02f, "from the street's ground");
        Assert.AreEqual(head.y, high, 0.02f, "to the landing's floor");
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
            Assert.That(r.near.Any(x => x.look == "bone.rib" && Mathf.Abs(x.at.x - (f.rail > 0 ? r.frontage - BoneCityStairs.RailIn : BoneCityStairs.RailIn)) < 0.01f), "rib posts along that side");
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
    const float LowStair = 1f;
    static readonly (int seed, string which)[] Stairs = { (9, "bone"), (3, "bone"), (1, "bone"), (6, "chalk") };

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
            Assert.AreEqual(t.foot.y, w.flights[w.flights.Count - 1].y0, BoneKit.StairRiser * (t.top.y - t.foot.y < LowStair ? 1f : 0.5f) + 1e-3f, t.street.name);
            Assert.AreEqual(w.ToString(), TerraceFlights.Lay(t, shape.Height).ToString(), "the same twice");
            if (!w.Fits) continue;
            Assert.IsNull(TerraceFlightsTests.Walked(w, false), w.ToString());
            Assert.IsNull(TerraceFlightsTests.Walked(w, true), w.ToString());
        }
    }
}
