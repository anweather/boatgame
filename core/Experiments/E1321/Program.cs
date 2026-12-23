// E1321's console program: how far today's sharks lie from where anyone swims, whether a swimmer who reads the display at once can get clear before the pass, and how many pixels of the display's pose show at each distance the water lets a swimmer see, with the pictures.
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
    const float Dt = 1f / 60f, Size = 2.4f * 1.7f * 0.85f, SwimPace = 1.2f, SwimHard = 1.35f;
    static readonly WarningRules[] Rules =
    {
        new() { name = "as the issue has it, display 4 s", displayFor = 4f },
        new() { name = "as the issue has it, display 6 s", displayFor = 6f },
        new() { name = "display 9 s", displayFor = 9f },
        new() { name = "display 6 s, or 2 s of swimming away", displayFor = 6f, awayFor = 2f },
    };

    static string Places()
    {
        var plans = new List<(IslandPlan plan, int world)>();
        var had = new HashSet<(int, int)>();
        var found = new List<IslandPlan>();
        foreach (int world in new[] { 1, 2, 3 })
            for (int i = -2; i <= 2; i++)
                for (int j = -2; j <= 2; j++)
                {
                    IslandPlan.Near(world, new Vector2(i * 8000f, j * 8000f), 5700f, found);
                    foreach (var p in found) if (had.Add((world, p.seed))) plans.Add((p, world));
                }
        var shore = new List<float>();
        var reef = new List<float>();
        foreach (var (plan, _) in plans)
            foreach (var s in Shoal.Of(plan))
            {
                if (s.kind != FishKind.Shark) continue;
                var home = new Vector2(s.home.x, s.home.z);
                var inward = (plan.centre - home).normalized;
                float r = 0f;
                while (r < 2f * plan.half && plan.Height(home + inward * r) < -1.25f) r += 4f;
                shore.Add(r);
                var prey = Shoal.Of(plan).Where(q => !q.kind.hunter).Select(q => (q.home - s.home).magnitude).DefaultIfEmpty(9999f).Min();
                reef.Add(prey);
            }
        shore.Sort();
        reef.Sort();
        return FormattableString.Invariant($"{plans.Count} islands of three worlds, {shore.Count} with a shark. From the shark's home straight in to water a swimmer can stand in: nearest {shore[0]:0} m, median {shore[shore.Count / 2]:0} m. To the nearest school it could hunt: nearest {reef[0]:0} m, median {reef[reef.Count / 2]:0} m (it looks for prey within 30 m). It lurks within {90f * 0.35f:0.0} m of its home and would notice a swimmer at 25 m.\n");
    }

    static (string end, float closest, float displayed) Meet(WarningRules rules, float pace, float reacts, bool ownWay)
    {
        var shark = new WarningTrial(rules, new Vector3(24f, -1.5f, 0f), new Vector3(0f, 0f, 1.1f));
        var swimmer = new Vector3(0f, -0.5f, 0f);
        float closest = 99f, displayed = 0f, seen = 0f;
        bool passed = false;
        var away = Vector3.zero;
        for (float t = 0f; t < 90f; t += Dt)
        {
            var swims = Vector3.zero;
            if (shark.doing == SharkDoing.Displays) { displayed += Dt; seen += Dt; }
            if (seen >= reacts && seen > 0f)
            {
                if (away == Vector3.zero || !ownWay)
                {
                    away = swimmer - shark.at;
                    away.y = 0f;
                    away = away.normalized;
                }
                swims = away * pace;
            }
            swimmer += swims * Dt;
            shark.Step(swimmer, Vector3.Dot(swims, (swimmer - shark.at).normalized) > 0f ? swims.normalized : Vector3.zero, FishKind.Shark, Dt);
            passed |= shark.doing == SharkDoing.Passes;
            if (shark.doing >= SharkDoing.Displays) closest = Mathf.Min(closest, (shark.at - swimmer).magnitude);
            if (shark.doing == SharkDoing.Leaves) break;
        }
        return (passed ? "passed" : "got clear", closest, displayed);
    }

    static FishCanvas Shot(float off, float turned, FishPose pose, int wide, int high, float lines, bool water)
    {
        var eye = Vector3.zero;
        var at = new Vector3(0f, 0f, off);
        var going = Quaternion.AngleAxis(turned, Vector3.up) * new Vector3(0f, 0f, -1f);
        var on = new FishCanvas(wide, high, eye, at, lines, SeenUnderWater.Behind) { marking = true };
        new FishSolid(FishKind.Shark, true).Draw(on, at, going, Size, pose, water ? SeenUnderWater.From(eye) : (_, c) => c);
        return on;
    }

    static readonly FishPose Cruise = new() { beat = 0.6f, strength = 0.8f };

    static FishPose Display(float swing) => new() { beat = 0.6f, strength = 1.6f, finsDown = 1.15f, hunch = 0.55f, headSwing = 1.1f * swing };

    static string Pixels()
    {
        var o = new StringBuilder();
        o.AppendLine("The pose on a 1080 line screen: pixels of the shark, how many change between cruising and the display (share of the shark), and how much of the shark's own colour is left by the water.");
        var jobs = (from off in new[] { 8f, 12f, 15f, 20f, 25f } from turned in new[] { 0f, 45f, 90f } select (off, turned)).ToArray();
        var lines = new string[jobs.Length];
        Parallel.For(0, jobs.Length, k =>
        {
            var (off, turned) = jobs[k];
            int wide = (int)(4600f / off) + 40, high = (int)(2600f / off) + 40;
            var a = Shot(off, turned, Cruise, wide, high, 1080f, false);
            var b = Shot(off, turned, Display(1f), wide, high, 1080f, false);
            var fin = Shot(off, turned, new FishPose { beat = 0.6f, strength = 0.8f, finsDown = 1.15f }, wide, high, 1080f, false);
            float changed = 0f, fins = 0f;
            for (int i = 0; i < a.marked.Length; i++) { if (a.marked[i] != b.marked[i]) changed += 1f / 9f; if (a.marked[i] != fin.marked[i]) fins += 1f / 9f; }
            var box = a.MarkedBox();
            lines[k] = FormattableString.Invariant($"{off,3:0} m, {(turned == 0f ? "coming head on" : turned == 45f ? "three quarters" : "side on"),-15} {box.wide,4:0} x {box.high,3:0} px, {a.Marked(),6:0} px of shark; display changes {changed,5:0} px ({100f * changed / a.Marked(),3:0}%), the fins alone {fins,4:0} px; seen through the water {100f * SeenUnderWater.Seen(off),3:0}%");
        });
        foreach (var l in lines) o.AppendLine(l);
        return o.ToString();
    }

    static void Sheet(string path)
    {
        const int W = 400, H = 240;
        var offs = new[] { 7f, 15f, 20f, 25f };
        var turns = new[] { 90f, 35f };
        var sheet = new FishPng(W * 4 + 12, H * 4 + 12);
        Parallel.For(0, 16, k =>
        {
            int c = k % 4, r = k / 4;
            var p = Shot(offs[c], turns[r / 2], r % 2 == 0 ? Cruise : Display(1f), W, H, 1080f, true).Picture();
            lock (sheet) sheet.Paste(p, 0, 0, W, H, c * (W + 4), r * (H + 4), 1);
        });
        sheet.Save(path);
    }

    static void Film(string folder)
    {
        Directory.CreateDirectory(folder);
        var shark = new WarningTrial(Rules[1], new Vector3(24f, -1.5f, 4f), new Vector3(0f, 0f, 1.1f));
        var swimmer = new Vector3(0f, -1f, 0f);
        var shots = new List<(Vector3 at, Vector3 going, FishPose pose)>();
        float beat = 0f, last = 0f;
        for (int step = 0; step < 60 * 60; step++)
        {
            shark.Step(swimmer, Vector3.zero, FishKind.Shark, Dt);
            beat += Dt * Mathf.Clamp(2f * Mathf.PI * shark.going.magnitude / (0.7f * Size), 1.5f, 25f);
            if (step % 3 == 0) shots.Add((shark.at, shark.going, shark.Pose(beat, step * Dt)));
            if (shark.doing == SharkDoing.Leaves) { last += Dt; if (last > 3f) break; }
        }
        Parallel.For(0, shots.Count, k =>
        {
            var (at, going, pose) = shots[k];
            var on = new FishCanvas(640, 360, swimmer, at, 720f, SeenUnderWater.Behind);
            new FishSolid(FishKind.Shark, true).Draw(on, at, going, Size, pose, SeenUnderWater.From(swimmer));
            on.Picture().Save(Path.Combine(folder, k.ToString("0000") + ".png"));
        });
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(folder);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var o = new StringBuilder();
        o.AppendLine(Places());
        o.AppendLine("A swimmer who swims straight away from the shark, by how fast and how soon after the display begins:");
        foreach (var rules in Rules)
            foreach (var (how, pace) in new[] { ("steady 1.2 m/s", SwimPace), ("hard 1.62 m/s", SwimPace * SwimHard) })
            {
                o.Append(rules.name.PadRight(38)).Append(how.PadRight(16));
                foreach (float reacts in new[] { 0.01f, 1f, 2f, 3f })
                {
                    var (end, closest, displayed) = Meet(rules, pace, reacts, false);
                    o.Append(FormattableString.Invariant($"| after {reacts:0} s: {end}, nearest {closest:0.0} m "));
                }
                o.AppendLine();
            }
        var stay = Meet(Rules[1], 0f, 999f, false);
        o.AppendLine(FormattableString.Invariant($"One who stays put: {stay.end}, nearest {stay.closest:0.0} m."));
        o.AppendLine();
        o.Append(Pixels());
        File.WriteAllText(Path.Combine(folder, "numbers.txt"), o.ToString());
        Console.Write(o);
        Sheet(Path.Combine(folder, "poses.png"));
        if (args.Length > 1) Film(args[1]);
    }
}
