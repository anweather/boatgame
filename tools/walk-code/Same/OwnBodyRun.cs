using System.Collections.Generic;
using UnityEngine;

// One's own body put through its paces for the page: each way it goes, by the game's numbers and by the felt ones, over made ground, every number it comes to laid down to be held against .NET's.
public static class OwnBodyRun
{
    static float Ground(float x, float z) => 0.4f * Mathf.Sin(x * 0.6f) + (Mathf.Repeat(x + z, 9f) > 7f ? 0.7f : 0f);

    static Vector2 Move(int seed, int i) => Seeded.Unit(seed, i / 40) < 0.2f ? Vector2.zero : new Vector2(Seeded.Unit(seed, i / 40 + 500) - 0.5f, Seeded.Unit(seed, i / 40 + 900));

    static void Lay(List<float> all, BodyState s)
    {
        all.Add(s.at.x);
        all.Add(s.at.y);
        all.Add(s.at.z);
        all.Add(s.rise);
        all.Add(s.stroke);
        all.Add(s.inAir ? 1f : 0f);
    }

    static BodyNumbers Every()
    {
        var n = OneBody.Numbers(true);
        (n.startsIn, n.stopsIn, n.turnsRoundIn) = (0.3f, 0.2f, 0.25f);
        (n.jumpLateBy, n.jumpEarlyBy, n.steersInAir) = (0.1f, 0.12f, 4f);
        (n.keepsToGround, n.headBobs, n.headBobsRound) = (0.2f, 0.03f, 0.8f);
        return n;
    }

    static void Walks(List<float> all, BodyNumbers n)
    {
        const float dt = 1f / 60f;
        var s = new BodyState();
        for (int i = 0; i < 1200; i++)
        {
            var move = Move(3, i);
            s.yaw = i * 0.7f;
            float here = Ground(s.at.x, s.at.z);
            var step = OwnWalk.Strides(n, s, new OwnWalk.Seen { heading = SailorDeeds.Heading(s.yaw, move), pushed = i % 170 == 0 ? new Vector3(1f, 0f, 0.4f) : Vector3.zero, runs = i % 400 > 200, laden = i % 700 > 500, hauls = 1f, going = 1f, crouches = 1f, depth = i % 300 > 250 ? 0.6f : 0f }, dt);
            var next = s.at + step;
            float under = OwnWalk.Goes(n, s, step, next, here, Ground(next.x, next.z), i % 90 > 85, move, dt);
            if (OwnWalk.Falls(n, s, under, i % 57 == 0, i % 300 > 250 ? 0.6f : 0f, dt)) all.Add(s.jumpTop);
            Lay(all, s);
            OwnWalk.Gives(n, s, dt);
            OwnSwim.Eases(n, s, i % 400 == 0, dt);
            all.Add(OwnWalk.Eyes(n, s));
            all.Add(s.eyesOff);
        }
    }

    static void Swims(List<float> all, BodyNumbers n)
    {
        const float dt = 1f / 60f;
        var s = new BodyState { at = new Vector3(0f, 0.4f, 0f), inAir = true, rise = -4f };
        for (int i = 0; i < 1500; i++)
        {
            float water = 0.3f * Mathf.Sin(i * 0.03f), bed = i % 900 < 700 ? -6f : -0.8f, pitch = i % 400 < 200 ? 50f : -30f;
            all.Add((float)OwnSwim.Judges(n, s, water, bed, i % 500 == 0, dt));
            if (s.swimming)
            {
                var step = OwnWalk.Strides(n, s, new OwnWalk.Seen { heading = new Vector3(0.6f, 0f, 0.8f), strokesHard = i % 200 > 100, hauls = 1f, going = 1f, crouches = 1f, depth = water - bed }, dt);
                OwnSwim.Drifts(n, s, new Vector3(0.2f, 0f, -0.1f), Vector3.zero, dt);
                if (i % 37 == 0) OwnSwim.PushedOffBy(s, new Vector3(0.1f, -0.2f, 0.05f), dt);
                all.Add(OwnSwim.Sinks(n, s, pitch, 1f, water, water - bed, false, -1f, dt));
                if (i % 300 == 200) OwnSwim.RoofAt(s, 0.2f);
                s.at += step;
                OwnSwim.Settles(n, s, step, pitch, 1f, dt);
            }
            else OwnSwim.Dry(s, water, dt);
            Lay(all, s);
            foreach (float v in new[] { s.under, s.breath, s.floatAt }) all.Add(v);
        }
    }

    static void Dives(List<float> all, BodyNumbers n)
    {
        for (int k = 0; k < 8; k++)
        {
            var s = new BodyState { at = new Vector3(0f, 1f + k * 0.5f, 0f), pitch = k * 6f };
            all.Add(OwnDive.DeepEnough(d => 1f + k * 0.2f * d) ? 1f : 0f);
            OwnDive.Begins(n, s, new Vector3(k * 0.4f, 0.2f, -0.3f), new Vector3(0.2f, 0f, 1f));
            for (int i = 0; i < 400 && s.diving; i++)
            {
                all.Add(OwnDive.Falls(n, s, 0.1f, 1f / 60f) ? 1f : 0f);
                all.Add((float)OwnDive.Glides(n, s, 0.1f, k == 3 ? 0.6f : -4f, 1f / 60f));
                Lay(all, s);
                all.Add(s.pitch);
                all.Add(s.under);
            }
        }
    }

    static void Rests(List<float> all, BodyNumbers n)
    {
        var s = new BodyState();
        var down = new KnockedDown();
        for (int i = 0; i < 900; i++)
        {
            if (i == 500)
            {
                down.Knock(1.5f);
                OwnFall.Lies(n, s);
            }
            if (i % 130 == 60) OwnFall.Pushed(s, new Vector3(2f, 1f, -0.7f), i * 0.02);
            all.Add((float)down.Step(0.02f, i % 3 == 0, false));
            all.Add(OwnRest.Rises(n, s, i % 210 == 209) ? 1f : 0f);
            OwnRest.Looks(s, new Vector2(i % 40 - 18f, i % 30 - 15f));
            all.Add(OwnRest.Settles(n, s, down, i % 45 == 0, i % 200 > 190, false, i % 300 != 299, true, () => i % 2 == 0, () => i % 7 != 0) ? 1f : 0f);
            if (i == 700) OwnRest.Takes(n, s, 40f, Rest.Pose.Sitting, true, 3);
            OwnRest.Lowers(n, s, n.eyesHigh, false, 0f, 0.02f);
            var by = OwnFall.Staggers(s, i * 0.02, 0.02f);
            foreach (float v in new[] { by.x, by.z, s.yaw, s.pitch, s.bodyYaw, s.lowered, s.backBy, (int)s.pose, s.onEdge ? 1f : 0f, s.restingAt }) all.Add(v);
        }
    }

    static void Slides(List<float> all, BodyNumbers n)
    {
        var s = new BodyState();
        for (int i = 0; i < 700; i++)
        {
            var down = Quaternion.Euler(40f * Mathf.Sin(i * 0.02f), 0f, 58f * Mathf.Sin(i * 0.013f)) * Vector3.down;
            s.yaw = i * 1.3f;
            s.feet += OwnDeck.Walks(n, s, Move(9, i), i % 200 > 100, false, 1f, 1f / 60f);
            all.Add((float)OwnDeck.Slides(n, s, down, 1.2f, 4.6f, i % 400 < 200, 1f / 60f));
            OwnDeck.Keeps(s, 1.2f, 4.6f, 0.3f);
            all.Add(s.feet.x);
            all.Add(s.feet.z);
        }
    }

    static void Hangs(List<float> all, BodyNumbers n)
    {
        var s = new BodyState();
        for (int i = 0; i < 900; i++)
        {
            all.Add((float)OwnHang.Step(n, s, new Vector3(1.2f, 0.1f * Mathf.Sin(i * 0.05f), 0.4f), new Vector3(0.1f, 0f, 0.2f), i < 450, 0.05f, 0.6f, i % 200 != 0, i % 50 > 3, 1f, 1f / 60f));
            foreach (float v in new[] { s.at.x, s.at.y, s.at.z, s.haul, s.moving }) all.Add(v);
        }
    }

    static void Climbs(List<float> all, bool felt)
    {
        var line = new ClimbLine(new Vector3(3f, 1f, 2f), new Vector3(3.2f, 5.4f, 2.5f), new Vector3(0.3f, 0f, 1f), 0.5f, new Vector3(3f, 1f, 1.4f), new Vector3(3.2f, 5.4f, 3f));
        var pace = OneBody.Ladders(felt);
        if (felt) pace.pullsAtEachRung = 0.4f;
        var w = new LadderWalk { pace = pace };
        var s = new BodyState();
        w.TakesHold(line, 1f, false);
        for (int i = 0; i < 900; i++)
        {
            float forward = i % 260 < 200 ? 0.8f : -0.9f;
            if (w.Climbing) all.Add((float)w.Climbs(forward, i % 100 - 50f, i % 300 > 250 ? 1 : 0, false, 1f / 60f));
            else w.TakesHold(line, 9f, true);
            var at = w.Feet;
            all.Add((float)OwnRungs.Step(OneBody.Numbers(felt), s, 8f, i > 300, i % 50 > 0, i % 7 > 0, forward, 1f / 30f));
            foreach (float v in new[] { at.x, at.y, at.z, s.climbedTo, s.moving }) all.Add(v);
        }
    }

    public static void Go(List<float> all)
    {
        foreach (bool felt in new[] { false, true }) Climbs(all, felt);
        foreach (var n in new[] { OneBody.Numbers(false), OneBody.Numbers(true), Every() })
        {
            Walks(all, n);
            Swims(all, n);
            Dives(all, n);
            Rests(all, n);
            Slides(all, n);
            Hangs(all, n);
        }
    }
}
