// A raft that moves in the core (T15): on the plain body it settles at its design's waterline in still water, and laid on the sea at the start it floats there rather than being thrown out of it (B134), sails before a steady wind at wind levels 1 and 2 as the scripted run's helm sails it (Probe: steering for a mark by the way it goes, the sheet trimmed as Helm.BestSheet), and turns with its tiller held over; the body is stepped at the project's physics step.
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class RaftTests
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

    static OpenSea Sea(float level, Vector2 toward, out SeaWeather weather)
    {
        weather = new SeaWeather { windStrength = level, windToward = toward };
        var waves = new SeaWaves();
        if (level > 0f) waves.Build(7, weather);
        return new OpenSea(waves);
    }

    static float Afloat(CoreBoat boat)
    {
        float low = -2f, high = 2f;
        for (int i = 0; i < 60; i++)
        {
            float mid = (low + high) * 0.5f;
            var probe = new PlainBody { mass = boat.body.mass, position = new Vector3(0f, mid, 0f), centre = boat.body.centerOfMass };
            boat.water.Step(probe, boat.sea, true, CoreBody.PhysicsStep);
            if (probe.Force.y > boat.body.mass * 9.81f) low = mid;
            else high = mid;
        }
        return (low + high) * 0.5f;
    }

    static float BestSheet(Sail sail)
    {
        var w = sail.ApparentWind;
        if (w.sqrMagnitude < 0.01f) return sail.sheet;
        float free = Mathf.Abs(Mathf.Atan2(w.x, -w.z) * Mathf.Rad2Deg);
        return Mathf.Clamp(free - 20f, sail.minBoom, sail.maxBoom);
    }

    [Test]
    public void TheStepIsTheProjectsFixedTimestep()
    {
        var dir = TestContext.CurrentContext.TestDirectory;
        string file = null;
        for (var d = new DirectoryInfo(dir); d != null && file == null; d = d.Parent)
        {
            var f = Path.Combine(d.FullName, "unity", "ProjectSettings", "TimeManager.asset");
            if (File.Exists(f)) file = f;
        }
        Assert.NotNull(file, "the project's TimeManager.asset");
        var text = File.ReadAllText(file);
        double count = double.Parse(Regex.Match(text, @"m_Count:\s*(\d+)").Groups[1].Value);
        double rate = double.Parse(Regex.Match(text, @"m_Numerator:\s*(\d+)").Groups[1].Value) / double.Parse(Regex.Match(text, @"m_Denominator:\s*(\d+)").Groups[1].Value);
        TestContext.Out?.WriteLine($"Fixed Timestep {count / rate} s, the core's {CoreBody.PhysicsStep} s");
        Assert.AreEqual(count / rate, CoreBody.PhysicsStep, 1e-9);
    }

    [Test]
    public void ABodyFallsAndTurnsAsForcesSay()
    {
        var b = new CoreBody { mass = 2f, inertiaTensor = new Vector3(1f, 2f, 4f), gravity = Vector3.zero, linearDamping = 0f, angularDamping = 0f };
        for (int i = 0; i < 80; i++)
        {
            b.AddForceAtPosition(new Vector3(0f, 0f, 1f), b.WorldCenterOfMass + new Vector3(1f, 0f, 0f));
            b.Integrate(CoreBody.PhysicsStep);
        }
        TestContext.Out?.WriteLine($"after 1 s of 1 N at 1 m: {b.velocity.z:0.0000} m/s, {b.angularVelocity.y:0.0000} rad/s");
        Assert.AreEqual(0.5f, b.velocity.z, 1e-4f);
        Assert.AreEqual(-0.5f, b.angularVelocity.y, 1e-4f);
        var g = new CoreBody { mass = 3f, linearDamping = 0f };
        for (int i = 0; i < 80; i++) g.Integrate(CoreBody.PhysicsStep);
        Assert.AreEqual(-9.81f, g.velocity.y, 1e-4f);
    }

    [Test]
    public void TheRaftsDryInertiaIsAboutItsCentreAndSquare()
    {
        var boat = new CoreBoat(BoatDesign.Raft, Sea(0f, Vector2.up, out _), Vector3.zero);
        var d = BoatDesign.Raft;
        var (cv, ct) = HullPlan.Shell(d, 8, 3);
        CoreBody.InertiaOf(cv.ToArray(), ct.ToArray(), d.mass, boat.dryCentre, out float volume, out var products);
        TestContext.Out?.WriteLine($"{d.name}: inertia {boat.dryInertia.x:0.0}, {boat.dryInertia.y:0.0}, {boat.dryInertia.z:0.0} kg m2 about {boat.dryCentre.y:0.00} m, products {products.x:0.000}, {products.y:0.000}, {products.z:0.000}, the collider's volume {volume:0.000} m3");
        float box = d.mass / 12f;
        Assert.AreEqual(box * (d.beam * d.beam + d.length * d.length), boat.dryInertia.y, box * (d.beam * d.beam + d.length * d.length) * 0.25f);
        Assert.Less(products.magnitude, boat.dryInertia.magnitude * 1e-3f);
    }

    [Test]
    public void TheWeightIsEachPartWhereItIs()
    {
        var d = BoatDesign.Raft;
        var w = new BoatWeight();
        var centre = new Vector3(0f, -0.2f, 0f);
        var dry = new Vector3(400f, 1500f, 1100f);
        w.Clear();
        w.Hull(BoatWeight.HullMass(d), centre, 0f, Vector3.zero, dry, d.mass);
        w.Sum();
        TestContext.Out?.WriteLine($"empty: {w.Mass} kg at {w.Centre.y:0.000} m, inertia {w.Inertia.x:0.0}, {w.Inertia.y:0.0}, {w.Inertia.z:0.0}");
        Assert.AreEqual(d.mass - BoatWeight.CrewMass, w.Mass, 1e-3f);
        Assert.False(w.Spread);
        Assert.AreEqual(dry.y * (w.Mass / d.mass), w.Inertia.y, 1e-2f);
        w.Clear();
        w.Hull(BoatWeight.HullMass(d), centre, 100f, new Vector3(0f, -0.3f, 0f), dry, d.mass);
        w.Load(BoatWeight.CrewMass, BoatWeight.CrewAt(new Vector3(1f, 0f, 0f)));
        w.Load(BoatWeight.CrewMass, BoatWeight.CrewAt(new Vector3(-1f, 0f, 0f)));
        w.Sum();
        float hull = d.mass - BoatWeight.CrewMass, crewed = hull + 2f * BoatWeight.CrewMass;
        float dryY = (hull * -0.2f + 2f * BoatWeight.CrewMass * BoatWeight.CrewHigh) / crewed;
        TestContext.Out?.WriteLine($"two aboard abeam and 100 kg of water: {w.Mass} kg at {w.Centre.y:0.000} m, inertia {w.Inertia.x:0.0}, {w.Inertia.y:0.0}, {w.Inertia.z:0.0}");
        Assert.True(w.Spread);
        Assert.AreEqual(crewed + 100f, w.Mass, 1e-3f);
        Assert.AreEqual((crewed * dryY - 30f) / (crewed + 100f), w.Centre.y, 1e-4f);
        float roll = dry.z * (hull / d.mass) + hull * Sq(-0.2f - dryY) + 2f * BoatWeight.CrewMass * (1f + Sq(BoatWeight.CrewHigh - dryY));
        Assert.AreEqual(roll * (1f + 0.5f * 100f / crewed), w.Inertia.z, 0.05f);
    }

    static float Sq(float x) => x * x;

    [Test]
    public void ARaftDroppedOnStillWaterSettlesAtItsDesignsWaterline()
    {
        var boat = new CoreBoat(BoatDesign.Raft, Sea(0f, Vector2.up, out _), Vector3.zero);
        boat.crew.Add(new Hand { Place = Vector3.zero });
        boat.Weigh();
        Assert.AreEqual(BoatDesign.Raft.mass, boat.body.mass, 1e-3f, "one aboard: the design's own weight");
        float rest = Afloat(boat);
        boat.body.position.y = rest + 0.1f;
        float dropped = boat.body.position.y;
        float lowest = float.MaxValue, highest = float.MinValue, heel = 0f;
        for (int i = 0; i < 80 * 60; i++)
        {
            boat.Tick();
            lowest = Mathf.Min(lowest, boat.body.position.y);
            if (i > 80 * 50) highest = Mathf.Max(highest, Mathf.Abs(boat.body.position.y - rest));
            heel = Mathf.Max(heel, boat.Heel);
        }
        float waterline = -boat.body.position.y;
        TestContext.Out?.WriteLine($"{BoatDesign.Raft.name}: {boat.body.mass:0} kg dropped {dropped - rest:0.00} m above where its weight is the water it puts aside (its waterline {-rest:0.0000} m, the bottom at {-BoatDesign.Raft.depth} m, drawing {BoatDesign.Raft.depth - rest:0.000} m); after 60 s its waterline {waterline:0.0000} m, heaving {boat.body.velocity.y:0.00000} m/s, at most {highest:0.00000} m off over the last 10 s, heeled at most {heel:0.000} deg, the deepest {lowest - rest:0.000} m");
        Assert.AreEqual(rest, boat.body.position.y, 0.005f);
        Assert.Less(highest, 0.005f);
        Assert.AreEqual(0f, boat.body.velocity.y, 0.02f);
        Assert.Less(heel, 0.5f);
        Assert.Less(waterline, 0f);
        Assert.Greater(waterline, -BoatDesign.Raft.depth);
    }

    [Test]
    public void TheHullsOwnSumOfWhereItFloatsIsWhereItsWeightIsTheWaterItPutsAside()
    {
        var boat = new CoreBoat(BoatDesign.Raft, Sea(0f, Vector2.up, out _), Vector3.zero);
        boat.crew.Add(new Hand { Place = Vector3.zero });
        boat.Weigh();
        float probed = Afloat(boat), summed = boat.water.Afloat(boat.body.mass);
        TestContext.Out?.WriteLine($"{BoatDesign.Raft.name}, {boat.body.mass:0} kg: afloat with its middle {summed:0.0000} m over still water by the hull's sum, {probed:0.0000} m by the water's push");
        Assert.AreEqual(probed, summed, 0.002f);
    }

    static (float most, float heel, float driest) StartedUnderTheWater(bool laid)
    {
        var boat = new CoreBoat(BoatDesign.Raft, new OpenSea(new SeaWaves(), 0.4f), Vector3.zero);
        boat.crew.Add(new Hand { Place = Vector3.zero });
        if (laid) boat.LayOnSea();
        float most = float.MinValue, heel = 0f, driest = 1f;
        for (int i = 0; i < 80 * 10; i++)
        {
            boat.Tick();
            most = Mathf.Max(most, boat.body.position.y);
            heel = Mathf.Max(heel, boat.Heel);
            driest = Mathf.Min(driest, boat.water.Submerged);
        }
        return (most - 0.4f - boat.water.Afloat(boat.body.mass), heel, driest);
    }

    [Test]
    public void ARaftPutUnderTheSeaAtTheStartIsThrownOutOfItAndOneLaidOnItStaysAfloat()
    {
        var (thrown, _, dry) = StartedUnderTheWater(false);
        var (rose, heel, wet) = StartedUnderTheWater(true);
        TestContext.Out?.WriteLine($"put where the sea is 0.4 m over its old start: up to {thrown:0.00} m over where it floats, at the least {dry:0.00} of its hull wet; laid on the sea: up to {rose:0.000} m over, at the least {wet:0.00} wet, heeled at most {heel:0.00} deg");
        Assert.Greater(thrown, 0.5f, "the start as it was: thrown out of the water (B134)");
        Assert.AreEqual(0f, dry, 1e-6f);
        Assert.Less(rose, 0.01f);
        Assert.Greater(wet, 0.1f);
        Assert.Less(heel, 1f);
    }

    static (float speed, float heel, string line) BeforeTheWind(float level)
    {
        var along = new Vector3(0f, 0f, 1f);
        var sea = Sea(level, new Vector2(along.x, along.z), out var weather);
        var boat = new CoreBoat(BoatDesign.Raft, sea, Vector3.zero) { wind = weather.Wind };
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -1.2f), HasTiller = true });
        boat.step.Sail.set = 1f;
        var mark = along * 10000f;
        var track = Vector3.zero;
        Vector3 from = default;
        float heel = 0f, sideways = 0f;
        int steps = 80 * 60;
        for (int i = 0; i < steps; i++)
        {
            if (i == 80 * 15) from = boat.body.position;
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
            boat.Tick();
            if (i > 80 * 15)
            {
                heel = Mathf.Max(heel, boat.Heel);
                sideways = Mathf.Max(sideways, Mathf.Abs(boat.body.position.x));
            }
        }
        float made = Vector3.Dot(boat.body.position - from, along) / 45f;
        var v = boat.body.velocity;
        v.y = 0f;
        string line = $"wind level {level} ({weather.Wind.magnitude:0.0} m/s), sea {sea.waves.SignificantHeight:0.00} m: {made:0.000} m/s before the wind from 15 s to 60 s, {v.magnitude:0.000} m/s at a minute, heeled to {heel:0.0} deg, {sideways:0.0} m off the line, sheet {boat.step.Sail.sheet:0} deg, sail's push {boat.step.Sail.Force.magnitude:0} N, the mast at {boat.step.MastStrain:0.00} of its strength";
        return (made, heel, line);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void UnderSailBeforeAWindLevelOneTheRaftMakesTheScriptedRunsSpeed()
    {
        var (speed, heel, line) = BeforeTheWind(1f);
        TestContext.Out?.WriteLine(line);
        Assert.AreEqual(1.91f, speed, 1.91f * 0.15f, "the core's own since B362, twice swell.mjs's 1.09 m/s with no swell after B112 (not measured again in Unity), within 15%");
        Assert.Less(heel, 10f);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void UnderSailBeforeAWindLevelTwoTheRaftIsFaster()
    {
        var runs = SideBySide.Each(new[] { 1f, 2f }, BeforeTheWind);
        foreach (var r in runs) TestContext.Out?.WriteLine(r.line);
        float one = runs[0].speed, two = runs[1].speed;
        Assert.Greater(two, one * 1.3f);
        Assert.Less(two, 4f);
    }

    [TestCase(1f), TestCase(-1f)]
    public void TheTillerHeldOverTurnsTheRaft(float side)
    {
        var sea = Sea(1f, Vector2.up, out var weather);
        var boat = new CoreBoat(BoatDesign.Raft, sea, Vector3.zero) { wind = weather.Wind };
        var hand = new Hand { Place = new Vector3(0f, 0f, -1.2f), HasTiller = true };
        boat.crew.Add(hand);
        for (int i = 0; i < 80 * 20; i++)
        {
            boat.step.Sail.sheet = Mathf.MoveTowards(boat.step.Sail.sheet, BestSheet(boat.step.Sail), 40f * CoreBody.PhysicsStep);
            boat.Tick();
        }
        float speed = boat.body.velocity.magnitude, before = boat.Yaw, drift = boat.body.angularVelocity.y * Mathf.Rad2Deg;
        hand.Steer = side;
        float turned = 0f, last = before;
        for (int i = 0; i < 80 * 10; i++)
        {
            boat.Tick();
            turned += Mathf.DeltaAngle(last, boat.Yaw);
            last = boat.Yaw;
        }
        TestContext.Out?.WriteLine($"tiller {(side > 0f ? "to starboard" : "to port")} at {speed:0.00} m/s (turning {drift:0.00} deg/s before): the rudder at {boat.step.Rudder.angle:0} deg, {turned:0.0} deg in 10 s ({turned / 10f:0.00} deg/s), {boat.body.angularVelocity.y * Mathf.Rad2Deg:0.00} deg/s at the end, {boat.body.velocity.magnitude:0.00} m/s");
        Assert.AreEqual(side * 35f, boat.step.Rudder.angle, 1e-3f);
        Assert.Greater(turned * side, 10f);
    }

    [Test]
    public void ACrewPlaceOffTheDeckForAStepDoesNotThrowTheRaft()
    {
        var boat = new CoreBoat(BoatDesign.Raft, Sea(0f, Vector2.up, out _), Vector3.zero);
        var hand = new Hand { Place = new Vector3(0f, 0.02f, 0.5f) };
        boat.crew.Add(hand);
        boat.LayOnSea();
        for (int i = 0; i < 100; i++) boat.Tick();
        hand.Place = new Vector3(2700.98f, 10.58f, 6006.53f);
        boat.Tick();
        var centre = boat.body.centerOfMass;
        TestContext.Out?.WriteLine($"the raft's middle that step: {centre}");
        Assert.Less(new Vector2(centre.x, centre.z).magnitude, BoatDesign.Raft.length * 0.5f, "weighed on its own deck");
        hand.Place = new Vector3(0f, 0.02f, 0.5f);
        for (int i = 0; i < 100; i++) boat.Tick();
        TestContext.Out?.WriteLine($"after a step with its crew weighed at a world place: at {boat.body.position}, {boat.body.velocity.magnitude:0.00} m/s");
        Assert.IsFalse(float.IsNaN(boat.body.position.x));
        Assert.Less(boat.body.velocity.magnitude, 0.2f);
        Assert.Less(new Vector2(boat.body.position.x, boat.body.position.z).magnitude, 5f);
        var d = BoatDesign.Raft;
        var on = BoatWeight.OnDeck(d, new Vector3(2700.98f, 10.58f, 6006.53f));
        Assert.LessOrEqual(Mathf.Abs(on.x), d.beam * 0.5f);
        Assert.LessOrEqual(Mathf.Abs(on.z), d.length * 0.5f);
        Assert.AreEqual(new Vector3(0.2f, 0.1f, -0.4f), BoatWeight.OnDeck(d, new Vector3(0.2f, 0.1f, -0.4f)));
    }
}
