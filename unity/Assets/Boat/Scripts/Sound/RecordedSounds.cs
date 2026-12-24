using System.Collections.Generic;
using UnityEngine;

// The sounds made from real recordings behind -sound-3 (T181, D58), Unity's thin side: a sound's bank read from Resources/SoundParts, mixed once by its plan (PartsMixer, RecordedParts) into a loop clip and the bank let go; with no bank, or the switch off, the recipe made from numbers as before.
public static class RecordedSounds
{
    const int LongestWait = 3000;

    static readonly Dictionary<string, AudioClip> made = new();

    public static AudioClip Loop(PartsPlan plan, SoundRecipe otherwise)
    {
        if (!NewSounds.Recorded) return Noise.Loop(otherwise);
        if (made.TryGetValue(plan.name, out var clip) && clip != null) return clip;
        var bank = Resources.Load<AudioClip>(RecordedParts.Folder + plan.name);
        if (bank == null || bank.channels != 1 || bank.frequency != Noise.Rate || !Unpacked(bank))
        {
            Debug.LogWarning($"RecordedSounds: no mono {Noise.Rate} Hz bank {RecordedParts.Folder}{plan.name}; the recipe made from numbers plays");
            return Noise.Loop(otherwise);
        }
        var data = new float[bank.samples];
        bank.GetData(data, 0);
        var loop = PartsMixer.Loop(plan, data, Noise.Rate);
        clip = NewSounds.Ears ? Noise.Endless(plan.name, loop) : Noise.Clip(plan.name, loop);
        Resources.UnloadAsset(bank);
        made[plan.name] = clip;
        return clip;
    }

    public static bool Unpacked(AudioClip bank)
    {
        if (!bank.LoadAudioData()) return false;
        for (int waited = 0; bank.loadState == AudioDataLoadState.Loading && waited < LongestWait; waited++) System.Threading.Thread.Sleep(1);
        return bank.loadState == AudioDataLoadState.Loaded;
    }
}
