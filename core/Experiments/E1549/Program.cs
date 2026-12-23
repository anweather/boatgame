using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Experiment #1549: why the sky away from a low sun goes slate grey, the colour after each step from the air's sums to the screen, for seven sun heights and noon, four heights up and three bearings from the sun, today's chain beside the changes tried.
public static class Program
{
    public static readonly float[] SunDegrees = { 30f, 8f, 3f, 1f, 0f, -3f, -6f };
    public static readonly float[] UpDegrees = { 5f, 20f, 45f, 80f };
    public static readonly (string name, float around)[] Bearings = { ("toward", 0f), ("across", 90f), ("away", 180f) };

    public static int Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(outDir);
        var report = new StringBuilder();
        Check(report);
        var today = new Chain();
        Steps(report, today);
        Parts(report, today);
        var trials = Trials.All();
        Compare(report, today, trials);
        Sheet.Draw(Path.Combine(outDir, "steps.png"), today);
        Sheet.DrawTrials(Path.Combine(outDir, "trials.png"), today, trials);
        File.WriteAllText(Path.Combine(outDir, "numbers.txt"), report.ToString());
        Console.Write(report.ToString());
        return 0;
    }

    public static Vector3 SunAt(float degrees) => new Vector3(-Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), 0f);

    public static Vector3 Noon => Sky.SunDirection(12f, Sky.DefaultLatitude);

    public static Vector3 View(float aroundDegrees, float upDegrees, Vector3 sun)
    {
        var flat = new Vector3(sun.x, 0f, sun.z);
        flat = flat.magnitude < 1e-4f ? new Vector3(1f, 0f, 0f) : flat.normalized;
        var side = Vector3.Cross(Vector3.up, flat);
        float a = aroundDegrees * Mathf.Deg2Rad, e = upDegrees * Mathf.Deg2Rad;
        return ((flat * Mathf.Cos(a) + side * Mathf.Sin(a)) * Mathf.Cos(e) + Vector3.up * Mathf.Sin(e)).normalized;
    }

    public static IEnumerable<(string label, Vector3 sun)> Suns()
    {
        yield return ("noon", Noon);
        foreach (var d in SunDegrees) yield return ($"{d:+0;-0;0}", SunAt(d));
    }

    static void Check(StringBuilder r)
    {
        var split = new AirSplit();
        float worst = 0f;
        foreach (var (_, sun) in Suns())
            foreach (var up in UpDegrees)
                foreach (var (_, around) in Bearings)
                {
                    var v = View(around, up, sun);
                    var a = Atmosphere.Sky(v, sun, Chain.EyeKm, Chain.TableSteps);
                    var b = split.Sky(v, sun, Chain.EyeKm, Chain.TableSteps).All;
                    worst = Mathf.Max(worst, (a - b).magnitude / Mathf.Max(a.magnitude, 1e-9f));
                }
        r.AppendLine($"# The copy of the air's sums against Atmosphere.Sky: largest difference {worst:E1} of the colour");
        r.AppendLine();
    }

    static string Cell(Vector3 linear)
    {
        var b = Chain.Bytes(linear);
        return $"{Chain.Hex(b)} {Chain.Saturation(b):F2}";
    }

    static void Steps(StringBuilder r, Chain chain)
    {
        r.AppendLine("# Today: the colour (sRGB, as it would show) and its saturation after each step");
        r.AppendLine("sun | look | up | adapt | " + string.Join(" | ", Chain.StepNames));
        foreach (var (label, sun) in Suns())
        {
            var light = chain.LightFor(sun);
            foreach (var (bearing, around) in Bearings)
                foreach (var up in UpDegrees)
                {
                    var s = chain.Steps(View(around, up, sun), light);
                    var cells = new List<string>();
                    foreach (var c in s) cells.Add(Cell(c));
                    r.AppendLine($"{label} | {bearing} | {up} | {light.adapt:F2} | " + string.Join(" | ", cells));
                }
        }
        r.AppendLine();
    }

    static void Parts(StringBuilder r, Chain chain)
    {
        r.AppendLine("# The air's own light in its parts, looking away from the sun 45 degrees up: share of brightness, and each part's saturation (linear)");
        r.AppendLine("sun | gas once | haze once | many times | all");
        foreach (var (label, sun) in Suns())
        {
            var p = chain.Parts(View(180f, 45f, sun), sun);
            float all = Lum(p.All);
            r.AppendLine($"{label} | {Lum(p.gas) / all:P0} {Chain.LinearSaturation(p.gas):F2} | {Lum(p.haze) / all:P0} {Chain.LinearSaturation(p.haze):F2} | {Lum(p.many) / all:P0} {Chain.LinearSaturation(p.many):F2} | {Chain.LinearSaturation(p.All):F2}");
        }
        r.AppendLine();
    }

    static float Lum(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static void Compare(StringBuilder r, Chain today, List<Chain> trials)
    {
        r.AppendLine("# The changes tried: on the screen, saturation (and colour) of the sky away from the sun and across from it, 45 and 80 degrees up");
        var looks = new (string, float, float)[] { ("away 45", 180f, 45f), ("away 80", 180f, 80f), ("across 45", 90f, 45f), ("toward 20", 0f, 20f) };
        var all = new List<Chain> { today };
        all.AddRange(trials);
        foreach (var (label, sun) in Suns())
        {
            r.AppendLine($"## sun {label}");
            r.AppendLine("chain | " + string.Join(" | ", Array.ConvertAll(looks, l => l.Item1)));
            foreach (var c in all)
            {
                var light = c.LightFor(sun);
                var cells = new List<string>();
                foreach (var (_, around, up) in looks) cells.Add(Cell(c.Steps(View(around, up, sun), light)[^1]));
                r.AppendLine($"{c.name} | " + string.Join(" | ", cells));
            }
        }
        r.AppendLine();
        r.AppendLine("# Noon: the largest change against today over every look (of 255, any channel)");
        var noon = Noon;
        foreach (var c in trials)
        {
            float worst = 0f;
            var lt = today.LightFor(noon);
            var lc = c.LightFor(noon);
            for (float around = 0f; around <= 180f; around += 15f)
                for (float up = 1f; up <= 90f; up += 2f)
                {
                    var a = Chain.Screen(today.Steps(View(around, up, noon), lt)[^1]);
                    var b = Chain.Screen(c.Steps(View(around, up, noon), lc)[^1]);
                    worst = Mathf.Max(worst, Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Max(Mathf.Abs(a.y - b.y), Mathf.Abs(a.z - b.z))));
                }
            r.AppendLine($"{c.name} | {worst:F2}");
        }
        r.AppendLine();
    }
}
