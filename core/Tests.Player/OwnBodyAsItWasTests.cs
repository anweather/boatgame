using System;
using NUnit.Framework;
using UnityEngine;

// One's own body held to what it was: the sums the Sailor's parts had in them, as they stood on 2026-12-23, beside the rules they went into (OwnWalk and its kin), stepped together over made ground by the same thousand inputs; every number the same to the bit with the game's own settings.
public class OwnBodyAsItWasTests
{
    const int Steps = 1000;

    static float Ground(Vector3 p) => 0.5f * Mathf.Sin(p.x * 0.6f) + 0.3f * Mathf.Cos(p.z * 0.9f) + (Mathf.Repeat(p.x + p.z, 9f) > 7f ? 0.7f : 0f);

    static bool Walled(Vector3 p) => Mathf.Repeat(p.x * 0.37f + p.z * 0.61f, 5f) > 4.8f;

    static void Same(float a, float b, string what) => Assert.That(BitConverter.SingleToInt32Bits(a), Is.EqualTo(BitConverter.SingleToInt32Bits(b)), $"{what}: {a} and {b}");

    static void Same(Vector3 a, Vector3 b, string what)
    {
        Same(a.x, b.x, what + ".x");
        Same(a.y, b.y, what + ".y");
        Same(a.z, b.z, what + ".z");
    }

    sealed class Dice
    {
        readonly System.Random dice;
        public Dice(int seed) => dice = new System.Random(seed);
        public float In(float from, float to) => from + (to - from) * (float)dice.NextDouble();
        public bool One(int of) => dice.Next(of) == 0;
        public Vector2 Move() => One(5) ? Vector2.zero : Vector2.ClampMagnitude(new Vector2(In(-1f, 1f), In(-1f, 1f)), 1f);
    }

    sealed class WalkAsItWas
    {
        public Vector3 at, fly, JumpedFrom;
        public float rise, stroke, moving, JumpTop;
        public bool InAir;

        public void Step(float yaw, Vector2 move, Vector3 pushed, bool jumped, bool Running, bool CarriesLoose, float Hauls, float Going, float pace, float depth, float dt)
        {
            float ground = Ground(at);
            var heading = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);
            float RunsBy = Running ? 1.75f * (CarriesLoose ? 0.8f : 1f) : 1f;
            float speed = Hauls * Mathf.Lerp(3.2f * RunsBy * Going * pace, 1.2f, Mathf.InverseLerp(0.15f, 1.1f, depth));
            if (!InAir) fly = heading * speed + pushed;
            var step = fly * dt;
            var next = at + step;
            float nextGround = Ground(next);
            bool walled = !InAir && step.sqrMagnitude > 1e-8f && Walled(next);
            if (!walled && (nextGround - ground < Mathf.Max(step.magnitude * 1.5f, 0.02f) || at.y >= nextGround - 0.45f && InAir)) at = next;
            else nextGround = ground;
            stroke += step.magnitude * 0.75f;
            moving = Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));
            bool onGround = at.y <= nextGround + 0.03f;
            if (onGround && jumped && depth < 0.5f)
            {
                rise = 4.4f;
                JumpedFrom = at;
                JumpTop = at.y;
            }
            if (!onGround || rise > 0f)
            {
                rise = Mathf.Max(rise - 9.81f * dt, -14f);
                at.y += rise * dt;
            }
            if (at.y <= nextGround)
            {
                at.y = nextGround;
                rise = 0f;
            }
            InAir = at.y > nextGround + 0.03f;
            JumpTop = Mathf.Max(JumpTop, at.y);
        }
    }

    [Test]
    public void Walking_running_and_the_jump_are_as_they_were()
    {
        var n = OneBody.Numbers(false);
        int leapt = 0, stopped = 0, flew = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            var dice = new Dice(seed);
            var was = new WalkAsItWas();
            var s = new BodyState();
            was.at = s.at = new Vector3(dice.In(-20f, 20f), 3f, dice.In(-20f, 20f));
            for (int i = 0; i < Steps; i++)
            {
                float dt = dice.In(0.004f, 0.05f), yaw = dice.In(-180f, 180f), depth = dice.One(4) ? dice.In(0f, 1.2f) : -1f, going = dice.In(0.95f, 1f), hauls = dice.One(5) ? 0.6f : 1f, pace = dice.One(4) ? Rest.CrouchPace : 1f;
                var move = dice.Move();
                var pushed = dice.One(9) ? new Vector3(dice.In(-1f, 1f), 0f, dice.In(-1f, 1f)) : Vector3.zero;
                bool jumps = dice.One(6), runs = dice.One(2), laden = dice.One(3);
                was.Step(yaw, move, pushed, jumps, runs, laden, hauls, going, pace, depth, dt);

                float ground = Ground(s.at);
                bool aloft = s.inAir;
                var from = s.at;
                s.yaw = yaw;
                var step = OwnWalk.Strides(n, s, new OwnWalk.Seen { heading = SailorDeeds.Heading(yaw, move), pushed = pushed, runs = runs, laden = laden, hauls = hauls, going = going, crouches = pace, depth = depth }, dt);
                var next = s.at + step;
                bool walled = !s.inAir && step.sqrMagnitude > 1e-8f && Walled(next);
                float under = OwnWalk.Goes(n, s, step, next, ground, Ground(next), walled, move, dt);
                if (step.sqrMagnitude > 0f && s.at.x == from.x && s.at.z == from.z) stopped++;
                if (OwnWalk.Falls(n, s, under, jumps, depth, dt)) leapt++;
                if (aloft) flew++;

                Same(s.at, was.at, $"at, step {i}");
                Same(s.fly, was.fly, $"fly, step {i}");
                Same(s.rise, was.rise, $"rise, step {i}");
                Same(s.stroke, was.stroke, $"stroke, step {i}");
                Same(s.moving, was.moving, $"moving, step {i}");
                Same(s.jumpTop, was.JumpTop, $"the jump's top, step {i}");
                Same(s.jumpedFrom, was.JumpedFrom, $"jumped from, step {i}");
                Same(OwnWalk.Bobs(n, s), 0.02f * Mathf.Abs(Mathf.Sin(was.stroke * 2.6f)), $"the head, step {i}");
                Assert.That(s.inAir, Is.EqualTo(was.InAir), $"in the air, step {i}");
            }
        }
        Assert.That(Math.Min(leapt, Math.Min(stopped, flew)), Is.GreaterThan(40), $"it leapt {leapt} times, was stopped {stopped} and flew {flew} steps");
    }

    sealed class StrideAsItWas
    {
        readonly TownStride.TownMover moves;
        float still;
        public Vector3 At;
        public float Rise, Lift;
        public bool InAir;

        public StrideAsItWas(TownStride.TownMover moves) => this.moves = moves;

        public void Steps(Vector3 from, Vector3 step, float rise, bool inAir, bool leaps, float jump, float dt)
        {
            Rise = rise;
            InAir = inAir;
            At = from;
            if (inAir || leaps)
            {
                if (!inAir) Rise = jump;
                Rise = Mathf.Max(Rise - 9.81f * dt, -14f);
                At = moves(from, step + Vector3.up * (Rise * dt), Rise > 0f ? 0.03f : 0.36f, out bool below, out bool above);
                if (Rise > 0f && above) Rise = 0f;
                still = Rise <= 0f && (At - from).sqrMagnitude < 1e-6f ? still + dt : 0f;
                InAir = Rise > 0f || !below && still < 0.3f;
                if (!InAir) Rise = still = 0f;
            }
            else
            {
                var walked = Strode(from, step);
                var sunk = moves(walked, Vector3.down * 0.38f, 0.03f, out bool below, out _);
                At = below ? sunk : walked;
                InAir = !below;
                Rise = 0f;
            }
            Lift = (inAir || leaps || InAir ? Lift : Mathf.Clamp(Lift + from.y - At.y, -0.5f, 0.5f)) * Mathf.Exp(-dt / 0.09f);
        }

        Vector3 Strode(Vector3 from, Vector3 step)
        {
            var best = from;
            float most = -1f, wanted = new Vector3(step.x, 0f, step.z).magnitude;
            foreach (float up in new[] { 0.03f, 0.23f, 0.36f })
            {
                var to = moves(from, step, up, out _, out _);
                float gone = new Vector3(to.x - from.x, 0f, to.z - from.z).magnitude;
                if (gone > most + 1e-4f) (best, most) = (to, gone);
                if (gone >= wanted * 0.9f) break;
            }
            return best;
        }
    }

    [Test]
    public void Slopes_steps_stairs_and_ledges_are_as_they_were()
    {
        var world = new TownStrideTests.Boxes();
        world.all.Add((new Vector3(-9f, -1f, -9f), new Vector3(9f, 0f, 9f)));
        for (int k = 0; k < 8; k++) world.all.Add((new Vector3(k * 0.3f, 0f, -2f), new Vector3(9f, 0.18f * (k + 1), 1f)));
        world.all.Add((new Vector3(-4f, 0f, -3f), new Vector3(-3f, 0.5f, 3f)));
        world.all.Add((new Vector3(-7f, 1.9f, -3f), new Vector3(-5f, 2.3f, 3f)));
        int flew = 0, climbed = 0;
        for (int seed = 1; seed <= 2; seed++)
        {
            var dice = new Dice(seed + 40);
            var was = new StrideAsItWas(world.Moves);
            var now = new TownStride(world.Moves, OneBody.Numbers(false));
            was.At = new Vector3(-1f, 0f, 0f);
            var at = was.At;
            float rise = 0f;
            bool inAir = false;
            var way = Vector3.zero;
            for (int i = 0; i < Steps / 2; i++)
            {
                float dt = dice.In(0.004f, 0.05f);
                if (i % 25 == 0) way = new Vector3(dice.In(-1f, 1f), 0f, dice.In(-1f, 1f)).normalized * dice.In(1f, 5.6f);
                if (new Vector2(was.At.x, was.At.z).magnitude > 8f) way = -new Vector3(was.At.x, 0f, was.At.z).normalized * 4f;
                bool leaps = !was.InAir && dice.One(20);
                was.Steps(was.At, way * dt, was.Rise, was.InAir, leaps, 4.4f, dt);
                now.Steps(at, way * dt, rise, inAir, leaps, 4.4f, dt);
                (at, rise, inAir) = (now.At, now.Rise, now.InAir);
                if (inAir) flew++;
                if (at.y > 0.3f) climbed++;
                Same(at, was.At, $"at, step {i}");
                Same(rise, was.Rise, $"rise, step {i}");
                Same(now.Lift, was.Lift, $"the eyes over the feet, step {i}");
                Assert.That(inAir, Is.EqualTo(was.InAir), $"in the air, step {i}");
            }
        }
        Assert.That(Math.Min(flew, climbed), Is.GreaterThan(40), $"{flew} steps in the air, {climbed} up on something");
    }

    [Test]
    public void Ladders_and_the_ships_rungs_are_as_they_were()
    {
        var line = new ClimbLine(Vector3.zero, new Vector3(0f, 4.2f, 0.3f), Vector3.forward, 0.5f, new Vector3(0f, 0f, -0.5f), new Vector3(0f, 4.2f, 0.9f));
        var dice = new Dice(77);
        int offs = 0, came = 0;
        for (int k = 0; k < 200; k++)
        {
            var w = new LadderWalk { pace = OneBody.Ladders(false) };
            w.TakesHold(line, dice.In(0f, line.Length), false);
            float at = w.At, forward = 0f, pitch = 0f;
            int full = 0;
            for (int i = 0; i < Steps / 10; i++)
            {
                float dt = dice.In(0.004f, 0.05f);
                if (i % 12 == 0) (forward, pitch, full) = (dice.In(-1f, 1f), dice.In(-60f, 60f), dice.One(3) ? 1 : 0);
                float goes = Mathf.Abs(forward) < 0.1f ? 0f : pitch > 32f ? -forward : forward;
                at += goes * (full > 0 ? 0.55f : 0.9f) * dt;
                bool head = goes > 0f && at >= line.Length, foot = !head && goes < 0f && (at <= 0f || line.FeetAt(at).y <= line.before.y && at < line.Length * 0.5f);
                at = Mathf.Clamp(at, 0f, line.Length);
                var how = w.Climbs(forward, pitch, full, false, dt);
                Same(w.At, at, $"on the ladder, step {i}");
                Assert.That(how, Is.EqualTo(head ? LadderWalk.Left.AtHead : foot ? LadderWalk.Left.AtFoot : LadderWalk.Left.No));
                if (!w.Climbing) { offs++; break; }
            }
        }
        var n = OneBody.Numbers(false);
        for (int ladder = 0; ladder < ShipClimb.Count; ladder++)
        {
            var s = new BodyState();
            float to = 0f, moving = 0f, forward = 0f;
            for (int i = 0; i < Steps; i++)
            {
                float dt = dice.In(0.004f, 0.05f);
                if (i % 60 == 0) forward = dice.In(-1f, 1f);
                bool left = !dice.One(9), right = !dice.One(9);
                var was = OwnRungs.Come.Hangs;
                if (!left && !right) was = OwnRungs.Come.LetGo;
                else if (left && right)
                {
                    float before = to;
                    to = Mathf.Clamp(to + forward * 0.7f * dt, 0f, ShipClimb.Top(ladder));
                    moving = Mathf.Lerp(moving, Mathf.Abs(to - before) > 1e-5f ? 1f : 0f, 1f - Mathf.Exp(-dt / 0.25f));
                    if (forward > 0.3f && ShipClimb.AtTheTop(ladder, to) && ShipClimb.ToTheNest(ladder)) was = OwnRungs.Come.IntoTheNest;
                    else if (forward < -0.3f && ShipClimb.AtTheFoot(to)) was = OwnRungs.Come.OntoTheDeck;
                }
                Assert.That(OwnRungs.Step(n, s, ShipClimb.Top(ladder), ShipClimb.ToTheNest(ladder), left, right, forward, dt), Is.EqualTo(was), $"ladder {ladder}, step {i}");
                Same(s.climbedTo, to, $"on the rungs, step {i}");
                Same(s.moving, moving, $"the limbs, step {i}");
                if (was is OwnRungs.Come.IntoTheNest or OwnRungs.Come.OntoTheDeck) came++;
            }
        }
        Assert.That(Math.Min(offs, came), Is.GreaterThan(5), $"off a ladder {offs} times, off the rungs {came}");
    }

    sealed class SwimAsItWas
    {
        public Vector3 at;
        public float settledWater, floatAt, Under, Breath = 1f, rise, stroke;
        public bool Swimming, InAir;

        public void Judge(float water, float ground, bool fresh, float dt)
        {
            float depth = water - ground;
            bool aloft = at.y > Mathf.Max(ground + 0.03f, water + 0.16f - 1.6f), was = Swimming;
            settledWater = fresh ? water : Mathf.Lerp(settledWater, water, 1f - Mathf.Exp(-dt / 2.5f));
            float SettledDepth = settledWater - ground;
            Swimming = (depth > 1.6f + 0.2f || SettledDepth > 1.25f + (Swimming ? -0.2f : 0.2f)) && (Swimming || !aloft);
            if (Swimming && !was && InAir)
            {
                Under = Mathf.Clamp(-rise * 0.12f, 0f, 1f);
                floatAt = water;
            }
            if (Swimming) InAir = false;
        }

        public void Swim(Vector3 step, Vector3 flow, Vector3[] hulls, float roof, float pitch, float forward, float water, float depth, bool Sinking, float moving, float dt)
        {
            at += new Vector3(flow.x, 0f, flow.z) * (0.6f * dt * Mathf.Exp(-Under / 3f));
            foreach (var off in hulls)
            {
                float gap = off.magnitude;
                if (gap >= 0.42f) continue;
                if (gap < 0.02f) { Under += 2.5f * dt; continue; }
                var push = off / gap * (0.42f - gap);
                at += new Vector3(push.x, 0f, push.z);
                if (push.y < 0f) Under += -push.y;
            }
            floatAt = Mathf.Lerp(floatAt, water, 1f - Mathf.Exp(-dt / Mathf.Lerp(0.1f, 1.1f, 0.5f)));
            floatAt = Mathf.Max(floatAt, water - 0.16f + 0.05f);
            float down = Mathf.Sin(pitch * Mathf.Deg2Rad) * forward * 1.2f;
            if (Under <= 0f && pitch < 25f) down = 0f;
            if (Breath <= 0f) down = -1.6f;
            else if (Under > 0f) down -= 0.3f;
            if (Sinking) down = 1.2f;
            Under = Mathf.Clamp(Under + down * dt, 0f, Mathf.Min(25f, Mathf.Max(0f, depth - 0.7f)));
            if (Under > 0.05f && roof < 0.4f) Under += 0.4f - roof;
            Breath = Mathf.Clamp01(Breath + (Under > 0.05f ? -dt / 30f : dt / 3f));
            if (Under > 0f) at -= step * (1f - Mathf.Cos(pitch * Mathf.Deg2Rad)) * Mathf.Clamp01(forward);
            at.y = floatAt + 0.16f - Under - 1.6f;
            stroke += (Under > 0f ? 0.5f : 0.35f) * (1f - moving) * dt;
        }
    }

    [Test]
    public void Wading_and_swimming_are_as_they_were()
    {
        var n = OneBody.Numbers(false);
        int swam = 0, under = 0, changed = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            var dice = new Dice(seed + 90);
            var was = new SwimAsItWas();
            var s = new BodyState();
            float bed = -1.3f, pitch = 0f, forward = 0f;
            for (int i = 0; i < Steps; i++)
            {
                float dt = dice.In(0.004f, 0.05f), water = 0.25f * Mathf.Sin(i * 0.05f);
                if (i % 100 == 0) (bed, pitch, forward) = (dice.One(2) ? dice.In(-1.2f, -0.3f) : dice.In(-9f, -0.6f), dice.In(-60f, 80f), dice.In(-0.2f, 1f));
                bool fresh = dice.One(40), aloft = !was.Swimming && dice.One(8);
                (was.InAir, s.inAir) = (aloft, aloft);
                if (!was.Swimming)
                {
                    was.at.y = s.at.y = Mathf.Max(bed, water - 1.7f) + (aloft ? dice.In(-0.5f, 1f) : 0f);
                    was.rise = s.rise = dice.In(-9f, 1f);
                }
                bool swimming = was.Swimming;
                was.Judge(water, bed, fresh, dt);
                OwnSwim.Judges(n, s, water, bed, fresh, dt);
                Assert.That(s.swimming, Is.EqualTo(was.Swimming), $"swimming, step {i}");
                Assert.That(s.inAir, Is.EqualTo(was.InAir), $"in the air, step {i}");
                if (swimming != was.Swimming) changed++;
                if (was.Swimming)
                {
                    swam++;
                    var step = new Vector3(dice.In(-0.02f, 0.02f), 0f, dice.In(-0.02f, 0.02f));
                    var flow = new Vector3(dice.In(-1f, 1f), dice.In(-1f, 1f), dice.In(-1f, 1f));
                    var hulls = dice.One(5) ? new[] { new Vector3(dice.In(-0.3f, 0.3f), dice.In(-0.3f, 0.3f), dice.In(-0.3f, 0.3f)), Vector3.zero } : new Vector3[0];
                    float roof = dice.One(5) ? dice.In(0f, 0.8f) : 9f;
                    bool sinking = dice.One(30);
                    s.moving = 0.4f;
                    was.Swim(step, flow, hulls, roof, pitch, forward, water, water - bed, sinking, 0.4f, dt);
                    OwnSwim.Drifts(n, s, flow, Vector3.zero, dt);
                    foreach (var off in hulls) OwnSwim.PushedOffBy(s, off, dt);
                    float eye = OwnSwim.Sinks(n, s, pitch, forward, water, water - bed, sinking, -1f, dt);
                    Same(eye, was.Swimming ? s.floatAt + 0.16f - s.under : eye, "the eye");
                    if (s.under > OwnSwim.Dived) OwnSwim.RoofAt(s, roof);
                    OwnSwim.Settles(n, s, step, pitch, forward, dt);
                    if (s.under > OwnSwim.Dived) under++;
                }
                else
                {
                    (was.floatAt, was.Under, was.Breath) = (water, 0f, Mathf.Clamp01(was.Breath + dt / 3f));
                    OwnSwim.Dry(s, water, dt);
                }
                Same(s.at, was.at, $"at, step {i}");
                Same(s.under, was.Under, $"under, step {i}");
                Same(s.breath, was.Breath, $"breath, step {i}");
                Same(s.floatAt, was.floatAt, $"afloat, step {i}");
                Same(s.stroke, was.stroke, $"stroke, step {i}");
            }
        }
        Assert.That(Math.Min(swam, Math.Min(under, changed * 10)), Is.GreaterThan(100), $"swam {swam} steps, {under} of them under, changed {changed} times");
    }

    [Test]
    public void Diving_is_as_it_was()
    {
        var n = OneBody.Numbers(false);
        int landed = 0, swam = 0, steps = 0;
        for (int seed = 0; seed < 60; seed++)
        {
            var dice = new Dice(seed + 300);
            float bed = dice.One(3) ? dice.In(0.2f, 1f) : dice.In(-9f, -1.6f), pitch = dice.In(-20f, 40f), under = 0f;
            Vector3 at = new(0f, dice.In(1.2f, 5f), 0f), push = new(dice.In(-3f, 3f), dice.In(-1f, 1f), dice.In(-3f, 3f)), way = new(dice.In(-1f, 1f), 0f, 0.5f);
            var speed = new Vector3(push.x, 0f, push.z) + way.normalized * 3.6f + Vector3.up * 3.1f;
            bool wet = false;
            var s = new BodyState { at = at, pitch = pitch };
            OwnDive.Begins(n, s, push, way);
            for (int i = 0; i < Steps; i++, steps++)
            {
                float dt = dice.In(0.004f, 0.05f), water = 0.2f * Mathf.Sin(i * 0.1f);
                if (!wet)
                {
                    speed += Vector3.down * (9.81f * dt);
                    if (at.y + 1.6f <= water) wet = true;
                }
                else speed *= Mathf.Exp(-dt * 2.6f);
                at += speed * dt;
                var was = OwnDive.Now.Goes;
                if (!wet && bed > water && at.y <= bed)
                {
                    at.y = bed;
                    was = OwnDive.Now.Lands;
                }
                else
                {
                    if (at.y < bed + 0.2f - 1.6f + 0.9f)
                    {
                        at.y = bed + 1.1f - 1.6f;
                        speed.y = Mathf.Max(speed.y, 0f);
                    }
                    float going = Mathf.Atan2(-speed.y, new Vector2(speed.x, speed.z).magnitude) * Mathf.Rad2Deg;
                    pitch = Mathf.MoveTowards(pitch, Mathf.Clamp(going, -30f, 80f), 160f * dt);
                    under = Mathf.Max(0f, water + 0.16f - (at.y + 1.6f));
                    if (wet && speed.magnitude < 0.9f) was = OwnDive.Now.Swims;
                }
                OwnDive.Falls(n, s, water, dt);
                Assert.That(OwnDive.Glides(n, s, water, bed, dt), Is.EqualTo(was), $"dive {seed}, step {i}");
                Same(s.at, at, $"at, step {i}");
                Same(s.pitch, pitch, $"the look, step {i}");
                Same(s.under, under, $"under, step {i}");
                Same(s.diveSpeed, speed, $"the speed, step {i}");
                if (was == OwnDive.Now.Lands) landed++;
                if (was == OwnDive.Now.Swims) swam++;
                if (was != OwnDive.Now.Goes) break;
            }
        }
        Assert.That(Math.Min(Math.Min(landed, swam), steps / 100), Is.GreaterThan(5), $"{landed} landed, {swam} swam, {steps} steps");
    }

    [Test]
    public void Knocked_over_and_getting_up_are_as_they_were()
    {
        var n = OneBody.Numbers(false);
        var dice = new Dice(5);
        var s = new BodyState();
        var Stagger = Vector3.zero;
        double now = 100.0, staggeredAt = double.NegativeInfinity;
        int pushed = 0;
        for (int i = 0; i < Steps; i++)
        {
            float dt = dice.In(0.004f, 0.05f);
            now += dice.One(30) ? 2.0 : dt;
            if (dice.One(12))
            {
                var push = new Vector3(dice.In(-5f, 5f), dice.In(-5f, 5f), dice.In(-5f, 5f));
                OwnFall.Pushed(s, push, now);
                Stagger += new Vector3(push.x, 0f, push.z);
                staggeredAt = now;
                pushed++;
            }
            if (now - staggeredAt > 0.3f * 5f) Stagger = Vector3.zero;
            Same(OwnFall.Staggers(s, now, dt), Stagger, $"staggered, step {i}");
            var left = Stagger * Mathf.Exp(-dt / 0.3f);
            Stagger = left.sqrMagnitude < 1e-6f ? Vector3.zero : left;
            (s.yaw, s.pitch) = (dice.In(-180f, 180f), dice.In(-80f, 80f));
            float pitch = Mathf.Min(s.pitch, -40f), yaw = s.yaw;
            OwnFall.Lies(n, s);
            Assert.That((s.pitch, s.bodyYaw, s.pose, s.onEdge, s.restingAt), Is.EqualTo((pitch, yaw, Rest.Pose.Lying, false, -1)));
        }
        Assert.That(pushed, Is.GreaterThan(40));
    }

    [Test]
    public void Sitting_and_lying_down_are_as_they_were()
    {
        var n = OneBody.Numbers(false);
        var dice = new Dice(6);
        var s = new BodyState();
        var knocked = new KnockedDown();
        var Pose = Rest.Pose.Up;
        bool OnEdge = false;
        float yaw = 0f, pitch = 0f, BodyYaw = 0f, lowered = 0f, backBy = 0f;
        var poses = new int[4];
        for (int i = 0; i < Steps * 3; i++)
        {
            float dt = dice.In(0.004f, 0.05f), lookX = dice.In(-30f, 30f), lookY = dice.In(-20f, 20f);
            bool jump = dice.One(40), pressed = dice.One(6), walking = dice.One(12), running = dice.One(20), free = !dice.One(50), canSit = !dice.One(5), edge = dice.One(2), room = !dice.One(4), aboard = dice.One(2);
            if (dice.One(200)) knocked.Knock(1f);
            knocked.Step(dt, false, false);
            bool jumps = jump;
            if (jumps && Pose != Rest.Pose.Up)
            {
                if (Pose >= Rest.Pose.Sitting) jumps = false;
                (Pose, OnEdge) = (Rest.Pose.Up, false);
            }
            Assert.That(OwnRest.Rises(n, s, jump), Is.EqualTo(jumps), $"jumps, step {i}");
            yaw += lookX;
            if (Pose == Rest.Pose.Lying || OnEdge) yaw = BodyYaw + Mathf.Clamp(Mathf.DeltaAngle(BodyYaw, yaw), -120f, 120f);
            else BodyYaw = yaw;
            pitch = Mathf.Clamp(pitch - lookY, -80f, Pose == Rest.Pose.Lying ? 40f : 85f);
            OwnRest.Looks(s, new Vector2(lookX, lookY));
            bool canLie = Pose == Rest.Pose.Lying || pressed && Pose == Rest.Pose.Sitting && room;
            var next = knocked.Next(Pose, pressed, walking, running, free, canSit, canLie);
            if (next != Pose)
            {
                if (next == Rest.Pose.Sitting && Pose < Rest.Pose.Sitting) (BodyYaw, OnEdge) = (yaw, edge);
                if (next == Rest.Pose.Lying) pitch = Mathf.Min(pitch, -40f);
                Pose = next;
                if (Pose < Rest.Pose.Sitting) OnEdge = false;
            }
            OwnRest.Settles(n, s, knocked, pressed, walking, running, free, canSit, () => edge, () => room);
            float up = aboard ? 1f : 1.6f, settles = 1f - Mathf.Exp(-dt / 0.3f), lean = aboard ? 0.1f : 0f, restLowered = up - Rest.Eyes(Pose, aboard, up);
            lowered = Mathf.Lerp(lowered, restLowered + lean, settles);
            backBy = Mathf.Lerp(backBy, Pose == Rest.Pose.Lying ? 0.36f : 0f, settles);
            OwnRest.Lowers(n, s, up, aboard, lean, dt);
            Assert.That((s.pose, s.onEdge), Is.EqualTo((Pose, OnEdge)), $"step {i}");
            Same(s.yaw, yaw, $"yaw, step {i}");
            Same(s.pitch, pitch, $"pitch, step {i}");
            Same(s.bodyYaw, BodyYaw, $"the body's yaw, step {i}");
            Same(s.lowered, lowered, $"the eyes, step {i}");
            Same(s.backBy, backBy, $"the head back, step {i}");
            poses[(int)Pose]++;
        }
        foreach (int many in poses) Assert.That(many, Is.GreaterThan(40), string.Join(" ", poses));
    }

    [Test]
    public void Sliding_on_a_deck_that_tips_is_as_it_was()
    {
        var n = OneBody.Numbers(false);
        var dice = new Dice(12);
        int slid = 0, over = 0;
        foreach (bool awash in new[] { true, false })
        {
            const float length = 4.6f;
            var s = new BodyState();
            var feet = Vector3.zero;
            float tiltX = 0f, tiltZ = 0f, slipAt = awash ? 0.34f : 0.5f;
            for (int i = 0; i < Steps; i++)
            {
                float dt = dice.In(0.004f, 0.05f), yaw = dice.In(-180f, 180f), pace = dice.One(3) ? 0.5f : 1f, half = (awash ? 0.9f : 0.6f) * 1.4f;
                if (i % 30 == 0) (tiltX, tiltZ) = (dice.In(-60f, 60f), dice.In(-60f, 60f));
                bool runs = dice.One(2), laden = dice.One(2);
                var move = dice.Move();
                var down = Quaternion.Euler(tiltX, 0f, tiltZ) * Vector3.down;
                feet += Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y) * (1.5f * (runs ? 1.75f * (laden ? 0.8f : 1f) : 1f) * pace * dt);
                var slope = new Vector3(down.x, 0f, down.z);
                float steep = slope.magnitude;
                var was = OwnDeck.Now.Stands;
                if (steep > slipAt)
                {
                    was = OwnDeck.Now.Slides;
                    feet += slope / steep * (Mathf.Min((steep - slipAt) * 9f, 3.5f) * dt);
                    if ((Mathf.Abs(feet.x) > half || Mathf.Abs(feet.z) > length * 0.42f) && steep > Mathf.Max(slipAt + (awash ? 0f : 0.14f), 0.8f)) was = OwnDeck.Now.GoesOver;
                }
                s.yaw = yaw;
                s.feet += OwnDeck.Walks(n, s, move, runs, laden, pace, dt);
                Assert.That(OwnDeck.Slides(n, s, down, half, length, awash, dt), Is.EqualTo(was), $"step {i}");
                Same(s.feet, feet, $"the feet, step {i}");
                if (was == OwnDeck.Now.Slides) slid++;
                if (was == OwnDeck.Now.GoesOver)
                {
                    over++;
                    s.feet = feet = Vector3.zero;
                }
                feet = new Vector3(Mathf.Clamp(feet.x, -half, half), 0.3f, Mathf.Clamp(feet.z, -length * 0.42f, length * 0.42f));
                OwnDeck.Keeps(s, half, length, 0.3f);
                Same(s.feet, feet, $"kept aboard, step {i}");
            }
        }
        Assert.That(Math.Min(slid / 10, over), Is.GreaterThan(10), $"slid {slid} steps, went over {over} times");
    }

    [Test]
    public void Hanging_on_to_a_boat_is_as_it_was()
    {
        var n = OneBody.Numbers(false);
        var dice = new Dice(31);
        int aboard = 0, let = 0;
        var s = new BodyState();
        float climb = 0f, moving = 0f, wind = 0f, forward = 0f;
        bool awash = true, left = true, right = true;
        for (int i = 0; i < Steps * 4; i++)
        {
            float dt = dice.In(0.004f, 0.05f), water = 0.3f * Mathf.Sin(i * 0.04f);
            if (i % 150 == 0) (awash, wind, forward) = (dice.One(2), dice.In(0f, 2f), dice.In(-0.2f, 1.6f));
            (left, right) = (!dice.One(20), !dice.One(20));
            Vector3 boat = new(1f, 0.2f, 3f), grip = boat + new Vector3(1.2f, dice.In(-0.3f, 0.4f), 0.5f);
            var was = OwnHang.Now.Hangs;
            var at = s.at;
            if (!left && !right) (was, climb) = (OwnHang.Now.LetGo, 0f);
            else
            {
                float need = (awash ? 2.5f : 5f) * (1f + 0.25f * wind);
                bool hauling = left && right && forward > 0.3f;
                climb = hauling ? climb + dt / need : Mathf.Max(0f, climb - dt * 0.6f);
                if (climb >= 1f) (was, climb) = (OwnHang.Now.Aboard, 0f);
                else
                {
                    var outward = (new Vector3(grip.x - boat.x, 0f, grip.z - boat.z)).normalized;
                    float eye = Mathf.Max(water + 0.16f, grip.y - 0.25f) + climb * 0.75f;
                    at = new Vector3(grip.x, eye - 1.6f, grip.z) + outward * Mathf.Lerp(0.4f, 0.1f, climb);
                    moving = Mathf.Lerp(moving, hauling ? 1f : 0f, 1f - Mathf.Exp(-dt / 0.25f));
                }
            }
            Assert.That(OwnHang.Step(n, s, grip, boat, awash, water, wind, left, right, forward, dt), Is.EqualTo(was), $"step {i}");
            Same(s.at, at, $"at, step {i}");
            Same(s.haul, climb, $"the haul, step {i}");
            Same(s.moving, moving, $"the limbs, step {i}");
            if (was == OwnHang.Now.Aboard) aboard++;
            if (was == OwnHang.Now.LetGo) let++;
        }
        Assert.That(Math.Min(aboard, let), Is.GreaterThan(3), $"aboard {aboard} times, let go {let}");
    }
}
