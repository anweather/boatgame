using System.Collections.Generic;

// The wordless murmur a person speaks in (K32, the owner's answer of 2026-11-26: "a wordless murmur per city"): a line said is a run of beats, a syllable each of its words, timed by their city's rhythm (its compendium's murmur block: how long a syllable is and how much it varies, the gaps between words and sentences, a pause before they speak, the voice's pitch, the fall or the lift at a sentence's end and the rise of a question, how loud, which syllable of a word is stressed, the second half of a sentence softer, the soft echo the bone city begins with, the pause after a number the salt city keeps) and the speaker's own pitch (children higher, the old lower, each a little their own). The game sounds a beat for each; everyone within hearing hears it, and only the player spoken to also reads the words. Seeded by the person and the moment, never a roll.
public sealed class CityMurmur
{
    public float syllable = 0.2f, spread = 0.1f, wordGap = 0.06f, sentenceGap = 0.8f, before = 0.1f, pitch, fall = -1f, question = 1f, loud = 0.5f, second = 1f, lead, leadGap, afterNumber;
    public string stress = "first";

    public static readonly CityMurmur Plain = new();
}

public sealed class MurmurBeat
{
    public float at, seconds, pitch, loud;
    public bool stressed;

    public float End => at + seconds;
}

public static class Murmur
{
    public const int Salt = 5303;
    public const float ChildPitch = 5f, OldPitch = -2f, OwnPitch = 1.5f, LeadSoftness = 0.5f, Unstressed = 0.75f;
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
        var beats = new List<MurmurBeat>();
        if (line?.who == null || string.IsNullOrEmpty(line.words)) return beats;
        var p = line.who;
        var m = p.CityVoice?.murmur ?? CityMurmur.Plain;
        float voice = m.pitch + PitchOf(p), t = m.before;
        int n = 0;
        float Length()
        {
            float u = Seeded.Unit(p.town.seed, p.town.place * 131 + p.index, Salt + (int)(line.moment % 100003), n++);
            return m.syllable * (1f + m.spread * (2f * u - 1f));
        }
        for (int k = 0; k < (int)m.lead; k++)
        {
            float len = Length();
            beats.Add(new MurmurBeat { at = t, seconds = len, pitch = voice, loud = m.loud * LeadSoftness });
            t += len;
        }
        if (m.lead > 0f) t += m.leadGap;
        var sentences = Sentences(line.words);
        for (int si = 0; si < sentences.Count; si++)
        {
            var (words, asked) = sentences[si];
            int total = 0;
            foreach (var w in words) total += Syllables(w);
            int at = 0;
            for (int wi = 0; wi < words.Count; wi++)
            {
                int syl = Syllables(words[wi]);
                for (int k = 0; k < syl; k++, at++)
                {
                    float len = Length();
                    bool stressed = m.stress == "first" ? k == 0 : m.stress == "last" ? k == syl - 1 : false;
                    int fromEnd = total - 1 - at;
                    float pitch = voice;
                    if (asked && fromEnd < RiseSyllables) pitch += m.question * (RiseSyllables - fromEnd) / RiseSyllables;
                    else if (!asked && fromEnd < FallSyllables) pitch += m.fall * (FallSyllables - fromEnd) / FallSyllables;
                    float loud = m.loud * (stressed || m.stress == "even" ? 1f : Unstressed) * (at * 2 >= total ? m.second : 1f);
                    beats.Add(new MurmurBeat { at = t, seconds = len, pitch = pitch, loud = loud, stressed = stressed });
                    t += len;
                }
                if (wi < words.Count - 1)
                {
                    t += m.wordGap;
                    if (TalkWords.IsNumberWord(words[wi])) t += m.afterNumber;
                }
            }
            if (si < sentences.Count - 1) t += m.sentenceGap;
        }
        return beats;
    }

    public static float Seconds(List<MurmurBeat> beats) => beats.Count == 0 ? 0f : beats[beats.Count - 1].End;
}
