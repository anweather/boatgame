using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The banks of the sea by ear in Unity (-ears): one read at a time in the background from Resources/SoundParts/Sea, its loop mixed on another thread (PartsMixer) or its takes cut into clips, and the bank let go; until a bank is in, what it plays is silent, and a missing one is said once.
public sealed class SeaBanks
{
    readonly Queue<(string bank, EarLoop? loop, EarSound sound)> waiting = new();
    readonly Dictionary<string, AudioClip> loops = new();
    readonly Dictionary<string, AudioClip[]> takes = new();
    AudioClip reading;
    Task<float[]> mixing;

    public SeaBanks()
    {
        var asked = new HashSet<string>();
        foreach (EarSound s in System.Enum.GetValues(typeof(EarSound)))
            if (asked.Add(SeaTakes.Of(s).bank)) waiting.Enqueue((SeaTakes.Of(s).bank, null, s));
        foreach (EarLoop l in System.Enum.GetValues(typeof(EarLoop)))
            if (asked.Add(SeaTakes.Of(l).name)) waiting.Enqueue((SeaTakes.Of(l).name, l, default));
    }

    public bool Done => waiting.Count == 0;

    public AudioClip Loop(EarLoop loop) => loops.TryGetValue(SeaTakes.Of(loop).name, out var clip) ? clip : null;

    public AudioClip Take(EarSound sound, int count) => takes.TryGetValue(SeaTakes.Of(sound).bank, out var cut) ? cut[SeaTakes.TakeOf(sound, count)] : null;

    public void Read()
    {
        if (waiting.Count == 0) return;
        var (bank, loop, sound) = waiting.Peek();
        if (mixing != null)
        {
            if (!mixing.IsCompleted) return;
            if (!mixing.IsFaulted) loops[bank] = Noise.Endless(bank, mixing.Result);
            else Debug.LogException(mixing.Exception);
            mixing = null;
            waiting.Dequeue();
            return;
        }
        if (reading == null)
        {
            reading = Resources.Load<AudioClip>(SeaTakes.Folder + bank);
            if (reading == null || reading.channels != 1 || reading.frequency != Noise.Rate)
            {
                Missing(bank);
                return;
            }
            reading.LoadAudioData();
        }
        if (reading.loadState == AudioDataLoadState.Loading || reading.loadState == AudioDataLoadState.Unloaded) return;
        if (reading.loadState == AudioDataLoadState.Failed)
        {
            Missing(bank);
            return;
        }
        var data = new float[reading.samples];
        reading.GetData(data, 0);
        Resources.UnloadAsset(reading);
        reading = null;
        if (loop.HasValue)
        {
            var plan = SeaTakes.Of(loop.Value);
            mixing = Task.Run(() => PartsMixer.Loop(plan, data, Noise.Rate));
            return;
        }
        takes[bank] = Cut(bank, SeaTakes.Of(sound), data);
        waiting.Dequeue();
    }

    void Missing(string bank)
    {
        Debug.LogWarning($"SeaBanks: no mono {Noise.Rate} Hz bank {SeaTakes.Folder}{bank}; what it plays is silent");
        reading = null;
        waiting.Dequeue();
    }

    static AudioClip[] Cut(string bank, SeaTakes.Takes plan, float[] data)
    {
        var cut = new AudioClip[plan.lengths.Length];
        for (int i = 0; i < cut.Length; i++)
        {
            var one = new float[plan.lengths[i]];
            int from = plan.Start(i);
            System.Array.Copy(data, from, one, 0, Mathf.Min(one.Length, data.Length - from));
            cut[i] = Noise.Clip(bank, one);
        }
        return cut;
    }

    public void Forget()
    {
        foreach (var clip in loops.Values) Object.Destroy(clip);
        foreach (var cut in takes.Values)
            foreach (var clip in cut) Object.Destroy(clip);
        loops.Clear();
        takes.Clear();
        waiting.Clear();
    }
}
