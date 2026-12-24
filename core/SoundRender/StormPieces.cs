using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// The great storm heard from two places with no Unity (#1628, #1648), on the open beach and inside the hut whose thatch goes: every loop turned by the storm's own hour (StormHeard, StormShape) and by the game's gusts, its one-off sounds at their minutes. Short is three minutes of it, the hour running faster in some stretches than others (Hours) while every sound keeps its own speed; Whole is all of it at its true speed, from a minute and a half before the wall to two minutes after, written as numbers every ten seconds (storm-whole.tsv). Both places share one gain, so the hut is as much quieter as it would be.
public static class StormPieces
{
    const float SeaVolume = 0.7f, Gain = 0.62f, Knee = 0.6f, Top = 0.88f, Before = 90f, After = 120f, Tick = 0.01f, SurfPeriod = 10f, StormGusts = 0.95f;
    const int Seed = 1;
    const double From = 1000.0;

    static readonly float[] hours =
    {
        0f, -80f, 18f, 0f, 28f, 40f, 38f, 175f, 46f, 230f, 55f, 283f, 62f, 330f, 70f, 383f, 77f, 432f, 82f, 480f, 98f, 590f, 110f, 655f, 115f, 690f, 121f, 740f, 128f, 818f, 138f, 900f, 156f, 1215f, 170f, 1330f, 180f, 1360f,
    };

    static readonly string[] groups = { "low", "roar", "hill", "wind", "shriek", "rain", "surf", "thunder", "breaking", "eye", "hut" };

    static float Since(float t)
    {
        for (int i = 2; i < hours.Length; i += 2)
            if (t <= hours[i]) return Mathf.Lerp(hours[i - 1], hours[i + 1], (t - hours[i - 2]) / (hours[i] - hours[i - 2]));
        return hours[hours.Length - 1];
    }

    static float When(float since)
    {
        for (int i = 2; i < hours.Length; i += 2)
            if (since <= hours[i + 1]) return Mathf.Lerp(hours[i - 2], hours[i], (since - hours[i - 1]) / (hours[i + 1] - hours[i - 1]));
        return hours[hours.Length - 2];
    }

    sealed class Mix
    {
        public readonly float seconds;
        public readonly bool inside;
        public readonly Dictionary<string, float[]> parts = new();
        public Func<float, float> since, when;

        public Mix(float seconds, bool inside)
        {
            this.seconds = seconds;
            this.inside = inside;
            foreach (string g in groups) parts[g] = new float[(int)(seconds * Noise.Rate)];
        }

        public float[] Curve(Func<float, float> of)
        {
            var made = new float[(int)(seconds / Tick) + 3];
            for (int i = 0; i < made.Length; i++) made[i] = of(i * Tick);
            return made;
        }

        public void Loop(string group, float[] clip, Func<float, float> loud, Func<float, float> pitch, float start = 0f)
        {
            float[] l = Curve(loud), p = Curve(pitch), into = parts[group];
            double at = start * Noise.Rate % clip.Length;
            for (int i = 0; i < into.Length; i++)
            {
                float c = i / (Tick * Noise.Rate);
                int k = (int)c;
                float f = c - k;
                int j = (int)at;
                float read = clip[j] + (clip[j + 1 < clip.Length ? j + 1 : 0] - clip[j]) * (float)(at - j);
                into[i] += read * (l[k] + (l[k + 1] - l[k]) * f);
                at += p[k] + (p[k + 1] - p[k]) * f;
                if (at >= clip.Length) at -= clip.Length;
            }
        }

        public void Once(string group, float[] clip, float hour, float loud, float pitch = 1f, float later = 0f)
        {
            float t = when(hour) + later;
            var into = parts[group];
            double at = 0.0;
            for (int i = (int)(t * Noise.Rate); i < into.Length && at < clip.Length - 1; i++, at += pitch)
            {
                if (i < 0) continue;
                int j = (int)at;
                into[i] += loud * (clip[j] + (clip[j + 1] - clip[j]) * (float)(at - j));
            }
        }
    }

    static Mix Heard(float seconds, bool inside, Func<float, float> since, Func<float, float> when)
    {
        var mix = new Mix(seconds, inside) { since = since, when = when };
        var shape = StormShape.Default;
        var gusts = new WindGusts();
        var ear = SeaRecipes.GustHeardAt(Vector3.zero, WindGusts.Drift(Seed));
        float eased = 1f;
        var gust = mix.Curve(t =>
        {
            gusts.Set(Seed, From + t);
            return eased += (gusts.At(ear, StormGusts) - eased) * (1f - Mathf.Exp(-Tick / 0.15f));
        });
        float Gust(float t) => gust[Math.Min(gust.Length - 1, (int)(t / Tick))];
        var hourly = new StormHeard.Levels[gust.Length];
        for (int i = 0; i < hourly.Length; i++) hourly[i] = StormHeard.At(shape, since(i * Tick));
        StormHeard.Levels At(float t) => hourly[Math.Min(hourly.Length - 1, (int)(t / Tick + 0.5f))];
        float Air(float t) => RuiningStorm.WindSpeed * At(t).wind * Gust(t);

        mix.Loop("low", StormHeard.Low.Looped(), t => At(t).low, _ => 1f);
        mix.Loop("roar", StormHeard.Roar.Looped(), t => At(t).roar * Mathf.Lerp(1f, Gust(t), 0.5f), t => 0.85f + 0.25f * At(t).wind);
        mix.Loop("hill", Dull(StormHeard.Roar.Looped(), 260f), t => 1.5f * At(t).hill, _ => 0.72f, 11f);
        mix.Loop("wind", SeaRecipes.Wind2.Looped(), t => Mathf.Clamp01(SeaRecipes.WindLoud(Air(t))) * SeaVolume * At(t).pressed * Mathf.Clamp01(At(t).wind * 8f + 0.12f), t => SeaRecipes.WindPitch(Air(t)));
        mix.Loop("shriek", StormHeard.Shriek.Looped(), t => At(t).shriek * Mathf.Pow(Gust(t), 2f), t => 0.8f + 0.25f * Gust(t), 5f);
        mix.Loop("rain", SeaRecipes.Rain2.Looped(), t => Falling(At(t), Gust(t), SeaRecipes.RainHeavyLoud(At(t).rain)), _ => 1f);
        mix.Loop("rain", SeaRecipes.RainLight2.Looped(), t => Falling(At(t), Gust(t), SeaRecipes.RainLightLoud(At(t).rain)), _ => 1f, 3f);
        float Behind(float t) => (float)((t / SurfPeriod + 0.09 * Math.Sin(t * 0.17)) % 1.0) * SurfPeriod * 0.9f - 0.3f;
        mix.Loop("surf", WorldRecipes.Surf2.Looped(), t => At(t).surf * SurfHeard.Loud(SurfHeard.Crash(Behind(t))), _ => 0.86f);
        mix.Loop("surf", WorldRecipes.SurfRun.Looped(), t => 0.8f * At(t).surf * SurfHeard.RunLoud(Behind(t, NewSounds.On)), t => 0.9f * SurfHeard.RunPitch(Behind(t)));
        Events(mix, shape);
        if (inside) Indoors(mix, shape, Gust, At);
        return mix;
    }

    static float Falling(in StormHeard.Levels l, float gust, float loud) => loud * SeaVolume * Mathf.Lerp(l.pressed, 1f, 0.25f) * Mathf.Lerp(1f, Mathf.Clamp(SeaRecipes.GustShare(gust), 0.35f, 1.7f), l.lash);

    static float[] Dull(float[] clip, float hz)
    {
        var made = (float[])clip.Clone();
        float a = 0f, b = 0f, k = Noise.Pass(hz);
        for (int i = 0; i < made.Length; i++) made[i] = Noise.Low(ref b, Noise.Low(ref a, made[i], k), k);
        return made;
    }

    static void Events(Mix mix, StormShape shape)
    {
        var booms = Array.ConvertAll(StormHeard.Booms, r => r.Once());
        float lastAt = -9f;
        int n = 0;
        for (float t = 1f; t < mix.seconds; t += 0.25f)
        {
            float blow = shape.Blow(mix.since(t));
            if (blow < 0.35f || t - lastAt < 4.2f + 5f * Seeded.Unit(61, n, 0)) continue;
            mix.Once("surf", booms[n % booms.Length], mix.since(t), 0.5f * blow * (0.7f + 0.5f * Seeded.Unit(61, n, 1)), 0.85f + 0.25f * Seeded.Unit(61, n, 2));
            lastAt = t;
            n++;
        }
        var falls = Array.ConvertAll(StormHeard.Falls, r => r.Once());
        var tears = Array.ConvertAll(StormHeard.Tears, r => r.Once());
        var palms = Array.ConvertAll(StormHeard.Palms, r => r.Once());
        foreach (var (hour, take, loud) in new[] { (14f, 0, 0.6f), (16.5f, 1, 0.42f), (208f, 2, 0.4f), (408f, 1, 0.36f), (694f, 0, 0.55f), (706f, 2, 0.42f), (846f, 1, 0.5f) }) mix.Once("breaking", falls[take], hour, 1.9f * loud, 0.9f + 0.05f * take);
        foreach (var (hour, take, loud) in new[] { (46f, 0, 0.36f), (190f, 1, 0.42f), (838f, 2, 0.46f) }) mix.Once("breaking", tears[take], hour, 1.7f * loud);
        foreach (var (hour, take, loud) in new[] { (318f, 0, 0.5f), (398f, 1, 0.42f), (722f, 1, 0.46f), (862f, 0, 0.55f) }) mix.Once("breaking", palms[take], hour, 1.8f * loud);
        foreach (var (hour, km, loud) in new[] { (-70f, 9f, 0.55f), (-22f, 6f, 0.7f), (28f, 2.6f, 0.8f), (120f, 1.4f, 0.8f), (262f, 3f, 0.8f), (372f, 1.2f, 0.8f), (505f, 9f, 0.5f), (548f, 7f, 0.55f), (596f, 10f, 0.45f), (760f, 2f, 0.75f), (930f, 4f, 0.6f), (1090f, 8f, 0.5f) })
            foreach (var (sound, share) in ThunderSound.Heard(km * 1000f, hour)) mix.Once("thunder", km > 5f ? Dull(ThunderSound.Samples(sound), 420f) : ThunderSound.Samples(sound), hour, 0.5f * loud * share, km > 5f ? 0.8f : 1f);
        mix.Once("eye", StormHeard.Voice.Once(), 512f, mix.inside ? 0.3f : 0.24f);
        mix.Once("eye", StormHeard.Voice.Once(), 512f, mix.inside ? 0.26f : 0.2f, 0.985f, 9.5f);
        var drips = Array.ConvertAll(StormHeard.Drips, r => r.Once());
        int d = 0;
        for (float t = 0.5f; t < mix.seconds; d++)
        {
            float hour = mix.since(t), wet = StormHeard.At(shape, hour).drips, dries = hour < shape.Middle ? Mathf.Clamp01(1.25f - (hour - shape.EyeFrom) / 240f) : 1f;
            if (wet > 0.05f) mix.Once("eye", drips[(int)(Seeded.Unit(67, d, 0) * drips.Length) % drips.Length], hour, (mix.inside ? 0.2f : 0.11f) * wet * dries * Mathf.Pow(Seeded.Unit(67, d, 1), 1.7f) + 0.004f, 0.75f + 0.5f * Seeded.Unit(67, d, 2), 0f);
            t += 0.06f + (mix.inside ? 0.5f : 0.9f) * Mathf.Pow(Seeded.Unit(67, d, 3), 2f) / Mathf.Max(0.4f, dries);
        }
    }

    static void Indoors(Mix mix, StormShape shape, Func<float, float> gust, Func<float, StormHeard.Levels> At)
    {
        foreach (string g in groups)
        {
            if (g == "hut" || g == "eye") continue;
            var data = mix.parts[g];
            float a = 0f, b = 0f, k = 0f, share = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                if (i % 64 == 0)
                {
                    float hour = mix.since(i / (float)Noise.Rate);
                    k = Noise.Pass(StormHeard.IndoorsHz(hour));
                    share = StormHeard.IndoorsShare(hour);
                }
                data[i] = share * Noise.Low(ref b, Noise.Low(ref a, data[i], k), k);
            }
        }
        float Roofed(float t) => 1f - StormHeard.Bare(mix.since(t));
        mix.Loop("hut", StormHeard.Thatch.Looped(), t => At(t).thatch * Mathf.Pow(gust(t), 2f) * Mathf.Lerp(0.35f, 1f, Roofed(t)) * 0.8f, t => 0.9f + 0.15f * gust(t));
        mix.Loop("hut", Dull(SeaRecipes.Rain2.Looped(), 1100f), t => 0.55f * At(t).rain * Roofed(t), _ => 0.9f, 9f);
        mix.Once("hut", StormHeard.Tears[1].Once(), StormHeard.RoofGoes, 0.85f, 0.94f, -1.6f);
        mix.Once("hut", StormHeard.Falls[2].Once(), StormHeard.RoofGoes, 0.4f, 0.9f, 1.4f);
        var creaks = Array.ConvertAll(StormHeard.Walls, r => r.Once());
        int n = 0;
        for (float t = 2f; t < mix.seconds; n++)
        {
            float hour = mix.since(t), blow = shape.Blow(hour), strain = Mathf.Max(blow, 0.22f * shape.Open(hour));
            if (strain > 0.12f) mix.Once("hut", creaks[(int)(Seeded.Unit(71, n, 0) * 4f) % 4], hour, (0.12f + 0.42f * strain * strain) * (0.5f + 0.7f * Seeded.Unit(71, n, 1)), 0.75f + 0.35f * Seeded.Unit(71, n, 2) + 0.1f * blow);
            t += 0.7f + (blow > 0.3f ? 3.2f : 7f) * Seeded.Unit(71, n, 3);
        }
    }

    static float Soft(float x)
    {
        x *= Gain;
        float a = Mathf.Abs(x);
        return a <= Knee ? x : Mathf.Sign(x) * (Knee + (Top - Knee) * (float)Math.Tanh((a - Knee) / (Top - Knee)));
    }

    public static Track Short(bool inside)
    {
        var mix = Heard(hours[hours.Length - 2], inside, Since, When);
        var track = new Track(mix.seconds);
        foreach (var part in mix.parts.Values)
            for (int i = 0; i < track.data.Length; i++) track.data[i] += part[i];
        for (int i = 0; i < track.data.Length; i++) track.data[i] = Soft(track.data[i]) * Math.Clamp((track.data.Length - i) / (3f * Noise.Rate), 0f, 1f) * Math.Clamp(i / (1.5f * Noise.Rate), 0f, 1f);
        return track;
    }

    public static void Whole(string folder)
    {
        var shape = StormShape.Default;
        var text = new StringBuilder("minute\twind\troar\train");
        var rows = new List<StringBuilder>();
        int each = 10 * Noise.Rate;
        var both = new Mix[2];
        System.Threading.Tasks.Parallel.For(0, 2, i => both[i] = Heard(Before + shape.Over + After, i == 1, t => t - Before, since => since + Before));
        foreach (bool inside in new[] { false, true })
        {
            string place = inside ? "hut" : "beach";
            text.Append($"\t{place} dB\t{place} peak dB\t{place} over 1 kHz %\t{place} swing dB\t{place} squeezed %");
            foreach (string g in groups) text.Append($"\t{place} {g}");
            var mix = both[inside ? 1 : 0];
            int n = mix.parts["low"].Length;
            for (int w = 0; (w + 1) * each <= n; w++)
            {
                if (rows.Count <= w)
                {
                    float at = (w + 0.5f) * 10f - Before;
                    rows.Add(new StringBuilder(FormattableString.Invariant($"{at / 60f:0.00}\t{shape.Blow(at):0.00}\t{shape.Roar(at):0.00}\t{shape.Rain(at):0.00}")));
                }
                double sum = 0.0, high = 0.0, second = 0.0;
                float peak = 0f, low = 0f, under = 0f, k = Noise.Pass(1000f), loudest = 0f, quietest = 9f;
                int squeezed = 0;
                for (int i = w * each; i < (w + 1) * each; i++)
                {
                    float x = 0f;
                    foreach (string g in groups) x += mix.parts[g][i];
                    if (Mathf.Abs(x * Gain) > Knee) squeezed++;
                    x = Soft(x);
                    float h = x - Noise.Low(ref low, x, k), hh = h - Noise.Low(ref under, h, k);
                    sum += x * (double)x;
                    second += x * (double)x;
                    high += hh * (double)hh;
                    peak = Mathf.Max(peak, Mathf.Abs(x));
                    if ((i + 1) % (Noise.Rate / 2) != 0) continue;
                    float r = (float)Math.Sqrt(second / (Noise.Rate / 2));
                    loudest = Mathf.Max(loudest, r);
                    quietest = Mathf.Min(quietest, r);
                    second = 0.0;
                }
                rows[w].Append(FormattableString.Invariant($"\t{Noise.Db((float)Math.Sqrt(sum / each)):0.0}\t{Noise.Db(peak):0.0}\t{100.0 * high / Math.Max(sum, 1e-12):0}\t{Noise.Db(loudest) - Noise.Db(quietest):0.0}\t{100.0 * squeezed / each:0.0}"));
                foreach (string g in groups)
                {
                    double own = 0.0;
                    for (int i = w * each; i < (w + 1) * each; i++) own += mix.parts[g][i] * (double)mix.parts[g][i];
                    rows[w].Append(FormattableString.Invariant($"\t{Noise.Db(Gain * (float)Math.Sqrt(own / each)):0.0}"));
                }
            }
        }
        File.WriteAllText(Path.Combine(folder, "storm-whole.tsv"), text + "\n" + string.Join("\n", rows) + "\n");
    }
}
