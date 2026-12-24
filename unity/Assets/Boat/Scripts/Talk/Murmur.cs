using System.Collections.Generic;

// The wordless murmur a person speaks in (K32, the owner's answer of 2026-11-26: "a wordless murmur per city"): a line said is a run of beats, a syllable each of its words, timed by their city's rhythm (its compendium's murmur block: how long a syllable is and how much it varies, the gaps between words and sentences, a pause before they speak, the voice's pitch, the fall or the lift at a sentence's end and the rise of a question, how loud, which syllable of a word is stressed, the second half of a sentence softer, the soft echo the bone city begins with, the pause after a number the salt city keeps) and the speaker's own pitch (children higher, the old lower, each a little their own). The game sounds a beat for each; everyone within hearing hears it, and only the player spoken to also reads the words. Each beat also keeps the sound its syllable begins with and its vowel, which the voice only leans toward (nobody hears a word), and which word it is of, which the lettering rises by. Said is how the game plays it: the same beats leaned as a person leans, a stressed syllable longer, a small word shorter, a sentence's last drawn out, each sentence taking as long as before. Seeded by the person and the moment, never a roll.
public sealed class CityMurmur
{
    public float syllable = 0.2f, spread = 0.1f, wordGap = 0.06f, sentenceGap = 0.8f, before = 0.1f, pitch, fall = -1f, question = 1f, loud = 0.5f, second = 1f, lead, leadGap, afterNumber;
    public string stress = "first";

    public static readonly CityMurmur Plain = new();
}

public sealed class MurmurBeat
{
    public float at, seconds, pitch, loud;
    public bool stressed, small, ends;
    public int word = -1, sentence = -1;
    public char vowel = 'e', onset = ' ';

    public float End => at + seconds;
}

public static class Murmur
{
    public const int Salt = 5303;
    public const float ChildPitch = 5f, OldPitch = -2f, OwnPitch = 1.5f, LeadSoftness = 0.5f, Unstressed = 0.75f;
    public const float LastLeans = 1.55f, SmallLeans = 0.68f, StressLeans = 1.22f, OwnLean = 0.14f;
    public const int FallSyllables = 3, RiseSyllables = 2;

    public static float PitchOf(Person p)
    {
        float age = p.age == AgeBand.Child ? ChildPitch : p.age == AgeBand.Old ? OldPitch : 0f;
        return age + (Seeded.Unit(p.town.seed, p.town.place, p.index, Salt) * 2f - 1f) * OwnPitch;
    }

    public static int Syllables(string word)
    {
        int n = 0;
        foreach (var part in word.ToLowerInvariant().Split('-'))
        {
            int groups = 0, letters = 0;
            bool inVowel = false;
            foreach (char c in part)
            {
                if (!char.IsLetter(c)) continue;
                letters++;
                bool v = "aeiouy".IndexOf(c) >= 0;
                if (v && !inVowel) groups++;
                inVowel = v;
            }
            if (letters == 0) continue;
            string bare = new string(System.Array.FindAll(part.ToCharArray(), char.IsLetter));
            if (groups > 1 && bare.EndsWith("e") && !bare.EndsWith("le")) groups--;
            n += System.Math.Max(1, groups);
        }
        return n;
    }

    public static List<(char onset, char vowel)> Sounds(string word)
    {
        var all = new List<(char, char)>();
        foreach (var part in word.ToLowerInvariant().Split('-'))
        {
            int want = Syllables(part), from = all.Count;
            char onset = ' ', before = ' ';
            foreach (char c in part)
            {
                if (!char.IsLetter(c)) continue;
                if ("aeiouy".IndexOf(c) < 0) onset = c;
                else if ("aeiouy".IndexOf(before) < 0)
                {
                    if (all.Count - from < want) all.Add((onset, c));
                    onset = ' ';
                }
                before = c;
            }
            while (all.Count - from < want) all.Add((onset, 'e'));
        }
        return all;
    }

    static List<(List<string> words, bool asked)> Sentences(string text)
    {
        var all = new List<(List<string>, bool)>();
        var words = new List<string>();
        foreach (var raw in text.Split(' '))
        {
            if (raw.Length == 0) continue;
            if (Syllables(raw) > 0) words.Add(raw);
            char last = raw[raw.Length - 1];
            if (last == '.' || last == '?' || last == '!')
            {
                if (words.Count > 0) all.Add((words, last == '?'));
                words = new List<string>();
            }
        }
        if (words.Count > 0) all.Add((words, false));
        return all;
    }

    public static List<MurmurBeat> Of(TalkLine line)
    {
        if (line?.who == null || string.IsNullOrEmpty(line.words)) return new List<MurmurBeat>();
        var p = line.who;
        var m = p.CityVoice?.murmur ?? CityMurmur.Plain;
        return Beats(line.words, m, m.pitch + PitchOf(p), n => Seeded.Unit(p.town.seed, p.town.place * 131 + p.index, Salt + (int)(line.moment % 100003), n));
    }

    public static List<MurmurBeat> Beats(string words, CityMurmur m, float voice, System.Func<int, float> luck)
    {
        var beats = new List<MurmurBeat>();
        float t = m.before;
        int n = 0;
        float Length() => m.syllable * (1f + m.spread * (2f * luck(n++) - 1f));
        for (int k = 0; k < (int)m.lead; k++)
        {
            float len = Length();
            beats.Add(new MurmurBeat { at = t, seconds = len, pitch = voice, loud = m.loud * LeadSoftness });
            t += len;
        }
        if (m.lead > 0f) t += m.leadGap;
        var sentences = Sentences(words);
        int wordAt = 0;
        for (int si = 0; si < sentences.Count; si++)
        {
            var (said, asked) = sentences[si];
            int total = 0;
            foreach (var w in said) total += Syllables(w);
            int at = 0;
            for (int wi = 0; wi < said.Count; wi++)
            {
                int syl = Syllables(said[wi]);
                var sounds = Sounds(said[wi]);
                bool small = syl == 1 && IsSmall(said[wi]);
                for (int k = 0; k < syl; k++, at++)
                {
                    float len = Length();
                    bool stressed = m.stress == "first" ? k == 0 : m.stress == "last" ? k == syl - 1 : false;
                    int fromEnd = total - 1 - at;
                    float pitch = voice;
                    if (asked && fromEnd < RiseSyllables) pitch += m.question * (RiseSyllables - fromEnd) / RiseSyllables;
                    else if (!asked && fromEnd < FallSyllables) pitch += m.fall * (FallSyllables - fromEnd) / FallSyllables;
                    float loud = m.loud * (stressed || m.stress == "even" ? 1f : Unstressed) * (at * 2 >= total ? m.second : 1f);
                    beats.Add(new MurmurBeat { at = t, seconds = len, pitch = pitch, loud = loud, stressed = stressed, small = small, ends = fromEnd == 0, word = wordAt, sentence = si, onset = sounds[k].onset, vowel = sounds[k].vowel });
                    t += len;
                }
                wordAt++;
                if (wi < said.Count - 1)
                {
                    t += m.wordGap;
                    if (TalkWords.IsNumberWord(said[wi])) t += m.afterNumber;
                }
            }
            if (si < sentences.Count - 1) t += m.sentenceGap;
        }
        return beats;
    }

    static readonly HashSet<string> smallWords = new() { "a", "an", "the", "of", "by", "in", "on", "to", "is", "it", "at", "as", "and", "or", "if", "for", "you", "we", "he", "she", "they", "that", "than", "then", "be", "are", "was", "with", "from", "your", "our", "its", "do", "so" };

    static bool IsSmall(string word) => smallWords.Contains(word.ToLowerInvariant().Trim('.', ',', '?', '!', ';', ':', '\''));

    public static List<MurmurBeat> Said(TalkLine line)
    {
        var beats = Of(line);
        for (int from = 0; from < beats.Count;)
        {
            int to = from;
            while (to < beats.Count && beats[to].sentence == beats[from].sentence) to++;
            Lean(line, beats, from, to);
            from = to;
        }
        return beats;
    }

    static void Lean(TalkLine line, List<MurmurBeat> beats, int from, int to)
    {
        if (beats[from].sentence < 0 || to - from < 2) return;
        var p = line.who;
        float was = 0f, now = 0f, starts = beats[from].at;
        var lean = new float[to - from];
        for (int i = from; i < to; i++)
        {
            var b = beats[i];
            float u = Seeded.Unit(p.town.seed + (int)(line.moment % 100003), p.town.place * 131 + p.index, i, Salt);
            float k = (b.ends ? LastLeans : b.small ? SmallLeans : b.stressed ? StressLeans : 1f) * (1f + OwnLean * (2f * u - 1f));
            lean[i - from] = k;
            was += b.seconds;
            now += b.seconds * k;
        }
        var gaps = new float[to - from];
        for (int i = from + 1; i < to; i++) gaps[i - from] = beats[i].at - beats[i - 1].End;
        float t = starts;
        for (int i = from; i < to; i++)
        {
            t += gaps[i - from];
            beats[i].at = t;
            beats[i].seconds *= lean[i - from] * was / now;
            t += beats[i].seconds;
        }
    }

    public static float Seconds(List<MurmurBeat> beats) => beats.Count == 0 ? 0f : beats[beats.Count - 1].End;
}
