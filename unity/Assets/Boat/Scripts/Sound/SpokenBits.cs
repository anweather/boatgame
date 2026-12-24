using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The syllables of real people talk is made of behind -ears (SpokenNonsense): a bank of samples and, for each speaker, each run of two to four syllables as they were said, its place in the bank, its pitch, where one syllable ends and the next begins, and the moments its voice's folds shut, read from the plain file tools/sound/living_speech.py wrote beside it; the recordings are named in Assets/Resources/LivingSound/CREDITS.md.
public sealed class SpokenBits
{
    public const string File = "speech", MarksFile = "speech_marks";

    public sealed class Bit
    {
        public int from, length;
        public float hz;
        public int[] marks, cuts;
        public int Syllables => cuts.Length - 1;
    }

    public sealed class Speaker
    {
        public string who;
        public float hz;
        public readonly List<Bit> bits = new();
    }

    public readonly HeldSamples bank;
    public readonly List<Speaker> speakers = new();

    public static SpokenBits Here { get; set; }

    public SpokenBits(string text, HeldSamples bank)
    {
        this.bank = bank;
        foreach (var raw in text.Split('\n'))
        {
            var row = raw.Trim().Split(' ');
            if (row.Length < 3) continue;
            if (row[0] == "speaker")
            {
                speakers.Add(new Speaker { who = row[1], hz = Real(row[2]) });
                continue;
            }
            var marks = new int[row.Length - 4];
            for (int i = 0; i < marks.Length; i++) marks[i] = (i > 0 ? marks[i - 1] : 0) + Whole(row[i + 4]);
            var bit = new Bit { from = Whole(row[0]), length = Whole(row[1]), hz = Real(row[2]), marks = marks, cuts = Array.ConvertAll(row[3].Split(','), Whole) };
            if (bit.from + bit.length <= bank.Length) speakers[speakers.Count - 1].bits.Add(bit);
        }
    }

    static float Real(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static int Whole(string s) => int.Parse(s, CultureInfo.InvariantCulture);

    public Speaker For(HumMouth mouth)
    {
        string want = mouth.hz > 150f ? "woman" : "man";
        var fit = speakers.FindAll(s => s.who == want);
        if (fit.Count == 0) fit = speakers;
        return fit[Math.Min(fit.Count - 1, (int)(Seeded.Unit(mouth.seed, 3, 22601) * fit.Count))];
    }
}
