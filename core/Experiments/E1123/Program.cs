// Experiment 1123 (plant-green): the grown home island's plants coloured by today's tint (a hash of the place) and by the trial's (the ground's wetness from the plan's own weather side, the salt edge from the distance to the shore, a small hash for grain), pictured from above and across one ridge, with each side's mean colour and how far it stands above the hash's spread.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    public const int WorldSeed = 1, GrainSeed = 1123;
    public const float Pixel = 4f, UpwindReach = 900f, SaltEdge = 40f, InlandFrom = 60f, WindwardBarrier = 10f, LeeBarrier = 60f, Square = 32f;
    public const float StripHalfLong = 760f, StripHalfWide = 90f, StripPixel = 2f;

    enum Group { None, Salt, Windward, Lee }

    sealed class Land
    {
        public int size;
        public Vector2 corner;
        public float[] h, wet, shore, barrier;
        public GrownZone[] zone;
    }

    sealed class Plant
    {
        public int i, j;
        public FloraKind kind;
        public GroundHere ground;
        public Group group;
    }

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "plant-green";
        Directory.CreateDirectory(folder);
        var plan = IslandPlan.MakeGrownHome(WorldSeed);
        var g = plan.Grown;
        var land = Measure(plan, g);
        var plants = Plants(land);
        Console.WriteLine($"grown home, world seed {WorldSeed}: weather from ({g.weatherFrom.x:0.00}, {g.weatherFrom.y:0.00}), highest {g.Highest:0} m, {plants.Count} plant places at {Pixel} m");
        Console.WriteLine($"groups: salt edge (shore < {SaltEdge} m), windward (inland, < {WindwardBarrier} m of ground higher upwind within {UpwindReach} m), lee (inland, > {LeeBarrier} m higher upwind)");
        foreach (Group gr in new[] { Group.Salt, Group.Windward, Group.Lee })
        {
            int n = 0;
            double w = 0;
            foreach (var p in plants)
                if (p.group == gr)
                {
                    n++;
                    w += p.ground.wet;
                }
            Console.WriteLine($"  {gr,-9} {n,6} places, the plan's mean wetness {w / Math.Max(n, 1):0.00}");
        }
        Report("one kind everywhere (bush)", plants, p => FloraKind.Bush);
        Report("each zone's kind", plants, p => p.kind);
        Recognisable(plants);
        Sun(land, plants);
        Above(land, plants, Path.Combine(folder, "above-kinds.png"), false);
        Above(land, plants, Path.Combine(folder, "above-bush.png"), true);
        Strip(plan, g, land, Path.Combine(folder, "ridge-strip.png"));
        return 0;
    }

    static Land Measure(IslandPlan plan, GrownHome g)
    {
        int size = (int)(plan.half * 2f / Pixel);
        var land = new Land { size = size, corner = plan.centre - new Vector2(plan.half, plan.half), h = new float[size * size], wet = new float[size * size], shore = new float[size * size], barrier = new float[size * size], zone = new GrownZone[size * size] };
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                var at = land.corner + new Vector2(i * Pixel, j * Pixel);
                int k = j * size + i;
                land.h[k] = plan.Height(at);
                if (land.h[k] <= 0f) continue;
                land.zone[k] = g.Zone(at);
                land.wet[k] = g.Wetness(at);
            }
        });
        Chamfer(land);
        var from = g.weatherFrom.normalized;
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                int k = j * size + i;
                if (land.h[k] <= 0f) continue;
                float most = land.h[k];
                for (float t = Pixel; t <= UpwindReach; t += Pixel)
                {
                    var q = new Vector2(i, j) + from * (t / Pixel);
                    int qi = Mathf.RoundToInt(q.x), qj = Mathf.RoundToInt(q.y);
                    if (qi < 0 || qj < 0 || qi >= size || qj >= size) break;
                    most = Mathf.Max(most, land.h[qj * size + qi]);
                }
                land.barrier[k] = most - land.h[k];
            }
        });
        return land;
    }

    static void Chamfer(Land land)
    {
        int n = land.size;
        var d = land.shore;
        for (int k = 0; k < d.Length; k++) d[k] = land.h[k] <= 0f ? 0f : 1e9f;
        float a = Pixel, b = Pixel * 1.41421356f;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                if (i > 0) d[k] = Mathf.Min(d[k], d[k - 1] + a);
                if (j > 0) d[k] = Mathf.Min(d[k], d[k - n] + a);
                if (i > 0 && j > 0) d[k] = Mathf.Min(d[k], d[k - n - 1] + b);
                if (i < n - 1 && j > 0) d[k] = Mathf.Min(d[k], d[k - n + 1] + b);
            }
        for (int j = n - 1; j >= 0; j--)
            for (int i = n - 1; i >= 0; i--)
            {
                int k = j * n + i;
                if (i < n - 1) d[k] = Mathf.Min(d[k], d[k + 1] + a);
                if (j < n - 1) d[k] = Mathf.Min(d[k], d[k + n] + a);
                if (i < n - 1 && j < n - 1) d[k] = Mathf.Min(d[k], d[k + n + 1] + b);
                if (i > 0 && j < n - 1) d[k] = Mathf.Min(d[k], d[k + n - 1] + b);
            }
    }

    static FloraKind? KindOf(GrownZone z) => z switch
    {
        GrownZone.Strand => FloraKind.Naupaka,
        GrownZone.SaltScrub => FloraKind.Naupaka,
        GrownZone.Gardens => FloraKind.Ti,
        GrownZone.Lowland => FloraKind.Bush,
        GrownZone.StreamBank => FloraKind.Ginger,
        GrownZone.DryLee => FloraKind.Aalii,
        GrownZone.Montane => FloraKind.Uluhe,
        GrownZone.CloudForest => FloraKind.Uluhe,
        GrownZone.Top => FloraKind.DwarfOhia,
        _ => null,
    };

    static GroundHere GroundAt(float wet, float shore, int i, int j, int salt) =>
        new GroundHere(wet, FloraTintTrial.SaltAt(shore), Seeded.Unit(GrainSeed, i, j, salt), Seeded.Unit(GrainSeed, i, j, salt + 1));

    static List<Plant> Plants(Land land)
    {
        var list = new List<Plant>();
        int n = land.size;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                if (land.h[k] <= 0.3f) continue;
                var kind = KindOf(land.zone[k]);
                if (kind == null) continue;
                var gr = Group.None;
                if (land.shore[k] < SaltEdge) gr = Group.Salt;
                else if (land.shore[k] >= InlandFrom && land.barrier[k] < WindwardBarrier) gr = Group.Windward;
                else if (land.shore[k] >= InlandFrom && land.barrier[k] > LeeBarrier) gr = Group.Lee;
                list.Add(new Plant { i = i, j = j, kind = kind.Value, ground = GroundAt(land.wet[k], land.shore[k], i, j, 11), group = gr });
            }
        return list;
    }

    static Color ColourOf(Plant p, FloraKind kind, bool trial) =>
        FloraTintTrial.Apply(FloraPalette.Of(kind).mid, kind, trial ? FloraTintTrial.Trial(p.ground) : FloraTintTrial.Today(p.ground));

    static Vector3 Lab(Color c)
    {
        float x = (0.4124f * c.r + 0.3576f * c.g + 0.1805f * c.b) / 0.95047f;
        float y = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        float z = (0.0193f * c.r + 0.1192f * c.g + 0.9505f * c.b) / 1.08883f;
        float F(float t) => t > 0.008856f ? Mathf.Pow(t, 1f / 3f) : 7.787f * t + 16f / 116f;
        float fx = F(x), fy = F(y), fz = F(z);
        return new Vector3(116f * fy - 16f, 500f * (fx - fy), 200f * (fy - fz));
    }

    static void HsvOf(Color linear, out float h, out float s, out float v) =>
        FloraPalette.Hsv(new Color(FloraPalette.Srgb(linear.r), FloraPalette.Srgb(linear.g), FloraPalette.Srgb(linear.b), 1f), out h, out s, out v);

    sealed class Stat
    {
        public readonly List<float> hue = new(), sat = new(), val = new();
        public readonly List<Vector3> lab = new();

        public void Add(Color c)
        {
            HsvOf(c, out float h, out float s, out float v);
            hue.Add(h);
            sat.Add(s);
            val.Add(v);
            lab.Add(Lab(c));
        }

        public static float Mean(List<float> x)
        {
            double s = 0;
            foreach (var v in x) s += v;
            return (float)(s / Math.Max(1, x.Count));
        }

        public static float Sd(List<float> x)
        {
            float m = Mean(x);
            double s = 0;
            foreach (var v in x) s += (v - m) * (v - m);
            return (float)Math.Sqrt(s / Math.Max(1, x.Count));
        }

        public Vector3 LabMean
        {
            get
            {
                var s = Vector3.zero;
                foreach (var v in lab) s += v;
                return s / Math.Max(1, lab.Count);
            }
        }

        public float Spread
        {
            get
            {
                var m = LabMean;
                double s = 0;
                foreach (var v in lab) s += (v - m).magnitude;
                return (float)(s / Math.Max(1, lab.Count));
            }
        }
    }

    static float Apart(List<float> a, List<float> b) => Mathf.Abs(Stat.Mean(a) - Stat.Mean(b)) / Mathf.Max(1e-4f, Mathf.Sqrt((Stat.Sd(a) * Stat.Sd(a) + Stat.Sd(b) * Stat.Sd(b)) * 0.5f));

    static void Report(string title, List<Plant> plants, Func<Plant, FloraKind> kindOf)
    {
        Console.WriteLine();
        Console.WriteLine($"== {title}");
        foreach (bool trial in new[] { false, true })
        {
            var stats = new Dictionary<Group, Stat> { [Group.Salt] = new(), [Group.Windward] = new(), [Group.Lee] = new() };
            var squares = new Dictionary<(Group, int, int), (Vector3 sum, int n, List<float> hue)>();
            foreach (var p in plants)
            {
                if (p.group == Group.None) continue;
                var c = ColourOf(p, kindOf(p), trial);
                stats[p.group].Add(c);
                var key = (p.group, (int)(p.i * Pixel / Square), (int)(p.j * Pixel / Square));
                squares.TryGetValue(key, out var sq);
                sq.hue ??= new List<float>();
                HsvOf(c, out float hh, out _, out _);
                sq.hue.Add(hh);
                squares[key] = (sq.sum + Lab(c), sq.n + 1, sq.hue);
            }
            Console.WriteLine(trial ? "trial rule (the ground):" : "today's rule (a hash of the place):");
            Console.WriteLine("  group       hue    sat    val    L*     a*     b*   spread(dE to own mean)");
            foreach (var kv in stats)
            {
                var s = kv.Value;
                var m = s.LabMean;
                Console.WriteLine($"  {kv.Key,-9} {Stat.Mean(s.hue),6:0.0} {Stat.Mean(s.sat),6:0.000} {Stat.Mean(s.val),6:0.000} {m.x,6:0.0} {m.y,6:0.0} {m.z,6:0.0}   {s.Spread:0.00}");
            }
            void Pair(Group a, Group b)
            {
                var sa = stats[a];
                var sb = stats[b];
                float de = (sa.LabMean - sb.LabMean).magnitude;
                float spread = (sa.Spread + sb.Spread) * 0.5f;
                var qa = new List<float>();
                var qb = new List<float>();
                var la = new List<float>();
                var lb = new List<float>();
                foreach (var q in squares)
                {
                    if (q.Value.n < 20) continue;
                    if (q.Key.Item1 == a) { qa.Add(Stat.Mean(q.Value.hue)); la.Add((q.Value.sum / q.Value.n).x); }
                    if (q.Key.Item1 == b) { qb.Add(Stat.Mean(q.Value.hue)); lb.Add((q.Value.sum / q.Value.n).x); }
                }
                Console.WriteLine($"  {a} vs {b}: dE of means {de:0.00}, against a plant's hash spread {spread:0.00} (ratio {de / Mathf.Max(spread, 1e-4f):0.00}); one plant: hue d' {Apart(sa.hue, sb.hue):0.00}, sat d' {Apart(sa.sat, sb.sat):0.00}, L* d' {Apart(sa.lab.ConvertAll(v => v.x), sb.lab.ConvertAll(v => v.x)):0.00}; {Square:0} m squares ({qa.Count} vs {qb.Count}): hue d' {Apart(qa, qb):0.00}, L* d' {Apart(la, lb):0.00}");
            }
            Pair(Group.Windward, Group.Lee);
            Pair(Group.Windward, Group.Salt);
            Pair(Group.Lee, Group.Salt);
        }
    }

    static void Recognisable(List<Plant> plants)
    {
        var used = new List<FloraKind>();
        foreach (var p in plants)
            if (!used.Contains(p.kind)) used.Add(p.kind);
        Console.WriteLine();
        Console.WriteLine($"== is a kind still its kind? the share of plants whose colour is nearer another used kind's mid green ({string.Join(", ", used)}) than its own");
        foreach (bool trial in new[] { false, true })
        {
            var wrong = new Dictionary<FloraKind, (int bad, int all)>();
            var into = new Dictionary<(FloraKind, FloraKind), int>();
            int clamped = 0;
            float greyMost = 0f;
            foreach (var p in plants)
            {
                var lab = Lab(ColourOf(p, p.kind, trial));
                var near = p.kind;
                float best = (Lab(FloraPalette.Of(p.kind).mid) - lab).magnitude;
                foreach (var k in used)
                {
                    float d = (Lab(FloraPalette.Of(k).mid) - lab).magnitude;
                    if (d < best)
                    {
                        best = d;
                        near = k;
                    }
                }
                if (near != p.kind)
                {
                    into.TryGetValue((p.kind, near), out int m);
                    into[(p.kind, near)] = m + 1;
                }
                wrong.TryGetValue(p.kind, out var w);
                wrong[p.kind] = (w.bad + (near != p.kind ? 1 : 0), w.all + 1);
                if (trial)
                {
                    var s = FloraTintTrial.Trial(p.ground);
                    if (s.clamped) clamped++;
                    greyMost = Mathf.Max(greyMost, s.grey);
                }
            }
            var line = new List<string>();
            int bad = 0;
            foreach (var kv in wrong)
            {
                line.Add($"{kv.Key} {100f * kv.Value.bad / kv.Value.all:0.0}%");
                bad += kv.Value.bad;
            }
            foreach (var kv in into)
                if (kv.Value * 20 > plants.Count / 100) line.Add($"{kv.Key.Item1} as {kv.Key.Item2} {kv.Value}");
            Console.WriteLine($"  {(trial ? "trial" : "today")}: all {100f * bad / plants.Count:0.0}%  ({string.Join(", ", line)})" + (trial ? $"; shares clamped at the range's ends {100f * clamped / plants.Count:0.0}%, the most greyed {greyMost:0.00}" : ""));
        }
    }

    static void Sun(Land land, List<Plant> plants)
    {
        Console.WriteLine();
        Console.WriteLine("== the sun on the slopes (Lambert, n.l, no shadows): the mean lit share windward against lee");
        int n = land.size;
        foreach (var (name, az, el) in new[] { ("morning, sun in the east 30 deg up", 90f, 30f), ("noon, 75 deg up from the north", 0f, 75f), ("evening, sun in the west 30 deg up", 270f, 30f) })
        {
            float a = az * Mathf.Deg2Rad, e = el * Mathf.Deg2Rad;
            var l = new Vector3(Mathf.Sin(a) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(a) * Mathf.Cos(e));
            double sw = 0, sl = 0;
            int nw = 0, nl = 0;
            foreach (var p in plants)
            {
                if (p.group != Group.Windward && p.group != Group.Lee) continue;
                int i = Mathf.Clamp(p.i, 1, n - 2), j = Mathf.Clamp(p.j, 1, n - 2);
                float dx = land.h[j * n + i + 1] - land.h[j * n + i - 1], dz = land.h[(j + 1) * n + i] - land.h[(j - 1) * n + i];
                var nn = new Vector3(-dx, 2f * Pixel, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(nn, l));
                if (p.group == Group.Windward) { sw += lit; nw++; } else { sl += lit; nl++; }
            }
            float mw = (float)(sw / Math.Max(nw, 1)), ml = (float)(sl / Math.Max(nl, 1));
            Console.WriteLine($"  {name}: windward {mw:0.000}, lee {ml:0.000}, lee/windward {ml / Mathf.Max(mw, 1e-4f):0.00}");
        }
    }

    static Vector3 Srgb(Color c) => new Vector3(FloraPalette.Srgb(c.r), FloraPalette.Srgb(c.g), FloraPalette.Srgb(c.b));

    static float Shade(float[] h, int n, int i, int j, float px)
    {
        i = Mathf.Clamp(i, 1, n - 2);
        j = Mathf.Clamp(j, 1, n - 2);
        float dx = h[j * n + i + 1] - h[j * n + i - 1], dz = h[(j + 1) * n + i] - h[(j - 1) * n + i];
        var nn = new Vector3(-dx, 2f * px, -dz).normalized;
        return Mathf.Clamp01(0.55f + 0.6f * Vector3.Dot(nn, new Vector3(-0.5f, 0.75f, 0.45f).normalized) - 0.3f);
    }

    static Color?[] Leaves(Land land, List<Plant> plants, bool trial, bool bush, int blur)
    {
        int n = land.size;
        var c = new Color?[n * n];
        foreach (var p in plants)
            c[p.j * n + p.i] = ColourOf(p, bush ? FloraKind.Bush : p.kind, trial);
        if (blur <= 0) return c;
        var far = new Color?[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                if (c[j * n + i] == null) continue;
                var sum = Vector3.zero;
                int count = 0;
                for (int dj = -blur; dj <= blur; dj++)
                    for (int di = -blur; di <= blur; di++)
                    {
                        int x = i + di, y = j + dj;
                        if (x < 0 || y < 0 || x >= n || y >= n || c[y * n + x] == null) continue;
                        var v = c[y * n + x].Value;
                        sum += new Vector3(v.r, v.g, v.b);
                        count++;
                    }
                far[j * n + i] = new Color(sum.x / count, sum.y / count, sum.z / count, 1f);
            }
        });
        return far;
    }

    static void Above(Land land, List<Plant> plants, string path, bool far)
    {
        int n = land.size;
        int i0 = n, i1 = 0, j0 = n, j1 = 0;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                if (land.h[j * n + i] > 0f)
                {
                    i0 = Math.Min(i0, i); i1 = Math.Max(i1, i); j0 = Math.Min(j0, j); j1 = Math.Max(j1, j);
                }
        int pad = 6;
        i0 = Math.Max(0, i0 - pad); j0 = Math.Max(0, j0 - pad); i1 = Math.Min(n - 1, i1 + pad); j1 = Math.Min(n - 1, j1 + pad);
        int w = i1 - i0 + 1, hgt = j1 - j0 + 1, gap = 8;
        int blur = Mathf.RoundToInt(12f / Pixel);
        var rows = far ? new[] { (true, 0), (true, blur) } : new[] { (false, 0) };
        var pic = new E1123Png(w * 2 + gap, hgt * rows.Length + gap * (rows.Length - 1));
        for (int y = 0; y < pic.height; y++)
            for (int x = 0; x < pic.width; x++) pic.Set(x, y, 1f, 1f, 1f);
        for (int row = 0; row < rows.Length; row++)
            for (int panel = 0; panel < 2; panel++)
            {
                var leaves = Leaves(land, plants, panel == 1, rows[row].Item1, rows[row].Item2);
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        int k = j * n + i;
                        int x = panel * (w + gap) + (i - i0), y = row * (hgt + gap) + hgt - 1 - (j - j0);
                        float hh = land.h[k];
                        if (hh <= 0f)
                        {
                            float deep = Mathf.Clamp01(-hh / 30f);
                            pic.Set(x, y, Mathf.Lerp(0.55f, 0.16f, deep), Mathf.Lerp(0.75f, 0.32f, deep), Mathf.Lerp(0.78f, 0.5f, deep));
                            continue;
                        }
                        float sh = Shade(land.h, n, i, j, Pixel);
                        int shown = (j & ~1) * n + (i & ~1);
                        if (leaves[shown] == null) shown = k;
                        if (leaves[shown] == null)
                        {
                            pic.Set(x, y, 0.62f * sh + 0.1f, 0.56f * sh + 0.1f, 0.46f * sh + 0.1f);
                            continue;
                        }
                        var c = Srgb(leaves[shown].Value);
                        float lit = rows[row].Item2 > 0 ? 1f : 0.8f + 0.25f * sh;
                        pic.Set(x, y, c.x * lit, c.y * lit, c.z * lit);
                    }
            }
        pic.Save(path);
        Console.WriteLine($"above: {path} ({pic.width} x {pic.height}, {Pixel} m a pixel; " + (far ? $"a bush everywhere, then averaged over {blur * 2 + 1} pixels as from afar" : "each zone's kind") + "; left today, right the trial)");
    }

    static void Strip(IslandPlan plan, GrownHome g, Land land, string path)
    {
        var up = g.weatherFrom.normalized;
        var side = new Vector2(-up.y, up.x);
        var mid = g.HighestAt;
        int w = (int)(StripHalfLong * 2f / StripPixel), band = (int)(StripHalfWide * 2f / StripPixel), prof = 130, gap = 6;
        int hgt = prof + 4 * (gap + band);
        var pic = new E1123Png(w, hgt);
        for (int y = 0; y < hgt; y++)
            for (int x = 0; x < w; x++) pic.Set(x, y, 1f, 1f, 1f);
        float top = g.Highest;
        for (int x = 0; x < w; x++)
        {
            var at = mid + up * (StripHalfLong - x * StripPixel);
            float hh = plan.Height(at);
            int sea = prof - 12;
            int ground = sea - Mathf.RoundToInt(Mathf.Max(hh, -10f) / (top * 1.08f) * (sea - 4));
            for (int y = 0; y < prof; y++)
            {
                if (y >= ground) pic.Set(x, y, 0.45f, 0.4f, 0.33f);
                else if (y >= sea) pic.Set(x, y, 0.3f, 0.5f, 0.7f);
                else pic.Set(x, y, 0.92f, 0.95f, 0.98f);
            }
        }
        int n = land.size;
        var hs = new float[w * band];
        var wets = new float[w * band];
        var zones = new GrownZone[w * band];
        Parallel.For(0, band, b =>
        {
            for (int x = 0; x < w; x++)
            {
                var at = mid + up * (StripHalfLong - x * StripPixel) + side * (StripHalfWide - b * StripPixel);
                int k = b * w + x;
                hs[k] = plan.Height(at);
                if (hs[k] <= 0f) continue;
                wets[k] = g.Wetness(at);
                zones[k] = g.Zone(at);
            }
        });
        for (int panel = 0; panel < 4; panel++)
        {
            int y0 = prof + gap + panel * (band + gap);
            bool bush = panel >= 2, trial = panel % 2 == 1;
            for (int b = 0; b < band; b++)
                for (int x = 0; x < w; x++)
                {
                    int k = b * w + x;
                    var at = mid + up * (StripHalfLong - x * StripPixel) + side * (StripHalfWide - b * StripPixel);
                    float hh = hs[k];
                    if (hh <= 0f)
                    {
                        pic.Set(x, y0 + b, 0.45f, 0.65f, 0.72f);
                        continue;
                    }
                    var cell = (at - land.corner) / Pixel;
                    int ci = Mathf.Clamp(Mathf.RoundToInt(cell.x), 0, n - 1), cj = Mathf.Clamp(Mathf.RoundToInt(cell.y), 0, n - 1);
                    float shore = land.shore[cj * n + ci];
                    int sx = x & ~1, sb = b & ~1, shown = sb * w + sx;
                    if (hs[shown] <= 0f) { sx = x; sb = b; shown = k; }
                    var kind = KindOf(zones[shown]);
                    bool grows = kind != null;
                    if (!grows)
                    {
                        pic.Set(x, y0 + b, 0.66f, 0.6f, 0.5f);
                        continue;
                    }
                    var p = new Plant { i = x, j = b, kind = kind.Value, ground = GroundAt(wets[shown], shore, sx, sb, 41) };
                    var c = Srgb(ColourOf(p, bush ? FloraKind.Bush : p.kind, trial));
                    pic.Set(x, y0 + b, c.x, c.y, c.z);
                }
        }
        pic.Save(path);
        Console.WriteLine($"strip: {path} ({w} x {hgt}, {StripPixel} m a pixel, the weather side on the left, through the summit at ({mid.x:0}, {mid.y:0}))");
    }
}
