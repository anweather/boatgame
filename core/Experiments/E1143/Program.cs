using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1143: can a crew that sees a storm coming on a steady bearing sail out of its way, for storms as moving discs of rain 2, 4 and 8 km across drifting 4 to 6 m/s, against today's storms that come down over their site's whole ground.
public static class Program
{
    const float Step = 20f, Sight = 900f, Wet = 0.5f, CrossingMetres = 12000f, LegStep = 240f, LegMost = 2400f, TurnStep = 15f, NoGo = 40f;
    static readonly float[] Diameters = { 2000f, 4000f, 6000f, 8000f };
    static readonly float[] Drifts = { 4f, 5f, 6f };
    static readonly float[] Decisions = { 15f, 10f, 5f };
    static readonly float[] OffsetShares = { -0.85f, -0.6f, -0.3f, 0f, 0.3f, 0.6f, 0.85f };
    static readonly int[] Seeds = { 1, 2, 3 };
    static readonly float[] Slows = { 1f, 0.55f };
    const float Cheap = 180f, Window = 1800f;
    const float RingKm = 50f, PickKm = 6f;
    static readonly float[] TodayOffsets = { -2000f, 0f, 2000f };
    static readonly float[] TodayCourses = { 0f, 60f, -60f, 90f, -90f, 120f, -120f };

    sealed class Boat
    {
        public string name;
        public float[] knots;
        static readonly float[] Angles = { 40f, 60f, 90f, 135f, 180f };

        public float Speed(float offWind)
        {
            if (offWind < NoGo) return 0f;
            for (int k = 1; k < Angles.Length; k++)
                if (offWind <= Angles[k]) return 0.5144f * Mathf.Lerp(knots[k - 1], knots[k], (offWind - Angles[k - 1]) / (Angles[k] - Angles[k - 1]));
            return 0.5144f * knots[^1];
        }

        public float Toward(float offWind) => offWind >= NoGo ? Speed(offWind) : Speed(NoGo) * Mathf.Cos(NoGo * Mathf.Deg2Rad) / Mathf.Cos(offWind * Mathf.Deg2Rad);
    }

    static readonly Boat[] Boats =
    {
        new() { name = "raft", knots = new[] { 3.58f, 5.99f, 7.82f, 8.15f, 7.98f } },
        new() { name = "canoe", knots = new[] { 3.83f, 6.04f, 7.84f, 7.67f, 7.08f } },
    };

    interface IField
    {
        float At(Vector2 p, double t);
    }

    sealed class Disc : IField
    {
        public Vector2 from, velocity;
        public float radius;

        public Vector2 Centre(double t) => from + velocity * (float)t;

        public float At(Vector2 p, double t) => (p - Centre(t)).sqrMagnitude < radius * radius ? 1f : 0f;
    }

    sealed class Today : IField
    {
        public double from;
        public WeatherCells.Systems[] steps;
        public Vector2[][] live;

        public float At(Vector2 p, double t)
        {
            int k = (int)Math.Round((t - from) / Step);
            if (k < 0 || k >= steps.Length) return 0f;
            bool near = false;
            foreach (var g in live[k])
                if ((g - p).sqrMagnitude < 1.4e8f) { near = true; break; }
            return near ? Storms.StormAt(p, steps[k]) : 0f;
        }
    }

    struct Plan
    {
        public float heading;
        public bool still;
        public float leg;
    }

    struct Outcome
    {
        public bool dry;
        public float delay;
        public Plan plan;
    }

    struct Crossing
    {
        public Boat boat;
        public Vector2 start, course, wind;
        public double sightAt, dryUntil;
        public float decide, slow;
    }

    static float OffWind(Vector2 heading, Vector2 wind) => Vector2.Angle(heading, -wind);

    static Vector2 Dir(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    static float Speed(in Crossing c, Vector2 heading) => c.boat.Speed(OffWind(heading, c.wind)) * (c.slow > 0f ? c.slow : 1f);

    static float Toward(in Crossing c, Vector2 heading) => c.boat.Toward(OffWind(heading, c.wind)) * (c.slow > 0f ? c.slow : 1f);

    static float Straight(in Crossing c) => CrossingMetres / Speed(c, c.course);

    static bool Rained(in Crossing c, IField field, Vector2 p, double t) => (c.dryUntil <= 0.0 || t <= c.dryUntil) && field.At(p, t) >= Wet;

    static double Sail(in Crossing c, Plan plan, IField field, List<Vector2> track)
    {
        var dest = c.start + c.course * CrossingMetres;
        var p = c.start;
        double t = c.sightAt;
        float straight = Speed(c, c.course);
        double ends = c.sightAt + 4.0 * CrossingMetres / straight + LegMost;
        track?.Add(p);
        while (t < c.sightAt + c.decide)
        {
            p += c.course * straight * Step;
            t += Step;
            track?.Add(p);
            if (Rained(c, field, p, t)) return double.NaN;
        }
        var heading = Dir(plan.heading);
        float legSpeed = plan.still ? 0f : Speed(c, heading);
        double legEnds = t + plan.leg;
        while (t < ends)
        {
            Vector2 move;
            if (t < legEnds) move = heading * legSpeed * Step;
            else
            {
                var to = dest - p;
                float d = to.magnitude, v = Toward(c, to);
                if (d <= v * Step) return t + d / v;
                move = to / d * v * Step;
            }
            p += move;
            t += Step;
            track?.Add(p);
            if (Rained(c, field, p, t)) return double.NaN;
        }
        return double.NaN;
    }

    static IEnumerable<Plan> Plans(Vector2 wind)
    {
        for (float leg = LegStep; leg <= LegMost; leg += LegStep)
        {
            yield return new Plan { still = true, leg = leg };
            for (float h = 0f; h < 360f; h += TurnStep)
                if (OffWind(Dir(h), wind) >= NoGo) yield return new Plan { heading = h, leg = leg };
        }
    }

    static Outcome Best(in Crossing c, IField field)
    {
        float straight = Straight(c);
        var best = new Outcome { delay = float.MaxValue };
        foreach (var plan in Plans(c.wind))
        {
            double arrives = Sail(c, plan, field, null);
            if (double.IsNaN(arrives)) continue;
            float delay = (float)(arrives - c.sightAt - straight);
            if (delay < best.delay) best = new Outcome { dry = true, delay = delay, plan = plan };
        }
        return best;
    }

    sealed class DiscCase
    {
        public Boat boat;
        public float diameter, drift, decide, drifting, offset, slow;
        public Crossing crossing;
        public Disc disc;
        public Outcome outcome;
    }

    static Disc Place(Boat boat, float slow, float diameter, float drift, float drifting, float offsetShare, out Crossing crossing)
    {
        crossing = default;
        var course = Vector2.right;
        var way = Dir(drifting);
        if (OffWind(course, way) < NoGo) return null;
        float vb = boat.Speed(OffWind(course, way)) * slow, r = diameter * 0.5f;
        var vs = way * drift;
        var w = vs - course * vb;
        float wm = w.magnitude;
        if (wm < 0.3f) return null;
        var wh = w / wm;
        var n = new Vector2(-wh.y, wh.x);
        float b = offsetShare * r;
        var meets = n * b - wh * Mathf.Sqrt(r * r - b * b);
        crossing = new Crossing { boat = boat, slow = slow, start = Vector2.zero, course = course, wind = way, sightAt = 0.0 };
        return new Disc { from = meets - w * Sight, velocity = vs, radius = r };
    }

    static List<DiscCase> MovingDiscs()
    {
        var cases = new List<DiscCase>();
        foreach (float slow in Slows)
        foreach (var boat in Boats)
            foreach (float diameter in Diameters)
                foreach (float drift in Drifts)
                    foreach (float decide in Decisions)
                        for (float drifting = 0f; drifting < 360f; drifting += 15f)
                            foreach (float share in OffsetShares)
                            {
                                var disc = Place(boat, slow, diameter, drift, drifting, share, out var crossing);
                                if (disc == null) continue;
                                crossing.decide = (15f - decide) * 60f;
                                cases.Add(new DiscCase { boat = boat, slow = slow, diameter = diameter, drift = drift, decide = decide, drifting = drifting, offset = share, crossing = crossing, disc = disc });
                            }
        Parallel.For(0, cases.Count, k => cases[k].outcome = Best(cases[k].crossing, cases[k].disc));
        return cases;
    }

    sealed class TodayCase
    {
        public int seed, key;
        public Boat boat;
        public float decide, size, course;
        public bool window;
        public Crossing crossing;
        public Today field;
        public Outcome outcome;
        public Vector2 ground;
    }

    static Today Cache(int seed, PaceSettings pace, Vector2 around, double from, double to)
    {
        int n = (int)Math.Ceiling((to - from) / Step) + 1;
        var today = new Today { from = from, steps = new WeatherCells.Systems[n], live = new Vector2[n][] };
        Parallel.For(0, n, k =>
        {
            var s = new WeatherCells.Systems();
            Storms.Gather(seed, pace.Weather(from + k * Step), pace, around, 26000f, s);
            var live = new List<Vector2>();
            for (int m = 0; m < Storms.Count(s); m++)
                if (s.sites[m].storm > 0f) live.Add(s.sites[m].ground);
            today.steps[k] = s;
            today.live[k] = live.ToArray();
        });
        return today;
    }

    static List<TodayCase> TodaysStorms(out int storms, out int skipped)
    {
        var pace = PaceSettings.Default;
        var cases = new List<TodayCase>();
        storms = 0;
        skipped = 0;
        foreach (int seed in Seeds)
        {
            var seasAt = Storms.SeasMiddle(seed, pace);
            var seen = new HashSet<int>();
            for (int bearing = 0; bearing < 360; bearing += 45)
            {
                var around = World.HomeCentre + Dir(bearing) * RingKm * 1000f;
                var raised = new List<Storms.Raised>();
                double now = Storms.QuietSeconds(pace) + Storms.Period(pace);
                Storms.Raising(seed, pace.Weather(now), pace, around, PickKm * 1000f, Storms.Period(pace), 0.0, raised);
                foreach (var r in raised)
                {
                    if (!seen.Add(r.key)) continue;
                    if (Storms.Seas(r.ground, seasAt, pace) > 0f) { skipped++; continue; }
                    storms++;
                    double middle = r.overheadAt + 0.5 * r.over;
                    double scanFrom = middle - 3600.0;
                    var field = Cache(seed, pace, r.ground, scanFrom - Sight, middle + 3.0 * 3600.0);
                    foreach (var boat in Boats)
                        foreach (float rel in TodayCourses)
                        {
                            var course = Rotate(r.way, rel);
                            if (OffWind(course, r.way) < NoGo) continue;
                            float vb = boat.Speed(OffWind(course, r.way));
                            foreach (float off in TodayOffsets)
                            {
                                var pass = r.ground + new Vector2(-course.y, course.x) * off;
                                double contact = double.NaN;
                                for (double t = scanFrom; t <= middle + 600.0; t += Step)
                                    if (field.At(pass + course * vb * (float)(t - middle), t) >= Wet) { contact = t; break; }
                                if (double.IsNaN(contact)) continue;
                                double sight = contact - Sight;
                                var start = pass + course * vb * (float)(sight - middle);
                                foreach (float decide in Decisions)
                                    foreach (bool window in new[] { false, true })
                                    {
                                        var crossing = new Crossing { boat = boat, start = start, course = course, wind = r.way, sightAt = sight, decide = (15f - decide) * 60f, dryUntil = window ? contact + Window : 0.0 };
                                        cases.Add(new TodayCase { seed = seed, key = r.key, boat = boat, decide = decide, window = window, size = r.size, course = rel, crossing = crossing, field = field, ground = r.ground });
                                    }
                            }
                        }
                    var mine = cases.Where(c => c.field == field).ToList();
                    Parallel.For(0, mine.Count, k => mine[k].outcome = Best(mine[k].crossing, field));
                    if (Kept.Count < 4 && mine.Count > 0) Kept.Add(mine.First(c => c.decide == 15f && !c.window && c.boat == Boats[0]));
                    foreach (var c in mine)
                        if (!Kept.Contains(c)) c.field = null;
                }
            }
        }
        return cases;
    }

    static readonly List<TodayCase> Kept = new();

    static Vector2 Rotate(Vector2 v, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    static float Quantile(List<float> xs, float q)
    {
        if (xs.Count == 0) return float.NaN;
        xs.Sort();
        return xs[Mathf.Clamp((int)Math.Floor(q * (xs.Count - 1) + 0.5), 0, xs.Count - 1)];
    }

    static string Move(Plan p) => p.still ? "stand" : "turn";

    static string F(float x) => float.IsNaN(x) ? "-" : x.ToString("0.0", CultureInfo.InvariantCulture);

    static string Row(List<Outcome> set)
    {
        var dry = set.Where(o => o.dry).ToList();
        var delays = dry.Select(o => o.delay / 60f).ToList();
        float Share(int n) => set.Count == 0 ? 0f : 100f * n / set.Count;
        return $"{set.Count} | {Share(dry.Count):0} | {Share(dry.Count(o => o.delay <= Cheap)):0} | {(dry.Count == 0 ? 0 : 100f * dry.Count(o => o.plan.still) / dry.Count):0} | {F(Quantile(delays, 0.5f))} | {F(Quantile(delays, 0.9f))}";
    }

    public static int Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        var say = new System.Text.StringBuilder();
        void Line(string s) { Console.WriteLine(s); say.AppendLine(s); }
        const string Columns = "cases | dodged % | cheaply (+3 min or less) % | stood still % of dodges | delay median min | delay 90% min";

        var discs = MovingDiscs();
        Line("# Moving discs of rain: storms on a collision course, met 15 minutes after first sight if held");
        Line($"crossing {CrossingMetres / 1000f} km; drift ways every 15 deg, wind along the drift, 7 misses across the disc; a turn every {TurnStep} deg (none within {NoGo} deg of the wind) or standing still, held {LegStep / 60f} to {LegMost / 60f} min, then straight (tacking if need be) for the crossing's end; dry = never under rain at {Wet} or more; delay against the straight crossing");
        foreach (float slow in Slows)
        {
            Line("");
            Line(slow == 1f ? "## At the boats' speeds in a fresh wind (sailing.mjs speeds, 2026-11-30)" : $"## Slow: the boats at {slow} of those speeds (a light wind before the storm, or rowed)");
            Line("boat | across km | drift m/s | decided min before | " + Columns);
            foreach (var boat in Boats)
                foreach (float d in Diameters)
                    foreach (float v in Drifts)
                        foreach (float decide in Decisions)
                            Line($"{boat.name} | {d / 1000f} | {v} | {decide} | " + Row(discs.Where(c => c.slow == slow && c.boat == boat && c.diameter == d && c.drift == v && c.decide == decide).Select(c => c.outcome).ToList()));
        }

        Line("");
        Line("By where the storm comes from (raft, fresh wind, 5 m/s): dodged % at 15 / 10 / 5 min (cases)");
        foreach (float d in Diameters)
            foreach (var (name, lo, hi) in new[] { ("from astern, drifting her way", 0f, 45f), ("from the beam or quarter", 45f, 135f), ("from ahead", 135f, 180.1f) })
            {
                var parts = Decisions.Select(decide =>
                {
                    var set = discs.Where(c => c.slow == 1f && c.boat == Boats[0] && c.diameter == d && c.drift == 5f && c.decide == decide && Mathf.Abs(Mathf.DeltaAngle(0f, c.drifting)) >= lo && Mathf.Abs(Mathf.DeltaAngle(0f, c.drifting)) < hi).ToList();
                    return set.Count == 0 ? "-" : $"{100f * set.Count(c => c.outcome.dry) / set.Count:0} ({set.Count})";
                });
                Line($"{d / 1000f} km, {name}: {string.Join(" / ", parts)}");
            }

        var today = TodaysStorms(out int storms, out int skipped);
        Line("");
        Line($"# Today's storms (Storms.Gather and StormAt, the default pace, seeds {string.Join(", ", Seeds)}, the sites within {PickKm} km of points {RingKm} km from home on 8 bearings, their storms over one period): {storms} storms, {skipped} in the stormy seas left out");
        Line("Courses at 0, 60, 90 and 120 deg either side of the storm's drift (sailable ones), passing the site's middle or 2 km either side; the same turns. 'Whole crossing' must stay dry to the crossing's end; 'this storm' only for 30 min after the rain would have met her, so a later storm on another site does not count against the dodge.");
        Line("boat | dry for | decided min before | " + Columns);
        foreach (bool window in new[] { false, true })
            foreach (var boat in Boats)
                foreach (float decide in Decisions)
                    Line($"{boat.name} | {(window ? "this storm" : "whole crossing")} | {decide} | " + Row(today.Where(c => c.window == window && c.boat == boat && c.decide == decide).Select(c => c.outcome).ToList()));
        Line("");
        Line("Raft, this storm, by the storm's size: dodged % at 15 / 10 / 5 min (cases)");
        foreach (var (name, lo, hi) in new[] { ("light", 0f, 1f / 3f), ("middling", 1f / 3f, 0.75f), ("great", 0.75f, 1.01f) })
        {
            var parts = Decisions.Select(decide =>
            {
                var set = today.Where(c => c.window && c.boat == Boats[0] && c.decide == decide && c.size >= lo && c.size < hi).ToList();
                return set.Count == 0 ? "-" : $"{100f * set.Count(c => c.outcome.dry) / set.Count:0} ({set.Count})";
            });
            Line($"{name}: {string.Join(" / ", parts)}");
        }

        Pictures.Shares(Path.Combine(outDir, "dodged-shares.png"), Boats.Select(b => b.name).ToArray(), Diameters, Drifts, Decisions,
            (b, d, v, decide) =>
            {
                var set = discs.Where(c => c.slow == 1f && c.boat.name == b && c.diameter == d && c.drift == v && c.decide == decide).ToList();
                return (float)set.Count(c => c.outcome.dry) / Math.Max(set.Count, 1);
            },
            (b, decide) =>
            {
                var set = today.Where(c => c.window && c.boat.name == b && c.decide == decide).ToList();
                return (float)set.Count(c => c.outcome.dry) / Math.Max(set.Count, 1);
            });

        var shown = new List<Pictures.Panel>();
        foreach (float d in new[] { 2000f, 4000f, 8000f })
            foreach (float decide in new[] { 15f, 5f })
            {
                var c = discs.First(x => x.slow == 1f && x.boat == Boats[0] && x.diameter == d && x.drift == 5f && x.decide == decide && x.drifting == 105f && x.offset == 0f);
                shown.Add(Panel(c.crossing, c.outcome, c.disc, $"{d / 1000f} KM AT 5 M/S, {decide} MIN"));
            }
        Pictures.Tracks(Path.Combine(outDir, "tracks-moving-discs.png"), shown, 2, 3);

        var todays = new List<Pictures.Panel>();
        foreach (var c in Kept)
            foreach (float decide in new[] { 15f, 5f })
            {
                var x = today.First(o => o.window && o.key == c.key && o.boat == c.boat && o.course == c.course && o.crossing.start == c.crossing.start && o.decide == decide);
                todays.Add(Panel(x.crossing, x.outcome, c.field, $"TODAY SIZE {x.size:0.00}, {decide} MIN"));
            }
        Pictures.Tracks(Path.Combine(outDir, "tracks-today.png"), todays, 2, todays.Count / 2);
        File.WriteAllText(Path.Combine(outDir, "measure.txt"), say.ToString());
        return 0;
    }

    static Pictures.Panel Panel(in Crossing c, Outcome o, IField field, string title)
    {
        var straight = new List<Vector2>();
        var ahead = c.course;
        float heading = Mathf.Atan2(ahead.y, ahead.x) * Mathf.Rad2Deg;
        Sail(c, new Plan { heading = heading, leg = 0f }, new Disc { radius = 0f }, straight);
        var dodge = new List<Vector2>();
        if (o.dry) Sail(c, o.plan, new Disc { radius = 0f }, dodge);
        int contact = (int)(Sight / Step);
        return new Pictures.Panel
        {
            title = title + (o.dry ? $" {Move(o.plan).ToUpperInvariant()} +{o.delay / 60f:0} MIN" : " NO DODGE"),
            field = (p, t) => field.At(p, t),
            from = c.sightAt,
            middle = straight[Math.Min(contact, straight.Count - 1)],
            straight = straight,
            dodge = dodge,
            decided = c.start + c.course * Speed(c, c.course) * c.decide,
            then = dodge.Count > contact ? dodge[contact] : (Vector2?)null,
        };
    }
}
