using System;
using System.Collections.Generic;
using UnityEngine;

// How loud things truly are, and so how loud the game plays them (-ears): each sound's level at a named distance as a sound-level meter would read it beside somebody standing there (dB), and one line that lays those levels on what a loudspeaker can give, every two decibels of the world one of the game's, so that a still night is truly quiet and a storm a storm, and each thing keeps its place among the rest. Nothing is turned down for anything else. A loop's volume follows from its own clip's loudness (Loudness), whoever made the clip; a one-shot keeps its maker's level, moved by its group's share.
public static class Truly
{
    public const float StormDb = 95f, StormLufs = -15f, Shrinks = 0.5f, SettingDb = -3.1f, SeaVolume = 0.7f, UsualClip = -21f;

    static readonly Dictionary<string, float> clips = new();

    public static float Lufs(float truly) => StormLufs + (truly - StormDb) * Shrinks;

    public static void Heard(string clip, float[] samples, int rate = Noise.Rate) => clips[clip] = Loudness.Of(samples, rate);

    public static float ClipLufs(string clip) => clips.TryGetValue(clip, out float held) ? held : UsualClip;

    public static float Volume(string clip, float truly) => Mathf.Clamp01(Noise.Amplitude(Lufs(truly) - ClipLufs(clip) - SoftCeiling.LiftDb - SettingDb));

    public static float AtSea(string clip, float truly) => Volume(clip, truly) / SeaVolume;

    static float By(float at, float x, float per) => at + per * Mathf.Log10(Mathf.Max(x, 1e-3f));

    public static float Wind(float air) => Mathf.Clamp(By(60f, air / 8f, 52f), 14f, 92f);

    public static float Wash(float waves, float breaking) => Mathf.Clamp(By(50f, waves, 28f) + 5f * breaking, 26f, 84f);

    public static float Hull(float through) => through < 0.15f ? 0f : Mathf.Clamp(By(62f, through / 3f, 36f), 26f, 84f);

    public static float Rain(float falling) => falling < 0.01f ? 0f : Mathf.Clamp(By(77f, falling, 34f), 30f, 77f);

    public static float Surf(float waves) => Mathf.Clamp(By(73f, waves, 56f), 46f, 90f);

    public const float SwellsRoar = 2.4f, BetweenWaves = 0.4f, AWave = 1.75f;

    public static float OneByOne(float crash, float waves) => Mathf.Lerp(BetweenWaves + AWave * crash, 1f, Mathf.Clamp01(waves / SwellsRoar));

    public const float SurfNear = 18f;

    public const float GustShares = 0.8f, RoofDb = -4f, RoofHz = 2600f, SungLufs = -16f, BreathLufs = -36f;

    public static float RoofGain(float indoors) => Noise.Amplitude(RoofDb * Mathf.Clamp01(indoors));

    public static float RoofCutoff(float indoors) => Muffle.OpenHz * Mathf.Pow(RoofHz / Muffle.OpenHz, Mathf.Clamp01(indoors));

    static readonly (string clip, float share)[] evened = { ("sea", 0.65f), ("wind", 0.35f), ("Hull", 0.3f) };

    public const float EvenedOver = 1.2f, ThumpOver = 1.6f;

    public static float[] Evened(string clip, float[] loop)
    {
        foreach (var (name, share) in evened) if (name == clip) return Evened(loop, share);
        return loop;
    }

    public static float[] Evened(float[] loop, float share)
    {
        const int per = 10;
        int step = Noise.Rate / per, blocks = loop.Length / step, reach = (int)(EvenedOver * per * 0.5f);
        var energy = new double[blocks];
        double whole = 0.0;
        for (int b = 0; b < blocks; b++)
        {
            for (int i = b * step; i < (b + 1) * step; i++) energy[b] += loop[i] * (double)loop[i];
            whole += energy[b] / blocks;
        }
        var gain = new float[blocks];
        for (int b = 0; b < blocks; b++)
        {
            double near = 0.0;
            for (int k = -reach; k <= reach; k++) near += energy[(b + k + blocks) % blocks] / (2 * reach + 1);
            gain[b] = (float)Math.Pow(whole / Math.Max(near, 1e-9), share * 0.5);
        }
        var left = new double[blocks];
        for (int b = 0; b < blocks; b++) left[b] = Math.Sqrt(energy[b]) * gain[b];
        var sorted = (double[])left.Clone();
        Array.Sort(sorted);
        double most = sorted[blocks / 2] * ThumpOver;
        for (int b = 0; b < blocks; b++)
        {
            double near = Math.Max(left[b], Math.Max(left[(b + 1) % blocks], left[(b + blocks - 1) % blocks]));
            if (near > most) gain[b] *= (float)(most / near);
        }
        var made = new float[loop.Length];
        for (int i = 0; i < loop.Length; i++)
        {
            float at = (float)i / loop.Length * blocks - 0.5f;
            int a = Mathf.FloorToInt(at);
            made[i] = PartsMixer.Soft(loop[i] * Mathf.Lerp(gain[(a + blocks) % blocks], gain[(a + 1) % blocks], at - a));
        }
        return made;
    }

    public static float[] Set(float[] samples, float lufs)
    {
        float gain = Noise.Amplitude(lufs - Loudness.Of(samples, Noise.Rate));
        for (int i = 0; i < samples.Length; i++) samples[i] = PartsMixer.Soft(samples[i] * gain);
        return samples;
    }

    static readonly (string group, float db)[] shares =
    {
        ("Steps", -3f), ("Logs", 6f), ("Oars", 4f), ("Sail", 3f), ("Fire", 1f), ("Birds", 12f), ("Landing", 3f), ("Thunder", 12f), ("Creak", 6f), ("Wood", -3f), ("Door", 3f), ("Song", 3f),
    };

    static readonly string[] byTheirOwnClip = { "Wind", "Sea", "Hull", "Rain" };

    public static float ShareDb(string group)
    {
        foreach (var (name, db) in shares) if (name == group) return db - SoftCeiling.LiftDb;
        return -SoftCeiling.LiftDb;
    }

    public static float Share(string group) => NewSounds.Ears ? Noise.Amplitude(ShareDb(group)) * EarLevels.Of(group) : 1f;

    public static float LoopShare(string group) => Array.IndexOf(byTheirOwnClip, group) < 0 ? Share(group) : EarLevels.Of(group);
}
