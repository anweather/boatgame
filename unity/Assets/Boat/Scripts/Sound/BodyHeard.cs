using System.Collections.Generic;
using UnityEngine;

// One's own body, very quietly (223, -ears): how out of breath it is (running, climbing, swimming and hauling spend it, standing gives it back over half a minute), a breath out and in at its own pace while it is short of breath and none when it is not; a shiver in cold rain; a cloak pulled at by the wind, gust by gust.
public sealed class BodyHeard
{
    public const float SpentRunning = 28f, SpentClimbing = 9f, SpentSwimming = 40f, RestedIn = 32f, HeardFrom = 0.32f, SlowBreath = 3.4f, FastBreath = 1.5f;
    public const float CloakFrom = 6f, CloakFull = 20f, ShiverEach = 7f, ColdFrom = 0.35f;

    public float Spent { get; private set; }
    public float Cold { get; private set; }

    float breath = 0.5f, shiver = ShiverEach, cloak;
    bool outgoing = true;
    int breaths, shivers, pulls;

    public void Step(float dt, bool running, bool climbing, bool swimming, float wetWind)
    {
        float spends = climbing ? 1f / SpentClimbing : running ? 1f / SpentRunning : swimming ? 1f / SpentSwimming : -1f / RestedIn;
        Spent = Mathf.Clamp01(Spent + spends * dt);
        Cold = Mathf.Clamp01(Cold + (wetWind > 0f ? wetWind / 45f : -1f / 25f) * dt);
        breath -= dt;
        shiver -= dt;
        cloak -= dt;
    }

    public static float BreathEvery(float spent) => Mathf.Lerp(SlowBreath, FastBreath, Mathf.Clamp01(spent));

    public static float BreathLoud(float spent) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(HeardFrom, 1f, spent));

    public static float CloakLoud(float wind) => Mathf.Pow(Mathf.InverseLerp(CloakFrom, CloakFull, wind), 0.8f);

    public bool Breathes(List<TouchLaid> into)
    {
        if (breath > 0f) return false;
        float each = BreathEvery(Spent), loud = BreathLoud(Spent);
        breath = each * (outgoing ? 0.55f : 0.45f) * (1f + 0.1f * TouchMixer.Jig(breaths, 401));
        bool goes = outgoing;
        outgoing = !outgoing;
        if (loud <= 0f) return false;
        into.Add(new TouchLaid(TouchSet.Breath, TouchMixer.Take(TouchSet.Breath, breaths), 0f, (goes ? 0.8f : 0.4f) * loud, (goes ? 0.92f : 1.12f) + 0.05f * TouchMixer.Jig(breaths, 403), goes ? 3200f : 5200f, FootPart.Whole, 0.8f * each * 0.55f));
        breaths++;
        return true;
    }

    public bool Shivers(List<TouchLaid> into)
    {
        if (shiver > 0f || Cold < ColdFrom) return false;
        shiver = ShiverEach * (1.3f - 0.6f * Cold) * (1f + 0.35f * TouchMixer.Jig(shivers, 405));
        into.Add(new TouchLaid(TouchSet.Shiver, TouchMixer.Take(TouchSet.Shiver, shivers), 0f, 0.35f + 0.4f * Cold, 0.95f + 0.06f * TouchMixer.Jig(shivers, 407), 5000f));
        shivers++;
        return true;
    }

    public bool Pulled(List<TouchLaid> into, float wind)
    {
        float loud = CloakLoud(wind);
        if (cloak > 0f || loud <= 0f) return false;
        int k = pulls++;
        cloak = Mathf.Lerp(2.4f, 0.5f, loud) * (1f + 0.5f * TouchMixer.Jig(k, 409));
        into.Add(new TouchLaid(TouchSet.Cloak, TouchMixer.Take(TouchSet.Cloak, k), 0f, loud * (0.7f + 0.3f * TouchMixer.Jig(k, 411)), 0.85f + 0.25f * loud, 1600f + 3500f * loud));
        return true;
    }
}
