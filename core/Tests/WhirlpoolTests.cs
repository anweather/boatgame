// Whirlpools in the core (B162): a raft adrift at 50, 150 and 300 m from a whirlpool's middle at its strongest, and one sailing past before a wind level 1 at those distances on either side, where each ends after five minutes (drawn in, carried round, clear); the field's shape; the cycle and its warning; the places for seeds 1 to 5, kept off the village's waters, the dock and the crossing to the forest island; the same every run.
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class WhirlpoolTests
{
    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    const float Minutes = 5f;

    public struct Run
    {
        public float end, nearest, turned, made;
        public string Ending => end < 2f * Whirlpool.Core ? "drawn in" : end >= Whirlpool.Reach ? "clear" : "carried round";
    }

    static float BestSheet(Sail sail)
    {
        var w = sail.ApparentWind;
        if (w.sqrMagnitude < 0.01f) return sail.sheet;
        float free = Mathf.Abs(Mathf.Atan2(w.x, -w.z) * Mathf.Rad2Deg);
        return Mathf.Clamp(free - 20f, sail.minBoom, sail.maxBoom);
    }

    static Whirlpool Pool() => new Whirlpool { centre = Vector2.zero, turning = 1f, phase = 0.25f };

    public static Run Raft(float off, bool sail, float side = 1f)
    {
        var pool = Pool();
        var weather = new SeaWeather { windStrength = sail ? 1f : 0f, windToward = Vector2.up };
        var waves = new SeaWaves();
        if (sail) waves.Build(7, weather);
        var sea = new OpenSea(waves) { whirlpools = new WhirlpoolWaters(pool), worldFrom = pool.NextPeak(0.0) - 60.0 };
        var start = sail ? new Vector3(side * off, 0f, -Whirlpool.Reach - 120f) : new Vector3(off, 0f, 0f);
        var boat = new CoreBoat(BoatDesign.Raft, sea, start) { wind = sail ? weather.Wind : Vector3.zero };
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -1.2f), HasTiller = sail });
        boat.step.Sail.set = sail ? 1f : 0f;
        boat.LayOnSea();
        var mark = new Vector3(start.x, 0f, 10000f);
        var track = Vector3.zero;
        float nearest = float.MaxValue, turned = 0f;
        float last = Mathf.Atan2(start.z, start.x);
        int steps = Mathf.RoundToInt(Minutes * 60f / CoreBody.PhysicsStep);
        for (int i = 0; i < steps; i++)
        {
            if (sail)
            {
                var p = boat.body.position;
                var to = new Vector3(mark.x - p.x, 0f, mark.z - p.z);
                var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up);
                var going = boat.body.velocity;
                going.y = 0f;
                track = Vector3.Lerp(track, going, 1f - Mathf.Exp(-CoreBody.PhysicsStep / 3f));
                if (track.magnitude > 0.4f && Vector3.Angle(track, fwd) < 70f) fwd = track;
                boat.step.Sail.sheet = Mathf.MoveTowards(boat.step.Sail.sheet, BestSheet(boat.step.Sail), 40f * CoreBody.PhysicsStep);
                float yawRate = boat.body.angularVelocity.y * Mathf.Rad2Deg;
                boat.steer = Mathf.Clamp(Vector3.SignedAngle(fwd, to, Vector3.up) / 40f - yawRate / 60f, -1f, 1f);
            }
            boat.Tick();
            var at = new Vector2(boat.body.position.x, boat.body.position.z);
            nearest = Mathf.Min(nearest, at.magnitude);
            float now = Mathf.Atan2(at.y, at.x);
            turned += Mathf.DeltaAngle(last * Mathf.Rad2Deg, now * Mathf.Rad2Deg);
            last = now;
        }
        var end = new Vector2(boat.body.position.x, boat.body.position.z);
        return new Run { end = end.magnitude, nearest = nearest, turned = turned, made = (end - new Vector2(start.x, start.z)).magnitude };
    }

    static string Say(Run r) => $"ends {r.end:0} m from the middle ({r.Ending}), nearest {r.nearest:0} m, carried {r.turned:0} deg round it, {r.made:0} m from where it began";

    [Test]
    public void ARaftAdriftNearTheMiddleIsDrawnInFurtherOutCarriedRoundAndPastTheEdgeLeftAlone()
    {
        var near = Raft(50f, false);
        var mid = Raft(150f, false);
        var far = Raft(300f, false);
        TestContext.Out?.WriteLine($"adrift, no sail, at the whirlpool's strongest, after {Minutes} min:");
        TestContext.Out?.WriteLine($"  from 50 m: {Say(near)}");
        TestContext.Out?.WriteLine($"  from 150 m: {Say(mid)}");
        TestContext.Out?.WriteLine($"  from 300 m: {Say(far)}");
        Assert.AreEqual("drawn in", near.Ending);
        Assert.AreEqual("carried round", mid.Ending);
        Assert.Greater(Mathf.Abs(mid.turned), 60f);
        Assert.Less(mid.end, 150f);
        Assert.AreEqual("clear", far.Ending);
        Assert.Less(far.made, 1f);
    }

    [Test]
    public void ARaftSailingPastBeforeTheWindGetsClearUnlessItGoesNearTheMiddle()
    {
        TestContext.Out?.WriteLine($"under sail before a wind level 1, on a line passing the middle, after {Minutes} min:");
        var ends = new Dictionary<string, Run>();
        foreach (float off in new[] { 50f, 150f, 300f })
            foreach (float side in new[] { 1f, -1f })
            {
                var r = Raft(off, true, side);
                string key = $"{off:0} m, {(side > 0f ? "with the turning" : "against it")}";
                ends[key] = r;
                TestContext.Out?.WriteLine($"  {key}: {Say(r)}");
            }
        Assert.AreNotEqual("clear", ends["50 m, with the turning"].Ending);
        Assert.AreNotEqual("clear", ends["50 m, against it"].Ending);
        Assert.AreEqual("clear", ends["150 m, with the turning"].Ending);
        Assert.AreEqual("clear", ends["300 m, with the turning"].Ending);
        Assert.AreEqual("clear", ends["300 m, against it"].Ending);
        Assert.Greater(ends["300 m, against it"].nearest, 280f);
    }

    [Test]
    public void TheSameRaftEndsInTheSamePlaceEveryRun()
    {
        var a = Raft(150f, true);
        var b = Raft(150f, true);
        TestContext.Out?.WriteLine($"150 m under sail, twice: {a.end:0.000000} and {b.end:0.000000} m, {a.turned:0.000000} and {b.turned:0.000000} deg");
        Assert.AreEqual(a.end, b.end);
        Assert.AreEqual(a.turned, b.turned);
    }

    [Test]
    public void TheWaterTurnsAndDrawsInStrongestNearTheMiddleAndNotAtAllPastTheEdge()
    {
        var pool = Pool();
        double peak = pool.NextPeak(0.0);
        var line = new StringBuilder("at the strongest, round / in / down (m/s):");
        foreach (float r in new[] { 5f, 28f, 50f, 100f, 150f, 200f, 250f, 259f, 261f, 300f })
        {
            var f = pool.Flow(new Vector2(r, 0f), peak);
            line.Append($" {r:0} m {f.z:0.00} / {-f.x:0.00} / {-f.y:0.00};");
        }
        TestContext.Out?.WriteLine(line.ToString());
        TestContext.Out?.WriteLine($"the dip at the middle {pool.Dip(Vector2.zero, peak):0.00} m, at 100 m {pool.Dip(new Vector2(100f, 0f), peak):0.0000} m");
        Assert.AreEqual(Vector3.zero, pool.Flow(new Vector2(Whirlpool.Reach + 1f, 0f), peak));
        Assert.AreEqual(Vector3.zero, pool.Flow(new Vector2(0f, -400f), peak));
        float atCore = pool.Flow(new Vector2(Whirlpool.Core, 0f), peak).z;
        Assert.AreEqual(Whirlpool.Swirl, atCore, 1e-3f);
        float last = atCore;
        foreach (float r in new[] { 50f, 100f, 150f, 200f, 250f })
        {
            var f = pool.Flow(new Vector2(r, 0f), peak);
            Assert.Less(f.z, last);
            Assert.Less(f.x, 0f);
            last = f.z;
        }
        Assert.Less(pool.Flow(new Vector2(0f, 100f), peak).x, 0f, "it turns one way all round");
        var other = new Whirlpool { centre = Vector2.zero, turning = -1f, phase = 0.25f };
        Assert.Less(other.Flow(new Vector2(100f, 0f), peak).z, 0f, "the other way round");
    }

    [Test]
    public void ItIsStrongestAtFixedTimesAndItsFoamSpreadsBeforeThePull()
    {
        var pool = Pool();
        double peak = pool.NextPeak(0.0);
        var line = new StringBuilder($"period {Whirlpool.Period / 60f:0} min; minutes from the strongest: strength, foam's reach (m):");
        float foamPeak = 0f;
        double foamAt = 0.0;
        for (int m = -15; m <= 15; m += 3)
        {
            double t = peak + m * 60.0;
            line.Append($" {m}: {pool.Strength(t):0.00}, {pool.FoamReach(t):0};");
        }
        for (double t = peak - 900.0; t <= peak + 900.0; t += 10.0)
            if (pool.FoamReach(t) > foamPeak) { foamPeak = pool.FoamReach(t); foamAt = t; }
        TestContext.Out?.WriteLine(line.ToString());
        TestContext.Out?.WriteLine($"the foam is widest {(peak - foamAt) / 60.0:0.0} min before the pull is strongest; at slack the strength is {pool.Strength(peak + Whirlpool.Period * 0.5):0.00}");
        Assert.AreEqual(1f, pool.Strength(peak), 1e-4f);
        Assert.AreEqual(Whirlpool.Least, pool.Strength(peak + Whirlpool.Period * 0.5), 1e-4f);
        Assert.AreEqual(pool.Strength(peak), pool.Strength(peak + Whirlpool.Period), 1e-4f);
        Assert.AreEqual(Whirlpool.FoamLead, peak - foamAt, 10.0);
        Assert.Greater(pool.FoamReach(peak - 600.0), pool.FoamReach(peak + 600.0));
        Assert.AreEqual(peak + Whirlpool.Period, pool.NextPeak(peak + 1.0), 1e-6);
    }

    static string Places(int seed, float range)
    {
        var found = new List<Whirlpool>();
        Whirlpools.Near(seed, IslandPlan.Home(seed).DockHead, range, found);
        found.Sort((a, b) => Whirlpools.DockOffset(seed, a.centre).CompareTo(Whirlpools.DockOffset(seed, b.centre)));
        var s = new StringBuilder();
        foreach (var w in found)
            s.Append($"{w.where} at ({w.centre.x:0}, {w.centre.y:0}), {Whirlpools.DockOffset(seed, w.centre):0} m from the dock, {Whirlpools.CrossingOffset(seed, w.centre):0} m off the crossing, turning {(w.turning > 0f ? "left" : "right")}, strongest at {w.NextPeak(0.0) / 60.0:0.0} min; ");
        return $"{found.Count}: {s}";
    }

    [Test]
    public void ForSeedsOneToFiveAFewWhirlpoolsLieOffTheVillageTheDockAndTheCrossing()
    {
        const float range = 15000f;
        for (int seed = 1; seed <= 5; seed++)
        {
            var found = new List<Whirlpool>();
            Whirlpools.Near(seed, IslandPlan.Home(seed).DockHead, range, found);
            float dock = float.MaxValue, crossing = float.MaxValue;
            foreach (var w in found)
            {
                dock = Mathf.Min(dock, Whirlpools.DockOffset(seed, w.centre));
                crossing = Mathf.Min(crossing, Whirlpools.CrossingOffset(seed, w.centre));
                Assert.GreaterOrEqual(Whirlpools.DockOffset(seed, w.centre), Whirlpools.VillageClear + Whirlpool.Reach);
                Assert.GreaterOrEqual(Whirlpools.CrossingOffset(seed, w.centre), Whirlpools.CrossingClear + Whirlpool.Reach);
                var near = new List<IslandPlan>();
                IslandPlan.Near(seed, w.centre, 1f, near);
                foreach (var p in near) Assert.Less(p.Height(w.centre), Whirlpools.DeepEnough);
            }
            TestContext.Out?.WriteLine($"seed {seed}, within {range / 1000f:0} km of the dock, {Places(seed, range)}");
            TestContext.Out?.WriteLine($"  nearest the dock {dock:0} m, nearest the crossing's line {crossing:0} m");
            Assert.Greater(found.Count, 0, "a few to find");
            Assert.Less(found.Count, 25, "only a few");
        }
    }

    [Test]
    public void ThePlacesAreTheSameEveryRun()
    {
        for (int seed = 1; seed <= 5; seed++)
            Assert.AreEqual(Places(seed, 15000f), Places(seed, 15000f));
        var a = new List<Whirlpool>();
        var b = new List<Whirlpool>();
        Whirlpools.For(1, 3, 2, a);
        Whirlpools.For(1, 3 + World.SquaresAround, 2, b);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++) Assert.AreEqual(a[i].centre.x + World.Around, b[i].centre.x, 1e-2f);
    }
}
