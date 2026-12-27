using System;
using System.Collections.Generic;
using UnityEngine;

// Short sounds with -ears, played out of a few clips that go round (Unity's thin side): what is heard is laid into the next clip long enough for it as it is asked for, so no clip is made while one plays and none is kept for each sound; a sound made from a recipe is made on a worker the first time it is asked for and played the moment it is ready, and the last of them are kept packed.
public static class OneShots
{
    public const float WaitsAtMost = 0.6f;

    static readonly (float seconds, int many)[] sizes = OneShotSizes.All;
    static AudioClip[][] rings;
    static float[][] silent;
    static ClipsRound round;

    static readonly Dictionary<string, HeldSamples> kept = new();
    static readonly Queue<string> order = new();
    static readonly Dictionary<string, List<(float asked, Action<HeldSamples> play)>> making = new();
    static int keeps;

    static void MakeRings()
    {
        if (rings != null && rings[0][0] != null) return;
        rings = new AudioClip[sizes.Length][];
        silent = new float[sizes.Length][];
        round = new ClipsRound(sizes);
        for (int s = 0; s < sizes.Length; s++)
        {
            silent[s] = new float[(int)(sizes[s].seconds * Noise.Rate)];
            rings[s] = new AudioClip[sizes[s].many];
            for (int i = 0; i < rings[s].Length; i++)
            {
                rings[s][i] = AudioClip.Create("Short sound", silent[s].Length, 1, Noise.Rate, false);
                rings[s][i].hideFlags = HideFlags.DontSave;
            }
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (NewSounds.Ears) MakeRings();
    }

    public static void Again()
    {
        if (rings == null) return;
        foreach (var ring in rings)
            foreach (var clip in ring)
                if (clip != null) UnityEngine.Object.Destroy(clip);
        rings = null;
        MakeRings();
    }

    public static void Keeps(AudioClip clip, float late, float pitch)
    {
        if (rings == null) return;
        for (int s = 0; s < rings.Length; s++)
        {
            int i = Array.IndexOf(rings[s], clip);
            if (i >= 0) round.Plays((s, i), GameClock.RealSeconds + late + Lasts(clip.length, pitch));
        }
    }

    static double Lasts(float seconds, float pitch) => seconds / Mathf.Clamp(pitch * SlowestJig, 0.3f, 2.5f) + 0.1;

    const float SlowestJig = 0.9f;

    static AudioClip Laid(int samples, Action<float[]> lay, float pitch, float late)
    {
        MakeRings();
        var at = round.Next(samples / (double)Noise.Rate, GameClock.RealSeconds);
        round.Begins(at, GameClock.RealSeconds + late + Lasts(samples / (float)Noise.Rate, pitch));
        var (s, i) = at;
        var into = silent[s];
        Array.Clear(into, 0, into.Length);
        lay(into);
        var clip = rings[s][i];
        clip.SetData(into, 0);
        Voices.Changed(clip);
        return clip;
    }

    public static bool Unheard(string group, Vector3? at, float volume, float near, float far) =>
        !WhichPlays.Starts(volume * Truly.Share(group) * 1.3f * (at.HasValue && Voices.Ear.HasValue ? Voices.Fall(near, far, (at.Value - Voices.Ear.Value).magnitude) : 1f));

    public static void Play(string group, int samples, Action<float[]> lay, Vector3? at, float volume, float pitch, float near, float far, int matter = HeardHere.Usual, float late = 0f, float degreesWide = 0f)
    {
        if (Unheard(group, at, volume, near, far)) return;
        Voices.Play(group, Laid(samples, lay, pitch, late), at, volume, pitch, near, far, matter, late, degreesWide);
    }

    public static void Play(string group, HeldSamples bank, int from, int length, Vector3? at, float volume, float pitch, float near, float far, int matter = HeardHere.Usual, float late = 0f, float degreesWide = 0f)
    {
        if (bank == null) return;
        Play(group, length, into =>
        {
            int n = Mathf.Min(length, Mathf.Min(into.Length, bank.Length - from));
            for (int i = 0; i < n; i++) into[i] = bank[from + i];
        }, at, volume, pitch, near, far, matter, late, degreesWide);
    }

    public static void Play(string group, SoundRecipe recipe, Vector3? at, float volume, float pitch = 1f, float near = 2f, float far = 120f, int matter = HeardHere.Usual, float late = 0f) =>
        Play(group, recipe.name + recipe.seed, () => recipe.Once(), at, volume, pitch, near, far, matter, late);

    public static void Play(string group, string key, Func<float[]> make, Vector3? at, float volume, float pitch, float near, float far, int matter, float late, float degreesWide = 0f)
    {
        void Now(HeldSamples made, float waited) => Play(group, made, 0, made.Length, at, volume, pitch, near, far, matter, Mathf.Max(0f, late - waited), degreesWide);
        if (kept.TryGetValue(key, out var had))
        {
            Now(had, 0f);
            return;
        }
        float since = GameClock.Time;
        if (!making.TryGetValue(key, out var all))
        {
            making[key] = all = new();
            BankReader.Made(() => HeldSamples.Of(make()), made => Ready(key, made));
        }
        all.Add((since, made => Now(made, GameClock.Time - since)));
    }

    public static void Ahead(string key, Func<float[]> make)
    {
        if (kept.ContainsKey(key) || making.ContainsKey(key)) return;
        making[key] = new();
        BankReader.Made(() => HeldSamples.Of(make()), made => Ready(key, made));
    }

    static void Ready(string key, HeldSamples made)
    {
        kept[key] = made;
        order.Enqueue(key);
        keeps += made.Length;
        while (keeps > OneShotKept.Samples && order.Count > 1)
        {
            string oldest = order.Dequeue();
            keeps -= kept[oldest].Length;
            kept.Remove(oldest);
        }
        if (!making.Remove(key, out var all)) return;
        foreach (var (asked, play) in all) if (GameClock.Time - asked < WaitsAtMost) play(made);
    }
}
