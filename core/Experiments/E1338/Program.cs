// Experiment #1338: do footsteps made as a heel, a toe and the sole's scuff (on a deck), or as sand giving way (on a beach), sound like feet where the game's sound like a drum and a tick? A walk of 8 s at 1.5 m/s on a deck and on sand as the game plays it now, behind -sound-2 (E1338's first round) and with FeetTrial's takes, written as WAVs with their bands, brightness, start, and the hits seen in a step.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static class Program
{
    const float Walk = 1.5f, Seconds = 8f;

    static int Main(string[] args)
    {
        string out_ = Path.Combine(args.Length > 0 ? args[0] : "unity/Builds/sound/sounds2", "1338");
        Directory.CreateDirectory(out_);
        var rows = new List<Row>();
        foreach (var (ground, boards) in new[] { ("deck", true), ("sand", false) })
        {
            float level = DeedRecipes.StepLevel * (boards ? 1f : DeedRecipes.SandShare);
            NewSounds.On = true;
            var second = Array.ConvertAll(boards ? DeedRecipes.BoardsPlayed : DeedRecipes.SandPlayed, r => r.Once());
            NewSounds.On = false;
            var now = Array.ConvertAll(boards ? DeedRecipes.BoardsPlayed : DeedRecipes.SandPlayed, r => r.Once());
            var made = Array.ConvertAll(boards ? FeetTrial.Deck : FeetTrial.Sand, r => r.Once());
            float gain = second.Average(Heard.Rms) / made.Average(Heard.Rms);
            foreach (var clip in made) Heard.Scaled(clip, gain);
            foreach (var (label, kind, takes) in new[] { ("Now", 0, now), ("-sound-2", 1, second), ("New", 2, made) })
            {
                NewSounds.On = kind == 1;
                var (track, starts) = Walked(takes, level, boards, kind);
                NewSounds.On = false;
                string file = $"steps-{ground}-{label.TrimStart('-').ToLowerInvariant()}.wav";
                track.Write(Path.Combine(out_, file));
                var (shares, bright, _) = Heard.Bands(track.data);
                var take = takes[0];
                var lines = new[]
                {
                    $"middle {Heard.N(bright)} Hz; {Heard.Bands(shares)}",
                    $"a step starts in {Heard.N(Start(take), 1)} ms; hits seen in it: {Hits(take)} ({Heard.N(Apart(take))} ms apart)"
                };
                Console.WriteLine($"{file}: {string.Join(" | ", lines)}");
                rows.Add(new Row($"{label}, {ground}", file, lines));
            }
        }
        Heard.WriteSection(out_, new Section("1338", "Footsteps as scuffs (#1338)", new[]
        {
            "Eight seconds of walking at 1.5 m/s, a step every 0.5 s, as loud as the game plays them (the deck's every fourth step has the game's creak under it in all three).",
            "Real (T179 and E1338's recordings): a step on a deck has its middle at 404 to 525 Hz, 13% under 100 Hz, 38% at 100-300 Hz, 39% at 300 Hz-1 kHz, 7% at 1-3 kHz, a heel and a toe; a step on sand 350 to 364 Hz, 5% under 100 Hz, 53% at 100-300 Hz, 40% at 300 Hz-1 kHz, 1% over 1 kHz. Listen for: shoes on wood (a knock and a scrape, not a drum) and feet in dry sand (a soft crunch, not a tick); and whether one step differs from the next."
        }, rows.ToArray()));
        return 0;
    }

    static (Track track, List<int> starts) Walked(float[][] takes, float level, bool boards, int kind)
    {
        var creaks = Array.ConvertAll(DeedRecipes.Creak, r => r.Once());
        var track = new Track(Seconds);
        var starts = new List<int>();
        int steps = 0;
        for (double at = 0.3; at < Seconds - 0.4; at += DeedRecipes.Stride / Walk)
        {
            if (boards && DeedRecipes.Creaks(steps)) track.Once(creaks[steps % 3], at, level * DeedRecipes.CreakShare, 1f);
            if (kind < 2) track.Once(takes[DeedRecipes.StepTake(steps)], at, level, DeedRecipes.StepPitch(steps));
            else track.Once(takes[FeetTrial.TakeOf(steps)], at, level * FeetTrial.LoudOf(steps), FeetTrial.PitchOf(steps));
            starts.Add((int)(at * Heard.Rate));
            steps++;
        }
        return (track, starts);
    }

    static double[] Fine(float[] x) => Heard.Smoothed(Heard.Envelope(x, 0.001), 9);

    static double Start(float[] x)
    {
        var env = Fine(x);
        double top = env.Max();
        int peak = Array.IndexOf(env, top);
        int first = Array.FindIndex(env, v => v >= top - 20.0);
        return peak - first;
    }

    static List<int> Peaks(float[] x)
    {
        var env = Fine(x);
        double top = env.Max();
        var peaks = new List<int>();
        double low = double.MaxValue;
        for (int i = 1; i + 1 < Math.Min(env.Length, 150); i++)
        {
            low = Math.Min(low, env[i]);
            bool peak = env[i] >= top - 12.0 && env[i] >= env[i - 1] && env[i] > env[i + 1];
            if (!peak) continue;
            if (peaks.Count == 0) { peaks.Add(i); low = env[i]; }
            else if (i - peaks[^1] >= 25 && env[i] - low >= 6.0) { peaks.Add(i); low = env[i]; }
        }
        return peaks;
    }

    static int Hits(float[] x) => Peaks(x).Count;

    static double Apart(float[] x)
    {
        var p = Peaks(x);
        return p.Count > 1 ? p[1] - p[0] : 0;
    }
}
