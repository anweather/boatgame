using System.Collections.Generic;
using UnityEngine;

// The ones that fly (#246): gulls standing bill to the wind and changing places by a turn over the water; puffins at their burrows and out to the fish and back by one line; bats out of one tree at dusk, away toward the nearest land; larks climbing up their own song; fireflies over the wet ground. Every flight is one closed line from the clock.
public sealed class GullShore : AshoreHerd
{
    readonly Vector2 seaward;
    const float FlyFor = 13f, Drawn = 55f, Comes = 5f, Glides = 0.12f, BeatsFor = 0.65f;

    GullShore(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.Gull, salt, count)
    {
        this.home = home;
        seaward = g.Seaward(home);
        near = 5f;
        far = 10f;
        flees = 1f;
        runs = 0.5f;
        comesBack = 0.09f;
        round = 24f;
        seenTo = 420f;
    }

    public static GullShore Make(AshoreGround g, int salt, Vector2 about, float from, float to)
    {
        float Suits(Vector2 p, float high, float steep) => g.Stands(p, 0.8f, steep) && g.Height(p) < high ? 2f + (g.Sand(p) ? 0.5f : 0f) - 0.006f * (p - about).magnitude : 0f;
        return g.Best(840 + salt, about, from, to, p => Suits(p, 3.5f, 0.4f), out var home) || g.Best(841 + salt, about, 3f, to * 2.5f, p => Suits(p, 14f, 0.9f) - 0.004f * (p - about).magnitude, out home) ? new GullShore(g, salt, 6 + (int)(Seeded.Unit(g.seed, salt, 841) * 3.99f), home) : null;
    }

    Vector2 Spot(int k, long turn)
    {
        for (int t = 0; t < 6; t++)
        {
            float a = U(k, turn, 1 + t) * Mathf.PI * 2f, r = 2f + 9f * U(k, turn, 11 + t);
            var p = home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            if (ground.Height(p) > 0.25f && ground.Clear(p) > 0.4f && ground.Slope(p) < 0.6f) return p;
        }
        return home + new Vector2(Mathf.Cos(k * 2.4f), Mathf.Sin(k * 2.4f)) * (1f + 0.35f * k);
    }

    float Every(int k) => 44f + 40f * U(k, 21);

    const long Night = -1000;

    static bool Asleep(float hour) => hour > 18.9f || hour < 5.2f;

    Vector3 Calm(int k, double clock, in AshoreNow now, out float air)
    {
        double turned = clock / Every(k) + U(k, 22) * 9.0;
        long turn = (long)System.Math.Floor(turned);
        float into = (float)(turned - turn) * Every(k);
        bool sleeps = Asleep(now.HourAt(clock - into)), slept = Asleep(now.HourAt(clock - into - Every(k)));
        Vector2 a = Spot(k, slept ? Night : turn - 1), b = Spot(k, sleeps ? Night : turn);
        float e = sleeps && slept ? 1f : Mathf.Clamp01(into / FlyFor);
        air = Mathf.Sin(Mathf.PI * e);
        if (e >= 1f) return On(b);
        float eased = e * e * (3f - 2f * e), round_ = eased * Mathf.PI * 2f, wide = 9f + 9f * U(k, turn, 23);
        var side = new Vector2(-seaward.y, seaward.x) * (U(k, turn, 24) < 0.5f ? 1f : -1f);
        var p = Vector2.Lerp(a, b, eased) + (seaward * (1f - Mathf.Cos(round_)) + side * Mathf.Sin(round_)) * wide;
        return On(p, 0f) is var on ? new Vector3(p.x, Mathf.Max(Mathf.Lerp(ground.Height(a), ground.Height(b), eased), Mathf.Max(on.y, 0f)) + (5f + 6f * U(k, turn, 25)) * Mathf.Pow(air, 0.8f), p.y) : default;
    }

    bool Food(int k, double clock, in AshoreNow now, out Vector2 at, out float comes)
    {
        at = default;
        comes = 0f;
        if (now.food == null) return false;
        foreach (var f in now.food)
        {
            if ((f.at - home).magnitude > Drawn) continue;
            float here = S(0f, 1f, (float)(clock - f.since - 0.6 - 5.0 * U(k, 26)) / Comes);
            if (here <= comes) continue;
            comes = here;
            float a = k * 2.39996f + (float)(clock * 0.05 % 6283.0), r = 0.55f + 0.24f * k + 0.25f * Mathf.Sin((float)(clock * 0.9 % 6283.0) + k * 1.7f);
            at = f.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
        return comes > 0f;
    }

    Vector3 Up(int k, double clock)
    {
        float wide = 8f + 9f * U(k, 27), a = (float)(clock * 7.5 / wide % (Mathf.PI * 2.0)) * (U(k, 28) < 0.5f ? 1f : -1f) + U(k, 29) * 6.28f;
        var p = home + seaward * 14f + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * wide;
        return new Vector3(p.x, Mathf.Max(ground.Height(p), 0f) + 7f + 6f * U(k, 30), p.y);
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        var at = Calm(k, clock, now, out _);
        if (Food(k, clock, now, out var to, out float comes))
        {
            float lift = Mathf.Sin(Mathf.PI * comes) * 5f;
            at = Vector3.Lerp(at, On(to), comes);
            at.y = Mathf.Max(at.y, ground.Height(Flat(at))) + lift;
        }
        if (gone <= 0f) return at;
        return Vector3.Lerp(at, Up(k, clock), S(0f, 1f, gone));
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        var here = Flat(pose.at);
        float over = pose.at.y - Mathf.Max(ground.Height(here), 0f), air = S(0.05f, 0.7f, over);
        bool eats = Food(k, now.clock, now, out var to, out float comes);
        pose.size *= 1.3f;
        pose.wings = air;
        pose.up = air > 0.3f ? Vector3.up : ground.Up(here);
        float toWind = now.wind.sqrMagnitude > 0.01f ? Mathf.Atan2(-now.wind.x, -now.wind.y) : Mathf.Atan2(seaward.x, seaward.y);
        float stands = toWind + (U(k, 31) - 0.5f) * 0.35f;
        if (eats && comes > 0.95f)
        {
            Vector2 middle = default;
            foreach (var f in now.food)
                if ((f.at - here).magnitude < 4f) middle = f.at;
            stands = Mathf.Atan2(middle.x - here.x, middle.y - here.y);
        }
        pose.facing = Turned(stands, Toward(going), Mathf.Max(S(1f, 3f, speed), 0f));
        float hour = now.HourAt(now.clock), night = Hours(hour, 19.8f, 5f, 0.3f);
        pose.go = air > 0.5f ? Mathf.Lerp(Glides, 1f, Mathf.Max(Now_(k, 40, now.clock, 2.3f, BeatsFor), Mathf.Max(S(0f, 1.5f, going.y), S(0f, 0.4f, gone)))) : speed > 0.08f ? Mathf.Clamp01(speed / 0.3f) : 0f;
        pose.beat = (float)((now.clock * 15.5 + U(k, 32) * 60.0) % 6283.1853);
        pose.stride = (here.x + here.y) / AshoreShapes.StrideOf(kind, false);
        pose.rest = night * (1f - air);
        pose.bow = eats && comes > 0.95f ? Now_(k, 42, now.clock, 1.1f, 0.5f) : -S(0.2f, 0.7f, alert);
        pose.own = eats && comes > 0.95f ? Now_(k, 44, now.clock, 1.7f, 0.35f) : Now_(k, 46, now.clock, 9f, 0.07f) * (1f - air) * (1f - night);
        pose.look = 0.6f * Mathf.Sin(pose.beat * 0.05f) * (1f - air);
    }

    public override float Voice(int k, in AshoreNow now, float alert) => Food(k, now.clock, now, out _, out float comes) ? comes : Mathf.Max(alert * 0.6f, Now_(k, 46, now.clock, 9f, 0.07f)) * (1f - Quiet(k, now));
}

public sealed class PuffinSlope : AshoreHerd
{
    readonly Vector2[] hole, stands;
    public readonly Vector2 toFish;
    const float Flies = 11f, Leg = 22f;

    public Vector2 HoleOf(int k) => hole[k];

    PuffinSlope(AshoreGround g, int salt, int count, Vector2 home, Vector2 toFish) : base(g, AshoreKind.Puffin, salt, count)
    {
        this.home = home;
        this.toFish = toFish;
        hole = new Vector2[count];
        stands = new Vector2[count];
        near = 3.5f;
        far = 7f;
        flees = 1f;
        runs = 0.55f;
        comesBack = 0.07f;
        round = 16f;
        seenTo = 330f;
    }

    public static PuffinSlope Make(AshoreGround g, int salt, Vector2 about, float from, float to, Vector2? fish)
    {
        float Suits(Vector2 p)
        {
            if (!g.Stands(p, 1f, 0.95f) || g.Sand(p) || g.Height(p) < 2f) return 0f;
            float d = g.ToSea(p, g.Seaward(p), 70f);
            return 2f + S(0.1f, 0.4f, g.Slope(p)) + S(2f, 9f, g.Height(p)) - 0.015f * d - 0.006f * (p - about).magnitude;
        }
        if (!g.Best(860 + salt, about, from, to, Suits, out var home)) return null;
        var way = fish.HasValue ? (fish.Value - home).normalized : g.Seaward(home);
        var h = new PuffinSlope(g, salt, 13 + (int)(Seeded.Unit(g.seed, salt, 861) * 7.99f), home, way);
        for (int k = 0; k < h.count; k++)
            for (int t = 0; t < 12; t++)
            {
                float a = (k + 0.7f * h.U(k, t, 1)) * 2.39996f, r = 1.35f * Mathf.Sqrt(k + 0.6f) * (1f - 0.05f * t);
                var p = home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                var down = -g.Rise(p);
                down = down.sqrMagnitude > 1e-3f ? down.normalized : way;
                h.hole[k] = p;
                h.stands[k] = p + down * (0.45f + 0.35f * h.U(k, 2)) + new Vector2(-down.y, down.x) * (h.U(k, 3) - 0.5f) * 0.6f;
                if (g.Height(p) > 1.2f && g.Clear(p) > 0.25f && g.Slope(p) < 1.2f) break;
            }
        return h;
    }

    float Stands_(int k) => 70f + 50f * U(k, 4);

    float Out_(int k) => 9f + 20f * U(k, 5);

    float At_(int k, double clock, in AshoreNow now, out bool up, out float every)
    {
        every = Stands_(k) + Leg * 2f + Out_(k) + 13f;
        double turned = clock / every + U(k, 6) * 7.0;
        long turn = (long)System.Math.Floor(turned);
        float into = (float)(turned - turn) * every, hour = now.HourAt(clock - into);
        up = Hours(hour, 5.4f + U(k, 7), 19f + U(k, 8), 0.02f) > 0.5f && now.storm < 0.5f;
        return into;
    }

    Vector3 Flight(int k, float t)
    {
        float d = Flies * (Leg * t - 1.6f * Mathf.Sin(t * Mathf.PI * 0.5f) * (1f - t)), fan = (U(k, 9) - 0.5f) * 0.35f;
        var way = new Vector2(toFish.x * Mathf.Cos(fan) - toFish.y * Mathf.Sin(fan), toFish.x * Mathf.Sin(fan) + toFish.y * Mathf.Cos(fan));
        var p = stands[k] + way * d;
        float from = ground.Height(stands[k]), high = Mathf.Lerp(from + 2.2f * S(0f, 0.12f, t), 1.2f + 2f * U(k, 10), S(0.05f, 0.6f, t));
        return new Vector3(p.x, Mathf.Max(high, Mathf.Max(ground.Height(p), 0f) + 1.1f * S(0f, 0.06f, t)), p.y);
    }

    Vector3 Whole(int k, double clock, in AshoreNow now, out bool under, out bool fish)
    {
        float t = At_(k, clock, now, out bool up, out _), stand = Stands_(k), away = Out_(k);
        under = fish = false;
        if (!up)
        {
            under = true;
            return On(hole[k]);
        }
        if (t < 2.5f) return On(Vector2.Lerp(hole[k], stands[k], t / 2.5f));
        t -= 2.5f;
        if (t < stand) return On(stands[k]);
        t -= stand;
        if (t < Leg) return Flight(k, t / Leg);
        t -= Leg;
        if (t < away)
        {
            under = true;
            return Flight(k, 1f);
        }
        t -= away;
        fish = true;
        if (t < Leg) return Flight(k, 1f - t / Leg);
        t -= Leg;
        if (t < 4f) return On(stands[k]);
        t -= 4f;
        if (t < 2.5f) return On(Vector2.Lerp(stands[k], hole[k], t / 2.5f));
        under = true;
        fish = false;
        return On(hole[k]);
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        var at = Whole(k, clock, now, out _, out _);
        if (gone <= 0f || (Flat(at) - stands[k]).magnitude > 2f) return at;
        return On(Vector2.Lerp(Flat(at), hole[k], S(0f, 1f, gone)), Mathf.Max(0f, at.y - ground.Height(Flat(at))) * (1f - gone));
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        Whole(k, now.clock, now, out bool under, out bool fish);
        var here = Flat(pose.at);
        float over = pose.at.y - Mathf.Max(ground.Height(here), 0f), air = S(0.12f, 0.7f, over), quiet = Quiet(k, now);
        pose.size *= 1.4f;
        pose.gone = under || (here - hole[k]).magnitude < 0.08f;
        pose.wings = air;
        pose.up = air > 0.3f ? Vector3.up : ground.Up(here) * 0.25f + Vector3.up * 0.75f;
        float stands_ = Mathf.Atan2(toFish.x, toFish.y) + (U(k, 11) - 0.5f) * 2.2f;
        pose.facing = Turned(stands_, Toward(going), S(0.1f, 0.5f, speed));
        pose.go = air > 0.5f ? 1f : speed > 0.06f ? Mathf.Clamp01(speed / 0.2f) : 0f;
        pose.beat = air > 0.5f ? (float)((now.clock * 44.0 + k) % 6283.1853) : pose.beat;
        pose.stride = (here - stands[k]).magnitude / AshoreShapes.StrideOf(kind, false);
        pose.bow = Mathf.Lerp(0.5f * Now_(k, 50, now.clock, 4f, 0.2f), -1f, Mathf.Max(alert, quiet));
        pose.look = (1f - air) * 0.9f * Mathf.Sin(pose.beat * 0.55f);
        pose.own = fish ? 1f : 0f;
    }

    public override float Voice(int k, in AshoreNow now, float alert)
    {
        Whole(k, now.clock, now, out bool under, out _);
        return under ? 0.5f * Now_(k, 52, now.clock, 6f, 0.3f) * (1f - Quiet(k, now)) : 0f;
    }
}

public sealed class BatTree : AshoreHerd
{
    readonly Vector3[] hangs;
    public readonly Vector2 toLand;
    const float Seen = 75f, Flies = 8.5f;

    BatTree(AshoreGround g, int salt, int count, Vector2 home, Vector2 toLand) : base(g, AshoreKind.FruitBat, salt, count)
    {
        this.home = home;
        this.toLand = toLand;
        hangs = new Vector3[count];
        near = 3f;
        far = 8f;
        flees = 0f;
        round = 10f;
        seenTo = 520f;
    }

    public static BatTree Make(AshoreGround g, int salt, Vector2 about, float to, System.Func<PlantedPiece, float> tall, Vector2? land)
    {
        PlantedPiece best = default;
        float most = 0f;
        foreach (var t in g.tall)
        {
            if (!Roosts(t.kind)) continue;
            float d = (t.Local - about).magnitude, high = tall(t);
            if (d > to || high < 5f) continue;
            float s = high * 0.12f + 3f - 0.03f * d;
            if (s <= most) continue;
            most = s;
            best = t;
        }
        if (most <= 0f) return null;
        var h = new BatTree(g, salt, 14 + (int)(Seeded.Unit(g.seed, salt, 881) * 8.99f), best.Local, (land ?? g.Seaward(best.Local) * 100f).normalized);
        float top = tall(best);
        for (int k = 0; k < h.count; k++)
        {
            float a = (k / 5 + 0.22f * (k % 5 - 2) / 1.2f + 0.3f) * 1.35f, r = top * Mathf.Lerp(0.14f, 0.3f, h.U(k / 5, 1)) + 0.12f * (k % 5);
            var p = best.Local + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            h.hangs[k] = new Vector3(p.x, best.at.y + top * Mathf.Lerp(0.62f, 0.7f, h.U(k / 5, 2)) - 0.05f * h.U(k, 3), p.y);
        }
        return h;
    }

    public static bool Roosts(IslandPlant kind) => kind is IslandPlant.ButtressTree or IslandPlant.StiltTree or IslandPlant.FanTree or IslandPlant.Oak or IslandPlant.JarTree;

    public float Leaves(int k) => 17.75f + 0.85f * U(k, 4);

    float Since(int k, double clock, in AshoreNow now, out bool homing)
    {
        float hour = now.HourAt(clock), leaves = Leaves(k), returns = 4.5f + 0.8f * U(k, 5);
        homing = false;
        if (now.held && hour > 17.75f && hour < 19f) return (float)((clock + U(k, 6) * 40.0) % 40.0) - 4f;
        if (hour >= leaves) return (hour - leaves) * now.hourSeconds;
        if (hour < returns)
        {
            homing = true;
            return (returns - hour) * now.hourSeconds;
        }
        return -1f;
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        float t = Since(k, clock, now, out _);
        var from = hangs[k];
        if (t <= 0f) return from;
        t = Mathf.Min(t, Seen + 1f);
        float turn = U(k, 7) * 6.28f + t * 0.8f * (U(k, 8) < 0.5f ? 1f : -1f), wide = 3f + Mathf.Min(t, 9f) * 1.1f;
        var out_ = new Vector2(from.x, from.z) + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * wide;
        var start = new Vector2(Mathf.Cos(turn - t * 0.8f), Mathf.Sin(turn - t * 0.8f)) * 3f;
        var side = new Vector2(-toLand.y, toLand.x);
        var gone_ = home + toLand * (Flies * (t - 5f)) + side * ((U(k, 9) - 0.5f) * 26f + 2.5f * Mathf.Sin(t * 0.5f + k));
        var p = Vector2.Lerp(out_, gone_, S(4f, 13f, t));
        p = Vector2.Lerp(new Vector2(from.x, from.z), p, S(0f, 1.8f, t));
        float up = from.y - 1.1f * Mathf.Sin(Mathf.Clamp01(t / 2f) * Mathf.PI) + S(1.5f, 11f, t) * (9f + 9f * U(k, 10)) + 0.7f * Mathf.Sin(t * 0.9f + k * 2f) * S(2f, 5f, t);
        return new Vector3(p.x, Mathf.Max(up, Mathf.Max(ground.Height(p), 0f) + 4f * S(1f, 6f, t)), p.y);
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        float t = Since(k, now.clock, now, out bool homing);
        pose.wings = t > 0f ? 1f : 0f;
        pose.gone = t > Seen;
        pose.size = 1.15f + 0.25f * U(k, 11);
        if (t > 0f)
        {
            pose.facing = Toward(going) + (homing ? Mathf.PI * 0f : 0f);
            pose.go = 0.75f + 0.25f * Mathf.Sin((float)(now.clock * 0.7 % 6283.0) + k);
            pose.beat = (float)((now.clock * 15.0 + U(k, 12) * 60.0) % 6283.1853);
            return;
        }
        pose.facing = U(k, 13) * 6.28f;
        pose.own = Mathf.Max(0.8f * alert * Now_(k, 54, now.clock, 1.6f, 0.5f), Now_(k, 56, now.clock, 8f, 0.18f));
        pose.look = 0.9f * Mathf.Sin(pose.beat * 0.4f);
    }

    public override float Voice(int k, in AshoreNow now, float alert) => Mathf.Max(Hours(now.HourAt(now.clock), 17.6f, 19.6f, 0.4f), alert * 0.7f) * (1f - Quiet(k, now));
}

public sealed class LarkGround : AshoreHerd
{
    readonly Vector2[] nest;
    const float Sits = 17f, Climbs = 13f, Hangs = 16f, Falls = 8f;

    LarkGround(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.Lark, salt, count)
    {
        this.home = home;
        nest = new Vector2[count];
        near = 3f;
        far = 6f;
        flees = 1f;
        runs = 0.8f;
        comesBack = 0.08f;
        round = 45f;
        seenTo = 170f;
    }

    public static LarkGround Make(AshoreGround g, int salt, Vector2 about, float from, float to)
    {
        float Suits(Vector2 p) => g.Stands(p, 4f, 0.5f) && !g.Sand(p) ? 1f + 0.2f * Mathf.Min(g.Clear(p), 5.5f) - 0.006f * (p - about).magnitude : 0f;
        if (!g.Best(900 + salt, about, from, to, Suits, out var home)) return null;
        var h = new LarkGround(g, salt, 3, home);
        for (int k = 0; k < h.count; k++)
        {
            float a = k * 2.1f + h.U(k, 1), r = k * 17f;
            var p = home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            for (int t = 0; t < 10 && !(g.Stands(p, 1f, 0.7f) && !g.Sand(p)); t++) p = Vector2.Lerp(p, home, 0.2f);
            h.nest[k] = p;
        }
        return h;
    }

    float Song(int k, double clock, in AshoreNow now)
    {
        float every = Sits + Climbs + Hangs + Falls;
        double turned = clock / every + (k + U(k, 2)) / 3.0;
        float t = (float)(turned - System.Math.Floor(turned)) * every, hour = now.HourAt(clock);
        float day = Hours(hour, 4.8f, 18.6f, 0.15f) * (1f - S(0.2f, 0.4f, now.storm));
        float up = t < Sits ? 0f : t < Sits + Climbs ? S(0f, 1f, (t - Sits) / Climbs) : t < Sits + Climbs + Hangs ? 1f : 1f - S(0f, 1f, (t - Sits - Climbs - Hangs) / Falls);
        return up * day * (1f - AshoreHush.Over(now.hushes, home, 0.3f * k, clock));
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        float up = Song(k, clock, now), a = (float)(clock * 0.9 % (Mathf.PI * 2.0)) + k, wide = 3.5f * Mathf.Min(1f, up * 2.5f);
        float down = 1f - S(0f, 0.08f, up);
        var away = new Vector2(Mathf.Cos(k * 2.3f), Mathf.Sin(k * 2.3f));
        var p = nest[k] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * wide + (Roam(k, clock, 5f, 0.8f, 0.5f).off + away * (13f * gone)) * down;
        return On(p, up * (24f + 16f * U(k, 3)) + 2.4f * down * Mathf.Sin(Mathf.PI * Mathf.Clamp01(gone)));
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        var here = Flat(pose.at);
        float over = pose.at.y - ground.Height(here), air = S(0.05f, 0.35f, over);
        var r = Roam(k, now.clock, 5f, 0.8f, 0.5f);
        pose.wings = air;
        pose.up = air > 0.3f ? Vector3.up : ground.Up(here);
        pose.facing = Turned(r.facing, Toward(going), S(0.1f, 0.6f, speed));
        pose.go = air > 0.5f ? (going.y < -2f ? 0.15f : 1f) : speed > 0.08f ? 1f : 0f;
        pose.beat = air > 0.5f ? (float)((now.clock * 62.0 + k) % 6283.1853) : pose.beat;
        pose.stride = r.walked / AshoreShapes.StrideOf(kind, false);
        pose.bow = Mathf.Lerp(Now_(k, 58, now.clock, 2f, 0.4f), -1f, Mathf.Max(alert, Quiet(k, now)));
        pose.size = 1.8f;
    }

    public override float Voice(int k, in AshoreNow now, float alert) => S(0.03f, 0.12f, Song(k, now.clock, now)) * (1f - Quiet(k, now));
}

public sealed class FireflyGlade : AshoreHerd
{
    readonly Vector2[] spot;

    FireflyGlade(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.Firefly, salt, count)
    {
        this.home = home;
        spot = new Vector2[count];
        near = 1.2f;
        far = 3f;
        flees = 1f;
        runs = 0.8f;
        comesBack = 0.2f;
        round = 12f;
        seenTo = 170f;
    }

    public static FireflyGlade Make(AshoreGround g, int salt)
    {
        if (g.fresh.Count == 0) return null;
        var home = g.fresh[0];
        var h = new FireflyGlade(g, salt, 26 + (int)(Seeded.Unit(g.seed, salt, 921) * 14.99f), home);
        int cells = Mathf.Min(g.fresh.Count, 7);
        for (int k = 0; k < h.count; k++)
        {
            float a = h.U(k, 1) * 6.28f, r = 1f + 5.5f * Mathf.Sqrt(h.U(k, 2));
            h.spot[k] = g.fresh[k % cells] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
        return h;
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        float a = (float)(clock * (0.16 + 0.12 * U(k, 3)) % (Mathf.PI * 2.0)) + U(k, 4) * 6.28f, b = (float)(clock * (0.27 + 0.1 * U(k, 5)) % (Mathf.PI * 2.0)) + k;
        var p = spot[k] + new Vector2(Mathf.Cos(a) * 1.7f + 0.5f * Mathf.Cos(b), Mathf.Sin(a) * 1.3f + 0.5f * Mathf.Sin(b));
        return On(p, 0.45f + 1.3f * U(k, 6) + 0.3f * Mathf.Sin(b) + 0.9f * gone);
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        float hour = now.HourAt(now.clock), night = Hours(hour, 18.1f + 0.5f * U(k, 7), 2.5f + 1.5f * U(k, 8), 0.15f) * (1f - S(0.15f, 0.35f, now.storm));
        double turned = now.clock / 3.6 + 0.6 * U(k, 9);
        float part = (float)(turned - System.Math.Floor(turned)) * 3.6f, flash = S(0f, 0.18f, part) * (1f - S(0.7f, 1.7f, part));
        pose.own = night * flash * (1f - Quiet(k, now)) * (1f - 0.9f * Mathf.Clamp01(gone));
        pose.gone = pose.own < 0.03f;
        pose.size = 1f;
        pose.facing = Toward(going);
    }
}
