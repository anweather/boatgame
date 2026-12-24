using System.Collections.Generic;
using UnityEngine;

// A person's wordless voice as whoever speaks hands it over (D50, #1567): the beats of a line as notes (when, how long, how high, how loud, and the sound its syllable leans toward), and the mouth it comes from, a few numbers a person has for life. The sound module makes it heard (Hums.Said); with nobody to answer it is silent.
public readonly struct HumNote
{
    public readonly float at, seconds, pitch, loud;
    public readonly bool stressed, ends;
    public readonly char onset, vowel;

    public HumNote(float at, float seconds, float pitch, float loud, bool stressed, bool ends, char onset, char vowel)
    {
        this.at = at;
        this.seconds = seconds;
        this.pitch = pitch;
        this.loud = loud;
        this.stressed = stressed;
        this.ends = ends;
        this.onset = onset;
        this.vowel = vowel;
    }

    public float End => at + seconds;
}

public sealed class HumMouth
{
    public const float Man = 112f, Woman = 188f, ChildTract = 1.24f, WomanTract = 1.13f;

    public int seed;
    public float hz = Man, tract = 1f, breath = 0.3f, rough = 0.2f, nose = 0.4f, shut = 0.5f, lilt = 1f, shake;

    public static HumMouth Of(int seed, bool woman, bool child, bool old, float tall = 1f)
    {
        float U(int k) => Seeded.Unit(seed, k, 15671);
        float Near(float middle, float by, int k) => middle + by * (U(k) + U(k + 20) - 1f);
        return new HumMouth
        {
            seed = seed,
            hz = (woman || child ? Woman : Man) * Mathf.Pow(2f, Near(0f, 2.2f, 1) / 12f),
            tract = (child ? ChildTract : woman ? WomanTract : 1f) * Near(1f, 0.07f, 2) / Mathf.Clamp(tall, 0.9f, 1.1f),
            breath = Mathf.Clamp01(Near(old ? 0.5f : woman || child ? 0.38f : 0.26f, 0.22f, 3)),
            rough = Mathf.Clamp01(Near(old ? 0.55f : child ? 0.12f : 0.25f, 0.2f, 4)),
            nose = Mathf.Clamp01(Near(0.42f, 0.35f, 5)),
            shut = Mathf.Clamp01(Near(0.5f, 0.35f, 6)),
            lilt = Near(child ? 1.35f : old ? 0.9f : 1f, 0.4f, 7),
            shake = old ? 0.35f + 0.5f * U(8) : 0f,
        };
    }
}

public sealed class HumLine
{
    public IReadOnlyList<HumNote> notes;
    public HumMouth mouth;
    public int moment;
    public float carries = 1f;

    public float Seconds => notes == null || notes.Count == 0 ? 0f : notes[notes.Count - 1].End;
}

public static class Hums
{
    public interface IAnswer
    {
        void Said(HumLine line, System.Func<Vector3> mouth, float since);
    }

    static IAnswer answer;

    static readonly HashSet<object> talking = new();

    public static bool TalkedTo => talking.Count > 0;

    public static void TalksTo(object whose, bool talks)
    {
        if (talks) talking.Add(whose);
        else talking.Remove(whose);
    }

    public static void AnsweredBy(IAnswer by) => answer = by;

    public static void Said(HumLine line, System.Func<Vector3> mouth, float since = 0f) => answer?.Said(line, mouth, since);
}
