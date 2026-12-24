using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The core's raft and her crew on the sea behind an island (#1183): her sail set or down, up to two at the oars, her stone on a bed, held to a course or left, in a weather that may change as it goes, with the wind shadow of the hills round her or without; what she met on the way as numbers.
public sealed class RaftTrial
{
    public const float Dt = CoreBody.PhysicsStep, AnchorDepth = 8f, BlowEvery = 0.1f;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort { get; set; }
        public float OarStarboard { get; set; }
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High { get; set; } = BoatWeight.CrewHigh;
    }

    public sealed class Run
    {
        public float seconds, metres, heelMost, tiltRms, windMean, windMost, windLeast = float.MaxValue, brokeAt = -1f, dragged, pullMost, washed;
        public bool arrived;
        public Vector2 ended;
        public readonly List<(float t, Vector2 at, float wind, float turn, float speed, float share, float heel)> log = new();
    }

    public Func<float, SeaWeather> weather;
    public WindShadow shadow;
    public Vector2 from;
    public Vector2? to;
    public float sail = 1f, seconds = 600f, arrives = 10f, dropsAt = float.PositiveInfinity, logEvery = 10f, settle = 20f, oarsFrom = float.PositiveInfinity;
    public int rowers;
    public bool anchored;
    public int seed = QuickRun.Seed, start;

    public Run Go()
    {
        var w = weather(0f);
        var waves = new SeaWaves();
        waves.Build(seed, w);
        waves.windShadow = shadow;
        var sea = new OpenSea(waves) { strength = w.windStrength };
        var d = BoatDesign.Raft;
        var heading = to is { } mark ? (mark - from).normalized : w.windToward.normalized;
        var boat = new CoreBoat(d, sea, new Vector3(from.x, 0f, from.y), Mathf.Atan2(heading.x, heading.y) * Mathf.Rad2Deg);
        float aft = -d.length * 0.5f + Mathf.Min(1.2f, d.length * 0.2f);
        var rowing = new List<Hand>();
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, aft), HasTiller = true });
        for (int i = 0; i < rowers; i++)
        {
            var hand = new Hand { Place = new Vector3(0f, 0f, aft + 0.8f * (i + 1)), High = Rest.SitHigh };
            rowing.Add(hand);
            boat.crew.Add(hand);
        }
        boat.time = QuickRun.TourClock + start * 211.0;
        var gusts = new WindGusts();
        double blown = double.NaN;
        void Blow()
        {
            if (shadow == null || Math.Abs(boat.time - blown) < BlowEvery) return;
            blown = boat.time;
            shadow.Blow(w.windToward, w.windStrength, 1f, boat.time);
        }
        Vector3 Wind(Vector3 p)
        {
            gusts.Set(seed, boat.time);
            float open = gusts.At(p, w.gusts);
            return shadow != null ? shadow.Wind(w.Wind, open, new Vector2(p.x, p.z)) : w.Wind * open;
        }
        boat.windAt = Wind;
        Blow();
        waves.Advance(boat.time);
        boat.LayOnSea();
        boat.step.SetAll(sail);
        var anchor = new Anchor { cleat = new Vector3(0f, 0f, d.length * 0.5f) };
        var r = new Run();
        float built = w.windStrength, logged = 0f;
        double tilts = 0.0, winds = 0.0;
        long n = 0;
        var track = Vector3.zero;
        for (float t = 0f; t < seconds; t += Dt)
        {
            w = weather(t);
            if (Mathf.Abs(w.windStrength - built) > 0.1f)
            {
                waves.Build(seed, w);
                built = w.windStrength;
                sea.strength = built;
            }
            Blow();
            var p = boat.body.position;
            var here = new Vector2(p.x, p.z);
            var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized;
            if (to is { } goal)
            {
                var want = new Vector3(goal.x - p.x, 0f, goal.y - p.z);
                var going = boat.body.velocity;
                going.y = 0f;
                track = Vector3.Lerp(track, going, 1f - Mathf.Exp(-Dt / 3f));
                var along = track.magnitude > 0.4f && Vector3.Angle(track, fwd) < 70f ? track : fwd;
                float error = Vector3.SignedAngle(along, want, Vector3.up), yawRate = boat.body.angularVelocity.y * Mathf.Rad2Deg;
                boat.steer = Mathf.Clamp(error / 40f - yawRate / 60f, -1f, 1f);
                float c = Mathf.Clamp(error / 25f - yawRate / 40f, -1f, 1f);
                bool pulls = t >= oarsFrom || float.IsPositiveInfinity(oarsFrom);
                foreach (var hand in rowing) (hand.OarPort, hand.OarStarboard) = pulls ? (Mathf.Clamp(1f + c, -1f, 1f), Mathf.Clamp(1f - c, -1f, 1f)) : (0f, 0f);
                if (want.magnitude <= arrives)
                {
                    r.arrived = true;
                    r.seconds = t;
                    break;
                }
            }
            foreach (var s in boat.step.Sails)
            {
                s.sheet = Mathf.MoveTowards(s.sheet, s.BestSheet(), 40f * Dt);
                if (t >= dropsAt) s.set = Mathf.MoveTowards(s.set, 0f, WheelOrders.HaulRate * Dt);
            }
            if (anchored)
            {
                bool was = anchor.OnBed;
                var stone = anchor.Stone;
                anchor.Step(boat.body, anchor.Out < 3.5f * AnchorDepth ? 1f : 0f, _ => -AnchorDepth, Dt);
                if (was && anchor.OnBed) r.dragged += (new Vector2(anchor.Stone.x, anchor.Stone.z) - new Vector2(stone.x, stone.z)).magnitude;
                r.pullMost = Mathf.Max(r.pullMost, anchor.Pull);
            }
            boat.Tick(Dt);
            r.seconds = t + Dt;
            float heel = boat.Heel;
            if (boat.step.MastBroken && r.brokeAt < 0f) r.brokeAt = t;
            if (t >= settle)
            {
                r.heelMost = Mathf.Max(r.heelMost, heel);
                tilts += heel * heel;
                float wind = Wind(boat.body.position).magnitude;
                winds += wind;
                r.windMost = Mathf.Max(r.windMost, wind);
                r.windLeast = Mathf.Min(r.windLeast, wind);
                if (boat.water.Submerged > 0.9f) r.washed += Dt;
                n++;
            }
            if (t < logged) continue;
            logged += logEvery;
            var felt = Wind(boat.body.position);
            var flat = new Vector2(boat.body.velocity.x, boat.body.velocity.z);
            var (share, turn, _) = shadow != null ? shadow.At(here) : (1f, 0f, 0f);
            r.log.Add((t, here, felt.magnitude, turn, flat.magnitude, share, heel));
        }
        r.ended = new Vector2(boat.body.position.x, boat.body.position.z);
        r.metres = (r.ended - from).magnitude;
        if (n > 0)
        {
            r.tiltRms = (float)Math.Sqrt(tilts / n);
            r.windMean = (float)(winds / n);
        }
        return r;
    }

    public static SeaWeather Blowing(float level, Vector2 toward, float gusts = 0.15f, float swell = 0.6f)
    {
        var w = SeaWeather.OfWind(level);
        w.windToward = toward;
        w.gusts = gusts;
        w.swellHeight = swell;
        w.swellToward = toward;
        return w;
    }
}
