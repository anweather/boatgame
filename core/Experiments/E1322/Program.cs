// E1322's console program: whether any of today's sharks ever hunts, how often a fin would show if they did, how much of the fin the game's own waves leave to be seen from the raft and the ship at 30, 60 and 100 m, and pictures of it at noon and in low sun.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const float Size = 2.4f * 1.7f * 0.85f, FinTop = 0.29f * Size - FinTrial.Axis, RaftDeck = 0.3f, Lines = 1080f;
    static readonly float ShipEye = ShipPlan.HelmEye.y - ShipPlan.Waterline, RaftEye = RaftDeck + 1.62f;
    static readonly float[] Offs = { 30f, 60f, 100f };

    static string Census()
    {
        var o = new StringBuilder();
        var found = new List<IslandPlan>();
        var near = new List<Shoal>();
        var had = new HashSet<(int, int)>();
        int sharks = 0, strikes = 0, packs = 0, packStrikes = 0, withBait = 0;
        var gaps = new List<float>();
        var shares = new List<float>();
        var waits = new List<float>();
        var starts = new List<float>();
        foreach (int world in new[] { 1, 2, 3 })
            for (int i = -3; i <= 3; i++)
                for (int j = -3; j <= 3; j++)
                {
                    IslandPlan.Near(world, new Vector2(i * 8000f, j * 8000f), 5700f, found);
                    foreach (var plan in found.ToArray())
                    {
                        if (!had.Add((world, plan.seed))) continue;
                        var all = Shoal.Of(plan);
                        foreach (var s in all)
                        {
                            if (!s.kind.hunter) continue;
                            bool shark = s.kind == FishKind.Shark;
                            Shoal.Near(world, new Vector2(s.home.x, s.home.z), 70f, near, new List<IslandPlan>());
                            bool ever = false;
                            for (double t = 0; t < 240 && !ever; t += 1) ever = s.Striking(t, near, out _, out _);
                            if (!shark) { packs++; if (ever) packStrikes++; continue; }
                            sharks++;
                            if (ever) strikes++;
                            gaps.Add(all.Where(q => !q.kind.hunter).Select(q => (q.home - s.home).magnitude).DefaultIfEmpty(9999f).Min());
                            var bait = all.Where(q => q.kind == FishKind.Bait).OrderBy(q => (q.home - s.home).magnitude).FirstOrDefault();
                            if (bait == null) continue;
                            withBait++;
                            var moved = FinTrial.MovedBeside(s, bait, plan.centre);
                            var both = new List<Shoal> { bait, moved };
                            int up = 0;
                            float wait = 0f, longest = 0f;
                            int shows = 0;
                            bool was = false;
                            const int Seconds = 3600;
                            for (int t = 0; t < Seconds; t++)
                            {
                                bool now = FinTrial.Up(moved, bait, both, t);
                                if (now) { up++; wait = 0f; if (!was) shows++; }
                                else longest = Mathf.Max(longest, ++wait);
                                was = now;
                            }
                            shares.Add(up / (float)Seconds);
                            waits.Add(longest);
                            starts.Add(shows / 6f);
                        }
                    }
                }
        gaps.Sort(); shares.Sort(); waits.Sort(); starts.Sort();
        float Mid(List<float> l) => l[l.Count / 2];
        o.AppendLine(FormattableString.Invariant($"{had.Count} islands of three worlds. Sharks {sharks}: {strikes} ever strike (nearest prey {gaps[0]:0} m off at best, median {Mid(gaps):0} m; it looks within 30 m). Jack packs, the same test: {packStrikes} of {packs} strike."));
        o.AppendLine(FormattableString.Invariant($"With the shark's home moved {FinTrial.Beside:0} m outside its island's nearest bait school ({withBait} sharks have one): fin up {100f * Mid(shares):0}% of the time (least {100f * shares[0]:0}%, most {100f * shares[^1]:0}%), shown {Mid(starts):0.0} times in ten minutes, longest wait in an hour {Mid(waits):0} s (worst {waits[^1]:0} s)."));
        return o.ToString();
    }

    static SeaWaves Sea(float wind)
    {
        var sea = new SeaWaves();
        sea.Build(1, SeaWeather.OfWind(wind));
        return sea;
    }

    static float Pixels(float metres, float off) => metres * Lines / (2f * off * Mathf.Tan(30f * Mathf.Deg2Rad));

    static string Seen()
    {
        var o = new StringBuilder();
        o.AppendLine(FormattableString.Invariant($"The fin stands {FinTop:0.00} m out of the water over a shark {Size:0.0} m long whose axis is {FinTrial.Axis:0.00} m down. Eyes over the water: raft {RaftEye:0.00} m, ship's wheel {ShipEye:0.00} m. The share of the time at least 3 px of the fin's height shows on a 1080 line screen, the mean height then, and the longest time hidden, over 4 ways and 4 minutes each:"));
        var jobs = (from wind in new[] { 1f, 2f, 3f } from off in Offs select (wind, off)).ToArray();
        var lines = new string[jobs.Length];
        Parallel.For(0, jobs.Length, k =>
        {
            var (wind, off) = jobs[k];
            var sea = Sea(wind);
            int n = (int)off + 1;
            const float Every = 0.4f;
            var seen = new int[3];
            var tall = new float[3];
            var hidden = new float[3];
            int all = 0;
            var h = new float[n];
            for (int way = 0; way < 4; way++)
            {
                float a = way * Mathf.PI * 0.5f + 0.4f;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var run = new float[3];
                for (float t = 0f; t < 240f; t += Every)
                {
                    sea.Advance(1000.0 + t);
                    for (int i = 0; i < n; i++) h[i] = sea.Sample(dir * i, 2).height;
                    all++;
                    for (int v = 0; v < 3; v++)
                    {
                        float eye = v == 1 ? ShipEye + 0.3f * h[0] : RaftEye + h[0], foot = h[n - 1], tip = v == 2 ? FinTop : foot + FinTop, steep = -99f;
                        for (int i = 1; i < n - 1; i++) steep = Mathf.Max(steep, (h[i] - eye) / i);
                        float shows = tip - Mathf.Max(foot, eye + steep * off), px = Pixels(Mathf.Max(shows, 0f), off);
                        if (px >= 3f) { seen[v]++; tall[v] += px; run[v] = 0f; }
                        else hidden[v] = Mathf.Max(hidden[v], run[v] += Every);
                    }
                }
            }
            var who = new[] { "raft", "ship", "raft, the shark kept level instead of riding the waves" };
            lines[k] = FormattableString.Invariant($"{SeaWeather.OfWind(wind).Name,-6} {off,3:0} m (sea {sea.SignificantHeight:0.0} m)") + string.Concat(Enumerable.Range(0, 3).Select(v => FormattableString.Invariant($" | {who[v]}: {100f * seen[v] / all:0}% at {(seen[v] == 0 ? 0f : tall[v] / seen[v]):0.0} px, hidden {hidden[v]:0.0} s")));
        });
        foreach (var l in lines) o.AppendLine(l);
        o.AppendLine(FormattableString.Invariant($"A splash 2 m high at the strike: {Pixels(2f, 30f):0}, {Pixels(2f, 60f):0} and {Pixels(2f, 100f):0} px. The fin's base is {0.26f * Size:0.0} m: {Pixels(0.26f * Size * 0.6f, 30f):0}, {Pixels(0.26f * Size * 0.6f, 60f):0} and {Pixels(0.26f * Size * 0.6f, 100f):0} px across at the water. A shark lurking goes 1.65 m/s; a crest 13, 26 and 48 m long goes {Mathf.Sqrt(9.81f * 13f / 6.283f):0.0}, {Mathf.Sqrt(9.81f * 26f / 6.283f):0.0} and {Mathf.Sqrt(9.81f * 48f / 6.283f):0.0} m/s."));
        return o.ToString();
    }

    static FishPng Picture(float wind, float off, float over, bool evening, bool slaps, int wide, int high)
    {
        var sea = Sea(wind);
        sea.Advance(1004.0);
        const int Across = 420, Along = 460;
        var dir = new Vector2(0f, 1f);
        float h0 = sea.Sample(Vector2.zero).height;
        var eye = new Vector3(0f, over + h0 * (over > 4f ? 0.3f : 1f), 0f);
        var finXz = dir * off;
        float foot = sea.Sample(finXz).height;
        var sun = evening ? new Vector3(0.25f, 0.13f, 0.96f).normalized : new Vector3(0.3f, 0.9f, 0.3f).normalized;
        var glow = evening ? new Color(1f, 0.55f, 0.25f) : new Color(1f, 0.97f, 0.9f);
        Color Sky(Vector3 d)
        {
            float up = Mathf.Clamp01(d.y);
            var low = evening ? new Color(0.75f, 0.42f, 0.24f) : new Color(0.55f, 0.68f, 0.8f);
            var top = evening ? new Color(0.12f, 0.2f, 0.36f) : new Color(0.12f, 0.28f, 0.6f);
            var c = Color.Lerp(low, top, Mathf.Pow(up, 0.5f));
            float bright = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, sun)), 400f) * 6f;
            return new Color(c.r + glow.r * bright, c.g + glow.g * bright, c.b + glow.b * bright);
        }
        var on = new FishCanvas(wide, high, eye, new Vector3(finXz.x, foot + 0.2f, finXz.y), Lines, Sky);
        var at = new Vector3[Across * Along];
        float half = Mathf.Atan(wide * 0.5f / (Lines / (2f * Mathf.Tan(30f * Mathf.Deg2Rad)))) * 1.1f;
        for (int r = 0; r < Along; r++)
            for (int c = 0; c < Across; c++)
            {
                float d = 6f * Mathf.Pow(150f, r / (Along - 1f)), a = Mathf.Lerp(-half, half, c / (Across - 1f));
                var xz = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * d;
                at[r * Across + c] = new Vector3(xz.x, sea.Sample(xz, 3).height, xz.y);
            }
        var paint = new Color[at.Length];
        for (int r = 0; r < Along; r++)
            for (int c = 0; c < Across; c++)
            {
                Vector3 e = at[r * Across + Mathf.Min(c + 1, Across - 1)] - at[r * Across + Mathf.Max(c - 1, 0)], f = at[Mathf.Min(r + 1, Along - 1) * Across + c] - at[Mathf.Max(r - 1, 0) * Across + c];
                var n = Vector3.Cross(f, e).normalized;
                if (n.y < 0f) n = -n;
                var look = (at[r * Across + c] - eye).normalized;
                float facing = Mathf.Clamp01(-Vector3.Dot(look, n)), mirror = 0.02f + 0.98f * Mathf.Pow(1f - facing, 5f);
                var bounced = look + n * (2f * facing);
                bounced.y = Mathf.Abs(bounced.y);
                paint[r * Across + c] = Color.Lerp(evening ? new Color(0.008f, 0.03f, 0.05f) : new Color(0.012f, 0.07f, 0.11f), Sky(bounced), mirror);
            }
        for (int r = 0; r < Along - 1; r++)
            for (int c = 0; c < Across - 1; c++)
            {
                int k = r * Across + c;
                on.Face(at[k], at[k + 1], at[k + Across], paint[k], paint[k + 1], paint[k + Across]);
                on.Face(at[k + 1], at[k + Across + 1], at[k + Across], paint[k + 1], paint[k + Across + 1], paint[k + Across]);
            }
        var shade = evening ? 0.35f : 0.8f;
        new FishSolid(FishKind.Shark, false).Draw(on, new Vector3(finXz.x, foot - FinTrial.Axis, finXz.y), new Vector3(1f, 0f, 0.15f), Size, new FishPose { beat = 0.5f, strength = 0.7f }, (_, c) => c * shade);
        if (slaps)
            for (int i = 0; i < 160; i++)
            {
                float a = i * 2.39996f, up = 2f * Mathf.Sqrt(Seeded.Shoal(i, 2)), out_ = 0.35f * up + 0.5f * Seeded.Shoal(i, 3), s = 0.05f + 0.08f * Seeded.Shoal(i, 4);
                var p = new Vector3(finXz.x - 1.5f + Mathf.Cos(a) * out_, foot + up, finXz.y + Mathf.Sin(a) * out_);
                on.Face(p + new Vector3(-s, -s, 0f), p + new Vector3(s, -s, 0f), p + new Vector3(0f, s, 0f), new Color(0.85f, 0.88f, 0.9f) * shade);
            }
        return on.Picture();
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(folder);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var census = Task.Run(Census);
        const int W = 260, H = 110;
        var rows = new (float wind, float over, bool evening, bool slaps)[] { (2f, RaftEye, false, false), (2f, RaftEye, true, false), (3f, RaftEye, false, false), (2f, ShipEye, false, false), (3f, ShipEye, false, false), (3f, ShipEye, false, true) };
        var sheet = new FishPng((W * 3 + 8) * 2, rows.Length * (H * 2 + 6));
        Parallel.For(0, rows.Length * 3, k =>
        {
            int c = k % 3, r = k / 3;
            var p = Picture(rows[r].wind, Offs[c], rows[r].over, rows[r].evening, rows[r].slaps, W, H);
            lock (sheet) sheet.Paste(p, 0, 0, W, H, c * (W * 2 + 8), r * (H * 2 + 6), 2);
        });
        sheet.Save(Path.Combine(folder, "fin.png"));
        string said = census.Result + "\n" + Seen();
        File.WriteAllText(Path.Combine(folder, "numbers.txt"), said);
        Console.Write(said);
    }
}
