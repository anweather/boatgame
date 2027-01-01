using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The banks of -ears read in the background, one at a time (Unity's thin side): asked for by the folder and name they have in Resources, loaded and unpacked by Unity off the main thread, copied out a piece a frame (32,768 samples, under a thousandth of a second) into sixteen bits, let go, and handed to whoever asked, one of them a picture (MadeInTurn); and the sums made of them (a loop mixed, takes cut) run on a worker and handed back here, so that nothing heard is ever made on the main thread. A missing bank is said once and handed over as nothing.
public sealed class BankReader : MonoBehaviour
{
    public const int AFrame = 1 << 15;

    static BankReader here;
    static readonly Queue<(string path, bool anyRate, Action<HeldSamples> then)> waiting = new();
    static readonly MadeInTurn making = new();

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
        making.Add(Task.Run(make), then);
    }

    public static void InTurn(Action then)
    {
        Begin();
        making.Add(then);
    }

    void Update()
    {
        using var cost = Cost.Of("BankReader.Update");
        using (Cost.Of("BankReader.Made"))
            if (making.Step(Debug.LogException)) return;
        using (Cost.Of("BankReader.Read"))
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
        making.Add(() => then(bank));
        if (waiting.Count == 0) piece = null;
    }
}
