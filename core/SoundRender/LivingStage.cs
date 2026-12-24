using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// A place heard with both ears, mixed with no Unity (-ears; LivingScenes): the game's own loops and strokes by their rules, each panned by where it stands from the way the head faces, as Unity's plain pan does (equal power, 30 degrees of spread), falling off with distance by the voices' own curve; every sound in its group, so what stands over the rest can be read.
public sealed class LivingStage
{
    public readonly float[] left, right;
    public readonly Dictionary<string, double> power = new();
    public readonly List<(double at, string what, float loud, Vector3 from)> told = new();
    public int most;
    readonly int[] sounding;
    public Vector3 ear;
    public Vector2 faces = Vector2.up;

    public LivingStage(float seconds)
    {
        left = new float[(int)(seconds * Noise.Rate)];
        right = new float[left.Length];
        sounding = new int[(int)seconds + 2];
    }

    public (float l, float r) Pan(Vector3 at)
    {
        var to = new Vector2(at.x - ear.x, at.z - ear.z);
        float far = to.magnitude, side = far < 0.05f ? 0f : (to.x * faces.y - to.y * faces.x) / far;
        side *= 0.88f * Mathf.Clamp01(far / 0.8f);
        float a = (side + 1f) * Mathf.PI * 0.25f;
        return (Mathf.Cos(a), Mathf.Sin(a));
    }

    void Heard(string group, double sum) => power[group] = power.GetValueOrDefault(group) + sum;

    public void Once(string group, float[] clip, Vector3 at, double when, float loud, float pitch, string what = null)
    {
        if (clip.Length < 2 || loud < 1e-4f) return;
        var (l, r) = Pan(at);
        double source = 0.0, sum = 0.0;
        int first = (int)(when * Noise.Rate), i = first;
        for (; i < left.Length && source < clip.Length - 1; i++, source += pitch)
        {
            if (i < 0) continue;
            int k = (int)source;
            float v = loud * (clip[k] + (clip[k + 1] - clip[k]) * (float)(source - k));
            left[i] += v * l;
            right[i] += v * r;
            sum += v * v;
        }
        for (int s = Math.Max(0, first / Noise.Rate); s <= i / Noise.Rate && s < sounding.Length; s++) most = Math.Max(most, ++sounding[s]);
        Heard(group, sum);
        if (what != null) told.Add((when, what, loud, at));
    }

    public void Loop(string group, float[] clip, Func<double, (float loud, Vector3 at)> now, float pitch = 1f, float start = 0f, bool round = false)
    {
        double source = start * clip.Length, sum = 0.0;
        float l = 0f, r = 0f;
        const int block = 512;
        for (int b = 0; b < left.Length; b += block)
        {
            var (loud, at) = now((b + block) / (double)Noise.Rate);
            var (pl, pr) = round ? (0.7071f, 0.7071f) : Pan(at);
            float tl = loud * pl, tr = loud * pr;
            if (b == 0) (l, r) = (tl, tr);
            for (int i = b; i < Math.Min(b + block, left.Length); i++)
            {
                l += (tl - l) * 0.002f;
                r += (tr - r) * 0.002f;
                int k = (int)source;
                float v = clip[k] + (clip[(k + 1) % clip.Length] - clip[k]) * (float)(source - k);
                left[i] += v * l;
                right[i] += v * r;
                sum += v * v * (l * l + r * r);
                source += pitch;
                if (source >= clip.Length) source -= clip.Length;
            }
        }
        Heard(group, sum);
    }

    public string Table()
    {
        var all = power.OrderByDescending(p => p.Value).Select(p => $"{p.Key} {10.0 * Math.Log10(p.Value / left.Length + 1e-12):0.0}");
        return string.Join(", ", all) + $" dB; at most {most} strokes in one second";
    }

    public void Write(string path)
    {
        float peak = 1e-6f;
        for (int i = 0; i < left.Length; i++) peak = Mathf.Max(peak, Mathf.Max(Mathf.Abs(left[i]), Mathf.Abs(right[i])));
        float gain = Mathf.Min(1f, 0.95f / peak);
        using var w = new BinaryWriter(File.Create(path));
        int bytes = left.Length * 4;
        w.Write(Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + bytes);
        w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);
        w.Write((short)2);
        w.Write(Noise.Rate);
        w.Write(Noise.Rate * 4);
        w.Write((short)4);
        w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data"));
        w.Write(bytes);
        for (int i = 0; i < left.Length; i++)
        {
            w.Write((short)Math.Round(left[i] * gain * 32767f));
            w.Write((short)Math.Round(right[i] * gain * 32767f));
        }
    }
}
