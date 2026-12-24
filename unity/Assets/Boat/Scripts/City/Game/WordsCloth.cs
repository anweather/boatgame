using System.Collections.Generic;
using UnityEngine;

// The cloth a special moment's words are on (SpecialMoments, D50), as plain sums: each people's own ground, thread, bands and border figure (a city's as its kind says them, CityKind.cloth), woven into a small picture; how a hand unrolls it, in three pulls; and how the wind moves it. The letters are light on a dark ground, as easy to read as any others.
public static class WordsCloth
{
    public enum Figure { Diamonds, Ribs, Rings, Checks, Steps, Scales, Lashings, Chevrons, Grid, Mirrored }

    public readonly struct Weave
    {
        public readonly Figure figure;
        public readonly Color32 ground, thread, first, second, third, letters;

        public Weave(Figure figure, uint ground, uint thread, uint first, uint second, uint third, uint letters)
        {
            this.figure = figure;
            (this.ground, this.thread, this.first, this.second, this.third, this.letters) = (Of(ground), Of(thread), Of(first), Of(second), Of(third), Of(letters));
        }

        public static Weave Read(string said)
        {
            var parts = said.Split(' ');
            uint At(int i) => System.Convert.ToUInt32(parts[i], 16);
            return new Weave(System.Enum.Parse<Figure>(parts[0]), At(1), At(2), At(3), At(4), At(5), At(6));
        }

        static Color32 Of(uint c) => new((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
    }

    public const float Hem = 1.5f, Unrolls = 2.15f, RollsUp = 1.1f, Roll = 0.05f, Sways = 0.0045f, Border = 0.92f;
    public const int Dots = 20;

    const string Home = "Diamonds 1F2C49 2B3B5E A84030 C08A2E D8CBAE FBF3DF";

    static readonly Dictionary<string, Weave> read = new();

    public static IEnumerable<string> Peoples
    {
        get
        {
            yield return "home";
            foreach (var k in CityKinds.All) yield return k.voice;
        }
    }

    public static Weave Of(string people)
    {
        lock (read)
        {
            if (read.TryGetValue(people ?? "", out var w)) return w;
            var kind = System.Array.Find(CityKinds.All, k => k.voice == people);
            return read[people ?? ""] = Weave.Read(kind?.cloth ?? Home);
        }
    }

    public static float Open(float since) => 0.42f * PersonTurns.Soft(since / 0.7f) + 0.4f * PersonTurns.Soft((since - 0.85f) / 0.75f) + 0.18f * PersonTurns.Soft((since - 1.65f) / 0.5f);

    public static float OpenAt(float since, float left) => Mathf.Min(Open(since), PersonTurns.Soft(left / RollsUp));

    public static Vector2 Sway(float u, float v, float seconds, float open)
    {
        float wave = u * 7f + seconds * 1.6f, much = Sways * (0.35f + 0.65f * v) * Mathf.Min(1f, open * 2f);
        return new Vector2(0.25f * Mathf.Cos(wave * 0.6f + v * 3f), Mathf.Sin(wave) + 0.4f * Mathf.Sin(wave * 2.3f + 1f)) * much;
    }

    public static float Slope(float u, float seconds)
    {
        float wave = u * 7f + seconds * 1.6f;
        return Mathf.Cos(wave) + 0.6f * Mathf.Cos(wave * 2.3f + 1f);
    }

    static bool Drawn(Figure f, float x, float y, out int which)
    {
        float n = Mathf.Floor(x), a = x - n - 0.5f, b = y - 0.5f;
        which = ((int)n & 1) == 0 ? 0 : 1;
        switch (f)
        {
            case Figure.Diamonds: return Mathf.Abs(a) + Mathf.Abs(b) < 0.46f && Mathf.Abs(a) + Mathf.Abs(b) > 0.17f;
            case Figure.Ribs: return Mathf.Abs(a - 0.16f * Mathf.Cos(b * 3.1f)) < 0.13f;
            case Figure.Rings: return Mathf.Sqrt(a * a + b * b) is > 0.24f and < 0.42f;
            case Figure.Checks: return (a > 0f) == (b > 0f);
            case Figure.Steps: return y < 0.25f + 0.25f * Mathf.Floor((x - n) * 4f);
            case Figure.Scales: return Mathf.Sqrt(a * a + (y - 0.95f) * (y - 0.95f)) is > 0.62f and < 0.84f || Mathf.Sqrt(a * a + (y - 0.95f) * (y - 0.95f)) < 0.3f;
            case Figure.Lashings: return Mathf.Abs(Mathf.Abs(a) - Mathf.Abs(b)) < 0.11f;
            case Figure.Chevrons: return Mathf.Repeat(y - Mathf.Abs(a) * 1.2f, 0.5f) < 0.24f;
            case Figure.Grid: return Mathf.Abs(a) > 0.36f || Mathf.Abs(b) > 0.36f || Mathf.Abs(a) < 0.12f && Mathf.Abs(b) < 0.12f;
            default:
                which = b > 0f ? 0 : 1;
                return Mathf.Abs(a) < 0.34f * (1f - Mathf.Abs(Mathf.Abs(b) - 0.24f) / 0.24f);
        }
    }

    public static Color32[] Woven(string people, float wideEm, float highEm, out int wide, out int high)
    {
        var w = Of(people);
        wide = Mathf.Max(8, Mathf.RoundToInt(wideEm * Dots));
        high = Mathf.Max(8, Mathf.RoundToInt(highEm * Dots));
        var dots = new Color32[wide * high];
        int figures = Mathf.Max(2, Mathf.RoundToInt(wideEm / 0.56f));
        for (int j = 0; j < high; j++)
        {
            float v = Mathf.Min(j + 0.5f, high - j - 0.5f) / Dots;
            for (int i = 0; i < wide; i++)
            {
                float u = (i + 0.5f) / wide, edge = Mathf.Min(i + 0.5f, wide - i - 0.5f) / Dots;
                var c = ((i >> 1) + (j >> 1)) % 2 == 0 && Seeded.Unit(i, j, 5010) < 0.7f ? w.thread : w.ground;
                if (v < 0.14f || edge < 0.12f) c = w.first;
                else if (v is > 0.18f and < 0.23f || v is > 0.76f and < 0.81f) c = w.second;
                else if (v is > 0.27f and < 0.72f && Drawn(w.figure, u * figures, (v - 0.27f) / 0.45f, out int which)) c = which == 0 ? w.first : w.third;
                dots[j * wide + i] = c;
            }
        }
        return dots;
    }
}
