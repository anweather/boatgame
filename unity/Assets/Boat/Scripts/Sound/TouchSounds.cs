using System.Collections.Generic;
using UnityEngine;

// Unity's thin side of what hands and feet touch (223, -ears): the bank read once from Resources/SoundParts, each sound mixed as it happens (TouchMixer) into one of a few clips that go round, so no two are alike and none is kept, and played through Voices; with no bank the caller plays what it played before.
public static class TouchSounds
{
    public const string Bank = "SoundParts/touch", LongGroup = "Touch: long", ShortGroup = "Touch";
    public const float Short = 1f;
    const int Shorts = 18, Longs = 8, QuietEnd = 600;

    static float[] bank, brief, lasting;
    static AudioClip[] shorts, longs;
    static int nextShort, nextLong;
    static bool failed;

    public static bool Ready
    {
        get
        {
            if (bank != null) return true;
            if (failed || !NewSounds.Ears) return false;
            var clip = Resources.Load<AudioClip>(Bank);
            failed = clip == null || clip.channels != 1 || clip.frequency != Noise.Rate || clip.samples < TouchPieces.Length - QuietEnd || !clip.LoadAudioData();
            if (failed)
            {
                Debug.LogWarning($"TouchSounds: no mono {Noise.Rate} Hz bank {Bank} of {TouchPieces.Length} samples; the sounds made from numbers play");
                return false;
            }
            var read = new float[clip.samples];
            clip.GetData(read, 0);
            bank = read;
            if (bank.Length < TouchPieces.Length) System.Array.Resize(ref bank, TouchPieces.Length);
            Resources.UnloadAsset(clip);
            brief = new float[(int)(Short * Noise.Rate)];
            lasting = new float[(int)(TouchMixer.Longest * Noise.Rate)];
            shorts = Ring(ShortGroup, Shorts, brief.Length);
            longs = Ring(LongGroup, Longs, lasting.Length);
            return true;
        }
    }

    static AudioClip[] Ring(string name, int count, int samples)
    {
        var ring = new AudioClip[count];
        for (int i = 0; i < count; i++)
        {
            ring[i] = AudioClip.Create(name, samples, 1, Noise.Rate, false);
            ring[i].hideFlags = HideFlags.DontSave;
        }
        return ring;
    }

    public static void Play(string group, List<TouchLaid> laid, Vector3? at, float volume, float pitch = 1f, float near = 1.5f, float far = 30f)
    {
        if (laid.Count == 0 || volume <= 1e-4f || !Ready) return;
        bool fits = TouchMixer.Ends(laid) < Short;
        var into = fits ? brief : lasting;
        TouchMixer.Mix(bank, laid, into);
        var clip = fits ? shorts[nextShort++ % Shorts] : longs[nextLong++ % Longs];
        clip.SetData(into, 0);
        Voices.Changed(clip);
        Voices.Play(group, clip, at, volume, pitch, near, far);
    }
}
