using System;
using UnityEngine;

// The old song's clips behind -song (#1628), as recipes like any other sound's: hummed by one at home, its first line on the shrine's shell, a verse from each of five cities, four rowers each a clip of their own (placed where each sits, never starting together), and the whole village under the arch. The game asks for them by name (AskedRecipes); the pieces to listen to, with the sea and the oars round them, are core/SoundRender's.
public static class SongRecipes
{
    public const string Group = "Song", Hum = "Song: hum", Shell = "Song: shell", Bone = "Song: bone", Stilts = "Song: stilts", Caps = "Song: caps", Ropes = "Song: ropes", Giant = "Song: giant", Village = "Song: village";
    public const float HumBar = 2.3f, ShellBar = 2.5f, BoneBar = 2.5f, StiltBar = 2f, CapBar = 1.9f, RopeBar = 1.4f, GiantBar = 2.7f, RowBar = 1.8f, VillageBar = 2.4f;
    public const int Rowers = 4, Villagers = 16;

    public static SoundRecipe[] Played => NewSounds.Song ? All : Array.Empty<SoundRecipe>();

    static SoundRecipe Whole(string name, float seconds, uint seed, Func<float[]> make) => new(name, seconds, seed, (ref Maker m) =>
    {
        m.bank ??= make();
        return m.bank[Mathf.Min(m.bank.Length - 1, Mathf.RoundToInt(m.t * Noise.Rate))];
    });

    public static Singer Mender => new() { home = 207f, size = 1.14f, breath = 1f, soft = 0.12f, tremble = 18f, trembleHz = 4.7f, slide = 0.042f, loose = 1f, hum = true, seed = 71u };

    static readonly Singer[] rowers =
    {
        new() { home = 123.5f, size = 1f, breath = 0.9f, soft = 0.35f, tremble = 13f, trembleHz = 5.3f, slide = 0.03f, loose = 1f, words = 0.8f, push = 1f, seed = 101u },
        new() { home = 247f, size = 1.15f, breath = 1f, soft = 0.45f, tremble = 16f, trembleHz = 5.6f, slide = 0.032f, loose = 1.1f, words = 0.8f, push = 0.7f, seed = 211u },
        new() { home = 123.5f, size = 0.94f, breath = 1.3f, soft = 0.55f, tremble = 9f, trembleHz = 4.7f, slide = 0.045f, loose = 1.7f, words = 0.6f, age = 0.5f, push = 1.1f, seed = 307u },
        new() { home = 247f, size = 1.2f, breath = 1.2f, soft = 0.6f, tremble = 10f, trembleHz = 5.9f, slide = 0.036f, loose = 1.4f, words = 0.7f, push = 0.6f, seed = 401u },
    };

    public static readonly float[] RowerLate = { 0f, 0.055f, 0.11f, 0.075f };

    public static readonly int[] RowerJoins = { 0, 1, 2, 3 };

    public static readonly SoundRecipe[] Crew = Rowed();

    public static readonly SoundRecipe[] All = Every();

    public static float VerseSeconds(float bar) => OldSong.Bars * bar;

    static SoundRecipe[] Rowed()
    {
        var made = new SoundRecipe[Rowers];
        for (int i = 0; i < Rowers; i++)
        {
            var who = rowers[i];
            made[i] = Whole("Song: rower " + (i + 1), VerseSeconds(RowBar) + 1f, who.seed, () => Echoes.In(Echoes.Open, SungVoice.Sing(who, OldSong.Timed(RowBar, 0.5f, 0, 4, 0f, 0.03f, who.seed), VerseSeconds(RowBar) + 1f)));
        }
        return made;
    }

    static SoundRecipe[] Every()
    {
        var all = new System.Collections.Generic.List<SoundRecipe>
        {
            Whole(Hum, 41f, 71u, () => Echoes.In(Echoes.Hut, SungVoice.Sing(Mender, OldSong.Timed(HumBar, 0.8f, 0, 4, 0.22f, 0.03f, 71u), 41f))),
            Whole(Shell, 15f, 73u, () => Echoes.In(Echoes.Cliffs, SongPlayers.Shell(OldSong.Timed(ShellBar, 0.3f, 0, 1, 0.15f, 0.015f, 73u), 185f, 15f, 73u))),
            Whole(Bone, 56f, 79u, BoneVerse),
            Whole(Stilts, 35f, 83u, () => Echoes.In(Echoes.Open, SongPlayers.Stilts(OldSong.Timed(StiltBar, 0.4f, 0, 4, 0f, 0.008f, 83u), 233f, 35f, StiltBar, 83u))),
            Whole(Caps, 33f, 89u, () => Echoes.In(Echoes.Hut, SongPlayers.Caps(OldSong.Timed(CapBar, 0.6f, 0, 4, 0f, 0.012f, 89u), 139f, 33f, CapBar, 89u))),
            Whole(Ropes, 25f, 97u, () => Echoes.In(Echoes.Hull, SongPlayers.Ropes(OldSong.Timed(RopeBar, 0.3f, 0, 4, 0f, 0.006f, 97u), 98f, 25f, RopeBar, 97u))),
            Whole(Giant, 52f, 103u, GiantVerse),
        };
        all.AddRange(Crew);
        all.Add(Whole(Village, 91f, 113u, VillageSings));
        return all.ToArray();
    }

    static float[] BoneVerse()
    {
        const float seconds = 56f;
        var lines = new System.Collections.Generic.List<Sung>();
        var back = new System.Collections.Generic.List<Sung>();
        float at = 0.6f;
        for (int l = 0; l < 4; l++)
        {
            var line = OldSong.Timed(BoneBar, at, l, 1, 0.12f, 0.015f, 79u + (uint)l);
            lines.AddRange(line);
            float shift = line[line.Length - 1].Ends + 0.35f - line[line.Length - 2].at;
            for (int i = line.Length - 2; i < line.Length; i++)
            {
                var given = line[i];
                given.at += shift;
                given.lasts = Mathf.Min(given.lasts, 1.7f);
                given.first = i == line.Length - 2;
                back.Add(given);
            }
            at = line[line.Length - 1].Ends + 3.2f;
        }
        var flute = SongPlayers.Flute(lines.ToArray(), 294f, seconds, 79u);
        var second = SongPlayers.Flute(back.ToArray(), 294f, seconds, 181u);
        float low = 0f, dull = Noise.Pass(1500f);
        for (int i = 0; i < flute.Length; i++) flute[i] += 0.42f * Noise.Low(ref low, second[i], dull);
        return Echoes.In(Echoes.Ribs, flute);
    }

    static float[] GiantVerse()
    {
        const float seconds = 52f;
        var notes = OldSong.Timed(GiantBar, 2.6f, 0, 4, 0.2f, 0.02f, 103u);
        var made = SongPlayers.Pipes(notes, 116.5f, seconds, 103u);
        var breath = SongPlayers.Breath(notes, seconds, 107u);
        var beats = new System.Collections.Generic.List<float>();
        foreach (var n in notes)
            if (n.first && n.eighth % 2 == 0 || n.last) beats.Add(n.at);
        var drum = SongPlayers.Drum(beats.ToArray(), 58f, 0.5f, seconds, 109u);
        for (int i = 0; i < made.Length; i++) made[i] += 1.1f * breath[i] + drum[i];
        return Echoes.In(Echoes.Open, made);
    }

    public static Singer Villager(int k)
    {
        float U(int part) => global::Seeded.Unit(1628, k, part);
        bool low = k % 2 == 1, child = k == 6 || k == 12, old = k == 0 || k == 9;
        return new Singer
        {
            home = child || !low ? 220f : 110f, size = child ? 1.32f : low ? 0.93f + 0.1f * U(0) : 1.1f + 0.1f * U(0), breath = 0.8f + 0.7f * U(1), soft = child ? 0.6f : 0.3f + 0.4f * U(2),
            tremble = child ? 5f : 8f + 14f * U(3), trembleHz = 4.7f + 1.4f * U(4), slide = 0.028f + 0.022f * U(5), loose = 1.1f + 0.9f * U(6), words = 0.55f + 0.25f * U(7), age = old ? 0.8f : 0.15f * U(8), seed = 1000u + 97u * (uint)k,
        };
    }

    static float[] VillageSings()
    {
        const float seconds = 91f;
        var sum = new float[(int)(seconds * Noise.Rate)];
        for (int k = 0; k < Villagers; k++)
        {
            float U(int part) => global::Seeded.Unit(1629, k, part);
            var who = Villager(k);
            int joins = k == 0 ? 0 : k < 4 ? 1 : k < 9 ? 2 : 4;
            var notes = OldSong.Timed(VillageBar, 1f, 0, 8, 0.1f, 0.035f, 5u);
            float late = k == 0 ? 0f : 0.01f + 0.1f * U(9), near = k == 0 ? 1f : 0.35f + 0.5f * U(10);
            var own = Array.FindAll(notes, n => n.line >= joins);
            for (int i = 0; i < own.Length; i++)
            {
                own[i].at += late * (0.6f + 0.8f * global::Seeded.Unit(1630 + k, i, 0));
                if (!own[i].last || own[i].line != 7) continue;
                own[i].lasts += 3.2f + 1.3f * U(11);
                if (k % 5 == 3) own[i].note = new SungNote(own[i].note.word, 7, own[i].note.eighths, own[i].note.onset, own[i].note.vowel, own[i].note.coda);
                else if (k % 5 == 4) own[i].note = new SungNote(own[i].note.word, 4, own[i].note.eighths, own[i].note.onset, own[i].note.vowel, own[i].note.coda);
            }
            var voice = SungVoice.Sing(who, own, seconds);
            float low = 0f, dull = Noise.Pass(1800f + 5000f * near);
            for (int i = 0; i < sum.Length; i++) sum[i] += near * Noise.Low(ref low, voice[i], dull);
        }
        return Echoes.In(Echoes.Arch, sum);
    }
}
