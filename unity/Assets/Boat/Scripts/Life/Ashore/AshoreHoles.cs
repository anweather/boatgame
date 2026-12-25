using UnityEngine;

// The animals with a hole of their own to run to (#246): the crab over the sand, the rabbit round its warren, the frog to its water. Each comes out along one line from its hole to its patch, and goes back along it: for the hour, for the weather coming, and for you.
public sealed class CrabBeach : AshoreHerd
{
    readonly Vector2[] hole, patch;
    readonly float[] frown;
    const float Aside = 0.55f;

    public Vector2 HoleOf(int k) => hole[k];

    CrabBeach(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.Crab, salt, count)
    {
        this.home = home;
        hole = new Vector2[count];
        patch = new Vector2[count];
        frown = new float[count];
        near = 2.2f;
        far = 6.5f;
        flees = 1f;
        runs = 0.75f;
        comesBack = 0.045f;
        round = 14f;
        seenTo = 55f;
    }

    public static CrabBeach Make(AshoreGround g, int salt, Vector2 about, float from, float to)
    {
        float Suits(Vector2 p) => g.Sand(p) && g.Stands(p, 0.6f, 0.32f) && g.Height(p) < 2.6f ? 1f + 0.6f * PlantFields.Band(0.6f, 0.9f, 1.5f, 2.6f, g.Height(p)) - 0.012f * (p - about).magnitude : 0f;
        if (!g.Best(700 + salt, about, from, to, Suits, out var home)) return null;
        var h = new CrabBeach(g, salt, 6 + (int)(Seeded.Unit(g.seed, salt, 701) * 4.99f), home);
        for (int k = 0; k < h.count; k++)
        {
            for (int t = 0; t < 30; t++)
            {
                float a = h.U(k, t, 1) * Mathf.PI * 2f, r = Mathf.Sqrt(h.U(k, t, 2)) * (6f + t * 0.3f);
                var p = home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                h.hole[k] = p;
                bool apart = true;
                for (int j = 0; j < k; j++) apart &= (h.hole[j] - p).sqrMagnitude > 1.7f;
                if (apart && g.Height(p) > 0.5f && g.Slope(p) < 0.4f && g.Clear(p) > 0.3f) break;
            }
            var down = g.Seaward(h.hole[k]);
            float turn = (h.U(k, 3) - 0.5f) * 1.6f, away = 1.7f + 1.9f * h.U(k, 4);
            h.patch[k] = h.hole[k] + new Vector2(down.x * Mathf.Cos(turn) - down.y * Mathf.Sin(turn), down.x * Mathf.Sin(turn) + down.y * Mathf.Cos(turn)) * away;
            h.frown[k] = Mathf.Atan2(h.patch[k].x - h.hole[k].x, h.patch[k].y - h.hole[k].y) + Mathf.PI * 0.5f;
        }
        return h;
    }

    public static float Under(float coming, float storm, float nerve) => S(0.12f + 0.25f * nerve, 0.32f + 0.25f * nerve, Mathf.Max(coming, storm));

    float Out(int k, double clock, in AshoreNow now)
    {
        float hour = now.HourAt(clock), busy = Mathf.Max(Hours(hour, 16.2f + U(k, 5), 9.4f + U(k, 6), 0.25f), U(k, 7) < 0.55f ? 1f : 0f);
        double turned = clock / 47.0 + U(k, 8) * 9.0;
        float part = (float)(turned - System.Math.Floor(turned));
        float visit = 1f - PlantFields.Band(0.9f, 0.94f, 0.955f, 1f, part);
        return busy * visit * (1f - Under(now.coming, now.storm, U(k, 9)));
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        var r = Roam(k, clock, 5.5f + 3f * U(k, 10), Aside, 0.5f);
        float out_ = Mathf.Min(Out(k, clock, now), 1f - gone);
        return On(hole[k] + (patch[k] + r.off - hole[k]) * out_);
    }

    protected override bool Cut(int k, Vector2 at, Vector2 who)
    {
        var way = hole[k] - at;
        float left = way.magnitude;
        if (left < 0.5f) return false;
        float along = Vector2.Dot(who - at, way / left);
        return along > 0.25f && along < left + 1.2f && Mathf.Abs((who - at).x * way.y - (who - at).y * way.x) / left < 0.95f;
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        var here = Flat(pose.at);
        float from = (here - hole[k]).magnitude;
        pose.up = ground.Up(here);
        pose.gone = from < 0.07f;
        pose.at.y -= 0.06f * (1f - S(0.05f, 0.3f, from));
        pose.go = Mathf.Clamp01(speed / 0.35f);
        pose.stride = (from + Vector2.Dot(here, new Vector2(0.7f, 0.7f))) / AshoreShapes.StrideOf(kind, false);
        pose.facing = frown[k] + (gone > 0.02f ? 0f : (U(k, 11) - 0.5f) * 0.9f);
        pose.own = Mathf.Max(back[k] * alert, 0f);
        pose.size = 1.5f + 0.7f * U(k, 12);
    }

    public override float Voice(int k, in AshoreNow now, float alert) => 0f;
}

public sealed class RabbitWarren : AshoreHerd
{
    readonly Vector2[] hole, patch;
    const float Graze = 1.9f;

    public Vector2 HoleOf(int k) => hole[k];

    RabbitWarren(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.Rabbit, salt, count)
    {
        this.home = home;
        hole = new Vector2[count];
        patch = new Vector2[count];
        near = 11f;
        far = 20f;
        flees = 1f;
        runs = 0.62f;
        comesBack = 0.05f;
        round = 18f;
        warnsAll = true;
        seenTo = 130f;
    }

    public static RabbitWarren Make(AshoreGround g, int salt, Vector2 about, float from, float to)
    {
        float Suits(Vector2 p) => g.Stands(p, 1.2f, 0.5f) && !g.Sand(p) && g.planted.FromAWay(p) > 1.5f ? 1f + S(0.05f, 0.2f, g.Slope(p)) - 0.006f * (p - about).magnitude + 0.15f * Mathf.Min(g.Clear(p), 5f) : 0f;
        if (!g.Best(720 + salt, about, from, to, Suits, out var home)) return null;
        var h = new RabbitWarren(g, salt, 6 + (int)(Seeded.Unit(g.seed, salt, 721) * 4.99f), home);
        int holes = 4;
        for (int k = 0; k < h.count; k++)
        {
            float a = (k % holes + 0.4f * h.U(k % holes, 1)) * Mathf.PI * 2f / holes;
            h.hole[k] = h.Good(home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (1.6f + 1.4f * h.U(k % holes, 2)), home);
            float b = a + (h.U(k, 3) - 0.5f) * 1.7f, r = 5f + 6.5f * h.U(k, 4);
            h.patch[k] = h.Good(home + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * r, h.hole[k]);
        }
        return h;
    }

    Vector2 Good(Vector2 p, Vector2 toward)
    {
        for (int t = 0; t < 8 && !(ground.Stands(p, 0.4f, 0.7f) && !ground.Sand(p)); t++) p = Vector2.Lerp(p, toward, 0.25f);
        return p;
    }

    float Out(int k, double clock, in AshoreNow now)
    {
        float hour = now.HourAt(clock), fond = U(k, 5);
        float busy = Mathf.Max(Hours(hour, 4.8f + fond, 9.5f + 2f * fond, 0.2f), Hours(hour, 15.5f + 1.5f * fond, 21f + fond, 0.2f));
        if (U(k, 6) < 0.5f) busy = Mathf.Max(busy, Hours(hour, 6f, 20f, 0.2f));
        return busy * (1f - S(0.3f, 0.5f, now.storm));
    }

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        var r = Roam(k, clock, 6f + 5f * U(k, 7), Graze, 1.1f);
        float out_ = Mathf.Min(Out(k, clock, now), 1f - gone);
        var to = patch[k] + r.off - hole[k];
        var p = hole[k] + to * out_;
        float dodge = gone > 0.01f ? 0.75f * Mathf.Sin(out_ * to.magnitude * 1.15f + k) * S(0f, 0.12f, gone) * S(0.02f, 0.25f, out_) : 0f;
        return On(p + new Vector2(-to.y, to.x).normalized * dodge);
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        var here = Flat(pose.at);
        float from = (here - hole[k]).magnitude, quiet = Quiet(k, now);
        var r = Roam(k, now.clock, 6f + 5f * U(k, 7), Graze, 1.1f);
        bool young = k > 0 && U(k, 8) < 0.25f;
        pose.size = young ? 1.1f : 1.45f + 0.2f * U(k, 9);
        pose.up = ground.Up(here);
        pose.gone = from < 0.16f;
        pose.at.y -= 0.16f * (1f - S(0.12f, 0.6f, from));
        pose.facing = speed > 0.05f ? Turned(r.facing, Toward(going), S(0.05f, 0.5f, speed)) : r.facing;
        pose.go = speed > 0.12f ? Mathf.Clamp01(speed / 0.7f) + S(2f, 4.5f, speed) : 0f;
        float metres = (gone > 0.02f ? from : r.walked + from * 0f) / AshoreShapes.StrideOf(kind, gone > 0.02f);
        pose.stride = metres;
        float post = (long)System.Math.Floor(now.clock / 9.0) % count == k ? 1f : 0f;
        float up = Mathf.Max(Mathf.Max(alert * (U(k, 10) < 0.6f ? 1f : 0.4f), Now_(k, 20, now.clock, 5f, 0.18f)), post * 0.9f);
        pose.bow = Mathf.Lerp(0.95f, -1f, up) * (1f - quiet);
        pose.rest = Mathf.Max(quiet, alert > 0.6f && U(k, 11) > 0.75f && gone < 0.02f ? 0.8f : 0f);
        pose.look = (1f - Mathf.Clamp01(pose.go)) * 0.7f * Mathf.Sin(pose.beat * 0.7f) * up;
    }
}

public sealed class FrogBank : AshoreHerd
{
    readonly Vector2[] bank, water;

    FrogBank(AshoreGround g, int salt, int count, Vector2 home) : base(g, AshoreKind.Frog, salt, count)
    {
        this.home = home;
        bank = new Vector2[count];
        water = new Vector2[count];
        near = 1.7f;
        far = 4.5f;
        flees = 1f;
        runs = 1.1f;
        comesBack = 0.05f;
        round = 9f;
        seenTo = 26f;
    }

    public static FrogBank Make(AshoreGround g, int salt)
    {
        if (g.fresh.Count == 0) return null;
        var home = g.fresh[0];
        var h = new FrogBank(g, salt, 6 + (int)(Seeded.Unit(g.seed, salt, 741) * 3.99f), home);
        for (int k = 0; k < h.count; k++)
        {
            float a = (k + h.U(k, 1)) * 2.39996f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float d = 0f;
            while (d < 14f && g.Water(home + way * d)) d += 0.25f;
            h.bank[k] = home + way * (d + 0.25f + 0.4f * h.U(k, 2));
            h.water[k] = home + way * Mathf.Max(0f, d - 0.5f - 0.5f * h.U(k, 3));
        }
        return h;
    }

    float Ashore(int k, double clock, in AshoreNow now) => Mathf.Max(U(k, 4) < 0.45f ? 1f : 0f, Hours(now.HourAt(clock), 17.1f + 0.6f * U(k, 5), 5.6f + U(k, 6), 0.05f));

    public override Vector3 Place(int k, double clock, in AshoreNow now, float gone)
    {
        float x = Mathf.Max(gone, 1f - Ashore(k, clock, now));
        return On(Vector2.Lerp(bank[k], water[k], x), 0f);
    }

    public override float Voice(int k, in AshoreNow now, float alert)
    {
        float hour = now.HourAt(now.clock), sings = Mathf.Max(Hours(hour, 17.7f + 0.5f * U(k, 7), 4.6f + 0.6f * U(k, 8), 0.3f), S(0.2f, 0.5f, now.storm) * 0.7f);
        return sings * (1f - S(0.1f, 0.35f, Alert(k, now.clock))) * (1f - Quiet(k, now)) * (1f - S(0.05f, 0.2f, Gone(k, now.clock)));
    }

    double Turned(int k, double clock) => (clock + U(k, 11) * 5.0) / (0.72 + 0.3 * U(k, 10));

    float Bout(int k, double clock) => Now_(k, 24, clock, 7f, 0.72f);

    public float Small(int k) => 1f - U(k, 12);

    public bool Calls(int k, double from, in AshoreNow now, out long nth)
    {
        nth = (long)System.Math.Floor(Turned(k, now.clock));
        return nth > (long)System.Math.Floor(Turned(k, from)) && Bout(k, now.clock) > 0.5f;
    }

    protected override void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float speed)
    {
        float x = Mathf.Max(gone, 1f - Ashore(k, now.clock, now)), length = (water[k] - bank[k]).magnitude;
        pose.up = ground.Up(Flat(pose.at));
        pose.gone = x > 0.93f;
        var out_ = bank[k] - water[k];
        float faces = Mathf.Atan2(out_.x, out_.y) + (U(k, 9) - 0.5f) * 2.4f;
        pose.facing = Turned(faces, Mathf.Atan2(-out_.x, -out_.y), S(0f, 0.12f, gone));
        pose.go = speed > 0.1f ? 1f : 0f;
        pose.stride = x * Mathf.Max(1f, Mathf.Round(length / 0.6f));
        double turned = Turned(k, now.clock);
        float part = (float)(turned - System.Math.Floor(turned)), bout = Bout(k, now.clock);
        pose.own = Voice(k, now, alert) * bout * Mathf.Sin(Mathf.PI * Mathf.Clamp01(part * 1.6f));
        pose.size = 1.9f + 0.6f * U(k, 12);
    }
}
