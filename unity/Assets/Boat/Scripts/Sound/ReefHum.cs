using System.Collections.Generic;
using UnityEngine;

// The hum of the people of the reef, half of how they speak (the other half runs over their skin), made from numbers (#317's brief): a bladder of air under the ribs that beats like a loose drum many times a second, as the fishes that grunt and purr do, and a body that rings low round it. Every beat stands on a step and stays there, so it is no whale's long slide; nothing in it lies over 1,200 a second, so nothing tinkles. A feeling is in how it beats: calm two slow steps down, glad three quick ones up, afraid short, thin and far between, angry a low rattle that comes on, a joke beats that hop closer and fall over. Heard wide: each ear has its own of two throats a hair apart. The same person, feeling and moment, the same samples on every machine.
public static class ReefHum
{
    public const float Highest = 1200f, Level = 0.17f, Tail = 0.5f, Apart = 0.0045f, Later = 0.007f;
    const int Most = 14;

    public enum Feeling { Calm, Glad, Afraid, Angry, Joke }

    public struct Throat
    {
        public float hz, rings, purrs, rough;
        public int seed;

        public static Throat Of(int seed, bool child, bool woman, bool old)
        {
            float U(int k) => Seeded.Unit(seed, k, 3, 31701);
            float hz = (child ? 168f : woman ? 118f : 82f) * (old ? 0.9f : 1f) * (0.93f + 0.14f * U(1));
            return new Throat { seed = seed, hz = hz, rings = (child ? 1.45f : woman ? 1.15f : 1f) * (0.95f + 0.1f * U(2)), purrs = (child ? 31f : woman ? 25f : 21f) * (0.9f + 0.2f * U(3)), rough = Mathf.Clamp01((old ? 0.62f : 0.4f) + 0.16f * U(4)) };
        }
    }

    public struct Beat
    {
        public float at, seconds, step, loud, purr, rough, comes, goes;
        public float End => at + seconds;
    }

    public static List<Beat> Beats(Throat who, Feeling feeling, int moment, int many = 0)
    {
        float U(int i, int k) => Seeded.Unit(who.seed * 17 + (int)feeling, moment * 64 + i, k, 31702);
        var all = new List<Beat>();
        int count = many > 0 ? many : feeling switch { Feeling.Calm => 4, Feeling.Glad => 6, Feeling.Afraid => 5, Feeling.Angry => 5, _ => 8 };
        float at = 0.05f;
        for (int i = 0; i < count; i++)
        {
            float u = count > 1 ? i / (count - 1f) : 0f, way = U(i, 1);
            var b = feeling switch
            {
                Feeling.Calm => new Beat { seconds = 0.52f + 0.22f * way, step = i % 2 == 0 ? 0f : -2f - (way > 0.6f ? 3f : 0f), loud = 0.8f, purr = 1f, rough = 0.75f, comes = 0.07f },
                Feeling.Glad => new Beat { seconds = i % 3 == 2 ? 0.44f : 0.17f, step = (i % 3) switch { 0 => 0f, 1 => 4f, _ => 7f }, loud = 0.8f + 0.2f * (i % 3 / 2f), purr = 1.45f, rough = 0.5f, comes = 0.025f },
                Feeling.Afraid => new Beat { seconds = 0.10f + 0.05f * way, step = 5f + (i % 2), loud = 0.42f - 0.12f * u, purr = 1.9f, rough = 1.25f, comes = 0.012f },
                Feeling.Angry => new Beat { seconds = 0.34f + 0.16f * u, step = -5f, loud = 0.65f + 0.35f * u, purr = 0.62f + 0.25f * u, rough = 1.9f, comes = 0.01f },
                _ => new Beat { seconds = Mathf.Lerp(0.20f, 0.07f, u), step = i == count - 1 ? -7f : i % 2 == 0 ? 3f : 0f, loud = i == count - 1 ? 1f : 0.62f + 0.2f * way, purr = 1.2f, rough = 0.8f, comes = 0.012f },
            };
            if (feeling == Feeling.Joke && i == count - 1) b.seconds = 0.42f;
            b.at = at;
            all.Add(b);
            at = b.End + feeling switch { Feeling.Calm => i % 2 == 1 ? 0.34f : 0.06f, Feeling.Glad => i % 3 == 2 ? 0.2f : 0.025f, Feeling.Afraid => 0.22f + 0.3f * way, Feeling.Angry => 0.05f, _ => Mathf.Lerp(0.15f, 0.03f, u) };
        }
        return all;
    }

    public static float Seconds(List<Beat> beats) => beats.Count == 0 ? 0f : beats[beats.Count - 1].End + Mathf.Max(Tail, beats[beats.Count - 1].goes + 0.05f);

    public static float[] Of(Throat who, List<Beat> beats, int ear)
    {
        var data = new float[Mathf.CeilToInt(Seconds(beats) * Noise.Rate)];
        float side = ear == 0 ? -1f : 1f;
        foreach (var b in beats) Lay(data, who, b, side);
        Eased(data);
        return data;
    }

    public static float Rings(float hz, float rings)
    {
        float One(float at, float wide, float much) => much / (1f + (hz - at * rings) * (hz - at * rings) / (wide * wide));
        return One(165f, 70f, 1f) + One(340f, 85f, 0.55f) + One(610f, 120f, 0.2f);
    }

    static void Lay(float[] data, Throat who, Beat b, float side)
    {
        float hz = who.hz * Mathf.Pow(2f, b.step / 12f) * (1f + side * Apart), purr = who.purrs * b.purr * (1f + side * Apart * 2f), rough = Mathf.Clamp01(who.rough * b.rough), late = side > 0f ? Later : 0f;
        var loud = new float[Most];
        for (int h = 0; h < Most; h++)
        {
            float at = hz * (h + 1);
            loud[h] = at > Highest * 0.85f ? 0f : Rings(at, who.rings) / Mathf.Pow(h + 1f, 0.35f);
        }
        float lets = b.goes > 0f ? b.goes : Mathf.Min(0.16f, b.seconds * 0.5f);
        int from = Mathf.Max(0, (int)((b.at + late) * Noise.Rate)), to = Mathf.Min(data.Length, (int)((b.End + late + lets) * Noise.Rate));
        for (int i = from; i < to; i++)
        {
            float t = i / (float)Noise.Rate - b.at - late, env = Soft(t / b.comes) * (1f - Soft((t - b.seconds) / lets));
            float beat = Mathf.Pow(0.5f + 0.5f * Mathf.Cos(2f * Mathf.PI * purr * t), 1.6f), shakes = 1f - rough + rough * beat * 1.5f, sum = 0f;
            float phase = 2f * Mathf.PI * (hz * t + 0.0016f * hz * Mathf.Sin(2f * Mathf.PI * 0.8f * t));
            for (int h = 0; h < Most; h++)
                if (loud[h] > 0f) sum += loud[h] * Mathf.Sin(phase * (h + 1) + h * h * 0.7f + side * 0.3f * h);
            data[i] += Level * b.loud * env * shakes * sum;
        }
    }

    static void Eased(float[] data)
    {
        float low = 0f, lower = 0f, k = 1f - Mathf.Exp(-2f * Mathf.PI * Highest / Noise.Rate);
        for (int i = 0; i < data.Length; i++)
        {
            low += (data[i] - low) * k;
            lower += (low - lower) * k;
            data[i] = lower / (1f + Mathf.Abs(lower) * 0.6f);
        }
    }

    static float Soft(float u)
    {
        u = Mathf.Clamp01(u);
        return u * u * (3f - 2f * u);
    }
}
