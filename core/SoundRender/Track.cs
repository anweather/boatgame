using System;
using System.IO;
using System.Text;

// A stretch of sound being mixed with no Unity (T179): a loop played at a pitch and a loudness that may change over time, a one-shot laid at a moment, read through by the playback rate as Unity's voices do (a stand-in for Unity's mixer: linear steps between samples), and written as a 16-bit WAV.
public sealed class Track
{
    public readonly float[] data;

    public Track(float seconds) => data = new float[(int)(seconds * Noise.Rate)];

    public static double Seconds(int i) => i / (double)Noise.Rate;

    public Track Loop(float[] clip, Func<double, float> loud, Func<double, float> pitch, double start = 0.0)
    {
        double at = start * Noise.Rate % clip.Length;
        for (int i = 0; i < data.Length; i++)
        {
            double t = Seconds(i);
            data[i] += loud(t) * Read(clip, at, true);
            at += pitch(t);
            if (at >= clip.Length) at -= clip.Length;
        }
        return this;
    }

    public Track Loop(float[] clip, float loud, float pitch) => Loop(clip, _ => loud, _ => pitch);

    public Track Once(float[] clip, double when, float loud, float pitch = 1f)
    {
        double at = 0.0;
        for (int i = (int)(when * Noise.Rate); i < data.Length && at < clip.Length - 1; i++)
        {
            if (i >= 0) data[i] += loud * Read(clip, at, false);
            at += pitch;
        }
        return this;
    }

    public static Func<double, float> Eased(Func<double, float> want, double settles, double seconds)
    {
        var eased = new float[(int)(seconds * Noise.Rate) + 1];
        float now = want(0.0);
        float k = 1f - (float)Math.Exp(-1.0 / (settles * Noise.Rate));
        for (int i = 0; i < eased.Length; i++)
        {
            now += (want(Seconds(i)) - now) * k;
            eased[i] = now;
        }
        return t => eased[Math.Clamp((int)(t * Noise.Rate), 0, eased.Length - 1)];
    }

    public Track Dulled(float amount)
    {
        var dulling = new Dulling();
        dulling.Run(data, 0, 1, 1, amount, Noise.Rate);
        dulling.Run(data, 1, 1, data.Length - 1, amount, Noise.Rate);
        return this;
    }

    static float Read(float[] clip, double at, bool wrap)
    {
        int i = (int)at;
        float f = (float)(at - i);
        int j = i + 1;
        if (j >= clip.Length) j = wrap ? 0 : clip.Length - 1;
        return clip[i] + (clip[j] - clip[i]) * f;
    }

    public static float[] ReadWav(string path)
    {
        var bytes = File.ReadAllBytes(path);
        int at = 12;
        while (at + 8 <= bytes.Length)
        {
            string id = Encoding.ASCII.GetString(bytes, at, 4);
            int size = BitConverter.ToInt32(bytes, at + 4);
            if (id == "fmt " && (BitConverter.ToInt16(bytes, at + 8) != 1 || BitConverter.ToInt16(bytes, at + 10) != 1 || BitConverter.ToInt32(bytes, at + 12) != Noise.Rate || BitConverter.ToInt16(bytes, at + 22) != 16))
                throw new InvalidDataException($"{path}: not a mono 16-bit WAV at {Noise.Rate} Hz");
            if (id == "data")
            {
                var data = new float[Math.Min(size, bytes.Length - at - 8) / 2];
                for (int i = 0; i < data.Length; i++) data[i] = BitConverter.ToInt16(bytes, at + 8 + 2 * i) / 32768f;
                return data;
            }
            at += 8 + size + (size & 1);
        }
        throw new InvalidDataException($"{path}: no samples");
    }

    public void Write(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using var w = new BinaryWriter(File.Create(path));
        int bytes = data.Length * 2;
        w.Write(Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + bytes);
        w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);
        w.Write((short)1);
        w.Write(Noise.Rate);
        w.Write(Noise.Rate * 2);
        w.Write((short)2);
        w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data"));
        w.Write(bytes);
        foreach (float v in data) w.Write((short)Math.Round(Math.Clamp(v, -1f, 1f) * 32767f));
    }
}
