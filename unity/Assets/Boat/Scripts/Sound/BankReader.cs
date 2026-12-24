using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The banks of -ears read in the background, one at a time (Unity's thin side): asked for by the folder and name they have in Resources, loaded and unpacked by Unity off the main thread, copied out a piece a frame into sixteen bits, let go, and handed to whoever asked; and the sums made of them (a loop mixed, takes cut) run on a worker and handed back here, so that nothing heard is ever made on the main thread. A missing bank is said once and handed over as nothing.
public sealed class BankReader : MonoBehaviour
{
    public const int AFrame = 1 << 16;

    static BankReader here;
    static readonly Queue<(string path, bool anyRate, Action<HeldSamples> then)> waiting = new();
    static readonly List<(Task made, Action then)> making = new();

    ResourceRequest request;
    AudioClip clip;
    short[] into;
    float[] piece;
    int read;

    static void Begin()
    {
        if (here != null) return;
        var go = new GameObject("The banks") { hideFlags = HideFlags.DontSave };
        DontDestroyOnLoad(go);
        here = go.AddComponent<BankReader>();
    }

    public static void Ask(string path, Action<HeldSamples> then, bool anyRate = false)
    {
        Begin();
        waiting.Enqueue((path, anyRate, then));
    }

    public static void Made<T>(Func<T> make, Action<T> then)
    {
        Begin();
        var made = Task.Run(make);
        making.Add((made, () => then(made.Result)));
    }

    void Update()
    {
        using var cost = Cost.Of("BankReader.Update");
        for (int i = making.Count - 1; i >= 0; i--)
        {
            var (made, then) = making[i];
            if (!made.IsCompleted) continue;
            making.RemoveAt(i);
            if (made.IsFaulted) Debug.LogException(made.Exception);
            else then();
        }
        if (waiting.Count > 0) Read();
    }

    void Read()
    {
        var (path, anyRate, _) = waiting.Peek();
        request ??= Resources.LoadAsync<AudioClip>(path);
        if (!request.isDone) return;
        if (clip == null)
        {
            clip = request.asset as AudioClip;
            if (clip == null || clip.channels != 1 || !anyRate && clip.frequency != Noise.Rate)
            {
                Debug.LogWarning($"BankReader: no mono {Noise.Rate} Hz bank {path}; what it plays is silent");
                Handed(null);
                return;
            }
            clip.LoadAudioData();
        }
        if (clip.loadState is AudioDataLoadState.Loading or AudioDataLoadState.Unloaded) return;
        if (clip.loadState == AudioDataLoadState.Failed)
        {
            Debug.LogWarning($"BankReader: {path} could not be read; what it plays is silent");
            Handed(null);
            return;
        }
        into ??= new short[clip.samples];
        piece ??= new float[AFrame];
        int n = Mathf.Min(AFrame, into.Length - read);
        clip.GetData(piece, read);
        for (int i = 0; i < n; i++) into[read + i] = HeldSamples.Of(piece[i]);
        read += n;
        if (read >= into.Length) Handed(new HeldSamples(into, clip.frequency));
    }

    void Handed(HeldSamples bank)
    {
        if (clip != null) Resources.UnloadAsset(clip);
        (request, clip, into, read) = (null, null, null, 0);
        var (_, _, then) = waiting.Dequeue();
        then(bank);
        if (waiting.Count == 0) piece = null;
    }
}
