using System.Collections.Generic;
using UnityEngine;

// The herds that walk (#246): goats up and down the easiest way there is on the island, deer between their glade and the lee of the hill, geese between the grass and their night's place. A herd is one trail and one day upon it; each of it comes along a little after the one before, spreads out where they stop, and feeds a step at a time. Fleeing is further along the same trail.
public sealed class WalkingHerd : AshoreHerd
{
    public readonly AshoreTrail trail;
    readonly Vector2[] spread;
    readonly float follows, grazes, every;
    public Vector2 nest;
    public bool nests;
    public int eggs, laid;
    public float quickest;
    public int roped = -1;

    WalkingHerd(AshoreGround g, AshoreKind kind, int salt, int count, AshoreTrail trail, float follows, float grazes, float every, float wide) : base(g, kind, salt, count)
    {
        this.trail = trail;
        this.follows = follows;
        this.grazes = grazes;
        this.every = every;
        home = trail.At(trail.length * 0.5f);
        round = trail.length * 0.5f + wide;
        spread = new Vector2[count];
        var stop = trail.At(0f);
        for (int k = 0; k < count; k++)
        {
            float a = (k + 0.6f * U(k, 1)) * 2.39996f, r = wide * Mathf.Sqrt((k + 0.5f) / count);
            spread[k] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
    }

    public static WalkingHerd Goats(AshoreGround g, int salt, Vector2 about, float hourSeconds)
    {
        float Low(Vector2 p) => g.Stands(p, 1.5f, 0.45f) && !g.Sand(p) ? 2f - 0.02f * (p - about).magnitude + 0.1f * Mathf.Min(g.Clear(p), 5f) : 0f;
        if (!g.Best(760 + salt, about, 16f, 60f, Low, out var low)) return null;
        float High(Vector2 p) => g.Stands(p, 0.8f, 0.8f) ? g.Height(p) - 0.05f * (p - low).magnitude : 0f;
        if (!g.Best(761 + salt, low, 30f, 130f, High, out var high)) return null;
        var line = g.Easiest(low, high);
        if (line == null) return null;
        var trail = new AshoreTrail(line);
        float l = trail.length;
        if (l < 20f) return null;
        trail.Day(5.6f, 0.95f, hourSeconds, (l * 0.5f, 7f), (0f, 11.8f), (l * 0.35f, 14.6f), (l * 0.1f, 17f), (l * 0.86f, 29.6f));
        var h = new WalkingHerd(g, AshoreKind.Goat, salt, 5 + (int)(Seeded.Unit(g.seed, salt, 762) * 3.99f), trail, 1.5f, 1.5f, 9f, 4.6f)
        {
            near = 5f, far = 12f, flees = Mathf.Min(20f, l * 0.6f), runs = 4.2f, comesBack = 0.9f, walks = 0.95f, quickest = 4f, seenTo = 320f, warnsAll = false,
        };
        h.roped = (int)(h.U(0, 2) * h.count);
        return h;
    }

    public static WalkingHerd Herd(AshoreGround g, int salt, Vector2 about, float hourSeconds)
    {
        float Glade(Vector2 p) => g.Stands(p, 3f, 0.4f) && !g.Sand(p) ? 2f + 0.25f * Mathf.Min(g.Clear(p), 5.5f) - 0.008f * (p - about).magnitude - g.Slope(p) : 0f;
        if (!g.Best(780 + salt, about, 55f, 130f, Glade, out var glade)) return null;
        float Lee(Vector2 p) => g.Stands(p, 1.2f, 0.5f) && !g.Sand(p) ? 3f + 0.06f * Vector2.Dot(p - glade, g.lee) - (g.Height(p + g.planted.weatherFrom * 25f) > g.Height(p) + 1.5f ? 0f : 1.5f) : 0f;
        if (!g.Best(781 + salt, glade, 45f, 120f, Lee, out var lee)) return null;
        var line = g.Easiest(glade, lee);
        if (line == null) return null;
        var trail = new AshoreTrail(line);
        float l = trail.length;
        if (l < 25f) return null;
        trail.Day(6.6f, 1.25f, hourSeconds, (l * 0.4f, 9.2f), (l * 0.8f, 15.2f), (l * 0.35f, 16.6f), (0f, 30.6f));
        return new WalkingHerd(g, AshoreKind.Deer, salt, 4 + (int)(Seeded.Unit(g.seed, salt, 782) * 2.99f), trail, 2.6f, 2f, 13f, 6.5f)
        {
            near = 17f, far = 34f, flees = Mathf.Min(55f, l * 0.6f), runs = 9.5f, comesBack = 1.2f, walks = 1.25f, quickest = 9f, seenTo = 420f, warnsAll = true,
        };
    }

    public static WalkingHerd Geese(AshoreGround g, int salt, Vector2 about, float hourSeconds)
    {
        float Grass(Vector2 p) => g.Stands(p, 2f, 0.3f) && !g.Sand(p) && g.Height(p) < 14f ? 2f + 0.2f * Mathf.Min(g.Clear(p), 5.5f) - 0.015f * (p - about).magnitude : 0f;
        if (!g.Best(800 + salt, about, 14f, 60f, Grass, out var grass)) return null;
        float Night(Vector2 p) => g.Stands(p, 1.2f, 0.3f) && g.Height(p) < 9f ? 2f - 0.02f * (p - about).magnitude : 0f;
        if (!g.Best(801 + salt, grass, 20f, 60f, Night, out var night)) return null;
        var line = g.Easiest(grass, night);
        if (line == null) return null;
        var trail = new AshoreTrail(line);
        float l = trail.length;
        if (l < 12f) return null;
        trail.Day(5.8f, 0.7f, hourSeconds, (l * 0.3f, 9f), (0f, 16.8f), (l * 0.85f, 29.8f));
        var h = new WalkingHerd(g, AshoreKind.Goose, salt, 5 + (int)(Seeded.Unit(g.seed, salt, 802) * 3.99f), trail, 1.1f, 1.1f, 8f, 3.4f)
        {
            near = 3.2f, far = 8f, flees = Mathf.Min(9f, l * 0.3f), runs = 1.7f, comesBack = 0.4f, walks = 0.7f, quickest = 1.6f, seenTo = 160f, warnsAll = false,
        };
        if (g.Best(803 + salt, trail.At(l * 0.4f), 3f, 14f, p => g.Stands(p, 0.7f, 0.35f) && !g.Sand(p) ? 1f + g.Clear(p) * -0.1f + Seeded.Unit(g.seed, (int)(p.x * 10f), (int)(p.y * 10f)) : 0f, out h.nest))
        {
            h.nests = true;
            h.eggs = h.laid = 3 + (int)(h.U(0, 3) * 2.99f);
        }
        return h;
    }

    float AlongAt(int k, float hour, in AshoreNow now, out float spreads)
    {
        float s = trail.On(Mathf.Repeat(hour - (now.held ? 0f : k * follows / (walks * now.hourSeconds)), 24f), out float stopped);
        spreads = S(0f, 5f, stopped * now.hourSeconds);
        return s;
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        if (nests && k == 0) return On(nest);
        float hour = now.HourAt(clock), s = AlongAt(k, hour, now, out float wide), lying = Lying(hour), bunch = 1f - 0.55f * Quiet(k, now);
        var r = Roam(k, clock, every * (0.8f + 0.5f * U(k, 4)), grazes * (1f - lying), walks * 0.62f);
        var off = (spread[k] * bunch + r.off * (1f - lying)) * wide;
        float run = s + gone, over = Mathf.Max(0f, run - trail.length), part = 1f - 0.6f * Mathf.Clamp01(gone / Mathf.Max(flees, 1f));
        var on = trail.At(Mathf.Min(run, trail.length));
        for (int t = 0; t < 5; t++)
        {
            var p = on + off * part;
            if (ground.Height(p) > 0.4f && ground.Clear(p) > 0.15f) return On(p);
            part *= 0.6f;
        }
        return On(on);
    }

    float Lying(float hour) => kind switch
    {
        AshoreKind.Goat => Mathf.Max(Hours(hour, 20f, 5f, 0.4f), Hours(hour, 12.8f, 14.2f, 0.3f)),
        AshoreKind.Deer => Hours(hour, 10.8f, 14.8f, 0.4f),
        _ => Hours(hour, 19.6f, 5.2f, 0.4f),
    };

    public static float Scolds(float hour) => Hours(hour, 18.1f, 5.6f, 0.3f);

    public float Scolding(int k, in AshoreNow now, float alert)
    {
        if (kind != AshoreKind.Goose) return 0f;
        float hour = now.HourAt(now.clock);
        return Mathf.Max(Scolds(hour) * S(0.05f, 0.4f, alert), nests && k == 0 ? S(0.5f, 0.95f, alert) : 0f) * (1f - Quiet(k, now));
    }

    public override float Voice(int k, in AshoreNow now, float alert) => kind == AshoreKind.Goose ? Scolding(k, now, alert) : 0f;

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        float hour = now.HourAt(now.clock), quiet = Quiet(k, now), s = AlongAt(k, hour, now, out float wide), lying = Lying(hour);
        var r = Roam(k, now.clock, every * (0.8f + 0.5f * U(k, 4)), grazes * (1f - lying), walks * 0.62f);
        bool sits = nests && k == 0;
        float rests = r.facing + (kind == AshoreKind.Deer ? 0f : 0.3f * Mathf.Sin(pose.beat * 0.11f));
        pose.up = ground.Up(Flat(pose.at));
        pose.facing = sits ? U(k, 5) * 6.28f : Turned(rests, Toward(going), S(0.08f, 0.4f, speed));
        float running = S(walks * 1.4f, Mathf.Lerp(walks, quickest, 0.6f), speed);
        pose.go = sits ? 0f : speed > 0.1f ? Mathf.Clamp01(speed / (walks * 0.55f)) + running : 0f;
        pose.stride = (s + gone + r.walked * wide + k * 0.37f) / AshoreShapes.StrideOf(kind, running > 0.5f);
        float feeds = Now_(k, 26, now.clock, kind == AshoreKind.Deer ? 8f : 6f, 0.72f) * (1f - lying), afraid = Mathf.Max(alert, quiet);
        float down = lying * (1f - S(0.15f, 0.5f, afraid)) * wide * (U(k, 6) < 0.85f ? 1f : 0f);
        pose.rest = sits ? 1f - 0.5f * S(0.5f, 0.95f, alert) : down;
        pose.bow = Mathf.Lerp(feeds * (1f - down) * (1f - Mathf.Clamp01(pose.go) * 0.85f), -1f, S(0.1f, 0.5f, afraid));
        pose.look = (1f - S(0.5f, 1f, pose.go)) * (0.6f * Mathf.Sin(pose.beat * 0.37f) * (1f - feeds));
        pose.own = kind == AshoreKind.Goose ? Scolding(k, now, alert) : kind == AshoreKind.Deer ? (k == 0 ? 1f : 0f) : 0f;
        if (kind == AshoreKind.Goat) pose.size = k > 1 && U(k, 7) < 0.3f ? 0.62f : 1f + 0.12f * U(k, 8);
        if (kind == AshoreKind.Deer) pose.size = k == 0 ? 1.12f : U(k, 7) < 0.3f ? 0.7f : 0.94f + 0.06f * U(k, 8);
        if (kind == AshoreKind.Goose) pose.size *= 1.2f;
        if (kind == AshoreKind.Goose && pose.go < 0.1f && !sits && lying < 0.5f && Now_(k, 28, now.clock, 21f, 0.06f) > 0.5f) pose.own = 0.4f;
    }
}

public sealed class SealBeach : AshoreHerd
{
    readonly Vector2[] rests, sea;
    const float Floats = -0.16f;

    SealBeach(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.Seal, salt, count)
    {
        this.home = home;
        rests = new Vector2[count];
        sea = new Vector2[count];
        near = 7f;
        far = 15f;
        flees = 1f;
        runs = 0.1f;
        comesBack = 0.02f;
        round = 22f;
        warnsAll = true;
        seenTo = 260f;
    }

    public static float Quiet(AshoreGround g, Vector2 p, Vector2 way) => 1f + Vector2.Dot(way, g.lee);

    public static SealBeach Make(AshoreGround g, int salt, Vector2 about, float from, float to)
    {
        float Suits(Vector2 p)
        {
            float h = g.Height(p);
            if (h < 0.35f || h > 1.5f || g.Slope(p) > 0.35f || g.Clear(p) < 0.8f) return 0f;
            var way = g.Seaward(p);
            float d = g.ToSea(p, way, 40f, -0.9f);
            return d < 30f ? 3f + Quiet(g, p, way) - 0.06f * d - 0.008f * (p - about).magnitude : 0f;
        }
        if (!g.Best(820 + salt, about, from, to, Suits, out var home, 700)) return null;
        var h = new SealBeach(g, salt, 4 + (int)(Seeded.Unit(g.seed, salt, 821) * 3.99f), home);
        var down = g.Seaward(home);
        var side = new Vector2(-down.y, down.x);
        for (int k = 0; k < h.count; k++)
        {
            var p = home + side * ((k - h.count * 0.5f + 0.5f) * 2.1f + (h.U(k, 1) - 0.5f)) + down * ((h.U(k, 2) - 0.6f) * 3f);
            for (int t = 0; t < 20 && g.Height(p) < 0.3f; t++) p -= down * 0.4f;
            h.rests[k] = p;
            h.sea[k] = p + down * (g.ToSea(p, down, 45f, -1.1f) + 3f + 5f * h.U(k, 3));
        }
        return h;
    }

    float Away(int k, double clock, in AshoreNow now)
    {
        float hour = now.HourAt(clock), out_ = Mathf.Max(Hours(hour, 8.2f + 2f * U(k, 4), 17f + 2f * U(k, 5), 0.5f), U(k, 6) < 0.4f ? 1f : 0f);
        return Mathf.Max(1f - out_, S(0.35f, 0.6f, now.storm));
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        float x = Mathf.Max(Away(k, clock, now), gone);
        var p = Vector2.Lerp(rests[k], sea[k], x);
        var drift = new Vector2(Mathf.Sin((float)(clock * 0.21 % 6283.0) + k), Mathf.Cos((float)(clock * 0.17 % 6283.0) + k * 2f)) * (1.4f * S(0.85f, 1f, x));
        float h = ground.Height(p + drift);
        return new Vector3(p.x + drift.x, Mathf.Max(h, Floats - 0.1f + 0.05f * Mathf.Sin((float)(clock * 1.3 % 6283.0) + k)), p.y + drift.y);
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        float away = Away(k, now.clock, now), x = Mathf.Max(away, gone), afloat = S(0.88f, 0.98f, x), length = (sea[k] - rests[k]).magnitude;
        var here = Flat(pose.at);
        bool dry = ground.Height(here) > -0.12f;
        pose.up = dry ? ground.Up(here) : Vector3.up;
        var down = sea[k] - rests[k];
        float lies = Mathf.Atan2(down.x, down.y) + Mathf.Lerp(1.2f, 2.6f, U(k, 7)) * (U(k, 8) < 0.5f ? 1f : -1f), toSea = Mathf.Atan2(down.x, down.y);
        float moving = S(0.1f, 0.5f, speed) * (1f - afloat);
        pose.facing = Turned(Turned(lies, toSea, S(0f, 0.12f, x)), toSea + Mathf.PI, afloat);
        pose.go = dry ? moving : moving * 0.5f;
        pose.stride = x * length / AshoreShapes.StrideOf(kind, false);
        pose.bow = -Mathf.Max(Mathf.Max(alert, S(0.4f, 0.8f, Quiet(k, now))), Now_(k, 30, now.clock, 11f, 0.2f));
        pose.rest = 0.35f + 0.65f * Now_(k, 32, now.clock, 26f, 0.45f);
        pose.roll = 0.5f * Now_(k, 34, now.clock, 19f, 0.3f) * (1f - S(0.1f, 0.4f, alert));
        pose.look = 0.5f * Mathf.Sin(pose.beat * 0.4f);
        pose.own = afloat;
        pose.size = k == 0 ? 1.15f : 0.8f + 0.25f * U(k, 9);
        double dive = now.clock / 23.0 + U(k, 10) * 5.0;
        pose.gone = afloat > 0.9f && dive - System.Math.Floor(dive) > 0.7;
    }

    public override float Voice(int k, in AshoreNow now, float alert) => (1f - Away(k, now.clock, now)) * Now_(k, 36, now.clock, 14f, 0.15f) * (1f - Quiet(k, now));
}
