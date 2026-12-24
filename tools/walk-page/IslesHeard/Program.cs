using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The strange islands' sounds for the walk page, from the game's own recipes and its own sums (Noise), no recording: `islesheard <folder>` writes a WAV a clip: the sea on a bank and on sand, wind, terns, broad leaves, fronds and dry grass in the wind (WoodRecipes), steam out of a hole in the ground, warm water running over, ropes, drops off a cap, a stalk creaking, a snail's tongue on a mushroom, a whale's breath, a dove, a cricket, and gut strings the wind plays between a whale's ribs. Built against a clone that holds the wood's voices: -p:Isles=<feature/202-ashore-strange>.
public static class Program
{
    const float Peak = 0.84f, Joined = 1.6f, Before = 0.15f, After = 0.25f;

    public static int Main(string[] args)
    {
        NewSounds.On = true;
        Directory.CreateDirectory(args[0]);
        var clips = new Dictionary<string, Func<float[]>>
        {
            ["reef"] = () => Laid(16f, t => t.Loop(WorldRecipes.Surf2.Looped(), 1f, 0.9f).Loop(WorldRecipes.SurfRun.Looped(), 0.5f, 0.95f)),
            ["shore"] = () => Laid(12f, t => t.Loop(SeaRecipes.Sea2.Looped(), 0.5f, 0.8f).Loop(WorldRecipes.SurfRun.Looped(), 0.35f, 0.8f)),
            ["wind"] = () => Laid(16f, t => t.Loop(SeaRecipes.Wind2.Looped(), 1f, 1f)),
            ["tern"] = () => Strokes(1.1f, 6, (t, k) => t.Once(WorldRecipes.Tern2.Once(), 0.02, 1f, 0.94f + 0.03f * k).Once(WorldRecipes.Tern2.Once(), 0.3 + 0.03 * k, k % 2 == 0 ? 0.6f : 0f, 0.98f + 0.02f * k)),
            ["leaves"] = () => Laid(16f, t => t.Loop(WoodRecipes.Leaves.Looped(), 1f, 1f)),
            ["grass"] = () => Laid(16f, t => t.Loop(WoodRecipes.Grass.Looped(), 1f, 1f)),
            ["stream"] = () => Laid(12f, t => t.Loop(WorldRecipes.Stream2.Looped(), 1f, 1f)),
            ["pool"] = () => Laid(12f, t => t.Loop(WorldRecipes.Stream2.Looped(), 0.8f, 0.62f).Loop(WorldRecipes.StreamPlain.Looped(), 0.3f, 0.7f)),
            ["stalk"] = () => Laid(20f, t => t.Loop(SeaRecipes.Creak2.Looped(), 1f, 0.55f)),
            ["ropes"] = () => Laid(20f, t => t.Loop(SeaRecipes.Creak2.Looped(), 1f, 0.8f)),
            ["steam"] = Steam,
            ["drop"] = () => Strokes(0.7f, 8, Drop),
            ["snail"] = () => Strokes(1.6f, 5, Snail),
            ["harp"] = Harp,
            ["dove"] = () => Strokes(2.2f, 4, Dove),
            ["cricket"] = Cricket,
            ["fronds"] = () => Laid(16f, t => t.Loop(WoodRecipes.Fronds.Looped(), 1f, 1f)),
            ["falls"] = () => Laid(12f, t => t.Loop(WorldRecipes.Falls2.Looped(), 1f, 0.92f)),
            ["blow"] = Blow,
        };
        Parallel.ForEach(clips, new ParallelOptions { MaxDegreeOfParallelism = 3 }, c =>
        {
            float[] data = c.Value();
            float most = data.Max(v => Math.Abs(v));
            var whole = new Track(data.Length / (float)Noise.Rate);
            for (int i = 0; i < Math.Min(data.Length, whole.data.Length); i++) whole.data[i] = data[i] * Peak / Math.Max(1e-6f, most);
            whole.Write(Path.Combine(args[0], c.Key + ".wav"));
        });
        return 0;
    }

    static float[] Laid(float seconds, Func<Track, Track> how) => Round(how(new Track(seconds + Joined)).data, seconds);

    static float[] Round(float[] data, float seconds)
    {
        int n = (int)(seconds * Noise.Rate), over = (int)(Joined * Noise.Rate), before = (int)(Before * Noise.Rate), after = (int)(After * Noise.Rate);
        var loop = new float[n];
        for (int i = 0; i < n; i++)
        {
            float u = i < over ? i / (float)over : 1f;
            loop[i] = data[i] * Mathf.Sqrt(u) + (u < 1f ? data[n + i] * Mathf.Sqrt(1f - u) : 0f);
        }
        return Enumerable.Range(0, before + n + after).Select(i => loop[(i - before + n) % n]).ToArray();
    }

    static float[] Strokes(float each, int takes, Func<Track, int, Track> how) => Enumerable.Range(0, takes).SelectMany(k => how(new Track(each), k).data).ToArray();

    static float[] Steam()
    {
        Vector2 swells = Noise.Slow(1.7f), spits = Noise.Slow(0.09f);
        float top = Noise.Pass(5200f), under = Noise.Pass(1500f), deep = Noise.Pass(240f);
        var made = new SoundRecipe("Steam", 16f + Joined, 911u, (ref Maker m) =>
        {
            var s = m.Bank(8);
            float swell = Noise.Wander(ref s[0], m.White(), swells), spit = Noise.Wander(ref s[1], m.White(), spits), n = m.White();
            float hiss = Noise.Low(ref s[2], n, top) - Noise.Low(ref s[3], n, under), low = Noise.Low(ref s[5], Noise.Low(ref s[4], n, deep), deep);
            return hiss * Mathf.Exp(0.6f * swell + 0.35f * spit) + 3.2f * low * Mathf.Exp(0.5f * swell);
        }, 0.12f).Once();
        return Round(made, 16f);
    }

    static float U(int a, int b) => Seeded.Unit(1202, a, b);

    static Track Drop(Track t, int k)
    {
        float from = 760f + 900f * U(k, 0), phase = 0f;
        for (int i = 0; i < t.data.Length; i++)
        {
            float at = i / (float)Noise.Rate - 0.02f;
            if (at < 0f) continue;
            phase += from * (1f + 1.1f * Mathf.Min(at, 0.05f) / 0.05f * 0.5f) / Noise.Rate;
            t.data[i] += Mathf.Sin(phase * 6.28318f) * Noise.Decay(at, 0.035f + 0.02f * U(k, 1)) + 0.4f * Noise.Knock(at, 190f + 60f * U(k, 2), 0.05f);
        }
        return t;
    }

    static Track Snail(Track t, int k)
    {
        uint seed = 77u + (uint)k * 13u;
        float a = 0f, b = 0f, high = Noise.Pass(3600f), under = Noise.Pass(900f);
        int bites = 3 + k % 2;
        for (int i = 0; i < t.data.Length; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float n = (seed >> 8) / 8388608f - 1f, at = i / (float)Noise.Rate, sum = 0f;
            for (int c = 0; c < bites; c++)
            {
                float u = (at - 0.05f - c * (0.36f + 0.05f * U(k, c))) / 0.2f;
                if (u > 0f && u < 1f) sum += Mathf.Sin(u * Mathf.PI) * (0.55f + 0.45f * Mathf.Sin(u * 90f));
            }
            t.data[i] = (Noise.Low(ref a, n, high) - Noise.Low(ref b, n, under)) * sum;
        }
        return t;
    }

    static Track Dove(Track t, int k)
    {
        float phase = 0f, b = 0f, base_ = 470f + 40f * U(k, 1);
        for (int i = 0; i < t.data.Length; i++)
        {
            float at = i / (float)Noise.Rate - 0.05f, loud = 0f, hz = base_;
            foreach (var (from, lasts, up) in new[] { (0f, 0.28f, 1.06f), (0.42f, 0.62f, 1.22f), (1.16f, 0.4f, 1f), (1.62f, 0.4f, 0.98f) })
            {
                float u = (at - from) / lasts;
                if (u <= 0f || u >= 1f) continue;
                loud = Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.7f);
                hz = base_ * Mathf.Lerp(0.94f, up, Mathf.Sin(u * Mathf.PI));
            }
            b += (loud - b) * 0.004f;
            phase = (phase + hz / Noise.Rate) % 1f;
            t.data[i] = (Mathf.Sin(phase * 6.28318f) + 0.12f * Mathf.Sin(phase * 12.56637f)) * b;
        }
        return t;
    }

    static float[] Cricket()
    {
        const float seconds = 12f;
        var data = new float[(int)((seconds + Joined) * Noise.Rate)];
        for (int who = 0; who < 5; who++)
        {
            float every = 0.52f + 0.21f * U(who, 5), hz = 3900f + 700f * U(who, 6), loud = 0.3f + 0.7f * U(who, 7), phase = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float at = (i / (float)Noise.Rate + U(who, 8)) % every, pulse = at < 0.13f ? Mathf.Pow(Mathf.Max(0f, Mathf.Sin(at / 0.13f * Mathf.PI * 4f)), 1.5f) : 0f;
                phase = (phase + hz / Noise.Rate) % 1f;
                data[i] += Mathf.Sin(phase * 6.28318f) * pulse * loud;
            }
        }
        return Round(data, seconds);
    }

    static float[] Blow()
    {
        var data = new float[(int)(4f * Noise.Rate)];
        uint seed = 4711u;
        float a = 0f, b = 0f, c = 0f, d = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float n = (seed >> 8) / 8388608f - 1f, at = i / (float)Noise.Rate, out_ = Mathf.Clamp01(at / 0.06f) * Mathf.Exp(-Mathf.Max(0f, at - 0.35f) * 3.4f), in_ = Mathf.Max(0f, Mathf.Sin((at - 1.5f) / 0.9f * Mathf.PI)) * (at > 1.5f && at < 2.4f ? 1f : 0f);
            float top = Noise.Pass(3800f * out_ + 700f), wide = Noise.Low(ref a, n, top) - Noise.Low(ref b, n, Noise.Pass(260f)), low = Noise.Low(ref c, n, Noise.Pass(420f)) - Noise.Low(ref d, n, Noise.Pass(120f));
            data[i] = wide * out_ + 2.6f * low * (0.8f * out_ + 0.5f * in_);
        }
        return data;
    }

    static float[] Harp()
    {
        const float seconds = 48f;
        float[] partials = { 98f, 147f, 196f, 245f, 294f, 392f, 441f, 588f };
        var data = new float[(int)((seconds + Joined) * Noise.Rate)];
        for (int p = 0; p < partials.Length; p++)
            foreach (float off in new[] { -0.16f, 0.21f })
            {
                float phase = U(p, 3), hz = partials[p] + off * (1f + p * 0.3f);
                for (int i = 0; i < data.Length; i++)
                {
                    float at = i / (float)Noise.Rate, gust = 0.5f + 0.5f * Mathf.Sin(at * 0.26f + 1.1f), sings = Mathf.Max(0f, Mathf.Sin(at * (0.17f + 0.043f * p) + p * 1.9f + off * 3f));
                    phase = (phase + hz / Noise.Rate) % 1f;
                    data[i] += Mathf.Sin(phase * 6.28318f + 0.25f * Mathf.Sin(phase * 12.56637f)) * sings * sings * (0.15f + 0.85f * gust) / (1f + 0.35f * p);
                }
            }
        return Round(data, seconds);
    }
}
