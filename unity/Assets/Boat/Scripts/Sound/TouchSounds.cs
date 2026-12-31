using System.Collections.Generic;
using UnityEngine;

// Unity's thin side of what hands and feet touch (223, -ears): the bank read once in the background (BankReader) and kept packed, each sound mixed as it happens (TouchMixer) and played as a short sound (OneShots), so no two are alike and none is kept; until the bank is in, nothing is heard of them.
public static class TouchSounds
{
    public const string Bank = "SoundParts/touch";
    static readonly float[] into = new float[(int)(TouchMixer.Longest * Noise.Rate)];
    static HeldSamples bank;
    static bool asked;

    public static bool Ready
    {
        get
        {
            if (bank != null) return true;
            if (asked || !NewSounds.Ears) return false;
            asked = true;
            BankReader.Ask(Bank, read =>
            {
                if (read != null && read.Length >= TouchPieces.Length) bank = read;
                else if (read != null && read.Length >= TouchPieces.Length - QuietEnd) BankReader.Made(() => Longer(read), longer => bank = longer);
                else Debug.LogWarning($"TouchSounds: no bank {Bank} of {TouchPieces.Length} samples; the sounds made from numbers play");
            });
            return false;
        }
    }

    const int QuietEnd = 600;

    static HeldSamples Longer(HeldSamples read)
    {
        var all = read.all;
        System.Array.Resize(ref all, TouchPieces.Length);
        return new HeldSamples(all);
    }

    static readonly int[] mixed = new int[1];
    static readonly System.Action<float[]> lays = Lays;

    static void Lays(float[] clip) => System.Array.Copy(into, clip, Mathf.Min(mixed[0], clip.Length));

    public static void Play(string group, List<TouchLaid> laid, Vector3? at, float volume, float pitch = 1f, float near = 1.5f, float far = 30f)
    {
        if (laid.Count == 0 || volume <= 1e-4f || !Ready || OneShots.Unheard(group, at, volume, near, far)) return;
        mixed[0] = TouchMixer.Mix(bank, laid, into);
        OneShots.Play(group, mixed[0], lays, at, volume, pitch, near, far);
    }
}
