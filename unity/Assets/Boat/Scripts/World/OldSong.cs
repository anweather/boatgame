using UnityEngine;

// The old song (#1628, D8) as plain data: its four lines, and for every sung note how many semitones over the song's home note it lies, how many eighths it lasts and the sound of its syllable. Four eighths a bar, a bar a stroke of the oars or two steps. Five notes of the scale (0, 2, 4, 7, 9) and one more, 11, heard once: inside the stone. The home note is sung low on one word only, the last, "home"; an octave over it is "high". Whoever plays the song, a voice, a shell or a city, reads it here (SungVoice, SongPlayers), timed by Timed.
public readonly struct SungNote
{
    public const int Rest = -99;
    public readonly string word, onset, vowel, coda;
    public readonly int degree, eighths;

    public SungNote(string word, int degree, int eighths, string onset, string vowel, string coda)
    {
        this.word = word;
        this.degree = degree;
        this.eighths = eighths;
        this.onset = onset;
        this.vowel = vowel;
        this.coda = coda;
    }

    public bool Silent => degree == Rest;
}

public struct Sung
{
    public SungNote note;
    public float at, lasts, arc;
    public int line, eighth;
    public bool first, last;

    public readonly float Ends => at + lasts;
}

public static class OldSong
{
    struct Shaken
    {
        public uint state;

        public float White()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (state >> 8) / 8388608f - 1f;
        }
    }

    public const int EighthsPerBar = 4, Bars = 16, Highest = 12, Turn = 11;
    public const float BreathTakes = 0.45f;

    public static readonly int[] Scale = { 0, 2, 4, 7, 9, 11 };

    public static readonly string[] Words =
    {
        "Sail to the morning until you see",
        "the sun come up inside a stone.",
        "Lower no sail: the door is high.",
        "Go in with the evening, and be home.",
    };

    public static readonly SungNote[][] Lines =
    {
        new SungNote[]
        {
            new("Sail", 4, 2, "s", "e", "l"), new("to", 2, 1, "t", "u", ""), new("the", 4, 1, "d", "uh", ""),
            new("morn-", 9, 2, "m", "aw", ""), new("ing", 7, 1, "n", "i", "n"), new("un-", 4, 1, "", "ah", "n"),
            new("til", 7, 3, "t", "i", "l"), new("you", 4, 1, "y", "u", ""),
            new("see", 2, 3, "s", "ee", ""),
        },
        new SungNote[]
        {
            new("the", 4, 1, "d", "uh", ""),
            new("sun", 7, 3, "s", "ah", "n"), new("come", 7, 1, "k", "ah", "m"),
            new("up", 9, 2, "", "ah", "p"), new("", SungNote.Rest, 1, "", "", ""), new("in-", 7, 1, "", "i", "n"),
            new("side", 11, 3, "s", "a", ""), new("a", 9, 1, "d", "uh", ""),
            new("stone", 4, 4, "s", "o", "n"),
        },
        new SungNote[]
        {
            new("Low-", 7, 2, "l", "o", ""), new("er", 4, 1, "w", "uh", ""), new("no", 2, 1, "n", "o", ""),
            new("sail:", 4, 3, "s", "e", "l"), new("the", 7, 1, "d", "uh", ""),
            new("door", 9, 3, "d", "aw", ""), new("is", 9, 1, "", "i", "z"),
            new("high.", 12, 3, "h", "a", ""),
        },
        new SungNote[]
        {
            new("Go", 9, 1, "g", "o", ""),
            new("in", 7, 2, "", "i", "n"), new("with", 4, 1, "w", "i", ""), new("the", 7, 1, "d", "uh", ""),
            new("eve-", 9, 2, "", "ee", ""), new("ning,", 7, 1, "n", "i", "n"), new("and", 4, 1, "", "ae", "n"),
            new("be", 2, 2, "b", "ee", ""), new("-", 4, 1, "", "ee", ""), new("-", 2, 1, "", "ee", ""),
            new("home.", 0, 4, "h", "o", "m"),
        },
    };

    public static int Eighths(int line)
    {
        int sum = 0;
        foreach (var n in Lines[line]) sum += n.eighths;
        return sum;
    }

    public static Sung[] Timed(float bar, float from, int firstLine = 0, int lines = 4, float sway = 0f, float loose = 0.012f, uint seed = 1u)
    {
        var m = new Shaken { state = seed * 2654435761u + 1u };
        for (int i = 0; i < 8; i++) m.White();
        var made = new System.Collections.Generic.List<Sung>();
        float eighth = bar / EighthsPerBar, at = from;
        for (int l = firstLine; l < firstLine + lines; l++)
        {
            var line = Lines[l % Lines.Length];
            int all = Eighths(l % Lines.Length), into = 0, beat = (l % 2 == 0) ? 0 : EighthsPerBar - 1;
            for (int i = 0; i < line.Length; i++)
            {
                bool last = i == line.Length - 1;
                float slows = 1f + sway * Mathf.Pow(into / (float)all, 3f), lasts = line[i].eighths * eighth * slows + (last ? sway * bar * 0.6f : 0f);
                if (!line[i].Silent)
                    made.Add(new Sung { note = line[i], at = at + loose * m.White(), lasts = lasts, line = l, eighth = (beat + into) % EighthsPerBar, arc = into / (float)all, first = i == 0 || line[i - 1].Silent, last = last });
                at += lasts;
                into += line[i].eighths;
            }
        }
        var timed = made.ToArray();
        for (int i = 0; i + 1 < timed.Length; i++)
            if (timed[i].Ends > timed[i + 1].at || !timed[i + 1].first) timed[i].lasts = Mathf.Max(0.05f, timed[i + 1].at - timed[i].at);
        for (int i = 0; i < timed.Length; i++)
            if (timed[i].last) timed[i].lasts -= Mathf.Min(BreathTakes, 0.25f * timed[i].lasts);
        return timed;
    }
}
