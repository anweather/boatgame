// A person's walk through the town in the caps, written down frame by frame for a film (the user, 2026-12-22: "Video walk through would be cool"): a route file's places joined by the shortest ways a body fits through on the drawn shapes, smoothed, walked at a person's pace with the head turned to what is worth seeing, each frame's body checked against every drawn triangle. `capwalk <route.txt> <out folder>`; `capwalk home <name>` says a home's door, floors, windows and places in the town's own metres.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Program
{
    const float Eye = 1.65f, Rate = 30f, Fine = 0.05f, Ease = 0.9f;

    static readonly CultureInfo C = CultureInfo.InvariantCulture;

    sealed class Mark
    {
        public Vector3 at;
        public bool level;
        public float pace = 1.35f, stop, weight = 1f, s;
        public Vector3? gaze;
        public Vector3 lean;
    }

    sealed class Shot
    {
        public string name;
        public float from, to, fov = 68f;
        public CapHour hour = CapHour.Noon;
        public readonly List<Mark> marks = new();
    }

    static SettlementPlan plan;
    static ITestGround ground;

    static float N(string s) => float.Parse(s, C);

    static Vector3 World(SettlementBuilding b, Vector3 p, float frontage)
    {
        var corner = CottageDress.Corner(b);
        return new Vector3(corner.x, b.floor, corner.y) + Quaternion.Euler(0f, b.Turn, 0f) * (b.mirrored ? new Vector3(frontage - p.x, p.y, p.z) : p);
    }

    static SettlementBuilding Named(string name) => plan.buildings.First(b => b.household.name.Contains(name));

    static KitRecipe Made(SettlementBuilding b) => QuarterPieces.Kinds(b, CottageDress.Below(b, ground.Height));

    static void Home(string name)
    {
        var b = Named(name);
        var r = Made(b);
        string S(Vector3 p) { var w = World(b, p, r.frontage); return $"({w.x:0.00},{w.y:0.00},{w.z:0.00})"; }
        Console.WriteLine($"{b.household.name}: {b.kit}, {r.frontage:0.0} by {r.depth:0.0} m, floor {b.floor:0.00}, faces ({b.front.x:0.00},{b.front.y:0.00})");
        foreach (var d in r.doors) Console.WriteLine($"  door {S(d.at)} {d.wide:0.0} by {d.high:0.0}; before it {S(d.at + new Vector3(0f, 0f, -1.2f))}, inside {S(d.at + new Vector3(0f, 0f, 1f))}");
        foreach (var s in r.storeys)
        {
            Console.WriteLine($"  floor {S(s.lo)} to {S(s.hi)}, middle {S((s.lo + s.hi) * 0.5f)}");
            Console.WriteLine("    windows " + string.Join(" ", s.windows.Select(w => S(w.at))) + "; stands " + string.Join(" ", s.stands.Select(w => $"{w.what} {S(w.at)}")));
            if (s.fire is { } f) Console.WriteLine($"    fire {S(f)}");
        }
    }

    static List<Shot> Read(string file)
    {
        var shots = new List<Shot>();
        Mark last = null;
        foreach (string raw in File.ReadAllLines(file))
        {
            string line = raw.Split('#')[0].Trim();
            if (line.Length == 0) continue;
            var w = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            switch (w[0])
            {
                case "shot":
                    shots.Add(new Shot { name = w[1], from = N(w[2]), to = N(w[3]), hour = w.Length > 4 ? Enum.Parse<CapHour>(w[4], true) : CapHour.Noon, fov = w.Length > 5 ? N(w[5]) : 68f });
                    break;
                case "go":
                    last = new Mark { at = new Vector3(N(w[1]), w.Length > 3 ? N(w[3]) : 0f, N(w[2])), level = w.Length > 3 };
                    if (!last.level) last.at.y = ground.Height(last.at.x, last.at.z);
                    if (shots[^1].marks.Count > 0) last.pace = shots[^1].marks[^1].pace;
                    shots[^1].marks.Add(last);
                    break;
                case "pace": last.pace = N(w[1]); break;
                case "stop": last.stop = N(w[1]); break;
                case "lean": last.lean = new Vector3(N(w[1]), N(w[2]), N(w[3])); break;
                case "gaze":
                    last.gaze = new Vector3(N(w[1]), N(w[2]), N(w[3]));
                    if (w.Length > 4) last.weight = N(w[4]);
                    break;
                default: throw new Exception("route: " + line);
            }
        }
        return shots;
    }

    static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    static List<Vector3> Pulled(Columns c, List<Vector3> way, float broad)
    {
        var kept = new List<Vector3> { way[0] };
        int i = 0;
        while (i < way.Count - 1)
        {
            int j = Math.Min(way.Count - 1, i + 60);
            while (j > i + 1 && !c.Open(way[i], way[j], broad)) j--;
            kept.Add(way[j]);
            i = j;
        }
        return kept;
    }

    static List<Vector3> Spaced(List<Vector3> way, float every)
    {
        var at = new List<Vector3> { way[0] };
        float over = 0f;
        for (int i = 1; i < way.Count; i++)
        {
            float far = Flat(way[i - 1], way[i]);
            for (float d = every - over; d <= far; d += every) at.Add(Vector3.Lerp(way[i - 1], way[i], d / far));
            over = (over + far) % every;
        }
        at.Add(way[^1]);
        return at;
    }

    static float Settle(Columns c, Vector3 p, float near) => c.Floor(p.x, p.z, near, 0.4f) ?? float.NaN;

    sealed class Walked
    {
        public readonly List<Vector3> at = new();
        public readonly List<float> along = new();
    }

    static Walked Laid(Columns c, Shot shot, List<string> said)
    {
        var whole = new List<Vector3>();
        Vector3? from = null;
        var corners = new List<(int index, Mark mark)>();
        foreach (var m in shot.marks)
        {
            var stand = c.Nearest(m.at, 0.8f, m.level ? 0.4f : 1.6f, 0.24f) ?? c.Nearest(m.at, 1.4f, m.level ? 0.6f : 2f);
            if (stand == null) { said.Add($"{shot.name}: nowhere to stand by {m.at.x:0.0},{m.at.y:0.0},{m.at.z:0.0}: {c.Seen(m.at.x, m.at.z)}"); return null; }
            if (Flat(stand.Value, m.at) > 0.3f) said.Add($"{shot.name}: {m.at.x:0.0},{m.at.z:0.0} moved {Flat(stand.Value, m.at):0.0} m to where one can stand, {stand.Value.x:0.00},{stand.Value.y:0.00},{stand.Value.z:0.00}");
            if (from == null) whole.Add(stand.Value);
            else
            {
                var way = c.Way(from.Value, stand.Value, out string why);
                if (way == null) { said.Add($"{shot.name}: no way to {m.at.x:0.0},{m.at.y:0.0},{m.at.z:0.0}: {why}"); return null; }
                whole.AddRange(Pulled(c, way, 0.26f).Skip(1));
            }
            corners.Add((whole.Count - 1, m));
            from = stand;
        }
        var lengths = new List<float> { 0f };
        for (int i = 1; i < whole.Count; i++) lengths.Add(lengths[^1] + Flat(whole[i - 1], whole[i]));
        foreach (var (index, mark) in corners) mark.s = lengths[index] / Math.Max(0.01f, lengths[^1]);
        var p = Spaced(whole, Fine);
        float[] room = p.Select(q => 0f).ToArray();
        for (int k = 0; k < 500; k++)
        {
            for (int i = 1 + k % 2; i < p.Count - 1; i += 1)
            {
                int far = Math.Min(8, Math.Min(i, p.Count - 1 - i));
                var mid = (p[i - far] + p[i + far]) * 0.5f;
                var to = Vector3.Lerp(p[i], new Vector3(mid.x, p[i].y, mid.z), 0.5f);
                float y = Settle(c, to, p[i].y);
                if (float.IsNaN(y)) continue;
                float now = c.Roomy(c.X(to.x), c.Z(to.z), y), was = c.Roomy(c.X(p[i].x), c.Z(p[i].z), p[i].y);
                if (now < 0.3f && now < was - 0.01f) continue;
                p[i] = new Vector3(to.x, y, to.z);
            }
        }
        var w = new Walked();
        w.at.AddRange(Spaced(p, Fine));
        for (int i = 0; i < w.at.Count; i++) w.along.Add(i == 0 ? 0f : w.along[^1] + Flat(w.at[i - 1], w.at[i]));
        return w;
    }

    static Vector3 Turned(Vector3 a, Vector3 b, float t)
    {
        float ya = Mathf.Atan2(a.x, a.z) * Mathf.Rad2Deg, yb = Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg;
        float pa = Mathf.Asin(Mathf.Clamp(a.y, -1f, 1f)), pb = Mathf.Asin(Mathf.Clamp(b.y, -1f, 1f));
        float yaw = (ya + Mathf.DeltaAngle(ya, yb) * t) * Mathf.Deg2Rad, pitch = Mathf.Lerp(pa, pb, t);
        return new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
    }

    static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

    static Vector3[] Blurred(Vector3[] v, float sigma)
    {
        int r = Mathf.CeilToInt(sigma * 3f);
        var o = new Vector3[v.Length];
        for (int i = 0; i < v.Length; i++)
        {
            var sum = Vector3.zero;
            float all = 0f;
            for (int k = -r; k <= r; k++)
            {
                float w = Mathf.Exp(-0.5f * k * k / (sigma * sigma));
                sum += v[Mathf.Clamp(i + k, 0, v.Length - 1)] * w;
                all += w;
            }
            o[i] = sum / all;
        }
        return o;
    }

    static Vector3 At(Walked w, float s)
    {
        float k = s / Math.Max(1e-4f, w.along[^1]) * (w.at.Count - 1);
        int i = Mathf.Clamp((int)k, 0, w.at.Count - 2);
        while (i < w.at.Count - 2 && w.along[i + 1] < s) i++;
        while (i > 0 && w.along[i] > s) i--;
        return Vector3.Lerp(w.at[i], w.at[i + 1], Mathf.Clamp01((s - w.along[i]) / Math.Max(1e-5f, w.along[i + 1] - w.along[i])));
    }

    sealed class Near
    {
        readonly Dictionary<(int, int, int), List<(Vector3 a, Vector3 b, Vector3 c, string look)>> cells = new();

        public Near(KitMesh mesh, Vector2 lo, Vector2 hi)
        {
            foreach (var s in mesh.skins)
                for (int t = 0; t + 2 < s.triangles.Count; t += 3)
                {
                    Vector3 a = s.vertices[s.triangles[t]], b = s.vertices[s.triangles[t + 1]], c = s.vertices[s.triangles[t + 2]];
                    Vector3 l = Vector3.Min(a, Vector3.Min(b, c)), h = Vector3.Max(a, Vector3.Max(b, c));
                    if (h.x < lo.x || l.x > hi.x || h.z < lo.y || l.z > hi.y) continue;
                    for (int x = Mathf.FloorToInt(l.x); x <= Mathf.FloorToInt(h.x); x++)
                        for (int y = Mathf.FloorToInt(l.y); y <= Mathf.FloorToInt(h.y); y++)
                            for (int z = Mathf.FloorToInt(l.z); z <= Mathf.FloorToInt(h.z); z++)
                            {
                                if (!cells.TryGetValue((x, y, z), out var list)) cells[(x, y, z)] = list = new();
                                list.Add((a, b, c, s.look));
                            }
                }
        }

        static Vector3 On(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b - a, ac = c - a, ap = p - a;
            float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
            if (d1 <= 0f && d2 <= 0f) return a;
            var bp = p - b;
            float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
            if (d3 >= 0f && d4 <= d3) return b;
            float vc = d1 * d4 - d3 * d2;
            if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a + ab * (d1 / (d1 - d3));
            var cp = p - c;
            float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
            if (d6 >= 0f && d5 <= d6) return c;
            float vb = d5 * d2 - d1 * d6;
            if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a + ac * (d2 / (d2 - d6));
            float va = d3 * d6 - d5 * d4;
            if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return b + (c - b) * ((d4 - d3) / (d4 - d3 + (d5 - d6)));
            float den = 1f / (va + vb + vc);
            return a + ab * (vb * den) + ac * (vc * den);
        }

        public (float off, string look) Off(Vector3 p, float reach)
        {
            float best = reach;
            string look = "";
            for (int x = Mathf.FloorToInt(p.x - reach); x <= Mathf.FloorToInt(p.x + reach); x++)
                for (int y = Mathf.FloorToInt(p.y - reach); y <= Mathf.FloorToInt(p.y + reach); y++)
                    for (int z = Mathf.FloorToInt(p.z - reach); z <= Mathf.FloorToInt(p.z + reach); z++)
                        if (cells.TryGetValue((x, y, z), out var list))
                            foreach (var (a, b, c, l) in list)
                            {
                                float d = (On(p, a, b, c) - p).magnitude;
                                if (d < best) { best = d; look = l; }
                            }
            return (best, look);
        }
    }

    public static int Main(string[] args)
    {
        plan = TestGroundVillages.Plan(CapLanding.Key);
        ground = TestGrounds.Use(CapLanding.Key);
        _ = ground.Height(300f, 140f);
        if (args[0] == "home") { foreach (string n in args.Skip(1)) Home(n); return 0; }
        if (args[0] == "piece")
        {
            foreach (var (recipe, corner, turn) in plan.pieces.Where(q => q.recipe.type.Contains(args[1])))
            {
                recipe.Footprint(out var lo, out var hi);
                foreach (var g in recipe.grown) foreach (var v in g.vertices) { lo = Vector3.Min(lo, v); hi = Vector3.Max(hi, v); }
                Console.WriteLine($"{recipe.type} at ({corner.x:0.0},{corner.y:0.0},{corner.z:0.0}) turned {turn:0}, {lo} to {hi}");
            }
            return 0;
        }
        if (args[0] == "fit")
        {
            var by = (Dictionary<string, CapHousehold>)typeof(CapHousehold).GetField("byHome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
            var make = typeof(CapHousehold).GetConstructors(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)[0];
            foreach (string name in args.Skip(1))
            {
                var b = Named(name);
                var was = by[b.household.name];
                Console.Write($"{b.household.name} ({was.work}):");
                foreach (CapWork k in Enum.GetValues<CapWork>())
                {
                    int at = Array.IndexOf(CapHousehold.All, by[b.household.name]);
                    var now = (CapHousehold)make.Invoke(new object[] { was.home, was.grown, was.children, k, was.own, was.cover, was.second });
                    CapHousehold.All[at] = now;
                    by[b.household.name] = now;
                    var r = Made(b);
                    var wanting = r.storeys.SelectMany(s => s.wanting).ToList();
                    bool hearth = r.storeys.Any(s => s.fire != null);
                    Console.Write($" {k}{(wanting.Count == 0 && hearth ? "=fits" : $"({wanting.Count}{(hearth ? "" : " cold")})")}");
                }
                Console.WriteLine();
            }
            return 0;
        }
        if (args[0] == "folk")
        {
            foreach (CapHour hour in Enum.GetValues<CapHour>())
                foreach (var f in new CapTown(CapLanding.Plan, plan).Folk(hour, plan).Where(f => Flat(f.at, new Vector3(N(args[1]), 0f, N(args[2]))) < N(args[3]))) Console.WriteLine($"{hour} {f.pose} at {f.at.x:0.00},{f.at.y:0.00},{f.at.z:0.00}, the ground {ground.Height(f.at.x, f.at.z):0.00}");
            return 0;
        }
        if (args[0] == "seen")
        {
            var all_ = QuarterPieces.Village(plan, ground.Height);
            foreach (string at in args.Skip(1))
            {
                var p = at.Split(',').Select(N).ToArray();
                var c = new Columns(all_, ground.Height, new Vector2(p[0] - 0.5f, p[1] - 0.5f), new Vector2(p[0] + 0.5f, p[1] + 0.5f), -10f, 90f, Array.Empty<Vector3>());
                Console.WriteLine($"{at}: ground {ground.Height(p[0], p[1]):0.00}; {c.Seen(p[0], p[1])}");
            }
            return 0;
        }
        var shots = Read(args[0]);
        Directory.CreateDirectory(args[1]);
        var mesh = QuarterPieces.Village(plan, ground.Height);
        var said = new List<string>();
        var csv = new StringBuilder("shot,frame,light,fov,x,y,z,lookx,looky,lookz\n");
        bool bad = false;
        int all = 0;
        foreach (var shot in shots)
        {
            var from = new Vector2(shot.marks.Min(m => m.at.x), shot.marks.Min(m => m.at.z)) - Vector2.one * 9f;
            var to = new Vector2(shot.marks.Max(m => m.at.x), shot.marks.Max(m => m.at.z)) + Vector2.one * 9f;
            var folk = new CapTown(CapLanding.Plan, plan).Folk(shot.hour, plan).Select(f => f.at).Where(f => shot.marks.All(m => Flat(m.at, f) > 0.5f)).ToList();
            var c = new Columns(mesh, ground.Height, from, to, shot.marks.Min(m => m.at.y) - 2f, shot.marks.Max(m => m.at.y) + 3.5f, folk);
            var w = Laid(c, shot, said);
            if (w == null) { bad = true; continue; }
            float length = w.along[^1];
            int n = Math.Max(2, (int)(length / 0.02f));
            float ds = length / n;
            var speed = new float[n + 1];
            var marks = shot.marks;
            foreach (var m in marks) m.s *= length;
            for (int i = 0; i <= n; i++)
            {
                float s = i * ds;
                int k = 0;
                while (k < marks.Count - 2 && marks[k + 1].s <= s) k++;
                speed[i] = Mathf.Lerp(marks[k].pace, marks[k + 1].pace, Smooth((s - marks[k].s) / Math.Max(0.01f, marks[k + 1].s - marks[k].s)));
                Vector3 behind = At(w, Math.Max(0f, s - 0.35f)), here = At(w, s), ahead = At(w, Math.Min(length, s + 0.35f));
                float bend = Vector2.Angle(new Vector2(here.x - behind.x, here.z - behind.z), new Vector2(ahead.x - here.x, ahead.z - here.z));
                float climb = Math.Abs(ahead.y - behind.y) / 0.7f;
                speed[i] *= Mathf.Clamp(1.1f - bend / 75f, 0.4f, 1f) * Mathf.Clamp(1.1f - climb * 0.9f, 0.45f, 1f);
            }
            foreach (var m in marks.Where(m => m.stop > 0f)) speed[Mathf.Clamp((int)(m.s / ds), 0, n)] = 0.05f;
            for (int i = 1; i <= n; i++) speed[i] = Math.Min(speed[i], Mathf.Sqrt(speed[i - 1] * speed[i - 1] + 2f * Ease * ds));
            for (int i = n - 1; i >= 0; i--) speed[i] = Math.Min(speed[i], Mathf.Sqrt(speed[i + 1] * speed[i + 1] + 2f * Ease * ds));
            var times = new List<(float t, float s)> { (0f, 0f) };
            float clock = 0f;
            var pending = marks.Where(m => m.stop > 0f).OrderBy(m => m.s).ToList();
            for (int i = 1; i <= n; i++)
            {
                clock += ds / Math.Max(0.05f, (speed[i] + speed[i - 1]) * 0.5f);
                times.Add((clock, i * ds));
                while (pending.Count > 0 && pending[0].s <= i * ds + 1e-3f)
                {
                    clock += pending[0].stop;
                    times.Add((clock, i * ds));
                    pending.RemoveAt(0);
                }
            }
            int frames = (int)(clock * Rate) + 1;
            var eye = new Vector3[frames];
            var look = new Vector3[frames];
            var foot = new Vector3[frames];
            var lean = new Vector3[frames];
            var pace = new float[frames];
            int j = 0;
            for (int f = 0; f < frames; f++)
            {
                float t = f / Rate;
                while (j < times.Count - 2 && times[j + 1].t < t) j++;
                float s = Mathf.Lerp(times[j].s, times[j + 1].s, Mathf.Clamp01((t - times[j].t) / Math.Max(1e-5f, times[j + 1].t - times[j].t)));
                foot[f] = At(w, s);
                pace[f] = f == 0 ? 0f : Flat(foot[f], foot[f - 1]) * Rate;
                float level = 0f, weigh = 0f;
                for (int q = -10; q <= 10; q++)
                {
                    float g = Mathf.Exp(-0.5f * q * q / 16f);
                    level += At(w, Mathf.Clamp(s + q * 0.06f, 0f, length)).y * g;
                    weigh += g;
                }
                int leg = 0;
                while (leg < marks.Count - 2 && marks[leg + 1].s <= s) leg++;
                float leant = Smooth((s - marks[leg].s) / Math.Max(0.01f, marks[leg + 1].s - marks[leg].s));
                lean[f] = Vector3.Lerp(marks[leg].lean, marks[leg + 1].lean, leant * leant);
                eye[f] = new Vector3(foot[f].x, level / weigh + Eye, foot[f].z);
                Vector3 Ahead(float reach)
                {
                    var a = At(w, Math.Min(length, s + reach));
                    var back = At(w, Math.Max(0f, Math.Min(length, s + reach) - 0.5f));
                    var d = Flat(a, foot[f]) > 0.6f ? a - foot[f] : a - back;
                    d.y = Mathf.Clamp(d.y / Math.Max(0.5f, Flat(d, Vector3.zero)), -0.35f, 0.35f) - 0.035f;
                    var flat = new Vector2(d.x, d.z).normalized;
                    return new Vector3(flat.x, d.y, flat.y).normalized;
                }
                int k = 0;
                while (k < marks.Count - 2 && marks[k + 1].s <= s) k++;
                Vector3 Toward(Mark m) => m.gaze == null ? Ahead(2.2f) : Vector3.Lerp(Ahead(2.2f), (m.gaze.Value - eye[f] - lean[f]).normalized, m.weight).normalized;
                look[f] = Turned(Toward(marks[k]), Toward(marks[k + 1]), Smooth((s - marks[k].s) / Math.Max(0.01f, marks[k + 1].s - marks[k].s)));
            }
            look = Blurred(look, 0.38f * Rate);
            eye = Blurred(eye, 0.12f * Rate);
            lean = Blurred(lean, 0.3f * Rate);
            var near = new Near(mesh, from, to);
            float worst = 9f, swung = 0f, phase = 0f;
            var tight = new List<string>();
            for (int f = 0; f < frames; f++)
            {
                phase += Mathf.Clamp(pace[f] / 0.75f, 0f, 2.2f) / Rate;
                float bob = Mathf.Clamp01(pace[f] / 1.2f);
                var way = new Vector3(look[f].z, 0f, -look[f].x).normalized;
                var e = eye[f] + lean[f] + Vector3.up * (0.016f * bob * Mathf.Sin(phase * 2f * Mathf.PI)) + way * (0.011f * bob * Mathf.Sin(phase * Mathf.PI));
                var (head, by) = near.Off(e, 0.5f);
                float body = 9f;
                string against = "";
                for (float up = Columns.Knee + 0.2f; up < 1.7f; up += 0.2f)
                {
                    var (d, l) = near.Off(new Vector3(eye[f].x, eye[f].y - Eye + up, eye[f].z), 0.5f);
                    if (d < body) { body = d; against = l; }
                }
                if (head < 0.13f || body < 0.13f) tight.Add($"{f}({(head < body ? "head" : "body")} {Math.Min(head, body):0.00} {(head < body ? by : against)})");
                worst = Math.Min(worst, Math.Min(head, body));
                if (f > 0) swung = Math.Max(swung, Vector3.Angle(look[f - 1], look[f]) * Rate);
                var l3 = e + look[f].normalized;
                float light = Mathf.Lerp(shot.from, shot.to, f / (float)(frames - 1));
                csv.AppendLine(FormattableString.Invariant($"{shot.name},{f},{light:0.0000},{shot.fov:0.0},{e.x:0.0000},{e.y:0.0000},{e.z:0.0000},{l3.x:0.0000},{l3.y:0.0000},{l3.z:0.0000}"));
            }
            all += frames;
            said.Add($"{shot.name}: {length:0.0} m, {frames / Rate:0.0} s, up from {foot.Min(p => p.y):0.0} to {foot.Max(p => p.y):0.0} m, nearest to anything {worst:0.00} m, head turning at most {swung:0} degrees a second" + (tight.Count > 0 ? $"; TOO NEAR in {tight.Count} frames: {string.Join(" ", tight.Where((_, i) => i % Math.Max(1, tight.Count / 6) == 0).Take(8))}" : ""));
        }
        File.WriteAllText(Path.Combine(args[1], "path.csv"), csv.ToString());
        File.WriteAllText(Path.Combine(args[1], "path.csv.hours.json"), "{" + string.Join(",", shots.Select(s => $"\"{s.name}\":\"{s.hour}\"")) + "}");
        foreach (string s in said) Console.WriteLine(s);
        Console.WriteLine($"{all} frames, {all / Rate:0.0} s");
        return bad ? 1 : 0;
    }
}
