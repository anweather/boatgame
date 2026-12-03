using NUnit.Framework;
using UnityEngine;

public class SeaSeamTests
{
    const int Seed = 1, Points = 200;
    const float Step = 0.25f;
    static readonly Vector2 Round = new Vector2(World.Around, 0f);
    static readonly Vector2[] Offsets = { Vector2.zero, new Vector2(3.5f, -2.25f), new Vector2(-11f, 7.5f) };

    sealed class Here
    {
        public readonly SeaWaves waves = new();
        public readonly SwellBend bend = new();
        public readonly StormSwell storms = new();
        readonly float[] energy = new float[SeaWaves.BankSize];

        public Here() => waves.Bank(Seed);

        public void Set(SeaWeather weather, double world, PaceSettings pace, Vector2 view, double originX)
        {
            bend.Find(Seed, view, weather.swellToward);
            storms.Find(Seed, pace.Weather(world), pace, view, false);
            waves.bend = bend;
            waves.storms = storms.count > 0 ? storms : null;
            waves.WindSea(weather, energy);
            waves.Set(energy, weather);
            waves.Advance(world, originX, view.y);
        }

        public float Height(Vector2 x) => waves.Sample(x).height;

        public Vector2 Slope(Vector2 x) => new Vector2(Height(x + new Vector2(Step, 0f)) - Height(x - new Vector2(Step, 0f)), Height(x + new Vector2(0f, Step)) - Height(x - new Vector2(0f, Step))) / (2f * Step);

        public float Foam(Vector2 x)
        {
            var dx = (waves.Displacement(x + new Vector2(Step, 0f)) - waves.Displacement(x - new Vector2(Step, 0f))) / (2f * Step);
            var dz = (waves.Displacement(x + new Vector2(0f, Step)) - waves.Displacement(x - new Vector2(0f, Step))) / (2f * Step);
            return Mathf.Max(0f, 1f - ((1f + dx.x) * (1f + dz.z) - dx.z * dz.x));
        }
    }

    static SeaWeather Weather(int seed, double world, PaceSettings pace) =>
        SeaWaves.WithFarSwell(new SeaWeather { windStrength = 3f, windToward = new Vector2(0.6f, 0.8f), swellHeight = 1.5f, swellLength = 120f, swellToward = new Vector2(0.6f, 0.8f) }, seed, pace.Weather(world), 1f);

    static double Time(PaceSettings pace, int t) => Storms.QuietSeconds(pace) + t * Storms.Period(pace) / 4.0 + 123.25;

    static Vector2[] Views()
    {
        var views = new Vector2[Points];
        int n = 0;
        var near = new System.Collections.Generic.List<IslandPlan>();
        IslandPlan.Near(Seed, new Vector2(World.East, 0f), World.SeamBand + 60000f, near);
        foreach (var p in near)
        {
            if (n >= Points / 2) break;
            var at = p.centre + new Vector2(1500f + n * 37.5f, -n * 21.25f);
            if (at.x < World.West + World.Half) at.x += World.Around;
            if (Mathf.Abs(at.x - World.East) < World.SeamBand * 0.95f) views[n++] = at;
        }
        for (int k = 0; n < Points; k++) views[n++] = new Vector2(World.East - World.SeamBand + 200f + k * (2f * World.SeamBand - 400f) / (Points - 1), k * 311.5f - 15000f);
        return views;
    }

    [Test]
    public void InTheBandTheSeaIsTheSameAtXAndAtXLessTheWorldsWidth()
    {
        var pace = PaceSettings.Default;
        Here at = new(), less = new();
        float height = 0f, slope = 0f, foam = 0f, most = 0f;
        int bent = 0, stormy = 0;
        for (int t = 0; t < 4; t++)
        {
            double world = Time(pace, t);
            var weather = Weather(Seed, world, pace);
            foreach (var view in Views())
            {
                at.Set(weather, world, pace, view, view.x);
                less.Set(weather, world, pace, view - Round, (double)view.x - World.Around);
                Assert.AreEqual(at.bend.count, less.bend.count, $"the islands bending the swell at ({view.x}, {view.y})");
                Assert.AreEqual(at.storms.count, less.storms.count, "the storms' swells");
                if (at.bend.count > 0) bent++;
                if (at.storms.count > 0) stormy++;
                foreach (var o in Offsets)
                {
                    height = Mathf.Max(height, Mathf.Abs(at.Height(o) - less.Height(o)));
                    slope = Mathf.Max(slope, (at.Slope(o) - less.Slope(o)).magnitude);
                    foam = Mathf.Max(foam, Mathf.Abs(at.Foam(o) - less.Foam(o)));
                    most = Mathf.Max(most, Mathf.Abs(at.Height(o)));
                }
            }
        }
        TestContext.Out?.WriteLine($"in the band at the seam ({World.SeamBand / 1000f:0} km either side), the sea at x and x - {World.Around / 1000f:0} km, {Points} places at 4 times ({bent} with the swell bent round islands, {stormy} with a storm's swell): height at most {height * 1000f:0.000} mm apart (the sea up to {most:0.00} m), slope {slope:0.000000}, foam {foam:0.000000}");
        Assert.Greater(bent, 0, "some places with the bent swell");
        Assert.Less(height, 0.001f, "the height under 1 mm apart");
        Assert.Less(slope, 0.001f, "the slope");
        Assert.Less(foam, 0.001f, "the foam");
    }

    [Test]
    public void AtTheBandsEdgesTheSeaIsTheSeaOutsideToTheBit()
    {
        var pace = PaceSettings.Default;
        double world = Time(pace, 1);
        var weather = Weather(Seed, world, pace);
        float inner = World.East - World.SeamBand, outer = World.East + World.SeamBand;
        foreach (var (view, edge, way) in new[] { (inner + 3000f, inner, -1f), (outer - World.Around - 3000f, outer - World.Around, 1f) })
        {
            var here = new Here();
            here.Set(weather, world, pace, new Vector2(view, 2000f), view);
            Assert.AreEqual(0f, here.waves.SeamShare(edge), "the fade's end at the edge");
            var points = new System.Collections.Generic.List<Vector2>();
            for (int k = 0; k < 40; k++) points.Add(new Vector2(edge - view + k * 50f * way, k * 7.5f));
            var h = new float[points.Count];
            var d = new Vector3[points.Count];
            var v = new Vector3[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                h[i] = here.Height(points[i]);
                d[i] = here.waves.Displacement(points[i]);
                v[i] = here.waves.Velocity(points[i]);
            }
            var scrambled = here.waves.phaseOther;
            for (int i = 0; i < scrambled.Length; i++) scrambled[i] += 1.25f;
            for (int i = 0; i < points.Count; i++)
            {
                Assert.AreEqual(h[i], here.Height(points[i]), $"the height at the edge and outside, from {view}");
                Assert.AreEqual(d[i], here.waves.Displacement(points[i]), "the displacement");
                Assert.AreEqual(v[i], here.waves.Velocity(points[i]), "the velocity");
            }
        }
        var east = new Here();
        east.Set(weather, world, pace, new Vector2(World.East - 3000f, 0f), World.East - 3000f);
        Assert.AreEqual(0f, east.waves.SeamShare(inner));
        Assert.AreEqual(0.5f, east.waves.SeamShare(World.East));
        Assert.AreEqual(1f, east.waves.SeamShare(outer));
        var west = new Here();
        west.Set(weather, world, pace, new Vector2(World.West + 3000f, 0f), World.West + 3000f);
        Assert.AreEqual(1f, west.waves.SeamShare(inner - World.Around));
        Assert.AreEqual(0.5f, west.waves.SeamShare(World.West));
        Assert.AreEqual(0f, west.waves.SeamShare(outer - World.Around));
        Assert.AreEqual(0f, east.waves.SeamShare(0.0), "the world's middle, from the east");
        Assert.AreEqual(0f, west.waves.SeamShare(0.0), "and from the west");
    }

    [Test]
    public void TheSwellMidBand()
    {
        var pace = PaceSettings.Default;
        double sumMid = 0, sumOut = 0, swellMid = 0, swellOut = 0;
        int n = 0, turning = 0;
        float turnPerMinute = 0f;
        for (int t = 0; t < 4; t++)
            for (int m = 0; m < 60; m++)
            {
                double world = Time(pace, t) + m * 37.0;
                var weather = Weather(Seed, world, pace);
                Here mid = new(), outside = new();
                mid.Set(weather, world, pace, new Vector2(World.East, 4000f), World.East);
                outside.Set(weather, world, pace, new Vector2(World.East - World.SeamBand - 10000f, 4000f), World.East - World.SeamBand - 10000f);
                for (int k = 0; k < 25; k++)
                {
                    var o = new Vector2(k * 13.7f, k * 9.1f);
                    sumMid += Sq(mid.Height(o));
                    sumOut += Sq(outside.Height(o));
                    n++;
                }
                Here before = new();
                before.Set(Weather(Seed, world - 60.0, pace), world - 60.0, pace, new Vector2(World.East, 4000f), World.East);
                for (int i = 0; i < mid.waves.count; i++)
                {
                    var turn = mid.waves.SeamTurn(i);
                    if ((turn - Vector2.right).magnitude < 1e-3f) continue;
                    float a = mid.waves.waves[i].a, r = (turn + Vector2.right).magnitude * 0.5f;
                    swellMid += Sq(a * r);
                    swellOut += Sq(a);
                    turning++;
                    var was = before.waves.SeamTurn(i);
                    float turned = Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(was.y, was.x) * Mathf.Rad2Deg, Mathf.Atan2(turn.y, turn.x) * Mathf.Rad2Deg));
                    if (a > 0.1f) turnPerMinute = Mathf.Max(turnPerMinute, turned);
                    if (a > 0.1f && m == 0) TestContext.Out?.WriteLine($"  at {t}: wave {i} tag {mid.waves.waves[i].tag:0} {2f * Mathf.PI / mid.waves.waves[i].k:0} m long, {a:0.00} m high: mid-band {a * r:0.00} m, its turn {turned:0.0} degrees a minute");
                }
            }
        float sea = (float)System.Math.Sqrt(sumMid / sumOut), swell = (float)System.Math.Sqrt(swellMid / swellOut);
        TestContext.Out?.WriteLine($"mid-band (at the seam) the sea stands {sea:0.000} times as high as outside the band (its rms height, {n} samples at 240 moments), the waves that do not repeat round the world ({turning / 240.0:0.0} a moment) {swell:0.000} times; the turn of those over 0.1 m high between the two seas moves by up to {turnPerMinute:0.0} degrees a minute");
        Assert.Greater(sea, 0.5f);
        Assert.Less(sea, 1.2f);
    }

    static double Sq(double v) => v * v;
}
