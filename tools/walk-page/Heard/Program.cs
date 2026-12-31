using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine;

// The sounds of the walk page's three places of the voyage, from the game's own recipes and no recording: `walkheard <folder> [only=<part of a name>]` writes a WAV a clip (the reef, the falls, water along a hull, a rope wheel, terns, a hen, a bell under stone; for the Smoking Mountain the crater's breath, a great bellows, a furnace, and glass that rings) and the old song as the bay hears it: sixteen of the village, twice through, the first time ending in the air, so that the low home note is sung once, on the last word; song.json holds when each note is sung, for the mouths. Built against a clone that holds the song (feature/1628-song-and-storm-heard until it is merged): -p:Song=<the clone>.
public static class Program
{
    const float Peak = 0.84f, SongSeconds = 93f, Joined = 1.6f, Before = 0.15f, After = 0.25f;
    const int Voices = 16, HeldBack = 3, Leads = 0;

    public static int Main(string[] args)
    {
        NewSounds.On = true;
        NewSounds.Song = true;
        string folder = args[0], only = args.FirstOrDefault(a => a.StartsWith("only="))?.Substring(5);
        Directory.CreateDirectory(folder);
        var clips = new Dictionary<string, Func<float[]>>
        {
            ["village"] = VillageOnce,
            ["hum"] = () => Dull(SungVoice.Sing(SongRecipes.Mender, Line(1), 13f), 1500f),
            ["bell"] = Bell,
            ["reef"] = () => Laid(16f, t => t.Loop(WorldRecipes.Surf2.Looped(), 1f, 0.9f).Loop(WorldRecipes.SurfRun.Looped(), 0.5f, 0.95f)),
            ["shore"] = () => Laid(12f, t => t.Loop(SeaRecipes.Sea2.Looped(), 0.5f, 0.8f).Loop(WorldRecipes.SurfRun.Looped(), 0.35f, 0.8f)),
            ["falls"] = () => Laid(12f, t => t.Loop(WorldRecipes.Falls2.Looped(), 1f, 0.92f)),
            ["stream"] = () => Laid(12f, t => t.Loop(WorldRecipes.Stream2.Looped(), 1f, 1f)),
            ["hull"] = () => Laid(16f, t => t.Loop(SeaRecipes.Hull2.Looped(), 1f, 0.9f)),
            ["ropes"] = () => Laid(20f, t => t.Loop(SeaRecipes.Creak2.Looped(), 1f, 0.8f)),
            ["wind"] = () => Laid(16f, t => t.Loop(SeaRecipes.Wind2.Looped(), 1f, 1f)),
            ["fire"] = () => Laid(12f, t => t.Loop(WorldRecipes.Fire2.Looped(), 1f, 1f)),
            ["wheel"] = Wheel,
            ["crater"] = Crater,
            ["furnace"] = () => Laid(8f, t => t.Loop(WorldRecipes.Fire2.Looped(), 0.8f, 0.85f).Loop(Roar(9.6f), 0.6f, 1f)),
            ["bellows"] = () => Strokes(1.5f, 4, (t, k) => t.Once(Bellows(k), 0.02, 1f)),
            ["glass"] = () => Strokes(1.3f, 8, (t, k) => t.Once(Glass(k), 0.02, 1f)),
            ["tern"] = () => Strokes(1.1f, 6, (t, k) => t.Once(WorldRecipes.Tern2.Once(), 0.02, 1f, 0.94f + 0.03f * k).Once(WorldRecipes.Tern2.Once(), 0.3 + 0.03 * k, k % 2 == 0 ? 0.6f : 0f, 0.98f + 0.02f * k)),
            ["hen"] = () => Strokes(1.5f, 6, (t, k) => t.Once(Hen(k), 0.02, 1f)),
        };
        Parallel.ForEach(clips.Where(c => only == null || c.Key.Contains(only)), new ParallelOptions { MaxDegreeOfParallelism = 3 }, c =>
        {
            var made = new Track(1f / Noise.Rate);
            float[] data = Level(c.Value());
            var whole = new Track(data.Length / (float)Noise.Rate);
            Array.Copy(data, whole.data, Math.Min(data.Length, whole.data.Length));
            whole.Write(Path.Combine(folder, c.Key + ".wav"));
            Console.WriteLine($"{c.Key}: {data.Length / (float)Noise.Rate:0.0} s");
        });
        File.WriteAllText(Path.Combine(folder, "song.json"), JsonSerializer.Serialize(new { notes = Mouths(Lead()), hum = Mouths(Line(1)) }));
        return 0;
    }

    static float[] Level(float[] data)
    {
        float most = data.Max(v => Math.Abs(v));
        return data.Select(v => v * Peak / Math.Max(1e-6f, most)).ToArray();
    }

    static float[] Laid(float seconds, Func<Track, Track> how) => Round(how(new Track(seconds + Joined)).data, seconds);

    static float[] Round(float[] data, float seconds)
    {
        int n = (int)(seconds * Noise.Rate), over = (int)(Joined * Noise.Rate), before = (int)(Before * Noise.Rate), after = (int)(After * Noise.Rate);
        var loop = new float[n];
        for (int i = 0; i < n; i++)
        {
            float u = i < over ? i / (float)over : 1f;
            loop[i] = data[i] * Mathf.Sqrt(u) + (u < 1f ? data[n + i] * Mathf.Sqrt(1f - u) : 0f);
        }
        return Enumerable.Range(0, before + n + after).Select(i => loop[(i - before + n) % n]).ToArray();
    }

    static float[] Strokes(float each, int takes, Func<Track, int, Track> how) => Enumerable.Range(0, takes).SelectMany(k => how(new Track(each), k).data).ToArray();

    static float[] Dull(float[] clip, float hz)
    {
        float a = 0f, b = 0f, k = Noise.Pass(hz);
        return clip.Select(v => Noise.Low(ref b, Noise.Low(ref a, v, k), k)).ToArray();
    }

    static Sung[] Line(int lines) => OldSong.Timed(SongRecipes.HumBar, 0.4f, 0, lines, 0.22f, 0.03f, 71u);

    static SungNote At(SungNote n, int degree) => new(n.word, degree, n.eighths, n.onset, n.vowel, n.coda);

    static Sung[] Lead()
    {
        var notes = OldSong.Timed(SongRecipes.VillageBar, 1f, 0, 8, 0.1f, 0.035f, 5u);
        for (int i = 0; i < notes.Length; i++)
            if (notes[i].note.degree == 0 && notes[i].line == HeldBack) notes[i].note = At(notes[i].note, 2);
        return notes;
    }

    static float[] VillageOnce()
    {
        var sum = new float[(int)(SongSeconds * Noise.Rate)];
        Parallel.For(0, Voices, new ParallelOptions { MaxDegreeOfParallelism = 3 }, k =>
        {
            float U(int part) => Seeded.Unit(1629, k, part);
            int joins = Joins(k);
            float late = k == Leads ? 0f : 0.01f + 0.1f * U(9), near = k == Leads ? 1f : 0.35f + 0.5f * U(10);
            var own = Array.FindAll(Lead(), n => n.line >= joins);
            for (int i = 0; i < own.Length; i++)
            {
                own[i].at += late * (0.6f + 0.8f * Seeded.Unit(1630 + k, i, 0));
                if (!own[i].last || own[i].line != 7) continue;
                own[i].lasts += 3.2f + 1.3f * U(11);
                if (k % 5 == 3) own[i].note = At(own[i].note, 7);
                else if (k % 5 == 4) own[i].note = At(own[i].note, 4);
            }
            var voice = SungVoice.Sing(SongRecipes.Villager(k), own, SongSeconds);
            float low = 0f, dull = Noise.Pass(1800f + 5000f * near);
            for (int i = 0; i < voice.Length; i++) voice[i] = near * Noise.Low(ref low, voice[i], dull);
            lock (sum)
                for (int i = 0; i < sum.Length; i++) sum[i] += voice[i];
        });
        var echoed = Echoes.In(Echoes.Arch, sum);
        for (int i = 0; i < echoed.Length; i++) echoed[i] *= Mathf.Clamp01((echoed.Length - i) / (2.5f * Noise.Rate));
        return echoed;
    }

    static int Joins(int k) => k == 0 ? 0 : k < 4 ? 1 : k < 9 ? 2 : 4;

    static float[][] Mouths(Sung[] notes) => notes.Select((n, i) => new[]
    {
        MathF.Round(n.at, 2), MathF.Round(n.lasts + (n.last && i == notes.Length - 1 && n.line == 7 ? 3.6f : 0f), 2), n.line, n.note.vowel switch { "a" or "aw" or "ah" or "ae" => 1f, "o" or "e" => 0.75f, "u" or "uh" => 0.5f, _ => 0.4f }, n.note.degree,
    }).ToArray();

    static float[] Bell()
    {
        var struck = new float[(int)(11f * Noise.Rate)];
        uint seed = 9u;
        float White() => ((seed = seed * 1664525u + 1013904223u) >> 8) / 8388608f - 1f;
        for (int i = 0; i < struck.Length; i++)
        {
            float t = i / (float)Noise.Rate;
            struck[i] = Noise.Knock(t, 147f, 3.4f) + 0.5f * Noise.Knock(t, 147.7f, 3.1f) + 0.7f * Noise.Knock(t, 294f, 2.2f) + 0.45f * Noise.Knock(t, 350f, 1.6f) + 0.4f * Noise.Knock(t, 441f, 1.2f) + 0.3f * Noise.Knock(t, 588f * 1.01f, 0.9f) + 0.18f * Noise.Knock(t, 880f * 1.02f, 0.4f) + 0.1f * Noise.Knock(t, 1330f, 0.2f) + 0.2f * White() * Noise.Decay(t, 0.004f);
        }
        var under = Echoes.In(Echoes.Arch, struck);
        for (int i = 0; i < under.Length; i++) under[i] *= Mathf.Clamp01((under.Length - i) / (1.5f * Noise.Rate));
        return under;
    }

    static float[] Wheel()
    {
        const float turn = 1.6f;
        var creak = SeaRecipes.Creak2.Looped();
        var track = new Track(turn * 8f);
        for (int k = 0; k < 8; k++)
        {
            float U(int part) => Seeded.Unit(771, k, part);
            track.Once(DeedRecipes.Knock2.Once(), k * turn + 0.05, 0.35f + 0.1f * U(0), 1.5f + 0.1f * U(1)).Once(DeedRecipes.Knock2.Once(), k * turn + 0.85, 0.2f, 1.7f);
        }
        float phase = 0f, low = 0f, high = 0f;
        for (int i = 0; i < track.data.Length; i++)
        {
            float t = i / (float)Noise.Rate, u = t / turn % 1f, swell = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(u * Mathf.PI * 2f - 0.4f)), 2f);
            phase += (46f + 34f * u) / Noise.Rate;
            if (phase >= 1f)
            {
                phase -= 1f;
                low = 1f;
            }
            low *= 0.94f;
            high += (low - high) * 0.3f;
            track.data[i] += (low - high * 0.7f) * swell * 0.5f + creak[(int)(i * 1.3f) % creak.Length] * 0.25f;
        }
        return Round(track.data, turn * 7f);
    }

    static Func<float> Whites(uint seed) => () => ((seed = seed * 1664525u + 1013904223u) >> 8) / 8388608f - 1f;

    static float Swells(float u) => Mathf.Max(0f, Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI));

    static float[] Roar(float seconds)
    {
        var white = Whites(31u);
        var made = new float[(int)(seconds * Noise.Rate)];
        float low = 0f, lower = 0f, flutter = 0f;
        for (int i = 0; i < made.Length; i++)
        {
            flutter += (white() - flutter) * Noise.Pass(7f);
            float x = Noise.Low(ref low, white(), Noise.Pass(620f));
            made[i] = (x - Noise.Low(ref lower, x, Noise.Pass(110f))) * (1f + 9f * flutter);
        }
        return made;
    }

    static float[] Crater()
    {
        const float breath = 7.5f;
        var white = Whites(17u);
        var made = new float[(int)((breath * 2f + Joined) * Noise.Rate)];
        float a = 0f, b = 0f, c = 0f, d = 0f, deep = 0f, deeper = 0f, stones = 0f, grit = 0f, falls = 0f;
        for (int i = 0; i < made.Length; i++)
        {
            float t = i / (float)Noise.Rate, u = t / breath % 1f, second = (int)(t / breath) % 2 == 1 ? 0.86f : 1f;
            float draws = Mathf.Pow(Swells(u / 0.36f), 1.6f) * 0.34f, gives = Mathf.Pow(Swells((u - 0.4f) / 0.6f), 1.3f) * second;
            float wide = 230f + 300f * draws + 520f * gives, x = Noise.Low(ref b, Noise.Low(ref a, white(), Noise.Pass(wide)), Noise.Pass(wide));
            x -= Noise.Low(ref c, x, Noise.Pass(95f));
            float under = Noise.Low(ref deeper, Noise.Low(ref deep, white(), Noise.Pass(78f)), Noise.Pass(78f));
            if (white() > 0.9996f - 0.0006f * gives) falls = 0.5f + 0.5f * Mathf.Abs(white());
            falls *= 0.9985f;
            float rolls = white() * falls;
            stones = Noise.Low(ref d, rolls, Noise.Pass(1500f)) - Noise.Low(ref grit, rolls, Noise.Pass(420f));
            made[i] = x * (0.16f + 1.6f * draws + 2.1f * gives) + under * (1.1f + 2.4f * gives) + stones * 0.1f;
        }
        return Round(made, breath * 2f);
    }

    static float[] Bellows(int k)
    {
        float U(int part) => Seeded.Unit(1207, k, part);
        var white = Whites(101u + (uint)k);
        var made = new float[(int)(1.45f * Noise.Rate)];
        float a = 0f, b = 0f, c = 0f, d = 0f, phase = 0f, creak = 0f, wet = 0f;
        float lasts = 0.62f + 0.1f * U(0), high = 900f + 260f * U(1);
        for (int i = 0; i < made.Length; i++)
        {
            float t = i / (float)Noise.Rate, u = Mathf.Clamp01(t / lasts), push = Mathf.Pow(Swells(u), 0.8f), after = Mathf.Clamp01((t - 0.12f) / 0.3f) * Mathf.Exp(-Mathf.Max(0f, t - lasts) * 4.2f);
            float jet = Noise.Low(ref a, white(), Noise.Pass(high * (0.7f + 0.7f * push))), breath = jet - Noise.Low(ref b, jet, Noise.Pass(380f));
            float roar = Noise.Low(ref c, white(), Noise.Pass(420f)), fire = roar - Noise.Low(ref d, roar, Noise.Pass(120f));
            phase += (38f + 50f * u + 9f * Mathf.Sin(t * 31f)) / Noise.Rate;
            if (phase >= 1f)
            {
                phase -= 1f;
                creak = 1f;
            }
            creak *= 0.93f;
            wet += (creak - wet) * 0.35f;
            made[i] = breath * push * 1.5f + fire * after * 1.9f + (creak - wet) * push * 0.22f + 0.3f * Noise.Knock(t, 172f + 22f * U(2), 0.05f) + (t > lasts ? 0.22f * Noise.Knock(t - lasts, 128f + 14f * U(3), 0.07f) : 0f);
            made[i] *= Mathf.Clamp01((made.Length - i) / (0.12f * Noise.Rate));
        }
        return made;
    }

    static readonly float[] Rings = { 1046.5f, 1174.7f, 1396.9f, 1568f, 1760f, 2093f, 1318.5f, 2349.3f };

    static float[] Glass(int k)
    {
        float U(int part) => Seeded.Unit(2203, k, part);
        var made = new float[(int)(1.27f * Noise.Rate)];
        void Rung(float at, float hz, float loud)
        {
            for (int i = (int)(at * Noise.Rate); i < made.Length; i++)
            {
                float t = i / (float)Noise.Rate - at;
                made[i] += loud * (Noise.Knock(t, hz, 0.42f) + 0.55f * Noise.Knock(t, hz * 1.0031f, 0.36f) + 0.34f * Noise.Knock(t, hz * 2.32f, 0.16f) + 0.16f * Noise.Knock(t, hz * 4.25f, 0.06f));
            }
        }
        Rung(0f, Rings[k], 0.8f);
        if (k % 2 == 1) Rung(0.11f + 0.09f * U(0), Rings[(k + 3) % Rings.Length] * 1.004f, 0.5f);
        if (k % 4 == 3) Rung(0.31f + 0.12f * U(1), Rings[(k + 6) % Rings.Length], 0.35f);
        for (int i = 0; i < made.Length; i++) made[i] *= Mathf.Clamp01((made.Length - i) / (0.2f * Noise.Rate));
        return made;
    }

    static float[] Hen(int k)
    {
        float U(int part) => Seeded.Unit(887, k, part);
        var made = new float[(int)(1.4f * Noise.Rate)];
        int clucks = k % 3 == 2 ? 1 : 2 + (int)(U(0) * 2.9f);
        float at = 0.03f;
        for (int c = 0; c < clucks; c++)
        {
            bool long_ = k % 3 == 2 || c == clucks - 1 && k % 2 == 0;
            float lasts = long_ ? 0.42f + 0.2f * U(10 + c) : 0.07f + 0.03f * U(10 + c), from = 420f + 90f * U(20 + c), to = long_ ? from * 0.8f : from * 1.35f, phase = 0f;
            var band = new float[6];
            for (int i = 0; i < lasts * Noise.Rate; i++)
            {
                int o = (int)(at * Noise.Rate) + i;
                if (o >= made.Length) break;
                float u = i / (lasts * Noise.Rate), hz = Mathf.Lerp(from, to, u) * (1f + (long_ ? 0.05f * Mathf.Sin(i / (float)Noise.Rate * 160f) : 0f));
                phase = (phase + hz / Noise.Rate) % 1f;
                float saw = phase < 0.35f ? 1f - phase / 0.35f : 0f, x = saw * Mathf.Sin(u * Mathf.PI) * (long_ ? 0.55f : 1f);
                float f1 = Noise.Low(ref band[0], x, Noise.Pass(1700f)) - Noise.Low(ref band[1], x, Noise.Pass(600f)), f2 = Noise.Low(ref band[2], x, Noise.Pass(3200f)) - Noise.Low(ref band[3], x, Noise.Pass(2200f));
                made[o] += f1 + 0.6f * f2;
            }
            at += lasts + 0.09f + 0.12f * U(30 + c);
        }
        return made;
    }
}
