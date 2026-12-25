// #1525: a sprint at the oars. The ship and the log raft rowed in a calm, steady and sprinted (SprintTrial), from rest and from their cruising speed with the sprint begun at each moment; from those runs, a ram at a moored canoe from each distance with the sprint begun at each distance left, and a chase between two alike, the one ahead answering the one behind's sprint after each delay; and the ship's oars drawn as a watcher on her beam sees them from 100 and 300 m at the steady and the sprint stroke.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const float Dt = CoreBody.PhysicsStep, Knots = 1.94384f, FromRest = 300f, Cruise = 240f, After = 420f, Every = 5f, Sample = 0.1f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly float[] RamFrom = { 100f, 200f, 300f, 500f, 800f };
    static readonly float[] Delays = { 0f, 5f, 10f, 20f, 30f, 60f };

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => Rest.SitHigh;
    }

    sealed class Rowing
    {
        public CoreBoat boat;
        public SprintTrial sprint;
        public float t;
        public float Speed => Vector3.Dot(boat.body.velocity, Vector3.forward);
        public float Along => boat.body.position.z;

        public void Tick()
        {
            var ahead = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized;
            float off = Vector3.SignedAngle(ahead, Vector3.forward, Vector3.up);
            boat.steer = Mathf.Clamp(off / 25f - boat.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            sprint.Step(Dt, true);
            boat.Tick(Dt);
            t += Dt;
        }
    }

    static Rowing Rowed(bool ship)
    {
        var sea = new OpenSea(new SeaWaves());
        CoreBoat boat;
        if (ship)
        {
            boat = QuickRun.ShipAfloat(BoatDesign.Ship, sea, 0f);
            boat.crew.Add(new QuickRun.Rower { Place = ShipPlan.RowingPlaces[0], OarPort = 1f, OarStarboard = 1f });
            boat.LayOnSea();
        }
        else
        {
            boat = new CoreBoat(BoatDesign.Raft, sea, Vector3.zero, 0f);
            boat.crew.Add(new Hand { Place = Vector3.zero });
            boat.Weigh();
            boat.LayOnSea();
            boat.row = 1f;
        }
        return new Rowing { boat = boat, sprint = new SprintTrial(boat.step.Oars) };
    }

    sealed class Run
    {
        public float sprintAt;
        public readonly List<float> along = new(), speed = new(), weary = new();
        public float At(List<float> xs, float t)
        {
            float i = t / Sample;
            int a = Mathf.Clamp((int)i, 0, xs.Count - 1), b = Mathf.Min(a + 1, xs.Count - 1);
            return Mathf.Lerp(xs[a], xs[b], i - a);
        }
    }

    static Run Rowed(bool ship, float settle, float sprintAt, float sprintFor, float seconds)
    {
        var r = Rowed(ship);
        int settleSteps = Mathf.RoundToInt(settle / Dt);
        for (int i = 0; i < settleSteps; i++) r.Tick();
        float from = r.Along;
        var run = new Run { sprintAt = sprintAt };
        int steps = Mathf.RoundToInt(seconds / Dt), each = Mathf.RoundToInt(Sample / Dt);
        for (int i = 0; i <= steps; i++)
        {
            float t = i * Dt;
            if (sprintAt >= 0f && t >= sprintAt && t < sprintAt + Dt * 0.5f) r.sprint.Ask();
            if (sprintAt >= 0f && t >= sprintAt + sprintFor && r.sprint.Sprinting) r.sprint.Ease();
            if (i % each == 0)
            {
                run.along.Add(r.Along - from);
                run.speed.Add(r.Speed);
                run.weary.Add(r.sprint.Weary);
            }
            if (i < steps) r.Tick();
        }
        return run;
    }

    static string Name(bool ship) => ship ? "the ship" : "the log raft";

    public static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "all", folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        var md = new StringBuilder();
        md.AppendLine("# #1525: the numbers").AppendLine();
        md.AppendLine(string.Format(Inv, "The trial's rule: sprint x{0} power, stroke {1:0.0} s ({2:0} a minute) against the design's; weariness fills in {3:0} s of sprinting, empties in {4:0} s rowing steady or {5:0} s resting; spent, the crew row at 1 - {6} x weariness of their steady power.",
            SprintTrial.Quicken, SprintTrial.SprintPeriod, 60f / SprintTrial.SprintPeriod, SprintTrial.FillsIn, SprintTrial.EmptiesRowing, SprintTrial.EmptiesResting, SprintTrial.SpentCut)).AppendLine();
        if (what == "all" || what == "rows") Rows(md, folder);
        if (what == "all" || what == "seen") Seen(md, folder);
        if (what == "all" || what == "kept") Kept(md);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), md.ToString());
        System.Console.WriteLine(md.ToString());
        return 0;
    }

    static void Rows(StringBuilder md, string folder)
    {
        var plans = new (string name, float at, float lasts)[] { ("steady", -1f, 0f), ("sprinted from the start until spent", 0f, 999f), ("sprinted 45 s", 0f, 45f) };
        var fromRest = new Dictionary<(bool, int), Run>();
        var cruise = new Dictionary<(bool, float), Run>();
        var starts = new List<float> { -1f };
        for (float s = 0f; s <= 240f; s += Every) starts.Add(s);
        var jobs = new List<System.Action>();
        foreach (bool ship in new[] { true, false })
        {
            for (int p = 0; p < plans.Length; p++)
            {
                bool sh = ship;
                int pp = p;
                jobs.Add(() => { var run = Rowed(sh, 0f, plans[pp].at, plans[pp].lasts, FromRest); lock (fromRest) fromRest[(sh, pp)] = run; });
            }
            foreach (float s in starts)
            {
                bool sh = ship;
                float ss = s;
                jobs.Add(() => { var run = Rowed(sh, Cruise, ss, 999f, After); lock (cruise) cruise[(sh, ss)] = run; });
            }
        }
        Parallel.ForEach(jobs, j => j());

        foreach (bool ship in new[] { true, false })
        {
            md.AppendLine($"## {Name(ship)} from rest").AppendLine();
            md.AppendLine("| plan | 90 s: distance (m) | 180 s: distance (m) | 300 s: distance (m) | top speed (knots) | speed 90 to 150 s, mean (knots) | least speed after the sprint (knots) |").AppendLine("|---|---|---|---|---|---|---|");
            for (int p = 0; p < plans.Length; p++)
            {
                var r = fromRest[(ship, p)];
                float top = r.speed.Max() * Knots;
                float mean = Enumerable.Range(0, 61).Select(k => r.At(r.speed, 90f + k)).Average() * Knots;
                float least = p == 0 ? float.NaN : Enumerable.Range(0, 200).Select(k => r.At(r.speed, (p == 1 ? 90f : 45f) + k)).Min() * Knots;
                md.AppendLine(string.Format(Inv, "| {0} | {1:0} | {2:0} | {3:0} | {4:0.00} | {5:0.00} | {6} |", plans[p].name, r.At(r.along, 90f), r.At(r.along, 180f), r.At(r.along, 300f), top, mean, float.IsNaN(least) ? "" : least.ToString("0.00", Inv)));
            }
            md.AppendLine();
            md.Append("Speed every 5 s (knots), steady / sprinted from the start:").AppendLine().AppendLine();
            md.AppendLine("| s | " + string.Join(" | ", Enumerable.Range(0, 13).Select(k => (k * 25).ToString(Inv))) + " |");
            md.AppendLine("|---|" + string.Concat(Enumerable.Repeat("---|", 13)));
            for (int p = 0; p < 2; p++)
                md.AppendLine($"| {plans[p].name} | " + string.Join(" | ", Enumerable.Range(0, 13).Select(k => (fromRest[(ship, p)].At(fromRest[(ship, p)].speed, k * 25f) * Knots).ToString("0.00", Inv))) + " |");
            md.AppendLine();
        }
        SpeedPicture(fromRest, plans.Select(p => p.name).ToArray(), Path.Combine(folder, "speed.png"));

        foreach (bool ship in new[] { true, false })
        {
            md.AppendLine($"## {Name(ship)} rams a moored canoe, from her cruising speed").AppendLine();
            md.AppendLine("Arrival time (s), speed at the canoe (m/s) and the canoe's hole (litres a second, `Ramming.Strike` beam-on) by when the sprint begins.").AppendLine();
            md.AppendLine("| from (m) | never sprinted | sprinted from the start | sprinted for the last 50 m | sprinted for the last 100 m | the hardest blow: sprinted with this much left (m) |").AppendLine("|---|---|---|---|---|---|");
            foreach (float d in RamFrom)
            {
                string Cell(Run r)
                {
                    float t = Arrives(r, d);
                    if (t < 0f) return "not there";
                    float v = r.At(r.speed, t);
                    return string.Format(Inv, "{0:0} s, {1:0.00} m/s, {2:0.0} L/s", t, v, Holed(ship, v));
                }
                Run Left(float left)
                {
                    Run best = null;
                    foreach (float s in starts.Where(s => s >= 0f))
                    {
                        var r = cruise[(ship, s)];
                        if (d - r.At(r.along, s) >= left) best = r;
                    }
                    return best ?? cruise[(ship, 0f)];
                }
                Run hardest = null;
                float most = -1f;
                foreach (float s in starts.Where(s => s >= 0f))
                {
                    var r = cruise[(ship, s)];
                    float t = Arrives(r, d);
                    if (t < 0f || s > t) continue;
                    float v = r.At(r.speed, t);
                    if (v > most) { most = v; hardest = r; }
                }
                string hard = hardest == null ? "" : string.Format(Inv, "{0:0} m left: {1}", d - hardest.At(hardest.along, hardest.sprintAt), Cell(hardest));
                md.AppendLine(string.Format(Inv, "| {0:0} | {1} | {2} | {3} | {4} | {5} |", d, Cell(cruise[(ship, -1f)]), Cell(cruise[(ship, 0f)]), Cell(Left(50f)), Cell(Left(100f)), hard));
            }
            md.AppendLine();
        }
        md.AppendLine("The canoe's hole by the blow's speed (m/s): " + string.Join(", ", new[] { 1f, 1.5f, 2f, 2.5f, 3f, 3.5f }.Select(v => string.Format(Inv, "{0:0.0}: ship {1:0.0}, raft {2:0.0} L/s", v, Holed(true, v), Holed(false, v))))).AppendLine();

        foreach (bool ship in new[] { true, false })
        {
            md.AppendLine($"## {Name(ship)} chasing her like, both cruising").AppendLine();
            md.AppendLine("The one behind sprints at 0 s; the one ahead answers after the delay. The gap (m) the one behind closes at most, when, and her speed over the one ahead's then (m/s); a chase that starts closer than that is a ram.").AppendLine();
            md.AppendLine("| the one ahead | the gap closed at most (m) | at (s) | closing then (m/s) |").AppendLine("|---|---|---|---|");
            var behind = cruise[(ship, 0f)];
            foreach (float delay in new[] { -1f }.Concat(Delays))
            {
                var ahead = cruise[(ship, delay)];
                float best = 0f, at = 0f, closing = 0f;
                for (float t = 0f; t <= After; t += Sample)
                {
                    float gain = behind.At(behind.along, t) - ahead.At(ahead.along, t);
                    if (gain > best) { best = gain; at = t; }
                }
                foreach (float g in new[] { best * 0.5f })
                    for (float t = 0f; t <= After; t += Sample)
                        if (behind.At(behind.along, t) - ahead.At(ahead.along, t) >= g) { closing = behind.At(behind.speed, t) - ahead.At(ahead.speed, t); break; }
                md.AppendLine(string.Format(Inv, "| {0} | {1:0.0} | {2:0} | {3:0.00} at half that gap |", delay < 0f ? "never answers" : string.Format(Inv, "answers after {0:0} s", delay), best, at, closing));
            }
            md.AppendLine();
            md.AppendLine("Neither sprints, or both at once: the gap holds. The one ahead sprinting first and the one behind after the delay: she opens the gap by the same amounts.").AppendLine();
        }
    }

    static float Arrives(Run r, float d)
    {
        for (int i = 1; i < r.along.Count; i++)
            if (r.along[i] >= d) return (i - 1 + Mathf.InverseLerp(r.along[i - 1], r.along[i], d)) * Sample;
        return -1f;
    }

    static readonly Dictionary<(bool, float), float> holes = new();

    static float Holed(bool ship, float speed)
    {
        lock (holes) if (holes.TryGetValue((ship, speed), out float h)) return h;
        var sea = new OpenSea(new SeaWaves());
        var d = ship ? BoatDesign.Ship : BoatDesign.Raft;
        var a = new CoreBoat(d, sea, Vector3.zero);
        var canoe = new CoreBoat(BoatDesign.Canoe, sea, new Vector3(0f, 0f, d.length * 0.5f + BoatDesign.Canoe.beam * 0.5f), 90f);
        a.LayOnSea();
        canoe.LayOnSea();
        a.body.velocity = Vector3.forward * speed;
        var at = a.body.TransformPoint(new Vector3(0f, 0f, d.length * 0.5f));
        at.y = 0f;
        var blow = Ramming.Strike(a.body, a.design, a.step.Bilge, canoe.body, canoe.design, canoe.step.Bilge, at, Vector3.forward, Dt);
        float holed = blow.Struck ? blow.bHoled : 0f;
        lock (holes) holes[(ship, speed)] = holed;
        return holed;
    }

    static void SpeedPicture(Dictionary<(bool, int), Run> runs, string[] names, string path)
    {
        var png = new Png(1600, 1300);
        Plot.Blank(png);
        var colours = new (byte, byte, byte)[] { (40, 40, 40), (200, 50, 40), (40, 110, 200) };
        int top = 80;
        foreach (bool ship in new[] { true, false })
        {
            var plot = new Plot(png, 140, top, 1380, 420, 0f, FromRest, 0f, 8f);
            plot.Frame((ship ? "THE SHIP" : "THE LOG RAFT") + " ROWED FROM REST IN A CALM", "SECONDS", "KNOTS", 30f, 1f);
            var curves = new List<Plot.Curve>();
            for (int p = 0; p < names.Length; p++)
            {
                var r = runs[(ship, p)];
                curves.Add(new Plot.Curve(names[p].ToUpperInvariant(), r.speed.Select((v, i) => new Vector2(i * Sample, v * Knots)).ToList(), colours[p], 3));
            }
            foreach (var c in curves) plot.Draw(c);
            plot.Key(curves, 900, top + 280);
            top += 620;
        }
        png.Save(path);
    }

    static void Kept(StringBuilder md)
    {
        md.AppendLine("## The game's own calm rowing beside these").AppendLine();
        md.AppendLine("- " + QuickRun.RowedInACalm(BoatDesign.Raft).line);
        md.AppendLine("- " + QuickRun.ShipRowedInACalm(BoatDesign.Ship, 1).line);
        md.AppendLine();
    }

    static void Seen(StringBuilder md, string folder)
    {
        const float Fov = 60f, Wide = 1920f;
        float f = Wide * 0.5f / Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad);
        var d = BoatDesign.Ship;
        md.AppendLine("## Her oars seen from her beam").AppendLine();
        md.AppendLine(string.Format(Inv, "A view {0:0} px wide across {1:0} degrees ({2:0} px a radian); the oars' outboard {3:0.0} m, swept {4:0} degrees each way at a full stroke, the blade lifted {5:0.00} m in the recovery.", Wide, Fov, f, ShipOars.Outboard, ShipOars.Sweep, ShipOars.Lift)).AppendLine();
        md.AppendLine("| from (m) | her length (px) | a blade's sweep fore and aft (px) | its lift (px) | the loom's thickness (px) | the blade's width (px) |").AppendLine("|---|---|---|---|---|---|");
        float sweep = 0f, lift = ShipOars.Lift;
        {
            float most = float.MinValue, least = float.MaxValue;
            for (float s = 0f; s < 1f; s += 0.005f)
            {
                var b = ShipOars.BladeAt(1, s, 1f, true);
                most = Mathf.Max(most, b.z);
                least = Mathf.Min(least, b.z);
            }
            sweep = most - least;
        }
        foreach (float r in new[] { 100f, 300f, 600f, 1000f, 2000f })
            md.AppendLine(string.Format(Inv, "| {0:0} | {1:0} | {2:0.0} | {3:0.0} | {4:0.00} | {5:0.00} |", r, d.length * f / r, sweep * f / r, lift * f / r, ShipOars.Loom * f / r, ShipOars.BladeWide * f / r));
        md.AppendLine();
        md.AppendLine(string.Format(Inv, "Steady: a stroke every {0:0.0} s ({1:0} a minute); sprinting, every {2:0.0} s ({3:0} a minute). In 10 s a watcher counts {4:0.0} strokes against {5:0.0}.",
            d.strokePeriod, 60f / d.strokePeriod, SprintTrial.SprintPeriod, 60f / SprintTrial.SprintPeriod, 10f / d.strokePeriod, 10f / SprintTrial.SprintPeriod)).AppendLine();
        foreach (float r in new[] { 100f, 300f }) OarsPicture(d, r, f, Path.Combine(folder, string.Format(Inv, "oars-{0:0}m.png", r)));
    }

    static void OarsPicture(BoatDesign d, float range, float f, string path)
    {
        const int Frames = 8;
        const float Span = 3f;
        float scale = f / range;
        int mag = range > 200f ? 4 : 1;
        int w = Mathf.CeilToInt((d.length + 10f) * scale), h = Mathf.CeilToInt(9f * scale);
        int fw = w * mag, fh = h * mag;
        var png = new Png(fw * 4 + 60, (fh + 40) * Frames * 2 / 4 + 140);
        Plot.Blank(png);
        Font.Write(png, 20, 14, string.Format(Inv, "HER STARBOARD OARS FROM {0:0} M ON HER BEAM, A FRAME EVERY {1:0.00} S{2}", range, Span / Frames, mag > 1 ? string.Format(Inv, ", EACH SCREEN PIXEL DRAWN {0} WIDE", mag) : ", ONE SCREEN PIXEL EACH"), 2, 20, 20, 20);
        float sea = ShipOars.Blades[0].y + 0.25f, rail = ShipOars.Ports[0].y + 1.2f, half = d.length * 0.5f;
        int row = 0;
        foreach (bool sprint in new[] { false, true })
        {
            float period = sprint ? SprintTrial.SprintPeriod : d.strokePeriod;
            Font.Write(png, 20, 50 + row * (fh + 40), sprint ? string.Format(Inv, "SPRINT, {0:0} A MINUTE", 60f / period) : string.Format(Inv, "STEADY, {0:0} A MINUTE", 60f / period), 2, 160, 30, 30);
            for (int k = 0; k < Frames; k++)
            {
                float t = k * Span / Frames, stroke = t / period % 1f;
                int ox = 20 + (k % 4) * (fw + 10), oy = 70 + (row + k / 4) * (fh + 40);
                var cover = new float[w, h];
                var water = new bool[w, h];
                float Sx(float z) => (z + half + 5f) * scale;
                float Sy(float y) => (sea + 4f - y) * scale;
                for (int j = 0; j < h; j++)
                    for (int i = 0; i < w; i++) water[i, j] = j + 0.5f > Sy(sea);
                const int Sub = 4;
                for (int j = 0; j < h * Sub; j++)
                    for (int i = 0; i < w * Sub; i++)
                    {
                        float x = (i + 0.5f) / Sub, y = (j + 0.5f) / Sub;
                        float z = x / scale - half - 5f, yy = sea + 4f - y / scale;
                        bool hull = Mathf.Abs(z) < half && yy < rail && yy > sea - 0.3f;
                        bool oar = false;
                        for (int n = 0; n < ShipOars.Count && !oar; n++)
                        {
                            if (!ShipOars.Starboard(n)) continue;
                            var p = ShipOars.Ports[n];
                            var b = ShipOars.BladeAt(n, stroke, 1f, true);
                            var a = new Vector2(p.z, p.y);
                            var e = new Vector2(b.z, b.y);
                            var q = new Vector2(z, yy);
                            float u = Mathf.Clamp01(Vector2.Dot(q - a, e - a) / (e - a).sqrMagnitude);
                            float near = (a + (e - a) * u - q).magnitude;
                            float wide = u > 1f - ShipOars.BladeLong / Vector2.Distance(a, e) ? ShipOars.BladeWide * 0.5f : ShipOars.Loom * 0.5f;
                            oar = near < wide && yy > sea - 0.1f;
                        }
                        if (hull) cover[i / Sub, j / Sub] += 0.6f / (Sub * Sub);
                        if (oar) cover[i / Sub, j / Sub] += 1f / (Sub * Sub);
                    }
                for (int j = 0; j < h; j++)
                    for (int i = 0; i < w; i++)
                    {
                        float c = Mathf.Clamp01(cover[i, j]);
                        var bg = water[i, j] ? new Vector3(70, 110, 140) : new Vector3(200, 215, 230);
                        var fg = new Vector3(70, 50, 35);
                        var col = Vector3.Lerp(bg, fg, c);
                        for (int my = 0; my < mag; my++)
                            for (int mx = 0; mx < mag; mx++) png.Set(ox + i * mag + mx, oy + j * mag + my, (byte)col.x, (byte)col.y, (byte)col.z);
                    }
                Font.Write(png, ox, oy + fh + 4, string.Format(Inv, "{0:0.00} S", t), 2, 60, 60, 60);
            }
            row += 2;
        }
        png.Save(path);
    }
}
