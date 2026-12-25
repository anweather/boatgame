// E1156's console program: swims schools of baitfish and reef fish past a swimmer, a pack of jacks and a shark through their strikes, under today's tail, the game's own FishFlick and a tail fitted to the fish's stride, measures beat, glide, slide and bend for each, and draws them from a swimmer's eye 3 m off.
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
    const float Dt = 1f / 60f, Length = 90f, From = 10f, Larger = 1.7f;
    static readonly string[] Tails = { "today", "flick", "fitted" };

    struct Frame
    {
        public Vector3 at, going;
        public float speed, turn;
        public float[] rate, strength, bend, beat;
    }

    sealed class Scene
    {
        public string name;
        public FishKind kind;
        public bool neighbours, swimmer, lurks;
        public Frame[][] frames;
        public bool[] striking;
        public Vector3[] middle;
    }

    static float Long(FishKind kind, int i) => kind.length * Larger * (0.85f + 0.3f * ((i * 37) % 10) / 10f);

    static Vector3 Diver(Shoal shoal, float t)
    {
        var home = shoal.Middle(50.0);
        return home + new Vector3(12f - 1.2f * Mathf.Clamp(t - 40f, 0f, 20f), 0f, 0f);
    }

    static void Swim(Scene s)
    {
        var kind = s.kind;
        var bait = new Shoal { seed = 1157, kind = kind.hunter ? FishKind.Bait : kind, home = new Vector3(0f, kind == FishKind.Reef ? -2f : -4f, 0f), range = kind == FishKind.Reef ? 7f : 16f, bed = kind == FishKind.Reef ? -4f : -30f };
        var pack = kind.hunter ? new Shoal { seed = 1158, kind = kind, home = new Vector3(25f, -5f, 0f), range = kind == FishKind.Shark ? 90f : 40f, bed = -30f, every = s.lurks ? 0f : 45f, strikeFor = kind == FishKind.Shark ? 30f : 20f } : null;
        var near = new List<Shoal> { bait };
        if (pack != null) near.Add(pack);
        int n = kind.count, steps = (int)(Length / Dt);
        var bodies = new SchoolBodies(n);
        bodies.Place(kind, pack != null ? pack.PackMiddle(0.0, near) : bait.Middle(0.0));
        var trial = s.neighbours ? new NeighbourTrial(new NeighbourRules { rise = 1.2f, relay = 0.8f, ballAlign = 1f, ballCentre = 3f, ballPace = 1f, under = 1.5f }) : null;
        var flicks = new FishFlick[n];
        var fitted = new FittedTrial[n];
        var beats = new float[n, 3];
        for (int i = 0; i < n; i++) for (int k = 0; k < 3; k++) beats[i, k] = i * 0.73f;
        var threats = new List<Vector3>();
        s.frames = new Frame[steps][];
        s.striking = new bool[steps];
        s.middle = new Vector3[steps];
        for (int step = 0; step < steps; step++)
        {
            float t = step * Dt;
            var was = (Vector3[])bodies.going.Clone();
            var old = bodies.middle;
            bodies.middle = pack != null ? pack.PackMiddle(t, near) : bait.Middle(t);
            bodies.heading = Vector3.Lerp(bodies.heading, (bodies.middle - old) / Dt, 1f - Mathf.Exp(-Dt / 1.5f));
            threats.Clear();
            if (s.swimmer && t > 40f && t < 60f) threats.Add(Diver(bait, t));
            s.striking[step] = pack != null && pack.Striking(t, near, out _, out _);
            if (pack != null) OursTrial.Hunt(bodies, kind, s.striking[step], Dt);
            else if (trial != null) trial.Swim(bodies, kind, -0.45f, bait.bed + 0.4f, threats, Dt);
            else SwimmerTrial.Swim(bodies, kind, -0.45f, bait.bed + 0.4f, threats, Dt);
            s.middle[step] = bodies.middle;
            var row = s.frames[step] = new Frame[n];
            for (int i = 0; i < n; i++)
            {
                var v = bodies.going[i];
                float speed = v.magnitude, length = Long(kind, i);
                float a = kind.hunter ? 3f + 7f * speed / kind.cruise : 5f + 9f * speed / kind.cruise;
                float b = flicks[i].Step(was[i], v, kind.cruise, Dt), c = fitted[i].Step(was[i], v, kind.cruise, length, Dt);
                beats[i, 0] += a * Dt; beats[i, 1] += b * Dt; beats[i, 2] += c * Dt;
                row[i] = new Frame
                {
                    at = bodies.at[i], going = v, speed = speed, turn = flicks[i].turn,
                    rate = new[] { a, b, c },
                    strength = new[] { Mathf.Clamp(0.5f + speed / kind.cruise * 0.5f, 0.5f, 1.6f), flicks[i].strength, fitted[i].flick.strength },
                    bend = new[] { 0f, Mathf.Clamp(flicks[i].turn * 0.25f, -0.6f, 0.6f), fitted[i].bend },
                    beat = new[] { beats[i, 0], beats[i, 1], beats[i, 2] },
                };
            }
        }
    }

    static float Median(IEnumerable<float> of)
    {
        var l = of.ToArray();
        if (l.Length == 0) return float.NaN;
        Array.Sort(l);
        return l[l.Length / 2];
    }

    static string Measure(Scene s)
    {
        var o = new StringBuilder();
        var kind = s.kind;
        var all = new List<(Frame f, int i, int step)>();
        for (int step = (int)(From / Dt); step < s.frames.Length; step += 3)
            for (int i = 0; i < kind.count; i++) all.Add((s.frames[step][i], i, step));
        float over = all.Count(x => x.f.speed >= 1.3f * kind.cruise) / (float)all.Count, under = all.Count(x => x.f.speed < kind.cruise) / (float)all.Count;
        o.AppendLine(FormattableString.Invariant($"## {s.name}: speed over cruise, median {Median(all.Select(x => x.f.speed / kind.cruise)):0.00}; at or over 1.3 x cruise {100 * over:0}% of the time, under cruise {100 * under:0}%; drawn lengths a second, median {Median(all.Select(x => x.f.speed / Long(kind, x.i))):0.0}"));
        for (int k = 0; k < 3; k++)
        {
            int tail = k;
            var racing = all.Where(x => x.f.speed >= 1.3f * kind.cruise).ToList();
            int gliding = racing.Count(x => x.f.strength[tail] < 0.5f || x.f.rate[tail] < 5f && x.f.rate[tail] < 0.5f * x.f.speed * 2f * Mathf.PI / (0.7f * Long(kind, x.i)));
            float glide = all.Count(x => x.f.strength[tail] < 0.5f) / (float)all.Count;
            float mr = all.Average(x => x.f.rate[tail]), ms = all.Average(x => x.f.speed);
            float cov = all.Average(x => (x.f.rate[tail] - mr) * (x.f.speed - ms)), vr = all.Average(x => (x.f.rate[tail] - mr) * (x.f.rate[tail] - mr)), vs = all.Average(x => (x.f.speed - ms) * (x.f.speed - ms));
            int bouts = 0;
            for (int i = 0; i < kind.count; i++)
            {
                bool hard = false;
                for (int step = (int)(From / Dt); step < s.frames.Length; step++)
                {
                    float g = s.frames[step][i].strength[k];
                    if (!hard && g > 0.8f) { hard = true; bouts++; }
                    else if (hard && g < 0.5f) hard = false;
                }
            }
            float minutes = kind.count * (Length - From) / 60f;
            float stride = Median(all.Select(x => x.f.speed * 2f * Mathf.PI / x.f.rate[tail] / Long(kind, x.i)));
            var turning = all.Where(x => Mathf.Abs(x.f.turn) > 0.5f).ToList();
            float bent = turning.Count == 0 ? float.NaN : Median(turning.Select(x => x.f.bend[tail] / FittedTrial.Along(x.f.turn, x.f.speed, Long(kind, x.i))));
            o.AppendLine(FormattableString.Invariant($"{Tails[k],-7} beat {Median(all.Select(x => x.f.rate[tail])),5:0.0} rad/s | gliding {100 * glide,3:0}% of the time, {bouts / minutes,5:0.0} bouts a fish a minute | racing but not beating {gliding} of {racing.Count} | lengths swum a beat {stride:0.00} | beat against speed r {cov / Mathf.Sqrt(Mathf.Max(vr * vs, 1e-9f)):0.00} | bend drawn / bend swum {bent:0.0}"));
        }
        return o.ToString();
    }

    static FishPng View(Scene s, int step, int tail, int wide, int high, float off, float lines)
    {
        var row = s.frames[step];
        var middle = Vector3.zero;
        var heading = Vector3.zero;
        foreach (var f in row) { middle += f.at / row.Length; heading += f.going / row.Length; }
        if (row.Length == 1) heading = row[0].going;
        var side = s.kind.hunter ? Vector3.Cross(Vector3.up, heading).normalized * off : new Vector3(0f, 0f, -off);
        var eye = middle + side + Vector3.up * ((s.kind.hunter ? 0.7f : 0.25f) * off);
        var on = new FishCanvas(wide, high, eye, middle, lines, SeenUnderWater.Behind);
        var solid = new FishSolid(s.kind, false);
        var lit = SeenUnderWater.From(eye);
        for (int i = 0; i < row.Length; i++)
            solid.Draw(on, row[i].at, row[i].going, Long(s.kind, i), new FishPose { beat = row[i].beat[tail], strength = row[i].strength[tail], bend = row[i].bend[tail] }, lit);
        return on.Picture();
    }

    static void Sheet(string path, Scene s, float[] times, float off, int wide, int high)
    {
        var sheet = new FishPng(wide * times.Length + 4 * (times.Length - 1), high * 3 + 8);
        Parallel.For(0, times.Length * 3, k =>
        {
            int c = k % times.Length, r = k / times.Length;
            var p = View(s, (int)(times[c] / Dt), r, wide, high, off, 1080f);
            lock (sheet) sheet.Paste(p, 0, 0, wide, high, c * (wide + 4), r * (high + 4), 1);
        });
        sheet.Save(path);
    }

    static float Tightest(Scene s, float least)
    {
        int best = 0;
        float most = 0f;
        for (int step = (int)(From / Dt); step < s.frames.Length; step++)
        {
            float t = s.frames[step][0].speed > least ? Mathf.Abs(s.frames[step][0].turn) : 0f;
            if (t > most) { most = t; best = step; }
        }
        return best * Dt;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(folder);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var scenes = new[]
        {
            new Scene { name = "baitfish", kind = FishKind.Bait, swimmer = true },
            new Scene { name = "baitfish schooling by their neighbours (#1157)", kind = FishKind.Bait, swimmer = true, neighbours = true },
            new Scene { name = "reef fish", kind = FishKind.Reef, swimmer = true },
            new Scene { name = "jacks", kind = FishKind.Jack },
            new Scene { name = "shark, given bait to strike", kind = FishKind.Shark },
            new Scene { name = "shark, lurking as it always does today", kind = FishKind.Shark, lurks = true },
        };
        Parallel.ForEach(scenes, Swim);
        var o = new StringBuilder();
        foreach (var s in scenes) o.AppendLine(Measure(s));
        int strikes = Array.FindIndex(scenes[4].striking, (int)(From / Dt), x => x);
        o.AppendLine(FormattableString.Invariant($"The shark strikes from {strikes * Dt:0.0} s; its tightest turn at over 2 m/s is at {Tightest(scenes[4], 2f):0.0} s; at {Tightest(scenes[4], 0f):0.0} s it turns at {Mathf.Abs(scenes[4].frames[(int)(Tightest(scenes[4], 0f) / Dt)][0].turn):0.0} rad/s at {scenes[4].frames[(int)(Tightest(scenes[4], 0f) / Dt)][0].speed:0.00} m/s."));
        File.WriteAllText(Path.Combine(folder, "numbers.txt"), o.ToString());
        Console.Write(o);
        float mid = strikes * Dt;
        Sheet(Path.Combine(folder, "baitfish.png"), scenes[0], new[] { 30f, 47f, 49f, 51f }, 3f, 480, 360);
        Sheet(Path.Combine(folder, "shark.png"), scenes[4], new[] { mid - 3f, mid + 3f, mid + 4f, Tightest(scenes[4], 2f) }, 7f, 480, 300);
        if (args.Length < 2) return;
        string film = args[1];
        Directory.CreateDirectory(film);
        int frames = 240;
        Parallel.For(0, frames * 2, k =>
        {
            int f = k % frames;
            bool shark = k >= frames;
            var s = scenes[shark ? 4 : 0];
            float t = (shark ? mid - 3f : 43f) + f / 30f;
            var both = new FishPng(420 * 3 + 8, 300);
            for (int tail = 0; tail < 3; tail++) both.Paste(View(s, (int)(t / Dt), tail, 420, 300, shark ? 7f : 3f, 1080f), 0, 0, 420, 300, tail * 424, 0, 1);
            both.Save(Path.Combine(film, (shark ? "shark-" : "baitfish-") + f.ToString("000") + ".png"));
        });
    }
}
