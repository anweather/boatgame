// Experiment #1339: does thunder that builds and rolls in lumps, longer and duller the farther the strike, sound like real thunder? Two strikes heard 1, 3 and 8 km off, as the game plays them now (one rumble that hits at full), behind -sound-2 (E1338's rolls) and made from the bolt's own crooked channel (ThunderTrial), written as WAVs with each strike's build, length, lumps, swing and bands; with "page" it writes the shared listening page of the four sound experiments.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static class Program
{
    const float Level = 0.5f, Apart = 24f;
    static readonly (string name, float km)[] Distances = { ("near", 1f), ("middle", 3f), ("far", 8f) };

    static int Main(string[] args)
    {
        if (args.Length >= 3 && args[0] == "page")
        {
            Heard.WritePage(args[1], args[2], new[] { "1339", "1338", "1340", "1430" });
            Console.WriteLine($"listening page in {Path.GetFullPath(Path.Combine(args[2], "listen.html"))}");
            return 0;
        }
        string out_ = Path.Combine(args.Length > 0 ? args[0] : "unity/Builds/sound/sounds2", "1339");
        Directory.CreateDirectory(out_);
        var rows = new List<Row>();
        foreach (var (name, km) in Distances)
        {
            float metres = km * 1000f;
            foreach (var (label, kind) in new[] { ("Now", 0), ("-sound-2", 1), ("New", 2) })
            {
                var track = new Track(2f * Apart);
                for (int strike = 0; strike < 2; strike++)
                {
                    double at = strike == 0 ? 0.0 : 0.3;
                    foreach (var (clip, loud) in Played(kind, metres, at, strike))
                        track.Once(clip, 0.3 + strike * Apart, loud * Level);
                }
                string file = $"thunder-{name}-{Slug(label)}.wav";
                track.Write(Path.Combine(out_, file));
                var lines = new List<string>();
                for (int strike = 0; strike < 2; strike++)
                {
                    float from = 0.3f + strike * Apart, to = from + Apart - 0.5f;
                    var (rise, length, lumps, swing) = Heard.Roll(track.data, from, to);
                    var part = track.data.Skip((int)(from * Heard.Rate)).Take((int)((to - from) * Heard.Rate)).ToArray();
                    var (shares, bright, _) = Heard.Bands(part);
                    lines.Add($"strike {strike + 1}: builds {Heard.N(rise, 2)} s, rolls {Heard.N(length, 1)} s in {lumps} lumps, swings {Heard.N(swing, 1)} dB; middle {Heard.N(bright)} Hz; 100 Hz-1 kHz {Heard.N(shares[1] + shares[2])}%, under 100 Hz {Heard.N(shares[0])}%");
                }
                Console.WriteLine($"{file}: {string.Join(" | ", lines)}");
                rows.Add(new Row($"{label}, {km} km", file, lines.ToArray()));
            }
        }
        Heard.WriteSection(out_, new Section("1339", "Thunder that builds and rolls (#1339)", new[]
        {
            "Two strikes each, 24 s apart, heard 1 km, 3 km and 8 km off, as loud as the game plays them; each clip starts as the first sound arrives (the game waits out the gap after the flash).",
            "Real thunder (two recordings measured in T179): builds over 0.8 to 9.6 s, swings 18 to 24 dB, 51 to 84% of its energy in 100 Hz-1 kHz (a near one 84%, a far one 51% with 42% under 100 Hz). Listen for: the near crack and then the roll; at 8 km a slow low build with no crack; lumps you could count."
        }, rows.ToArray()));
        return 0;
    }

    static IEnumerable<(float[] clip, float loud)> Played(int kind, float metres, double at, int strike)
    {
        if (kind < 2)
        {
            NewSounds.On = kind == 1;
            var heard = ThunderSound.Heard(metres, at);
            var made = heard.Select(h => (ThunderSound.Samples(h.name), h.loud)).ToList();
            NewSounds.On = false;
            return made;
        }
        NewSounds.On = true;
        var old = ThunderSound.Heard(metres, at)[0];
        var oldClip = ThunderSound.Samples(old.name);
        NewSounds.On = false;
        var clip = ThunderTrial.Roll(metres, strike + (int)(metres / 1000f) * 10);
        float gain = Heard.Rms(oldClip.Take(10 * Heard.Rate).ToArray()) / Math.Max(Heard.Rms(clip.Take(10 * Heard.Rate).ToArray()), 1e-9f);
        return new[] { (Heard.Scaled(clip, gain), old.loud) };
    }

    static string Slug(string label) => label.TrimStart('-').ToLowerInvariant().Replace(' ', '-');
}
