using System.Collections.Generic;
using UnityEngine;

// A mouth moved by nothing but how loud a voice is (making/life.py's Loudness and Mouth, number for number): the ear holds a voice against its own loudest, so a quiet microphone still moves the lips and its hiss does not; the mouth opens fast and shuts slower, goes to another of four shapes each time the voice rises, tires so that it never hangs open, and is shut in silence. A villager's voice is their murmur's beats.
public sealed class VoiceEar
{
    public const float Floor = 0.035f, Fades = 0.05f, Gate = 0.07f, Wide = 0.85f;

    float most = Floor;

    public static float Level(float[] block)
    {
        float sum = 0f;
        foreach (float v in block) sum += v * v;
        return block.Length > 0 ? Mathf.Sqrt(sum / block.Length) : 0f;
    }

    public float Step(float level, float dt)
    {
        most = Mathf.Max(level, Mathf.Max(Floor, most * (1f - Fades * dt)));
        return Mathf.Pow(Mathf.Clamp01((level / most - Gate) / (Wide - Gate)), 0.8f);
    }
}

public readonly struct VoiceBeat
{
    public readonly float at, seconds, loud;

    public VoiceBeat(float at, float seconds, float loud)
    {
        this.at = at;
        this.seconds = seconds;
        this.loud = loud;
    }
}

public static class MurmurVoice
{
    public static float Loud(IReadOnlyList<VoiceBeat> beats, float t)
    {
        float loudest = 0f, now = 0f;
        for (int i = 0; i < beats.Count; i++)
        {
            var b = beats[i];
            loudest = Mathf.Max(loudest, b.loud);
            float u = b.seconds > 0f ? (t - b.at) / b.seconds : -1f;
            if (u > 0f && u < 1f) now = Mathf.Max(now, b.loud * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.7f)), 1.2f));
        }
        return loudest > 0f ? now / loudest : 0f;
    }
}

public sealed class PersonMouth
{
    public const float Opens = 30f, Closes = 17f, Quiet = 0.1f, Rise = 0.05f, Slides = 16f, Tires = 0.16f, Slack = 0.55f, BeatWeight = 2.4f;

    readonly PersonPicks picks;
    readonly float[] shares = new float[4], said = new float[5];
    float open, slow, since = 9f, held;
    int shape;
    bool rising;

    public PersonMouth(int seed) => picks = new PersonPicks(seed);

    public float Slow => slow;

    public float Open => said[0] + said[1] + said[2] + said[3];

    public float this[FaceShape f] => said[f - FaceShape.SayAh];

    public void Step(float loud, float dt)
    {
        loud = Mathf.Clamp01(loud);
        since += dt;
        bool up = loud > slow + Rise;
        if (up && !rising && since > 0.11f)
        {
            shape = (shape + 1 + picks.Whole(0, 3)) % 4;
            since = 0f;
        }
        rising = up;
        slow += (loud - slow) * PersonTurns.Toward(9f, dt);
        loud *= Mathf.Clamp(0.62f + (loud - slow) * BeatWeight, 0.22f, 1f);
        held = open > 0.3f ? held + dt : Mathf.Max(0f, held - 4f * dt);
        loud *= 1f - Slack * Mathf.Clamp01((held - Tires) / 0.12f);
        open += (loud - open) * PersonTurns.Toward(loud > open ? Opens : Closes, dt);
        float talk = Mathf.Max(0f, open - Quiet), wide = Mathf.Min(1f, 1.25f * Mathf.Pow(talk, 0.75f));
        for (int i = 0; i < 4; i++)
        {
            shares[i] += ((i == shape ? 1f : 0f) - shares[i]) * PersonTurns.Toward(Slides, dt);
            said[i] = shares[i] * wide;
        }
        said[4] = 0.45f * Mathf.Clamp01(1f - talk * 9f) * Mathf.Exp(-Mathf.Max(0f, since - 0.1f) * 2.2f);
    }
}
