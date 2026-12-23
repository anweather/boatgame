// Experiment #1340: do oars that make a short sharp catch, a swirl, a knock in the pin and a few drips, every stroke a little different, sound like rowing? A minute's rowing, both oars, a stroke each 1.6 s, as the game plays it now (a dip and a pull, the same every stroke), behind -sound-2 (E1338's five takes) and with OarsTrial's eight takes, each over the calm sea the game plays with it, written as WAVs with the strokes' likeness, the catch's start, the swing and the bands.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static class Program
{
    const float Period = 1.6f, Seconds = 24f, SeaVolume = 0.7f;

    static int Main(string[] args)
    {
        string out_ = Path.Combine(args.Length > 0 ? args[0] : "unity/Builds/sound/sounds2", "1340");
        Directory.CreateDirectory(out_);
        NewSounds.On = true;
        var second = Array.ConvertAll(DeedRecipes.Oar2, r => r.Once());
        NewSounds.On = false;
        var made = Array.ConvertAll(OarsTrial.Stroke, r => r.Once());
        float gain = second.Average(Heard.Rms) / made.Average(Heard.Rms);
        foreach (var clip in made) Heard.Scaled(clip, gain);
        var rows = new List<Row>();
        foreach (var (label, kind) in new[] { ("Now", 0), ("-sound-2", 1), ("New", 2) })
        {
            NewSounds.On = kind > 0;
            var sea = SeaRecipes.SeaPlayed.Looped();
            float seaLoud = SeaRecipes.WashLoud(0.3f, SeaRecipes.Breaking(0.5f), 1f) * SeaVolume, seaPitch = SeaRecipes.WashPitch(SeaRecipes.Breaking(0.5f));
            NewSounds.On = false;
            var alone = Rowed(new Track(Seconds), kind, second, made, out var starts);
            var withSea = Rowed(new Track(Seconds), kind, second, made, out _).Loop(sea, seaLoud, seaPitch);
            string file = $"oars-{label.TrimStart('-').ToLowerInvariant()}.wav";
            withSea.Write(Path.Combine(out_, file));
            var (shares, bright, _) = Heard.Bands(alone.data);
            double alike = Heard.MeanAlike(withSea.data, starts, (int)(Period * Heard.Rate));
            double swing = Heard.Swing(withSea.data);
            var lines = new[]
            {
                $"over the calm sea one stroke against the next alike {Heard.N(alike, 2)}; a stroke builds in {Heard.N(Takes(kind, second, made).Average(t => Start(t, 0)))} ms; it swings {Heard.N(swing, 1)} dB",
                $"the oars alone: middle {Heard.N(bright)} Hz; {Heard.Bands(shares)}"
            };
            Console.WriteLine($"{file}: {string.Join(" | ", lines)}");
            rows.Add(new Row(label, file, lines));
        }
        Heard.WriteSection(out_, new Section("1340", "Oars: a catch, drips and a knock (#1340)", new[]
        {
            "Twenty-four seconds of rowing with both oars, a stroke every 1.6 s, over the calm sea the game plays with each (the old sea under Now, the -sound-2 sea under the other two), as loud as the game plays them.",
            "Real rowing (two recordings measured in T179, three more in E1338): no two strokes alike (0.11 to 0.87 by E1338's measure), swinging 9 to 12 dB over its water, middle 444 to 910 Hz, 14 to 27% under 100 Hz, 25 to 46% at 100-300 Hz, 16 to 30% at 300 Hz-1 kHz, 6 to 20% at 1-3 kHz. Listen for: a blade going in (a short splash and a gloop), the swirl as it pulls, the knock of the oar in its pin, drips; and whether the strokes differ."
        }, rows.ToArray()));
        return 0;
    }

    static Track Rowed(Track track, int kind, float[][] second, float[][] made, out List<int> starts)
    {
        starts = new List<int>();
        int stroke = 0;
        var dip = DeedRecipes.Dip.Once();
        var pull = DeedRecipes.Pull.Once();
        for (double at = 0.3; at < Seconds - 1.6; at += Period, stroke++)
        {
            starts.Add((int)(at * Heard.Rate));
            for (int side = 0; side < 2; side++)
            {
                if (kind == 0)
                {
                    track.Once(dip, at, DeedRecipes.OarLevel, 0.95f + 0.1f * side);
                    track.Once(pull, at + 0.12 * Period, DeedRecipes.OarLevel * 0.7f, 0.95f + 0.1f * side);
                }
                else if (kind == 1)
                    track.Once(second[DeedRecipes.OarTake(stroke, side)], at, DeedRecipes.OarLevel * DeedRecipes.OarLoud(stroke, side), DeedRecipes.OarPitch(stroke, side));
                else
                    track.Once(made[OarsTrial.TakeOf(stroke, side)], at + OarsTrial.LagOf(stroke, side), DeedRecipes.OarLevel * 1.45f * OarsTrial.LoudOf(stroke, side), OarsTrial.PitchOf(stroke, side));
            }
        }
        return track;
    }

    static float[][] Takes(int kind, float[][] second, float[][] made) => kind == 0 ? new[] { DeedRecipes.Dip.Once() } : kind == 1 ? second : made;

    static double Start(float[] x, int from)
    {
        var env = Heard.Envelope(x.Skip(from).Take(Heard.Rate / 5).ToArray(), 0.001);
        double top = env.Max();
        int peak = Array.IndexOf(env, top);
        int first = Array.FindIndex(env, v => v >= top - 20.0);
        return peak - first;
    }
}
