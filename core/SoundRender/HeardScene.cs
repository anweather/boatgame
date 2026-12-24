using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// A place heard from one spot as the game would play it, in two ears (what one hears): each sound at its level, its fall, its lateness over the way it comes, and from its side; under them what is always there (HearingPlace). It keeps a line in words for each sound, and how far that stands out of the rest there, so whoever cannot listen can read what is heard. Ahead is north.
public sealed class HeardScene
{
    public const float Louder = 1.3f;

    readonly float[] left, right, under;
    readonly float seconds;
    readonly Dictionary<string, int> asked = new();
    readonly List<(double at, string words)> lines = new();

    public HeardScene(float seconds)
    {
        this.seconds = seconds;
        left = new float[(int)(seconds * Noise.Rate)];
        right = new float[left.Length];
        under = new float[left.Length];
    }

    public HeardScene Under(HearingPlace place, Func<double, float> blows = null, Func<double, float> share = null, Func<double, float> pours = null)
    {
        var bed = place.Bed(seconds, blows, pours);
        for (int i = 0; i < left.Length; i++)
        {
            float v = bed.data[i] * (share != null ? share(Track.Seconds(i)) : 1f);
            left[i] += v;
            right[i] += v;
            under[i] += v;
        }
        return this;
    }

    static string Way(Vector3 at)
    {
        if (at.magnitude < 0.7f) return "in the hands";
        var names = new[] { "ahead", "ahead and to the right", "to the right", "behind and to the right", "behind", "behind and to the left", "to the left", "ahead and to the left" };
        int k = Mathf.RoundToInt(Mathf.Atan2(at.x, at.z) / (Mathf.PI * 0.25f));
        return names[(k % 8 + 8) % 8];
    }

    static string Far(float metres) => metres < 0.7f ? "" : metres < 5f ? ", a step or two off" : metres < 20f ? ", some paces off" : metres < 60f ? ", a stone's throw off" : metres < 160f ? ", well off" : ", far off";

    public void Laid(double when, float[] clip, Vector3 at, float gain, float pitch, string words)
    {
        float side = at.magnitude > 0.7f ? Mathf.Clamp(at.x / at.magnitude, -1f, 1f) * 0.85f : 0f, a = (side + 1f) * Mathf.PI * 0.25f;
        var once = new Track(clip.Length / pitch / Noise.Rate + 0.05f).Once(clip, 0.0, 1f, pitch).data;
        int from = (int)(when * Noise.Rate);
        for (int i = 0; i < once.Length; i++)
        {
            if (from + i < 0 || from + i >= left.Length) continue;
            left[from + i] += once[i] * gain * Mathf.Cos(a) * 1.4142f;
            right[from + i] += once[i] * gain * Mathf.Sin(a) * 1.4142f;
        }
        if (words == null) return;
        var rest = new float[2 * Noise.Rate];
        for (int i = 0; i < rest.Length; i++) rest[i] = under[Mathf.Clamp(from - Noise.Rate / 2 + i, 0, under.Length - 1)];
        lines.Add((when, $"{words}, {Way(at)}{Far(at.magnitude)}; {Stands(HeardLevels.Over(HeardLevels.Loudest(once), gain, HeardLevels.Usual(rest)).over)}"));
    }

    public void Always(double when, string words) => lines.Add((when, words));

    static string Stands(float over) => over < 0f ? "not to be told from the rest" : over < 5f ? "at the edge of hearing" : over < 14f ? "plain" : "strong";

    public void Here(double when, in HeardThing h, string words)
    {
        int count = asked.TryGetValue(h.name, out int n) ? n : 0;
        asked[h.name] = count + 1;
        float metres = h.at.magnitude, gain = HeardHere.Heard(h.name, metres) * h.loud * AskedRecipes.LoudOf(h.name, count);
        if (gain <= 0f) return;
        Laid(when + h.late + HeardHere.Late(h.name, metres), HereRecipes.TakesOf(h.name)[AskedRecipes.TakeOf(h.name, count)].Once(), h.at, gain, h.pitch * AskedRecipes.PitchOf(h.name, count), words);
    }

    public void Asked(double when, string name, Vector3 at, float loud, float pitch, float near, float far, string words)
    {
        var recipe = AskedRecipes.Played.First(p => p.recipe.name == name).recipe;
        Laid(when, recipe.Once(), at, loud * WhaleHeard.Fall(at.magnitude, near, far), pitch, words);
    }

    public string Told(string title) => title + "\n" + string.Join("\n", lines.Where(l => l.at < seconds).OrderBy(l => l.at).Select(l => string.Format(CultureInfo.InvariantCulture, "  {0,4:0.0} s  {1}", l.at, l.words)));

    public float Loudest => left.Concat(right).Max(Mathf.Abs);

    public void Write(string mp3, float louder = Louder, bool fades = true)
    {
        string wav = Path.Combine(Path.GetTempPath(), "heard-" + Guid.NewGuid().ToString("N") + ".wav");
        using (var w = new BinaryWriter(File.Create(wav)))
        {
            int bytes = left.Length * 4;
            w.Write("RIFF".Letters());
            w.Write(36 + bytes);
            w.Write("WAVEfmt ".Letters());
            w.Write(16);
            w.Write((short)1);
            w.Write((short)2);
            w.Write(Noise.Rate);
            w.Write(Noise.Rate * 4);
            w.Write((short)4);
            w.Write((short)16);
            w.Write("data".Letters());
            w.Write(bytes);
            for (int i = 0; i < left.Length; i++)
            {
                float edge = fades ? Mathf.Clamp01(Mathf.Min(i, left.Length - 1 - i) / (0.5f * Noise.Rate)) : 1f;
                foreach (float v in new[] { left[i], right[i] }) w.Write((short)Math.Round(0.97 * Math.Tanh(v * louder * edge / 0.97) * 32767.0));
            }
        }
        var info = new ProcessStartInfo("ffmpeg") { RedirectStandardError = true };
        foreach (string a in new[] { "-v", "error", "-y", "-i", wav, "-codec:a", "libmp3lame", "-b:a", "96k", mp3 }) info.ArgumentList.Add(a);
        using var run = Process.Start(info);
        string said = run.StandardError.ReadToEnd();
        run.WaitForExit();
        File.Delete(wav);
        if (run.ExitCode != 0) throw new InvalidOperationException(said);
    }
}

static class Ascii
{
    public static byte[] Letters(this string s) => System.Text.Encoding.ASCII.GetBytes(s);
}
