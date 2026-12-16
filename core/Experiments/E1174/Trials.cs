// One boat held at a heading off a fresh wind with the trial sail in place of the game's, its sheet held or trimmed, and what she made.
using UnityEngine;

public enum Trim { Held, BestSheet, AtAngle }

public sealed class TrialRun
{
    public int boat;
    public float off, sheet, drives = Sail.Drives, trimAngle = 20f;
    public SailPush push;
    public Trim trim;
    public float wind = 2f;
    public float settle = 60f, measured = 60f;
    public bool gameSail;

    public float knots, heel, heelMost, leeway, toWindward, alpha, lift, drag, boom;
    public bool over;
}

public static class Trials
{
    public const float Dt = CoreBody.PhysicsStep;
    public static readonly string[] Boats = QuickRun.SeaBoats;

    public static SeaWeather Fresh(float wind)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        w.swellToward = new Vector2(0f, 1f);
        if (wind <= 0f) w.swellHeight = 0f;
        return w;
    }

    static OpenSea SeaOf(SeaWeather w)
    {
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        return new OpenSea(waves) { strength = w.windStrength };
    }

    public static float Heeled(CoreBody b) => Mathf.Atan2(b.Right.y, b.Up.y) * Mathf.Rad2Deg;

    public static TrialRun Run(TrialRun r)
    {
        var w = Fresh(r.wind);
        var want = Quaternion.Euler(0f, r.off, 0f) * new Vector3(0f, 0f, -1f);
        float yaw = Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg;
        var b = QuickRun.SeaBoat(r.boat, SeaOf(w), yaw);
        b.time = QuickRun.TourClock;
        QuickRun.Gusty(b, w);
        b.step.SetAll(1f);
        b.body.velocity = b.body.Forward * (r.boat == 3 ? 2f : 1f);
        var sails = b.step.Sails;
        var trials = new SailTrial[sails.Length];
        for (int i = 0; i < sails.Length; i++)
        {
            trials[i] = new SailTrial(sails[i], r.push) { drives = r.drives };
            if (!r.gameSail) sails[i].area = 1e-6f;
        }
        float t = 0f;
        bool measuring = false;
        double heel = 0, alpha = 0, lift = 0, drag = 0, boom = 0;
        int n = 0;
        var heading = Vector3.zero;
        void Step()
        {
            var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            b.steer = Mathf.Clamp(error / 25f - b.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            var windHere = b.windAt != null ? b.windAt(b.body.position) : b.wind;
            for (int i = 0; i < sails.Length; i++)
            {
                var s = trials[i];
                if (r.gameSail)
                {
                    if (r.trim != Trim.Held) sails[i].sheet = Mathf.MoveTowards(sails[i].sheet, sails[i].BestSheet(), 40f * Dt);
                    else sails[i].sheet = r.sheet;
                    continue;
                }
                s.set = sails[i].set;
                s.spilled = sails[i].Spilled;
                if (r.trim == Trim.Held) s.sheet = r.sheet;
                else
                {
                    float best = s.BestSheet();
                    if (r.trim == Trim.AtAngle) best = Mathf.Clamp(best + 20f - r.trimAngle, s.MinBoom, s.MaxBoom);
                    s.sheet = Mathf.MoveTowards(s.sheet, best, 40f * Dt);
                }
                s.Apply(b.step.body, windHere, Dt);
            }
            float h = Heeled(b.body);
            if (b.body.Up.y < 0.17f) r.over = true;
            if (!measuring) return;
            r.heelMost = Mathf.Max(r.heelMost, Mathf.Abs(h));
            heading += fwd;
            heel += Mathf.Abs(h);
            var s0 = r.gameSail ? null : trials[0];
            alpha += r.gameSail ? sails[0].AngleOfAttack : s0.AngleOfAttack;
            boom += Mathf.Abs(r.gameSail ? sails[0].Boom : s0.Boom);
            lift += s0 != null ? s0.Lift : 0f;
            drag += s0 != null ? s0.Drag : 0f;
            n++;
        }
        int steps = Mathf.RoundToInt(r.settle / Dt);
        for (int i = 0; i < steps; i++)
        {
            Step();
            b.Tick(Dt);
        }
        measuring = true;
        var from = b.body.position;
        steps = Mathf.RoundToInt(r.measured / Dt);
        for (int i = 0; i < steps; i++)
        {
            Step();
            b.Tick(Dt);
            t += Dt;
        }
        var moved = b.body.position - from;
        moved.y = 0f;
        heading.y = 0f;
        r.knots = moved.magnitude / r.measured * 1.94384f;
        r.leeway = moved.magnitude > 0.5f ? Mathf.Abs(Vector3.SignedAngle(heading.normalized, moved.normalized, Vector3.up)) : 90f;
        r.toWindward = -moved.z / r.measured * 1.94384f;
        r.heel = (float)(heel / n);
        r.alpha = (float)(alpha / n);
        r.lift = (float)(lift / n);
        r.drag = (float)(drag / n);
        r.boom = (float)(boom / n);
        return r;
    }
}
