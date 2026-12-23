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
                var step = OwnWalk.Strides(n, s, new OwnWalk.Seen { heading = SailorDeeds.Heading(yaw, move), pushed = pushed, runs = runs, laden = laden, hauls = hauls, going = going, crouches = pace, depth = depth }, 1.2f, 1.35f, dt);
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
}
