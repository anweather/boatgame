using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The ears' mix with no Unity (-ears, the voyage by ear): sounds laid at moments and loops turned up and down as the game's own rules say, each placed round the ears, played through the game's own voices (Voices' pool of forty, the next in turn cut, or WhichPlays with -ears), into two ears at once and into a pair of ears for each voice group, with the soft ceiling last (SoftCeiling); and what it all is in numbers: each group's energy in the ear's twenty-four bands ten times a second, and what became of every sound asked for. Panning, falling off and steps between samples are stand-ins for Unity's.
public sealed class Heard
{
    public string group, name;
    public float[] clip;
    public bool loops, fixedPlace, endless;
    public double at, until = double.PositiveInfinity;
    public float loud = 1f, pitch = 1f, near, far, steep = 1f, bearing, distance, indoors, hz;
    public Func<double, float> loudAt, pitchAt, bearingAt, distanceAt, dullAt;
    public int seed;

    public void Under(float roof)
    {
        indoors = roof;
        hz = NewSounds.Ears && roof > 0f ? Muffle.OpenHz * Mathf.Pow(2600f / Muffle.OpenHz, roof) : 0f;
    }

    public float Loud(double t) => loudAt != null ? loudAt(t) : loud;

    public float Pitch(double t) => pitchAt != null ? pitchAt(t) : pitch;

    public float Fall(double t) => far <= 0f ? 1f : Falling(near, far, distanceAt != null ? distanceAt(t) : distance, steep);

    public float Side(double t) => far <= 0f ? 0f : Mathf.Sin((bearingAt != null ? bearingAt(t) : bearing) * Mathf.Deg2Rad) * 0.92f;

    public static float Falling(float near, float far, float distance, float steep)
    {
        if (distance >= far) return 0f;
        float g = distance <= near ? 1f : Mathf.Pow(near / distance, steep), edge = Mathf.InverseLerp(far * 0.6f, far, distance);
        return g * (1f - edge * edge * (3f - 2f * edge));
    }
}

public sealed class SceneMixed
{
    public string id;
    public float seconds;
    public string[] groups;
    public float[] mix;
    public float[][] stems;
    public float[][] bands;
    public List<string> fates = new(), shots = new();
    public int asked, started, silent, cut, cutLouder, most, mostReal;
    public float lufs, peak, least = 1f;
}

public static class VoyageMix
{
    public const int Block = 441, Pool = 40, Bands = 24, Hop = 2205, Window = 2048;
    public const float Master = 0.7f;

    static readonly float[] edges = { 20f, 100f, 200f, 300f, 400f, 510f, 630f, 770f, 920f, 1080f, 1270f, 1480f, 1720f, 2000f, 2320f, 2700f, 3150f, 3700f, 4400f, 5300f, 6400f, 7700f, 9500f, 11025f, 15500f };

    sealed class Shot
    {
        public Heard of;
        public float gain;
        public double from, to;
        public Shot cutBy;
    }

    public static SceneMixed Mix(string id, float seconds, List<Heard> all, bool stems)
    {
        var made = new SceneMixed { id = id, seconds = seconds };
        int n = (int)(seconds * Noise.Rate);
        made.groups = all.Select(h => h.group).Distinct().OrderBy(g => g, StringComparer.Ordinal).ToArray();
        var into = made.groups.ToDictionary(g => g, _ => new float[2 * n]);
        foreach (var loop in all.Where(h => h.loops)) Loop(loop, into[loop.group], n);
        foreach (var shot in Allotted(all.Where(h => !h.loops).OrderBy(h => h.at).ToList(), made)) Once(shot, into[shot.of.group], n);
        made.mix = new float[2 * n];
        foreach (var g in made.groups)
        {
            var s = into[g];
            for (int i = 0; i < s.Length; i++) made.mix[i] += s[i];
        }
        if (NewSounds.Ears)
        {
            var ceiling = new SoftCeiling(Noise.Rate, 2);
            var block = new float[2 * Block];
            for (int at = 0; at + 2 * Block <= made.mix.Length; at += 2 * Block)
            {
                Array.Copy(made.mix, at, block, 0, block.Length);
                ceiling.Run(block, Block);
                Array.Copy(block, 0, made.mix, at, block.Length);
                made.least = Math.Min(made.least, ceiling.Gain);
            }
        }
        float lift = Master * (NewSounds.Ears ? SoftCeiling.Lift : 1f);
        foreach (var g in made.groups)
        {
            var s = into[g];
            for (int i = 0; i < s.Length; i++) s[i] *= lift;
        }
        double sum = 0.0;
        for (int i = 0; i < made.mix.Length; i++)
        {
            float x = made.mix[i];
            made.peak = Math.Max(made.peak, Math.Abs(x));
            made.mix[i] = x = Math.Clamp(x, -1f, 1f) * Master;
        }
        for (int c = 0; c < 2; c++)
        {
            var ear = new Loudness(Noise.Rate);
            for (int i = c; i < made.mix.Length; i += 2)
            {
                double v = ear.Weighed(made.mix[i]);
                sum += v * v;
            }
        }
        made.lufs = Loudness.Lufs(sum / n);
        made.bands = made.groups.Select(g => Banded(into[g], n)).ToArray();
        if (stems) made.stems = made.groups.Select(g => into[g]).ToArray();
        return made;
    }

    static List<Shot> Allotted(List<Heard> shots, SceneMixed made)
    {
        var pool = new Shot[Pool];
        var played = new List<Shot>();
        int next = 0;
        foreach (var h in shots)
        {
            made.asked++;
            float gain = h.loud * h.Fall(h.at);
            string fate = "played";
            int slot = -1, busy = 0;
            for (int i = 0; i < Pool; i++) if (pool[i] != null && pool[i].to > h.at) busy++;
            if (h.loud <= 1e-4f) continue;
            if (NewSounds.Ears)
            {
                if (!WhichPlays.Starts(gain))
                {
                    made.silent++;
                    made.fates.Add($"{made.id}\t{h.at:0.00}\t{h.name}\t{Noise.Db(gain):0}\tnever started: it cannot be heard");
                    continue;
                }
                for (int i = 0; i < Pool && slot < 0; i++) if (pool[i] == null || pool[i].to <= h.at) slot = i;
                if (slot < 0)
                {
                    var now = Array.ConvertAll(pool, p => new Playing { loud = p.gain, gone = (float)(h.at - p.from), lasts = (float)(p.to - p.from), matters = WhichPlays.Matters(p.of.group) });
                    slot = WhichPlays.GivesWay(now, Pool, gain, WhichPlays.Matters(h.group));
                    if (slot < 0)
                    {
                        made.cut++;
                        made.fates.Add($"{made.id}\t{h.at:0.00}\t{h.name}\t{Noise.Db(gain):0}\tnever started: every voice was busy with something louder");
                        continue;
                    }
                }
            }
            else
            {
                if (gain < WhichPlays.Silent) made.silent++;
                for (int k = 0; k < Pool && slot < 0; k++) if (pool[(next + k) % Pool] == null || pool[(next + k) % Pool].to <= h.at) slot = (next + k) % Pool;
                if (slot < 0) slot = next % Pool;
                next = (next + 1) % Pool;
            }
            var shot = new Shot { of = h, gain = gain, from = h.at, to = h.at + h.clip.Length / (double)Noise.Rate / Mathf.Clamp(h.pitch, 0.3f, 2.5f) };
            if (pool[slot] != null && pool[slot].to > h.at)
            {
                made.cut++;
                if (pool[slot].gain > gain) made.cutLouder++;
                fate = $"played; cut {pool[slot].of.name} ({Noise.Db(pool[slot].gain):0} dB)";
                pool[slot].to = h.at;
                pool[slot].cutBy = shot;
            }
            pool[slot] = shot;
            played.Add(shot);
            made.shots.Add($"{made.id}\t{h.at:0.000}\t{h.group}\t{h.name}\t{h.pitch:0.000}\t{Noise.Db(gain):0.0}");
            made.started++;
            made.most = Math.Max(made.most, Math.Min(busy + 1, Pool));
            if (fate != "played") made.fates.Add($"{made.id}\t{h.at:0.00}\t{h.name}\t{Noise.Db(gain):0}\t{fate}");
        }
        return played;
    }

    static void Once(Shot shot, float[] into, int n)
    {
        var h = shot.of;
        float pitch = Mathf.Clamp(h.pitch, 0.3f, 2.5f), loud = Mathf.Clamp01(h.loud) * h.Fall(h.at), turn = (h.Side(h.at) + 1f) * Mathf.PI * 0.25f, left = Mathf.Cos(turn) * loud, right = Mathf.Sin(turn) * loud;
        double at = 0.0;
        float a = 0f, b = 0f, pole = h.indoors > 0f ? Muffle.Pole(h.hz > 0f ? h.hz : Muffle.Cutoff(h.indoors), Noise.Rate) : 1f;
        int stop = (int)Math.Min(n, shot.to * Noise.Rate);
        for (int i = (int)(h.at * Noise.Rate); i < stop && at < h.clip.Length - 1; i++, at += pitch)
        {
            if (i < 0) continue;
            int k = (int)at;
            float x = h.clip[k] + (h.clip[k + 1] - h.clip[k]) * (float)(at - k);
            if (h.indoors > 0f)
            {
                a += (x - a) * pole;
                b += (a - b) * pole;
                x = b;
            }
            into[2 * i] += x * left;
            into[2 * i + 1] += x * right;
        }
    }

    static void Loop(Heard h, float[] into, int n)
    {
        float leftWas = 0f, rightWas = 0f, dullWas = 0f;
        double at = h.seed * 7919.0 % h.clip.Length;
        var wander = h.endless && NewSounds.Ears && h.clip.Length >= NeverTwice.Worth * Noise.Rate ? new NeverTwice(h.seed, h.clip.Length / (double)Noise.Rate) : null;
        HeardStretch now = wander?.Now ?? default, before = default;
        double clock = 0.0;
        float a0 = 0f, b0 = 0f;
        for (int block = 0; block * Block < n; block++)
        {
            double t = block * Block / (double)Noise.Rate;
            float loud = t >= h.at && t < h.until ? Mathf.Clamp01(h.Loud(t)) * h.Fall(t) : 0f, turn = (h.Side(t) + 1f) * Mathf.PI * 0.25f, left = Mathf.Cos(turn) * loud, right = Mathf.Sin(turn) * loud;
            float pitch = Mathf.Clamp(h.Pitch(t), 0.3f, 2.5f), dull = h.dullAt?.Invoke(t) ?? h.indoors, pole = dull > 0f ? Muffle.Pole(h.hz > 0f ? h.hz : Muffle.Cutoff(dull), Noise.Rate) : 1f;
            int stop = Math.Min(n, (block + 1) * Block);
            for (int i = block * Block; i < stop; i++)
            {
                float u = (i - block * Block) / (float)Block, x;
                if (wander == null)
                {
                    x = Read(h.clip, at);
                    at += pitch;
                    if (at >= h.clip.Length) at -= h.clip.Length;
                }
                else
                {
                    x = Read(h.clip, (now.from + clock - now.at) * Noise.Rate) * NeverTwice.Share(clock - now.at, now.lasts);
                    if (clock < before.Ends) x += Read(h.clip, (before.from + clock - before.at) * Noise.Rate) * NeverTwice.Share(clock - before.at, before.lasts);
                    clock += pitch / (double)Noise.Rate;
                    if (clock >= now.Ends - NeverTwice.Over)
                    {
                        before = now;
                        now = wander.After();
                    }
                }
                if (dull > 0f || dullWas > 0f)
                {
                    a0 += (x - a0) * pole;
                    b0 += (a0 - b0) * pole;
                    x = b0;
                }
                into[2 * i] += x * (leftWas + (left - leftWas) * u);
                into[2 * i + 1] += x * (rightWas + (right - rightWas) * u);
            }
            (leftWas, rightWas, dullWas) = (left, right, dull);
        }
    }

    static float Read(float[] clip, double at)
    {
        at %= clip.Length;
        int i = (int)at, j = i + 1 < clip.Length ? i + 1 : 0;
        return clip[i] + (clip[j] - clip[i]) * (float)(at - i);
    }

    static float[] Banded(float[] stereo, int n)
    {
        int blocks = n / Hop;
        var bands = new float[blocks * Bands];
        var of = new int[Window / 2];
        for (int k = 0; k < of.Length; k++)
        {
            float hz = k * (float)Noise.Rate / Window;
            int b = 0;
            while (b < Bands - 1 && hz >= edges[b + 1]) b++;
            of[k] = b;
        }
        var re = new double[Window];
        var im = new double[Window];
        double scale = 0.0;
        for (int i = 0; i < Window; i++) scale += Hann(i) * Hann(i);
        scale = 1.0 / (scale * Window);
        for (int block = 0; block < blocks; block++)
        {
            for (int i = 0; i < Window; i++)
            {
                int at = 2 * (block * Hop + i);
                bool there = at + 1 < stereo.Length;
                re[i] = there ? stereo[at] * Hann(i) : 0.0;
                im[i] = there ? stereo[at + 1] * Hann(i) : 0.0;
            }
            Fourier(re, im);
            for (int k = 1; k < of.Length; k++)
            {
                int m = Window - k;
                bands[block * Bands + of[k]] += (float)((re[k] * re[k] + im[k] * im[k] + re[m] * re[m] + im[m] * im[m]) * scale);
            }
        }
        return bands;
    }

    static readonly double[] hann = Enumerable.Range(0, Window).Select(i => 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / Window)).ToArray();

    static double Hann(int i) => hann[i];

    static readonly double[] cos = Enumerable.Range(0, Window / 2).Select(i => Math.Cos(-2.0 * Math.PI * i / Window)).ToArray(), sin = Enumerable.Range(0, Window / 2).Select(i => Math.Sin(-2.0 * Math.PI * i / Window)).ToArray();

    static void Fourier(double[] re, double[] im)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i >= j) continue;
            (re[i], re[j]) = (re[j], re[i]);
            (im[i], im[j]) = (im[j], im[i]);
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            int half = len >> 1, step = n / len;
            for (int i = 0; i < n; i += len)
                for (int k = 0; k < half; k++)
                {
                    double c = cos[k * step], s = sin[k * step];
                    int a = i + k, b = a + half;
                    double x = re[b] * c - im[b] * s, y = re[b] * s + im[b] * c;
                    re[b] = re[a] - x;
                    im[b] = im[a] - y;
                    re[a] += x;
                    im[a] += y;
                }
        }
    }

    public static void Wav(string path, float[] stereo)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        using var w = new BinaryWriter(new BufferedStream(File.Create(path), 1 << 20));
        w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + 2 * stereo.Length);
        w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);
        w.Write((short)2);
        w.Write(Noise.Rate);
        w.Write(4 * Noise.Rate);
        w.Write((short)4);
        w.Write((short)16);
        w.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        w.Write(2 * stereo.Length);
        foreach (float v in stereo) w.Write((short)Math.Round(Math.Clamp(v, -1f, 1f) * 32767f));
    }
}
