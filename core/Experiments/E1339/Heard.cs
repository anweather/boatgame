// The sound experiments' shared measures and listening page (E1339, E1338, E1340, E1430): a clip's share of energy by band, brightness and share over 2 kHz from a plain FFT, its loudness over time, how long it takes to build, how many lumps it rolls in, how alike its strokes are, and a page that plays each sound as the game plays it now beside the new recipe, from each experiment's section.json, as small MP3s made by ffmpeg.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

public sealed record Row(string label, string file, string[] lines);

public sealed record Section(string id, string title, string[] intro, Row[] rows);

public static class Heard
{
    public const int Rate = Noise.Rate;
    public static readonly double[] Edges = { 20, 100, 300, 1000, 3000, 6000, 11025 };
    public static readonly string[] BandNames = { "under 100 Hz", "100-300", "300-1k", "1k-3k", "3k-6k", "over 6k" };
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string N(double v, int places = 0) => Math.Round(v, places).ToString(Inv);

    public static (double[] shares, double bright, double over2k) Bands(float[] x)
    {
        const int size = 4096, hop = 2048;
        var power = new double[size / 2 + 1];
        var re = new double[size];
        var im = new double[size];
        for (int start = 0; start + size <= Math.Max(x.Length, size); start += hop)
        {
            for (int i = 0; i < size; i++)
            {
                double w = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (size - 1));
                re[i] = start + i < x.Length ? x[start + i] * w : 0.0;
                im[i] = 0.0;
            }
            Fft(re, im);
            for (int k = 0; k < power.Length; k++) power[k] += re[k] * re[k] + im[k] * im[k];
        }
        double total = 1e-30, centre = 0.0, over = 0.0;
        var shares = new double[BandNames.Length];
        for (int k = 1; k < power.Length; k++)
        {
            double hz = k * (double)Rate / size;
            if (hz < Edges[0]) continue;
            total += power[k];
            centre += hz * power[k];
            if (hz >= 2000) over += power[k];
            for (int b = 0; b < shares.Length; b++)
                if (hz >= Edges[b] && hz < Edges[b + 1]) shares[b] += power[k];
        }
        for (int b = 0; b < shares.Length; b++) shares[b] = 100.0 * shares[b] / total;
        return (shares, centre / total, 100.0 * over / total);
    }

    static void Fft(double[] re, double[] im)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j)
            {
                (re[i], re[j]) = (re[j], re[i]);
                (im[i], im[j]) = (im[j], im[i]);
            }
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            double a = -2 * Math.PI / len;
            for (int i = 0; i < n; i += len)
                for (int k = 0; k < len / 2; k++)
                {
                    double c = Math.Cos(a * k), s = Math.Sin(a * k);
                    double ur = re[i + k], ui = im[i + k];
                    double vr = re[i + k + len / 2] * c - im[i + k + len / 2] * s, vi = re[i + k + len / 2] * s + im[i + k + len / 2] * c;
                    re[i + k] = ur + vr;
                    im[i + k] = ui + vi;
                    re[i + k + len / 2] = ur - vr;
                    im[i + k + len / 2] = ui - vi;
                }
        }
    }

    public static double[] Envelope(float[] x, double step)
    {
        int n = Math.Max(1, (int)(step * Rate));
        var env = new double[x.Length / n];
        for (int f = 0; f < env.Length; f++)
        {
            double sum = 0.0;
            for (int i = f * n; i < (f + 1) * n; i++) sum += x[i] * (double)x[i];
            env[f] = 10.0 * Math.Log10(sum / n + 1e-14);
        }
        return env;
    }

    public static double[] Smoothed(double[] db, int frames)
    {
        var power = db.Select(v => Math.Pow(10.0, v / 10.0)).ToArray();
        var out_ = new double[db.Length];
        for (int i = 0; i < db.Length; i++)
        {
            double sum = 0.0;
            int count = 0;
            for (int k = Math.Max(0, i - frames / 2); k <= Math.Min(db.Length - 1, i + frames / 2); k++, count++) sum += power[k];
            out_[i] = 10.0 * Math.Log10(sum / count + 1e-14);
        }
        return out_;
    }

    public static (double rise, double length, int lumps, double swing) Roll(float[] x, double from, double to)
    {
        const double step = 0.05;
        var part = x.Skip((int)(from * Rate)).Take((int)((to - from) * Rate)).ToArray();
        var env = Smoothed(Envelope(part, step), 5);
        double top = env.Max();
        int peak = Array.IndexOf(env, top);
        int first = Array.FindIndex(env, v => v >= top - 20.0);
        int last = Array.FindLastIndex(env, v => v >= top - 30.0);
        int lumps = 0;
        double low = double.MaxValue, high = double.MinValue;
        bool climbing = true;
        for (int i = first; i <= last; i++)
        {
            if (climbing)
            {
                if (env[i] > high) high = env[i];
                else if (high - env[i] >= 3.0 && high >= top - 25.0) { lumps++; climbing = false; low = env[i]; }
            }
            else
            {
                if (env[i] < low) low = env[i];
                else if (env[i] - low >= 3.0) { climbing = true; high = env[i]; }
            }
        }
        if (climbing && high >= top - 25.0 && high > low) lumps++;
        var alive = env.Skip(first).Take(last - first + 1).OrderBy(v => v).ToArray();
        double swing = alive.Length > 4 ? alive[(int)(0.9 * (alive.Length - 1))] - alive[(int)(0.1 * (alive.Length - 1))] : 0.0;
        return ((peak - first) * step, (last - first) * step, lumps, swing);
    }

    public static double Swing(float[] x)
    {
        var env = Envelope(x, 0.1);
        double top = env.Max();
        var alive = env.Where(v => v > top - 60.0).OrderBy(v => v).ToArray();
        return alive.Length > 4 ? Percentile(alive, 0.9) - Percentile(alive, 0.1) : 0.0;
    }

    static double Percentile(double[] sorted, double q)
    {
        double at = q * (sorted.Length - 1);
        int i = (int)at;
        return i + 1 < sorted.Length ? sorted[i] + (sorted[i + 1] - sorted[i]) * (at - i) : sorted[i];
    }

    public static double[,] Picture(float[] x, int from, int count)
    {
        const int size = 512, bands = 20;
        int frames = Math.Max(1, (count - size) / (size / 2));
        var pic = new double[bands, frames];
        var re = new double[size];
        var im = new double[size];
        for (int f = 0; f < frames; f++)
        {
            for (int i = 0; i < size; i++)
            {
                int at = from + f * size / 2 + i;
                re[i] = at < x.Length ? x[at] * (0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (size - 1))) : 0.0;
                im[i] = 0.0;
            }
            Fft(re, im);
            for (int b = 0; b < bands; b++)
            {
                double lo = 100.0 * Math.Pow(80.0, b / (double)bands), hi = 100.0 * Math.Pow(80.0, (b + 1) / (double)bands), sum = 1e-14;
                for (int k = (int)(lo * size / Rate); k <= (int)(hi * size / Rate) && k < size / 2; k++) sum += re[k] * re[k] + im[k] * im[k];
                pic[b, f] = 10.0 * Math.Log10(sum);
            }
        }
        return pic;
    }

    public static double Alike(double[,] a, double[,] b)
    {
        int bands = a.GetLength(0), frames = Math.Min(a.GetLength(1), b.GetLength(1));
        double ma = 0, mb = 0;
        for (int i = 0; i < bands; i++)
            for (int f = 0; f < frames; f++) { ma += a[i, f]; mb += b[i, f]; }
        ma /= bands * frames;
        mb /= bands * frames;
        double ab = 0, aa = 0, bb = 0;
        for (int i = 0; i < bands; i++)
            for (int f = 0; f < frames; f++)
            {
                double u = a[i, f] - ma, v = b[i, f] - mb;
                ab += u * v;
                aa += u * u;
                bb += v * v;
            }
        return ab / Math.Sqrt(aa * bb + 1e-30);
    }

    public static double MeanAlike(float[] x, IList<int> starts, int length)
    {
        var pics = starts.Select(s => Picture(x, s, length)).ToList();
        double sum = 0;
        int count = 0;
        for (int i = 0; i + 1 < pics.Count; i++) { sum += Alike(pics[i], pics[i + 1]); count++; }
        return count > 0 ? sum / count : 0.0;
    }

    public static float Rms(float[] x) => Noise.Rms(x);

    public static float[] Scaled(float[] x, float gain)
    {
        for (int i = 0; i < x.Length; i++) x[i] *= gain;
        return x;
    }

    public static string Bands(double[] shares) => string.Join(", ", BandNames.Select((n, b) => $"{n} {N(shares[b])}%"));

    public static void WriteSection(string folder, Section section)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "section.json"), JsonSerializer.Serialize(section, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static void WritePage(string rendered, string page, string[] order)
    {
        var audio = Path.Combine(page, "audio");
        Directory.CreateDirectory(audio);
        var sections = order.Select(id => Path.Combine(rendered, id, "section.json")).Where(File.Exists)
            .Select(f => JsonSerializer.Deserialize<Section>(File.ReadAllText(f))).ToList();
        var html = new StringBuilder();
        html.Append("<!DOCTYPE html>\n<html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">\n<title>Thunder, footsteps, oars and rain: as now and as new</title>\n<meta name=\"claude:search\" content=\"A listening page for a sailing game's sounds made from numbers: thunder at three distances, footsteps on a deck and on sand, rowing, and heavy rain on a deck, on water and under a roof. Each plays as the game has it now, as an earlier round, and as a new recipe, with its measured numbers beside it. An A/B sound comparison.\">\n<style>:root{color-scheme:light dark}:root[data-theme=light]{color-scheme:light}:root[data-theme=dark]{color-scheme:dark}body{font:16px/1.5 system-ui,sans-serif;max-width:56rem;margin:2rem auto;padding:0 1rem;color:light-dark(#1d2228,#e8e6e1);background:light-dark(#fbfaf7,#15191d)}h1{font-size:1.5rem}h2{margin-top:2.5rem;border-top:1px solid #ccc;padding-top:1rem}.row{display:grid;grid-template-columns:12rem 1fr;gap:.5rem 1rem;align-items:start;margin:.8rem 0;padding:.6rem;border-radius:6px;background:light-dark(#fff,#1f252b);box-shadow:0 0 0 1px light-dark(#e3e0d8,#33393f)}.row b{display:block}audio{width:100%}ul{margin:.3rem 0 0;padding-left:1.1rem;font-size:.92rem;color:light-dark(#3c444d,#b9bdc2)}@media(max-width:600px){.row{grid-template-columns:1fr}}</style></head><body>\n");
        html.Append("<h1>Thunder, footsteps, oars and rain: as the game plays them now, and as new</h1>\n<p>Made from numbers with no Unity by the experiments #1339, #1338, #1340 and #1430. <b>Now</b> is what the game plays by default; <b>-sound-2</b> is the earlier round already in the game behind that switch (off); <b>New</b> is this round's recipe, in the experiment's own folder, not in the game. Nobody has listened to these: an agent made them and it cannot hear. Every file is a small mono MP3.</p>\n");
        foreach (var s in sections)
        {
            html.Append($"<h2 id=\"{s.id}\">{Esc(s.title)}</h2>\n");
            foreach (var line in s.intro) html.Append($"<p>{Esc(line)}</p>\n");
            foreach (var r in s.rows)
            {
                string mp3 = $"{s.id}-{Path.GetFileNameWithoutExtension(r.file)}.mp3";
                Encode(Path.Combine(rendered, s.id, r.file), Path.Combine(audio, mp3));
                html.Append($"<div class=\"row\"><div><b>{Esc(r.label)}</b></div><div><audio controls preload=\"none\" src=\"audio/{mp3}\"></audio><ul>");
                foreach (var line in r.lines) html.Append($"<li>{Esc(line)}</li>");
                html.Append("</ul></div></div>\n");
            }
        }
        html.Append("</body></html>\n");
        File.WriteAllText(Path.Combine(page, "listen.html"), html.ToString());
    }

    static string Esc(string s) => s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    static void Encode(string wav, string mp3)
    {
        var run = Process.Start(new ProcessStartInfo("ffmpeg", $"-loglevel error -y -i \"{wav}\" -ac 1 -ar 22050 -codec:a libmp3lame -b:a 32k -map_metadata -1 \"{mp3}\"") { UseShellExecute = false });
        run.WaitForExit();
        if (run.ExitCode != 0) throw new InvalidOperationException($"ffmpeg could not make {mp3}");
    }
}
