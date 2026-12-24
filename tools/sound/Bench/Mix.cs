using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// A place's sound written to a file faster than it lasts (brief 221): the same voices the page plays, moved every 512 samples and eased as SeaSound eases them, both ears, at the game's own sound level.
public static class Mix
{
    public const int Block = 512;
    public const float Master = 0.7f, Settles = 0.15f;

    sealed class Playing
    {
        public float[] clip;
        public double at;
        public float left, right, pitch, cutoff, first, second;
        public bool loops;
        public float wantLeft, wantRight, wantPitch;
    }

    public static float[] Of(Place place, string version, double seconds, double from, string only, Action<string, float> level)
    {
        Clips.Turn(version);
        var hearing = new Hearing(place);
        int n = (int)(seconds * Noise.Rate);
        var mix = new float[2 * n];
        var loops = new Dictionary<string, Playing>();
        var shots = new List<Playing>();
        var energy = new Dictionary<string, double>();
        var groups = new Dictionary<Playing, string>();
        float k = 1f - Mathf.Exp(-Block / (Settles * Noise.Rate));
        for (int start = 0; start < n; start += Block)
        {
            int count = Math.Min(Block, n - start);
            double clock = from + start / (double)Noise.Rate;
            var s = new Standing { version = version, clock = clock, hour = place.hour, wind = place.wind, waves = place.waves, rain = place.rain, turn = place.turn };
            foreach (var p in loops.Values) p.wantLeft = p.wantRight = 0f;
            foreach (var h in hearing.Now(s))
            {
                if (only != null && h.group != only) continue;
                if (!loops.TryGetValue(h.key, out var p))
                {
                    var clip = Clips.Known(version, h.clip) ?? Clips.Known("town", h.clip);
                    loops[h.key] = p = new Playing { clip = clip, loops = true, at = (h.from + clock / (clip.Length / (double)Noise.Rate)) % 1.0 * clip.Length, left = start == 0 ? h.left : 0f, right = start == 0 ? h.right : 0f, pitch = h.pitch };
                    groups[p] = h.group;
                }
                (p.wantLeft, p.wantRight, p.wantPitch, p.cutoff) = (h.left, h.right, h.pitch, h.cutoff);
            }
            foreach (var h in hearing.Struck(s, clock + count / (double)Noise.Rate))
            {
                if (only != null && h.group != only) continue;
                var p = new Playing { clip = Clips.Known(version, h.clip) ?? Clips.Known("town", h.clip), left = h.left, right = h.right, wantLeft = h.left, wantRight = h.right, pitch = h.pitch, wantPitch = h.pitch, cutoff = h.cutoff, at = -(h.start - clock) * Noise.Rate * h.pitch };
                shots.Add(p);
                groups[p] = h.group;
            }
            foreach (var p in loops.Values) Run(p, mix, start, count, k, energy, groups[p]);
            foreach (var p in shots) Run(p, mix, start, count, 1f, energy, groups[p]);
            shots.RemoveAll(p => p.at >= p.clip.Length - 1);
        }
        for (int i = 0; i < mix.Length; i++) mix[i] *= Master;
        foreach (var (group, sum) in energy) level?.Invoke(group, 10f * (float)Math.Log10(sum / (2.0 * n) * Master * Master + 1e-12));
        return mix;
    }

    static void Run(Playing p, float[] mix, int start, int count, float k, Dictionary<string, double> energy, string group)
    {
        float l0 = p.left, r0 = p.right;
        p.left += (p.wantLeft - p.left) * k;
        p.right += (p.wantRight - p.right) * k;
        p.pitch += (p.wantPitch - p.pitch) * k;
        float pole = p.cutoff > 0f ? Muffle.Pole(p.cutoff, Noise.Rate) : 1f;
        double sum = 0.0;
        for (int i = 0; i < count; i++)
        {
            if (!p.loops && p.at >= p.clip.Length - 1) break;
            float x = 0f;
            if (p.at >= 0.0)
            {
                int a = (int)p.at, b = a + 1 < p.clip.Length ? a + 1 : 0;
                x = p.clip[a] + (p.clip[b] - p.clip[a]) * (float)(p.at - a);
            }
            p.first += (x - p.first) * pole;
            p.second += (p.first - p.second) * pole;
            float f = (i + 1f) / count, left = p.second * (l0 + (p.left - l0) * f), right = p.second * (r0 + (p.right - r0) * f);
            mix[2 * (start + i)] += left;
            mix[2 * (start + i) + 1] += right;
            sum += left * left + right * right;
            p.at += p.pitch;
            if (p.loops && p.at >= p.clip.Length) p.at -= p.clip.Length;
        }
        energy[group] = energy.GetValueOrDefault(group) + sum;
    }
}
