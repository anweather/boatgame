using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1295: would a calm as a drifting disc of still air with glassy water to a sharp edge be seen in time for a crew to skirt it, against today's calm that settles over a fixed site with no drawn sign.
public static class Program
{
    public const float Step = 10f, CrossingMetres = 12000f, NoGo = 40f, Dead = 0.5f, Margin = 300f, Fov = 60f, Rows = 720f;
    public const float RaftEye = 1.8f, WheelEye = 6.7f, NestEye = 14.9f;
    static readonly int[] Seeds = { 1, 2, 3 };
    static readonly float[] RingsKm = { 25f, 50f };
    const double FirstDay = 2.0, Days = 16.0, StartEvery = 900.0, ShareEvery = 30.0;
    static readonly float[] Winds = { 0.55f, 1f };
    static readonly string[] WindNames = { "light", "fresh" };

    public sealed class Boat
    {
        public string name;
        public float[] knots;
        public float row, eye;
        static readonly float[] Angles = { 40f, 60f, 90f, 135f, 180f };

        public float Sail(float offWind)
        {
            if (offWind < NoGo) return Sail(NoGo) * Mathf.Cos(NoGo * Mathf.Deg2Rad) / Mathf.Max(Mathf.Cos(offWind * Mathf.Deg2Rad), 0.2f);
            for (int k = 1; k < Angles.Length; k++)
                if (offWind <= Angles[k]) return 0.5144f * Mathf.Lerp(knots[k - 1], knots[k], (offWind - Angles[k - 1]) / (Angles[k] - Angles[k - 1]));
            return 0.5144f * knots[^1];
        }
    }

    public static Boat Raft, Ship;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly List<string> Out = new();

    static void Line(string s)
    {
        Out.Add(s);
        Console.WriteLine(s);
    }

    public static float WorldRadius => PaceSettings.Default[global::WorldRadius.Km] * 1000f;

    public static float Below(float eye, float x) => eye / x + x / (2f * WorldRadius);

    public static float HorizonAt(float eye) => Mathf.Sqrt(2f * eye * WorldRadius);

    public static float Pixel => Fov / Rows * Mathf.Deg2Rad;

    public static float Band(float eye, float near, float far)
    {
        float h = HorizonAt(eye);
        near = Mathf.Max(near, 1f);
        if (near >= h) return 0f;
        float top = far >= h ? Below(eye, h) : Below(eye, far);
        return (Below(eye, near) - top) / Pixel;
    }

    public static float SightOf(float eye, float across)
    {
        float lo = 1f, hi = HorizonAt(eye);
        if (Band(eye, lo, lo + across) < 1f) return 0f;
        for (int k = 0; k < 60; k++)
        {
            float mid = 0.5f * (lo + hi);
            if (Band(eye, mid, mid + across) >= 1f) lo = mid;
            else hi = mid;
        }
        return lo;
    }

    static List<Vector2> Places()
    {
        var list = new List<Vector2>();
        foreach (float km in RingsKm)
            for (int b = 0; b < 8; b++)
            {
                float a = b * 45f * Mathf.Deg2Rad;
                list.Add(World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f);
            }
        return list;
    }

    public interface IField
    {
        float Wind(Vector2 p, double t);
    }

    public sealed class Discs : IField
    {
        public List<CalmDiscTrial.Disc> list;

        public float Wind(Vector2 p, double t) => CalmDiscTrial.Wind(list, p, t);
    }

    public sealed class Today : IField
    {
        public int seed;
        public PaceSettings pace;

        public float Wind(Vector2 p, double t) => Mathf.Min(1f, Calm.Regional(seed, p, pace.Weather(t), pace));
    }

    public struct Trip
    {
        public double time, still;
        public bool met, saw, entered, markInCalm;
        public float sawAt;
        public List<Vector2> track;
    }

    static Vector2 Dir(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    static float Speed(Boat b, float wind, Vector2 heading, Vector2 windToward, float f) => Mathf.Max(b.Sail(Vector2.Angle(heading, -windToward)) * wind * f, b.row);

    public static Trip Sail(Boat b, float wind, Vector2 windToward, Vector2 start, Vector2 course, double t0, IField field, List<CalmDiscTrial.Disc> seen, bool keepTrack)
    {
        var dest = start + course * CrossingMetres;
        var p = start;
        double t = t0;
        var trip = new Trip { sawAt = -1f, track = keepTrack ? new List<Vector2> { p } : null };
        while ((dest - p).magnitude > 20f && t - t0 < 4 * 3600.0)
        {
            float f = field.Wind(p, t);
            if (f < Dead)
            {
                trip.met = true;
                trip.still += Step;
                if (seen != null && !trip.entered)
                    foreach (var d in seen)
                        if (d.Level(t) > 0f && (p - d.Centre(t)).magnitude < d.radius + CalmDiscTrial.WindInside && (dest - d.Centre(t)).magnitude < d.radius + Margin) trip.markInCalm = true;
                if (seen != null) trip.entered = true;
            }
            var heading = (dest - p).normalized;
            if (seen != null && f >= Dead) heading = Skirt(b, p, dest, t, seen, ref trip, h => Speed(b, wind, h, windToward, f));
            float v = Speed(b, wind, heading, windToward, f);
            p += heading * Mathf.Min(v * Step, (dest - p).magnitude);
            t += Step;
            if (keepTrack) trip.track.Add(p);
        }
        trip.time = t - t0;
        return trip;
    }

    static Vector2 Skirt(Boat b, Vector2 p, Vector2 dest, double t, List<CalmDiscTrial.Disc> discs, ref Trip trip, Func<Vector2, float> speedOf)
    {
        var want = (dest - p).normalized;
        float bestAhead = float.MaxValue;
        Vector2 heading = want;
        foreach (var d in discs)
        {
            float level = d.Level(t);
            if (level <= 0f) continue;
            var c = d.Centre(t);
            float r = d.radius, dist = (c - p).magnitude;
            if (dist <= r + CalmDiscTrial.WindInside)
            {
                if (!trip.saw)
                {
                    trip.saw = true;
                    trip.sawAt = 0f;
                }
                return Against(dist > 1f ? (p - c) / dist : want, d.velocity, speedOf);
            }
            if (level < 0.5f || Band(b.eye, dist - r, dist + r) < 1f) continue;
            float along = Vector2.Dot(c - p, want);
            float toDest = (dest - p).magnitude;
            if (along < 0f || along - r > toDest) continue;
            float off = Mathf.Abs(want.x * (c - p).y - want.y * (c - p).x);
            float wide = r + Margin;
            if (off >= wide) continue;
            if (!trip.saw)
            {
                trip.saw = true;
                trip.sawAt = dist - r;
            }
            if (along >= bestAhead) continue;
            bestAhead = along;
            float half = dist > wide ? Mathf.Asin(wide / dist) : Mathf.PI * 0.5f;
            var toC = (c - p) / dist;
            var left = CalmDiscTrial.Turn(toC, half);
            var right = CalmDiscTrial.Turn(toC, -half);
            heading = Against(Vector2.Dot(left, want) >= Vector2.Dot(right, want) ? left : right, d.velocity, speedOf);
        }
        return heading;
    }

    static Vector2 Against(Vector2 across, Vector2 drift, Func<Vector2, float> speedOf)
    {
        var heading = across;
        for (int k = 0; k < 3; k++)
        {
            float v = speedOf(heading), uw = Vector2.Dot(across, drift), root = uw * uw - drift.sqrMagnitude + v * v;
            if (root < 0f) return across;
            float along = -uw + Mathf.Sqrt(root);
            var go = drift + across * along;
            if (go.magnitude < 1e-3f) return across;
            heading = go.normalized;
        }
        return heading;
    }

    static float Pct(List<double> v, double q)
    {
        if (v.Count == 0) return float.NaN;
        var s = v.OrderBy(x => x).ToList();
        return (float)s[Math.Min(s.Count - 1, (int)Math.Floor(q * s.Count))];
    }

    static string Min(float seconds) => float.IsNaN(seconds) ? "-" : (seconds / 60f).ToString("0.0", Inv);

    static List<CalmDiscTrial.Disc> Gather(int seed, PaceSettings pace, Vector2 around, float reach, double from, double to, bool own, bool trailing)
    {
        var list = new List<CalmDiscTrial.Disc>();
        if (own) CalmDiscTrial.Own(seed, pace, around, reach, from, to, list);
        if (trailing) CalmDiscTrial.Trailing(seed, pace, around, reach + 10000f, from, to, list);
        return list;
    }

    static List<Vector2> Grid()
    {
        var list = new List<Vector2>();
        for (int y = -6; y <= 6; y++)
            for (int x = -6; x <= 6; x++)
            {
                var at = World.HomeCentre + new Vector2(x, y) * 8000f + new Vector2(1300f, 700f);
                if ((at - World.HomeCentre).magnitude >= 20000f) list.Add(at);
            }
        return list;
    }

    static (double today, double own, double trailing) Shares(PaceSettings pace)
    {
        var places = Grid();
        double from = FirstDay * pace.DaySeconds, to = (FirstDay + Days) * pace.DaySeconds;
        var jobs = new List<(int seed, Vector2 at)>();
        foreach (int seed in Seeds)
            foreach (var at in places) jobs.Add((seed, at));
        var res = new (long n, long today, long own, long trail)[jobs.Count];
        Parallel.For(0, jobs.Count, k =>
        {
            var (seed, at) = jobs[k];
            var own = Gather(seed, pace, at, 0f, from, to, true, false);
            var trail = Gather(seed, pace, at, 0f, from, to, false, true);
            long n = 0, a = 0, b = 0, c = 0;
            for (double t = from; t < to; t += ShareEvery)
            {
                n++;
                if (Mathf.Min(1f, Calm.Regional(seed, at, pace.Weather(t), pace)) < Dead) a++;
                if (CalmDiscTrial.Wind(own, at, t) < Dead) b++;
                if (CalmDiscTrial.Wind(trail, at, t) < Dead) c++;
            }
            res[k] = (n, a, b, c);
        });
        long N = res.Sum(r => r.n);
        return (res.Sum(r => r.today) / (double)N, res.Sum(r => r.own) / (double)N, res.Sum(r => r.trail) / (double)N);
    }

    sealed class Tally
    {
        public int crossings, met, saw, sawOutside, clearedSeen, cleared, unseen, markIn;
        public double hours, meetings;
        public readonly List<double> still = new(), delayHold = new(), delaySteer = new(), delayBest = new(), saved = new(), sawAt = new();
    }

    public static (int seed, Vector2 start, Vector2 course, double t0, List<CalmDiscTrial.Disc> discs) Shown;

    static readonly string[] Crews = { "rows", "waits" };

    static void Crossings(PaceSettings pace)
    {
        var places = Places();
        double from = FirstDay * pace.DaySeconds, to = (FirstDay + Days) * pace.DaySeconds;
        var boats = new[] { Raft, Ship };
        var eyes = new[] { (Raft, RaftEye, "raft, deck"), (Ship, WheelEye, "ship, wheel"), (Ship, NestEye, "ship, crow's nest") };
        var jobs = new List<(int seed, Vector2 at)>();
        foreach (int seed in Seeds)
            foreach (var at in places) jobs.Add((seed, at));
        int nw = Winds.Length, ne = eyes.Length, nc = Crews.Length;
        var discTally = new Tally[nw, nc, ne];
        var todayTally = new Tally[nw, nc, boats.Length];
        for (int w = 0; w < nw; w++)
            for (int m = 0; m < nc; m++)
            {
                for (int e = 0; e < ne; e++) discTally[w, m, e] = new Tally();
                for (int b = 0; b < boats.Length; b++) todayTally[w, m, b] = new Tally();
            }
        var lockObj = new object();
        double bestShow = double.MaxValue;
        Parallel.For(0, jobs.Count, k =>
        {
            var (seed, at) = jobs[k];
            var windToward = WeatherCells.Steering(seed);
            var all = Gather(seed, pace, at, CrossingMetres + 6000f, from, to + 4 * 3600.0, true, true);
            var today = new Today { seed = seed, pace = pace };
            for (double t0 = from; t0 < to; t0 += StartEvery)
                for (int c = 0; c < 8; c++)
                {
                    var course = Dir(c * 45f + 22.5f);
                    var start = at - course * CrossingMetres * 0.5f;
                    var near = all.Where(d => d.start < t0 + 4 * 3600.0 && d.start + d.life > t0 && (d.Centre(t0) - at).magnitude < CrossingMetres + d.radius + 6000f).ToList();
                    var field = new Discs { list = near };
                    for (int w = 0; w < nw; w++)
                        for (int m = 0; m < nc; m++)
                        {
                            for (int b = 0; b < boats.Length; b++)
                            {
                                var boat = Crewed(boats[b], m, boats[b].eye);
                                float straight = CrossingMetres / Speed(boat, Winds[w], course, windToward, 1f);
                                var h = Sail(boat, Winds[w], windToward, start, course, t0, today, null, false);
                                lock (lockObj)
                                {
                                    var tt = todayTally[w, m, b];
                                    tt.crossings++;
                                    tt.hours += h.time / 3600.0;
                                    if (h.met)
                                    {
                                        tt.met++;
                                        tt.still.Add(h.still);
                                        tt.delayHold.Add(h.time - straight);
                                    }
                                }
                            }
                            for (int e = 0; e < ne; e++)
                            {
                                var (boat0, eye, _) = eyes[e];
                                var boat = Crewed(boat0, m, eye);
                                float straight = CrossingMetres / Speed(boat, Winds[w], course, windToward, 1f);
                                var hold = Sail(boat, Winds[w], windToward, start, course, t0, field, null, false);
                                if (!hold.met)
                                {
                                    lock (lockObj)
                                    {
                                        discTally[w, m, e].crossings++;
                                        discTally[w, m, e].hours += hold.time / 3600.0;
                                    }
                                    continue;
                                }
                                var steer = Sail(boat, Winds[w], windToward, start, course, t0, field, near, false);
                                int entries = Entries(boat, Winds[w], windToward, start, course, t0, field);
                                lock (lockObj)
                                {
                                    var dt = discTally[w, m, e];
                                    dt.crossings++;
                                    dt.hours += hold.time / 3600.0;
                                    dt.met++;
                                    dt.meetings += entries;
                                    dt.still.Add(hold.still);
                                    dt.delayHold.Add(hold.time - straight);
                                    dt.delaySteer.Add(steer.time - straight);
                                    dt.delayBest.Add(Math.Min(hold.time, steer.time) - straight);
                                    dt.saved.Add(hold.time - steer.time);
                                    if (steer.saw && steer.sawAt > 0f)
                                    {
                                        dt.sawOutside++;
                                        dt.sawAt.Add(steer.sawAt);
                                        if (!steer.entered) dt.clearedSeen++;
                                        else if (steer.markInCalm) dt.markIn++;
                                    }
                                    if (steer.saw) dt.saw++;
                                    if (!steer.entered) dt.cleared++;
                                    if (w == 1 && m == 1 && e == 0 && steer.saw && steer.sawAt > 0f && !steer.entered)
                                    {
                                        double score = Math.Abs(hold.time - steer.time - 1800.0) + (seed - 1) * 1e5 + k;
                                        if (score < bestShow)
                                        {
                                            bestShow = score;
                                            Shown = (seed, start, course, t0, near);
                                        }
                                    }
                                }
                            }
                        }
                }
        });
        Line("");
        Line("## Crossings");
        Line("");
        Line($"Seeds {string.Join(", ", Seeds)}; 16 places over the open sea 25 and 50 km round home; a 12 km crossing through each on 8 courses, one starting every {StartEvery / 60:0} minutes over days {FirstDay:0} to {FirstDay + Days:0} of the pace. A boat is held while the wind there is under half its own. Her crew either rows (one hand at the oars whenever rowing is faster than sailing, calm or not) or waits for the wind. The wind blows along the seed's steering way: light is 0.55 of the fresh wind's sailing speeds.");
        Line("");
        Line("Today's calm (Calm.Regional, the real one), holding her course (there is nothing to steer by):");
        Line("");
        Line("| wind | crew | boat | crossings | met a calm | calms an hour | in the calm, median | delay when met, median / 90% |");
        Line("|---|---|---|---|---|---|---|---|");
        for (int w = 0; w < nw; w++)
            for (int m = 0; m < nc; m++)
                for (int b = 0; b < boats.Length; b++)
                {
                    var tt = todayTally[w, m, b];
                    Line($"| {WindNames[w]} | {Crews[m]} | {boats[b].name} | {tt.crossings} | {tt.met / (double)tt.crossings:P0} | {tt.met / tt.hours:0.00} | {Min(Pct(tt.still, 0.5))} min | {Min(Pct(tt.delayHold, 0.5))} / {Min(Pct(tt.delayHold, 0.9))} min |");
                }
        Line("");
        Line("The calm discs, holding her course against skirting the disc she sees (its near edge one pixel or more tall at 1280x720 and 60 degrees from her eye, and at least half settled; she steers for a line 300 m clear of its edge, allowing for its drift), or out of one settling round her. Choosing well is the better of holding on and skirting, crossing by crossing. Every column after the first two counts only the crossings that met a calm when held:");
        Line("");
        Line("| wind | crew | boat, eye | met a calm (held) | discs an hour | in the calm, median | delay held, median / 90% | sighted from outside | at, median | of those, cleared | of those, her mark in the calm | cleared in all | delay always skirting, median / 90% | delay choosing well, median / 90% | saved by skirting, median / 90% |");
        Line("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        for (int w = 0; w < nw; w++)
            for (int m = 0; m < nc; m++)
                for (int e = 0; e < ne; e++)
                {
                    var dt = discTally[w, m, e];
                    double met = Math.Max(dt.met, 1);
                    Line($"| {WindNames[w]} | {Crews[m]} | {eyes[e].Item3} | {dt.met / (double)dt.crossings:P0} | {dt.meetings / dt.hours:0.00} | {Min(Pct(dt.still, 0.5))} min | {Min(Pct(dt.delayHold, 0.5))} / {Min(Pct(dt.delayHold, 0.9))} min | {dt.sawOutside / met:P0} | {Pct(dt.sawAt, 0.5):0} m | {dt.clearedSeen / (double)Math.Max(dt.sawOutside, 1):P0} | {dt.markIn / (double)Math.Max(dt.sawOutside, 1):P0} | {dt.cleared / met:P0} | {Min(Pct(dt.delaySteer, 0.5))} / {Min(Pct(dt.delaySteer, 0.9))} min | {Min(Pct(dt.delayBest, 0.5))} / {Min(Pct(dt.delayBest, 0.9))} min | {Min(Pct(dt.saved, 0.5))} / {Min(Pct(dt.saved, 0.9))} min |");
                }
    }

    static Boat Crewed(Boat b, int crew, float eye) => new() { name = b.name, knots = b.knots, row = crew == 0 ? b.row : 0f, eye = eye };

    static int Entries(Boat b, float wind, Vector2 windToward, Vector2 start, Vector2 course, double t0, IField field)
    {
        var dest = start + course * CrossingMetres;
        var p = start;
        double t = t0;
        bool inside = false;
        int n = 0;
        while ((dest - p).magnitude > 20f && t - t0 < 4 * 3600.0)
        {
            float f = field.Wind(p, t);
            if (f < Dead && !inside) n++;
            inside = f < Dead;
            float v = Speed(b, wind, course, windToward, f);
            p += course * Mathf.Min(v * Step, (dest - p).magnitude);
            t += Step;
        }
        return n;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1295-calm-discs";
        Directory.CreateDirectory(folder);
        var pace = PaceSettings.Default;
        float raftRow = QuickRun.RowedInACalm(BoatDesign.Raft).knots * 0.5144f;
        float shipRow = QuickRun.ShipRowedInACalm(BoatDesign.Ship, 1).knots * 0.5144f;
        float[] raftKnots = { 3.58f, 5.99f, 7.82f, 8.15f, 7.98f };
        float[] shipKnots = { 13.5f * 3.58f / 7.82f, 13.5f * 5.99f / 7.82f, ShipPlan.PlannedKnots[0], ShipPlan.PlannedKnots[1], ShipPlan.PlannedKnots[2] };
        Raft = new Boat { name = "raft", knots = raftKnots, row = raftRow, eye = RaftEye };
        Ship = new Boat { name = "ship", knots = shipKnots, row = shipRow, eye = NestEye };
        Line("# E1295 numbers");
        Line("");
        Line($"The boats: the raft sails {string.Join(", ", raftKnots.Select(k => k.ToString("0.0", Inv)))} knots at 40, 60, 90, 135 and 180 degrees off a fresh wind (sailing.mjs speeds, as #1143) and is rowed by one at {raftRow / 0.5144f:0.00} knots (QuickRun.RowedInACalm); the ship {string.Join(", ", shipKnots.Select(k => k.ToString("0.0", Inv)))} knots (ShipPlan.PlannedKnots across, broad and running; closer to the wind the raft's shares of her reach) and is rowed at {shipRow / 0.5144f:0.00} knots (QuickRun.ShipRowedInACalm, one at her station).");
        Line("");
        Line($"## Sight");
        Line("");
        Line($"The world's radius in the drawing is {WorldRadius / 1000f:0} km (worldRadiusKm), so the sea falls away and the horizon is near. One pixel at 1280x720 and 60 degrees is {Fov / Rows:0.000} degrees. The glassy disc shows as a band between its near edge and its far edge (or the horizon); it is seen when the band is one pixel tall or more.");
        Line("");
        Line("| eye | height | horizon | sighted at, 2 km disc | 5 km disc | 8 km disc | band at 5 km off | 2 km | 1 km | 0.5 km |");
        Line("|---|---|---|---|---|---|---|---|---|---|");
        foreach (var (name, eye) in new[] { ("raft's deck", RaftEye), ("ship's wheel", WheelEye), ("ship's crow's nest", NestEye) })
            Line($"| {name} | {eye:0.0} m | {HorizonAt(eye) / 1000f:0.0} km | {SightOf(eye, 2000f):0} m | {SightOf(eye, 5000f):0} m | {SightOf(eye, 8000f):0} m | {Band(eye, 5000f, 10000f):0.0} px | {Band(eye, 2000f, 7000f):0.0} px | {Band(eye, 1000f, 6000f):0.0} px | {Band(eye, 500f, 5500f):0.0} px |");
        Pictures.SightChart(Path.Combine(folder, "sight.png"));
        Line("");
        Line("## How much of the time a place is in a calm");
        Line("");
        var today = Shares(pace);
        double target = today.today - today.trailing;
        float first = CalmDiscTrial.Spacing;
        if (today.own > 0 && target > 0) CalmDiscTrial.Spacing = first * Mathf.Sqrt((float)(today.own / target));
        var tuned = Shares(pace);
        Line($"Today's calm holds a place (its wind under half) {today.today:P1} of the time. The trial's calms behind storms {tuned.trailing:P1}; its own lattice, {first / 1000f:0.0} km apart, gave {today.own:P1}, so it is set {CalmDiscTrial.Spacing / 1000f:0.0} km apart for {tuned.own:P1}: {tuned.own + tuned.trailing:P1} in all, the same budget of still air as today.");
        Crossings(pace);
        Pictures.Map(pace, Path.Combine(folder, "map-crossing.png"));
        Pictures.TodayMap(pace, Path.Combine(folder, "map-today.png"));
        Line("");
        Line("## The views");
        Line("");
        foreach (var l in SeaView.All(pace, folder)) Line(l);
        File.WriteAllLines(Path.Combine(folder, "numbers.md"), Out);
    }
}
