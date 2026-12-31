using System.Collections.Generic;
using UnityEngine;

// A line's words laid out as lettering in the air (D50, #1567), as plain sums in the letters' own size: rows no wider than there is room for, a sentence beginning its own where it can, each word coming with its own beat of the murmur; how large a capital is at a distance, in shares of the picture's height; how long a line stays; and how dark the glow behind the letters must be against what is really there. Where a line stands is WordsRoom's. The font is handed in as how far each letter goes, or a line with its words already measured.
public static class WordsLaid
{
    public const float CapitalLeast = 0.026f, CapitalMost = 0.05f, Capital = 0.06f, Edge = 0.04f, LineHigh = 1.24f, Space = 1.1f;
    public const float Fades = 0.35f, Comes = 0.16f, AWord = 0.33333334f, AndASecond = 1f, Larger = 0.09f, Said = 0.955f;
    public static readonly float[] Sizes = { 1f, 1.2f, 1.45f, 1.75f }, Contrast = { 10.5f, 13f, 17f };

    public struct Letter
    {
        public char c;
        public float x;
        public int row, word, part;
    }

    public struct Part
    {
        public int row, word;
        public float from, to;
    }

    public sealed class Block
    {
        public readonly List<Letter> letters = new();
        public readonly List<Part> parts = new();
        public readonly List<float> rows = new();
        public float wide, uneven;
        public int lines;
        public float High => lines * LineHigh;
    }

    public sealed class Line
    {
        public string[] words;
        public float[] wide;
        public float space;
        public System.Func<char, float> advance;

        public static Line Of(string said, System.Func<char, float> advance)
        {
            var l = new Line { words = said.Split(' ', System.StringSplitOptions.RemoveEmptyEntries), space = advance(' ') * Space, advance = advance };
            l.wide = new float[l.words.Length];
            for (int i = 0; i < l.words.Length; i++)
                foreach (char c in l.words[i]) l.wide[i] += advance(c);
            return l;
        }
    }

    static bool Ends(string word) => word[^1] is '.' or '?' or '!';

    public static Block Of(string words, float wide, System.Func<char, float> advance) => Broken(Line.Of(words, advance), wide);

    public static Block Broken(Line line, float wide)
    {
        var block = new Block();
        var all = line.words;
        var longs = line.wide;
        float space = line.space, left = -space;
        foreach (float l in longs) left += l + space;
        float x = 0f;
        int row = -1, word = 0, ends = 0, broken = 0, inRow = 0;
        for (int i = 0; i < all.Length; i++)
        {
            bool after = i > 0 && Ends(all[i - 1]);
            if (after) ends++;
            if (row < 0 || x + space + longs[i] > wide || after && x > wide * 0.45f && left > wide * 0.3f)
            {
                if (row >= 0 && after) broken++;
                row++;
                block.rows.Add(0f);
                x = -space;
                inRow = 0;
            }
            x += space;
            int spoken = Murmur.Syllables(all[i]) > 0 ? word : Mathf.Max(0, word - 1);
            block.parts.Add(new Part { row = row, word = spoken, from = x, to = x + longs[i] });
            if (line.advance == null) x += longs[i];
            else
                foreach (char c in all[i])
                {
                    block.letters.Add(new Letter { c = c, x = x, row = row, word = spoken, part = i });
                    x += line.advance(c);
                }
            block.rows[row] = x;
            left -= longs[i] + space;
            inRow++;
            if (Murmur.Syllables(all[i]) > 0) word++;
        }
        block.lines = block.rows.Count;
        foreach (float r in block.rows) block.wide = Mathf.Max(block.wide, r);
        if (block.lines > 1) block.uneven = Mathf.Max(0f, 0.55f - block.rows[^1] / block.wide) + (inRow < 2 ? 0.3f : 0f) + (ends > 0 && broken == 0 ? 0.25f : 0f);
        return block;
    }

    static readonly float[] widths = { 5f, 6.5f, 8f, 9.5f, 11f, 13f, 15f, 17.5f, 20f };

    public static List<Block> Several(string words, float most, System.Func<char, float> advance) => Several(Line.Of(words, advance), most);

    public static List<Block> Several(Line line, float most)
    {
        var all = new List<Block>();
        float longest = 0f, whole = Broken(line, 1e6f).wide;
        foreach (float l in line.wide) longest = Mathf.Max(longest, l);
        void Add(float wide)
        {
            var b = Broken(line, wide);
            if (b.wide <= Mathf.Max(most, longest) + 1e-4f && !all.Exists(o => o.lines == b.lines && Mathf.Abs(o.wide - b.wide) < 1e-3f)) all.Add(b);
        }
        foreach (float aim in widths)
        {
            float held = Mathf.Max(longest, Mathf.Min(aim, most));
            Add(held + 1e-3f);
            Add(Mathf.Max(longest, Mathf.Min(held, whole / Mathf.Ceil(whole / held) * 1.12f)) + 1e-3f);
        }
        return all;
    }

    static float Begins(IReadOnlyList<MurmurBeat> beats, int word)
    {
        float last = 0f;
        foreach (var b in beats)
        {
            if (b.word < 0) continue;
            last = b.at;
            if (b.word >= word) break;
        }
        return last;
    }

    public static float Come(IReadOnlyList<MurmurBeat> beats, int word, float since) => PersonTurns.Soft((since - Begins(beats, word) + 0.06f) / Comes);

    public static float BeingSaid(IReadOnlyList<MurmurBeat> beats, int word, float since)
    {
        float from = Begins(beats, word), to = Begins(beats, word + 1);
        if (to <= from) to = beats.Count > 0 ? beats[^1].at + beats[^1].seconds : from;
        return Come(beats, word, since) * (1f - PersonTurns.Soft((since - Mathf.Max(to, from + 0.22f)) / 0.2f));
    }

    public static float Lasts(string words, float seconds) => seconds + Words(words) * AWord + AndASecond;

    static int Words(string words)
    {
        int n = 0;
        for (int i = 0; i < words.Length; i++)
            if (words[i] != ' ' && (i == 0 || words[i - 1] == ' ')) n++;
        return n;
    }

    public static float CapitalAt(float metres, float tall, int size)
    {
        float k = Sizes[Mathf.Clamp(size, 0, Sizes.Length - 1)];
        return Mathf.Clamp(Capital * k / (2f * Mathf.Max(metres, 0.1f) * tall), Mathf.Min(CapitalLeast * k, CapitalMost), CapitalMost);
    }

    public static float LightOf(Color c) => 0.2126f * c.linear.r + 0.7152f * c.linear.g + 0.0722f * c.linear.b;

    public static float Against(float a, float b) => (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);

    public static float Darkest(float letter, int glow) => Mathf.Max(0.004f, (letter + 0.05f) / Contrast[Mathf.Clamp(glow, 0, Contrast.Length - 1)] - 0.05f);

    public static float Needs(float behind, float letter, int glow)
    {
        float most = Darkest(letter, glow);
        return behind <= most ? 0f : 1f - most / behind;
    }
}
