using System.Collections.Generic;
using UnityEngine;

// What sends an island's birds up all at once beside a hunter (Colony.Alarm): a great wave called out of the sea. Told by whoever calls it, on the world's clock, so every machine sees the same birds rise, ring over their roost and come down again.
public static class Frights
{
    public const float Rises = 4.5f, Stays = 16f, Settles = 14f, Near = 350f, Gone = 600f, Runs = 340f;

    static readonly List<(Vector2 at, double when)> told = new();

    public static void Tell(Vector2 at, double when)
    {
        told.RemoveAll(f => when - f.when > Stays + Settles + Gone / Runs || f.when > when);
        told.Add((at, when));
    }

    public static void Clear() => told.Clear();

    public static float Level(float since, float stays) => since <= 0f ? 0f : since < stays ? Mathf.SmoothStep(0f, 1f, since / Rises) : 1f - Mathf.SmoothStep(0f, 1f, (since - stays) / Settles);

    public static float Over(Vector2 roost, double clock)
    {
        float most = 0f;
        foreach (var (at, when) in told)
        {
            float far = (roost - at).magnitude;
            most = Mathf.Max(most, Level((float)(clock - when) - far / Runs, Stays) * (1f - Mathf.InverseLerp(Near, Gone, far)));
        }
        return most;
    }
}
