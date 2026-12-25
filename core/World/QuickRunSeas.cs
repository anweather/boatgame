// Every boat in the sea (B284 to B288): the raft, the dugout, the village canoe with its outrigger and the ship let go heeled in still water, and lying in each sea for three minutes, beam-on or head to sea, the sails down and the crew bailing, a great storm with its gusts (B338): how far and how long it rolls, the water it takes, and whether it lives.
using System.Collections.Generic;
using UnityEngine;

public static partial class QuickRun
{
    public static bool OldWater;

    public static readonly string[] SeaBoats = { "the raft", "the dugout", "the village canoe", "the ship" };

    public static readonly (string name, float wind)[] Seas = { ("a fresh sea", 2f), ("a strong sea", 3f), ("a gale's sea", 4f), ("a great storm's sea", 5.5f) };

    public const float LieSeconds = 180f, ShipLieSeconds = 720f, RollLetGo = 15f, RollBackWithin = 5f, RollWatched = 60f;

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

    public static Lie Lies(int boat, int sea, float off, float seconds = LieSeconds, bool portsShut = false, int bailers = -1)
    {
        var (seaName, wind) = Seas[sea];
        var w = LyingWeather(sea);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var b = SeaBoat(boat, SeaOf(w), Yaw(want));
        b.time = TourClock;
        Gusty(b, w);
        b.step.SetAll(0f);
        b.body.freezeYaw = true;
        b.body.holdHeading = seconds > LieSeconds;
        if (portsShut)
        {
            b.design.portsShutThemselves = false;
            b.step.PortsShut = true;
        }
        var r = new Lie { boat = SeaBoats[boat], sea = seaName, way = off == 0f ? "head to sea" : off == 90f ? "beam-on" : string.Format(Inv, "{0:0} degrees off the sea", off) };
        double roll2 = 0;
        int n = 0;
        if (bailers < 0) bailers = Bailers(boat);
        for (int i = 0; i < Mathf.RoundToInt(seconds / Dt); i++)
        {
            Hands(b, b.step.Bilge.Fill > 0.01f ? bailers : 0);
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
            r.boat, seaName, b.sea.waves.SignificantHeight, r.way, Bailing(b, bailers), r.rollRms, r.rollMost, r.water,
            r.overAt >= 0f ? string.Format(Inv, "OVER at {0:0} s", r.overAt) : r.filledAt >= 0f ? string.Format(Inv, "FILLED at {0:0} s", r.filledAt) : "lived", r.shipped, r.broke, r.ported);
        return r;
    }
    public static float LieFor(int boat) => boat == 3 ? ShipLieSeconds : LieSeconds;

    public static readonly (string name, float off, bool cone, int bailers)[] StormWays =
    {
        ("left beam-on, nobody pumping", 90f, false, 0),
        ("beam-on and pumped", 90f, false, -1),
        ("turned head to sea, nobody pumping", 0f, false, 0),
        ("on her sea anchor, nobody pumping", 0f, true, 0),
    };

    public static (bool lived, float lostAt, string line) ShipLeftInAStorm(int way)
    {
        var (name, off, cone, bailers) = StormWays[way];
        int storm = Seas.Length - 1;
        if (cone)
        {
            var s = Streams(3, storm, true, true, ShipLieSeconds, bailers);
            float at = s.overAt >= 0f ? s.overAt : s.filledAt;
            return (s.Lived, at, "B307 " + name + ": " + s.line);
        }
        var l = Lies(3, storm, off, ShipLieSeconds, true, bailers);
        return (l.Lived, l.overAt >= 0f ? l.overAt : l.filledAt, "B307 " + name + ": " + l.line);
    }

    public static int Bailers(int boat) => boat == 3 ? 2 : boat == 0 ? 0 : 1;

    public static void Hands(CoreBoat b, int hands)
    {
        bool pump = b.design.pumpStroke > 0f;
        b.pumping = pump ? hands : 0;
        b.bailing = pump ? 0 : hands;
    }

    public static string Bailing(CoreBoat b, int hands) => b.design.pumpStroke > 0f
        ? hands == 0 ? "no one pumping" : hands == 1 ? "one at the pump" : hands + " at the pumps"
        : hands == 0 ? "no one bailing" : hands == 1 ? "one bailing" : hands + " bailing";

    public const float StreamSettle = 60f;

    public sealed class Streamed
    {
        public string boat, line;
        public float offTheSea, mostOffTheSea, drift, shipped, rollMost, pull, water, filledAt = -1f, overAt = -1f;
        public bool cone, stoneHeld;
        public bool Lived;
    }

    public const float EndWatched = 240f;

    public static Vector3 PostOf(BoatDesign d)
    {
        float floor = d.awash ? 0.05f : d.deckBelow > 0f ? -d.deckBelow : -d.depth * 0.6f;
        return new Vector3(0f, floor + 0.3f, d.AnchorPostForward);
    }

    public sealed class StreamedByHand
    {
        public string boat, line;
        public float off, snatch, snatchAt, snatchSettled, rollMost, rollSettled, offTheSea, offAtTheEnd, mostOffTheSea, drift, shipped, water, filledAt = -1f, overAt = -1f, outAt = -1f;
        public readonly List<string> marks = new List<string>();
        public bool Lived => filledAt < 0f && overAt < 0f;
    }

    public static StreamedByHand StreamsByHand(int boat, int sea, float off, float seconds, int bailers = 0, float markEvery = 5f, float markUntil = 90f, float streamAt = 0f)
    {
        var (seaName, wind) = Seas[sea];
        var w = LyingWeather(sea);
        var headToSea = new Vector3(0f, 0f, -1f);
        var b = SeaBoat(boat, SeaOf(w), Yaw(Quaternion.Euler(0f, off, 0f) * headToSea));
        b.time = TourClock;
        Gusty(b, w);
        b.step.SetAll(0f);
        b.design.portsShutThemselves = false;
        b.step.PortsShut = true;
        var post = PostOf(b.design);
        b.step.Anchor.cleat = post;
        b.step.SeaAnchor.cleat = post;
        var hand = new Hand { Place = post + new Vector3(0f, 0f, -0.6f) };
        b.crew.Add(hand);
        var r = new StreamedByHand { boat = SeaBoats[boat], off = off };
        double offSum = 0, endSum = 0;
        int ended = 0;
        int n = 0, every = Mathf.Max(1, Mathf.RoundToInt(markEvery / Dt));
        float markPull = 0f, markRoll = 0f;
        var from = Vector3.zero;
        for (int i = 0; i < Mathf.RoundToInt(seconds / Dt); i++)
        {
            var sa = b.step.SeaAnchor;
            hand.Anchoring = i * Dt >= streamAt && sa.Out < sa.line ? 1f : 0f;
            Hands(b, b.step.Bilge.Fill > 0.01f ? bailers : 0);
            b.Tick(Dt);
            float t = (i + 1) * Dt, roll = Mathf.Abs(Heeled(b.body)), pull = b.step.SeaAnchor.Pull;
            if (r.outAt < 0f && b.step.SeaAnchor.Out >= b.step.SeaAnchor.line) r.outAt = t;
            if (pull > r.snatch) { r.snatch = pull; r.snatchAt = t; }
            r.rollMost = Mathf.Max(r.rollMost, roll);
            r.shipped = Mathf.Max(r.shipped, b.step.Bilge.Water);
            r.water = Mathf.Max(r.water, b.step.Bilge.Fill);
            if (r.filledAt < 0f && b.step.Bilge.Swamped) r.filledAt = t;
            if (r.overAt < 0f && b.body.Up.y < 0.17f) r.overAt = t;
            markPull = Mathf.Max(markPull, pull);
            markRoll = Mathf.Max(markRoll, roll);
            var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            float a = Vector3.Angle(fwd, headToSea);
            if ((i + 1) % every == 0 && t <= markUntil + 1e-3f)
            {
                r.marks.Add(string.Format(Inv, "{0,4:0} s  line out {1,4:0.0} m  off the sea {2,3:0}  rolled to {3,3:0}  the line's most {4,6:0.0} kN  {5:0.00} m3 in her", t, b.step.SeaAnchor.Out, a, markRoll, markPull / 1000f, b.step.Bilge.Water));
                markPull = 0f;
                markRoll = 0f;
            }
            if (t < StreamSettle) continue;
            if (n == 0) from = b.body.position;
            r.snatchSettled = Mathf.Max(r.snatchSettled, pull);
            r.rollSettled = Mathf.Max(r.rollSettled, roll);
            offSum += a;
            if (t > seconds - EndWatched) { endSum += a; ended++; }
            r.mostOffTheSea = Mathf.Max(r.mostOffTheSea, a);
            n++;
        }
        var moved = b.body.position - from;
        moved.y = 0f;
        r.offTheSea = n > 0 ? (float)(offSum / n) : 0f;
        r.offAtTheEnd = ended > 0 ? (float)(endSum / ended) : 0f;
        r.drift = n > 0 ? moved.magnitude / (n * Dt) : 0f;
        r.line = string.Format(Inv, "B314 {0} in {1} ({2:0.0} m significant), the sails down, laid {3:0} degrees off head to sea and her sea anchor paid out by a hand from her post ({4:0.0} m over her keel's frame) to all {5:0} m of line (out at {6:0} s): the line's largest pull {7:0.0} kN at {8:0} s, {9:0.0} kN from {10:0} s on; rolled {11:0} at most, {12:0} from {10:0} s on; from {10:0} s on {13:0} degrees off head to sea on average, {14:0} at most, drifting {15:0.00} m/s; {16:0.00} m3 of water in her at most; {17}",
            r.boat, seaName, b.sea.waves.SignificantHeight, off, post.y, b.step.SeaAnchor.line, r.outAt, r.snatch / 1000f, r.snatchAt, r.snatchSettled / 1000f, StreamSettle, r.rollMost, r.rollSettled, r.offTheSea, r.mostOffTheSea, r.drift, r.shipped,
            r.overAt >= 0f ? string.Format(Inv, "OVER at {0:0} s", r.overAt) : r.filledAt >= 0f ? string.Format(Inv, "FILLED at {0:0} s", r.filledAt) : "lived");
        return r;
    }

    public static Streamed Streams(int boat, int sea, bool cone, bool laidHeadToSea = true, float seconds = LieSeconds, int bailers = -1)
    {
        var (seaName, wind) = Seas[sea];
        var w = LyingWeather(sea);
        var headToSea = new Vector3(0f, 0f, -1f);
        var b = SeaBoat(boat, SeaOf(w), Yaw(laidHeadToSea ? headToSea : Quaternion.Euler(0f, 90f, 0f) * headToSea));
        b.time = TourClock;
        Gusty(b, w);
        b.step.SetAll(0f);
        b.design.portsShutThemselves = false;
        b.step.PortsShut = true;
        b.step.ConeOnLine = cone;
        if (cone) b.step.SeaAnchor.Restore(b.body.TransformPoint(b.step.SeaAnchor.stem) + (laidHeadToSea ? b.body.Forward * b.step.SeaAnchor.line : Vector3.zero), b.step.SeaAnchor.line);
        else b.step.Anchor.Restore(b.body.TransformPoint(b.step.Anchor.cleat), b.step.Anchor.line, false);
        var r = new Streamed { boat = SeaBoats[boat], cone = cone };
        int n = 0;
        if (bailers < 0) bailers = Bailers(boat);
        double off = 0, pull = 0;
        var from = Vector3.zero;
        float filled = -1f, over = -1f;
        for (int i = 0; i < Mathf.RoundToInt(seconds / Dt); i++)
        {
            Hands(b, b.step.Bilge.Fill > 0.01f ? bailers : 0);
            b.Tick(Dt);
            float t = (i + 1) * Dt;
            r.shipped = Mathf.Max(r.shipped, b.step.Bilge.Water);
            r.water = Mathf.Max(r.water, b.step.Bilge.Fill);
            r.rollMost = Mathf.Max(r.rollMost, Mathf.Abs(Heeled(b.body)));
            r.stoneHeld |= b.step.Anchor.Holding;
            if (filled < 0f && b.step.Bilge.Swamped) filled = t;
            if (over < 0f && b.body.Up.y < 0.17f) over = t;
            if (t < StreamSettle) continue;
            if (n == 0) from = b.body.position;
            var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            float a = Vector3.Angle(fwd, headToSea);
            off += a;
            r.mostOffTheSea = Mathf.Max(r.mostOffTheSea, a);
            pull += b.step.SeaAnchor.Pull;
            n++;
        }
        var moved = b.body.position - from;
        moved.y = 0f;
        r.offTheSea = (float)(off / n);
        r.pull = (float)(pull / n);
        r.drift = moved.magnitude / (n * Dt);
        r.Lived = filled < 0f && over < 0f;
        r.filledAt = filled;
        r.overAt = over;
        r.line = string.Format(Inv, "B287 {0} in {1} ({2:0.0} m significant), the sails down, {3}, laid {13} and let lie: from {4:0} s on {5:0} degrees off head to sea on average, {6:0} at most; drifting {7:0.00} m/s; the cone's pull {8:0.0} kN on average; rolled {9:0} at most; {10:0.00} m3 of water in her at most; {11}{12}",
            r.boat, seaName, b.sea.waves.SignificantHeight, cone ? "the sea anchor streamed on " + b.step.SeaAnchor.line.ToString("0", Inv) + " m of line" : "the stone anchor let go on all its line in deep water", StreamSettle, r.offTheSea, r.mostOffTheSea, r.drift, r.pull / 1000f, r.rollMost, r.shipped,
            over >= 0f ? string.Format(Inv, "OVER at {0:0} s", over) : filled >= 0f ? string.Format(Inv, "FILLED at {0:0} s", filled) : "lived", cone ? "" : r.stoneHeld ? "; the stone HELD" : "; the stone found no bottom", laidHeadToSea ? (cone ? "head to sea with the line streamed ahead" : "head to sea") : (cone ? "beam-on, the cone thrown over the bow" : "beam-on"));
        return r;
    }

    public sealed class Cell
    {
        public string boat, sea, way, how, outcome;
        public float when = -1f, rollMost, water, shipped;
        public string Said => string.Format(Inv, "{0}{1}, rolled {2:0}, {3:P0} water", outcome, when >= 0f ? string.Format(Inv, " at {0:0} s", when) : "", rollMost, water);
    }

    public static bool HasCone(int boat) => boat == 1 || boat == 2 || boat == 3;

    public static Cell InTheSea(int boat, int sea, bool headToSea)
    {
        var c = new Cell { boat = SeaBoats[boat], sea = Seas[sea].name, way = headToSea ? "head to sea" : "beam-on" };
        if (headToSea && HasCone(boat))
        {
            var s = Streams(boat, sea, true, true, LieFor(boat));
            c.how = "the sea anchor out";
            c.outcome = s.overAt >= 0f ? "over" : s.filledAt >= 0f ? "filled" : "lived";
            c.when = s.overAt >= 0f ? s.overAt : s.filledAt;
            c.rollMost = s.rollMost;
            c.water = s.water;
            c.shipped = s.shipped;
            return c;
        }
        var l = Lies(boat, sea, headToSea ? 0f : 90f, LieFor(boat), true);
        c.how = headToSea ? "held head to sea" : "held beam-on";
        c.outcome = l.overAt >= 0f ? "over" : l.filledAt >= 0f ? "filled" : "lived";
        c.when = l.overAt >= 0f ? l.overAt : l.filledAt;
        c.rollMost = l.rollMost;
        c.water = l.water;
        c.shipped = l.shipped;
        return c;
    }

    public static string Table(List<Cell> cells)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("| Boat, lying | ");
        foreach (var (name, _) in Seas) sb.Append(name).Append(" | ");
        sb.AppendLine().Append("|---|");
        foreach (var _ in Seas) sb.Append("---|");
        sb.AppendLine();
        for (int b = 0; b < SeaBoats.Length; b++)
            foreach (bool head in new[] { false, true })
            {
                var row = cells.FindAll(x => x.boat == SeaBoats[b] && x.way == (head ? "head to sea" : "beam-on"));
                if (row.Count == 0) continue;
                sb.Append("| ").Append(SeaBoats[b]).Append(", ").Append(row[0].how).Append(" | ");
                foreach (var (name, _) in Seas)
                {
                    var cell = row.Find(x => x.sea == name);
                    sb.Append(cell != null ? cell.Said : "-").Append(" | ");
                }
                sb.AppendLine();
            }
        return sb.ToString().TrimEnd();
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
        public float off, knots, leeway, toWindward, heel, heelMost, overAt = -1f;
    }

    public static Reach SailsAt(int boat, float off, float wind = 2f, float gusts = 0f)
    {
        var w = HeavyWeather(wind, 0f);
        w.gusts = gusts;
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var b = SeaBoat(boat, SeaOf(w), Yaw(want));
        b.time = TourClock;
        Gusty(b, w);
        b.step.SetAll(1f);
        b.body.velocity = b.body.Forward * (boat == 3 ? 2f : 1f);
        var r = new Reach { boat = SeaBoats[boat], off = off };
        float t = 0f;
        float settle = boat == 3 ? 240f : 60f, measured = boat == 3 ? 180f : 120f;
        void Helm()
        {
            foreach (var sail in b.step.Sails) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            b.steer = Mathf.Clamp(error / 25f - b.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            t += Dt;
            r.heelMost = Mathf.Max(r.heelMost, Mathf.Abs(Heeled(b.body)));
            if (r.overAt < 0f && b.body.Up.y < 0.17f) r.overAt = t;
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
        r.knots = moved.magnitude / measured * 1.94384f;
        r.leeway = moved.magnitude > 0.5f ? Mathf.Abs(Vector3.SignedAngle(heading.normalized, moved.normalized, Vector3.up)) : 90f;
        r.toWindward = -moved.z / measured * 1.94384f;
        r.heel = (float)(heel / n);
        r.line = string.Format(Inv, "B285 {0} {1:0} degrees off a wind level {2:0.0}, every sail set, steered: {3:0.00} knots through the water, sliding {4:0.0} degrees off its heading, {5:+0.00;-0.00;0.00} knots made good to windward, heeled {6:0.0} on average",
            r.boat, off, wind, r.knots, r.leeway, r.toWindward, r.heel);
        if (gusts > 0f) r.line += string.Format(Inv, "; in gusts {0:0.00} (up to {1:0.00} times the wind) heeled {2:0} at most{3}", gusts, WindGusts.Peak(gusts), r.heelMost, r.overAt >= 0f ? string.Format(Inv, ", OVER at {0:0} s", r.overAt) : "");
        return r;
    }
}
