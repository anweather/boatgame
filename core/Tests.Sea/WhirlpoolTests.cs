// Whirlpools in the core (B162; pulling harder since B367 to hold the boats made faster by B362: a raft sailing past escapes from about as near as before B362): a raft adrift five minutes from 50, 150 and 300 m off a whirlpool's middle near its strongest, and one sailing eight minutes past it before a wind level 1 on flat water at those distances on either side, where each ends (drawn in, carried round, clear); the field's shape; the cycle and its warning; the places for seeds 1 to 5, kept off the village's waters, the dock and the crossing to the forest island; the same every run.
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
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

    const float AdriftMinutes = 5f, SailMinutes = 8f;
    static readonly float[] Offs = { 50f, 150f, 300f };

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

    public static Run Raft(float off, bool sail, float side = 1f) => Sailed(BoatDesign.Raft, off, sail, side);

    public static Run Sailed(BoatDesign design, float off, bool sail, float side = 1f)
    {
        var pool = Pool();
        var weather = new SeaWeather { windStrength = sail ? 1f : 0f, windToward = Vector2.up };
        var waves = new SeaWaves();
        var sea = new OpenSea(waves) { whirlpools = new WhirlpoolWaters(pool), worldFrom = pool.NextPeak(0.0) - 60.0 };
        var start = sail ? new Vector3(side * off, 0f, -Mathf.Sqrt(Mathf.Max(0f, Whirlpool.Reach * Whirlpool.Reach - off * off)) - 30f) : new Vector3(off, 0f, 0f);
        var boat = new CoreBoat(design, sea, start) { wind = sail ? weather.Wind : Vector3.zero };
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -design.length * 0.3f), HasTiller = sail });
        boat.step.Sail.set = sail ? 1f : 0f;
        boat.LayOnSea();
        var mark = new Vector3(start.x, 0f, 10000f);
        var track = Vector3.zero;
        float nearest = float.MaxValue, turned = 0f;
        float last = Mathf.Atan2(start.z, start.x);
        int steps = Mathf.RoundToInt((sail ? SailMinutes : AdriftMinutes) * 60f / CoreBody.PhysicsStep);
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

    static string Say(Run r) => $"ends {r.end:0} m from the middle ({r.Ending}), nearest {r.nearest:0} m, {r.turned:0} deg round it, {r.made:0} m from where it began";

    static readonly System.Lazy<Dictionary<string, Run>> Runs = new System.Lazy<Dictionary<string, Run>>(() =>
    {
        var cases = new List<(string key, float off, bool sail, float side)>();
        foreach (float off in Offs) cases.Add(($"adrift {off:0}", off, false, 1f));
        foreach (float off in Offs)
        {
            cases.Add(($"sail {off:0} with", off, true, 1f));
            cases.Add(($"sail {off:0} against", off, true, -1f));
        }
        cases.Add(("sail 150 with again", 150f, true, 1f));
        var ends = new Run[cases.Count];
        System.Threading.Tasks.Parallel.For(0, cases.Count, i => ends[i] = Raft(cases[i].off, cases[i].sail, cases[i].side));
        var into = new Dictionary<string, Run>();
        for (int i = 0; i < cases.Count; i++) into[cases[i].key] = ends[i];
        return into;
    });

    [Test]
    [Category("Long")]
    public void ARaftAdriftNearTheMiddleIsDrawnInFurtherOutCaughtAndPastTheEdgeLeftAlone()
    {
        var near = Runs.Value["adrift 50"];
        var mid = Runs.Value["adrift 150"];
        var far = Runs.Value["adrift 300"];
        TestContext.Out?.WriteLine($"adrift, no sail, from a minute before the whirlpool's strongest, after {AdriftMinutes} min:");
        TestContext.Out?.WriteLine($"  from 50 m: {Say(near)}");
        TestContext.Out?.WriteLine($"  from 150 m: {Say(mid)}");
        TestContext.Out?.WriteLine($"  from 300 m: {Say(far)}");
        Assert.AreEqual("drawn in", near.Ending);
        Assert.AreNotEqual("clear", mid.Ending, "B367: pulling to match the faster boats, from 150 m it draws a raft adrift in");
        Assert.Greater(Mathf.Abs(mid.turned), 60f);
        Assert.Less(mid.end, 150f);
        Assert.AreEqual("clear", far.Ending);
        Assert.Less(far.made, 1f);
    }

    [Test]
    public void ARaftSailingPastBeforeTheWindGetsClearUnlessItGoesNearTheMiddle()
    {
        TestContext.Out?.WriteLine($"under sail before a wind level 1 on flat water, on a line passing the middle, from a minute before its strongest, after {SailMinutes} min:");
        var ends = new Dictionary<string, Run>();
        foreach (float off in Offs)
            foreach (var way in new[] { "with", "against" })
            {
                var r = Runs.Value[$"sail {off:0} {way}"];
                string key = $"{off:0} m, {(way == "with" ? "with the turning" : "against it")}";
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
        var a = Runs.Value["sail 150 with"];
        var b = Runs.Value["sail 150 with again"];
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
        const float range = 25000f;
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
            Assert.AreEqual(Places(seed, 25000f), Places(seed, 25000f));
        var a = new List<Whirlpool>();
        var b = new List<Whirlpool>();
        Whirlpools.For(1, 3, 2, a);
        Whirlpools.For(1, 3 + World.SquaresAround, 2, b);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++) Assert.AreEqual(a[i].centre.x + World.Around, b[i].centre.x, 1e-2f);
    }

    public static float EscapesFrom(BoatDesign design, float side)
    {
        var offs = new List<float>();
        for (float o = 10f; o <= 250f; o += 10f) offs.Add(o);
        var ends = new Run[offs.Count];
        System.Threading.Tasks.Parallel.For(0, offs.Count, i => ends[i] = Sailed(design, offs[i], true, side));
        float from = Whirlpool.Reach;
        for (int i = offs.Count - 1; i >= 0 && ends[i].Ending == "clear"; i--) from = offs[i];
        return from;
    }

    [Test]
    public void TheRaftEscapesFromWhereItDidBeforeTheBoatsWereMadeFasterAndTheCanoeIsSaid()
    {
        var cases = new (string name, BoatDesign d, float side, float before)[]
        {
            ("the raft with the turning", BoatDesign.Raft, 1f, EscapedBeforeB362[0]),
            ("the raft against it", BoatDesign.Raft, -1f, EscapedBeforeB362[1]),
            ("the canoe with the turning", BoatDesign.Canoe, 1f, EscapedBeforeB362[2]),
            ("the canoe against it", BoatDesign.Canoe, -1f, EscapedBeforeB362[3]),
        };
        var now = new float[cases.Length];
        for (int i = 0; i < cases.Length; i++)
        {
            now[i] = EscapesFrom(cases[i].d, cases[i].side);
            TestContext.Out?.WriteLine($"{cases[i].name}: sails clear from {now[i]:0} m off the middle and further (before B362 from {cases[i].before:0} m, after it {EscapedAfterB362[i]:0} m); from 250 m it {Say(Sailed(cases[i].d, 250f, true, cases[i].side))}");
        }
        for (int i = 0; i < 2; i++) Assert.AreEqual(cases[i].before, now[i], 30f, cases[i].name);
    }

    static readonly float[] EscapedBeforeB362 = { 70f, 180f, 260f, 190f }, EscapedAfterB362 = { 10f, 10f, 260f, 240f };
}
