using UnityEngine;

// The sea lions of an island's rocks (#1782): a bull and his company lying at the edge of the sea some way along the shore from the landing, so a crew has met them, heard them bark and seen that they get up when one comes near before one of them ever lies on its oars. They sleep, scratch and yawn by day; somebody near makes them rear and bark, somebody nearer sends them into the sea, and they come back when it is quiet.
public sealed class SeaLionRocks : AshoreHerd
{
    public const float Share = 0.6f, Least = 24f;

    readonly Vector2[] rests, sea;

    SeaLionRocks(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.SeaLion, salt, count)
    {
        this.home = home;
        rests = new Vector2[count];
        sea = new Vector2[count];
        near = 5f;
        far = 12f;
        flees = 1f;
        runs = 0.13f;
        comesBack = 0.02f;
        round = 24f;
        warnsAll = false;
        seenTo = 380f;
    }

    public static bool Lives(AshoreGround g) => g.radius >= Least && g.biome is not ("jungle" or "mangrove") && Seeded.Unit(g.seed, (int)AshoreKind.SeaLion, 601) < Share;

    public static SeaLionRocks Make(AshoreGround g, int salt, Vector2 about, float from, float to)
    {
        float Suits(Vector2 p)
        {
            float h = g.Height(p);
            if (h < 0.45f || h > 2.6f || g.Slope(p) > 0.5f || g.Clear(p) < 1.1f) return 0f;
            float d = g.ToSea(p, g.Seaward(p), 40f, -0.9f);
            return d < 24f ? 3f + (Turf(g, p) ? 0f : 1.4f) - 0.05f * d - 0.25f * Mathf.Min(g.Clear(p), 6f) - 0.006f * (p - about).magnitude : 0f;
        }
        if (!g.Best(1782 + salt, about, from, to, Suits, out var home, 700)) return null;
        var h = new SeaLionRocks(g, salt, 4 + (int)(Seeded.Unit(g.seed, salt, 1783) * 3.99f), home);
        var down = g.Seaward(home);
        var side = new Vector2(-down.y, down.x);
        for (int k = 0; k < h.count; k++)
        {
            var p = home + (k == 0 ? Vector2.zero : side * ((k % 2 == 0 ? 1f : -1f) * (2.6f + 1.9f * ((k - 1) / 2)) + 0.7f * (h.U(k, 1) - 0.5f)) + down * ((h.U(k, 2) - 0.6f) * 2.6f));
            for (int t = 0; t < 30 && Turf(g, p) && g.Height(p) > 0.5f; t++) p += down * 0.4f;
            for (int t = 0; t < 20 && g.Height(p) < 0.35f; t++) p -= down * 0.4f;
            h.rests[k] = p;
            h.sea[k] = p + down * (g.ToSea(p, down, 45f, -1.3f) + 4f + 6f * h.U(k, 3));
        }
        return h;
    }

    static bool Turf(AshoreGround g, Vector2 p) => g.made.GroundAt(p) is MadeLook.Low or MadeLook.Mid or MadeLook.High;

    float Away(int k, double clock, in AshoreNow now)
    {
        float hour = now.HourAt(clock), ashore = Mathf.Max(Hours(hour, 7f + 2f * U(k, 4), 17.5f + 2f * U(k, 5), 0.5f), k == 0 || U(k, 6) < 0.6f ? 1f : 0f);
        return Mathf.Max(1f - ashore, S(0.45f, 0.7f, now.storm));
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        float x = Mathf.Max(Away(k, clock, now), gone);
        var p = Vector2.Lerp(rests[k], sea[k], x);
        var drift = new Vector2(Mathf.Sin((float)(clock * 0.19 % 6283.0) + k), Mathf.Cos((float)(clock * 0.15 % 6283.0) + k * 2f)) * (1.6f * S(0.85f, 1f, x));
        return new Vector3(p.x + drift.x, Mathf.Max(ground.Height(p + drift), SeaLionMoves.Floats + 0.05f * Mathf.Sin((float)(clock * 1.2 % 6283.0) + k)), p.y + drift.y);
    }

    public float Barks(int k, double clock, float alert)
    {
        double every = k == 0 ? 0.62 : 0.8, bout = clock / 13.0 + U(k, 10) * 7.0;
        long turn = (long)System.Math.Floor(bout);
        bool barking = alert > 0.35f || U(k, turn, 11) < (k == 0 ? 0.3f : 0.06f) && bout - turn < 0.4;
        double into = clock / every + U(k, 12);
        float part = (float)(into - System.Math.Floor(into));
        return barking ? S(0f, 0.12f, part) * (1f - S(0.3f, 0.6f, part)) : 0f;
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        float x = Mathf.Max(Away(k, now.clock, now), gone), length = (sea[k] - rests[k]).magnitude, quiet = Quiet(k, now);
        var here = Flat(pose.at);
        float deep = 1f - S(-0.95f, -0.3f, ground.Height(here));
        pose.up = Vector3.Slerp(ground.Up(here), Vector3.up, deep);
        var down = sea[k] - rests[k];
        float toSea = Mathf.Atan2(down.x, down.y), lies = toSea + Mathf.Lerp(0.7f, 2.6f, U(k, 7)) * (U(k, 8) < 0.5f ? 1f : -1f), afloat = S(0.88f, 0.98f, x);
        pose.facing = Turned(Turned(lies, toSea, S(0f, 0.12f, x)), toSea + Mathf.PI, afloat);
        pose.go = S(0.1f, 0.5f, speed) * (1f - afloat) * (speed > 2.4f ? 2f : 1f);
        pose.stride = x * length / AshoreShapes.StrideOf(kind, pose.go > 1.5f);
        pose.hind = deep;
        pose.climb = Mathf.Max(deep, S(0.02f, 0.2f, x));
        float still = (1f - S(0f, 0.05f, x)) * (1f - S(0.05f, 0.35f, alert)), sits = Now_(k, 40, now.clock, 41f, k == 0 ? 0.6f : 0.22f), barks = Barks(k, now.clock, alert) * (1f - quiet), scratch = Now_(k, 42, now.clock, 17f, 0.12f) * still * (1f - sits);
        float upright = Mathf.Max(Mathf.Max(sits * still, S(0.05f, 0.4f, alert)), Mathf.Max(barks > 0f ? 0.8f : 0f, 0.6f * scratch));
        pose.fore = Mathf.Max(upright, deep > 0.5f ? 0.8f : 0.6f * S(0f, 0.05f, x));
        pose.rest = still * (1f - upright);
        pose.roll = 0.42f * Now_(k, 44, now.clock, 37f, 0.35f) * pose.rest * (U(k, 9) < 0.5f ? 1f : -1f);
        pose.paw = scratch;
        pose.own = barks;
        pose.bow = -0.35f * Now_(k, 46, now.clock, 15f, 0.35f) - 0.4f * barks;
        pose.look = (0.55f * Mathf.Sin(pose.beat * 0.17f) + 0.5f * scratch) * (1f - 0.7f * pose.rest);
        pose.tint = k == 0 ? SeaLionMoves.Bull : 0.5f + 0.5f * U(k, 13);
        pose.size = k == 0 ? 0.98f : 0.62f + 0.18f * U(k, 14);
        double dive = now.clock / 29.0 + U(k, 15) * 5.0;
        pose.gone = afloat > 0.9f && dive - System.Math.Floor(dive) > 0.65;
    }

    public override float Voice(int k, in AshoreNow now, float alert) => Barks(k, now.clock, alert) * (1f - Away(k, now.clock, now)) * (1f - Quiet(k, now));

    public bool Barked(int k, double from, in AshoreNow now, float alert)
    {
        double every = k == 0 ? 0.62 : 0.8, off = U(k, 12);
        return System.Math.Floor(now.clock / every + off) > System.Math.Floor(from / every + off) && Barks(k, (System.Math.Floor(now.clock / every + off) - off + 0.2) * every, alert) > 0.5f && Quiet(k, now) < 0.3f;
    }
}
