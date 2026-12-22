// Experiment #1130's console program (B418, B419): the sea's own drift at fixed points and for a speck carried by the water, against real water's Stokes drift; each hull held in place with every term of the water's push on her summed over whole wave periods; each hull let go with no drive; and boats under sail, with the sea's drift as it is and as the switch makes it.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static partial class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly StringBuilder report = new StringBuilder();

    static void Say(string line)
    {
        report.AppendLine(line);
        System.Console.WriteLine(line);
    }

    public static void Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "sea";
        string outFile = args.Length > 1 ? args[1] : null;
        if (what == "sea" || what == "all") SeaPart();
        if (what == "held" || what == "all") HeldPart();
        if (what == "free" || what == "all") FreePart();
        if (what == "sail" || what == "all") SailPart();
        if (what == "ablate") AblatePart();
        if (what == "towed") TowedPart();
        if (outFile != null) File.WriteAllText(outFile, report.ToString());
    }

    public sealed class SeaCase
    {
        public string name;
        public SeaWeather weather;
        public int seed;
    }

    public static SeaCase[] Seas()
    {
        QuickRun.SwellSaid(out var swell);
        swell.windStrength = 0f;
        swell.gusts = 0f;
        swell.windToward = swell.swellToward;
        var wind2 = swell;
        wind2.windStrength = 2f;
        var one = new SeaWeather { swellHeight = 1.5f, swellLength = 60f, swellToward = new Vector2(1f, 0f), windToward = new Vector2(1f, 0f) };
        var log = new SeaWeather { swellHeight = 3f, swellLength = 60f, swellToward = new Vector2(1f, 0f), windToward = new Vector2(1f, 0f) };
        return new[]
        {
            new SeaCase { name = "the scripted run's swell (" + swell.swellHeight.ToString("0.00", Inv) + " m, " + swell.swellLength.ToString("0", Inv) + " m)", weather = swell, seed = QuickRun.Seed },
            new SeaCase { name = "that swell under a level 2 wind sea the same way", weather = wind2, seed = QuickRun.Seed },
            new SeaCase { name = "a 1.5 m swell 60 m long", weather = one, seed = 1104 },
            new SeaCase { name = "a 3 m swell 60 m long", weather = log, seed = 1104 },
        };
    }

    public static OpenSea SeaOf(SeaCase c, bool drifts)
    {
        var waves = new SeaWaves { drifts = drifts };
        waves.Build(c.seed, c.weather);
        return new OpenSea(waves) { strength = c.weather.windStrength };
    }

    public static Vector2 Way(SeaWaves w)
    {
        var s = Vector2.zero;
        for (int i = 0; i < w.count; i++) s += w.waves[i].dir * (w.waves[i].a * w.waves[i].a);
        return s.normalized;
    }

    public static Vector2 Stokes(SeaWaves w)
    {
        var s = Vector2.zero;
        for (int i = 0; i < w.count; i++)
        {
            var x = w.waves[i];
            s += x.dir * (x.a * x.a * x.k * x.omega);
        }
        return s;
    }

    static void SeaPart()
    {
        Say("## The sea's drift");
        Say("");
        Say("Down the waves' way, m/s: at fixed points on the surface over whole periods (64 points over 300 m, 600 s), and a speck carried by the water's velocity (32 specks, 600 s); real water's Stokes drift at the surface is sum a^2 k omega for the speck and half that at a fixed point.");
        Say("");
        Say("| sea | sharpness q | Stokes (real speck) | real fixed point | fixed point, now | speck, now | fixed point, drift on | speck, drift on |");
        Say("|---|---|---|---|---|---|---|---|");
        foreach (var c in Seas())
        {
            var off = SeaOf(c, false);
            var on = SeaOf(c, true);
            var way = Way(off.waves);
            float stokes = Vector2.Dot(Stokes(off.waves), way);
            Say(string.Format(Inv, "| {0} | {1:0.00} | {2:0.000} | {3:0.000} | {4:0.000} | {5:0.000} | {6:0.000} | {7:0.000} |", c.name, off.waves.waves[0].q, stokes, stokes * 0.5f,
                FixedMean(off.waves, way), SpeckDrift(off.waves, way), FixedMean(on.waves, way), SpeckDrift(on.waves, way)));
        }
        Say("");
    }

    public static float FixedMean(SeaWaves w, Vector2 way)
    {
        double sum = 0;
        int n = 0;
        var side = new Vector2(-way.y, way.x);
        for (double t = 0; t < 600.0; t += 0.25)
        {
            w.Advance(t);
            for (int p = 0; p < 64; p++)
            {
                var at = way * (p * 300f / 64f) + side * (p * 7.3f % 40f);
                sum += Vector2.Dot(new Vector2(w.Sample(at).velocity.x, w.Sample(at).velocity.z), way);
                n++;
            }
        }
        return (float)(sum / n);
    }

    public static float SpeckDrift(SeaWaves w, Vector2 way)
    {
        const float dt = 0.05f, seconds = 600f;
        var specks = new Vector2[32];
        var side = new Vector2(-way.y, way.x);
        for (int p = 0; p < specks.Length; p++) specks[p] = way * (p * 300f / specks.Length) + side * (p * 5.1f % 30f);
        var from = (Vector2[])specks.Clone();
        for (int s = 0; s < (int)(seconds / dt); s++)
        {
            double t = s * dt;
            for (int p = 0; p < specks.Length; p++)
            {
                w.Advance(t);
                var v1 = w.Sample(specks[p]).velocity;
                var mid = specks[p] + new Vector2(v1.x, v1.z) * (dt * 0.5f);
                w.Advance(t + dt * 0.5);
                var v2 = w.Sample(mid).velocity;
                specks[p] += new Vector2(v2.x, v2.z) * dt;
            }
        }
        double sum = 0;
        for (int p = 0; p < specks.Length; p++) sum += Vector2.Dot(specks[p] - from[p], way);
        return (float)(sum / specks.Length / seconds);
    }
}
