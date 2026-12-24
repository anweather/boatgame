using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// The sounds of the city under the sea as WAVs with no Unity (brief 336): `soundrender deep <folder> [hums|sums|rooms]` writes what its people say (ReefSpeaks), the sounds made from numbers (DeepRecipes, the whale's own song), and what the great grotto and the two bells of air give back, the bells asked of their own rock (CaveEcho over DeepField); clips.json beside them says where each loop and each take lies. For tools/deep-by-ear.
public static class DeepSounds
{
    const float Before = 0.15f, After = 0.25f, Guard = 0.08f;
    const int AnswerRate = 32000;
    const float Lined = 1.1f;

    static string F(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);

    static void Wav(string path, int rate, params float[][] sides)
    {
        int n = sides[0].Length, wide = sides.Length;
        using var w = new BinaryWriter(File.Create(path));
        w.Write(Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + n * wide * 2);
        w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);
        w.Write((short)wide);
        w.Write(rate);
        w.Write(rate * wide * 2);
        w.Write((short)(wide * 2));
        w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data"));
        w.Write(n * wide * 2);
        for (int i = 0; i < n; i++)
            foreach (var s in sides) w.Write((short)Math.Round(Math.Clamp(s[i], -1f, 1f) * 32767f));
    }

    static float[] Padded(float[] loop)
    {
        int a = (int)(Before * Noise.Rate), b = (int)(After * Noise.Rate);
        return loop.Skip(loop.Length - a).Concat(loop).Concat(loop.Take(b)).ToArray();
    }

    public static int Render(string folder, string only)
    {
        Directory.CreateDirectory(folder);
        var told = new SortedDictionary<string, string>();
        var jobs = new List<Action>();
        void Keep(string name, string json)
        {
            lock (told) told[name] = json;
        }
        void Whole(string name, float seconds) => Keep(name, $"{{\"file\":\"{name}.wav\",\"takes\":[[0,{F(seconds)}]]}}");

        if (only is null or "hums")
        {
            foreach (var (name, saying, family) in Said())
                jobs.Add(() =>
                {
                    var notes = ReefSpeaks.Of(saying, family);
                    var ears = new[] { ReefSpeaks.Hummed(notes, 0), ReefSpeaks.Hummed(notes, 1) };
                    float most = ears.Max(e => e.Max(Mathf.Abs)), gain = 0.8f / most;
                    foreach (var e in ears)
                        for (int i = 0; i < e.Length; i++) e[i] *= gain;
                    Wav(Path.Combine(folder, name + ".wav"), Noise.Rate, ears);
                    Whole(name, ears[0].Length / (float)Noise.Rate);
                });
        }
        if (only is null or "sums")
        {
            foreach (var r in DeepRecipes.Loops)
                jobs.Add(() =>
                {
                    string name = r.name.Substring(6).Split(' ')[0];
                    var made = r.Looped();
                    Wav(Path.Combine(folder, name + ".wav"), Noise.Rate, Padded(made));
                    Keep(name, $"{{\"file\":\"{name}.wav\",\"loop\":[{F(Before)},{F(made.Length / (double)Noise.Rate)}]}}");
                });
            foreach (var (name, takes) in DeepRecipes.Strokes)
                jobs.Add(() =>
                {
                    var sheet = new List<float>();
                    var at = new List<string>();
                    var guard = new float[(int)(Guard * Noise.Rate)];
                    foreach (var t in takes)
                    {
                        sheet.AddRange(guard);
                        var made = t.Once();
                        for (int i = 0; i < 200; i++) made[made.Length - 1 - i] *= i / 200f;
                        at.Add($"[{F(sheet.Count / (double)Noise.Rate)},{F(made.Length / (double)Noise.Rate)}]");
                        sheet.AddRange(made);
                    }
                    sheet.AddRange(guard);
                    Wav(Path.Combine(folder, name + ".wav"), Noise.Rate, sheet.ToArray());
                    Keep(name, $"{{\"file\":\"{name}.wav\",\"takes\":[{string.Join(",", at)}]}}");
                });
            jobs.Add(() =>
            {
                var song = WhaleRecipes.Song.Once();
                Wav(Path.Combine(folder, "whale.wav"), Noise.Rate, song);
                Whole("whale", song.Length / (float)Noise.Rate);
            });
        }
        if (only is null or "rooms")
        {
            jobs.Add(() =>
            {
                var sides = new[] { DeepRecipes.Grotto(false, AnswerRate), DeepRecipes.Grotto(true, AnswerRate) };
                Wav(Path.Combine(folder, "grotto.wav"), AnswerRate, sides);
                Keep("grotto", "{\"file\":\"grotto.wav\",\"answer\":1}");
            });
            var field = new DeepField(new DeepTown());
            foreach (bool upper in new[] { true, false }) jobs.Add(() => Bell(folder, field, upper, Keep));
        }
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 4 }, j => j());
        File.WriteAllText(Path.Combine(folder, $"clips{(only is null ? "" : "-" + only)}.json"), "{\n" + string.Join(",\n", told.Select(t => $"\"{t.Key}\":{t.Value}")) + "\n}\n");
        Console.WriteLine($"{told.Count} sounds in {Path.GetFullPath(folder)}");
        return 0;
    }

    static IEnumerable<(string, ReefSpeaks.Saying, int)> Said()
    {
        foreach (var s in new[] { ReefSpeaks.Saying.Warning, ReefSpeaks.Saying.Joy, ReefSpeaks.Saying.Net })
            yield return ("hum-" + s.ToString().ToLowerInvariant(), s, 0);
        yield return ("hum-alone", ReefSpeaks.Saying.Alone, ReefSpeaks.Lacking);
        yield return ("hum-sorrow", ReefSpeaks.Saying.Sorrow, ReefSpeaks.Lacking);
        yield return ("hum-asks", ReefSpeaks.Saying.Asks, 0);
        yield return ("hum-lullaby", ReefSpeaks.Saying.Lullaby, 5);
        yield return ("hum-town", ReefSpeaks.Saying.Town, 0);
        for (int f = 0; f < ReefSpeaks.Families; f++) yield return ($"hum-greeting-{f}", ReefSpeaks.Saying.Greeting, f);
    }

    static void Bell(string folder, DeepField field, bool upper, Action<string, string> keep)
    {
        var c = DeepRock.BellAt(upper);
        float Hollow(float x, float y, float z) => Mathf.Min(y - c.y, field.Off(new Vector3(x, y, z)) * 0.85f);
        int Wall(float x, float y, float z, float up) => y - c.y < 0.06f ? CaveWalls.Water : y - c.y > Lined ? CaveWalls.Broken : CaveWalls.Wet;
        float[] ear = { c.x + 0.5f, c.y + 0.32f, c.z + 0.3f }, from = { c.x - 1.1f, c.y + 0.6f, c.z - 0.5f };
        var h = CaveEcho.Heard(Hollow, Wall, from, ear, new[] { -0.7f, 0f, -0.7f }, 1.6f, 60f, 3000);
        var sides = new[] { CaveAnswer.Samples(h, false, AnswerRate), CaveAnswer.Samples(h, true, AnswerRate) };
        double all = 0;
        foreach (var s in sides) all += s.Sum(v => v * (double)v) / 2;
        float even = (float)(1 / Math.Sqrt(all));
        foreach (var s in sides)
            for (int i = 0; i < s.Length; i++) s[i] *= even * 0.9f;
        string name = upper ? "bell-upper" : "bell-lower";
        Wav(Path.Combine(folder, name + ".wav"), AnswerRate, sides);
        keep(name, $"{{\"file\":\"{name}.wav\",\"answer\":1}}");
        Console.WriteLine($"{name}: {h.hollow:0.0} m3 of air, nearest wall {h.nearest:0.0} m, dies in {h.Dies(0):0.00} s low, {h.Dies(1):0.00} middle, {h.Dies(2):0.00} high; {h.lost:P0} lost, peak {sides.Max(s => s.Max(Mathf.Abs)):0.00}");
    }
}
