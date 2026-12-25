using System.Collections.Generic;
using UnityEngine;

// Somebody stopped on their way by a talk, and gone on again (#1567), worked out from when it began and ended and nothing else, so every machine has them in the same place: their own time slows to a stand, waits, then runs on a little quicker than the clock until they are where they would have been. Nothing jumps. Open says how far they are given to the talk, from none to wholly, eased both ways, and Turned the same for the whole body's turning, which takes longer: they turn first and then step off.
public sealed class LivePause
{
    public const float Stops = 0.6f, Starts = 0.8f, Waits = 0.35f, Turns = 1.1f, Hurries = 0.22f, Opens = 0.55f;

    readonly List<(float from, float to)> held = new();

    public bool Any => held.Count > 0;

    public bool IsOpen => held.Count > 0 && float.IsPositiveInfinity(held[^1].to);

    public void Begin(float t)
    {
        if (IsOpen) return;
        held.Add((held.Count > 0 ? Mathf.Max(t, held[^1].to) : t, float.PositiveInfinity));
        if (held.Count > 12) held.RemoveAt(0);
    }

    public void End(float t)
    {
        if (IsOpen) held[^1] = (held[^1].from, Mathf.Max(t, held[^1].from + Stops));
    }

    public float Behind(float t)
    {
        float late = 0f, pace = 1f;
        for (int i = 0; i < held.Count; i++)
        {
            var (from, to) = held[i];
            if (t <= from) return late;
            float until = i + 1 < held.Count ? Mathf.Min(t, held[i + 1].from) : t, stood = Mathf.Min(until, to) - from, slowing = Mathf.Min(stood, Stops);
            late += stood - pace * (slowing - slowing * slowing / (2f * Stops));
            pace = 0f;
            if (until <= to) continue;
            float since = until - to - Waits;
            late += Mathf.Min(until - to, Waits);
            if (since <= 0f) continue;
            float u = Mathf.Min(since / Starts, 1f);
            late += Starts * (u - u * u * 0.5f);
            float left = late - Hurries * Mathf.Max(0f, since - Starts);
            pace = u < 1f ? u : left > 0f ? 1f + Hurries : 1f;
            late = Mathf.Max(0f, left);
        }
        return late;
    }

    public float Own(float t) => t - Behind(t);

    public float Open(float t) => Given(t, Opens);

    public float Turned(float t) => Given(t, Turns);

    float Given(float t, float over)
    {
        float most = 0f;
        foreach (var (from, to) in held)
            if (t > from) most = Mathf.Max(most, Mathf.Min(PersonTurns.Soft((t - from) / over), 1f - PersonTurns.Soft((t - to) / over)));
        return most;
    }
}
