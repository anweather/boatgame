// #1287: would a broken mast hanging over the side by its lines give the crew a first job? The raft, the dugout and the ship sailed in the core at a fresh and a strong wind (and a gale if asked), across the wind and before it, their masts broken, then a minute with nothing in the water (as now) and with the trial's wreck (WreckTrial) on its line, its sail trailing limp or dragging: how far she turns, how much she slows, how hard and how often it knocks. Usage: dotnet run -c Release --project core/Experiments/E1287 -- <out folder> [raft|canoe|ship] [winds 0,1,2] [crew 0,1,2]; it writes numbers-<boat>.txt and tracks-<boat>.png.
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
    const float Dt = CoreBody.PhysicsStep, After = 60f, Late = 20f, Reefed = 0.3f;

    static float BeforeOf(int boat) => boat == 3 ? 60f : 20f;
    const int Starts = 2;
    static readonly (string name, float wind)[] Winds = { ("fresh", 2f), ("strong", 3f), ("gale", 4f) };
    static readonly (string name, float off)[] Ways = { ("across", 90f), ("before", 180f) };
    static readonly (string name, float share)[] Wrecks = { ("as now", -1f), ("limp", 0.02f), ("dragging", 0.1f) };
    static readonly string[] Acts = { "helm let go", "helm held", "rowed" };

    sealed class Run
    {
        public float[] turned = new float[3];
        public float speed, off, heel, mean, most, touching, knocks, hard, energy, first = -1f;
        public bool over, lost;
        public List<(Vector2 at, float yaw, Vector2 foot, Vector2 top)> track = new();
    }

    static Run Sailed(int boat, int wind, int way, int wreck, int act, int start)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = Winds[wind].wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var sea = new OpenSea(waves) { strength = w.windStrength };
        float Before = BeforeOf(boat), want = 180f - Ways[way].off;
        var b = QuickRun.SeaBoat(boat, sea, want);
        b.time = QuickRun.TourClock + start * 60f;
        b.wind = w.Wind;
        b.step.MastStrength = 1e12f;
        b.step.SetAll(boat != 3 && Ways[way].off < 120f && wind > 0 ? Reefed : 1f);
        b.LayOnSea();
        var r = new Run();
        WreckTrial hung = null;
        float half = b.design.beam * 0.5f, halfLong = b.design.WaterlineLength * 0.5f, broke = 0f;
        Vector3 from = Vector3.zero;
        double pulls = 0;
        int steps = Mathf.RoundToInt((Before + After) / Dt), at = Mathf.RoundToInt(Before / Dt), late = Mathf.RoundToInt((Before + Late) / Dt);
        for (int i = 0; i < steps; i++)
        {
            float since = (i - at) * Dt, error = Mathf.DeltaAngle(b.Yaw, want), yawRate = b.body.angularVelocity.y * Mathf.Rad2Deg;
            bool held = i < at || act > 0;
            b.steer = held ? Mathf.Clamp(error / 25f - yawRate / 40f, -1f, 1f) : 0f;
            b.row = i >= at && act == 2 ? 1f : 0f;
            b.bailing = b.step.Bilge.Fill > 0.01f ? 2 : 0;
            foreach (var s in b.step.Sails) s.sheet = Mathf.MoveTowards(s.sheet, s.BestSheet(), 40f * Dt);
            if (i == at)
            {
                b.step.BreakMast();
                broke = b.Yaw;
                float lee = Vector3.Dot(w.Wind, b.body.Right);
                if (Wrecks[wreck].share >= 0f) hung = new WreckTrial(WreckTrial.Of(b.design), Wrecks[wreck].share, b.body, lee >= 0f ? 1f : -1f);
            }
            hung?.Step(b.body, half, halfLong, waves, Dt);
            if (hung != null) pulls += hung.pull * Dt;
            b.Tick(Dt);
            if (i < at)
            {
                r.lost |= b.body.Up.y < 0.17f;
                continue;
            }
            r.heel = Mathf.Max(r.heel, b.Heel);
            r.over |= b.body.Up.y < 0.17f;
            float turned = Mathf.DeltaAngle(broke, b.Yaw);
            if (since <= 10f) r.turned[0] = turned;
            if (since <= 30f) r.turned[1] = turned;
            if (since <= 60f) r.turned[2] = turned;
            if (i == late) from = b.body.position;
            if (i >= late) r.off += Mathf.Abs(error) * Dt / (After - Late);
            if (i % 400 == 0)
            {
                Vector2 P(Vector3 v) => new(v.x, v.z);
                r.track.Add((P(b.body.position), b.Yaw, hung == null ? Vector2.zero : P(hung.Foot), hung == null ? Vector2.zero : P(hung.centre + hung.Lies * (hung.rig.length * 0.5f))));
            }
        }
        var gone = b.body.position - from;
        r.speed = new Vector2(gone.x, gone.z).magnitude / (After - Late);
        if (hung == null) return r;
        r.mean = (float)(pulls / After);
        r.most = hung.mostPull;
        r.touching = hung.touching / After;
        r.knocks = hung.knocks.Count / (After / 60f);
        r.hard = hung.knocks.Count == 0 ? 0f : hung.knocks.Max(k => k.speed);
        r.energy = hung.knocks.Count == 0 ? 0f : hung.knocks.Max(k => k.energy);
        r.first = hung.knocks.Count == 0 ? -1f : hung.knocks[0].at;
        return r;
    }

    static float Towed(BoatDesign d, float speed)
    {
        var body = new CoreBody { mass = 1e9f, position = new Vector3(0f, BoatStep.WaterlineOf(d) * -1f, 0f), velocity = new Vector3(0f, 0f, speed) };
        var hung = new WreckTrial(WreckTrial.Of(d), 0.1f, body, 1f);
        var still = new SeaWaves();
        double pulls = 0;
        const int steps = 16000;
        for (int i = 0; i < steps; i++)
        {
            hung.Step(body, d.beam * 0.5f, d.WaterlineLength * 0.5f, still, Dt);
            body.position += body.velocity * Dt;
            if (i >= steps / 2) pulls += hung.pull;
        }
        return (float)(pulls / (steps - steps / 2));
    }

    static float ByHand(WreckTrial.Rig r) => 0.5f * WreckTrial.Water * (WreckTrial.ClothDrag * 0.1f * r.cloth * 7f / 7.2f + WreckTrial.SparDrag * WreckTrial.Along * r.thick * r.length * WreckTrial.Wood / WreckTrial.Water);

    public static int Main(string[] args)
    {
        string folder = args[0], name = args.Length > 1 ? args[1] : "raft";
        Directory.CreateDirectory(folder);
        int boat = name == "raft" ? 0 : name == "canoe" ? 1 : 3;
        var d = boat == 0 ? BoatDesign.Raft : boat == 1 ? BoatDesign.Canoe : BoatDesign.Ship;
        QuickRun.SwellSaid(out _);
        _ = ShipPlan.SailAreaAll;
        var winds = args.Length > 2 ? args[2].Split(',').Select(int.Parse).ToArray() : new[] { 0, 1 };
        var acts = args.Length > 3 ? args[3].Split(',').Select(int.Parse).ToArray() : new[] { 0, 1, 2 };
        var got = new Dictionary<(int wind, int way, int wreck, int act, int start), Run>();
        var jobs = (from w in winds from y in Enumerable.Range(0, Ways.Length) from k in Enumerable.Range(0, Wrecks.Length) from a in acts from s in Enumerable.Range(0, Starts) select (w, y, k, a, s)).ToList();
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 4 }, j =>
        {
            var r = Sailed(boat, j.w, j.y, j.k, j.a, j.s);
            lock (got) got[j] = r;
        });
        var say = new StringBuilder();
        void Say(FormattableString s) => say.AppendLine(s.ToString(CultureInfo.InvariantCulture));
        var rig = WreckTrial.Of(d);
        Say($"THE {d.name.ToUpperInvariant()}: {d.mass:0} kg, {d.beam:0.0} m wide; its wreck {rig.length:0.0} m long, {rig.thick:0.00} m thick, {rig.cloth:0} m2 of sail, {rig.weight:0} kg dry, on {rig.line:0} m of line");
        Say($"The trial checked in still water, its sail dragging: left alone on its line the pull is {Towed(d, 0f):0} N; towed at 1 m/s it settles at {Towed(d, 1f):0} N, where the drag of its sail and of its spar end on is {ByHand(rig):0} N.");
        Say($"Each row the mean of {Starts} starts, sailed there under full sail ({Reefed:0.0} of it for the raft and the dugout across a strong wind), the minute from the break. turned: how far her head has gone from where it was at the break, after 10, 30 and 60 s (size only). off: her mean angle from the course she was on, 20 to 60 s. speed: over the ground, 20 to 60 s. pull: the line's, mean and most. touch: the share of the time it lies against her. knocks: a minute, the hardest's closing speed and energy, and when the first comes. heel: the most.");
        Say($"  {"wind",-7}{"way",-8}{"crew",-12}{"wreck",-10}{"turned 10/30/60",18}{"off",6}{"speed",8}{"pull N",14}{"touch",7}{"knocks",8}{"m/s",6}{"J",8}{"first s",9}{"heel",6}");
        foreach (int w in winds)
            for (int y = 0; y < Ways.Length; y++)
                foreach (int a in acts)
                    for (int k = 0; k < Wrecks.Length; k++)
                    {
                        var rs = Enumerable.Range(0, Starts).Select(s => got[(w, y, k, a, s)]).ToList();
                        float M(Func<Run, float> f) => rs.Average(f);
                        string turned = string.Join("/", Enumerable.Range(0, 3).Select(t => M(r => Mathf.Abs(r.turned[t])).ToString("0", CultureInfo.InvariantCulture)));
                        string pull = string.Format(CultureInfo.InvariantCulture, "{0:0}/{1:0}", M(r => r.mean), rs.Max(r => r.most));
                        Say($"  {Winds[w].name,-7}{Ways[y].name,-8}{Acts[a],-12}{Wrecks[k].name,-10}{turned,18}{M(r => r.off),6:0}{M(r => r.speed),8:0.00}{pull,14}{M(r => r.touching),7:0.00}{M(r => r.knocks),8:0.0}{rs.Max(r => r.hard),6:0.0}{rs.Max(r => r.energy),8:0}{M(r => r.first),9:0.0}{rs.Max(r => r.heel),6:0}{(rs.Any(r => r.lost) ? "  over before the break" : rs.Any(r => r.over) ? "  over" : "")}");
                    }
        File.WriteAllText(Path.Combine(folder, $"numbers-{name}.txt"), say.ToString());
        Console.Write(say.ToString());
        if (winds.Contains(1) && acts.Contains(0)) Tracks(Path.Combine(folder, $"tracks-{name}.png"), d, k => got[(1, 0, k, 0, 0)].track);
        return 0;
    }

    static void Tracks(string path, BoatDesign d, Func<int, List<(Vector2 at, float yaw, Vector2 foot, Vector2 top)>> of)
    {
        const int wide = 420, high = 620;
        var png = new Png(wide * Wrecks.Length, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 214, 226, 232);
        var all = Enumerable.Range(0, Wrecks.Length).Select(of).ToList();
        float reach = all.Max(t => t.Max(p => Mathf.Max(Mathf.Abs(p.at.x - t[0].at.x) * high / wide * 2f, Mathf.Abs(p.at.y - t[0].at.y)))) + d.length * 2f;
        float scale = (high - 90f) / reach, size = Mathf.Max(1f, 26f / (d.length * scale));
        for (int k = 0; k < Wrecks.Length; k++)
        {
            var track = all[k];
            Font.Write(png, k * wide + 12, 12, Wrecks[k].name.ToUpperInvariant(), 2, 20, 30, 40);
            Vector2 On(Vector2 p) => new(k * wide + wide * 0.5f + (p.x - track[0].at.x) * scale, 70f + (p.y - track[0].at.y) * scale);
            for (int i = 0; i < track.Count; i++)
            {
                var (at, yaw, foot, top) = track[i];
                var way = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
                var c = On(at);
                float half = d.length * 0.5f * scale * size;
                Line(png, c - way * half, c + way * half, 3, 90, 60, 30);
                Line(png, c + way * half * 0.6f, c + way * half, 6, 170, 40, 30);
                if (foot != Vector2.zero) Line(png, c + (On(foot) - c) * size, c + (On(top) - c) * size, 1, 20, 90, 170);
            }
        }
        Font.Write(png, 12, high - 22, string.Format(CultureInfo.InvariantCulture, "STRONG WIND DOWN THE PICTURE, HELM LET GO, EVERY 5 S; {0:0} M TOP TO BOTTOM; BOATS DRAWN X{1:0.0}", reach, size), 1, 20, 30, 40);
        png.Save(path);
    }

    static void Line(Png png, Vector2 a, Vector2 b, int thick, byte r, byte g, byte bl)
    {
        int n = Mathf.CeilToInt((b - a).magnitude) + 1;
        for (int i = 0; i <= n; i++)
        {
            var p = Vector2.Lerp(a, b, i / (float)n);
            for (int y = -thick / 2; y <= thick / 2; y++)
                for (int x = -thick / 2; x <= thick / 2; x++) png.Set((int)p.x + x, (int)p.y + y, r, g, bl);
        }
    }
}
