using System.Collections.Generic;
using UnityEngine;

// How the sea lion that lies on the oars looks at a moment and what is heard of it (#1782), both sums of what is said of it and the world's clock, so alike on every machine: asleep it breathes, and now and then scratches its neck with a hind flipper or lifts its head and yawns; woken it rears and barks, which is the warning; it gallops, reaches out to shove, sits and blows, and wades out until only its head is seen.
public static class SeaLionMoves
{
    public const float YawnEvery = 19f, Afloat = -0.95f, Floats = -0.05f, Bull = 0.12f;

    static float S(float from, float to, float x) => PlantFields.Step(from, to, x);

    static float Bump(float x, float rise, float hold, float fall) => x < 0f ? 0f : S(0f, rise, x) * (1f - S(rise + hold, rise + hold + fall, x));

    public static AshorePose Pose(in SeaLionSaid said, double clock, float ground, Vector3 up, Vector2? after = null, float sea = 0f)
    {
        var at = said.At(clock);
        float into = (float)System.Math.Max(0.0, clock - said.since), deep = S(-0.35f, Afloat, ground - sea);
        bool moves = said.Moves(clock);
        var toward = after.HasValue && said.does is SeaLionDoes.Wakes or SeaLionDoes.Shoves && after.HasValue ? after.Value - at : said.to - said.from;
        var pose = new AshorePose
        {
            kind = AshoreKind.SeaLion, at = new Vector3(at.x, Mathf.Lerp(ground, Mathf.Max(ground, sea + Floats), deep), at.y), up = Vector3.Slerp(up, Vector3.up, deep), size = 1f, tint = Bull,
            facing = said.does == SeaLionDoes.Watches ? said.facing + 0.5f * Mathf.Sin((float)(clock * 0.13 % 6283.0)) : said.Facing(clock, toward), fore = said.Reared(clock), hind = deep,
            stride = said.Went(clock) / AshoreShapes.StrideOf(AshoreKind.SeaLion, said.does == SeaLionDoes.Chases), beat = (float)(clock * (said.does == SeaLionDoes.Blows ? 7.0 : 1.7) % 6283.1853),
        };
        pose.climb = said.does is SeaLionDoes.Watches or SeaLionDoes.Comes ? 1f : deep;
        if (moves) pose.go = said.pace > 3f ? 2f : said.pace > 1.5f ? 1.3f : 1f;
        switch (said.does)
        {
            case SeaLionDoes.Watches:
                pose.fore = 0.85f;
                pose.bow = -0.2f - 0.5f * Barks(said, clock);
                pose.own = Barks(said, clock);
                break;
            case SeaLionDoes.Sleeps:
                Asleep(said, clock, into, ref pose);
                break;
            case SeaLionDoes.Wakes:
            case SeaLionDoes.Chases:
                pose.own = 0.2f + 0.8f * Barks(said, clock);
                pose.bow = -0.35f * Barks(said, clock) * (moves ? 0.5f : 1f);
                break;
            case SeaLionDoes.Shoves:
                pose.heard = Bump(into, 0.12f, 0.2f, 0.4f);
                pose.own = 1f - S(0.4f, 0.8f, into);
                break;
            case SeaLionDoes.Blows:
                pose.own = 0.45f + 0.25f * Mathf.Sin(pose.beat);
                pose.bow = -0.25f + 0.1f * Mathf.Sin(pose.beat);
                break;
            case SeaLionDoes.Sniffs:
                if (!moves) pose.bow = 0.7f + 0.2f * Mathf.Sin(into * 9f);
                break;
            case SeaLionDoes.Eats:
                pose.bow = 0.5f - 0.9f * Mathf.Max(0f, Mathf.Sin(into * 2.4f));
                pose.own = 0.5f + 0.5f * Mathf.Sin(into * 11f);
                break;
        }
        return pose;
    }

    static void Asleep(in SeaLionSaid said, double clock, float into, ref AshorePose pose)
    {
        float awake = Mathf.Clamp01(said.wary * 2f);
        pose.rest = S(0.6f, 3f, into) * (1f - awake);
        long turn = (long)System.Math.Floor(clock / YawnEvery);
        float part = (float)(clock - turn * YawnEvery) - 4f, which = Seeded.Unit((int)said.day, unchecked((int)turn), 1786), calm = S(4f, 6f, into) * (1f - awake);
        if (which < 0.38f)
        {
            pose.paw = Bump(part, 0.7f, 3f, 0.7f) * calm;
            pose.stride += part * 1.1f;
            pose.rest *= 1f - pose.paw;
            pose.fore = Mathf.Max(pose.fore, 0.5f * pose.paw);
            pose.look = 0.9f * pose.paw;
            pose.roll = -0.16f * pose.paw;
        }
        else if (which < 0.72f)
        {
            float yawns = Bump(part, 0.9f, 1.6f, 1.1f) * calm;
            pose.own = Bump(part - 0.7f, 0.5f, 0.8f, 0.6f) * calm;
            pose.fore = Mathf.Max(pose.fore, 0.42f * yawns);
            pose.rest *= 1f - yawns;
            pose.bow = -0.7f * yawns;
        }
        pose.look += 0.35f * (Seeded.Unit((int)said.day, 5, 1787) - 0.5f);
    }

    public static AshorePose Eased(in AshorePose was, in AshorePose now, float dt)
    {
        if (was.kind != AshoreKind.SeaLion || (was.at - now.at).magnitude > 4f || dt <= 0f || dt > 0.5f) return now;
        float slow = 1f - Mathf.Exp(-dt * 5f), quick = 1f - Mathf.Exp(-dt * 12f);
        var p = now;
        p.at = Vector3.Lerp(was.at, now.at, quick);
        p.up = Vector3.Slerp(was.up, now.up, slow);
        p.facing = was.facing + Mathf.DeltaAngle(was.facing * Mathf.Rad2Deg, now.facing * Mathf.Rad2Deg) * Mathf.Deg2Rad * quick;
        p.fore = Mathf.Lerp(was.fore, now.fore, slow);
        p.rest = Mathf.Lerp(was.rest, now.rest, slow);
        p.go = Mathf.Lerp(was.go, now.go, slow);
        p.bow = Mathf.Lerp(was.bow, now.bow, slow);
        p.look = Mathf.Lerp(was.look, now.look, slow);
        p.paw = Mathf.Lerp(was.paw, now.paw, slow);
        p.climb = Mathf.Lerp(was.climb, now.climb, 1f - Mathf.Exp(-dt * 0.05f));
        p.own = Mathf.Lerp(was.own, now.own, 1f - Mathf.Exp(-dt * 25f));
        p.heard = Mathf.Lerp(was.heard, now.heard, quick);
        return p;
    }

    static float Every(SeaLionDoes does) => does switch
    {
        SeaLionDoes.Wakes => 0.42f,
        SeaLionDoes.Chases => 0.55f,
        SeaLionDoes.Watches => 6.5f,
        SeaLionDoes.Comes => 5f,
        _ => 0f,
    };

    static float Barks(in SeaLionSaid said, double clock)
    {
        float every = Every(said.does);
        if (every <= 0f) return 0f;
        int seed = unchecked((int)said.day * 31 + 7);
        long n = (long)System.Math.Floor(clock / every);
        float most = 0f;
        for (long k = n - 1; k <= n; k++) most = Mathf.Max(most, Bump((float)(clock - Uneven.When(seed, k, every, 0.3f)), 0.06f, 0.1f, 0.16f));
        return most;
    }

    public static void Hear(in SeaLionSaid said, double from, double clock, Vector3 at, List<HeardThing> heard)
    {
        if (!said.Here || clock <= from || clock - from > AshoreHeard.MostStep) return;
        int seed = unchecked((int)said.day * 31 + 7);
        float every = Every(said.does);
        var head = at + Vector3.up * 1.1f;
        if (every > 0f && Uneven.Between(seed, from, clock, every, 0.3f, out long n))
            heard.Add(new HeardThing { name = HeardHere.SeaLionBark, at = head, loud = (said.does is SeaLionDoes.Wakes or SeaLionDoes.Chases ? 0.9f : 0.6f) + 0.1f * Uneven.Of(seed, n, 1), pitch = 0.94f + 0.12f * Uneven.Of(seed, n, 2) });
        float breath = said.does == SeaLionDoes.Blows ? 0.9f : said.does == SeaLionDoes.Sleeps ? AshoreHeard.BreathEvery : 0f;
        if (breath > 0f && Uneven.Between(seed + 1, from, clock, breath, 0.3f, out long m))
            heard.Add(new HeardThing { name = HeardHere.SealBreath, at = head, loud = 0.8f, pitch = 0.72f + 0.1f * Uneven.Of(seed, m, 3) });
    }
}
