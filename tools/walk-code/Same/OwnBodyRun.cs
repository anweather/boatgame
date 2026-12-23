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
            var step = OwnWalk.Strides(n, s, new OwnWalk.Seen { heading = SailorDeeds.Heading(s.yaw, move), pushed = i % 170 == 0 ? new Vector3(1f, 0f, 0.4f) : Vector3.zero, runs = i % 400 > 200, laden = i % 700 > 500, hauls = 1f, going = 1f, crouches = 1f, depth = i % 300 > 250 ? 0.6f : 0f }, 1.2f, 1.35f, dt);
            var next = s.at + step;
            float under = OwnWalk.Goes(n, s, step, next, here, Ground(next.x, next.z), i % 90 > 85, move, dt);
            if (OwnWalk.Falls(n, s, under, i % 57 == 0, i % 300 > 250 ? 0.6f : 0f, dt)) all.Add(s.jumpTop);
            Lay(all, s);
            all.Add(OwnWalk.Bobs(n, s));
        }
    }

    public static void Go(List<float> all)
    {
        foreach (var n in new[] { OneBody.Numbers(false), OneBody.Numbers(true), Every() }) Walks(all, n);
    }
}
