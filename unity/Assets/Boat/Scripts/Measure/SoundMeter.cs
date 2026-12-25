using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The ears' meter (B05), on the listener: how loud what reaches the ears is. Heard: the mix as it leaves for the speakers, RMS and peak over the last second of real time, and a recording of it to a wav file. Worked out: while Measuring, the same voices mixed again here on the game clock (each loop and one-shot from its own samples, by its volume and its fall-off with distance, at the settings' own sound level, each voice dulled under water as the ears are, UnderEar), so a scripted run running faster than real time gives the same numbers every time; its level and peak over each second of game time, each voice's own, and for a stretch of play the line the scripted run prints.
public class SoundMeter : MonoBehaviour
{
    public static SoundMeter Instance { get; private set; }

    public static bool Measuring
    {
        get => Voices.Tracking;
        set
        {
            Voices.Tracking = value;
            if (!value) Voices.Shots.Clear();
        }
    }

    public float HeardDb { get; private set; } = -120f;
    public float HeardPeakDb { get; private set; } = -120f;
    public float LevelDb { get; private set; } = -120f;
    public float PeakDb { get; private set; } = -120f;
    public Dictionary<string, float> GroupsDb { get; } = new();
    public bool Recording => recording != null;

    readonly object gate = new();
    double heardSum;
    float heardPeak, heardFor;
    long heardCount;
    float[] recording;
    int recorded, recordChannels;
    string recordTo;

    readonly Dictionary<string, double> groupSum = new();
    double sum, carry;
    float peak, windowFor;
    int count;
    float[] mix = new float[2048];
    readonly SoftCeiling ceiling = new(Noise.Rate, 1);
    readonly Dictionary<string, float[]> groupMix = new();
    readonly Dictionary<string, Dulling> groupDull = new();
    readonly List<string> groupNames = new();

    readonly List<float> seconds = new();
    readonly List<string> overGroups = new();
    float stretchPeak = -120f;
    double stretchSum;
    long stretchCount;
    int overRun, overLongest;
    readonly Dictionary<string, double> stretchGroups = new();

    void Awake() => Instance = this;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnTheEars()
    {
        SeaSound.EarFound -= PutOn;
        SeaSound.EarFound += PutOn;
    }

    static void PutOn(AudioListener listener)
    {
        if (listener.GetComponent<SoundMeter>() == null) listener.gameObject.AddComponent<SoundMeter>();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Record(string path, float secondsLong)
    {
        lock (gate)
        {
            recordChannels = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            recording = new float[(int)(AudioSettings.outputSampleRate * secondsLong) * recordChannels];
            recorded = 0;
            recordTo = path;
        }
    }

    public void BeginStretch()
    {
        seconds.Clear();
        overGroups.Clear();
        stretchGroups.Clear();
        stretchPeak = -120f;
        stretchSum = 0.0;
        stretchCount = 0;
        overRun = overLongest = 0;
    }

    public string Stretch()
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        if (seconds.Count == 0) return "sound not measured";
        float mean = Noise.Db(Mathf.Sqrt((float)(stretchSum / System.Math.Max(stretchCount, 1L))));
        var top = stretchGroups.OrderByDescending(g => g.Value).FirstOrDefault();
        double rest = stretchGroups.Where(g => g.Key != top.Key).Sum(g => g.Value);
        float by = top.Key != null ? 10f * Mathf.Log10((float)(top.Value / System.Math.Max(rest, 1e-12))) : 0f;
        string said = string.Format(inv, "sound {0:0} dB ({1:0} to {2:0} a second), peak {3:0} dB, the loudest {4} {5:0} dB over the rest",
            mean, seconds.Min(), seconds.Max(), stretchPeak, top.Key != null ? top.Key.ToLowerInvariant() : "none", by);
        said += overLongest > 0
            ? string.Format(inv, ", one voice 15 dB over the rest for {0} s ({1})", overLongest, string.Join(", ", overGroups.Distinct().Select(g => g.ToLowerInvariant())))
            : ", no voice 15 dB over the rest";
        return said;
    }

    public float StretchMeanDb => seconds.Count == 0 ? -120f : Noise.Db(Mathf.Sqrt((float)(stretchSum / System.Math.Max(stretchCount, 1L))));
    public float StretchLowDb => seconds.Count == 0 ? -120f : seconds.Min();
    public float StretchHighDb => seconds.Count == 0 ? -120f : seconds.Max();
    public float StretchPeakDb => stretchPeak;
    public int StretchOverSeconds => overLongest;

    public float StretchGroupDb(string group) => stretchCount > 0 && stretchGroups.TryGetValue(group, out var e) ? Noise.Db(Mathf.Sqrt((float)(e / stretchCount))) : -120f;

    public float StretchRestDb(string group)
    {
        double rest = stretchGroups.Where(g => g.Key != group).Sum(g => g.Value);
        return stretchCount > 0 ? Noise.Db(Mathf.Sqrt((float)(rest / stretchCount))) : -120f;
    }

    void Update()
    {
        using var cost = Cost.Of("SoundMeter.Update");
        Heard();
        if (Measuring) Mix(GameClock.Step);
    }

    void Heard()
    {
        heardFor += GameClock.FrameTookSeconds;
        string write = null;
        float[] done = null;
        int channels = 2;
        lock (gate)
        {
            if (heardFor >= 1f && heardCount > 0)
            {
                HeardDb = Noise.Db(Mathf.Sqrt((float)(heardSum / heardCount)));
                HeardPeakDb = Noise.Db(heardPeak);
                heardSum = 0.0;
                heardCount = 0;
                heardPeak = 0f;
                heardFor = 0f;
            }
            if (recording != null && recorded >= recording.Length)
            {
                write = recordTo;
                done = recording;
                channels = recordChannels;
                recording = null;
            }
        }
        if (write != null) Wav(write, done, channels, AudioSettings.outputSampleRate);
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        lock (gate)
        {
            for (int i = 0; i < data.Length; i++)
            {
                float v = data[i];
                heardSum += v * v;
                if (Mathf.Abs(v) > heardPeak) heardPeak = Mathf.Abs(v);
            }
            heardCount += data.Length;
            if (recording != null && channels == recordChannels)
            {
                int n = Mathf.Min(data.Length, recording.Length - recorded);
                System.Array.Copy(data, 0, recording, recorded, n);
                recorded += n;
            }
        }
    }

    void Mix(float dt)
    {
        carry += dt * Noise.Rate;
        int n = (int)carry;
        carry -= n;
        if (n <= 0) return;
        if (mix.Length < n) mix = new float[n * 2];
        System.Array.Clear(mix, 0, n);
        foreach (var name in groupNames) System.Array.Clear(Group(name, n), 0, n);
        var ear = transform.position;
        float master = Voices.Master * Voices.Pan;

        foreach (var v in Voices.Loops)
        {
            if (v.source == null || v.source.clip == null) continue;
            var d = Voices.Data(v.source.clip);
            float pitch = v.source.pitch;
            float g = v.source.isActiveAndEnabled ? v.source.volume * Voices.Gain(v, ear) * master : 0f;
            float pos = v.position;
            if (g > 1e-5f)
            {
                var into = Group(v.group, n);
                for (int i = 0; i < n; i++)
                {
                    float s = d[(int)pos] * g;
                    into[i] += s;
                    pos += pitch;
                    if (pos >= d.Length) pos -= d.Length;
                }
            }
            else pos = (pos + pitch * n) % d.Length;
            v.position = pos;
        }

        float now = GameClock.Time;
        for (int k = Voices.Shots.Count - 1; k >= 0; k--)
        {
            var s = Voices.Shots[k];
            var d = Voices.Data(s.clip);
            float from = (now - dt - s.start) * Noise.Rate * s.pitch;
            if (from >= d.Length)
            {
                Voices.Shots.RemoveAt(k);
                continue;
            }
            float g = s.volume * (s.placed ? Voices.Fall(s.near, s.far, (s.at - ear).magnitude) : 1f) * master;
            var into = Group(s.group, n);
            float pos = from;
            for (int i = 0; i < n; i++, pos += s.pitch)
            {
                if (pos < 0f) continue;
                if (pos >= d.Length) break;
                into[i] += d[(int)pos] * g;
            }
        }

        float dulled = UnderEar.Now.Amount;
        foreach (var name in groupNames)
        {
            var into = groupMix[name];
            groupDull[name].Run(into, 0, 1, n, dulled, Noise.Rate);
            double e = 0.0;
            for (int i = 0; i < n; i++)
            {
                mix[i] += into[i];
                e += into[i] * (double)into[i];
            }
            if (NewSounds.Ears) e *= SoftCeiling.Lift * (double)SoftCeiling.Lift;
            groupSum[name] = (groupSum.TryGetValue(name, out var had) ? had : 0.0) + e;
        }
        if (NewSounds.Ears) ceiling.Run(mix, n);
        for (int i = 0; i < n; i++)
        {
            float v = mix[i];
            sum += v * (double)v;
            if (Mathf.Abs(v) > peak) peak = Mathf.Abs(v);
        }
        count += n;
        windowFor += n / (float)Noise.Rate;
        if (windowFor >= 1f) Window();
    }

    float[] Group(string name, int n)
    {
        if (!groupMix.TryGetValue(name, out var into))
        {
            groupNames.Add(name);
            groupDull[name] = new Dulling();
        }
        if (into == null || into.Length < n)
        {
            var bigger = new float[Mathf.Max(n * 2, 2048)];
            groupMix[name] = into = bigger;
        }
        return into;
    }

    void Window()
    {
        float level = Noise.Db(Mathf.Sqrt((float)(sum / System.Math.Max(count, 1))));
        LevelDb = level;
        PeakDb = Noise.Db(peak);
        GroupsDb.Clear();
        double all = 0.0;
        foreach (var kv in groupSum) all += kv.Value;
        string top = null;
        double topE = 0.0;
        foreach (var kv in groupSum)
        {
            if (kv.Value <= 0.0) continue;
            GroupsDb[kv.Key] = Noise.Db(Mathf.Sqrt((float)(kv.Value / System.Math.Max(count, 1))));
            stretchGroups[kv.Key] = (stretchGroups.TryGetValue(kv.Key, out var had) ? had : 0.0) + kv.Value;
            if (kv.Value > topE) { topE = kv.Value; top = kv.Key; }
        }
        float over = top != null ? 10f * Mathf.Log10((float)(topE / System.Math.Max(all - topE, 1e-12))) : 0f;
        if (top != null && over > 15f)
        {
            overRun++;
            overGroups.Add(top);
        }
        else overRun = 0;
        overLongest = Mathf.Max(overLongest, overRun > 1 ? overRun : 0);
        seconds.Add(level);
        if (TourRunner.Active) Debug.Log(Said(level));
        stretchPeak = Mathf.Max(stretchPeak, PeakDb);
        stretchSum += sum;
        stretchCount += count;
        sum = 0.0;
        count = 0;
        peak = 0f;
        windowFor = 0f;
        var keys = groupSum.Keys.ToList();
        foreach (var k in keys) groupSum[k] = 0.0;
    }

    string Said(float level)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        return string.Format(inv, "SOUND second to {0:0.000} frame {1}: {2:0.000} dB, {3} samples; ", GameClock.Time, GameClock.Frame, level, count)
            + string.Join(", ", groupSum.OrderBy(g => g.Key, System.StringComparer.Ordinal).Select(g => string.Format(inv, "{0} {1:0.000}", g.Key.ToLowerInvariant(), g.Value > 0.0 ? Noise.Db(Mathf.Sqrt((float)(g.Value / System.Math.Max(count, 1)))) : -120f)));
    }

    public string Playing()
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        return string.Join(", ", GroupsDb.OrderByDescending(g => g.Value).Select(g => string.Format(inv, "{0} {1:0}", g.Key.ToLowerInvariant(), g.Value)));
    }

    public static void Wav(string path, float[] samples, int channels, int rate)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        using var f = new BinaryWriter(File.Create(path));
        int bytes = samples.Length * 2;
        f.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        f.Write(36 + bytes);
        f.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
        f.Write(16);
        f.Write((short)1);
        f.Write((short)channels);
        f.Write(rate);
        f.Write(rate * channels * 2);
        f.Write((short)(channels * 2));
        f.Write((short)16);
        f.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        f.Write(bytes);
        foreach (float v in samples) f.Write((short)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 32767f));
    }
}
