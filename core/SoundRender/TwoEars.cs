using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// What reaches a pair of ears with no Unity (-ears): loops turned from moment to moment and one-shots, each panned at equal power by the side it comes from and falling off with distance as Unity's voices do (Voices.Fall), written as a 16-bit stereo WAV.
public sealed class TwoEars
{
    public const float Turns = 60f, OneSide = 0.9f;

    public readonly float[] left, right;

    public TwoEars(float seconds)
    {
        left = new float[(int)(seconds * Noise.Rate)];
        right = new float[left.Length];
    }

    public sealed class Voice
    {
        public float[] clip;
        public double at;
        public readonly List<(float l, float r, float pitch)> turns = new();
    }

    public static float Fall(float near, float far, float metres)
    {
        if (far <= 0f) return 1f;
        if (metres >= far) return 0f;
        float edge = Mathf.InverseLerp(far * 0.6f, far, metres);
        return (metres <= near ? 1f : near / metres) * (1f - edge * edge * (3f - 2f * edge));
    }

    public static (float l, float r) Panned(Vector3 ear, Quaternion facing, Vector3 at)
    {
        var to = Quaternion.Inverse(facing) * (at - ear);
        float side = to.magnitude > 0.05f ? to.x / to.magnitude * Mathf.Clamp01(to.magnitude / 0.8f) : 0f;
        return Sided(side * OneSide);
    }

    public static (float l, float r) Sided(float side)
    {
        float a = (side + 1f) * Mathf.PI * 0.25f;
        return (Mathf.Cos(a), Mathf.Sin(a));
    }

    public void Lay(Voice v)
    {
        double at = v.at;
        for (int i = 0; i < left.Length; i++)
        {
            float t = i / (float)Noise.Rate * Turns;
            int k = Math.Min((int)t, v.turns.Count - 1), j = Math.Min(k + 1, v.turns.Count - 1);
            float f = Math.Min(t - k, 1f);
            var (al, ar, ap) = v.turns[k];
            var (bl, br, bp) = v.turns[j];
            float l = al + (bl - al) * f, r = ar + (br - ar) * f;
            if (l + r > 1e-5f)
            {
                int n = (int)at;
                float g = (float)(at - n), x = v.clip[n] + (v.clip[n + 1 < v.clip.Length ? n + 1 : 0] - v.clip[n]) * g;
                left[i] += x * l;
                right[i] += x * r;
            }
            at += ap + (bp - ap) * f;
            while (at >= v.clip.Length) at -= v.clip.Length;
        }
    }

    public void Once(float[] clip, int from, int length, double when, float pitch, float l, float r)
    {
        double at = 0;
        length = Math.Min(length, clip.Length - from);
        for (int i = Math.Max(0, (int)(when * Noise.Rate)); i < left.Length && at < length - 1; i++, at += pitch)
        {
            int n = (int)at;
            float x = clip[from + n] + (clip[from + n + 1] - clip[from + n]) * (float)(at - n);
            left[i] += x * l;
            right[i] += x * r;
        }
    }

    public float Db(float from = 0f, float to = 1e9f)
    {
        double sum = 0;
        int a = (int)(from * Noise.Rate), b = (int)Math.Min(to * (double)Noise.Rate, left.Length);
        for (int i = a; i < b; i++) sum += 0.5 * (left[i] * left[i] + right[i] * right[i]);
        return (float)(10 * Math.Log10(sum / Math.Max(1, b - a) + 1e-12));
    }

    public void Write(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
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
            w.Write((short)Math.Round(PartsMixer.Soft(left[i]) * 32767f));
            w.Write((short)Math.Round(PartsMixer.Soft(right[i]) * 32767f));
        }
    }
}
