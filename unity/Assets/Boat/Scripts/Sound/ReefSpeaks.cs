using System.Collections.Generic;
using UnityEngine;

// What the people of the reef say to each other with their hum (brief 336): each family has a chord of three notes, all taken from one row of plain ratios over the town's ground, so that every family fits every other. One throat hums two of them at once, as a toadfish's bladder of two halves can; the third is left out, and whoever answers puts it in. So a greeting is a chord with a place kept free, sorrow is the same place with nobody in it, and at the hour the lamps are fed the whole town hums and fills the place of the family that lacks one. No words: a list of notes for ReefHum.
public static class ReefSpeaks
{
    public const float Ground = 82.5f;
    public const int Families = 10, Lacking = 3;

    public enum Saying { Alone, Greeting, Warning, Sorrow, Joy, Lullaby, Net, Town, Asks }

    public struct Note
    {
        public int throat, family;
        public float at, seconds, ratio, loud, comes, goes, rough, purr, side;
    }

    static readonly float[] chords =
    {
        1f, 1.5f, 2.5f,
        1.25f, 2f, 3f,
        1.5f, 2f, 2.5f,
        1f, 1.6666667f, 2.5f,
        1.125f, 2f, 1.5f,
        2f, 2.5f, 3f,
        0.75f, 1.5f, 2.5f,
        0.8333333f, 2f, 2.5f,
        1f, 2.25f, 1.5f,
        1.6666667f, 2f, 3f,
    };

    public static float Chord(int family, int note) => chords[(family % Families + Families) % Families * 3 + note];

    static float Unit(int a, int b) => Seeded.Unit(33601, a, b, 7);

    static void Hold(List<Note> all, int throat, int family, int note, float at, float seconds, float loud, float comes, float goes, float octave = 1f, float side = 0f) =>
        all.Add(new Note { throat = throat, family = family, at = at, seconds = seconds, ratio = Chord(family, note) * octave, loud = loud, comes = comes, goes = goes, rough = 0.55f, purr = 0.7f, side = side });

    static void Two(List<Note> all, int throat, int family, float at, float seconds, float loud, float comes, float goes, float octave = 1f, float side = 0f)
    {
        Hold(all, throat, family, 0, at, seconds, loud, comes, goes, octave, side);
        Hold(all, throat, family, 1, at + 0.05f, seconds, loud * 0.8f, comes, goes, octave, side);
    }

    public static List<Note> Of(Saying saying, int family)
    {
        var all = new List<Note>();
        if (saying == Saying.Alone) Alone(all, family, 0.1f, -0.3f);
        else if (saying == Saying.Greeting) Greeting(all, family);
        else if (saying == Saying.Warning) Warning(all, family);
        else if (saying == Saying.Sorrow) Sorrow(all, family);
        else if (saying == Saying.Joy) Joy(all, family);
        else if (saying == Saying.Lullaby) Lullaby(all, family);
        else if (saying == Saying.Net) Net(all, family);
        else if (saying == Saying.Asks) Asks(all, family);
        else Town(all);
        float rough = saying == Saying.Town ? 0.45f : saying == Saying.Lullaby || saying == Saying.Sorrow ? 0.65f : 1f;
        for (int i = 0; i < all.Count; i++)
        {
            var n = all[i];
            n.rough *= rough;
            all[i] = n;
        }
        return all;
    }

    static void Alone(List<Note> all, int family, float from, float side)
    {
        Hold(all, 1, family, 0, from, 0.55f, 0.6f, 0.15f, 0.3f, 1f, side);
        Hold(all, 1, family, 0, from + 0.95f, 2.4f, 0.75f, 0.3f, 1.1f, 1f, side);
        Hold(all, 1, family, 1, from + 1.3f, 2.05f, 0.62f, 0.35f, 1.1f, 1f, side);
    }

    static void Greeting(List<Note> all, int family)
    {
        Alone(all, family, 0.1f, -0.3f);
        Hold(all, 2, family, 2, 2.35f, 0.5f, 0.55f, 0.1f, 0.25f, 1f, 0.3f);
        Hold(all, 2, family, 2, 3.05f, 2.4f, 0.8f, 0.25f, 1.4f, 1f, 0.3f);
        Two(all, 1, family, 4.5f, 1.9f, 0.6f, 0.4f, 1.5f, 1f, -0.3f);
    }

    static void Asks(List<Note> all, int family)
    {
        Two(all, 1, family, 0.1f, 0.5f, 0.8f, 0.05f, 0.08f);
        Two(all, 1, family, 5f, 0.35f, 0.8f, 0.05f, 0.08f);
        Hold(all, 1, family, 2, 5.45f, 0.6f, 0.8f, 0.05f, 0.08f);
    }

    static void Warning(List<Note> all, int family)
    {
        for (int k = 0; k < 6; k++)
        {
            float at = 0.05f + (k % 3) * 0.24f + k / 3 * 1.5f;
            foreach (float ratio in new[] { 1f, 1.0666667f })
                all.Add(new Note { throat = 1, family = family, at = at, seconds = 0.12f, ratio = ratio * 1.8f, loud = 0.85f, comes = 0.01f, goes = 0.06f, rough = 1.6f, purr = 1.7f });
        }
    }

    static void Sorrow(List<Note> all, int family)
    {
        for (int k = 0; k < 3; k++)
        {
            float at = 0.2f + k * 7.6f, loud = 0.62f - 0.06f * k;
            Hold(all, 3, family, 1, at, 1.9f, loud, 0.5f, 0.7f, 1f, -0.15f);
            Hold(all, 3, family, 0, at + 2.1f, 2.4f, loud, 0.5f, 1.3f, 1f, -0.15f);
            if (k < 2) continue;
            for (int n = 0; n < 3; n++) Hold(all, 5 + n, family, 2, at + 3.9f + 0.5f * n, 4.2f - 0.5f * n, 0.34f, 0.9f, 1.8f, n == 1 ? 0.5f : 1f, 0.5f - 0.45f * n);
            Hold(all, 3, family, 1, at + 6f, 2.2f, 0.42f, 0.8f, 1.8f, 1f, -0.15f);
            Hold(all, 3, family, 0, at + 6f, 2.4f, 0.4f, 0.8f, 1.9f, 1f, -0.15f);
        }
    }

    static readonly int[] skips = { 0, 1, 2, 1, 2, 2, 0, 2, 1, 2 };

    static void Joy(List<Note> all, int family)
    {
        float at = 0.05f;
        for (int k = 0; k < 10; k++)
        {
            float long_ = k % 5 == 4 ? 0.55f : 0.15f;
            for (int n = 0; n < 2; n++) Hold(all, 1 + n, family, skips[(k + n * 2) % 10], at + n * 0.105f, long_, 0.6f + 0.2f * (k % 5 / 4f), 0.02f, 0.12f, n == 1 ? 2f : 1f, n == 1 ? 0.35f : -0.35f);
            at += long_ + (k % 5 == 4 ? 0.16f : 0.06f);
        }
        for (int n = 0; n < 4; n++) Hold(all, 1 + n, family, n % 3, at + 0.05f * n, 1.3f, 0.55f, 0.05f, 0.8f, n == 3 ? 2f : 1f, n * 0.25f - 0.4f);
    }

    static readonly int[] rocks = { 1, 0, 2, 1, 1, 0, 2, 1, 0, 1, 0, -1 };

    static void Lullaby(List<Note> all, int family)
    {
        float at = 0.2f, beat = 0.86f;
        for (int verse = 0; verse < 3; verse++)
        {
            float loud = 0.5f - 0.11f * verse;
            for (int k = 0; k < rocks.Length; k++)
            {
                float long_ = k % 2 == 0 ? 2f * beat : beat;
                bool last = verse == 2 && k >= rocks.Length - 5;
                if (rocks[k] >= 0 && !last) Hold(all, 4, family, rocks[k], at, long_ * 0.8f, loud * (k % 2 == 0 ? 1f : 0.7f), 0.14f, 0.5f, 1f, 0.1f);
                if (k % 4 == 0 && !last) Hold(all, 4, family, 0, at, 3f * beat, loud * 0.4f, 0.4f, 1.2f, 0.5f, 0.1f);
                at += long_;
            }
            beat *= 1.09f;
        }
    }

    static void Net(List<Note> all, int family)
    {
        const float Pull = 2.5f;
        for (int k = 0; k < 6; k++)
        {
            float at = 0.1f + k * Pull;
            Hold(all, 1, family, 1, at, 0.2f, 0.7f, 0.03f, 0.1f, 1f, -0.4f);
            Hold(all, 1, family, 2, at + 0.32f, 0.42f, 0.8f, 0.04f, 0.16f, 1f, -0.4f);
            for (int n = 0; n < 5; n++) Hold(all, 6 + n, family, n % 3, at + 0.98f + 0.05f * Unit(k, n), k == 5 ? 1.6f : 0.75f, 0.34f + 0.03f * k, 0.06f, k == 5 ? 0.9f : 0.4f, n == 4 ? 0.5f : 1f, n * 0.22f - 0.35f);
        }
    }

    public const float TownSeconds = 82f, GapFrom = 34f, GapFilled = 41f;

    static void Town(List<Note> all)
    {
        void Sung(int throat, int family, int note, float at, float seconds, float loud, float comes, float side)
        {
            float ratio = Chord(family, note);
            if (at < GapFilled && (ratio >= Chord(Lacking, 2) || ratio < 1f)) return;
            Hold(all, throat, family, note, at, seconds, loud, comes, 2.6f, 1f, side);
        }
        for (int f = 0; f < Families; f++)
        {
            float enters = 0.3f + f * 2.7f + 1.1f * Unit(f, 3), side = 1.5f * Unit(f, 1) - 0.75f;
            for (float at = enters; at < TownSeconds - 16f; at += 8.6f)
            {
                bool hush = at + 8.6f > GapFrom && at < GapFilled + 5.5f;
                if (hush && f == Lacking) continue;
                float swell = Mathf.Clamp01(at / 30f), ends = Mathf.Clamp01((TownSeconds - 12f - at) / 14f), loud = (0.17f + (at < GapFilled ? 0.07f : 0.13f) * swell) * (hush ? 0.1f : 1f) * (0.35f + 0.65f * ends);
                Sung(100 + f * 7, f, 0, at, 5.2f, loud, 1.5f, side);
                Sung(100 + f * 7, f, 1, at + 0.4f + 0.5f * Unit(f, 2), 4.8f, loud * 0.8f, 1.5f, side);
                if (f != Lacking && at > enters + 1f) Sung(101 + f * 7, f, 2, at + 1.4f, 4.6f, loud * 0.9f, 1.4f, side * 0.6f);
            }
        }
        Hold(all, 100 + Lacking * 7, Lacking, 1, GapFrom, 2.2f, 0.5f, 0.6f, 0.8f, 1f, 0.1f);
        Hold(all, 100 + Lacking * 7, Lacking, 0, GapFrom + 2.4f, 2.6f, 0.5f, 0.6f, 1.6f, 1f, 0.1f);
        for (int n = 0; n < 7; n++)
            for (int again = 0; again < 2; again++)
                Hold(all, 50 + n, Lacking, 2, GapFilled + 0.75f * n + 7.8f * again, 6.8f - 0.55f * n, again == 0 ? 0.27f : 0.2f, 1.1f, 2.6f, n % 3 == 2 ? 0.5f : 1f, n * 0.25f - 0.75f);
        Hold(all, 70, Lacking, 2, TownSeconds - 9.5f, 0.7f, 0.32f, 0.12f, 0.4f, 1f, 0.2f);
        Hold(all, 70, Lacking, 1, TownSeconds - 8.5f, 0.7f, 0.3f, 0.12f, 0.4f, 1f, 0.2f);
        Hold(all, 70, Lacking, 0, TownSeconds - 7.5f, 2f, 0.3f, 0.2f, 1.6f, 1f, 0.2f);
    }

    public static float Seconds(List<Note> notes)
    {
        float most = 0f;
        foreach (var n in notes) most = Mathf.Max(most, n.at + n.seconds + n.goes);
        return most + ReefHum.Tail;
    }

    public static ReefHum.Throat Throated(int throat)
    {
        bool child = throat == 70 || throat % 7 == 6;
        var who = ReefHum.Throat.Of(throat, child, throat % 2 == 0, throat % 5 == 3);
        who.hz = Ground * (child ? 2f : 1f) * (1f + 0.003f * (Unit(throat, 5) - 0.5f));
        return who;
    }

    public static float[] Hummed(List<Note> notes, int ear)
    {
        var made = new float[(int)(Seconds(notes) * Noise.Rate)];
        foreach (var n in notes)
        {
            var who = Throated(n.throat);
            var one = ReefHum.Of(who, new List<ReefHum.Beat> { new() { at = 0f, seconds = n.seconds, step = 12f * Mathf.Log(n.ratio) / Mathf.Log(2f), loud = 1f, purr = n.purr, rough = n.rough, comes = n.comes, goes = n.goes } }, ear);
            float loud = n.loud * (1f + (ear == 0 ? -1f : 1f) * 0.4f * n.side);
            int from = (int)(n.at * Noise.Rate);
            for (int i = 0; i < one.Length && from + i < made.Length; i++) made[from + i] += one[i] * loud;
        }
        return made;
    }
}
