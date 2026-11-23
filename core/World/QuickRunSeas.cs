// Every boat in the sea (B284 to B288): the raft, the dugout, the village canoe with its outrigger and the ship let go heeled in still water, and lying in each sea for three minutes, beam-on or head to sea, the sails down and the crew bailing: how far and how long it rolls, the water it takes, and whether it lives.
using System.Collections.Generic;
using UnityEngine;

public static partial class QuickRun
{
    public static bool OldWater;

    public static readonly string[] SeaBoats = { "the raft", "the dugout", "the village canoe", "the ship" };

    public static readonly (string name, float wind)[] Seas = { ("a fresh sea", 2f), ("a strong sea", 3f), ("a gale's sea", 4f), ("a great storm's sea", 5.5f) };

    public const float LieSeconds = 180f, RollLetGo = 15f, RollBackWithin = 5f, RollWatched = 60f;

    public static CoreBoat SeaBoat(int boat, OpenSea sea, float yaw)
    {
        CoreBoat b = boat switch
        {
            0 => Raft(sea, Vector3.zero, yaw, out _),
            1 => SeatedCanoe(sea, Vector3.zero, yaw, false),
            2 => SeatedCanoe(sea, Vector3.zero, yaw, true),
            _ => ShipAfloat(BoatDesign.Ship, sea, yaw),
        };
        if (OldWater) AsOld(b);
        b.LayOnSea();
        return b;
    }

    public static void AsOld(CoreBoat b)
    {
        b.water.eddy = 0f;
        foreach (var l in b.lashed) l.water.eddy = 0f;
        b.body.angularDamping = 0.05f;
    }

    static float Heeled(CoreBody b) => Mathf.Atan2(b.Right.y, b.Up.y) * Mathf.Rad2Deg;

    public sealed class LetGo
    {
        public string boat, line;
        public float rest, period, backWithin = -1f, firstSwing;
        public readonly List<float> tops = new List<float>();
    }

    public static LetGo RollsInStillWater(int boat, float from = RollLetGo)
    {
        var b = SeaBoat(boat, new OpenSea(new SeaWaves()), 0f);
        b.wind = Vector3.zero;
        b.step.SetAll(0f);
        Run(b, 20f);
        var r = new LetGo { boat = SeaBoats[boat], rest = Heeled(b.body) };
        var held = b.body.rotation;
        b.body.rotation = Quaternion.Euler(0f, b.Yaw, r.rest + from);
        b.body.velocity = Vector3.zero;
        b.body.angularVelocity = Vector3.zero;
        var crossings = new List<float>();
        float t = 0f, before = from, slope = 0f, lastOut = 0f;
        for (int i = 0; i < Mathf.RoundToInt(RollWatched / Dt); i++)
        {
            b.Tick(Dt);
            t += Dt;
            float now = Heeled(b.body) - r.rest, s = now - before;
            if (slope != 0f && Mathf.Sign(s) != Mathf.Sign(slope) && Mathf.Abs(before) > 0.05f) r.tops.Add(before);
            if (Mathf.Sign(now) != Mathf.Sign(before) && before != 0f) crossings.Add(t);
            if (Mathf.Abs(now) > RollBackWithin) lastOut = t;
            slope = s;
            before = now;
        }
        r.period = crossings.Count >= 3 ? (crossings[crossings.Count - 1] - crossings[0]) / ((crossings.Count - 1) * 0.5f) : -1f;
        r.backWithin = lastOut;
        r.firstSwing = r.tops.Count > 0 ? r.tops[0] : 0f;
        string tops = string.Join(", ", r.tops.GetRange(0, Mathf.Min(6, r.tops.Count)).ConvertAll(x => x.ToString("+0.0;-0.0;0.0", Inv)));
        r.line = string.Format(Inv, "B284 {0} heeled {1:0} degrees in still water from its rest ({2:+0.0;-0.0;0.0}) and let go: back within {3:0} degrees after {4:0.0} s; rolls with a period of {5}; each swing's top {6}",
            r.boat, from, r.rest, RollBackWithin, r.backWithin, r.period > 0f ? r.period.ToString("0.0", Inv) + " s" : "none (it does not swing through)", tops.Length > 0 ? tops : "none");
        return r;
    }

    public sealed class Lie
    {
        public string boat, sea, way, line;
        public float rollMost, rollRms, water, filledAt = -1f, overAt = -1f, heading, shipped, broke, ported;
        public bool Lived => filledAt < 0f && overAt < 0f;
    }

    public static Lie Lies(int boat, int sea, float off, float seconds = LieSeconds, bool portsShut = false)
    {
        var (seaName, wind) = Seas[sea];
        var w = HeavyWeather(wind, 0f);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var b = SeaBoat(boat, SeaOf(w), Yaw(want));
        b.time = TourClock;
        b.wind = w.Wind;
        b.step.SetAll(0f);
        b.body.freezeYaw = true;
        if (portsShut)
        {
            b.design.portsShutThemselves = false;
            b.step.PortsShut = true;
        }
        var r = new Lie { boat = SeaBoats[boat], sea = seaName, way = off == 0f ? "head to sea" : off == 90f ? "beam-on" : string.Format(Inv, "{0:0} degrees off the sea", off) };
        double roll2 = 0;
        int n = 0, bailers = boat == 3 ? 2 : boat == 0 ? 0 : 1;
        for (int i = 0; i < Mathf.RoundToInt(seconds / Dt); i++)
        {
            b.bailing = b.step.Bilge.Fill > 0.01f ? bailers : 0;
            b.Tick(Dt);
            float t = (i + 1) * Dt, ro = Heeled(b.body);
            roll2 += ro * ro;
            n++;
            r.rollMost = Mathf.Max(r.rollMost, Mathf.Abs(ro));
            r.water = Mathf.Max(r.water, b.step.Bilge.Fill);
            r.shipped = Mathf.Max(r.shipped, b.step.Bilge.Water);
            r.broke += b.step.Bilge.Broke * Dt;
            if (r.filledAt < 0f && b.step.Bilge.Swamped) r.filledAt = t;
            if (r.overAt < 0f && b.body.Up.y < 0.17f) r.overAt = t;
        }
        r.rollRms = Mathf.Sqrt((float)(roll2 / n));
        r.ported = b.step.PortsWater;
        r.line = string.Format(Inv, "B284 {0} in {1} ({2:0.0} m significant), {3}, the sails down, {4}: roll {5:0.0} deg rms, {6:0.0} at most; at most {7:P0} water in it ({9:0.00} m3; {10:0.00} m3 poured in by breaking crests, {11:0.00} through the ports); {8}",
            r.boat, seaName, b.sea.waves.SignificantHeight, r.way, bailers == 0 ? "no one bailing" : bailers == 1 ? "one bailing" : bailers + " bailing", r.rollRms, r.rollMost, r.water,
            r.overAt >= 0f ? string.Format(Inv, "OVER at {0:0} s", r.overAt) : r.filledAt >= 0f ? string.Format(Inv, "FILLED at {0:0} s", r.filledAt) : "lived", r.shipped, r.broke, r.ported);
        return r;
    }
    public static string BreakingShare(int sea, int across = 60, float spacing = 3.7f)
    {
        var (seaName, wind) = Seas[sea];
        var o = SeaOf(HeavyWeather(wind, 0f));
        o.waves.Advance(TourClock);
        int breaking = 0, full = 0, n = 0;
        for (int i = 0; i < across; i++)
            for (int j = 0; j < across; j++)
            {
                float b = o.BreakingAt(new Vector3(i * spacing, 0f, j * spacing));
                if (b > 0f) breaking++;
                if (b >= 1f) full++;
                n++;
            }
        return string.Format(Inv, "B286 {0} ({1:0.0} m significant): breaking at {2:P1} of the sea's surface, fully at {3:P1}; its crests run at {4:0.0} m/s", seaName, o.waves.SignificantHeight, (float)breaking / n, (float)full / n, o.CrestVelocity.magnitude);
    }

    public static readonly float[] ReachOffs = { 40f, 45f, 50f, 60f, 75f, 90f, 135f, 180f };

    public sealed class Reach
    {
        public string boat, line;
        public float off, knots, leeway, toWindward, heel;
    }

    public static Reach SailsAt(int boat, float off, float wind = 2f)
    {
        var w = HeavyWeather(wind, 0f);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var b = SeaBoat(boat, SeaOf(w), Yaw(want));
        b.time = TourClock;
        b.wind = w.Wind;
        b.step.SetAll(1f);
        b.body.velocity = b.body.Forward * (boat == 3 ? 2f : 1f);
        float settle = boat == 3 ? 240f : 60f, measured = boat == 3 ? 180f : 120f;
        void Helm()
        {
            foreach (var sail in b.step.Sails) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            b.steer = Mathf.Clamp(error / 25f - b.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
        }
        Run(b, settle, Helm);
        var from = b.body.position;
        var heading = Vector3.zero;
        double heel = 0;
        int n = 0;
        Run(b, measured, () =>
        {
            Helm();
            heading += Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            heel += Mathf.Abs(Heeled(b.body));
            n++;
        });
        var moved = b.body.position - from;
        moved.y = 0f;
        heading.y = 0f;
        var r = new Reach { boat = SeaBoats[boat], off = off };
        r.knots = moved.magnitude / measured * 1.94384f;
        r.leeway = moved.magnitude > 0.5f ? Mathf.Abs(Vector3.SignedAngle(heading.normalized, moved.normalized, Vector3.up)) : 90f;
        r.toWindward = -moved.z / measured * 1.94384f;
        r.heel = (float)(heel / n);
        r.line = string.Format(Inv, "B285 {0} {1:0} degrees off a wind level {2:0.0}, every sail set, steered: {3:0.00} knots through the water, sliding {4:0.0} degrees off its heading, {5:+0.00;-0.00;0.00} knots made good to windward, heeled {6:0.0} on average",
            r.boat, off, wind, r.knots, r.leeway, r.toWindward, r.heel);
        return r;
    }
}
