using System.Collections.Generic;
using UnityEngine;

// A line's words laid out as lettering in the air by a speaker's head (#1567), as plain sums: lines no wider than the listener's look takes in at that distance, a sentence beginning its own, each word coming with its own beat of the murmur, small and rising to its place; beside the head on the side nearer the middle of the look, so it stays in sight; turned to the listener; so high in metres and no more, as any thing is; a dark rim behind each pale letter, so it reads against a bright sky and a dark wood alike. The font is handed in as how far each letter goes.
public static class WordsLaid
{
    public const float Em = 0.104f, LineHigh = 1.16f, Rises = 0.022f, RisesMost = 0.1f, Fades = 0.35f, Comes = 0.22f, ComesFrom = 0.035f;
    public const float Aside = 0.24f, Above = 0.02f, Nearer = 0.12f, WideShare = 0.5f, WideLeast = 0.95f, WideMost = 1.9f, Rim = 0.065f;
    public static readonly Color Pale = new(0.97f, 0.94f, 0.86f), Dark = new(0.06f, 0.05f, 0.04f);

    public struct Letter
    {
        public char c;
        public float x, y;
        public int word;
    }

    public sealed class Block
    {
        public readonly List<Letter> letters = new();
        public float wide, high;
        public int lines;
    }

    public static float WideAt(float metres) => Mathf.Clamp(metres * WideShare, WideLeast, WideMost);

    public static Block Of(string words, float wide, System.Func<char, float> advance, bool toTheLeft = false)
    {
        var block = new Block();
        var lines = new List<(string text, int from)>();
        string line = "";
        int from = 0, at = 0;
        float Long(string s)
        {
            float w = 0f;
            foreach (char c in s) w += advance(c) * Em;
            return w;
        }
        foreach (var word in words.Split(' '))
        {
            if (word.Length == 0) continue;
            string longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && (Long(longer) > wide || line[line.Length - 1] is '.' or '?' or '!'))
            {
                lines.Add((line, from));
                line = word;
                from = at;
            }
            else line = longer;
            if (Murmur.Syllables(word) > 0) at++;
        }
        if (line.Length > 0) lines.Add((line, from));
        Even(lines, wide, Long);
        foreach (var (text, _) in lines) block.wide = Mathf.Max(block.wide, Long(text));
        block.lines = lines.Count;
        block.high = lines.Count * LineHigh * Em;
        for (int k = 0; k < lines.Count; k++)
        {
            float x = toTheLeft ? -Long(lines[k].text) : 0f, y = (lines.Count - 1 - k) * LineHigh * Em;
            int word = lines[k].from;
            foreach (var part in lines[k].text.Split(' '))
            {
                foreach (char c in part)
                {
                    block.letters.Add(new Letter { c = c, x = x, y = y, word = word });
                    x += advance(c) * Em;
                }
                x += advance(' ') * Em;
                if (Murmur.Syllables(part) > 0) word++;
            }
        }
        return block;
    }

    static void Even(List<(string text, int from)> lines, float wide, System.Func<string, float> along)
    {
        for (int k = lines.Count - 1; k > 0; k--)
        {
            var (above, first) = lines[k - 1];
            var (below, _) = lines[k];
            while (above.LastIndexOf(' ') is > 0 and var cut && above[above.Length - 1] is not ('.' or '?' or '!'))
            {
                string moved = above.Substring(cut + 1) + " " + below, left = above.Substring(0, cut);
                if (along(moved) > along(left) || along(moved) > wide) break;
                above = left;
                below = moved;
            }
            int words = 0;
            foreach (var w in above.Split(' '))
                if (Murmur.Syllables(w) > 0) words++;
            lines[k - 1] = (above, first);
            lines[k] = (below, first + words);
        }
    }

    public static float Come(IReadOnlyList<MurmurBeat> beats, int word, float since)
    {
        float last = 0f;
        foreach (var b in beats)
        {
            if (b.word < 0) continue;
            last = b.at;
            if (b.word >= word) break;
        }
        return PersonTurns.Soft((since - last + 0.06f) / Comes);
    }

    public static bool LeftOf(Vector3 head, Vector3 eyes, Vector3 looks) => Vector3.Dot(head - eyes, new Vector3(looks.z, 0f, -looks.x)) > 0f;

    public static (Vector3 at, Quaternion turn) Stand(Vector3 head, Vector3 eyes, bool left, float since)
    {
        var to = eyes - head;
        var flat = new Vector3(to.x, 0f, to.z).normalized;
        var right = new Vector3(-flat.z, 0f, flat.x);
        var at = head + right * (left ? -Aside : Aside) + flat * Nearer + Vector3.up * (Above + Mathf.Min(RisesMost, since * Rises));
        var away = at - eyes;
        return (at, Quaternion.LookRotation(away.sqrMagnitude > 1e-6f ? away.normalized : -flat, Vector3.up));
    }
}
