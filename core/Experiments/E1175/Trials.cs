// One boat on the core's sea in a fresh wind with the play's gusts, steered to a heading off the wind (held, or swung slowly toward the wind), her sheet trimmed as the helm trims it or held where a hand puts it, and what her tell-tales read on her first sail each step beside her speed.
using System.Collections.Generic;
using UnityEngine;

public sealed class TrialRun
{
    public int boat;
    public float off, sheet = -1f, wind = 2f, gusts = 0.15f;
    public float settle = 60f, measured = 60f;
    public float luffFrom = -1f, luffTo, luffRate = 1f;
    public bool keepTrace;

    public float knots, toWindward, alpha, alphaLow, alphaHigh, streaming, windwardLifts, leeLifts, slack, luffing, changesPerMinute;
    public readonly List<Moment> trace = new();
}

public readonly struct Moment
{
    public readonly float t, off, alpha, speed, toWindward;
    public readonly TellTales.Reading reading;
    public readonly bool luffing;

    public Moment(float t, float off, float alpha, float speed, float toWindward, TellTales.Reading reading, bool luffing)
    {
        this.t = t;
        this.off = off;
        this.alpha = alpha;
        this.speed = speed;
        this.toWindward = toWindward;
        this.reading = reading;
        this.luffing = luffing;
    }
}

public static class Trials
{
    public const float Dt = CoreBody.PhysicsStep, HelmTrims = 40f;
    public static readonly string[] Boats = QuickRun.SeaBoats;

    static SeaWeather Fresh(float wind, float gusts)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = gusts;
        w.windToward = new Vector2(0f, 1f);
        w.swellToward = new Vector2(0f, 1f);
        return w;
    }

    static OpenSea SeaOf(SeaWeather w)
    {
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        return new OpenSea(waves) { strength = w.windStrength };
    }

    static Vector3 Want(float off) => Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);

    public static float OffTheWind(Vector3 forward) => Mathf.Abs(Vector3.SignedAngle(new Vector3(0f, 0f, -1f), forward, Vector3.up));

    public static TrialRun Run(TrialRun r)
    {
        var w = Fresh(r.wind, r.gusts);
        float start = r.luffFrom >= 0f ? r.luffFrom : r.off;
        var first = Want(start);
        var b = QuickRun.SeaBoat(r.boat, SeaOf(w), Mathf.Atan2(first.x, first.z) * Mathf.Rad2Deg);
        b.time = QuickRun.TourClock;
        QuickRun.Gusty(b, w);
        b.step.SetAll(1f);
        b.body.velocity = b.body.Forward * (r.boat == 3 ? 2f : 1f);
        var sails = b.step.Sails;
        var shown = sails[0];
        float t = 0f;
        var previous = TellTales.Reading.Slack;
        int changes = 0, n = 0, streaming = 0, windward = 0, lee = 0, slack = 0, luffing = 0;
        double alpha = 0;
        var alphas = new List<float>();
        void Step(bool measuring)
        {
            float off = r.luffFrom >= 0f && measuring ? Mathf.Max(r.luffTo, r.luffFrom - r.luffRate * t) : start;
            var want = Want(off);
            var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            b.steer = Mathf.Clamp(error / 25f - b.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            foreach (var s in sails) s.sheet = r.sheet >= 0f ? r.sheet : Mathf.MoveTowards(s.sheet, s.BestSheet(), HelmTrims * Dt);
            if (!measuring) return;
            var reading = TellTales.Read(shown);
            if (n > 0 && reading != previous) changes++;
            previous = reading;
            n++;
            alpha += shown.AngleOfAttack;
            alphas.Add(shown.AngleOfAttack);
            if (shown.Luffing) luffing++;
            switch (reading)
            {
                case TellTales.Reading.Streaming: streaming++; break;
                case TellTales.Reading.WindwardLifts: windward++; break;
                case TellTales.Reading.LeeLifts: lee++; break;
                default: slack++; break;
            }
            if (r.keepTrace && n % 8 == 0)
            {
                var v = b.body.velocity;
                v.y = 0f;
                r.trace.Add(new Moment(t, OffTheWind(fwd), shown.AngleOfAttack, Vector3.Dot(v, fwd) * 1.94384f, -v.z * 1.94384f, reading, shown.Luffing));
            }
        }
        for (int i = 0; i < Mathf.RoundToInt(r.settle / Dt); i++)
        {
            Step(false);
            b.Tick(Dt);
        }
        var from = b.body.position;
        int steps = Mathf.RoundToInt(r.measured / Dt);
        for (int i = 0; i < steps; i++)
        {
            Step(true);
            b.Tick(Dt);
            t += Dt;
        }
        var moved = b.body.position - from;
        moved.y = 0f;
        r.knots = moved.magnitude / r.measured * 1.94384f;
        r.toWindward = -moved.z / r.measured * 1.94384f;
        r.alpha = (float)(alpha / n);
        alphas.Sort();
        r.alphaLow = alphas[alphas.Count / 10];
        r.alphaHigh = alphas[alphas.Count * 9 / 10];
        r.streaming = streaming / (float)n;
        r.windwardLifts = windward / (float)n;
        r.leeLifts = lee / (float)n;
        r.slack = slack / (float)n;
        r.luffing = luffing / (float)n;
        r.changesPerMinute = changes / (r.measured / 60f);
        return r;
    }
}
