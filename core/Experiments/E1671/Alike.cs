// How alike two towns' lights are (#1671), asked of the picture and not of the data: the colours of the light (how much of it the two have in common), its shape (the light slid and stretched over the other's) and how it moves (how far its brightness and its brightest point go in half a minute), multiplied; and a sum in a crew's place that knows each kind's night from another island's town of that kind and picks which of nine, or of four, this one is.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Print
{
    public const int Bins = 24, Wide = 81, High = 24;
    public readonly float[] colours = new float[Bins * Bins], shape = new float[Wide * High];
    public float beats, climbs, lit;
    static readonly float[] Times = { 0f, 0.7f, 1.6f, 4.5f, 11f, 16f, 24f };

    public static Print Of(Sight s, Waves sea)
    {
        var p = new Print();
        int w = (Mathf.CeilToInt(s.half * 2f) + 8 + 255) / 256 * 256, h = 24 + Mathf.CeilToInt(150f / s.away / Night.Pixel);
        const float seaAt = 0.62f;
        var totals = new float[Times.Length];
        var tops = new float[Times.Length];
        var sum = new float[w * h];
        for (int t = 0; t < Times.Length; t++)
        {
            var pic = Night.Light(s, sea, Times[t], w, h, 1, seaAt, out _, false);
            float best = 0f;
            for (int k = 0; k < pic.Length; k++)
            {
                if (pic[k].x + pic[k].y + pic[k].z < 0.01f) continue;
                var lab = Lab(Night.Shown(pic[k]));
                sum[k] += lab.x;
                totals[t] += lab.x;
                float a = Mathf.Clamp(lab.y / 8f + Bins * 0.5f, 1f, Bins - 2.01f), b = Mathf.Clamp(lab.z / 8f + Bins * 0.5f, 1f, Bins - 2.01f);
                int ia = (int)a, ib = (int)b;
                for (int q = 0; q < 2; q++)
                    for (int r = 0; r < 2; r++) p.colours[(ib + q) * Bins + ia + r] += lab.x * (r == 0 ? 1f - a + ia : a - ia) * (q == 0 ? 1f - b + ib : b - ib);
            }
            for (int y = 1; y + 1 < h; y++)
                for (int x = 1; x + 1 < w; x++)
                {
                    var at = pic[y * w + x];
                    float n = 0f;
                    if ((at.x + at.y + at.z) * 9f < best) continue;
                    for (int q = -1; q <= 1; q++)
                        for (int r = -1; r <= 1; r++)
                        {
                            var c = pic[(y + q) * w + x + r];
                            n += c.x + c.y + c.z;
                        }
                    if (n <= best * 1.02f) continue;
                    best = n;
                    tops[t] = y;
                }
        }
        p.lit = totals.Average();
        if (p.lit <= 0f) return p;
        p.beats = Spread(totals) / p.lit;
        p.climbs = Spread(tops);
        Blur(p.colours, Bins, Bins);
        Normal(p.colours);
        float middle = 0f, all = 0f;
        for (int k = 0; k < sum.Length; k++)
        {
            middle += sum[k] * (k % w);
            all += sum[k];
        }
        middle /= all;
        float scale = Wide / (s.half * 2f);
        int seaRow = Mathf.RoundToInt(h * seaAt);
        for (int k = 0; k < sum.Length; k++)
        {
            int x = Mathf.RoundToInt((k % w - middle) * scale + Wide / 2), y = Mathf.RoundToInt((k / w - seaRow) * Mathf.Min(1f, s.away / 5000f) + High * 0.7f);
            if (x >= 0 && x < Wide && y >= 0 && y < High) p.shape[y * Wide + x] += sum[k];
        }
        Blur(p.shape, Wide, High);
        Normal(p.shape);
        return p;
    }

    static float Spread(float[] v)
    {
        float m = v.Average();
        return Mathf.Sqrt(v.Average(x => (x - m) * (x - m)));
    }

    static void Blur(float[] v, int w, int h)
    {
        var o = (float[])v.Clone();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float s = 0f, n = 0f;
                for (int q = -1; q <= 1; q++)
                    for (int r = -1; r <= 1; r++)
                    {
                        if (y + q < 0 || y + q >= h || x + r < 0 || x + r >= w) continue;
                        float k = (q == 0 ? 2f : 1f) * (r == 0 ? 2f : 1f);
                        s += o[(y + q) * w + x + r] * k;
                        n += k;
                    }
                v[y * w + x] = s / n;
            }
    }

    static void Normal(float[] v)
    {
        float s = v.Sum();
        if (s > 0f)
            for (int k = 0; k < v.Length; k++) v[k] /= s;
    }

    static Vector3 Lab(Vector3 srgb)
    {
        float L(float v) => v <= 0.04045f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
        float F(float t) => t > 0.008856f ? Mathf.Pow(t, 1f / 3f) : 7.787f * t + 16f / 116f;
        float r = L(srgb.x), g = L(srgb.y), b = L(srgb.z);
        float x = F((0.4124f * r + 0.3576f * g + 0.1805f * b) / 0.9505f), y = F(0.2126f * r + 0.7152f * g + 0.0722f * b), z = F((0.0193f * r + 0.1192f * g + 0.9505f * b) / 1.089f);
        return new Vector3(116f * y - 16f, 500f * (x - y), 200f * (y - z));
    }

    static float Common(float[] a, float[] b)
    {
        float s = 0f;
        for (int k = 0; k < a.Length; k++) s += Mathf.Min(a[k], b[k]);
        return s;
    }

    public static float Alike(Print a, Print b, bool grey)
    {
        if (a.lit <= 0f || b.lit <= 0f) return a.lit <= 0f && b.lit <= 0f ? 1f : 0f;
        float shape = 0f;
        for (int slide = -12; slide <= 12; slide += 2)
            for (int flip = 0; flip < 2; flip++)
            {
                float s = 0f;
                for (int y = 0; y < High; y++)
                    for (int x = 0; x < Wide; x++)
                    {
                        int o = (flip == 0 ? x : Wide - 1 - x) + slide;
                        if (o >= 0 && o < Wide) s += Mathf.Min(a.shape[y * Wide + x], b.shape[y * Wide + o]);
                    }
                shape = Mathf.Max(shape, s);
            }
        float moves = Mathf.Exp(-Mathf.Abs(a.beats - b.beats) / 0.12f) * Mathf.Exp(-Mathf.Abs(a.climbs - b.climbs) / 4f);
        float seen = Mathf.Pow(shape, 0.35f) * Mathf.Pow(moves, 0.15f);
        return grey ? seen * seen : seen * Mathf.Pow(Common(a.colours, b.colours), 0.5f);
    }
}

public static class Alike
{
    public static readonly float[] From = { 8000f, 5000f, 3000f, 1500f, 500f };
    static readonly float[] Turns = { 0f, -25f, 25f };

    public static string Numbers(List<Town> towns, int way)
    {
        var kinds = CityKinds.All.Select(k => k.id).ToArray();
        var text = new StringBuilder(way > 0 ? "" : "| night | seen | from | picked of nine | of four | of four without colour | pairs of kinds alike | the most alike |\n|---|---|---|---|---|---|---|---|\n");
        var ways = new[] { ("clear, calm", Night.Clear, 0f, 21f), ("haze, calm", Night.Hazy, 0f, 21f), ("clear, a strong wind's sea", Night.Clear, 3f, 21f), ("clear, calm, two at night", Night.Clear, 0f, 2f) };
        foreach (var (name, air, rough, hour) in new[] { ways[way] })
        {
            var sea = new Waves(rough);
            foreach (float d in From)
                foreach (bool own in new[] { false, true })
                {
                    var prints = new Print[towns.Count, Turns.Length];
                    Parallel.For(0, towns.Count * Turns.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
                        prints[k / Turns.Length, k % Turns.Length] = Print.Of(Night.Of(towns[k / Turns.Length], own, d, Turns[k % Turns.Length], hour, air), sea));
                    float nine = 0f, four = 0f, grey = 0f;
                    int asked = 0;
                    var pairs = new float[9, 9];
                    var counts = new int[9, 9];
                    for (int i = 0; i < towns.Count; i++)
                        for (int t = 0; t < Turns.Length; t++)
                        {
                            asked++;
                            for (int g = 0; g < 2; g++)
                            {
                                var score = new float[9];
                                Array.Fill(score, -1f);
                                for (int j = 0; j < towns.Count; j++)
                                {
                                    if (j == i || towns[j].seed == towns[i].seed && towns[j].kind == towns[i].kind) continue;
                                    int kind = Array.IndexOf(kinds, towns[j].kind);
                                    float a = Print.Alike(prints[i, t], prints[j, 0], g == 1);
                                    score[kind] = Mathf.Max(score[kind], a);
                                    if (g == 1) continue;
                                    int mine = Array.IndexOf(kinds, towns[i].kind);
                                    pairs[mine, kind] += a;
                                    counts[mine, kind]++;
                                }
                                int right = Array.IndexOf(kinds, towns[i].kind), below = 0;
                                for (int k = 0; k < 9; k++)
                                    if (k != right && score[k] < score[right]) below++;
                                float ofFour = below * (below - 1) * (below - 2) / (8f * 7f * 6f);
                                if (g == 1) grey += ofFour;
                                else
                                {
                                    four += ofFour;
                                    if (below == 8) nine++;
                                }
                            }
                        }
                    if (prints.Cast<Print>().Count(p => p.lit <= 0f) > towns.Count)
                    {
                        text.AppendLine(FormattableString.Invariant($"| {(own ? "its own" : "today")} | {name} | {d / 1000f:0.#} km | nothing to see | | | | |"));
                        continue;
                    }
                    float same = Enumerable.Range(0, 9).Where(k => counts[k, k] > 0).Select(k => pairs[k, k] / counts[k, k]).OrderBy(v => v).ElementAt(4);
                    var alike = new List<(float v, string what)>();
                    for (int a = 0; a < 9; a++)
                        for (int b = a + 1; b < 9; b++) alike.Add(((pairs[a, b] + pairs[b, a]) / (counts[a, b] + counts[b, a]), kinds[a] + " and " + kinds[b]));
                    alike.Sort((a, b) => b.v.CompareTo(a.v));
                    text.AppendLine(FormattableString.Invariant($"| {(own ? "its own" : "today")} | {name} | {d / 1000f:0.#} km | {nine / asked:0%} | {four / asked:0%} | {grey / asked:0%} | {alike.Count(p => p.v >= Known)} of 36 | {string.Join("; ", alike.Take(3).Select(p => FormattableString.Invariant($"{p.what} {p.v:0.00}")))} (two of a kind {same:0.00}) |"));
                }
        }
        return text.ToString();
    }

    public const float Known = 0.6f;
}
