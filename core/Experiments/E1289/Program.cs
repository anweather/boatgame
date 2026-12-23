using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Experiment #1289: how far the high veil's ring stands out from the sky just inside and just outside it, today's and with a red inner edge and a darker inside, for the sun at 60, 30 and 10 degrees and the full moon at 30; how much of the ring the real weather draws when the weather line names a halo; and the scenes the real shader is drawn at.
public static class Program
{
    const float In = 19f, Out = 28f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static SkyLit Sun(float up, float high) => SkyLit.At(Hour(up), 1.0, high: high, moonAt: Vector3.down);

    static float Hour(float up)
    {
        float lo = 12f, hi = 18.5f;
        for (int i = 0; i < 40; i++)
        {
            float m = (lo + hi) / 2f;
            if (Mathf.Asin(Sky.SunDirection(m, NightStars.HomeLatitude).y) * Mathf.Rad2Deg > up) lo = m;
            else hi = m;
        }
        return lo;
    }

    static SkyLit FullMoon(float up, float high)
    {
        float moonHour = Hour(up);
        var moon = Sky.SunDirection(24f - moonHour, NightStars.HomeLatitude);
        return SkyLit.At(0f, 4.0, high: high, moonAt: moon);
    }

    static Vector3 Off(Vector3 light, float angle, float round)
    {
        var side = Vector3.Cross(Vector3.up, light).normalized;
        var up = Vector3.Cross(light, side);
        float a = angle * Mathf.Deg2Rad, r = round * Mathf.Deg2Rad;
        return light * Mathf.Cos(a) + (side * Mathf.Cos(r) + up * Mathf.Sin(r)) * Mathf.Sin(a);
    }

    public struct Stands
    {
        public float overIn, overOut, stepsIn, stepsOut, red, peakAt;
    }

    public static Stands Measure(SkyLit s, SkySum.Veil veil, float round)
    {
        Vector3 At(float a) => SkySum.Linear(s, Off(s.light, a, round), veil, false);
        float best = -1f, peak = 0f;
        for (float a = 21f; a <= 25f; a += 0.05f)
        {
            float l = SkyLit.Lum(At(a));
            if (l <= best) continue;
            best = l;
            peak = a;
        }
        var inside = At(In);
        var outside = At(Out);
        var edge = SkySum.Shown(At(21.7f));
        float shown = SkySum.Grey(SkySum.Shown(At(peak)));
        return new Stands
        {
            overIn = best / SkyLit.Lum(inside) - 1f, overOut = best / SkyLit.Lum(outside) - 1f, peakAt = peak,
            stepsIn = shown - SkySum.Grey(SkySum.Shown(inside)), stepsOut = shown - SkySum.Grey(SkySum.Shown(outside)),
            red = edge.x - edge.z - (SkySum.Shown(inside).x - SkySum.Shown(inside).z),
        };
    }

    public static void Main(string[] args)
    {
        string doc = args.Length > 0 ? args[0] : "docs/research/experiments/1289-veil-halo", scenes = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(doc);
        var md = new StringBuilder("# #1289: the numbers\n\nMade by `dotnet run -c Release --project core/Experiments/E1289`. \"Over\" is the ring's brightest against the sky 19 degrees (inside) and 28 degrees (outside) from the light: a share of the light itself, and steps of 255 on the screen after the tone curve. \"Red\" is how much redder (red less blue, steps) the inner edge at 21.7 degrees is than the sky inside. The side of the ring, level with the light.\n\n");
        md.Append("| light | veil | ring | over inside | over outside | steps inside | steps outside | red |\n|---|---|---|---|---|---|---|---|\n");
        var lights = new (string name, Func<float, SkyLit> at)[] { ("sun 60", h => Sun(60f, h)), ("sun 30", h => Sun(30f, h)), ("sun 10", h => Sun(10f, h)), ("full moon 30", h => FullMoon(30f, h)) };
        foreach (var (name, at) in lights)
            foreach (float high in new[] { 0.4f, 0.7f, 1f })
            {
                var s = at(high);
                foreach (var (ring, veil) in new (string, SkySum.Veil)[] { ("none", SkySum.VeilWithoutRing), ("today", SkySum.VeilToday), ("trial", HaloTrial.RingOnly) })
                {
                    var m = Measure(s, veil, 0f);
                    md.Append(string.Format(Inv, "| {0} | {1:0.0} | {2} | {3:0}% | {4:0}% | {5:0.0} | {6:0.0} | {7:0.0} |\n", name, high, ring, m.overIn * 100f, m.overOut * 100f, m.stepsIn, m.stepsOut, m.red));
                }
            }
        md.Append("\n## The ring in the real weather\n\n").Append(VeilSeen.Ring());
        File.WriteAllText(Path.Combine(doc, "numbers.md"), md.ToString());
        Console.Write(md.ToString());
        if (scenes == null) return;
        foreach (var (name, at) in lights)
            foreach (string trial in new[] { "", "halo" })
            {
                var s = at(0.8f);
                float up = Mathf.Asin(s.light.y) * Mathf.Rad2Deg, yaw = Mathf.Atan2(s.light.x, s.light.z) * Mathf.Rad2Deg;
                s.Write(Path.Combine(scenes, "1289-" + name.Replace(' ', '-') + (trial == "" ? "-a-today" : "-b-trial") + ".json"), yaw, Mathf.Max(up, 15f), 60f, trial);
                SkySum.Draw(s, trial == "" ? SkySum.VeilToday : HaloTrial.RingOnly, yaw, Mathf.Max(up, 15f), 60f, 320, 180, Path.Combine(scenes, "1289-" + name.Replace(' ', '-') + (trial == "" ? "-a-today" : "-b-trial") + "-sums.png"));
            }
        var usual = VeilSeen.Usual(20f, 45f, m => !m.decked);
        VeilSeen.WriteMap(usual, Path.Combine(scenes, "1289-weather"));
        Console.WriteLine($"the usual halo: seed {usual.seed}, {usual.km} km off, world {usual.world}, hour {usual.hour:0.00}, sun {usual.sunUp:0} up, high {usual.high:0.00}, mid {usual.mid:0.00}, ring {usual.ring:0.00}, by the veil overhead {usual.ringHere:0.00}");
        foreach (var (trial, tag) in new[] { ("", "a-today"), ("halo", "b-trial"), ("halo-here", "c-overhead") })
        {
            var s = SkyLit.At(usual.hour, 1.0, high: usual.high, mid: usual.mid, moonAt: Vector3.down);
            s.cirrus = 0.35f;
            s.Write(Path.Combine(scenes, "1289-weather-" + tag + ".json"), Mathf.Atan2(s.sun.x, s.sun.z) * Mathf.Rad2Deg, usual.sunUp, 60f, trial, "", "1289-weather");
        }
    }
}
