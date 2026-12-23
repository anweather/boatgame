// E1157's console program: runs one bait school and a pack of jacks through four minutes of the world's clock under today's rules and under each round of the nearest-neighbour rules, measures how aligned, how milling, how spread and how deep the school is cruising and struck, times the neighbour search, and draws top and side views and the numbers over time.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class Program
{
    public const float Dt = 1f / 60f, Length = 240f;
    public const int Keep = 3;
    static readonly CultureInfo C = CultureInfo.InvariantCulture;
    static readonly StringBuilder said = new();

    public sealed class Run
    {
        public string name;
        public NeighbourRules rules;
        public bool herd;
        public readonly List<Vector3[]> bait = new(), baitGoing = new(), jacks = new();
        public readonly List<Vector3> middles = new();
        public readonly List<float> clock = new(), through = new(), hunterAway = new();
        public readonly List<bool> striking = new();
        public readonly List<Look> looks = new();
    }

    public struct Look
    {
        public float polar, mill, spread, gap, depth, top, groups, partners;
    }

    public static Shoal Bait() => new() { seed = 1157, kind = FishKind.Bait, home = new Vector3(0f, -4f, 0f), range = 30f, bed = -200f };

    public static Shoal Jacks() => new() { seed = 1158, kind = FishKind.Jack, home = new Vector3(25f, -6f, 0f), range = 50f, bed = -200f, every = 60f, strikeFor = 20f };

    public static Run Sail(string name, NeighbourRules rules, bool herd = false)
    {
        var run = new Run { name = name, rules = rules, herd = herd };
        var bait = Bait();
        var pack = Jacks();
        var near = new List<Shoal> { bait, pack };
        var school = new SchoolBodies(bait.kind.count);
        var hunters = new SchoolBodies(pack.kind.count);
        var trial = rules == null ? null : new NeighbourTrial(rules);
        var threats = new List<Vector3>();
        school.Place(bait.kind, bait.Middle(0.0));
        hunters.Place(pack.kind, pack.PackMiddle(0.0, near));
        float top = -0.45f, bottom = bait.bed + 0.4f;
        int steps = (int)(Length / Dt);
        for (int step = 0; step <= steps; step++)
        {
            double clock = step * Dt;
            var was = school.middle;
            school.middle = bait.Middle(clock);
            school.heading = Vector3.Lerp(school.heading, (school.middle - was) / Dt, 1f - Mathf.Exp(-Dt / 1.5f));
            hunters.middle = pack.PackMiddle(clock, near);
            bool strike = pack.Striking(clock, near, out float through, out _);
            threats.Clear();
            threats.AddRange(hunters.at);
            if (trial == null) OursTrial.Swim(school, bait.kind, top, bottom, threats, Dt);
            else trial.Swim(school, bait.kind, top, bottom, threats, Dt);
            var preyAt = Vector3.zero;
            foreach (var p in school.at) preyAt += p;
            preyAt /= school.at.Length;
            if (herd && strike && (hunters.middle - preyAt).magnitude < 12f) HerdTrial.Herd(hunters, pack.kind, preyAt, (float)clock, Dt);
            else OursTrial.Hunt(hunters, pack.kind, strike, Dt);
            if (step % Keep != 0) continue;
            run.bait.Add((Vector3[])school.at.Clone());
            run.baitGoing.Add((Vector3[])school.going.Clone());
            run.jacks.Add((Vector3[])hunters.at.Clone());
            run.middles.Add(school.middle);
            run.clock.Add((float)clock);
            run.striking.Add(strike);
            run.through.Add(strike ? through : -1f);
            run.looks.Add(Measure(school.at, school.going, top));
            var centre = Vector3.zero;
            foreach (var p in school.at) centre += p;
            centre /= school.at.Length;
            float away = float.MaxValue;
            foreach (var j in hunters.at) away = Mathf.Min(away, (j - centre).magnitude);
            run.hunterAway.Add(away);
        }
        return run;
    }

    public static Look Measure(Vector3[] at, Vector3[] going, float top)
    {
        int n = at.Length;
        var centre = Vector3.zero;
        var sumDir = Vector3.zero;
        foreach (var p in at) centre += p;
        centre /= n;
        float spin = 0f, spread = 0f, gap = 0f, high = 0f;
        for (int i = 0; i < n; i++)
        {
            var dir = going[i].normalized;
            sumDir += dir;
            var r = at[i] - centre;
            r.y = 0f;
            if (r.magnitude > 1e-3f) spin += Vector3.Cross(r.normalized, new Vector3(dir.x, 0f, dir.z)).y;
            spread += (at[i] - centre).sqrMagnitude;
            float nearest = float.MaxValue;
            for (int j = 0; j < n; j++) if (j != i) nearest = Mathf.Min(nearest, (at[j] - at[i]).magnitude);
            gap += nearest;
            if (at[i].y > top - 1f) high++;
        }
        var truth = new List<int>();
        float hits = 0f;
        for (int i = 0; i < n; i++)
        {
            NeighbourTrial.TrueNearest(at, i, 6, truth);
            for (int k = 1; k <= 5; k++) if (truth.Contains((i + k * 7) % n)) hits++;
        }
        return new Look
        {
            polar = sumDir.magnitude / n,
            mill = Mathf.Abs(spin) / n,
            spread = Mathf.Sqrt(spread / n),
            gap = gap / n,
            depth = -centre.y,
            top = high / n,
            groups = Groups(at, 1.2f),
            partners = hits / (5f * n),
        };
    }

    static int Groups(Vector3[] at, float link)
    {
        int n = at.Length, count = 0;
        var seen = new bool[n];
        var stack = new Stack<int>();
        for (int i = 0; i < n; i++)
        {
            if (seen[i]) continue;
            int size = 0;
            seen[i] = true;
            stack.Push(i);
            while (stack.Count > 0)
            {
                int a = stack.Pop();
                size++;
                for (int b = 0; b < n; b++)
                    if (!seen[b] && (at[a] - at[b]).sqrMagnitude < link * link)
                    {
                        seen[b] = true;
                        stack.Push(b);
                    }
            }
            if (size >= 5) count++;
        }
        return count;
    }

    static Look Mean(Run run, Func<int, bool> take)
    {
        var m = new Look();
        int c = 0;
        for (int i = 0; i < run.looks.Count; i++)
        {
            if (!take(i)) continue;
            var l = run.looks[i];
            m.polar += l.polar; m.mill += l.mill; m.spread += l.spread; m.gap += l.gap; m.depth += l.depth; m.top += l.top; m.groups += l.groups; m.partners += l.partners;
            c++;
        }
        if (c == 0) return m;
        m.polar /= c; m.mill /= c; m.spread /= c; m.gap /= c; m.depth /= c; m.top /= c; m.groups /= c; m.partners /= c;
        return m;
    }

    static bool Cruising(Run run, int i)
    {
        if (run.clock[i] < 20f || run.striking[i]) return false;
        for (int j = i; j >= 0 && run.clock[i] - run.clock[j] < 12f; j--) if (run.striking[j]) return false;
        return true;
    }

    static bool Struck(Run run, int i) => run.clock[i] >= 20f && run.hunterAway[i] < 5f;

    static bool Striking(Run run, int i) => run.clock[i] >= 20f && run.striking[i];

    static string Row(string what, Look l) =>
        string.Format(C, "  {0,-8} polar {1:0.00}  mill {2:0.00}  spread {3:0.00} m  gap {4:0.00} m  depth {5:0.00} m  near top {6,3:0}%  groups {7:0.0}  partners {8,3:0}%",
            what, l.polar, l.mill, l.spread, l.gap, l.depth, l.top * 100f, l.groups, l.partners * 100f);

    static void Say(string line)
    {
        Console.WriteLine(line);
        said.AppendLine(line);
    }

    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "cost")
        {
            BuiltCost();
            return;
        }
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1157-fish-school";
        Directory.CreateDirectory(folder);
        var runs = new List<Run> { Sail("ours", null) };
        foreach (var r in Rounds()) runs.Add(Sail(r.name, r));
        runs.Add(Sail("ours, herded", null, true));
        foreach (var r in Rounds()) if (r.name == Herded) runs.Add(Sail("round 6 (5, herded)", r, true));
        var strikes = new List<(float, float)>();
        var first = runs[0];
        for (int i = 0; i < first.clock.Count; i++)
            if (first.striking[i] && (i == 0 || !first.striking[i - 1])) strikes.Add((first.clock[i], 0f));
        Say($"bait school seed {Bait().seed}, 90 fish; a pack of 4 jacks striking every {Jacks().every:0} s for {Jacks().strikeFor:0} s; {Length:0} s at {1f / Dt:0} Hz");
        Say("strikes begin at " + string.Join(", ", strikes.ConvertAll(s => s.Item1.ToString("0.0", C))) + " s");
        Say("polar: how aligned (1 all one way); mill: how much the school circles its own middle (1 a ring);");
        Say("spread: RMS distance from the school's middle; gap: mean nearest neighbour; groups: clusters of 5+ fish linked within 1.2 m;");
        Say("partners: share of the five fish each one keeps apart from today that are among its six true nearest.");
        foreach (var run in runs)
        {
            Say($"{run.name}:");
            Say(Row("cruising", Mean(run, i => Cruising(run, i))));
            Say(Row("striking", Mean(run, i => Striking(run, i))));
            Say(Row("jack <5m", Mean(run, i => Struck(run, i))));
        }
        Say("");
        Cost();
        File.WriteAllText(Path.Combine(folder, "numbers.txt"), said.ToString());
        int cruise = Pick(first, i => Cruising(first, i) && first.clock[i] > 40f);
        int struck = Closest(first, 44f, 64f);
        var shown = new List<Run> { runs[0], runs.Find(r => r.name == Herded), runs.Find(r => r.name == "ours, herded"), runs[runs.Count - 1] };
        Views(shown, cruise, struck).Save(Path.Combine(folder, "cruise-and-struck.png"));
        Views(runs, cruise, struck).Save(Path.Combine(folder, "rounds.png"));
        Timeline(shown).Save(Path.Combine(folder, "over-time.png"));
        Film(shown, folder);
        Console.WriteLine($"views at {first.clock[cruise]:0.0} s (cruising) and {first.clock[struck]:0.0} s (struck)");
    }

    public const string Herded = "round 5";

    public static List<NeighbourRules> Rounds() => new()
    {
        new NeighbourRules { name = "round 1", rise = 0f, relay = 0f },
        new NeighbourRules { name = "round 2", rise = 1.2f, relay = 0f },
        new NeighbourRules { name = "round 3", rise = 1.2f, relay = 0.8f },
        new NeighbourRules { name = "round 4", rise = 1.2f, relay = 0.8f, ballAlign = 0.8f, ballCentre = 1.5f },
        new NeighbourRules { name = "round 5", rise = 1.2f, relay = 0.8f, ballAlign = 1f, ballCentre = 3f, ballPace = 1f, under = 1.5f },
        new NeighbourRules { name = "round 7", rise = 1.2f, relay = 0.8f, ballAlign = 1f, ballCentre = 3f, ballPace = 1f, under = 1.5f, refresh = 3 },
    };

    static int Closest(Run run, float from, float to)
    {
        int best = 0;
        float d = float.MaxValue;
        for (int i = 0; i < run.clock.Count; i++)
        {
            if (run.clock[i] < from || run.clock[i] > to) continue;
            var m = Vector3.zero;
            foreach (var j in run.jacks[i]) m += j;
            m /= run.jacks[i].Length;
            float e = (m - run.middles[i]).magnitude;
            if (e < d) { d = e; best = i; }
        }
        return best;
    }

    static int Pick(Run run, Func<int, bool> take)
    {
        for (int i = 0; i < run.clock.Count; i++) if (take(i)) return i;
        return 0;
    }

    static void Cost()
    {
        var bait = Bait();
        var school = new SchoolBodies(bait.kind.count);
        school.Place(bait.kind, bait.Middle(0.0));
        var threats = new List<Vector3>();
        var rules = Rounds()[Rounds().Count - 1];
        var trial = new NeighbourTrial(rules);
        for (int k = 0; k < 600; k++)
        {
            school.middle = bait.Middle(k * Dt);
            trial.Swim(school, bait.kind, -0.45f, -199.6f, threats, Dt);
        }
        var grid = new NeighbourGrid(6);
        double searchMs = Best(() =>
        {
            grid.Sort(school.at, bait.kind.apart * 2f);
            for (int i = 0; i < school.at.Length; i++) grid.Nearest(school.at, i, 6);
        });
        var at = (Vector3[])school.at.Clone();
        var going = (Vector3[])school.going.Clone();
        var every3 = new NeighbourTrial(Rounds().Find(r => r.refresh == 3));
        void Again()
        {
            Array.Copy(at, school.at, at.Length);
            Array.Copy(going, school.going, going.Length);
        }
        double trialMs = Best(() => trial.Swim(school, bait.kind, -0.45f, -199.6f, threats, Dt), Again);
        double thirdMs = Best(() => every3.Swim(school, bait.kind, -0.45f, -199.6f, threats, Dt), Again);
        var ours = new SchoolBodies(bait.kind.count);
        ours.Place(bait.kind, bait.Middle(0.0));
        double oursMs = Best(() => OursTrial.Swim(ours, bait.kind, -0.45f, -199.6f, threats, Dt));
        Say($"cost a school of 90 a frame, the process's own processor time, best of {Runs} runs of {Frames} frames, on this machine (.NET 8, cloud):");
        Say(string.Format(C, "  neighbour search alone {0:0.000} ms; the trial's whole step {1:0.000} ms; today's step {2:0.000} ms", searchMs, trialMs, oursMs));
        Say(string.Format(C, "  the trial's step finding a third of the fish's neighbours a frame (round 7) {0:0.000} ms", thirdMs));
        var (isles, schools, fish) = Crowd();
        Say(string.Format(C, "  the most prey Fish gives bodies at once (schools within 70 m of a view at a school's home), over the {0} islands within 4 km of home: {1} schools, {2} fish", isles, schools, fish));
        float share = fish / 90f;
        Say(string.Format(C, "  so there: search {0:0.000} ms, whole step {1:0.000} ms, a third a frame {2:0.000} ms (today's {3:0.000} ms)", searchMs * share, trialMs * share, thirdMs * share, oursMs * share));
    }

    static void BuiltCost()
    {
        var kinds = new[] { FishKind.Bait, FishKind.Bait, FishKind.Reef };
        var built = Array.ConvertAll(kinds, k => (school: new Schooling(k), at: new Vector3[k.count], going: new Vector3[k.count]));
        var trial = Array.ConvertAll(kinds, k => (kind: k, bodies: new SchoolBodies(k.count), rules: new NeighbourTrial(Rounds().Find(r => r.name == Herded))));
        var start = new Vector3(0f, -4f, 0f);
        foreach (var s in built) s.school.Place(s.at, s.going, start, Vector3.forward, 0f, -200f);
        foreach (var s in trial) s.bodies.Place(s.kind, start);
        var jacks = new List<Vector3>();
        int builtFrame = 0, trialFrame = 0;
        Vector3 Middle(int frame) => start + Vector3.right * (frame * 0.004f);
        void Jacks(Vector3 by, bool struck)
        {
            jacks.Clear();
            for (int i = 0; struck && i < 4; i++) jacks.Add(by + new Vector3(3f + i, -2f, 2f));
        }
        foreach (bool struck in new[] { false, true })
        {
            double builtMs = Best(() =>
            {
                Jacks(built[0].at[0], struck);
                foreach (var s in built) s.school.Swim(s.at, s.going, Middle(++builtFrame), 0f, -200f, jacks, false, default, Dt);
            });
            double trialMs = Best(() =>
            {
                Jacks(trial[0].bodies.at[0], struck);
                foreach (var s in trial)
                {
                    s.bodies.middle = Middle(++trialFrame);
                    s.rules.Swim(s.bodies, s.kind, -0.45f, -199.6f, jacks, Dt);
                }
            });
            Console.WriteLine(string.Format(C, "three schools, 216 fish, {0}: Schooling {1:0.000} ms a step, the trial {2:0.000} ms", struck ? "struck" : "calm", builtMs, trialMs));
        }
    }

    static (int, int, int) Crowd()
    {
        var home = IslandPlan.Home(1);
        var islands = new List<IslandPlan>();
        IslandPlan.Near(1, home.centre, 4000f, islands);
        int most = 0, fish = 0;
        foreach (var plan in islands)
        {
            var all = Shoal.Of(plan);
            foreach (var at in all)
            {
                int count = 0, f = 0;
                foreach (var s in all)
                    if (!s.kind.hunter && (new Vector2(s.home.x - at.home.x, s.home.z - at.home.z)).magnitude - s.range <= 70f) { count++; f += s.kind.count; }
                if (f > fish) { most = count; fish = f; }
            }
        }
        return (islands.Count, most, fish);
    }

    public const int Runs = 7, Frames = 4000;

    static double Best(Action act, Action again = null)
    {
        double best = double.MaxValue;
        var self = Process.GetCurrentProcess();
        for (int r = 0; r < Runs; r++)
        {
            again?.Invoke();
            self.Refresh();
            var before = self.TotalProcessorTime;
            for (int k = 0; k < Frames; k++) act();
            self.Refresh();
            best = Math.Min(best, (self.TotalProcessorTime - before).TotalMilliseconds / Frames);
        }
        return best;
    }

    const int PanelW = 330, PanelH = 260, Pad = 6;
    const float Scale = 18f;

    static E1157Png Views(List<Run> runs, int cruise, int struck)
    {
        var png = new E1157Png(Pad + 4 * (PanelW + Pad), Pad + runs.Count * (PanelH + Pad));
        Fill(png, 0, 0, png.width, png.height, 0.08f, 0.08f, 0.09f);
        for (int r = 0; r < runs.Count; r++)
        {
            int y = Pad + r * (PanelH + Pad);
            Panel(png, runs[r], cruise, Pad, y, false);
            Panel(png, runs[r], cruise, Pad + (PanelW + Pad), y, true);
            Panel(png, runs[r], struck, Pad + 2 * (PanelW + Pad), y, false);
            Panel(png, runs[r], struck, Pad + 3 * (PanelW + Pad), y, true);
        }
        return png;
    }

    static void Panel(E1157Png png, Run run, int frame, int x0, int y0, bool side)
    {
        var fish = run.bait[frame];
        var centre = Vector3.zero;
        foreach (var p in fish) centre += p;
        centre /= fish.Length;
        for (int y = 0; y < PanelH; y++)
            for (int x = 0; x < PanelW; x++)
            {
                float depth = side ? (y - 30f) / Scale : 0f;
                float k = side ? (y < 30 ? 0.0f : Mathf.Clamp01(depth / 10f)) : 0.5f;
                if (side && y < 30) png.Set(x0 + x, y0 + y, 0.55f, 0.66f, 0.74f);
                else png.Set(x0 + x, y0 + y, Mathf.Lerp(0.10f, 0.02f, k), Mathf.Lerp(0.36f, 0.12f, k), Mathf.Lerp(0.46f, 0.22f, k));
            }
        if (side) for (int x = 0; x < PanelW; x++) png.Set(x0 + x, y0 + 30, 0.85f, 0.92f, 0.95f);
        (int, int) To(Vector3 p)
        {
            float u = (p.x - centre.x) * Scale + PanelW / 2f;
            float v = side ? 30f - p.y * Scale : (p.z - centre.z) * Scale + PanelH / 2f;
            return ((int)u, (int)v);
        }
        void Clip(Vector3 a, Vector3 b, float cr, float cg, float cb, float alpha)
        {
            var (ax, ay) = To(a);
            var (bx, by) = To(b);
            Line(png, x0, y0, ax, ay, bx, by, cr, cg, cb, alpha);
        }
        int trail = (int)(2f / (Dt * Keep));
        for (int t = Math.Max(1, frame - trail); t <= frame; t++)
        {
            float fade = 0.25f * (t - frame + trail) / trail;
            for (int i = 0; i < fish.Length; i++) Clip(run.bait[t - 1][i], run.bait[t][i], 0.75f, 0.85f, 0.9f, fade);
            foreach (var j in new[] { 0, 1, 2, 3 }) Clip(run.jacks[t - 1][j], run.jacks[t][j], 0.95f, 0.35f, 0.25f, fade * 2f);
        }
        for (int i = 0; i < fish.Length; i++)
        {
            var d = run.baitGoing[frame][i].normalized * 0.2f;
            Clip(fish[i] - d, fish[i] + d, 0.95f, 0.97f, 1f, 1f);
        }
        foreach (var j in run.jacks[frame])
        {
            var (jx, jy) = To(j);
            for (int dy = -3; dy <= 3; dy++)
                for (int dx = -3; dx <= 3; dx++)
                    if (dx * dx + dy * dy <= 9 && jx + dx >= 0 && jy + dy >= 0 && jx + dx < PanelW && jy + dy < PanelH) png.Set(x0 + jx + dx, y0 + jy + dy, 0.95f, 0.3f, 0.2f);
        }
        var (mx, my) = To(run.middles[frame]);
        for (int k = -4; k <= 4; k++)
        {
            Put(png, x0, y0, mx + k, my, 1f, 0.85f, 0.2f);
            Put(png, x0, y0, mx, my + k, 1f, 0.85f, 0.2f);
        }
        Fill(png, x0, y0 + PanelH - 1, PanelW, 1, 0.08f, 0.08f, 0.09f);
        Fill(png, x0 + 8, y0 + PanelH - 12, (int)Scale, 2, 1f, 1f, 1f);
        png.Number(x0 + 8, y0 + PanelH - 24, 1, 2);
    }

    static void Put(E1157Png png, int x0, int y0, int x, int y, float r, float g, float b)
    {
        if (x < 0 || y < 0 || x >= PanelW || y >= PanelH) return;
        png.Set(x0 + x, y0 + y, r, g, b);
    }

    static void Line(E1157Png png, int x0, int y0, int ax, int ay, int bx, int by, float r, float g, float b, float alpha)
    {
        int steps = Math.Max(Math.Abs(bx - ax), Math.Abs(by - ay));
        if (steps > 200) return;
        for (int s = 0; s <= steps; s++)
        {
            int x = steps == 0 ? ax : ax + (bx - ax) * s / steps, y = steps == 0 ? ay : ay + (by - ay) * s / steps;
            if (x < 0 || y < 0 || x >= PanelW || y >= PanelH) continue;
            png.Blend(x0 + x, y0 + y, r, g, b, alpha);
        }
    }

    static void Fill(E1157Png png, int x, int y, int w, int h, float r, float g, float b)
    {
        for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) png.Set(x + i, y + j, r, g, b);
    }

    static readonly float[][] Colours =
    {
        new[] { 0.95f, 0.45f, 0.3f },
        new[] { 0.55f, 0.6f, 0.65f },
        new[] { 0.35f, 0.65f, 0.95f },
        new[] { 0.4f, 0.9f, 0.5f },
        new[] { 0.95f, 0.85f, 0.3f },
    };

    static E1157Png Timeline(List<Run> runs)
    {
        const int w = 1200, row = 170, gap = 14;
        var png = new E1157Png(w, gap + 4 * (row + gap));
        Fill(png, 0, 0, png.width, png.height, 0.97f, 0.97f, 0.96f);
        var first = runs[0];
        var rows = new (Func<Look, float> of, float most)[] { (l => l.polar, 1f), (l => l.mill, 1f), (l => l.spread, 6f), (l => l.depth, 8f) };
        for (int r = 0; r < rows.Length; r++)
        {
            int top = gap + r * (row + gap);
            for (int i = 0; i < first.clock.Count; i++)
                if (first.striking[i]) Fill(png, (int)(first.clock[i] / Length * w), top, 2, row, 0.98f, 0.86f, 0.82f);
            for (int k = 0; k <= 4; k++) Fill(png, 0, top + k * row / 4, w, 1, 0.85f, 0.85f, 0.85f);
            for (int q = 0; q < runs.Count; q++)
            {
                var c = Colours[q % Colours.Length];
                int px = -1, py = -1;
                for (int i = 0; i < runs[q].clock.Count; i++)
                {
                    int x = (int)(runs[q].clock[i] / Length * (w - 1));
                    int y = top + row - 1 - (int)(Mathf.Clamp01(rows[r].of(runs[q].looks[i]) / rows[r].most) * (row - 1));
                    if (px >= 0)
                    {
                        int steps = Math.Max(Math.Abs(x - px), Math.Abs(y - py));
                        for (int s = 0; s <= steps; s++)
                        {
                            int lx = steps == 0 ? x : px + (x - px) * s / steps, ly = steps == 0 ? y : py + (y - py) * s / steps;
                            png.Set(lx, ly, c[0] * 0.8f, c[1] * 0.8f, c[2] * 0.8f);
                            png.Set(lx, ly + 1, c[0] * 0.8f, c[1] * 0.8f, c[2] * 0.8f);
                        }
                    }
                    px = x;
                    py = y;
                }
            }
        }
        return png;
    }

    static void Film(List<Run> runs, string folder)
    {
        var first = runs[0];
        int from = Pick(first, i => first.clock[i] > 40f && first.striking[i]) - (int)(6f / (Dt * Keep));
        int to = from + (int)(30f / (Dt * Keep));
        string frames = Path.Combine(folder, "frames");
        Directory.CreateDirectory(frames);
        int n = 0;
        for (int f = Math.Max(1, from); f < to && f < first.clock.Count; f += 2)
        {
            var png = new E1157Png(Pad + 2 * (PanelW + Pad), Pad + runs.Count * (PanelH + Pad));
            Fill(png, 0, 0, png.width, png.height, first.striking[f] ? 0.35f : 0.08f, 0.08f, 0.09f);
            for (int r = 0; r < runs.Count; r++)
            {
                Panel(png, runs[r], f, Pad, Pad + r * (PanelH + Pad), false);
                Panel(png, runs[r], f, Pad + PanelW + Pad, Pad + r * (PanelH + Pad), true);
            }
            png.Save(Path.Combine(frames, $"f{n++:000}.png"));
        }
    }
}
