using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The voices round the fire of P17's page, as WAV files: each line of the old song by the village, by the one who brings it and by both together, all in one key and one timing so any two may be laid on each other; each guest humming aboard; the breath a singer draws before a line that does not come; and the fire, the surf, the sea and the birds, from the game's own recipes. Built against a checkout of feature/1628-song-and-storm-heard (README.md beside). Run by p17voices <folder>.
public static class Voices
{
    const float Bar = 2.55f, Starts = 1.1f, Sway = 0.2f, Tail = 1.6f, HomeHeld = 1.5f;

    static readonly Dictionary<string, Singer> People = new()
    {
        ["mender"] = new() { home = 220f, size = 1.12f, breath = 1.5f, soft = 0.4f, tremble = 17f, trembleHz = 4.8f, slide = 0.045f, loose = 1.4f, words = 0.95f, age = 0.7f, seed = 71u },
        ["boatwright"] = new() { home = 110f, size = 0.97f, breath = 1.1f, soft = 0.42f, tremble = 12f, trembleHz = 5.2f, slide = 0.036f, loose = 1.4f, words = 0.9f, seed = 137u },
        ["weaver"] = new() { home = 220f, size = 1.17f, breath = 1.2f, soft = 0.46f, tremble = 15f, trembleHz = 5.5f, slide = 0.034f, loose = 1.3f, words = 0.85f, seed = 211u },
        ["old man"] = new() { home = 110f, size = 0.93f, breath = 1.5f, soft = 0.55f, tremble = 11f, trembleHz = 4.6f, slide = 0.048f, loose = 1.8f, words = 0.8f, age = 0.75f, seed = 307u },
        ["girl"] = new() { home = 220f, size = 1.31f, breath = 1.2f, soft = 0.6f, tremble = 4f, trembleHz = 5.8f, slide = 0.034f, loose = 1.7f, words = 0.8f, seed = 401u },
        ["fisher"] = new() { home = 110f, size = 1.01f, breath = 1f, soft = 0.5f, tremble = 10f, trembleHz = 5.6f, slide = 0.032f, loose = 1.3f, words = 0.8f, seed = 509u },
        ["planer"] = new() { home = 110f, size = 0.96f, breath = 1.1f, soft = 0.34f, tremble = 9f, trembleHz = 5f, slide = 0.034f, loose = 1.5f, words = 1f, push = 0.6f, seed = 613u },
        ["hens"] = new() { home = 220f, size = 1.08f, breath = 1.9f, soft = 0.48f, tremble = 22f, trembleHz = 4.5f, slide = 0.052f, loose = 1.2f, words = 1f, age = 0.65f, seed = 719u },
        ["bell"] = new() { home = 220f, size = 1.27f, breath = 1.3f, soft = 0.44f, tremble = 3f, trembleHz = 5.7f, slide = 0.036f, loose = 1.4f, words = 1f, seed = 821u },
        ["seedlings"] = new() { home = 110f, size = 0.98f, breath = 1.5f, soft = 0.56f, tremble = 11f, trembleHz = 4.9f, slide = 0.044f, loose = 1.5f, words = 1f, age = 0.1f, seed = 907u },
        ["boat"] = new() { home = 220f, size = 1.09f, breath = 1.2f, soft = 0.3f, tremble = 13f, trembleHz = 5.2f, slide = 0.033f, loose = 1.2f, words = 1f, age = 0.2f, seed = 1013u },
    };

    static readonly (string who, float near, float late)[] Village = { ("mender", 1f, 0f), ("boatwright", 0.8f, 0.05f), ("weaver", 0.62f, 0.035f), ("old man", 0.6f, 0.11f), ("girl", 0.42f, 0.075f), ("fisher", 0.5f, 0.09f) };

    static readonly (string who, int line)[] Guests = { ("hens", 3), ("bell", 1), ("seedlings", 0), ("boat", 0) };

    static Sung[] Notes(int line)
    {
        var notes = OldSong.Timed(Bar, Starts, line, 1, Sway, 0.03f, 41u + (uint)line);
        if (line == 3) notes[^1].lasts += HomeHeld;
        return notes;
    }

    static float Seconds(int line) => Notes(line)[^1].Ends + Tail;

    static float[] Sings(string who, int line, float late = 0f, bool hum = false)
    {
        var singer = People[who];
        if (hum)
        {
            singer.hum = true;
            singer.soft = Mathf.Min(singer.soft, 0.2f);
            singer.age *= 0.6f;
        }
        var notes = Notes(line);
        for (int i = 0; i < notes.Length; i++) notes[i].at += late * (0.6f + 0.8f * Seeded.Unit(1731, i, (int)singer.seed));
        return SungVoice.Sing(singer, notes, Seconds(line));
    }

    static float[] Together(int line)
    {
        var sum = new float[(int)(Seconds(line) * Noise.Rate)];
        foreach (var (who, near, late) in Village)
        {
            var voice = Sings(who, line, late);
            float low = 0f, dull = Noise.Pass(2200f + 4600f * near);
            for (int i = 0; i < sum.Length; i++) sum[i] += near * Noise.Low(ref low, voice[i], dull);
        }
        return sum;
    }

    static float[] BreathOnly(float[] line, float notes)
    {
        int ends = (int)((notes - 0.09f) * Noise.Rate), fades = (int)(0.05f * Noise.Rate);
        var made = new float[ends + Noise.Rate];
        for (int i = 0; i < ends; i++) made[i] = line[i] * Mathf.Clamp01((ends - i) / (float)fades);
        return made;
    }

    static void Write(string folder, string name, float[] made)
    {
        float most = 1e-6f;
        foreach (float v in made) most = Math.Max(most, Math.Abs(v));
        var track = new Track(made.Length / (float)Noise.Rate);
        for (int i = 0; i < track.data.Length; i++) track.data[i] = made[i] * 0.7f / most;
        track.Write(Path.Combine(folder, name + ".wav"));
    }

    public static int Main(string[] args)
    {
        string folder = args[0];
        Directory.CreateDirectory(folder);
        NewSounds.On = true;
        var works = new List<Action>();
        for (int l = 0; l < 4; l++)
        {
            int line = l;
            works.Add(() =>
            {
                var sung = Together(line);
                Write(folder, $"village-{line + 1}", Echoes.In(Echoes.Open, sung));
                if (line == 0) Write(folder, "breath", Echoes.In(Echoes.Open, BreathOnly(sung, Notes(0)[0].at)));
            });
        }
        foreach (var guest in Guests)
        {
            works.Add(() => Write(folder, guest.who, Echoes.In(Echoes.Open, Sings(guest.who, guest.line))));
            works.Add(() => Write(folder, guest.who + "-hum", Echoes.In(Echoes.Open, Sings(guest.who, guest.line, 0f, true))));
        }
        works.Add(() => Write(folder, "planer", Echoes.In(Echoes.Open, Sings("planer", 2))));
        works.Add(() => Write(folder, "fire", new Track(38f).Loop(WorldRecipes.Fire2.Looped(), 1f, 1f).data));
        works.Add(() => Write(folder, "sea", new Track(32f).Loop(SeaRecipes.Sea2.Looped(), 1f, 0.9f).Loop(SeaRecipes.Hull2.Looped(), 0.5f, 0.85f).data));
        works.Add(() => Write(folder, "surf", new Track(32f).Loop(WorldRecipes.Surf2.Looped(), t => 0.55f + 0.45f * Mathf.Sin((float)(t * Math.PI * 2.0 / 8.0)), _ => 0.9f).data));
        works.Add(() => Write(folder, "creak", new Track(32f).Loop(SeaRecipes.Creak2.Looped(), 1f, 0.8f).data));
        Parallel.Invoke(new ParallelOptions { MaxDegreeOfParallelism = 4 }, works.ToArray());
        for (int l = 0; l < 4; l++) Console.WriteLine($"line {l + 1}: " + string.Join("  ", Notes(l).Select(n => FormattableString.Invariant($"{n.note.word} {n.at:0.00}"))) + FormattableString.Invariant($"  ends {Notes(l)[^1].Ends:0.00}"));
        Console.WriteLine($"{works.Count} made in {folder}");
        return 0;
    }
}
