using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

// The clips the bench plays (brief 221): each made by the game's own recipe or mixer the first time it is asked for, by the version of the sounds that is on (off, the second recipes, the recorded ones, everything under -ears), and the town's from their files, cut as the game cuts them.
public static class Clips
{
    public static readonly string[] Versions = { "now", "second", "recorded", "ears" };

    static readonly ConcurrentDictionary<string, Lazy<float[]>> made = new();
    public static string Root;

    public static void Turn(string version)
    {
        NewSounds.Ears = version == "ears";
        NewSounds.On = version != "now";
        NewSounds.Recorded = version is "recorded" or "ears";
    }

    public static float[] Of(string version, string name, Func<float[]> make) => made.GetOrAdd(version + "/" + name, _ => new Lazy<float[]>(make)).Value;

    public static float[] Known(string version, string name) => made.TryGetValue(version + "/" + name, out var clip) ? clip.Value : null;

    public static float[] Played(string version, PartsPlan plan, SoundRecipe otherwise) =>
        Of(version, otherwise.name, () => NewSounds.Recorded ? PartsMixer.Loop(plan, File(Path.Combine(Root, "unity/Assets/Resources", RecordedParts.Folder, plan.name + ".ogg")), Noise.Rate) : otherwise.Looped());

    public static float[] File(string path)
    {
        var start = new ProcessStartInfo("ffmpeg") { RedirectStandardOutput = true };
        foreach (string a in new[] { "-v", "error", "-i", path, "-f", "f32le", "-ac", "1", "-ar", Noise.Rate.ToString(), "-" }) start.ArgumentList.Add(a);
        using var p = Process.Start(start);
        using var held = new MemoryStream();
        p.StandardOutput.BaseStream.CopyTo(held);
        p.WaitForExit();
        if (p.ExitCode != 0) throw new InvalidDataException($"ffmpeg could not read {path}");
        var bytes = held.ToArray();
        var data = new float[bytes.Length / 4];
        Buffer.BlockCopy(bytes, 0, data, 0, data.Length * 4);
        return data;
    }

    public static byte[] Wav(float[] data, int channels = 1)
    {
        using var held = new MemoryStream();
        using var w = new BinaryWriter(held);
        w.Write("RIFF"u8);
        w.Write(36 + data.Length * 2);
        w.Write("WAVEfmt "u8);
        w.Write(16);
        w.Write((short)1);
        w.Write((short)channels);
        w.Write(Noise.Rate);
        w.Write(Noise.Rate * 2 * channels);
        w.Write((short)(2 * channels));
        w.Write((short)16);
        w.Write("data"u8);
        w.Write(data.Length * 2);
        foreach (float v in data) w.Write((short)Math.Round(Math.Clamp(v, -1f, 1f) * 32767f));
        w.Flush();
        return held.ToArray();
    }
}
